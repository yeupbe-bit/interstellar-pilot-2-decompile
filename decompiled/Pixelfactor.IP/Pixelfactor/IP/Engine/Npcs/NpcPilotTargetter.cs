// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Npcs
// TypeDefIndex: 1742
// ============================================================================
namespace Pixelfactor.IP.Engine.Npcs
{
    public class NpcPilotTargetter
    {
        // ---- Fields ----
        private static List<AISpecificTarget> SpecificTargetCache; // 0x0
        private float nearestHostileTargetDistance; // 0x10
        private NpcPilot npcPilot; // 0x18
        private bool isSearching; // 0x20
        private Unit bestTarget; // 0x28
        private float bestScore; // 0x30
        private float bestTargetDistance; // 0x34
        private bool bestTargetIsPriority; // 0x38
        private Queue<NpcPilotTargetter.UnitTarget> targetQueue; // 0x40

        // ---- Methods ----

        // RVA: 0x2069AF8 Offset: 0x2069AF8
        public bool get_IsSearching()
        {
            return this.isSearching;
        }

        // RVA: 0x2069B00 Offset: 0x2069B00
        public Unit get_BestTarget()
        {
            return this.bestTarget;
        }

        // RVA: 0x2069B08 Offset: 0x2069B08
        public float get_BestTargetDistance()
        {
            return this;
        }

        // RVA: 0x2069B10 Offset: 0x2069B10
        public bool get_BestTargetIsPriority()
        {
            return this.bestTargetIsPriority;
        }

        // RVA: 0x2069B18 Offset: 0x2069B18
        public float get_BestTargetScore()
        {
            return this;
        }

        // RVA: 0x2069B20 Offset: 0x2069B20
        public void .ctor(NpcPilot npcPilot)
        {
            if ((*(0x3B0B6B2) & 1) != 0) {
                x1 = npcPilot;
                x19 = npcPilot;
                x20 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>));
                goto L_2069B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>));
            *(0x3B0B6B2) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>));
            L_2069B68:
            this.nearestHostileTargetDistance = 0x7f7fffff;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2069BCC;
            System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.ctor(x0, 0x10);
            this.targetQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            System.Object.ctor(this);
            this.npcPilot = npcPilot;
            IL2CPP_WRITE_BARRIER((this + 0x18), npcPilot); // tail call
            return;
            L_2069BCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2069BD0 Offset: 0x2069BD0
        private float GetIntelMaxAgeOfNonStaticTarget()
        {
            if ((*(0x3B0B6B3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2069BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B6B3) = 1;
            L_2069BFC:
            if (this.npcPilot == 0) goto L_2069CA4;
            if (MEM64(this.npcPilot + 0x58) == 0) {
                x0 = MEM64(this.npcPilot + 0x58);
                goto L_2069CA4;
            }
            t1 = Pixelfactor.IP.Engine.Person.get_IsInActiveSector(MEM64(this.npcPilot + 0x58));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2069C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2069C34:
            if (*(0x3B07B16) != 0) goto L_2069C54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2069C54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2069C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2069C68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2069CA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2069CA4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_2069CA4;
            return x0;
            L_2069CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2069CA8 Offset: 0x2069CA8
        private void CheckHostileTarget(ref float bestDistance, ref Unit bestTarget, ref float bestScore, ref bool bestTargetIsPriority, ref Vector3 ourSectorPosition, ref NpcPilotTargetter.UnitTarget target)
        {
            if ((*(0x3B0B6B4) & 1) != 0) {
                x1 = bestDistance;
                x19 = bestTargetIsPriority;
                x2 = bestTarget;
                x20 = bestDistance;
                x21 = target;
                x22 = bestTarget;
                x23 = bestScore;
                x24 = this;
                x25 = ourSectorPosition;
                x3 = bestScore;
                x4 = bestTargetIsPriority;
                x5 = ourSectorPosition;
                x6 = target;
                goto L_2069D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
            *(0x3B0B6B4) = 1;
            L_2069D00:
            local_8 = 0;
            local_0 = 0;
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_2069E10;
            }
            t1 = Pixelfactor.IP.Engine.NpcPilot.IsTargetValid(this.npcPilot, MEM64(target));
            if ((t1 & 1) == 0) goto L_2069DF0;
            if (this.npcPilot == 0) {
                x0 = t1;
                goto L_2069E10;
            }
            if (MEM64(this.npcPilot + 0x18) == 0) {
                x0 = MEM64(this.npcPilot + 0x18);
                goto L_2069E10;
            }
            t2 = Pixelfactor.IP.Engine.Unit.IsHostileTo(MEM64(this.npcPilot + 0x18), MEM64(target));
            if ((t2 & 1) == 0) goto L_2069DF0;
            if (MEM64(target) == 0) {
                x0 = MEM64(target);
                goto L_2069E10;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(target)) + 0x1B8))(MEM64(target), MEM64(MEM64(MEM64(target)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter) + 0xE0) != 0) goto L_2069D74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
            L_2069D74:
            t4 = Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.GetDistance2D(ourSectorPosition, sp);
            if (t4 >= 0) {
                f8 = t4;
                goto L_2069D94;
            }
            this.nearestHostileTargetDistance = t4;
            f8 = t4;
            L_2069D94:
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_2069E10;
            }
            t5 = Pixelfactor.IP.Engine.NpcPilot.IsUnitInTargettingRange(this.npcPilot, MEM64(target), 0);
            if ((t5 & 1) == 0) goto L_2069DF0;
            t6 = Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.GetHostileTargetScore(this, MEM64(target), x2);
            if ((MEM32(target + 0x8) + t6) <= MEM32(bestScore)) goto L_2069DF0;
            MEM32(bestScore) = (MEM32(target + 0x8) + t6);
            MEM64(bestTarget) = MEM64(target);
            IL2CPP_WRITE_BARRIER(bestTarget, MEM64(target));
            MEM32(bestDistance) = f8;
            MEM8(bestTargetIsPriority) = 0;
            L_2069DF0:
            return;
            L_2069E10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206A318 Offset: 0x206A318
        public float get_NearestHostileTargetDistance()
        {
            return this;
        }

        // RVA: 0x206A320 Offset: 0x206A320
        internal void StartNewSearch()
        {
            if ((*(0x3B0B6B5) & 1) != 0) {
                x19 = this;
                goto L_206A41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AISpecificTarget>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AIGroupHostileTarget>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AISpecificTarget>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AIGroupHostileTarget>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AIGroupHostileTarget>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AISpecificTarget>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AISpecificTarget>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AISpecificTarget>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Enqueue()));
            *(0x3B0B6B5) = 1;
            L_206A41C:
            local_98 = 0;
            local_90 = 0;
            local_68 = 0;
            local_60 = 0;
            local_50 = 0;
            local_70 = f0;
            local_78 = f0;
            local_30 = f0;
            local_38 = f0;
            this.bestTarget = 0;
            MEM8((this + 0x28) - 0x8) = 1;
            IL2CPP_WRITE_BARRIER((this + 0x28), 0);
            MEM8((this + 0x28) + 0x10) = 0;
            MEM64((this + 0x28) + 0x8) = *(0x2B43F48);
            MEM32((this + 0x28) - 0x18) = 0x7f7fffff;
            if (MEM64((this + 0x28) + 0x18) == 0) {
                x0 = MEM64((this + 0x28) + 0x18);
                goto L_206A840;
            }
            System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Clear(MEM64((this + 0x28) + 0x18));
            t1 = Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.GetIntelMaxAgeOfNonStaticTarget(this);
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_206A840;
            }
            t2 = Pixelfactor.IP.Engine.NpcPilot.get_Faction(this.npcPilot);
            if (t2 == 0) {
                x0 = t2;
                goto L_206A840;
            }
            if (this.npcPilot == 0) {
                x0 = t2;
                goto L_206A840;
            }
            t3 = Pixelfactor.IP.Engine.NpcPilot.get_SectorPosition(this.npcPilot);
            local_90 = f0;
            local_98 = f1;
            local_98 = f2;
            if (this.npcPilot == 0) {
                x0 = t3;
                x22 = MEM64(t2 + 0xA0);
                goto L_206A840;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = t1;
                x20 = MEM64(this.npcPilot + 0x98);
                x21 = (this + 0x28);
                x22 = MEM64(t2 + 0xA0);
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_206A4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = t1;
            x20 = MEM64(this.npcPilot + 0x98);
            x21 = (this + 0x28);
            x22 = MEM64(t2 + 0xA0);
            x27 = &slot(typeof(UnityEngine.Object));
            L_206A4EC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x24 = &slot(methodof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Enqueue()));
                goto L_206A70C;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_206A840;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_90 = f0;
            local_98 = f1;
            local_98 = f2;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
                x24 = &slot(methodof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Enqueue()));
                goto L_206A540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
            x0 = typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
            x24 = &slot(methodof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Enqueue()));
            L_206A540:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x1 = MEM64(MEM64(x0 + 0xB8));
                goto L_206A840;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x1 = MEM64(MEM64(x0 + 0xB8));
                goto L_206A57C;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x1 = MEM64(MEM64(MEM64(x23) + 0xB8));
            L_206A57C:
            Pixelfactor.IP.Engine.Fleet.AddSpecificTargets(x20, x1);
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_206A840;
            }
            t6 = System.Collections.Generic.List<AISpecificTarget>.GetEnumerator(MEM64(MEM64(MEM64(x23) + 0xB8)));
            local_70 = local_8;
            local_78 = local_18;
            x0 = t6;
            x25 = &slot(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Item()));
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_206A5D0:
            t7 = System.Collections.Generic.List.Enumerator<AISpecificTarget>.MoveNext((sp + 0x70));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_206A7A4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_206A5F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_206A5F8:
            t8 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_206A5D0;
            }
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_206A87C;
            }
            t9 = Pixelfactor.IP.Engine.NpcPilot.IsTargetValid(this.npcPilot, x23);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_206A5D0;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x26));
            if (x22 == 0) goto L_206A880;
            t10 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(x22, x23, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_206A5D0;
            }
            if (x23 == 0) {
                x0 = t10;
                goto L_206A884;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x1B8))(x23, MEM64(MEM64(x23) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_60 = f0;
            local_68 = f1;
            local_68 = f2;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter);
                goto L_206A688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
            L_206A688:
            t12 = Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.GetDistance2D((sp + 0x60), (sp + 0x90));
            if (t12 >= 0) {
                f9 = t12;
                goto L_206A6A8;
            }
            this.nearestHostileTargetDistance = t12;
            f9 = t12;
            L_206A6A8:
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_206A888;
            }
            t13 = Pixelfactor.IP.Engine.NpcPilot.IsUnitInTargettingRange(this.npcPilot, x23, 0);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_206A5D0;
            }
            t14 = Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.GetHostileTargetScore(this, x23, x2);
            if ((t14 + x28) <= this.bestScore) goto L_206A5D0;
            this.bestTargetDistance = f9;
            this.bestTarget = x23;
            IL2CPP_WRITE_BARRIER(x21, x23);
            this.bestScore = (t14 + x28);
            this.bestTargetIsPriority = 1;
            goto L_206A5D0;
            L_206A70C:
            if (this.npcPilot == 0) goto L_206A840;
            if (MEM64(this.npcPilot + 0x38) == 0) goto L_206A850;
            if (MEM64(MEM64(this.npcPilot + 0x38) + 0x18) == 0) {
                x0 = MEM64(MEM64(this.npcPilot + 0x38) + 0x18);
                goto L_206A840;
            }
            t15 = System.Collections.Generic.List<AIGroupHostileTarget>.GetEnumerator(MEM64(MEM64(this.npcPilot + 0x38) + 0x18));
            local_30 = 0;
            local_38 = local_18;
            local_50 = local_28;
            x0 = t15;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<AIGroupHostileTarget>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<AIGroupHostileTarget>.Dispose()));
            L_206A75C:
            t16 = System.Collections.Generic.List.Enumerator<AIGroupHostileTarget>.MoveNext((sp + 0x30));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_206A844;
            }
            local_8 = local_40;
            local_10 = 0;
            IL2CPP_WRITE_BARRIER((sp + 8), local_40);
            local_10 = x23;
            local_14 = x25;
            if (this.targetQueue == 0) {
                x20 = this.targetQueue;
                goto L_206A878;
            }
            System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Enqueue(this.targetQueue, local_40);
            goto L_206A75C;
            L_206A7A4:
            System.Collections.Generic.List.Enumerator<AISpecificTarget>.Dispose((sp + 0x70));
            L_206A7B8:
            t17 = Pixelfactor.IP.Engine.Fleet.get_HostileTargets(x20);
            if (t17 == 0) {
                x0 = t17;
                goto L_206A840;
            }
            x0 = t17;
            x21 = 0;
            L_206A7CC:
            if (x21 >= MEM32(x0 + 0x18)) goto L_206A850;
            t18 = Pixelfactor.IP.Engine.Fleet.get_HostileTargets(x20);
            if (t18 == 0) {
                x0 = t18;
                goto L_206A840;
            }
            t19 = System.Collections.Generic.List<AIGroupHostileTarget>.get_Item(t18, x21);
            local_8 = local_40;
            local_10 = 0;
            IL2CPP_WRITE_BARRIER((sp + 8), local_40);
            local_10 = x23;
            local_14 = x26;
            if (this.targetQueue == 0) {
                x22 = this.targetQueue;
                goto L_206A840;
            }
            System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Enqueue(this.targetQueue, local_40);
            t20 = Pixelfactor.IP.Engine.Fleet.get_HostileTargets(x20);
            if (t20 != 0) {
                x0 = t20;
                x21 = (x21 + 1);
                x22 = this.targetQueue;
                goto L_206A7CC;
            }
            x0 = t20;
            x22 = this.targetQueue;
            L_206A840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206A844:
            System.Collections.Generic.List.Enumerator<AIGroupHostileTarget>.Dispose((sp + 0x30));
            L_206A850:
            return;
            L_206A878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206A87C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206A880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206A884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206A888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_206A8D0;
            L_206A8D0:
            if (x1 != 1) {
                x21 = x0;
                goto L_206A90C;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<AISpecificTarget>.Dispose((sp + 0x70));
            if (MEM64(t21) == 0) {
                x22 = MEM64(t21);
                goto L_206A7B8;
            }
            il2cpp_helper_0xAF5570(MEM64(t21));
            x21 = x0;
            L_206A90C:
            x22 = 0;
            goto L_206A918;
            L_206A918:
            System.Collections.Generic.List.Enumerator<AISpecificTarget>.Dispose((sp + 0x70));
            if (x22 == 0) goto L_206A98C;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_206A970;
            }
            t23 = __cxa_begin_catch(x0);
            t24 = __cxa_end_catch(t23);
            System.Collections.Generic.List.Enumerator<AIGroupHostileTarget>.Dispose((sp + 0x30));
            if (MEM64(t23) == 0) goto L_206A850;
            il2cpp_helper_0xAF5570(MEM64(t23));
            x21 = x0;
            L_206A970:
            x19 = 0;
            goto L_206A97C;
            L_206A97C:
            System.Collections.Generic.List.Enumerator<AIGroupHostileTarget>.Dispose((sp + 0x30));
            if (x19 != 0) goto L_206A994;
            L_206A98C:
            _Unwind_Resume(x21);
            L_206A994:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x206A9CC Offset: 0x206A9CC
        public void ProcessSearch(float elapsedTime)
        {
            if ((*(0x3B0B6B6) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_206AA28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.get_Count()));
            *(0x3B0B6B6) = 1;
            f8 = f0;
            L_206AA28:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            local_0 = 0;
            if (this.targetQueue == 0) goto L_206ABC4;
            if (MEM32(this.targetQueue + 0x20) < 1) goto L_206AB8C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM32(this.targetQueue + 0x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_206AA60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM32(this.targetQueue + 0x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206AA60:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_206AA80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_206AA80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_206AA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_206AA94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_206ABC4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_206ABC4;
            }
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(t1 + 0x98);
                x21 = 0x3b07000;
                goto L_206AAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = MEM32(t1 + 0x98);
            x21 = 0x3b07000;
            L_206AAD0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                x0 = typeof(System.Math);
                goto L_206AAEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_206AAEC:
            if ((x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9)) < 1) goto L_206AB8C;
            x20 = (this + 0x34);
            x21 = (this + 0x28);
            x22 = (this + 0x30);
            x23 = (this + 0x38);
            x24 = (x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9));
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Dequeue()));
            L_206AB34:
            if (this.targetQueue == 0) {
                x0 = this.targetQueue;
                goto L_206ABC4;
            }
            t2 = System.Collections.Generic.Queue<NpcPilotTargetter.UnitTarget>.Dequeue(this.targetQueue);
            local_10 = t2;
            local_18 = x1;
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_206ABC4;
            }
            Pixelfactor.IP.Engine.NpcPilot.get_SectorPosition(this.npcPilot);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.CheckHostileTarget(this, x20, x21, x22, x23, sp, (sp + 0x10));
            if ((x25 + 1) < x24) {
                x25 = (x25 + 1);
                goto L_206AB34;
            }
            L_206AB8C:
            if (this.targetQueue == 0) goto L_206ABC4;
            if (MEM32(this.targetQueue + 0x20) != 0) goto L_206ABA4;
            Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.OnSearchFinished(this);
            L_206ABA4:
            return;
            L_206ABC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206ABC8 Offset: 0x206ABC8
        private void OnSearchFinished()
        {
            if ((*(0x3B0B6B7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_206AC24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Found best target: {1} Score: {2}" /* string literal */);
            *(0x3B0B6B7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_206AC24:
            this.isSearching = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.bestTarget;
                goto L_206AC3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.bestTarget;
            L_206AC3C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_206ACE8;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_206AC68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_206AC68:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_206ACE8;
            local_c = this.bestScore;
            il2cpp_helper_0xB0EA88(typeof(float));
            t3 = System.String.Format("{0}: Found best target: {1} Score: {2}" /* string literal */, this, this.bestTarget, x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.npcPilot;
                x20 = t3;
                goto L_206ACD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.npcPilot;
            x20 = t3;
            L_206ACD4:
            Pixelfactor.IP.LogWrapper.Log(x20, x19, 2);
            L_206ACE8:
            return;
        }

        // RVA: 0x206ACF8 Offset: 0x206ACF8
        private static float GetDistance2D(Vector3 ourPosition, Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f5;
                f9 = f3;
                x1 = targetPosition;
                goto L_206AD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f5;
            f9 = f3;
            L_206AD34:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f10 - f8);
                f9 = (f11 - f9);
                x0 = typeof(System.Math);
                goto L_206AD54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f10 - f8);
            f9 = (f11 - f9);
            L_206AD54:
            return x0;
        }

        // RVA: 0x2069E14 Offset: 0x2069E14
        private static float GetDistance2D(ref Vector3 ourPosition, ref Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = MEM32(targetPosition);
                f11 = MEM32(targetPosition + 0x8);
                f8 = MEM32(ourPosition);
                f9 = MEM32(ourPosition + 0x8);
                x1 = targetPosition;
                goto L_2069E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = MEM32(targetPosition);
            f11 = MEM32(targetPosition + 0x8);
            f8 = MEM32(ourPosition);
            f9 = MEM32(ourPosition + 0x8);
            L_2069E50:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 - f10);
                f8 = (f9 - f11);
                x0 = typeof(System.Math);
                goto L_2069E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 - f10);
            f8 = (f9 - f11);
            L_2069E70:
            return x0;
        }

        // RVA: 0x2069E90 Offset: 0x2069E90
        public float GetHostileTargetScore(Unit target, float targetDistance)
        {
            if ((*(0x3B0B6B8) & 1) != 0) {
                f8 = f0;
                x1 = target;
                x19 = target;
                x2 = targetDistance;
                x22 = this;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2069EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6B8) = 1;
            f8 = f0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2069EF4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2069F04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2069F04:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_2069F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_2069F24:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2069F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2069F38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_206A314;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_206A314;
            }
            if (this.npcPilot == 0) {
                x0 = t1;
                goto L_206A314;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0xF0);
                x21 = MEM64(this.npcPilot + 0xC0);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2069F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0xF0);
            x21 = MEM64(this.npcPilot + 0xC0);
            x26 = &slot(typeof(UnityEngine.Object));
            L_2069F7C:
            t2 = UnityEngine.Object.op_Equality(target, x21);
            if ((t2 & 1) == 0) {
                f9 = 0;
                x0 = t2;
                goto L_2069FA4;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_206A314;
            }
            f9 = (MEM32(x20 + 0x1C) + 0);
            x0 = t2;
            L_2069FA4:
            if (this.npcPilot == 0) goto L_206A314;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(this.npcPilot + 0x18);
                x23 = MEM64(this.npcPilot + 0x98);
                goto L_2069FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(this.npcPilot + 0x18);
            x23 = MEM64(this.npcPilot + 0x98);
            L_2069FC4:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2069FF0;
            }
            t4 = Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.DecreaseHostileTargetScoreBasedOnCombatRating(this, target, x20, x3);
            f9 = t4;
            L_2069FF0:
            if (x20 == 0) goto L_206A314;
            if (MEM32(x20 + 0x2C) >= 0) {
                f0 = MEM32(x20 + 0x2C);
                goto L_206A01C;
            }
            f0 = (((f8 - MEM32(x20 + 0x2C)) * MEM32(x20 + 0x28)) / (MEM32(x20 + 0x30) - MEM32(x20 + 0x2C)));
            goto L_206A04C;
            L_206A01C:
            f0 = ((((f8 + -0x3db80000) / (f0 + -0x3db80000)) >= 0 ? min(((f8 + -0x3db80000) / (f0 + -0x3db80000)), ?) : 0) * MEM32(x20 + 0x28));
            L_206A04C:
            if (f8 >= 0) {
                f14 = (f9 + f0);
                goto L_206A11C;
            }
            if (target == 0) goto L_206A314;
            t5 = INDIRECT_CALL(MEM64(MEM64(target) + 0x1B8))(target, MEM64(MEM64(target) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t5;
                goto L_206A314;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = (f9 + f0);
                f8 = f0;
                f9 = f1;
                goto L_206A0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = (f9 + f0);
            f8 = f0;
            f9 = f1;
            L_206A0C0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f13);
                f8 = (f8 - f11);
                f9 = (f9 - f12);
                goto L_206A0E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f13);
            f8 = (f8 - f11);
            f9 = (f9 - f12);
            L_206A0E4:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= *(0x2ADDC54)) goto L_206A124;
            f10 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f8 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f9 = (f9 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            goto L_206A15C;
            L_206A11C:
            if (target != 0) goto L_206A19C;
            goto L_206A314;
            L_206A124:
            if (*(0x3B0666F) != 0) goto L_206A144;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_206A144:
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            L_206A15C:
            t7 = UnityEngine.Component.get_transform(x21);
            if (t7 == 0) {
                x0 = t7;
                goto L_206A314;
            }
            UnityEngine.Transform.get_forward(t7);
            if (((f10 * f2) + ((f8 * f0) + (f9 * f1))) <= 0) goto L_206A19C;
            f14 = (f14 + (((f10 * f2) + ((f8 * f0) + (f9 * f1))) * MEM32(x20 + 0x18)));
            L_206A19C:
            t8 = Pixelfactor.IP.Engine.Unit.get_IsArmed(target);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_206A230;
            }
            if (MEM64(target + 0xE0) == 0) {
                x0 = MEM64(target + 0xE0);
                goto L_206A314;
            }
            t9 = Pixelfactor.IP.Engine.UnitClass.get_IsTurret(MEM64(target + 0xE0));
            if ((t9 & 1) == 0) goto L_206A1C8;
            f14 = (f14 + MEM32(x20 + 0x34));
            L_206A1C8:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f8 = MEM32(x20 + 0x38);
                x22 = MEM64(target + 0x88);
                goto L_206A1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f8 = MEM32(x20 + 0x38);
            x22 = MEM64(target + 0x88);
            L_206A1E0:
            t10 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t10 & 1) == 0) {
                f14 = (f14 + f8);
                x0 = t10;
                goto L_206A230;
            }
            if (MEM64(target + 0x88) == 0) {
                x0 = t10;
                goto L_206A314;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f14 = (f14 + f8);
                x22 = MEM64(MEM64(target + 0x88) + 0x140);
                goto L_206A214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f14 = (f14 + f8);
            x22 = MEM64(MEM64(target + 0x88) + 0x140);
            L_206A214:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_206A230;
            }
            f14 = (f14 + MEM32(x20 + 0x3C));
            x0 = t11;
            L_206A230:
            if (MEM64(target + 0xE0) == 0) goto L_206A314;
            if (x21 == 0) goto L_206A314;
            if (MEM64(x21 + 0xE0) == 0) goto L_206A314;
            if (MEM32(MEM64(target + 0xE0) + 0x9C) != MEM32(MEM64(x21 + 0xE0) + 0x9C)) goto L_206A25C;
            f14 = (f14 + MEM32(x20 + 0x40));
            L_206A25C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_206A26C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_206A26C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_206A288;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_206A288:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_206A29C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_206A29C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206A314;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590);
                goto L_206A314;
            }
            t12 = Pixelfactor.IP.Engine.UnitRecentAttacksLog.IsUnitAttackingUnit(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590), target, x21, 0);
            if ((t12 & 1) == 0) goto L_206A2D0;
            f14 = (f14 + MEM32(x20 + 0x44));
            L_206A2D0:
            t13 = UnityEngine.Random.get_value();
            return x0;
            L_206A314:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206AD74 Offset: 0x206AD74
        private float DecreaseHostileTargetScoreBasedOnCombatRating(Unit target, NpcTargetSearchSettings gs, float curScore)
        {
            Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.GetTargetCombatRating(this, target);
            if (this.npcPilot == 0) goto L_206ADDC;
            t1 = Pixelfactor.IP.Engine.AICombatProbabilityCalculator.GetSimpleFleetProbabilityAgainstRating(MEM64(this.npcPilot + 0x98), 0);
            if (t1 >= 0) {
                f8 = f0;
                goto L_206ADC8;
            }
            if (gs == 0) goto L_206ADDC;
            f8 = ((((? - t1) + (? - t1)) * MEM32(gs + 0x54)) + f0);
            L_206ADC8:
            return x0;
            L_206ADDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206ADE0 Offset: 0x206ADE0
        private float GetTargetCombatRating(Unit target)
        {
            if ((*(0x3B0B6B9) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_206AE20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B6B9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_206AE20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_206AE38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_206AE38:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(target);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_206AE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_206AE5C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_206AE84;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_206AE9C;
            }
            return t2;
            L_206AE84:
            if (target == 0) goto L_206AE9C;
            return Pixelfactor.IP.Engine.Unit.get_CombatRating(target); // tail call
            L_206AE9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206AEA0 Offset: 0x206AEA0
        private static void .cctor()
        {
            if ((*(0x3B0B6BA) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<AISpecificTarget>));
                goto L_206AEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AISpecificTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AISpecificTarget>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
            *(0x3B0B6BA) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<AISpecificTarget>));
            L_206AEE8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_206AF34;
            System.Collections.Generic.List<AISpecificTarget>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter) + 0xB8), x0); // tail call
            return;
            L_206AF34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
