using System.Collections.Generic;
using Watcher;

namespace Deadlands.Hooks;

internal class CreatureHooks
{
    // Hooks covering various aspects of the game involving creatures as well as individuals.

    // Whenever you add a new creature make sure you add it to all of the AbstractCreature and CreatureTemplate hooks like I've done.
    // self is not necessary if you're using a mod which does self for you such as Fisob or Lizard Customizer, in short, do what you need to do.

    // Make sure your thuroughly review any addidtions you make to prevent conflicts and ensure everything fits and works properly.

    // From a design perspective consider how a creature will adapt and survive in an enviornment with as big of a contrast to Rain World as the Deadlands
    // rather than just how it'll eat the player. Follow the same principles Rain World was built upon where every creature has the same agency as the player.

    // Deadlands Creatures

    // Buzzard: Vulture varient that is faster, slimmer and very aggressive and persistant.
    //          Primarally a scavenger but will persue living food and won't give up without a fight. Might be able to pick up and use spears and rocks too.
    // Iguana: 
    // Brown Lizard: 
    // Glow Lizard: 
    // SpinePlant: Monsterkelp like plant that uses a harpoon similar to a king vulture.
    //          If damaged critically it will eject its spines peircing most creatures nearby and dealing damage.
    //          This creature is not a varient of the MonsterKelp but is pretty similar so it uses its own code for everything.
    public static void Apply()
    {
        // Static World

        On.StaticWorld.InitCustomTemplates += OnInitCustomTemplates;
        On.StaticWorld.InitStaticWorld += OnInitStaticWorld;

        // WorldLoader

        On.WorldLoader.CreatureTypeFromString += OnCreatureTypeFromString;

        // AbstractCreature

        On.AbstractCreature.InitiateAI += OnInitiateAI;
        On.AbstractCreature.ctor += OnAbstractCreatureCtor;
        On.AbstractCreature.Update += OnAbstractCreatureUpdate;

        //IL.AbstractCreature.ctor += ILAbstractCreatureCtor;
        IL.AbstractCreature.Realize += ILRealize;

        // CreatureTemplate

        On.CreatureTemplate.ctor_Type_CreatureTemplate_List1_List1_Relationship += OnCreatureTemplateCtor;

        // CreatureSymbol

        On.CreatureSymbol.SpriteNameOfCreature += OnCreatureSymbolSpriteNameOfCreature;
        On.CreatureSymbol.ColorOfCreature += OnCreatureSymbolColorOfCreature;

        // Additional Debug

        // Creature Specific Hooks
        GlowLizardHook.Apply();
        SaltWormHooks.Apply();
        //SpinePlantHooks.Apply();
    }

    #region StaticWorld
    private static void OnInitCustomTemplates(On.StaticWorld.orig_InitCustomTemplates orig)
    {
        orig();

        List<TileTypeResistance> list2 = new();
        List<TileConnectionResistance> list3 = new();

        // Populate with CreatureTemplates for any creatures you're adding manually
        #region GlowLizard
        CreatureTemplate Glow = StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.LizardTemplate);

        if (Glow == null)
        {
            Debug.Log("Ancestor not found!");
        }
        list2.Add(new TileTypeResistance(AItile.Accessibility.Air, 0f, PathCost.Legality.Allowed));
        list2.Add(new TileTypeResistance(AItile.Accessibility.OffScreen, 0f, PathCost.Legality.IllegalTile));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.Standard, 1f, PathCost.Legality.Allowed));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.OutsideRoom, 1f, PathCost.Legality.Allowed));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.SkyHighway, 0f, PathCost.Legality.Allowed));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.OffScreenMovement, 0f, PathCost.Legality.Allowed));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.SideHighway, 0f, PathCost.Legality.IllegalTile));
        CreatureTemplate creatureTemplate5 = LizardBreeds.BreedTemplate(CreatureTemplate.Type.BlueLizard, Glow, null, null, null);
        CreatureTemplate template4 = LizardBreeds.BreedTemplate(CreatureTemplate.Type.BlueLizard, Glow, creatureTemplate5, null, null);
        LizardBreedParams breedParams3 = ((LizardBreedParams)template4.breedParameters)!;
        template4.type = DLCreature.GlowLizard;
        breedParams3.template = DLCreature.GlowLizard;
        breedParams3.toughness = .5f;
        breedParams3.stunToughness = .1f;
        breedParams3.tamingDifficulty = 0.01f; //0f
        template4.baseDamageResistance = breedParams3.toughness * 2f;
        template4.baseStunResistance = breedParams3.stunToughness;
        template4.AI = true;
        template4.usesCreatureHoles = true;
        template4.usesNPCTransportation = true;
        template4.usesRegionTransportation = true;
        template4.doPreBakedPathing = false;
        template4.requireAImap = true;
        template4.preBakedPathingAncestor = Glow;
        template4.stowFoodInDen = true;
        template4.shortcutSegments = 3;
        template4.visualRadius = 1400f;
        breedParams3.perfectVisionAngle = 0.83f;
        breedParams3.periferalVisionAngle = -0.6f;
        breedParams3.framesBetweenLookFocusChange = 130;
        template4.movementBasedVision = 0.3f;
        template4.waterVision = 0.25f;
        template4.throughSurfaceVision = 0.55f;
        template4.dangerousToPlayer = 0.05f;
        breedParams3.aggressionCurveExponent = 0.4f;
        template4.meatPoints = 2;
        template4.waterRelationship = CreatureTemplate.WaterRelationship.AirAndSurface;
        template4.throwAction = "Spit";
        breedParams3.baseSpeed = 4.1f; //5.1f
        breedParams3.terrainSpeeds[1] = new(1f, 1f, 1f, 1f); // Floor
        breedParams3.terrainSpeeds[3] = new(1.20f, 1f, 0.8f, 1f); // Corridor
        breedParams3.terrainSpeeds[4] = new(1.1f, 1f, 0.75f, 1f); // Climb (poles)
        breedParams3.terrainSpeeds[5] = new(.91f, 1f, 1f, 1f); // Wall
        breedParams3.terrainSpeeds[6] = new(0f, 1f, 1f, 1f); // Ceiling 
        breedParams3.standardColor = new(1f, .29f, .11f);
        breedParams3.headSize = 0.9f;
        breedParams3.headShieldAngle = 100f;
        breedParams3.neckStiffness = 0.2f;
        breedParams3.headGraphics = new int[]
        {
                       0,
                       0,
                       0,
                       0,
                       1
        };
        breedParams3.jawOpenAngle = 80f;
        breedParams3.jawOpenLowerJawFac = .67f;
        breedParams3.jawOpenMoveJawsApart = 23f;
        breedParams3.biteDominance = .15f;
        breedParams3.getFreeBiteChance = .65f;
        breedParams3.biteHomingSpeed = 4.6f;
        breedParams3.biteRadBonus = 0f;
        breedParams3.biteInFront = 15f;
        breedParams3.biteDelay = 18;
        breedParams3.attemptBiteRadius = 80f;
        breedParams3.biteChance = .31f;
        breedParams3.biteDamageChance = .25f; //.65f
        breedParams3.biteDamage = 0.18f;
        breedParams3.tailSegments = 5; //4
        breedParams3.tailStiffness = 20f;
        breedParams3.tailStiffnessDecline = .2f;
        breedParams3.tailLengthFactor = 1.80f;
        breedParams3.tailColorationStart = .8f;
        breedParams3.tailColorationExponent = 2f;
        //breedParams3.bodyLengthFac = 1f;
        //breedParams3.bodyRadFac = 1f;
        breedParams3.bodySizeFac = .8f; //0.74f
        breedParams3.bodyMass = 1f; //1.4f
        breedParams3.bodyStiffnes = .32f;
        breedParams3.swimSpeed = .3f;
        breedParams3.wiggleDelay = 7;
        breedParams3.wiggleSpeed = .8f;
        breedParams3.maxMusclePower = 9f;
        breedParams3.floorLeverage = .25f;
        breedParams3.walkBob = 4f; //9f
        breedParams3.regainFootingCounter = 4; //70
        breedParams3.legPairDisplacement = .8f;
        breedParams3.limbGripDelay = 1; //3
        breedParams3.limbQuickness = .8f;
        breedParams3.limbSpeed = 8f;
        breedParams3.noGripSpeed = .1f;
        breedParams3.feetDown = .2f;
        breedParams3.liftFeet = .6f;
        breedParams3.stepLength = .8f; //.8f
        breedParams3.limbThickness = 1f;
        breedParams3.limbSize = .7f; //.9f
        breedParams3.canExitLounge = true;
        breedParams3.canExitLoungeWarmUp = false;
        breedParams3.findLoungeDirection = .5f;
        breedParams3.preLoungeCrouch = 25;
        breedParams3.preLoungeCrouchMovement = -.7f;
        breedParams3.loungePropulsionFrames = 5;
        breedParams3.loungeMaximumFrames = 24;
        breedParams3.loungeJumpyness = .5f;
        breedParams3.loungeDelay = 90;
        breedParams3.riskOfDoubleLoungeDelay = .4f;
        breedParams3.postLoungeStun = 20;
        breedParams3.loungeDistance = 60f;
        breedParams3.loungeTendensy = .1f;
        breedParams3.loungeSpeed = 3.1f;
        breedParams3.tongueAttackRange = 180f;
        template4.wormGrassImmune = true;
        list2.Clear();
        list3.Clear();
        StaticWorld.creatureTemplates[DLCreature.GlowLizard.Index] = template4;
        #endregion

        #region SaltWorm

        CreatureTemplate creatureTemplate15 = StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.Centipede);

        if (creatureTemplate15 == null)
        {
            Debug.Log("Ancestor not found!");
        }

        CreatureTemplate saltWorm = new CreatureTemplate(DLCreature.SaltWorm, creatureTemplate15, list2, list3, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Eats, 1f));
        saltWorm.baseDamageResistance = 1f;
        saltWorm.visualRadius = 600f;
        saltWorm.communityInfluence = 0.25f;
        saltWorm.lungCapacity = 9900f;
        saltWorm.meatPoints = 1;
        saltWorm.pathingPreferencesTiles[9] = new PathCost(1f, PathCost.Legality.Allowed);
        saltWorm.shortcutColor = Color.white;
        saltWorm.shortcutSegments = 5;
        saltWorm.bodySize = 8.5f;
        saltWorm.dangerousToPlayer = 0.7f;
        saltWorm.BlizzardWanderer = false;
        saltWorm.BlizzardAdapted = false;
        saltWorm.jumpAction = "Swap Heads";
        saltWorm.pickupAction = "Grab/Smother";
        saltWorm.throwAction = "Release";
        list2.Clear();
        list3.Clear();

        StaticWorld.creatureTemplates[DLCreature.SaltWorm.Index] = saltWorm;
        #endregion

    }
    private static void OnInitStaticWorld(On.StaticWorld.orig_InitStaticWorld orig)
    {

        orig();

        // Establish Relationships here
        #region GlowLizard

        StaticWorld.EstablishRelationship(DLCreature.GlowLizard, CreatureTemplate.Type.Slugcat, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.SocialDependent, 0.5f));
        StaticWorld.EstablishRelationship(DLCreature.GlowLizard, CreatureTemplate.Type.LizardTemplate, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.AgressiveRival, 0.1f));
        StaticWorld.EstablishRelationship(DLCreature.GlowLizard, CreatureTemplate.Type.PinkLizard, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Afraid, 0.35f));
        StaticWorld.EstablishRelationship(DLCreature.GlowLizard, CreatureTemplate.Type.GreenLizard, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Afraid, 1f));

        #endregion
        #region SaltWorm
        if (ModManager.Watcher)
        {
            StaticWorld.EstablishRelationship(DLCreature.SaltWorm, WatcherEnums.CreatureTemplateType.SandGrub, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Eats, 0.2f));
            StaticWorld.EstablishRelationship(DLCreature.SaltWorm, WatcherEnums.CreatureTemplateType.BigSandGrub, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Eats, 0.2f));
        }
        #endregion
        Plugin.Logger.LogFatal("OnInitStaticWorld SaltWorm");

    }
    #endregion

    #region WorldLoader
    private static CreatureTemplate.Type OnCreatureTypeFromString(On.WorldLoader.orig_CreatureTypeFromString orig, string s)
    {
        // String Conversion Here

        if (s.Equals("glowlizard", StringComparison.OrdinalIgnoreCase))
        {
            return DLCreature.GlowLizard;
        }
        if (s.Equals("saltworm", StringComparison.OrdinalIgnoreCase))
        {
            return DLCreature.SaltWorm;
        }
        return orig(s);
    }
    #endregion

    #region AbstractCreature

    private static void OnAbstractCreatureUpdate(On.AbstractCreature.orig_Update orig, AbstractCreature self, int time)
    {
        orig(self, time);
    }

    private static void OnAbstractCreatureCtor(On.AbstractCreature.orig_ctor orig, AbstractCreature self, World world, CreatureTemplate creatureTemplate, Creature realizedCreature, WorldCoordinate pos, EntityID ID)
    {
        orig(self, world, creatureTemplate, realizedCreature, pos, ID);

        // Creature States

        if (creatureTemplate.type == DLCreature.GlowLizard && creatureTemplate.TopAncestor().type == CreatureTemplate.Type.BlueLizard)
        {
            self.state = new LizardState(self);
        }
        if (creatureTemplate.type == DLCreature.SaltWorm && creatureTemplate.TopAncestor().type == CreatureTemplate.Type.Centipede)
        {
            self.state = new Centipede.CentipedeState(self);
        }
    }



    private static void ILRealize(ILContext il)
    {
        var c = new ILCursor(il);

        if (c.TryGotoNext(MoveType.Before,
            x => x.MatchLdarg(0),
            x => x.MatchCall(typeof(AbstractCreature).GetMethod("InitiateAI"))))
        {
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Action<AbstractCreature>>((abstractCreature) =>
            {
                // Creature Realization
                if (abstractCreature.creatureTemplate.TopAncestor().type == DLCreature.GlowLizard)
                {
                    abstractCreature.realizedCreature = new Lizard(abstractCreature, abstractCreature.world);
                }
                if (abstractCreature.creatureTemplate.TopAncestor().type == DLCreature.SaltWorm)
                {
                    abstractCreature.realizedCreature = new Centipede(abstractCreature, abstractCreature.world);
                }
            });
        }

    }

    private static void OnInitiateAI(On.AbstractCreature.orig_InitiateAI orig, AbstractCreature self)
    {
        orig(self); 
        if (self.creatureTemplate.type == DLCreature.GlowLizard)
        {
            self.abstractAI.RealAI = new LizardAI(self, self.world);
        }
        if (self.creatureTemplate.type == DLCreature.SaltWorm)
        {
            self.abstractAI.RealAI = new CentipedeAI(self, self.world);
        }
    }

    #endregion

    #region CreatureTemplate

    private static void OnCreatureTemplateCtor(On.CreatureTemplate.orig_ctor_Type_CreatureTemplate_List1_List1_Relationship orig, CreatureTemplate self, CreatureTemplate.Type type, CreatureTemplate ancestor, List<TileTypeResistance> tileResistances, List<TileConnectionResistance> connectionResistances, CreatureTemplate.Relationship defaultRelationship)
    {
        // Creature Templates
        orig(self, type, ancestor, tileResistances, connectionResistances, defaultRelationship); 
        if (type == DLCreature.GlowLizard)
        {
            self.name = "GlowLizard";
        }
        if (type == DLCreature.SaltWorm)
        {
            self.name = "SaltWorm";
        }
    }

    #endregion

    #region CreatureSymbol

    private static string OnCreatureSymbolSpriteNameOfCreature(On.CreatureSymbol.orig_SpriteNameOfCreature orig, IconSymbol.IconSymbolData iconData)
    {
        if (iconData.critType == DLCreature.GlowLizard)
        {
            return "Kill_Standard_Lizard";
        }
        if (iconData.critType == DLCreature.SaltWorm)
        {
            return "Kill_Centipede3";
        }
        return orig(iconData);
    }

    private static Color OnCreatureSymbolColorOfCreature(On.CreatureSymbol.orig_ColorOfCreature orig, IconSymbol.IconSymbolData iconData)
    {
        if (iconData.critType == DLCreature.GlowLizard)
        {
            return (StaticWorld.GetCreatureTemplate(iconData.critType).breedParameters as LizardBreedParams).standardColor;
        }
        return orig(iconData);
    }

    #endregion
}