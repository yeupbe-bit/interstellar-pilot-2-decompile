// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Broadcasting
// TypeDefIndex: 2277
// ============================================================================
namespace Pixelfactor.IP.Engine.Broadcasting
{
    public class Broadcaster
    {
        // ---- Fields ----
        public int LastBroadCastId; // 0x10
        private List<Broadcast> broadcasts; // 0x18
        private int startBroadcastId; // 0x20
        public int MaxBroadcastsBeforeTrim; // 0x24
        private HashSet<Faction> broadcastedFactions; // 0x28
        private Queue<Broadcast> broadcastQueue; // 0x30
        private BroadcastOperation broadcastOperation; // 0x38

        // ---- Methods ----

        // RVA: 0x2147F98 Offset: 0x2147F98
        public void Update()
        {
            if ((*(0x3B0BF1D) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_2147FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Broadcast>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Broadcast>.get_Count()));
            *(0x3B0BF1D) = 1;
            L_2147FD0:
            if (this.broadcastOperation == 0) goto L_2148034;
            if (MEM64(this.broadcastOperation + 0x10) == 0) {
                x19 = this.broadcastOperation;
                goto L_2147FF0;
            }
            Pixelfactor.IP.Engine.Broadcasting.BroadcastOperation.Tick(this.broadcastOperation); // tail call
            return;
            L_2147FF0:
            if (this.broadcastQueue == 0) {
                x0 = this.broadcastQueue;
                goto L_2148034;
            }
            if (MEM32(this.broadcastQueue + 0x20) < 1) goto L_2148028;
            t1 = System.Collections.Generic.Queue<object>.Dequeue(this.broadcastQueue);
            Pixelfactor.IP.Engine.Broadcasting.BroadcastOperation.Start(x19, t1); // tail call
            return;
            L_2148028:
            return;
            L_2148034:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21486C0 Offset: 0x21486C0
        internal void BroadcastAttack(Faction attackingFaction, Fleet attackingFleet, Unit targetUnit, bool immediate = False)
        {
            if ((*(0x3B0BF1E) & 1) != 0) {
                x1 = attackingFaction;
                x19 = immediate;
                x2 = attackingFleet;
                x20 = this;
                x21 = targetUnit;
                x23 = attackingFleet;
                x24 = attackingFaction;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = targetUnit;
                x4 = immediate;
                goto L_2148724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BF1E) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_2148724:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2148734;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2148734:
            t1 = UnityEngine.Object.op_Equality(targetUnit, 0);
            if ((t1 & 1) == 0) goto L_214875C;
            return;
            L_214875C:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            if (x0 == 0) goto L_21488DC;
            MEM32(x0 + 0x10) = -1;
            MEM32(x0 + 0x18) = 1;
            System.Object.ctor(x0);
            MEM64(x0 + 0x60) = attackingFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), attackingFaction);
            if (attackingFleet == 0) goto L_21488DC;
            MEM64(x0 + 0x48) = MEM64(attackingFleet + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x48), MEM64(attackingFleet + 0x20));
            t2 = INDIRECT_CALL(MEM64(MEM64(attackingFleet) + 0x1B8))(attackingFleet, MEM64(MEM64(attackingFleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x50) = f0;
            MEM64(x0 + 0x58) = f1;
            MEM32(x0 + 0x58) = f2;
            MEM64(x0 + 0x28) = attackingFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), attackingFaction);
            t3 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(attackingFleet);
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            t4 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(attackingFleet);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = x0;
                x24 = t4;
                goto L_2148818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = x0;
            x24 = t4;
            L_2148818:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) {
                x1 = 0;
                goto L_214886C;
            }
            t6 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(attackingFleet);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x23 = t6;
                goto L_214885C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = t6;
            L_214885C:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x23);
            x1 = t7;
            L_214886C:
            MEM64(x22 + 0x30) = x1;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x1);
            t8 = UnityEngine.Time.get_time();
            MEM32((x22 + 0x30) + 0x10) = t8;
            MEM32((x22 + 0x30) - 0x1C) = 3;
            if (targetUnit == 0) goto L_21488DC;
            MEM64(x22 + 0x68) = MEM64(targetUnit + 0xA8);
            IL2CPP_WRITE_BARRIER((x22 + 0x68), MEM64(targetUnit + 0xA8));
            MEM64(x22 + 0x70) = targetUnit;
            IL2CPP_WRITE_BARRIER((x22 + 0x70), targetUnit);
            MEM32(x22 + 0x18) = 1;
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.BroadcastInternal(this, x22, (immediate & 1)); // tail call
            return;
            L_21488DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2148A94 Offset: 0x2148A94
        public void BroadcastAdvert(Unit unit, int range = 1, bool immediate = False)
        {
            if ((*(0x3B0BF1F) & 1) != 0) {
                x1 = unit;
                x19 = immediate;
                x2 = range;
                x20 = range;
                x21 = this;
                x22 = unit;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
                x3 = immediate;
                goto L_2148ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            *(0x3B0BF1F) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            L_2148ADC:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2148B80;
            MEM32(x0 + 0x10) = -1;
            MEM32(x0 + 0x18) = 1;
            System.Object.ctor(x0);
            if (unit == 0) goto L_2148B80;
            MEM64(x0 + 0x48) = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x48), MEM64(unit + 0x20));
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x50) = f0;
            MEM64(x0 + 0x58) = f1;
            MEM32(x0 + 0x58) = f2;
            MEM64(x0 + 0x28) = MEM64(unit + 0xA8);
            IL2CPP_WRITE_BARRIER((x0 + 0x28), MEM64(unit + 0xA8));
            MEM64(x0 + 0x20) = unit;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), unit);
            t2 = UnityEngine.Time.get_time();
            MEM32(x0 + 0x40) = t2;
            MEM32(x0 + 0x14) = 0;
            MEM32(x0 + 0x18) = range;
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.BroadcastInternal(this, x0, (immediate & 1)); // tail call
            return;
            L_2148B80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213141C Offset: 0x213141C
        public void BroadcastConstructedStation(Unit unit, int range = 3, bool immediate = False)
        {
            if ((*(0x3B0BF20) & 1) != 0) {
                x1 = unit;
                x19 = immediate;
                x2 = range;
                x20 = range;
                x21 = this;
                x22 = unit;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
                x3 = immediate;
                goto L_2131464;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            *(0x3B0BF20) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            L_2131464:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_213151C;
            MEM32(x0 + 0x10) = -1;
            MEM32(x0 + 0x18) = 1;
            System.Object.ctor(x0);
            if (unit == 0) goto L_213151C;
            MEM64(x0 + 0x48) = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x48), MEM64(unit + 0x20));
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x50) = f0;
            MEM64(x0 + 0x58) = f1;
            MEM32(x0 + 0x58) = f2;
            MEM64(x0 + 0x28) = MEM64(unit + 0xA8);
            IL2CPP_WRITE_BARRIER((x0 + 0x28), MEM64(unit + 0xA8));
            MEM64(x0 + 0x20) = unit;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), unit);
            MEM64(x0 + 0x70) = unit;
            IL2CPP_WRITE_BARRIER((x0 + 0x70), unit);
            t2 = UnityEngine.Time.get_time();
            MEM32(x0 + 0x40) = t2;
            MEM32(x0 + 0x14) = 2;
            MEM32(x0 + 0x18) = range;
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.BroadcastInternal(this, x0, (immediate & 1)); // tail call
            return;
            L_213151C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2148B84 Offset: 0x2148B84
        public void BroadcastAbandoningShip(Unit unit, int range = 1, bool immediate = False)
        {
            if ((*(0x3B0BF21) & 1) != 0) {
                x1 = unit;
                x19 = immediate;
                x2 = range;
                x20 = range;
                x21 = this;
                x22 = unit;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
                x3 = immediate;
                goto L_2148BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BF21) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Broadcasting.Broadcast));
            L_2148BD8:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2148CC4;
            MEM32(x0 + 0x10) = -1;
            MEM32(x0 + 0x18) = 1;
            System.Object.ctor(x0);
            if (unit == 0) goto L_2148CC4;
            MEM64(x0 + 0x48) = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x48), MEM64(unit + 0x20));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x23 = x0;
                goto L_2148C2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = x0;
            L_2148C2C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(unit);
            MEM64(x23 + 0x30) = t1;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), t1);
            t2 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64(x23 + 0x50) = f0;
            MEM64(x23 + 0x58) = f1;
            MEM32(x23 + 0x58) = f2;
            MEM64(x23 + 0x28) = MEM64(unit + 0xA8);
            IL2CPP_WRITE_BARRIER((x23 + 0x28), MEM64(unit + 0xA8));
            MEM64(x23 + 0x20) = unit;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), unit);
            MEM64(x23 + 0x70) = unit;
            IL2CPP_WRITE_BARRIER((x23 + 0x70), unit);
            t3 = UnityEngine.Time.get_time();
            MEM32(x23 + 0x40) = t3;
            MEM32(x23 + 0x14) = 4;
            MEM32(x23 + 0x18) = range;
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.BroadcastInternal(this, x23, (immediate & 1)); // tail call
            return;
            L_2148CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21488E0 Offset: 0x21488E0
        public void BroadcastInternal(Broadcast broadcast, bool immediate)
        {
            if ((*(0x3B0BF22) & 1) != 0) {
                x1 = broadcast;
                x19 = broadcast;
                x2 = immediate;
                x20 = immediate;
                x21 = this;
                goto L_214893C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Broadcast>.Enqueue()));
            *(0x3B0BF22) = 1;
            L_214893C:
            if (this.broadcasts == 0) {
                x0 = this.broadcasts;
                goto L_2148A90;
            }
            if (broadcast == 0) {
                x0 = this.broadcasts;
                goto L_2148A90;
            }
            MEM32(broadcast + 0x10) = MEM32(this.broadcasts + 0x18);
            this.LastBroadCastId = MEM32(this.broadcasts + 0x18);
            MEM32(this.broadcasts + 0x1C) = (MEM32(this.broadcasts + 0x1C) + 1);
            if (MEM64(this.broadcasts + 0x10) == 0) {
                x0 = this.broadcasts;
                goto L_2148A90;
            }
            if (MEM32(this.broadcasts + 0x18) >= MEM32(MEM64(this.broadcasts + 0x10) + 0x18)) {
                x0 = this.broadcasts;
                x10 = methodof(System.Collections.Generic.List<Broadcast>.Add());
                goto L_21489A0;
            }
            MEM32(this.broadcasts + 0x18) = (MEM32(this.broadcasts + 0x18) + 1);
            MEM64((MEM64(this.broadcasts + 0x10) + (int)(MEM32(this.broadcasts + 0x18))) + 0x20) = broadcast;
            IL2CPP_WRITE_BARRIER(((MEM64(this.broadcasts + 0x10) + (int)(MEM32(this.broadcasts + 0x18))) + 0x20), broadcast);
            goto L_21489B4;
            L_21489A0:
            System.Collections.Generic.List<object>.AddWithResize(x0, broadcast);
            L_21489B4:
            if (MEM32(broadcast + 0x14) != 1) goto L_2148A2C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21489D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21489D8:
            if (*(0x3B067FB) != 0) goto L_21489F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21489F8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2148A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2148A0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2148A90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_2148A90;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1C) + 1);
            L_2148A2C:
            if (this.broadcasts == 0) goto L_2148A90;
            if (MEM32(this.broadcasts + 0x18) <= this.MaxBroadcastsBeforeTrim) goto L_2148A4C;
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.Trim(this);
            L_2148A4C:
            if ((immediate & 1) == 0) goto L_2148A68;
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.ApplyBroadcastImmediate(this, broadcast); // tail call
            return;
            L_2148A68:
            if (this.broadcastQueue == 0) {
                x0 = this.broadcastQueue;
                goto L_2148A90;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.broadcastQueue, broadcast); // tail call
            return;
            L_2148A90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2148D64 Offset: 0x2148D64
        private void ApplyBroadcastImmediate(Broadcast broadcast)
        {
            if ((*(0x3B0BF23) & 1) != 0) {
                x1 = broadcast;
                x19 = broadcast;
                x20 = this;
                goto L_2148E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF23) = 1;
            L_2148E2C:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_40 = f0;
            local_48 = f0;
            local_30 = 0;
            local_38 = 0;
            if (this.broadcastedFactions == 0) {
                x0 = this.broadcastedFactions;
                goto L_2149148;
            }
            System.Collections.Generic.HashSet<object>.Clear(this.broadcastedFactions);
            if (broadcast == 0) goto L_2149148;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(broadcast + 0x48);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2148E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(broadcast + 0x48);
            x23 = &slot(typeof(UnityEngine.Object));
            L_2148E78:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21490F0;
            if (MEM64(broadcast + 0x48) == 0) {
                x0 = t1;
                goto L_2149148;
            }
            if (MEM64(MEM64(broadcast + 0x48) + 0x18) == 0) {
                x0 = MEM64(MEM64(broadcast + 0x48) + 0x18);
                goto L_2149148;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(MEM64(broadcast + 0x48) + 0x18));
            local_60 = local_10;
            local_70 = local_20;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Faction>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Faction>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<Faction>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_2148EF0:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2148F18;
            }
            if (this.broadcastedFactions == 0) {
                x0 = this.broadcastedFactions;
                goto L_2149130;
            }
            t4 = System.Collections.Generic.HashSet<object>.Add(this.broadcastedFactions, local_20);
            x0 = t4;
            goto L_2148EF0;
            L_2148F18:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            L_2148F24:
            if (MEM64(broadcast + 0x48) == 0) goto L_2149148;
            if (MEM64(MEM64(broadcast + 0x48) + 0xB8) == 0) {
                x0 = MEM64(MEM64(broadcast + 0x48) + 0xB8);
                goto L_2149148;
            }
            t5 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(MEM64(broadcast + 0x48) + 0xB8));
            local_40 = local_10;
            local_48 = local_18;
            x0 = t5;
            L_2148F48:
            t6 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x40));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2149044;
            }
            local_30 = local_50;
            t7 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x30));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2148F48;
            }
            if (local_50 == 0) {
                x0 = t7;
                goto L_2149138;
            }
            if (MEM64(local_50 + 0x18) == 0) {
                x0 = MEM64(local_50 + 0x18);
                goto L_214913C;
            }
            t8 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(local_50 + 0x18));
            local_60 = local_10;
            local_70 = local_20;
            x0 = t8;
            L_2148F9C:
            t9 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2148FE0;
            }
            if (this.broadcastedFactions == 0) {
                x0 = this.broadcastedFactions;
                goto L_2149008;
            }
            t10 = System.Collections.Generic.HashSet<object>.Contains(this.broadcastedFactions, x21);
            if ((t10 & 1) != 0) {
                x0 = t10;
                goto L_2148F9C;
            }
            if (this.broadcastedFactions == 0) {
                x0 = this.broadcastedFactions;
                goto L_2149010;
            }
            t11 = System.Collections.Generic.HashSet<object>.Add(this.broadcastedFactions, x21);
            x0 = t11;
            goto L_2148F9C;
            L_2148FE0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (0 != 0) {
                x21 = 0;
                x26 = 6;
                goto L_2149140;
            }
            if (6 == 6) {
                x21 = 0;
                x26 = 6;
                goto L_2148F48;
            }
            if (6 == 0) {
                x21 = 0;
                x26 = 6;
                goto L_2148F48;
            }
            goto L_21490DC;
            L_2149008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2149130;
            L_2149010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2149130;
            L_2149044:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            L_2149058:
            if (this.broadcastedFactions == 0) {
                x0 = this.broadcastedFactions;
                goto L_2149148;
            }
            t12 = System.Collections.Generic.HashSet<object>.GetEnumerator(this.broadcastedFactions);
            local_60 = local_10;
            local_70 = local_20;
            x0 = t12;
            L_214907C:
            t13 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_21490CC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21490A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21490A0:
            t14 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_214907C;
            }
            if (this == 0) {
                x0 = t14;
                goto L_2149134;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ProcessBroadcastedMessage(this, broadcast);
            goto L_214907C;
            L_21490CC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            goto L_21490F0;
            L_21490DC:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            L_21490F0:
            return;
            L_2149130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2149134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2149138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214913C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2149140:
            il2cpp_helper_0xAF5570(x21);
            L_2149148:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2149180;
            L_2149180:
            local_0 = x1;
            local_8 = x0;
            if (x1 != 1) goto L_21491C0;
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (MEM64(t15) == 0) {
                x21 = MEM64(t15);
                goto L_2149058;
            }
            il2cpp_helper_0xAF5570(MEM64(t15));
            L_21491C0:
            x21 = 0;
            goto L_21491CC;
            L_21491CC:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (x21 == 0) goto L_2149298;
            il2cpp_helper_0xAF5570(x21);
            local_8 = x0;
            if (x1 != 1) goto L_2149220;
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t17) == 0) goto L_21490F0;
            il2cpp_helper_0xAF5570(MEM64(t17));
            L_2149220:
            x19 = 0;
            goto L_214922C;
            L_214922C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 == 0) goto L_2149298;
            il2cpp_helper_0xAF5570(x19);
            L_2149248:
            local_8 = x0;
            if (x1 != 1) goto L_214927C;
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t19) == 0) {
                x26 = MEM64(t19);
                goto L_2148F24;
            }
            il2cpp_helper_0xAF5570(MEM64(t19));
            L_214927C:
            x26 = 0;
            goto L_2149288;
            L_2149288:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (x26 != 0) goto L_21492A0;
            L_2149298:
            _Unwind_Resume(x0);
            L_21492A0:
            il2cpp_helper_0xAF5570(x26);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2148CC8 Offset: 0x2148CC8
        private void Trim()
        {
            if ((*(0x3B0BF24) & 1) != 0) {
                x19 = this;
                goto L_2148D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.RemoveRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            *(0x3B0BF24) = 1;
            L_2148D00:
            if (this.broadcasts == 0) {
                x0 = this.broadcasts;
                goto L_2148D60;
            }
            System.Collections.Generic.List<object>.RemoveRange(this.broadcasts, 0, ((this.MaxBroadcastsBeforeTrim < 0 ? (this.MaxBroadcastsBeforeTrim + 1) : this.MaxBroadcastsBeforeTrim) >>s 1));
            if (this.broadcasts == 0) {
                x0 = this.broadcasts;
                goto L_2148D60;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.broadcasts, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_2148D60;
            }
            this.startBroadcastId = MEM32(t1 + 0x10);
            return;
            L_2148D60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21492AC Offset: 0x21492AC
        public Broadcast GetNextBroadcast(int lastProcessedBroadcastId)
        {
            if ((*(0x3B0BF25) & 1) != 0) {
                x1 = lastProcessedBroadcastId;
                x19 = lastProcessedBroadcastId;
                x20 = this;
                goto L_21492E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>.get_Item()));
            *(0x3B0BF25) = 1;
            L_21492E8:
            if (this.LastBroadCastId <= lastProcessedBroadcastId) goto L_2149328;
            if (this.broadcasts == 0) {
                x0 = this.broadcasts;
                goto L_2149338;
            }
            if (MEM32(this.broadcasts + 0x18) == 0) goto L_2149328;
            return System.Collections.Generic.List<object>.get_Item(this.broadcasts, ((lastProcessedBroadcastId - this.startBroadcastId) & ~ (lastProcessedBroadcastId - this.startBroadcastId))); // tail call
            L_2149328:
            return 0;
            L_2149338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214933C Offset: 0x214933C
        public void .ctor()
        {
            if ((*(0x3B0BF26) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Broadcast>));
                goto L_21493BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Broadcasting.BroadcastOperation));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Broadcast>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Broadcast>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Broadcast>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Broadcast>));
            *(0x3B0BF26) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Broadcast>));
            L_21493BC:
            this.LastBroadCastId = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21494C0;
            System.Collections.Generic.List<object>.ctor(x0, 0x20);
            this.broadcasts = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            MEM32((this + 0x18) + 0xC) = 0x64;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<Faction>));
            if (x0 == 0) goto L_21494C0;
            System.Collections.Generic.HashSet<object>.ctor(x0, 0x10);
            this.broadcastedFactions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<Broadcast>));
            if (x0 == 0) goto L_21494C0;
            System.Collections.Generic.Queue<object>.ctor(x0, 8);
            this.broadcastQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Broadcasting.BroadcastOperation));
            if (x0 == 0) goto L_21494C0;
            Pixelfactor.IP.Engine.Broadcasting.BroadcastOperation.ctor(x0);
            this.broadcastOperation = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            System.Object.ctor(this); // tail call
            return;
            L_21494C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
