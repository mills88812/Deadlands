using Vector2 = UnityEngine.Vector2;
using Random = UnityEngine.Random;

namespace Deadlands.Creatures.Buzzard;

internal class BuzzardModule
{
    public Vulture owner;
    public TailSegment[] tail;

    public BodyChunk wantToGrabChunk;
    public BodyChunk grabChunk;

    public float panic;
    public float wantsToThrowSpear;
    public int coudldown = 0;

    public int TailSprite
    {
        get
        {
            return 0;
        }
    }

    public VultureGraphics graphics
    {
        get
        {
            return owner.graphicsModule as VultureGraphics;
        }
    }

    public BuzzardAI AI
    {
        get
        {
            return owner.AI as BuzzardAI;
        }
    }

    public BuzzardModule(Vulture vulture)
    {
        owner = vulture;

        grabChunk = owner.Head();
        wantToGrabChunk = owner.Head();
    }

    public bool Weaponized()
    {
        if (owner.State.alive)
        {
            /*if (this.wantToGrabChunk != null && this.wantToGrabChunk.owner is Weapon)
            {
                return true;
            }*/
            if (owner.grasps[0].grabbedChunk != null && owner.grasps[0].grabbedChunk.owner is Weapon)
            {
                return true;
            }

        }
        return false;
    }
    /// <summary>
    /// Buzzard Throw Spear code, largely based on Inspector code.
    /// </summary>
    public void Act(Vulture self)
    {
        if (coudldown >= 0)
        {
            coudldown--;
        }
        if (AI.focusWepon != null && self.grasps[0] == null && coudldown <= 0 && this.AI.preyTracker.MostAttractivePrey != null && !this.AI.preyTracker.MostAttractivePrey.representedCreature.realizedCreature.dead)
        {
            //Debug.Log("wantToGrabChunk != null");
            if (AI.focusWepon.representedItem.realizedObject.room != owner.room)
            {
                Debug.Log("wantToGrabChunk not in same room");
                AI.focusWepon = null;
            }
            else
            {

                if (Custom.DistLess(owner.Head().pos, AI.focusWepon.representedItem.realizedObject.bodyChunks[0].pos, AI.focusWepon.representedItem.realizedObject.bodyChunks[0].rad + 30f) && (Custom.DistLess(owner.Head().pos, AI.focusWepon.representedItem.realizedObject.bodyChunks[0].pos, AI.focusWepon.representedItem.realizedObject.bodyChunks[0].rad + 15f) || owner.room.VisualContact(owner.bodyChunks[0].pos, AI.focusWepon.representedItem.realizedObject.bodyChunks[0].pos)))
                {
                    Debug.Log("Stean222");
                    owner.Grab(AI.focusWepon.representedItem.realizedObject, 0, 0, Creature.Grasp.Shareability.CanOnlyShareWithNonExclusive, 1f, true, true);
                    grabChunk = AI.focusWepon.representedItem.realizedObject.bodyChunks[0];
                    if (self.grasps[0].grabbedChunk.owner is Player)
                    {
                        owner.room.PlaySound(SoundID.Vulture_Grab_Player, AI.focusWepon.representedItem.realizedObject.bodyChunks[0].pos);
                    }
                    else if (self.grasps[0].grabbedChunk.owner is Weapon)
                    {
                        Debug.Log("Stean333");
                        owner.room.PlaySound(SoundID.Slugcat_Pick_Up_Spear, AI.focusWepon.representedItem.realizedObject.bodyChunks[0].pos);
                        if (self.grasps[0].grabbedChunk.owner is Spear)
                        {
                            (self.grasps[0].grabbedChunk.owner as Spear).PulledOutOfStuckObject();
                            (self.grasps[0].grabbedChunk.owner as Spear).PickedUp(owner);
                            (self.grasps[0].grabbedChunk.owner as Spear).ChangeMode(Weapon.Mode.Free);
                        }
                    }
                    else
                    {
                        owner.room.PlaySound(SoundID.Vulture_Grab_NPC, grabChunk.pos);
                    }
                    wantToGrabChunk = null;
                }
                else if (Weaponized() && Vector2.Distance(owner.mainBodyChunk.pos, wantToGrabChunk.pos) > 800f)
                {
                    Debug.Log("Weaponized() && Vector2.Distance(owner.mainBodyChunk.pos, wantToGrabChunk.pos) > 800f");
                    wantToGrabChunk = null;
                }
                else if (!Weaponized() && Vector2.Distance(owner.neck.Tip.pos, wantToGrabChunk.pos) > 1300f)
                {
                    Debug.Log("!Weaponized() && Vector2.Distance(owner.neck.Tip.pos, wantToGrabChunk.pos) > 1300f");
                    wantToGrabChunk = null;
                }
                else if (!owner.safariControlled || panic > 0.5f)
                {
                    for (int i = 0; i < AI.itemTracker.ItemCount; i++)
                    {
                        ItemTracker.ItemRepresentation rep = AI.itemTracker.GetRep(i);
                        PhysicalObject realizedObject = rep.representedItem.realizedObject;
                        if (realizedObject != null && rep.VisualContact && Vector2.Distance((realizedObject as Weapon).firstChunk.pos, owner.mainBodyChunk.pos) < 400f && Vector2.Distance((realizedObject as Weapon).firstChunk.pos, owner.Head().pos) > 10f && (realizedObject as Weapon).mode != Weapon.Mode.Thrown && Vector2.Distance(owner.Head().pos, (realizedObject as Weapon).firstChunk.pos) < Vector2.Distance(owner.Head().pos, wantToGrabChunk.pos))
                        {
                            Debug.Log("wantToGrabChunk = (realizedObject as Weapon).firstChunk;");
                            wantToGrabChunk = (realizedObject as Weapon).firstChunk;
                        }
                    }
                }
            }
        }
        else if (self.grasps[0].grabbedChunk != null && self.grasps[0].grabbedChunk.owner.room != owner.room)
        {
            Debug.Log("self.grasps[0].grabbedChunk != null && self.grasps[0].grabbedChunk.owner.room != owner.room");
            self.grasps[0] = null;
            owner.neck.floatGrabDest = null;
        }
        else if (self.grasps[0].grabbedChunk.owner is Weapon)
        {
            Debug.Log("self.grasps[0].grabbedChunk != null");
            wantToGrabChunk = null;
            if (Weaponized())
            {
                //Debug.Log("Weaponized is active");
                if (self.grasps[0].grabbedChunk.owner is Spear)
                {
                    (self.grasps[0].grabbedChunk.owner as Spear).setRotation = new Vector2?(-Custom.DirVec(owner.neck.tChunks[owner.neck.tChunks.Length - 2].lastPos, owner.neck.Tip.lastPos));
                }
                Creature creature = null;
                Vector2 vector = Vector2.zero;
                int room = 0;
                if (!owner.safariControlled && this.AI.preyTracker.MostAttractivePrey != null)
                {
                    creature = this.AI.preyTracker.MostAttractivePrey.representedCreature.realizedCreature;
                    vector = this.AI.preyTracker.MostAttractivePrey.lastSeenCoord.Tile.ToVector2() * 20f;
                    room = this.AI.preyTracker.MostAttractivePrey.lastSeenCoord.room;
                }
                if (creature != null)
                {
                    if (creature.dead)
                    {
                        self.grasps[0] = null;
                    }
                    if (room == owner.room.abstractRoom.index)
                    {
                        Vector2 pos = owner.neck.Tip.pos;
                        if ((!self.AirBorne || Random.value < 0.016666668f) && self.snapFrames == 0 && !self.safariControlled && Custom.DistLess(self.mainBodyChunk.pos, creature.abstractCreature.realizedCreature.bodyChunks[Random.Range(0, creature.abstractCreature.realizedCreature.bodyChunks.Length)].pos, 520f) && self.room.VisualContact(self.bodyChunks[4].pos, creature.abstractCreature.realizedCreature.bodyChunks[Random.Range(0, creature.abstractCreature.realizedCreature.bodyChunks.Length)].pos))
                        {
                            Debug.Log("Steap4");
                            owner.Snap(creature.abstractCreature.realizedCreature.bodyChunks[Random.Range(0, creature.abstractCreature.realizedCreature.bodyChunks.Length)]);

                        }



                    }
                    else
                    {
                        owner.neck.floatGrabDest = null;
                    }
                }
                else if (Random.value < 0.01f && !owner.safariControlled)
                {
                    self.grasps[0] = null;
                }

                Vector2 vector2 = vector;
                Vector2 a = Custom.DirVec(self.grasps[0].grabbedChunk.pos, vector2);
                if (self.snapFrames <= 7 && self.snapFrames > 0)
                {
                    Debug.Log("Steap5");
                    IntVector2 intVector = IntVector2.FromVector2(a.normalized * 2f);
                    if (intVector.x != 0 || intVector.y != 0)
                    {
                        string str = "Buzzard throw weapon ";
                        PhysicalObject objectOwner = self.grasps[0].grabbedChunk.owner;
                        Debug.Log(str + ((owner != null) ? owner.ToString() : null));
                        string str2 = "Dir ";
                        IntVector2 intVector2 = intVector;
                        Debug.Log(str2 + intVector2.ToString());
                        (self.grasps[0].grabbedChunk.owner as Weapon).Shoot(owner, self.grasps[0].grabbedChunk.pos + intVector.ToVector2() * 25f, a.normalized, 1f, owner.evenUpdate);
                        Debug.Log((self.grasps[0].grabbedChunk.owner as Weapon).firstChunk.vel.magnitude);
                        self.grasps[0] = null;
                        this.wantToGrabChunk = null;
                        coudldown = 10;
                    }
                }
            }
        }
    }

    public void InitiateGraphics(VultureGraphics graphics)
    {
        tail = new TailSegment[7];
        for (int j = 0; j < 7; j++)
        {
            float num = 14f;
            num *= ((float)(7 - j) / (float)7 * 4f + 1f) / 5f;
            float num2 = (((j > 0) ? 14f : 28f) + num) / 2f;
            num2 *= 1.4f;
            this.tail[j] = new TailSegment(graphics, num, num2, (j > 0) ? this.tail[j - 1] : null, 0.85f, 1f, 0.4f, false);
        }
    }

    public void DrawSprites(VultureGraphics graphics, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        Vector2 vector = Vector2.Lerp(owner.bodyChunks[1].lastPos, owner.bodyChunks[1].pos, timeStacker);
        Vector2 vector2 = Vector2.Lerp(owner.bodyChunks[0].lastPos, owner.bodyChunks[0].pos, timeStacker);
        Vector2 vector4 = Vector2.Lerp(vector, vector2, timeStacker);
        int index = TailSprite;
        float d2 = 12f;
        for (int i = 0; i < tail.Length; i++)
        {
            Vector2 vector5 = Vector2.Lerp(tail[i].lastPos, tail[i].pos, timeStacker);
            Vector2 normalized = (vector5 - vector4).normalized;
            Vector2 a = Custom.PerpendicularVector(normalized);
            float d3 = Vector2.Distance(vector5, vector4) / 5f;
            if (i == 0)
            {
                d3 = 0;
            }
            (sLeaser.sprites[index] as TriangleMesh).MoveVertice(i * 4, vector4 - a * (tail[i].StretchedRad * 0.5f) + normalized * d3 - camPos);
            (sLeaser.sprites[index] as TriangleMesh).MoveVertice(i * 4 + 1, vector4 + a * (tail[i].StretchedRad * 0.5f) + normalized * d3 - camPos);
            if (i < tail.Length - 1)
            {
                (sLeaser.sprites[index] as TriangleMesh).MoveVertice(i * 4 + 2, vector5 - a * tail[i].StretchedRad - normalized * d3 - camPos);
                (sLeaser.sprites[index] as TriangleMesh).MoveVertice(i * 4 + 3, vector5 + a * tail[i].StretchedRad - normalized * d3 - camPos);
            }
            else
            {
                (sLeaser.sprites[index] as TriangleMesh).MoveVertice(i * 4 + 2, vector5 - camPos);
            }
            d2 = tail[i].StretchedRad;
            vector4 = vector5;
        }
    }

    public void UpdateGraphics(VultureGraphics self)
    {
        tail[0].connectedPoint = owner.mainBodyChunk.pos;
        Vector2 vector = owner.Head().pos;
        for (int i = 0; i < tail.Length; i++)
        {
            tail[i].Update();
            if (owner.room.PointSubmerged(tail[i].pos))
            {
                tail[i].vel *= 0.8f;
            }
            else
            {
                tail[i].vel += Custom.DirVec(vector, tail[i].pos) * 250f * Mathf.Pow(0.4f, (float)i) / Vector2.Distance(vector, tail[i].pos);
            }
        }
    }
    public void UpdateTentacle(VultureTentacle self)
    {
        if (self.connectedChunk != null)
		{
            self.MoveBase(self.owner.room.GetTilePosition(self.connectedChunk.pos), ref self.scratchPath);
		}
        self.updateCounter += self.tProps.tileTentacleUpdateSpeed;
		if (self.updateCounter >= 1f)
		{
            self.pullsThisTick = self.tProps.maxPullTilesPerTick;
			if (self.limp)
			{
                self.Gravity();
			}
			else if (self.grabPath.Count > 0)
			{
                self.AlignWithGrabPath(ref self.scratchPath);
			}
            self.AdjustLength(ref self.scratchPath);
            self.updateCounter -= 1f;
		}
        self.goForGoalPower = 1f;
        self.backtrackFrom = -1;
		for (int i = 0; i < self.tChunks.Length; i++)
		{
            self.tChunks[i].Update();
		}

        if (self.vulture.enteringShortCut != null)
        {
            self.retractFac = Mathf.Min(0f, self.retractFac - 0.1f);
            for (int i = 0; i < self.tChunks.Length; i++)
            {
                self.tChunks[i].vel += Vector2.ClampMagnitude(self.room.MiddleOfTile(self.vulture.enteringShortCut.Value) - self.tChunks[i].pos, 50f) / 10f;
            }
            if (self.segments.Count > 1)
            {
                self.segments.RemoveAt(self.segments.Count - 1);
            }
            return;
        }
        self.attachedAtTip = false;
        self.idealLength = Mathf.Lerp(20f * (self.vulture.IsKing ? 9f : 7f), 20f * (self.vulture.IsKing ? 13.5f : 11f), self.flyingMode);
        if (self.stun > 0)
        {
            self.stun--;
        }
        if (Mathf.Pow(Random.value, 0.25f) > 2f * (self.vulture.State as Vulture.VultureState).wingHealth[self.tentacleNumber])
        {
            self.stun = Math.Max(self.stun, (int)Mathf.Lerp(-2f, 12f, Mathf.Pow(Random.value, 0.5f + 20f * Mathf.Max(0f, (self.vulture.State as Vulture.VultureState).wingHealth[self.tentacleNumber]))));
        }
        self.limp = (!self.vulture.Consious || self.stun > 0);
        if (self.limp)
        {
            self.floatGrabDest = null;
            for (int j = 0; j < self.tChunks.Length; j++)
            {
                self.tChunks[j].vel *= 0.9f;
                Tentacle.TentacleChunk tentacleChunk = self.tChunks[j];
                tentacleChunk.vel.y = tentacleChunk.vel.y - 0.5f;
            }
        }
        for (int k = 0; k < self.tChunks.Length; k++)
        {
            self.tChunks[k].rad = self.TentacleContour(self.tChunks[k].tPos);
            if (self.backtrackFrom == -1 || k < self.backtrackFrom)
            {
                if (k > 1 && Custom.DistLess(self.tChunks[k].pos, self.tChunks[k - 2].pos, 30f))
                {
                    self.tChunks[k].vel -= Custom.DirVec(self.tChunks[k].pos, self.tChunks[k - 2].pos) * ((30f - Vector2.Distance(self.tChunks[k].pos, self.tChunks[k - 2].pos)) * 0.1f);
                }
                else if (k <= 1)
                {
                    self.tChunks[k].vel = Custom.DirVec(self.OtherTentacle.connectedChunk.pos, self.connectedChunk.pos) * ((k == 0) ? 2f : 1.2f);
                }
            }
            if (self.room.PointSubmerged(self.tChunks[k].pos))
            {
                self.tChunks[k].vel *= 0.5f;
            }
            if (self.tChunks[k].contactPoint.x != 0 && self.tChunks[k].lastContactPoint.x == 0 && Mathf.Abs(self.tChunks[k].pos.x - self.tChunks[k].lastPos.x) > 6f)
            {
                self.room.PlaySound(SoundID.Vulture_Tentacle_Collide_Terrain, self.tChunks[k].pos, Mathf.InverseLerp(6f, 16f, Mathf.Abs(self.tChunks[k].pos.x - self.tChunks[k].lastPos.x)), 1f, self.vulture.abstractCreature);
            }
            else if (self.tChunks[k].contactPoint.y != 0 && self.tChunks[k].lastContactPoint.y == 0 && Mathf.Abs(self.tChunks[k].pos.y - self.tChunks[k].lastPos.y) > 6f)
            {
                self.room.PlaySound(SoundID.Vulture_Tentacle_Collide_Terrain, self.tChunks[k].pos, Mathf.InverseLerp(6f, 16f, Mathf.Abs(self.tChunks[k].pos.y - self.tChunks[k].lastPos.y)), 1f, self.vulture.abstractCreature);
            }
        }
        if (!self.limp)
        {
            if (self.mode == VultureTentacle.Mode.Climb)
            {
                /*if (self.floatGrabDest != null && Custom.DistLess(self.tChunks[self.tChunks.Length - 1].pos, self.floatGrabDest.Value, 40f) && self.backtrackFrom == -1)
                {
                    self.tChunks[self.tChunks.Length - 1].pos = self.floatGrabDest.Value;
                    self.tChunks[self.tChunks.Length - 1].vel *= 0f;
                    self.attachedAtTip = true;
                }*/

                Vector2 vector = owner.Head().pos; 
                Vector2 vector2 = owner.mainBodyChunk.pos;
                if (self.floatGrabDest != null && Custom.DistLess(self.tChunks[self.tChunks.Length - 4].pos, self.floatGrabDest.Value, 40f) && self.backtrackFrom == -1)
                {
                    self.tChunks[self.tChunks.Length - 4].pos = self.floatGrabDest.Value;
                    self.tChunks[self.tChunks.Length - 4].vel *= 0f;
                    self.tChunks[self.tChunks.Length - 3].vel.y += 4f;
                    self.tChunks[self.tChunks.Length - 2].vel.y += 4f;
                    self.tChunks[self.tChunks.Length - 1].vel.y += 4f;
                    if(self.tentacleNumber == 0)
                    {
                        self.tChunks[self.tChunks.Length - 3].vel.x -= 4f;
                    }
                    else
                    {
                        self.tChunks[self.tChunks.Length - 3].vel.x += 4f;
                    }
                    self.attachedAtTip = true;
                }
                self.flyingMode = -1f;
                self.Tip.collideWithTerrain = !self.attachedAtTip;
                self.UpdateDesiredGrabPos();
                bool flag = self.tentacleNumber == 0;
                if (self.vulture.IsMiros)
                {
                    flag = (self.tentacleNumber % 2 == 0);
                }
                BodyChunk bodyChunk = flag ? self.vulture.bodyChunks[3] : self.vulture.bodyChunks[2];
                self.segmentsGrippingTerrain = 0;
                for (int l = 0; l < self.tChunks.Length; l++)
                {
                    self.tChunks[l].vel *= Mathf.Lerp(0.95f, 0.85f, self.Support());
                    if (self.attachedAtTip && (self.backtrackFrom == -1 || l < self.backtrackFrom) && self.GripTerrain(l))
                    {
                        self.segmentsGrippingTerrain++;
                        for (int m = l - 1; m > 0; m--)
                        {
                            self.PushChunksApart(l, m);
                        }
                    }
                    else
                    {
                        Tentacle.TentacleChunk tentacleChunk2 = self.tChunks[l];
                        tentacleChunk2.vel.y = tentacleChunk2.vel.y + 0.1f;
                        self.tChunks[l].vel += self.connectedChunk.vel * 0.1f;
                        if (!self.hasAnyGrip)
                        {
                            if (self.floatGrabDest != null)
                            {
                                self.tChunks[l].vel += Custom.DirVec(self.tChunks[l].pos, self.floatGrabDest.Value) * 0.3f;
                            }
                            else
                            {
                                self.tChunks[l].vel += Custom.DirVec(self.tChunks[l].pos, self.desiredGrabPos + Custom.DirVec(self.FloatBase, self.desiredGrabPos) * 70f) * 0.6f;
                            }
                        }
                    }
                    self.tChunks[l].vel += Custom.DirVec(bodyChunk.pos, self.tChunks[l].pos) * 0.5f / ((float)l + 1f);
                }
                if (self.attachedAtTip)
                {
                    self.framesWithoutReaching = 0;
                    if (SharedPhysics.RayTraceTilesForTerrain(self.room, self.BasePos, self.grabDest.Value))
                    {
                        if (!Custom.DistLess(self.tChunks[self.tChunks.Length - 4].pos, self.connectedChunk.pos, self.idealLength))
                        {
                            Vector2 a = Custom.DirVec(self.tChunks[self.tChunks.Length - 4].pos, self.connectedChunk.pos);
                            float num = Vector2.Distance(self.tChunks[self.tChunks.Length - 4].pos, self.connectedChunk.pos);
                            float num2 = self.idealLength * 0.9f;
                            Vector2 b = a * ((num2 - num) * 0.2f);
                            self.connectedChunk.pos += b;
                            self.connectedChunk.vel += b;
                        }
                        if (!Custom.DistLess(self.tChunks[self.tChunks.Length - 4].pos, self.connectedChunk.pos, self.idealLength * 0.9f))
                        {
                            self.vulture.hangingInTentacle = true;
                        }
                    }
                    if (self.playGrabSound)
                    {
                        self.room.PlaySound(SoundID.Vulture_Tentacle_Grab_Terrain, self.tChunks[self.tChunks.Length - 4].pos, self.vulture.abstractCreature);
                        self.playGrabSound = false;
                    }
                }
                else
                {
                    self.playGrabSound = true;
                    self.FindGrabPos(ref self.scratchPath);
                    self.framesWithoutReaching++;
                    if ((float)self.framesWithoutReaching > 60f && self.floatGrabDest == null)
                    {
                        self.framesWithoutReaching = 0;
                        self.SwitchMode(VultureTentacle.Mode.Fly);
                    }
                }
                if (self.OtherTentacle.mode == VultureTentacle.Mode.Fly)
                {
                    self.otherTentacleIsFlying++;
                    if (!self.hasAnyGrip && ((self.otherTentacleIsFlying > 30 && self.room.aimap.getTerrainProximity(self.BasePos) >= 3) || self.otherTentacleIsFlying > 100))
                    {
                        self.SwitchMode(VultureTentacle.Mode.Fly);
                        self.otherTentacleIsFlying = 0;
                    }
                }
                else
                {
                    self.otherTentacleIsFlying = 0;
                }
            }
            else if (self.mode == VultureTentacle.Mode.Fly)
            {
                bool flag2 = false;
                self.flyingMode += 0.05f;
                for (int n = 0; n < self.tChunks.Length; n++)
                {
                    self.tChunks[n].vel *= 0.95f;
                    Tentacle.TentacleChunk tentacleChunk3 = self.tChunks[n];
                    tentacleChunk3.vel.x = tentacleChunk3.vel.x + self.tentacleDir * 0.6f;
                    bool flag3 = self.tentacleNumber == 0;
                    if (self.vulture.IsMiros)
                    {
                        flag3 = (self.tentacleNumber % 2 == 0);
                    }
                    Vector2 vector = self.connectedChunk.pos - Custom.DirVec(self.connectedChunk.pos, flag3 ? self.vulture.bodyChunks[3].pos : self.vulture.bodyChunks[2].pos) * (self.idealLength * self.tChunks[n].tPos);
                    vector = Vector2.Lerp(vector, self.connectedChunk.pos + new Vector2(self.tentacleDir * self.idealLength * self.tChunks[n].tPos, 0f), 0.5f);
                    Vector2 a2 = Custom.PerpendicularVector((self.connectedChunk.pos - vector).normalized) * (flag3 ? -1f : 1f);
                    vector += a2 * (Mathf.Sin(6.2831855f * (self.vulture.wingFlap - self.tChunks[n].tPos * 0.5f)) * Mathf.Lerp(200f, 600f, self.vulture.wingFlapAmplitude));
                    self.tChunks[n].vel += Vector2.ClampMagnitude(vector - self.tChunks[n].pos, 30f) / 30f * (5f * Mathf.Lerp(0.2f, 1f, self.vulture.wingFlapAmplitude));
                    if (self.tChunks[n].contactPoint.x != 0 || self.tChunks[n].contactPoint.y != 0)
                    {
                        flag2 = true;
                    }
                }
                float num3 = 0.5f;
                if (self.vulture.IsMiros)
                {
                    num3 = 1.4f / (float)self.vulture.tentacles.Length;
                }
                BodyChunk bodyChunk2 = self.vulture.bodyChunks[1];
                bodyChunk2.vel.y = bodyChunk2.vel.y + Mathf.Pow(num3 + num3 * Mathf.Sin(6.2831855f * self.vulture.wingFlap), 2f) * 5.6f * Mathf.Lerp(0.5f, 1f, self.vulture.wingFlapAmplitude);
                BodyChunk bodyChunk3 = self.vulture.bodyChunks[1];
                bodyChunk3.vel.x = bodyChunk3.vel.x + (num3 + num3 * Mathf.Sin(6.2831855f * self.vulture.wingFlap)) * -2.6f * self.tentacleDir * Mathf.Lerp(0.5f, 1f, self.vulture.wingFlapAmplitude);
                if (self.OtherTentacle.stun > 0 && self.stun < 1)
                {
                    for (int num4 = 0; num4 < 4; num4++)
                    {
                        self.vulture.bodyChunks[num4].vel += Custom.DirVec(self.Tip.pos, self.vulture.bodyChunks[num4].pos) * (Mathf.Pow(num3 + num3 * Mathf.Sin(6.2831855f * self.vulture.wingFlap), 2f) * 0.4f * Mathf.Lerp(0.5f, 1f, self.vulture.wingFlapAmplitude));
                    }
                }
                if (flag2)
                {
                    self.framesOfHittingTerrain++;
                }
                else
                {
                    self.framesOfHittingTerrain--;
                }
                self.framesOfHittingTerrain = Custom.IntClamp(self.framesOfHittingTerrain, 0, 30);
                if (self.framesOfHittingTerrain >= 30)
                {
                    self.framesOfHittingTerrain = 0;
                    self.SwitchMode(VultureTentacle.Mode.Climb);
                }
                else if (self.OtherTentacle.mode == VultureTentacle.Mode.Climb)
                {
                    self.UpdateDesiredGrabPos();
                    self.FindGrabPos(ref self.scratchPath);
                    if (self.floatGrabDest != null)
                    {
                        self.SwitchMode(VultureTentacle.Mode.Climb);
                    }
                }
            }
        }
        self.wooshSound.volume = Custom.SCurve(Mathf.InverseLerp(0.4f, 18f, Vector2.Distance(self.Tip.pos - self.connectedChunk.pos, self.Tip.lastPos - self.connectedChunk.lastPos)), 0.6f) * self.flyingMode;
        self.wooshSound.pitch = Mathf.Lerp(0.3f, 1.7f, Mathf.InverseLerp(-20f, 20f, self.Tip.lastPos.y - self.Tip.pos.y - (self.connectedChunk.lastPos.y - self.connectedChunk.pos.y)));
        self.wooshSound.pos = Vector2.Lerp(self.connectedChunk.pos, self.Tip.pos, 0.7f);
        self.wooshSound.Update();
        if (self.debugViz)
        {
            self.grabGoalSprites[1].pos = self.desiredGrabPos;
        }
    }
}
