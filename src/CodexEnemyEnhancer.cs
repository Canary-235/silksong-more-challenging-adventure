using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class CodexEnemyEnhancerPlugin : BaseUnityPlugin
{
    private const string PluginGuid = "codex.silksong.enemyenhancer";
    private const string PluginName = "更具挑战性的冒险 / A More Challenging Adventure";
    private const string PluginVersion = "1.1.0";

    private static ManualLogSource log;
    private static ConfigEntry<int> enemyDamageBonus;
    private static ConfigEntry<float> enemyHealthMultiplier;
    private static ConfigEntry<bool> scaleHealthManagersThatForwardDamage;
    private static readonly HashSet<int> scaledHealthManagers = new HashSet<int>();
    private static FieldInfo hpField;
    private static FieldInfo initHpField;

    private void Awake()
    {
        log = Logger;
        enemyDamageBonus = Config.Bind("Enemy", "FlatDamageBonus", 1, "Flat damage bonus where HazardType is ENEMY. Default makes 1-damage enemies deal 2 and 2-damage enemies deal 3.");
        enemyHealthMultiplier = Config.Bind("Enemy", "HealthMultiplier", 1.25f, "Multiplier for enemy HealthManager max/current HP after initialization.");
        scaleHealthManagersThatForwardDamage = Config.Bind("Enemy", "ScaleForwardedDamageParts", false, "If false, skips HealthManagers that forward damage to another HealthManager, which avoids over-buffing some boss parts.");

        hpField = AccessTools.Field(typeof(HealthManager), "hp");
        initHpField = AccessTools.Field(typeof(HealthManager), "initHp");

        var harmony = new Harmony(PluginGuid);
        Patch(harmony, typeof(HeroController), "TakeDamage", "ScaleEnemyDamage", true);
        Patch(harmony, typeof(HealthManager), "OnAwake", "ScaleEnemyHealth", false);

        int patchCount = CountOwnedPatches(
            AccessTools.Method(typeof(HeroController), "TakeDamage"),
            AccessTools.Method(typeof(HealthManager), "OnAwake"));

        Logger.LogInfo("Loaded. Enemy damage +" + enemyDamageBonus.Value + ", enemy HP x" + enemyHealthMultiplier.Value + ". Patches applied: " + patchCount);
        WriteMarker("loaded; damage +" + enemyDamageBonus.Value + "; hp x" + enemyHealthMultiplier.Value + "; patches applied: " + patchCount);
    }

    private static void Patch(Harmony harmony, Type type, string methodName, string patchName, bool prefix)
    {
        MethodInfo target = AccessTools.Method(type, methodName);
        MethodInfo patch = typeof(CodexEnemyEnhancerPlugin).GetMethod(patchName, BindingFlags.NonPublic | BindingFlags.Static);
        if (target == null || patch == null)
        {
            if (log != null)
            {
                log.LogWarning("Patch target missing: " + type.FullName + "." + methodName);
            }
            return;
        }

        if (prefix)
        {
            harmony.Patch(target, prefix: new HarmonyMethod(patch));
        }
        else
        {
            harmony.Patch(target, postfix: new HarmonyMethod(patch));
        }
    }

    private static void ScaleEnemyDamage(ref int damageAmount, GlobalEnums.HazardType hazardType)
    {
        int bonus = enemyDamageBonus.Value;
        if (bonus <= 0 || damageAmount <= 0 || hazardType != GlobalEnums.HazardType.ENEMY)
        {
            return;
        }

        damageAmount = Math.Max(1, damageAmount + bonus);
    }

    private static void ScaleEnemyHealth(HealthManager __instance, bool __result)
    {
        if (!__result || __instance == null || hpField == null || initHpField == null)
        {
            return;
        }

        float multiplier = enemyHealthMultiplier.Value;
        if (multiplier <= 1.0f)
        {
            return;
        }

        if (!scaleHealthManagersThatForwardDamage.Value && __instance.SendDamageTo != null)
        {
            return;
        }

        int instanceId = __instance.GetInstanceID();
        if (scaledHealthManagers.Contains(instanceId))
        {
            return;
        }

        int originalMaxHp = (int)initHpField.GetValue(__instance);
        int originalHp = (int)hpField.GetValue(__instance);
        if (originalMaxHp <= 0 || originalHp <= 0)
        {
            return;
        }

        int scaledMaxHp = Math.Max(originalMaxHp, (int)Math.Ceiling(originalMaxHp * multiplier));
        int scaledHp = Math.Max(originalHp, (int)Math.Ceiling(originalHp * multiplier));
        initHpField.SetValue(__instance, scaledMaxHp);
        hpField.SetValue(__instance, scaledHp);
        scaledHealthManagers.Add(instanceId);
    }

    private static int CountOwnedPatches(params MethodBase[] targets)
    {
        int count = 0;
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null)
            {
                continue;
            }

            var info = Harmony.GetPatchInfo(targets[i]);
            if (info == null)
            {
                continue;
            }

            count += CountOwnedPatchList(info.Prefixes);
            count += CountOwnedPatchList(info.Postfixes);
        }

        return count;
    }

    private static int CountOwnedPatchList(IEnumerable<Patch> patches)
    {
        int count = 0;
        foreach (var patch in patches)
        {
            if (patch.owner == PluginGuid)
            {
                count++;
            }
        }

        return count;
    }

    private static void WriteMarker(string state)
    {
        try
        {
            File.WriteAllText(Path.Combine(Paths.PluginPath, "CodexEnemyEnhancer.loaded.txt"), DateTime.Now.ToString("s") + " " + state);
        }
        catch
        {
            // Marker creation is only for install verification.
        }
    }
}
