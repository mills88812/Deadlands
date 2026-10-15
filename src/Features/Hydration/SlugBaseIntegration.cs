using System.Collections.Generic;
using SlugBase.Features;

namespace Deadlands.Hydration;

public static class SlugBaseIntegration
{
    public static readonly PlayerFeature<float> HydrationFoodGain =
        new PlayerFeature<float>(
            "hydration_food_gain",
            json => json.AsFloat()
        );

    public static readonly PlayerFeature<Dictionary<string, float>> HydrationPerType =
        new PlayerFeature<Dictionary<string, float>>(
            "hydration_food_gain_per_type",
            json =>
            {
                var result = new Dictionary<string, float>(System.StringComparer.OrdinalIgnoreCase);
                foreach (var kvp in json.AsObject())
                    result[kvp.Key] = kvp.Value.AsFloat();
                return result;
            }
        );

    public const float DEFAULT_FOOD_HYDRATION = 0.15f;

    public static float GetFoodHydrationGain(Player player, IPlayerEdible edible)
    {
        if (HydrationPerType.TryGet(player, out Dictionary<string, float> perType))
        {
            string typeName = edible.GetType().Name;
            if (perType.TryGetValue(typeName, out float typeGain))
                return typeGain;
        }

        if (HydrationFoodGain.TryGet(player, out float gain))
            return gain;

        return DEFAULT_FOOD_HYDRATION;
    }
}
