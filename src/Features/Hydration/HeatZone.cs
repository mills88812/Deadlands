using UnityEngine;
using Pom;

namespace Deadlands.Hydration;

public class HeatZone : UpdatableAndDeletable
{
    private static readonly Vector2 DEFAULT_SIZE = new Vector2(200f, 80f);

    private readonly PlacedObject _pObj;

    public HeatZone(Room room, PlacedObject placedObject)
    {
        this.room = room;
        _pObj = placedObject;
    }

    public static void Register()
    {
        Pom.Pom.RegisterFullyManagedObjectType(
            new Pom.Pom.ManagedField[]
            {
                new Pom.Pom.Vector2Field(
                    "Size",
                    DEFAULT_SIZE,
                    Pom.Pom.Vector2Field.VectorReprType.rect,
                    "Zone Size"),

                new Pom.Pom.FloatField(
                    "HeatLevel",
                    0f, 5f,
                    1f,
                    0.25f,
                    Pom.Pom.ManagedFieldWithPanel.ControlType.slider,
                    "Heat Level")
            },
            typeof(HeatZone),
            "HeatZone",
            "Hydration System"
        );
    }

    private FloatRect GetZone()
    {
        Vector2 size = DEFAULT_SIZE;
        if (_pObj.data is Pom.Pom.ManagedData md)
            size = md.GetValue<Vector2>("Size");

        return new FloatRect(
            _pObj.pos.x - size.x / 2f,
            _pObj.pos.y - size.y / 2f,
            _pObj.pos.x + size.x / 2f,
            _pObj.pos.y + size.y / 2f
        );
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (room == null) return;
        if (!(_pObj.data is Pom.Pom.ManagedData md)) return;

        float level = md.GetValue<float>("HeatLevel");
        if (level <= 0f) return;

        FloatRect zone = GetZone();

        for (int i = 0; i < room.physicalObjects.Length; i++)
            for (int j = 0; j < room.physicalObjects[i].Count; j++)
                if (room.physicalObjects[i][j] is Player p && p.abstractCreature != null
                    && zone.Vector2Inside(p.mainBodyChunk.pos))
                {
                    HydrationData hd = HydrationData.Get(p.abstractCreature);
                    hd.pendingHeatLevel = UnityEngine.Mathf.Max(hd.pendingHeatLevel, level);
                }
    }
}
