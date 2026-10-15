using HUD;
using UnityEngine;

namespace Deadlands.Hydration;

public static class HydrationHooks
{
    public static void Apply()
    {
        Plugin.Logger.LogInfo("HydrationSystem: OnEnable start");

        try { Heat.Startup();           Plugin.Logger.LogInfo("HydrationSystem: Heat.Startup OK"); }
        catch (System.Exception e) { Plugin.Logger.LogError("HydrationSystem: Heat.Startup FAILED\n" + e); }

        try { WaterSource.Register();   Plugin.Logger.LogInfo("HydrationSystem: WaterSource.Register OK"); }
        catch (System.Exception e) { Plugin.Logger.LogError("HydrationSystem: WaterSource.Register FAILED\n" + e); }

        try { HeatZone.Register();      Plugin.Logger.LogInfo("HydrationSystem: HeatZone.Register OK"); }
        catch (System.Exception e) { Plugin.Logger.LogError("HydrationSystem: HeatZone.Register FAILED\n" + e); }

        try { SandstormEnums.Register(); Plugin.Logger.LogInfo("HydrationSystem: SandstormEnums.Register OK"); }
        catch (System.Exception e) { Plugin.Logger.LogError("HydrationSystem: SandstormEnums.Register FAILED\n" + e); }

        On.PlayerState.ctor   += OnPlayerStateCtor;
        On.Player.Update      += OnPlayerUpdate;
        On.Player.ObjectEaten += OnObjectEaten;
        On.HUD.HUD.ctor       += OnHUDCtor;
        On.Room.Loaded        += OnRoomLoaded;

        Plugin.Logger.LogInfo("HydrationSystem: OnEnable complete – all hooks registered");
    }

    private static void OnPlayerStateCtor(
        On.PlayerState.orig_ctor orig,
        PlayerState self,
        AbstractCreature crit,
        int playerNumber,
        SlugcatStats.Name slugcatCharacter,
        bool isGhost)
    {
        orig(self, crit, playerNumber, slugcatCharacter, isGhost);
        HydrationData.Get(crit);
    }

    private const float MAX_DEHYDRATION_TICKS = 2400f;

    private const float BARS_PER_CYCLE_PER_LEVEL = 2f;
    private const float FALLBACK_CYCLE_LENGTH    = 4800f;

    private static void OnPlayerUpdate(On.Player.orig_Update orig, Player self, bool eu)
    {
        orig(self, eu);

        if (self.abstractCreature == null) return;

        HydrationData hd = HydrationData.Get(self.abstractCreature);

        hd.lastHydrationLevel = hd.hydrationLevel;

        if (self.sleepCounter > 0)
        {
            hd.hydrationLevel = 1f;
            RestoreStats(self, hd);
            return;
        }

        float effectiveHeat    = hd.pendingHeatLevel;
        hd.pendingHeatLevel    = 0f;

        if (effectiveHeat > 0f && self.room?.game?.world?.rainCycle != null)
        {
            var   rainCycle   = self.room.game.world.rainCycle;
            float cycleLength = rainCycle.cycleLength > 0 ? rainCycle.cycleLength : FALLBACK_CYCLE_LENGTH;

            float drain = effectiveHeat * BARS_PER_CYCLE_PER_LEVEL / cycleLength;
            hd.hydrationLevel = Mathf.Max(0f, hd.hydrationLevel - drain);
        }

        if (hd.hydrationLevel <= 0f)
            ApplyDehydration(self, hd);
        else
            RestoreStats(self, hd);
    }

    private static void ApplyDehydration(Player self, HydrationData hd)
    {
        if (float.IsNaN(hd.origRunSpeed))
        {
            hd.origRunSpeed      = self.slugcatStats.runspeedFac;
            hd.origPoleClimb     = self.slugcatStats.poleClimbSpeedFac;
            hd.origCorridorClimb = self.slugcatStats.corridorClimbSpeedFac;
        }

        hd.dehydrationTime = Mathf.Min(MAX_DEHYDRATION_TICKS, hd.dehydrationTime + 1f);
        float t = hd.dehydrationTime / MAX_DEHYDRATION_TICKS;

        self.slugcatStats.runspeedFac           = hd.origRunSpeed      * Mathf.Lerp(1f, 0.30f, t);
        self.slugcatStats.poleClimbSpeedFac     = hd.origPoleClimb     * Mathf.Lerp(1f, 0.40f, t);
        self.slugcatStats.corridorClimbSpeedFac = hd.origCorridorClimb * Mathf.Lerp(1f, 0.40f, t);

        if (t > 0.35f && UnityEngine.Random.value < (t - 0.35f) * 0.008f)
            self.Stun(Mathf.RoundToInt(25f * t));

        if (hd.dehydrationTime >= MAX_DEHYDRATION_TICKS)
            self.Die();
    }

    private static void RestoreStats(Player self, HydrationData hd)
    {
        if (!float.IsNaN(hd.origRunSpeed))
        {
            self.slugcatStats.runspeedFac           = hd.origRunSpeed;
            self.slugcatStats.poleClimbSpeedFac     = hd.origPoleClimb;
            self.slugcatStats.corridorClimbSpeedFac = hd.origCorridorClimb;
            hd.origRunSpeed = float.NaN;
        }
        hd.dehydrationTime = 0f;
    }

    private static void OnObjectEaten(
        On.Player.orig_ObjectEaten orig,
        Player self,
        IPlayerEdible edible)
    {
        orig(self, edible);

        if (self.abstractCreature == null) return;

        float gainPerPoint = SlugBaseIntegration.GetFoodHydrationGain(self, edible);
        float totalGain    = gainPerPoint * Mathf.Max(1, edible.FoodPoints);

        HydrationData hd = HydrationData.Get(self.abstractCreature);
        hd.hydrationLevel = Mathf.Min(1f, hd.hydrationLevel + totalGain);
    }

    private static void OnRoomLoaded(On.Room.orig_Loaded orig, Room self)
    {
        orig(self);

        var dt = self.roomSettings?.DangerType;
        if (dt == SandstormEnums.Sandstorm || dt == SandstormEnums.SandstormWind)
            self.AddObject(new SandstormEffect(self, hasWind: dt == SandstormEnums.SandstormWind));
        else if (dt == SandstormEnums.SandstormHeat)
            self.AddObject(new SandstormHeatEffect(self));
    }

    private static void OnHUDCtor(
        On.HUD.HUD.orig_ctor orig,
        HUD.HUD self,
        FContainer[] fContainers,
        RainWorld rainWorld,
        IOwnAHUD owner)
    {
        orig(self, fContainers, rainWorld, owner);

        if (owner is Player)
        {
            self.parts.Add(new HydrationBar(self, fContainers[1]));
        }
    }
}
