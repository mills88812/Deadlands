using UnityEngine;

namespace Deadlands.Hydration;

public class SandstormHeatEffect : UpdatableAndDeletable
{
    private const float EQUIV_MIN       = 0.5f;
    private const float EQUIV_MID       = 2.0f;
    private const float EQUIV_POSTCYCLE = 5.0f;

    public SandstormHeatEffect(Room room)
    {
        this.room = room;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (room?.game?.world?.rainCycle == null) return;

        var   rc   = room.game.world.rainCycle;
        float prog = rc.CycleProgression;
        bool  post = rc.TimeUntilRain <= 0;

        float equivLevel = post
            ? EQUIV_POSTCYCLE
            : Mathf.Lerp(EQUIV_MIN, EQUIV_MID, prog);

        for (int i = 0; i < room.physicalObjects.Length; i++)
            for (int j = 0; j < room.physicalObjects[i].Count; j++)
                if (room.physicalObjects[i][j] is Player p && p.abstractCreature != null)
                {
                    HydrationData hd = HydrationData.Get(p.abstractCreature);
                    hd.pendingHeatLevel = Mathf.Max(hd.pendingHeatLevel, equivLevel);
                }
    }
}
