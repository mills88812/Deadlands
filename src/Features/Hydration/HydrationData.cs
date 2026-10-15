using System.Runtime.CompilerServices;

namespace Deadlands.Hydration;

public class HydrationData
{
    public float hydrationLevel = 1f;

    public float lastHydrationLevel = 1f;

    public float pendingHeatLevel = 0f;

    public float dehydrationTime = 0f;

    public float origRunSpeed      = float.NaN;
    public float origPoleClimb     = float.NaN;
    public float origCorridorClimb = float.NaN;

    private static readonly ConditionalWeakTable<AbstractCreature, HydrationData> _table
        = new ConditionalWeakTable<AbstractCreature, HydrationData>();

    public static HydrationData Get(AbstractCreature creature)
        => _table.GetOrCreateValue(creature);

    public static bool TryGet(AbstractCreature creature, out HydrationData data)
        => _table.TryGetValue(creature, out data);
}
