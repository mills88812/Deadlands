using Deadlands.Creatures.Buzzard;
using Deadlands.Creatures.SaltWorm;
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
        BuzzardHooks.Apply();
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
        #region Buzzard

        CreatureTemplate creatureTemplate = StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.Vulture);

        if (creatureTemplate == null)
        {
            Debug.Log("Ancestor not found!");
        }

        list2.Add(new TileTypeResistance(AItile.Accessibility.Air, 1f, PathCost.Legality.Allowed));
        list2.Add(new TileTypeResistance(AItile.Accessibility.OffScreen, 1f, PathCost.Legality.Allowed));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.Standard, 1f, PathCost.Legality.Allowed));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.OutsideRoom, 1f, PathCost.Legality.Allowed));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.SkyHighway, 1f, PathCost.Legality.Allowed));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.OffScreenMovement, 1f, PathCost.Legality.Allowed));
        list3.Add(new TileConnectionResistance(MovementConnection.MovementType.SideHighway, 10f, PathCost.Legality.Allowed));
        CreatureTemplate template = new CreatureTemplate(DLCreature.Buzzard, creatureTemplate, list2, list3, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Ignores, 0f));
        template.baseDamageResistance = 9.5f;
        template.baseStunResistance = 7f;
        template.abstractedLaziness = 9;
        template.AI = true;
        template.requireAImap = true;
        template.canSwim = false;
        template.canFly = true;
        template.doPreBakedPathing = false;
        template.preBakedPathingAncestor = creatureTemplate;
        template.offScreenSpeed = 2.5f;
        template.bodySize = 5f;
        template.grasps = 1;
        template.stowFoodInDen = true;
        template.shortcutSegments = 5;
        template.visualRadius = 7000f;
        template.movementBasedVision = 0.4f;
        template.waterVision = 0.8f;
        template.throughSurfaceVision = 0.8f;
        template.hibernateOffScreen = true;
        template.dangerousToPlayer = 0.7f;
        template.meatPoints = 13;
        template.communityInfluence = 0.25f;
        template.socialMemory = true;
        template.waterRelationship = CreatureTemplate.WaterRelationship.AirAndSurface;
        template.jumpAction = "Fly";
        template.pickupAction = "Ensnare";
        template.throwAction = "Release";
        list2.Clear();
        list3.Clear();

        StaticWorld.creatureTemplates[DLCreature.Buzzard.Index] = template;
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
        #region Buzzard
        StaticWorld.EstablishRelationship(DLCreature.Buzzard, CreatureTemplate.Type.GreenLizard, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Eats, 0.55f));
        StaticWorld.EstablishRelationship(DLCreature.Buzzard, CreatureTemplate.Type.RedCentipede, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Eats, 0.55f));
        StaticWorld.EstablishRelationship(CreatureTemplate.Type.RedLizard, DLCreature.Buzzard, new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Attacks, 0.4f));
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

        if (s.Equals("buzzard", StringComparison.OrdinalIgnoreCase))
        {
            return DLCreature.Buzzard;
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

        if (creatureTemplate.type == DLCreature.Buzzard && creatureTemplate.TopAncestor().type == CreatureTemplate.Type.Vulture)
        {
            self.state = new Vulture.VultureState(self);
        }
        if (creatureTemplate.type == DLCreature.SaltWorm && creatureTemplate.TopAncestor().type == CreatureTemplate.Type.Centipede)
        {
            self.state = new Centipede.CentipedeState(self);
        }

        // Creature Abstract AI

        if (creatureTemplate.AI)
        {
            if (creatureTemplate.type == DLCreature.Buzzard)
            {
                self.abstractAI = new VultureAbstractAI(world, self);
            }

            bool setDenPos = pos.abstractNode > -1 && pos.abstractNode < self.Room.nodes.Length
                && self.Room.nodes[pos.abstractNode].type == AbstractRoomNode.Type.Den && !pos.TileDefined;

            if (setDenPos)
            {
                self.abstractAI.denPosition = pos;
            }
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
                if (abstractCreature.creatureTemplate.TopAncestor().type == DLCreature.Buzzard)
                {
                    abstractCreature.realizedCreature = new Vulture(abstractCreature, abstractCreature.world);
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
        if (self.creatureTemplate.type == DLCreature.Buzzard)
        {
            self.abstractAI.RealAI = new BuzzardAI(self, self.world);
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
        if (type == DLCreature.Buzzard)
        {
            self.name = "Buzzard";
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
        if (iconData.critType == DLCreature.Buzzard)
        {
            return "Kill_Buzzard";
        }
        if (iconData.critType == DLCreature.SaltWorm)
        {
            return "Kill_Centipede3";
        }
        return orig(iconData);
    }

    private static Color OnCreatureSymbolColorOfCreature(On.CreatureSymbol.orig_ColorOfCreature orig, IconSymbol.IconSymbolData iconData)
    {
        if (iconData.critType == DLCreature.Buzzard)
        {
            return new Color(0.897f, 0.385f, 0.464f);
        }
        return orig(iconData);
    }

    #endregion
}