using HUD;
using RWCustom;
using UnityEngine;

namespace Deadlands.Hydration;

internal class HydrationBar : HudPart
{
    private const int   NUM_CIRCLES    = 10;
    private const float CIRCLE_SPACING = 15f;
    private const float SCALE          = 0.75f;
    private const float Y_ABOVE_FOOD   = 26f;
    private const float SHOW_THRESHOLD = 0.5f;

    private readonly HUDCircle[,] _circles;

    private float _fade     = 0f;
    private float _lastFade = 0f;
    private int   _visibleCounter = 0;

    private float _curHydration  = 1f;
    private float _lastHydration = 1f;

    private static readonly Color FILL_COLOR = new Color(0.55f, 0.78f, 1f);

    public HydrationBar(HUD.HUD hud, FContainer container) : base(hud)
    {
        _circles = new HUDCircle[NUM_CIRCLES, 2];
        for (int i = 0; i < NUM_CIRCLES; i++)
        {
            _circles[i, 0] = new HUDCircle(hud, HUDCircle.SnapToGraphic.FoodCircleA, container, 0);
            _circles[i, 1] = new HUDCircle(hud, HUDCircle.SnapToGraphic.FoodCircleB, container, 0);
            _circles[i, 1].forceColor = FILL_COLOR;
        }
    }

    private Vector2 GetBasePos()
    {
        if (hud.foodMeter != null)
            return hud.foodMeter.pos + new Vector2(0f, Y_ABOVE_FOOD);

        Vector2 safe = hud.rainWorld?.options?.SafeScreenOffset ?? Vector2.zero;
        return new Vector2(
            Mathf.Max(50f, safe.x + 5.5f),
            Mathf.Max(25f, safe.y + 17.25f) + Y_ABOVE_FOOD
        );
    }

    public override void Update()
    {
        _lastFade      = _fade;
        _lastHydration = _curHydration;

        if (hud.owner is Player player && player.abstractCreature != null
            && HydrationData.TryGet(player.abstractCreature, out HydrationData hd))
        {
            _curHydration = hd.hydrationLevel;
        }

        bool forceShow = hud.owner.RevealMap || hud.showKarmaFoodRain;

        if (_curHydration < SHOW_THRESHOLD)
            _visibleCounter = 120;

        bool shouldShow = forceShow || _visibleCounter > 0;
        if (!forceShow && _visibleCounter > 0)
            _visibleCounter--;

        _fade = shouldShow
            ? Mathf.Min(1f, _fade + 0.05f)
            : Mathf.Max(0f, _fade - 0.025f);

        for (int i = 0; i < NUM_CIRCLES; i++)
        {
            _circles[i, 0].Update();
            _circles[i, 1].Update();
        }
    }

    public override void Draw(float timeStacker)
    {
        float fade      = Mathf.Lerp(_lastFade, _fade, timeStacker);
        float hydration = Mathf.Clamp01(Mathf.Lerp(_lastHydration, _curHydration, timeStacker));

        if (fade < 0.005f)
        {
            for (int i = 0; i < NUM_CIRCLES; i++)
            {
                _circles[i, 0].fade = 0f;
                _circles[i, 1].fade = 0f;
                _circles[i, 0].Draw(timeStacker);
                _circles[i, 1].Draw(timeStacker);
            }
            return;
        }

        int   filledCount = Mathf.RoundToInt(hydration * NUM_CIRCLES);
        Vector2 basePos   = GetBasePos();

        for (int i = 0; i < NUM_CIRCLES; i++)
        {
            bool filled = i < filledCount;
            Vector2 pos = basePos + new Vector2(i * CIRCLE_SPACING, 0f);

            _circles[i, 0].pos  = pos;
            _circles[i, 0].fade = filled ? fade : fade * 0.4f;
            _circles[i, 0].Draw(timeStacker);
            _circles[i, 0].sprite.scale *= SCALE;

            _circles[i, 1].pos        = pos;
            _circles[i, 1].fade       = filled ? fade : 0f;
            _circles[i, 1].forceColor = FILL_COLOR;
            _circles[i, 1].Draw(timeStacker);
            _circles[i, 1].sprite.scale *= SCALE;
        }
    }

    public override void ClearSprites()
    {
        for (int i = 0; i < NUM_CIRCLES; i++)
        {
        }
    }
}
