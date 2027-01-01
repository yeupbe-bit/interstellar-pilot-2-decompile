// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1921
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIAttackModule
    {
        // ---- Fields ----
        private HashSet<int> possibleAttackTargetCache; // 0x10
        private Queue<int> attackTargetProcessQueue; // 0x18
        private HashSet<int> sectorsWithHostileTargets; // 0x20
        private Queue<SearchForHostileTargetOperation> queuedTargetSearches; // 0x28
        public Faction Faction; // 0x30
        public const float AttackTargetPriority = 0.6;
        private float lastProcessedTime; // 0x38

        // ---- Methods ----

        // RVA: 0x20CDFBC Offset: 0x20CDFBC
        public bool get_IsProcessing()
        {
            if ((*(0x3B0BAB6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20CDFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.get_Count()));
            *(0x3B0BAB6) = 1;
            L_20CDFE8:
            if (this.attackTargetProcessQueue == 0) goto L_20CE008;
            return (MEM32(this.attackTargetProcessQueue + 0x20) > 0 ? 1 : 0);
            L_20CE008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CE00C Offset: 0x20CE00C
        public void Update()
        {
            if ((*(0x3B0BAB7) & 1) != 0) {
                x19 = this;
                goto L_20CE06C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<SearchForHostileTargetOperation>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<SearchForHostileTargetOperation>.Peek()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<SearchForHostileTargetOperation>.get_Count()));
            *(0x3B0BAB7) = 1;
            L_20CE06C:
            if (this.queuedTargetSearches == 0) {
                x0 = this.queuedTargetSearches;
                goto L_20CE210;
            }
            if (MEM32(this.queuedTargetSearches + 0x20) < 1) goto L_20CE1B0;
            t1 = System.Collections.Generic.Queue<object>.Peek(this.queuedTargetSearches);
            if (t1 == 0) {
                x0 = t1;
                goto L_20CE210;
            }
            if (MEM8(t1 + 0x18) == 0) {
                x20 = t1;
                goto L_20CE19C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(t1 + 0x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20CE0BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(t1 + 0x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20CE0BC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20CE180;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA8);
                goto L_20CE0E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0xA8);
            L_20CE0E4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20CE180;
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.IsUnitValidAttackTarget(this, MEM64(x20 + 0x20));
            if ((t4 & 1) == 0) goto L_20CE180;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA8);
                goto L_20CE124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x21 = MEM64(x20 + 0xA8);
            L_20CE124:
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleetIgnoreOrderCooldown(x21);
            if ((t5 & 1) == 0) goto L_20CE180;
            if (this.Faction == 0) {
                x0 = t5;
                goto L_20CE210;
            }
            if (MEM64(this.Faction + 0x1A0) == 0) {
                x0 = t5;
                goto L_20CE210;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(t5, MEM64(x20 + 0xA8), x2);
            if ((t6 & 1) == 0) goto L_20CE180;
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = MEM64(x20 + 0xA8);
                goto L_20CE210;
            }
            Pixelfactor.IP.Engine.Fleet.ClearOrders(MEM64(x20 + 0xA8));
            if (this.Faction == 0) goto L_20CE210;
            if (MEM64(this.Faction + 0x1A0) == 0) {
                x0 = MEM64(this.Faction + 0x1A0);
                goto L_20CE210;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TryOrderFleetToAttackTarget(MEM64(this.Faction + 0x1A0), MEM64(x20 + 0xA8), MEM64(x20 + 0x20));
            L_20CE180:
            if (this.queuedTargetSearches == 0) {
                x0 = this.queuedTargetSearches;
                goto L_20CE210;
            }
            System.Collections.Generic.Queue<object>.Dequeue(this.queuedTargetSearches);
            goto L_20CE1B0;
            L_20CE19C:
            UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.Process(x20, 0);
            L_20CE1B0:
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.get_IsProcessing(this);
            if ((t7 & 1) == 0) goto L_20CE1D0;
            Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.ProcessHostileTargets(this); // tail call
            return;
            L_20CE1D0:
            t8 = UnityEngine.Time.get_time();
            if (t8 <= (this.lastProcessedTime + ?)) goto L_20CE200;
            Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.StartProcessing(this); // tail call
            return;
            L_20CE200:
            return;
            L_20CE210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CE904 Offset: 0x20CE904
        private void StartProcessing()
        {
            if ((*(0x3B0BAB8) & 1) != 0) {
                x19 = this;
                goto L_20CE980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.Enqueue()));
            *(0x3B0BAB8) = 1;
            L_20CE980:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.sectorsWithHostileTargets == 0) {
                x0 = this.sectorsWithHostileTargets;
                goto L_20CEA54;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.sectorsWithHostileTargets);
            if (this.attackTargetProcessQueue == 0) {
                x0 = this.attackTargetProcessQueue;
                goto L_20CEA54;
            }
            System.Collections.Generic.Queue<int>.Clear(this.attackTargetProcessQueue);
            t1 = UnityEngine.Time.get_time();
            this.lastProcessedTime = t1;
            if (this.possibleAttackTargetCache == 0) {
                x0 = this.possibleAttackTargetCache;
                goto L_20CEA54;
            }
            t2 = System.Collections.Generic.HashSet<int>.GetEnumerator(this.possibleAttackTargetCache);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.Queue<int>.Enqueue()));
            L_20CEA08:
            t3 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20CEA30;
            }
            if (this.attackTargetProcessQueue == 0) {
                x0 = this.attackTargetProcessQueue;
                goto L_20CEA50;
            }
            System.Collections.Generic.Queue<int>.Enqueue(this.attackTargetProcessQueue, local_18);
            goto L_20CEA08;
            L_20CEA30:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            L_20CEA3C:
            return;
            L_20CEA50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20CEA54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20CEA60;
            L_20CEA60:
            if (x1 != 1) {
                x19 = x0;
                goto L_20CEA9C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_20CEA3C;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_20CEA9C:
            x20 = 0;
            goto L_20CEAA8;
            L_20CEAA8:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20CEAC8;
            _Unwind_Resume(x19);
            L_20CEAC8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20CE720 Offset: 0x20CE720
        private void ProcessHostileTargets()
        {
            if ((*(0x3B0BAB9) & 1) != 0) {
                x19 = this;
                goto L_20CE798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.get_Count()));
            *(0x3B0BAB9) = 1;
            L_20CE798:
            if (this.attackTargetProcessQueue == 0) {
                x0 = this.attackTargetProcessQueue;
                goto L_20CE8E4;
            }
            if (MEM32(this.attackTargetProcessQueue + 0x20) < 1) goto L_20CE8E8;
            x0 = this.attackTargetProcessQueue;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = (MEM32(this.attackTargetProcessQueue + 0x20) < 2 ? MEM32(this.attackTargetProcessQueue + 0x20) : 2);
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.Queue<int>.Dequeue()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x28 = 0x3b06000;
            L_20CE7EC:
            t1 = System.Collections.Generic.Queue<int>.Dequeue(x0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = t1;
                goto L_20CE80C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = t1;
            L_20CE80C:
            if (MEM8(x28 + 0x7FB) != 0) goto L_20CE820;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0x7FB) = x29;
            L_20CE820:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20CE834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20CE834:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20CE8E4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t2;
                goto L_20CE864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t2;
            L_20CE864:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20CE8D0;
            if (x21 == 0) {
                x0 = t3;
                goto L_20CE8E4;
            }
            if (MEM8(x21 + 0x30) == 0) goto L_20CE8D0;
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.IsUnitValidAttackTarget(this, x21);
            if ((t4 & 1) == 0) goto L_20CE8D0;
            if (MEM64(x21 + 0x20) == 0) {
                x0 = t4;
                goto L_20CE8E4;
            }
            if (this.sectorsWithHostileTargets == 0) {
                x0 = this.sectorsWithHostileTargets;
                goto L_20CE8E4;
            }
            t5 = System.Collections.Generic.HashSet<int>.Contains(this.sectorsWithHostileTargets, MEM32(MEM64(x21 + 0x20) + 0x70));
            if ((t5 & 1) != 0) goto L_20CE8D0;
            if (MEM64(x21 + 0x20) == 0) {
                x0 = t5;
                goto L_20CE8E4;
            }
            if (this.sectorsWithHostileTargets == 0) {
                x0 = this.sectorsWithHostileTargets;
                goto L_20CE8E4;
            }
            System.Collections.Generic.HashSet<int>.Add(this.sectorsWithHostileTargets, MEM32(MEM64(x21 + 0x20) + 0x70));
            L_20CE8D0:
            if ((x23 + 1) >= x22) goto L_20CE8E8;
            if (this.attackTargetProcessQueue != 0) {
                x0 = this.attackTargetProcessQueue;
                x23 = (x23 + 1);
                goto L_20CE7EC;
            }
            x0 = this.attackTargetProcessQueue;
            L_20CE8E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20CE8E8:
            return;
        }

        // RVA: 0x20CEAD4 Offset: 0x20CEAD4
        public HashSet<int> get_LastSearchSectorsWithHostiles()
        {
            return this.sectorsWithHostileTargets;
        }

        // RVA: 0x20CE214 Offset: 0x20CE214
        public bool IsUnitValidAttackTarget(Unit unit)
        {
            if ((*(0x3B0BABA) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20CE250;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BABA) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20CE250:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20CE260;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20CE260:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_20CE29C;
            if (unit == 0) {
                x0 = t1;
                goto L_20CE2B0;
            }
            if (MEM8(unit + 0x30) == 0) goto L_20CE29C;
            if (this.Faction == 0) {
                x0 = this.Faction;
                goto L_20CE2B0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(this.Faction, MEM64(unit + 0xA8));
            x0 = (t2 == 1 ? 1 : 0);
            goto L_20CE2A0;
            L_20CE29C:
            x0 = 0;
            L_20CE2A0:
            return x0;
            L_20CE2B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CEADC Offset: 0x20CEADC
        private float ScoreHostileTargetForAttack(Unit unit)
        {
            if ((*(0x3B0BABB) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_20CEB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BABB) = 1;
            L_20CEB24:
            if (unit == 0) goto L_20CEC58;
            if (MEM64(unit + 0x20) == 0) {
                x0 = MEM64(unit + 0x20);
                goto L_20CEC58;
            }
            t1 = Pixelfactor.IP.Engine.Sector.IsSectorANeighbourOfControllingFaction(MEM64(unit + 0x20), this.Faction, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                f10 = ((t1 & 1) != 0 ? ? : ?);
                f9 = ?;
                goto L_20CEB6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            f10 = ((t1 & 1) != 0 ? ? : ?);
            f9 = ?;
            L_20CEB6C:
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetUnitDefendOrderPriority(unit);
            if (this.Faction == 0) goto L_20CEC58;
            if (MEM64(unit + 0x20) == 0) {
                x0 = MEM64(unit + 0x20);
                goto L_20CEC58;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(unit + 0x20), MEM64(this.Faction + 0x70));
            t4 = UnityEngine.Random.get_value();
            if (this.Faction == 0) goto L_20CEC58;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = ((f10 * t2) - ((float)(t3) * f9));
                f9 = (t4 * f9);
                x21 = MEM64(unit + 0x20);
                x22 = MEM64(this.Faction + 0x70);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20CEBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = ((f10 * t2) - ((float)(t3) * f9));
            f9 = (t4 * f9);
            x21 = MEM64(unit + 0x20);
            x22 = MEM64(this.Faction + 0x70);
            x23 = &slot(typeof(UnityEngine.Object));
            L_20CEBDC:
            t5 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t5 & 1) == 0) {
                f8 = (f9 + f8);
                x0 = t5;
                goto L_20CEC00;
            }
            x0 = t5;
            goto L_20CEC40;
            L_20CEC00:
            if (MEM64(unit + 0x20) == 0) goto L_20CEC58;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = this.Faction;
                x20 = MEM64(MEM64(unit + 0x20) + 0x110);
                goto L_20CEC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = this.Faction;
            x20 = MEM64(MEM64(unit + 0x20) + 0x110);
            L_20CEC20:
            t6 = UnityEngine.Object.op_Equality(x20, x19);
            x0 = t6;
            L_20CEC40:
            return x0;
            L_20CEC58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CEDE0 Offset: 0x20CEDE0
        internal void NotifyScannedHostileTargetByFleet(Fleet scanner, Unit hostileUnit, float distance)
        {
            if ((*(0x3B0BABC) & 1) != 0) {
                x1 = scanner;
                x19 = hostileUnit;
                x2 = hostileUnit;
                x20 = this;
                x3 = distance;
                goto L_20CEE1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0BABC) = 1;
            L_20CEE1C:
            if (this.possibleAttackTargetCache == 0) {
                x0 = this.possibleAttackTargetCache;
                goto L_20CEE5C;
            }
            if (MEM32(this.possibleAttackTargetCache + 0x20) > 0x31) goto L_20CEE50;
            if (hostileUnit == 0) {
                x0 = this.possibleAttackTargetCache;
                goto L_20CEE5C;
            }
            return System.Collections.Generic.HashSet<int>.Add(this.possibleAttackTargetCache, MEM32(hostileUnit + 0xD8)); // tail call
            L_20CEE50:
            return;
            L_20CEE5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CEE60 Offset: 0x20CEE60
        internal void NotifyScannedHostileTargetByNpc(NpcPilot scanner, Unit hostileUnit, float distance)
        {
            if ((*(0x3B0BABD) & 1) != 0) {
                x1 = scanner;
                x19 = hostileUnit;
                x2 = hostileUnit;
                x20 = this;
                x3 = distance;
                goto L_20CEE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0BABD) = 1;
            L_20CEE9C:
            if (this.possibleAttackTargetCache == 0) {
                x0 = this.possibleAttackTargetCache;
                goto L_20CEEDC;
            }
            if (MEM32(this.possibleAttackTargetCache + 0x20) > 0x31) goto L_20CEED0;
            if (hostileUnit == 0) {
                x0 = this.possibleAttackTargetCache;
                goto L_20CEEDC;
            }
            return System.Collections.Generic.HashSet<int>.Add(this.possibleAttackTargetCache, MEM32(hostileUnit + 0xD8)); // tail call
            L_20CEED0:
            return;
            L_20CEEDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CEEE0 Offset: 0x20CEEE0
        public void QueueAttackSearch(Fleet fleet)
        {
            if ((*(0x3B0BABE) & 1) != 0) {
                x1 = fleet;
                x19 = this;
                x21 = fleet;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.SearchForHostileTargetOperation));
                goto L_20CEF28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<SearchForHostileTargetOperation>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.SearchForHostileTargetOperation));
            *(0x3B0BABE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.SearchForHostileTargetOperation));
            L_20CEF28:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20CEFC4;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.SearchForHostileTargetOperation.ctor(x0);
            MEM64(x0 + 0xA8) = fleet;
            IL2CPP_WRITE_BARRIER((x0 + 0xA8), fleet);
            if (fleet == 0) goto L_20CEFC4;
            t1 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(fleet);
            t2 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(fleet + 0xC8) == 0) {
                x0 = t2;
                goto L_20CEFC4;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.InitialiseAndStartSearch(x0, MEM64(fleet + 0x20), t1, this.Faction, MEM32(MEM64(fleet + 0xC8) + 0x34), 0);
            if (this.queuedTargetSearches == 0) {
                x0 = this.queuedTargetSearches;
                goto L_20CEFC4;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.queuedTargetSearches, x0); // tail call
            return;
            L_20CEFC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CEFC8 Offset: 0x20CEFC8
        public void .ctor()
        {
            if ((*(0x3B0BABF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_20CF03C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<SearchForHostileTargetOperation>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<SearchForHostileTargetOperation>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<int>));
            *(0x3B0BABF) = 1;
            x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_20CF03C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20CF12C;
            System.Collections.Generic.HashSet<int>.ctor(x0, 0x14);
            this.possibleAttackTargetCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<int>));
            if (x0 == 0) goto L_20CF12C;
            System.Collections.Generic.Queue<int>.ctor(x0, 0x14);
            this.attackTargetProcessQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20CF12C;
            System.Collections.Generic.HashSet<int>.ctor(x0, 8);
            this.sectorsWithHostileTargets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<SearchForHostileTargetOperation>));
            if (x0 == 0) goto L_20CF12C;
            System.Collections.Generic.Queue<object>.ctor(x0, 8);
            this.queuedTargetSearches = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            System.Object.ctor(this); // tail call
            return;
            L_20CF12C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
