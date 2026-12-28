using Random = UnityEngine.Random;

namespace LizardCosmetics;

public class TailTipGlow : Template
{
    public int bumps;

    public float spineLength;

    public float sizeSkewExponent;

    public float sizeRangeMin;

    public float sizeRangeMax;

    public bool coloredHawk;

    internal Room room;

    internal TailSegment tailtip;

    public LightSource light;

    public Lizard owner;

    public TailTipGlow(LizardGraphics lGraphics, int startSprite)
        : base(lGraphics, startSprite)
    {
        owner = lGraphics.lizard;
        coloredHawk = Random.value < 0.5f;
        spritesOverlap = SpritesOverlap.BehindHead;
        float num;
        if (coloredHawk)
        {
            num = Mathf.Lerp(3f, 8f, Mathf.Pow(Random.value, 0.7f));
            spineLength = Mathf.Lerp(1f, 1f, Random.value) * lGraphics.tailLength;
            sizeRangeMin = Mathf.Lerp(1f, 1f, Random.value);
            sizeRangeMax = Mathf.Lerp(sizeRangeMin, 0.5f, Mathf.Pow(Random.value, 0.5f));
        }
        else
        {
            num = Mathf.Lerp(6f, 12f, Mathf.Pow(Random.value, 0.5f));
            spineLength = Mathf.Lerp(1f, 1f, Random.value) * lGraphics.tailLength;
            sizeRangeMin = Mathf.Lerp(1f, 1f, Mathf.Pow(Random.value, 0.5f));
            sizeRangeMax = Mathf.Lerp(sizeRangeMin, 1f, Random.value);
        }

        sizeSkewExponent = Mathf.Lerp(0.1f, 0.7f, Random.value);
        bumps = (int)(spineLength / 4);
        numberOfSprites = 1;


    }

    public override void Update()
    {
        float lightMode = 0;
        if (owner.animation == Lizard.Animation.ThreatReSpotted || owner.animation == Lizard.Animation.PreyReSpotted || owner.animation == Lizard.Animation.PreySpotted || owner.animation == Lizard.Animation.FightingStance || owner.animation == Lizard.Animation.ThreatSpotted)
        {
            lightMode += 140;
        }
        if (owner.animation == Lizard.Animation.HearSound)
        {
            lightMode += 100;
        }
        if (owner.Stunned)
        {

            lightMode -= 10;

        }
        if (owner.dead)
        {

            lightMode -= 100;
        }

        if (!owner.dead)
        {

            lightMode = Mathf.Lerp(lightMode, 5f, 1f / 20f);

        }
        if (lGraphics.lightSource != null)
        {
            lGraphics.lightSource.stayAlive = true;
            lGraphics.lightSource.setPos = lGraphics.head.pos;
            lGraphics.lightSource.setRad = Mathf.Lerp(Mathf.Lerp(160f, 560f, lightMode * (100f + lGraphics.flicker)), (lightMode) + 200f, 800f);
            lGraphics.lightSource.setAlpha = Mathf.Lerp(Mathf.Lerp(0.8f, 0.3f, lightMode), 2f, Custom.SCurve(1f, 0.3f) * 0.5f) * 0.9f * (1f + lGraphics.flicker * 0.4f);
            lGraphics.lightSource.color = Custom.HSL2RGB(Custom.WrappedRandomVariation(.06f, .03f, .66f), 1f, Custom.ClampedRandomVariation(0.6f, .03f, 0.9f));
            if (lGraphics.lightSource.slatedForDeletetion || owner.room.Darkness(lGraphics.head.pos) == 0f)
            {
                lGraphics.lightSource = null;
            }
        }
        else if (owner.room.Darkness(lGraphics.head.pos) > 0f)
        {
            lGraphics.lightSource = new LightSource(lGraphics.head.pos, false, new Color(1f, 1f, 1f), lGraphics.lizard);
            lGraphics.lightSource.requireUpKeep = true;
            owner.room.AddObject(lGraphics.lightSource);
        }

        for (int num99 = 0; num99 < lGraphics.tail.Length; num99++)
        {

            if (light != null)
            {
                light.stayAlive = true;
                light.setPos = lGraphics.tail[4].pos;
                light.setRad = Mathf.Lerp(Mathf.Lerp(160f, 560f, lightMode / 3 * (100f + lGraphics.flicker)), (lightMode / 3) + 200f, 800f);
                light.setAlpha = Mathf.Lerp(Mathf.Lerp(0.8f, 0.3f, lightMode / 3), 2f, Custom.SCurve(1f, 0.3f) * 0.5f) * 0.9f * (1f + lGraphics.flicker * 0.4f);
                if (light.slatedForDeletetion || owner.room.Darkness(lGraphics.tail[4].pos) == 0f)
                {
                    light = null;
                }
                else if (owner.animation == Lizard.Animation.ThreatReSpotted || owner.Stunned || owner.animation == Lizard.Animation.ThreatSpotted)
                {
                    light.color = new Color(Random.value, Random.value, Random.value);
                }
                else if (owner.animation == Lizard.Animation.FightingStance)
                {
                    light.color = new Color(1f, 0f, 0f);
                }
                else light.color = Custom.HSL2RGB(Custom.WrappedRandomVariation(.06f, .03f, .66f), 1f, Custom.ClampedRandomVariation(0.6f, .03f, 0.9f));
            }
            else if (owner.room.Darkness(lGraphics.tail[4].pos) > 0f)
            {
                light = new LightSource(lGraphics.tail[4].pos, false, new Color(1f, 1f, 1f), lGraphics.lizard);
                light.requireUpKeep = true;
                owner.room.AddObject(light);
            }
        }
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        for (int num = startSprite + numberOfSprites - 1; num >= startSprite; num--)
        {
            float num2 = Mathf.InverseLerp(startSprite, startSprite + numberOfSprites - 1, num);
            sLeaser.sprites[num] = new FSprite("DangleFruit0A");
            sLeaser.sprites[num].scale = Mathf.Lerp(sizeRangeMin, sizeRangeMax, Mathf.Lerp(Mathf.Sin(Mathf.Pow(num2, sizeSkewExponent) * (float)Math.PI), 1f, (num2 < 0.5f) ? 1f : 0f));
            sLeaser.sprites[num].anchorY = 0.15f;
        }
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        for (int num = startSprite + numberOfSprites - 1; num >= startSprite; num--)
        {
            float num2 = Mathf.Lerp(startSprite, startSprite + numberOfSprites - 1, num);
            float num3 = Mathf.Lerp(0.05f, spineLength / lGraphics.tailLength, num2);
            LizardGraphics.LizardSpineData lizardSpineData = lGraphics.SpinePosition(num3, timeStacker);
            Vector2 vector = lizardSpineData.pos;
            Vector2 a2 = Custom.PerpendicularVector(vector);
            Vector2 vector2 = Custom.DegToVec(num2 + (-40f));
            Vector2 vector3 = lizardSpineData.pos + a2 * vector2.x;
            sLeaser.sprites[num].x = vector3.x - camPos.x;
            sLeaser.sprites[num].y = vector3.y - camPos.y;
            sLeaser.sprites[num].rotation = Custom.VecToDeg(Vector2.Lerp(lizardSpineData.perp * lizardSpineData.depthRotation, lizardSpineData.dir * (float)((num == 1) ? -1 : 1), num2));

            if (lGraphics.lizard.animation == Lizard.Animation.ThreatReSpotted || lGraphics.lizard.Stunned || lGraphics.lizard.animation == Lizard.Animation.ThreatSpotted)
            {
                sLeaser.sprites[num].color = new Color(Random.value, Random.value, Random.value);
            }
            else if (owner.animation == Lizard.Animation.FightingStance)
            {

                sLeaser.sprites[num].color = new Color(1f, 0f, 0f);
            }
            else sLeaser.sprites[num].color = lGraphics.lizard.effectColor;
        }
    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        if (!coloredHawk)
        {
            for (int i = startSprite; i < startSprite + numberOfSprites; i++)
            {
                float f = Mathf.Lerp(0.05f, spineLength / lGraphics.tailLength, Mathf.InverseLerp(startSprite, startSprite + numberOfSprites - 1, i));
                sLeaser.sprites[i].color = lGraphics.BodyColor(f);
            }
        }
    }
}