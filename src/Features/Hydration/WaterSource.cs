using System;
using RWCustom;
using UnityEngine;
using Pom;

namespace Deadlands.Hydration;

public class WaterSource : UpdatableAndDeletable
{
    private const float REGEN_RATE = 0.005f;

    private static readonly IntVector2 DEFAULT_SIZE = new(10, 4);

    private readonly PlacedObject _pObj;

    public WaterSource(Room room, PlacedObject placedObject)
    {
        this.room = room;
        _pObj = placedObject;
    }

    public static void Register()
    {
        Pom.Pom.RegisterFullyManagedObjectType(
            new Pom.Pom.ManagedField[]
            {
                new Pom.Pom.IntVector2Field(
                    "Size",
                    DEFAULT_SIZE,
                    Pom.Pom.IntVector2Field.IntVectorReprType.rect)
            },
            typeof(WaterSource),
            "WaterSource",
            "Hydration System"
        );
    }

    private FloatRect GetZone()
    {
        IntVector2 size = DEFAULT_SIZE;

        if (_pObj.data is Pom.Pom.ManagedData md)
            size = md.GetValue<IntVector2>("Size");

        float px = size.x * 20f;
        float py = size.y * 20f;

        return new FloatRect(
            Mathf.Min(_pObj.pos.x, _pObj.pos.x + px),
            Mathf.Min(_pObj.pos.y, _pObj.pos.y + py),
            Mathf.Max(_pObj.pos.x, _pObj.pos.x + px),
            Mathf.Max(_pObj.pos.y, _pObj.pos.y + py)
        );
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (room == null) return;

        FloatRect zone = GetZone();

        for (int i = 0; i < room.physicalObjects.Length; i++)
        {
            for (int j = 0; j < room.physicalObjects[i].Count; j++)
            {
                if (room.physicalObjects[i][j] is Player player
                    && player.abstractCreature != null
                    && zone.Vector2Inside(player.mainBodyChunk.pos))
                {
                    HydrationData hd = HydrationData.Get(player.abstractCreature);
                    hd.hydrationLevel = Math.Min(1f, hd.hydrationLevel + REGEN_RATE);
                }
            }
        }
    }
}
