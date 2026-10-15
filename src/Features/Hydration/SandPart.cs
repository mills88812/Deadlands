using RWCustom;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Deadlands.Hydration;

public class SandPart : CosmeticSprite
{
    private Vector2 _lastLastPos;
    private Vector2 _dir;
    private readonly Color _col;
    private float _life;
    private readonly float _lifeTime;
    private readonly float _depth;

    private bool InPlayLayer => _depth == 0f;

    public SandPart(Vector2 pos)
    {
        this.pos      = pos;
        lastPos       = pos;
        _lastLastPos  = pos;
        vel           = Vector2.zero;
        _life         = 1f;
        _lifeTime     = Mathf.Lerp(600f, 1200f, Random.value);
        _col          = new Color(0.345f, 0.2625f, 0.239f);

        float r = Random.value;
        if (r < 0.80f)
            _depth = 0f;
        else if (r < 0.865f)
            _depth = -0.5f * Random.value;
        else
            _depth = Mathf.Pow(Random.value, 1.5f) * 3f;
    }

    public override void Update(bool eu)
    {
        vel        *= 0.99f;
        vel        += new Vector2(0.11f, Custom.LerpMap(_life, 0f, 0.5f, -0.1f, 0.05f));
        vel        += _dir * 0.8f;
        _dir        = (_dir + Custom.RNV() * 0.6f).normalized;
        _life      -= 1f / _lifeTime;
        _lastLastPos = lastPos;
        lastPos     = pos;
        pos        += vel / (_depth + 1f);

        if (InPlayLayer && room != null)
        {
            if (room.GetTile(pos).Solid)
            {
                _life -= 0.025f;
                if (!room.GetTile(lastPos).Solid)
                {
                    var firstSolid = SharedPhysics.RayTraceTilesForTerrainReturnFirstSolid(
                        room,
                        room.GetTilePosition(lastPos),
                        room.GetTilePosition(pos));

                    IntVector2 fallback = room.GetTilePosition(pos);
                    var tileRect = room.TileRect(firstSolid ?? fallback).Grow(2f);
                    var col      = Custom.RectCollision(pos, lastPos, tileRect);
                    pos          = col.GetCorner(FloatRect.CornerLabel.D);
                    const float bounce = 0.3f;

                    if      (col.GetCorner(FloatRect.CornerLabel.B).x < 0f) vel.x =  Mathf.Abs(vel.x) * bounce;
                    else if (col.GetCorner(FloatRect.CornerLabel.B).x > 0f) vel.x = -Mathf.Abs(vel.x) * bounce;
                    else if (col.GetCorner(FloatRect.CornerLabel.B).y < 0f) vel.y =  Mathf.Abs(vel.y) * bounce;
                    else if (col.GetCorner(FloatRect.CornerLabel.B).y > 0f) vel.y = -Mathf.Abs(vel.y) * bounce;
                }
                else
                {
                    pos.y = room.MiddleOfTile(pos).y + 10f;
                }
            }

            if (room.PointSubmerged(pos))
            {
                pos.y  = room.FloatWaterLevel(pos);
                _life -= 0.025f;
            }
        }

        if (_life < 0f
            || (room != null
                && Custom.VectorRectDistance(pos, room.RoomRect) > 100f
                && !room.ViewedByAnyCamera(pos, 400f)))
        {
            Destroy();
            return;
        }

        if (room != null && !room.BeingViewed)
            Destroy();
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites    = new FSprite[1];
        sLeaser.sprites[0] = new FSprite("pixel", true);

        if (_depth < 0f)
            sLeaser.sprites[0].scaleX = Custom.LerpMap(_depth, 0f, -0.5f, 1.5f, 2f);
        else if (_depth > 0f)
            sLeaser.sprites[0].scaleX = Custom.LerpMap(_depth, 0f, 5f, 1.5f, 0.1f);
        else
            sLeaser.sprites[0].scaleX = 1.5f;

        sLeaser.sprites[0].anchorY = 0f;

        if (_depth > 0f)
        {
            sLeaser.sprites[0].shader = rCam.room.game.rainWorld.Shaders["CustomDepth"];
            sLeaser.sprites[0].alpha  = 0f;
        }

        AddToContainer(sLeaser, rCam, null);
    }

    public override void DrawSprites(
        RoomCamera.SpriteLeaser sLeaser,
        RoomCamera rCam,
        float timeStacker,
        Vector2 camPos)
    {
        sLeaser.sprites[0].x = Mathf.Lerp(lastPos.x, pos.x, timeStacker) - camPos.x;
        sLeaser.sprites[0].y = Mathf.Lerp(lastPos.y, pos.y, timeStacker) - camPos.y;

        sLeaser.sprites[0].rotation = Custom.AimFromOneVectorToAnother(
            Vector2.Lerp(_lastLastPos, lastPos, timeStacker),
            Vector2.Lerp(lastPos, pos, timeStacker));

        sLeaser.sprites[0].scaleY = Mathf.Max(2f,
            2f + 1.1f * Vector2.Distance(
                Vector2.Lerp(_lastLastPos, lastPos, timeStacker),
                Vector2.Lerp(lastPos, pos, timeStacker)));

        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
    }

    public override void ApplyPalette(
        RoomCamera.SpriteLeaser sLeaser,
        RoomCamera rCam,
        RoomPalette palette)
    {
        sLeaser.sprites[0].color = _depth <= 0f
            ? _col
            : Color.Lerp(palette.skyColor, _col, Mathf.InverseLerp(0f, 5f, _depth));
    }

    public override void AddToContainer(
        RoomCamera.SpriteLeaser sLeaser,
        RoomCamera rCam,
        FContainer newContainer)
    {
        newContainer = rCam.ReturnFContainer(InPlayLayer ? "Items" : "Foreground");
        sLeaser.sprites[0].RemoveFromContainer();
        newContainer.AddChild(sLeaser.sprites[0]);
    }
}
