using EffExt;

namespace Deadlands.Hydration;

public class Heat : UpdatableAndDeletable
{
    public static void Startup()
    {
        new EffectDefinitionBuilder("Heat")
            .AddFloatField("HeatLevel", 0f, 5f, 0.25f, 0f, "Heat Level")
            .SetUADFactory((room, data, firstTimeRealized) => new Heat(room, data))
            .Register();
    }

    private readonly EffectExtraData _data;

    public Heat(Room room, EffectExtraData data)
    {
        this.room = room;
        _data = data;
    }

    public float HeatLevel => _data.GetFloat("HeatLevel");

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (room == null) return;

        float level = HeatLevel;
        if (level <= 0f) return;

        for (int i = 0; i < room.physicalObjects.Length; i++)
            for (int j = 0; j < room.physicalObjects[i].Count; j++)
                if (room.physicalObjects[i][j] is Player p && p.abstractCreature != null)
                {
                    HydrationData hd = HydrationData.Get(p.abstractCreature);
                    hd.pendingHeatLevel = UnityEngine.Mathf.Max(hd.pendingHeatLevel, level);
                }
    }
}
