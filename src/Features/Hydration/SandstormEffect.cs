using System.Collections.Generic;
using RWCustom;
using Unity;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Deadlands.Hydration;

public class SandstormEffect : UpdatableAndDeletable, IDrawable
{
    private const float EQUIV_MIN       = 0.5f;
    private const float EQUIV_MID       = 2.0f;
    private const float EQUIV_POSTCYCLE = 5.0f;

    private const float BASE_WIND_FORCE = 1.2f;

    private readonly bool   _hasWind;
    private float           _intensity;
    private Vector2         _wind;

    private readonly List<SandPart> _particles;
    private readonly int            _totParticles;

    private List<IntVector2> _closeToWallTiles;
    private bool             _wallTilesPopulated;

    private Color _fogColor = new Color(0.70f, 0.60f, 0.45f);

    public SandstormEffect(Room room, bool hasWind)
    {
        this.room  = room;
        _hasWind   = hasWind;
        _particles = new List<SandPart>();

        _totParticles = Custom.IntClamp(
            (int)(room.TileWidth * room.TileHeight * 0.35f),
            10, 300);
    }

    private float ComputeIntensity()
    {
        var rc = room?.game?.world?.rainCycle;
        if (rc == null) return 0f;
        return Mathf.Pow(
            Mathf.InverseLerp(rc.cycleLength - 400, rc.cycleLength + 2400, rc.timer),
            2.2f);
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (room?.game?.world?.rainCycle == null) return;

        _intensity = ComputeIntensity();
        if (_intensity == 0f) return;

        var   rc   = room.game.world.rainCycle;
        bool  post = rc.TimeUntilRain <= 0;
        float prog = rc.CycleProgression;

        float equiv = post
            ? EQUIV_POSTCYCLE
            : Mathf.Lerp(EQUIV_MIN, EQUIV_MID, prog);

        for (int i = 0; i < room.physicalObjects.Length; i++)
            for (int j = 0; j < room.physicalObjects[i].Count; j++)
                if (room.physicalObjects[i][j] is Player p && p.abstractCreature != null)
                {
                    HydrationData hd = HydrationData.Get(p.abstractCreature);
                    hd.pendingHeatLevel = Mathf.Max(hd.pendingHeatLevel, equiv);

                    if (_hasWind && p.mainBodyChunk != null)
                    {
                        float force = BASE_WIND_FORCE * (1f + _intensity * 2.2f);
                        p.mainBodyChunk.vel.x -= force;
                        if (p.bodyChunks.Length > 1)
                            p.bodyChunks[1].vel.x -= force * 0.75f;
                    }
                }

        _wind += Custom.RNV() * 0.1f;
        if (_hasWind) _wind.x -= 0.3f;
        _wind *= 0.98f;
        _wind  = Vector2.ClampMagnitude(_wind, _hasWind ? 2f : 1f);

        for (int k = _particles.Count - 1; k >= 0; k--)
        {
            if (_particles[k].slatedForDeletetion)
                _particles.RemoveAt(k);
            else
                _particles[k].vel += _wind * 0.2f;
        }

        if (_particles.Count < _totParticles * Mathf.Pow(_intensity, 0.2f))
            SpawnSandPart();

        PopulateWallTiles();
        if (_closeToWallTiles != null
            && _closeToWallTiles.Count > 0
            && room.BeingViewed
            && Random.value < Mathf.InverseLerp(1000f, 9120f, room.TileWidth * room.TileHeight)
                           * 2f * Mathf.Pow(_intensity, 0.3f))
        {
            IntVector2 wt      = _closeToWallTiles[Random.Range(0, _closeToWallTiles.Count)];
            Vector2    puffPos = room.MiddleOfTile(wt)
                + new Vector2(Mathf.Lerp(-10f, 10f, Random.value),
                              Mathf.Lerp(-10f, 10f, Random.value));

            if (room.ViewedByAnyCamera(puffPos, 50f))
                room.AddObject(new SandPuff(puffPos, Random.value * _intensity));
        }
    }

    private void SpawnSandPart()
    {
        IntVector2 tile;
        if (Random.value < (float)room.TileHeight / room.TileWidth)
            tile = new IntVector2(0, Random.Range(0, room.TileHeight));
        else
            tile = new IntVector2(Random.Range(0, room.TileWidth), 0);

        if (room.GetTile(tile).Solid) return;

        Vector2 spawnPos = room.MiddleOfTile(tile);

        for (int i = 0; i < 10; i++)
        {
            if (!room.ViewedByAnyCamera(spawnPos, 200f)) break;
            spawnPos += Custom.DirVec(room.RoomRect.Center, spawnPos) * 100f;
        }

        var part = new SandPart(spawnPos);
        room.AddObject(part);
        _particles.Add(part);
    }

    private void PopulateWallTiles()
    {
        if (_wallTilesPopulated || room.aimap == null) return;
        _closeToWallTiles = new List<IntVector2>();
        for (int x = 0; x < room.TileWidth; x++)
            for (int y = 0; y < room.TileHeight; y++)
                if (room.aimap.getTerrainProximity(x, y) == 1)
                    _closeToWallTiles.Add(new IntVector2(x, y));
        _wallTilesPopulated = true;
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites    = new FSprite[1];
        sLeaser.sprites[0] = new FSprite("pixel", true);

        float sw = rCam.game.rainWorld.screenSize.x;
        float sh = rCam.game.rainWorld.screenSize.y;
        sLeaser.sprites[0].scaleX = sw + 20f;
        sLeaser.sprites[0].scaleY = sh + 20f;
        sLeaser.sprites[0].x     = sw / 2f;
        sLeaser.sprites[0].y     = sh / 2f;
        sLeaser.sprites[0].color = _fogColor;
        sLeaser.sprites[0].alpha = 0f;

        AddToContainer(sLeaser, rCam, null);
    }

    public void DrawSprites(
        RoomCamera.SpriteLeaser sLeaser,
        RoomCamera rCam,
        float timeStacker,
        Vector2 camPos)
    {
        float alpha = _intensity / 1.1f;
        sLeaser.sprites[0].alpha     = alpha;
        sLeaser.sprites[0].isVisible = alpha > 0.001f;
    }

    public void ApplyPalette(
        RoomCamera.SpriteLeaser sLeaser,
        RoomCamera rCam,
        RoomPalette palette)
    {
        _fogColor = palette.skyColor;
        sLeaser.sprites[0].color = _fogColor;
    }

    public void AddToContainer(
        RoomCamera.SpriteLeaser sLeaser,
        RoomCamera rCam,
        FContainer newContainer)
    {
        FContainer target = newContainer ?? rCam.ReturnFContainer("HUD");
        sLeaser.sprites[0].RemoveFromContainer();
        target.AddChild(sLeaser.sprites[0]);
    }
}
