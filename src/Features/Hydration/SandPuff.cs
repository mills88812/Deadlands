using UnityEngine;
using Random = UnityEngine.Random;

namespace Deadlands.Hydration;

public class SandPuff : CosmeticSprite
{
    private float _life;
    private float _lastLife;
    private readonly float _lifeTime;
    private readonly float _size;

    public SandPuff(Vector2 pos, float size)
    {
        this.pos  = pos;
        lastPos   = pos;
        _size     = size;
        _life     = 1f;
        _lastLife = 1f;
        _lifeTime = Mathf.Lerp(40f, 120f, Random.value) * Mathf.Lerp(0.5f, 1.5f, size);
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        pos.y    += 0.5f;
        pos.x    += 0.25f;
        _lastLife = _life;
        _life    -= 1f / _lifeTime;
        if (_lastLife < 0f)
            Destroy();
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites    = new FSprite[1];
        sLeaser.sprites[0] = new FSprite("Futile_White", true);
        sLeaser.sprites[0].shader = rCam.game.rainWorld.Shaders["Spores"];
        AddToContainer(sLeaser, rCam, null);
    }

    public override void DrawSprites(
        RoomCamera.SpriteLeaser sLeaser,
        RoomCamera rCam,
        float timeStacker,
        Vector2 camPos)
    {
        sLeaser.sprites[0].x     = Mathf.Lerp(lastPos.x, pos.x, timeStacker) - camPos.x;
        sLeaser.sprites[0].y     = Mathf.Lerp(lastPos.y, pos.y, timeStacker) - camPos.y;
        sLeaser.sprites[0].scale = 10f
            * Mathf.Pow(1f - Mathf.Lerp(_lastLife, _life, timeStacker), 0.35f)
            * Mathf.Lerp(0.5f, 1.5f, _size);
        sLeaser.sprites[0].alpha = Mathf.Lerp(_lastLife, _life, timeStacker);
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
    }

    public override void ApplyPalette(
        RoomCamera.SpriteLeaser sLeaser,
        RoomCamera rCam,
        RoomPalette palette)
    {
        sLeaser.sprites[0].color = palette.texture.GetPixel(9, 5);
        base.ApplyPalette(sLeaser, rCam, palette);
    }

    public override void AddToContainer(
        RoomCamera.SpriteLeaser sLeaser,
        RoomCamera rCam,
        FContainer newContainer)
    {
        sLeaser.sprites[0].RemoveFromContainer();
        rCam.ReturnFContainer("Background").AddChild(sLeaser.sprites[0]);
    }
}
