// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1886
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveExploreOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        private static List<Wormhole> wormholeCache; // 0x0
        public ExploreOrder ExploreObjective; // 0x50
        private Vector3 currentTargetSectorPosition; // 0x58
        private Sector currentTargetSector; // 0x68
        private Wormhole currentTargetWormhole; // 0x70
        private float nextFindTargetTime; // 0x78
        private float lastTimeChangedTargetSector; // 0x7C
        private const float probabilityOfExploringWormholes = 0.2;

        // ---- Methods ----

        // RVA: 0x2094C90 Offset: 0x2094C90
        protected override void onFleetReachedTarget()
        {
            if ((*(0x3B0B878) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2094CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B878) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2094CC8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x70);
                x21 = this.currentTargetWormhole;
                goto L_2094CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x70);
            x21 = this.currentTargetWormhole;
            L_2094CE0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2094D40;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_2094D74;
            }
            if (MEM64(x20) == 0) {
                x0 = t1;
                goto L_2094D74;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = MEM64(MEM64(x20) + 0x18);
                goto L_2094D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = MEM64(MEM64(x20) + 0x18);
            L_2094D1C:
            t2 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t2 & 1) == 0) goto L_2094D40;
            return;
            L_2094D40:
            this.currentTargetSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0);
            this.currentTargetWormhole = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder.FindNewExplorationTarget(this); // tail call
            return;
            L_2094D74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094D78 Offset: 0x2094D78
        private void ClearExplorationTarget()
        {
            this.currentTargetSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0);
            this.currentTargetWormhole = 0;
            IL2CPP_WRITE_BARRIER((this + 0x70), 0); // tail call
            return;
        }

        // RVA: 0x2094E64 Offset: 0x2094E64
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B879) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2094E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B879) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2094E9C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x70);
                x21 = this.currentTargetWormhole;
                goto L_2094EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x70);
            x21 = this.currentTargetWormhole;
            L_2094EB4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2094F3C;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_2094F50;
            }
            if (MEM64(x20) == 0) {
                x0 = t1;
                goto L_2094F50;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = MEM64(MEM64(x20) + 0x18);
                goto L_2094EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = MEM64(MEM64(x20) + 0x18);
            L_2094EF0:
            t2 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t2 & 1) == 0) goto L_2094F3C;
            this.currentTargetSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0);
            MEM64((this + 0x68) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            t3 = UnityEngine.Time.get_time();
            MEM32((this + 0x68) + 0x10) = (t3 + ?);
            L_2094F3C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder.FindTargetPeriodicallyIfNone(this); // tail call
            return;
            L_2094F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094F78 Offset: 0x2094F78
        private void FindTargetPeriodicallyIfNone()
        {
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder.get_HasNoTarget(this);
            if ((t1 & 1) == 0) goto L_2094FB8;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.nextFindTargetTime) goto L_2094FB8;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder.FindNewExplorationTarget(this);
            t3 = UnityEngine.Time.get_time();
            this.nextFindTargetTime = (t3 + ?);
            L_2094FB8:
            return;
        }

        // RVA: 0x2094F54 Offset: 0x2094F54
        private void SetNextFindTargetTime()
        {
            t1 = UnityEngine.Time.get_time();
            this.nextFindTargetTime = (t1 + ?);
            return;
        }

        // RVA: 0x2094FC0 Offset: 0x2094FC0
        private bool get_HasNoTarget()
        {
            if ((*(0x3B0B87A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2094FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B87A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2094FF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentTargetSector;
                goto L_2095008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentTargetSector;
            L_2095008:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2095048;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.currentTargetWormhole;
                goto L_2095030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.currentTargetWormhole;
            L_2095030:
            return UnityEngine.Object.op_Equality(x19, 0); // tail call
            L_2095048:
            return 0;
        }

        // RVA: 0x2094DA0 Offset: 0x2094DA0
        private void FindNewExplorationTarget()
        {
            if ((*(0x3B0B87B) & 1) != 0) {
                x19 = this;
                goto L_2094DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B87B) = 1;
            L_2094DCC:
            t1 = UnityEngine.Random.get_value();
            if (t1 >= 0) goto L_2094E54;
            t2 = UnityEngine.Time.get_time();
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder.GetBestWormholeInCurrentSector(this, ((t2 - this.lastTimeChangedTargetSector) > 0x43b40000 ? 1 : 0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                goto L_2094E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            L_2094E2C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2094E54;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder.SetTargetToWormhole(this, x20); // tail call
            return;
            L_2094E54:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder.SetTargetToRandomPositionInCurrentSector(this); // tail call
            return;
        }

        // RVA: 0x20955F8 Offset: 0x20955F8
        public override void OnFleetSectorChanged(Sector oldSector)
        {
            t1 = UnityEngine.Time.get_time();
            this.lastTimeChangedTargetSector = t1;
            return;
        }

        // RVA: 0x2095510 Offset: 0x2095510
        private void SetTargetToRandomPositionInCurrentSector()
        {
            if ((*(0x3B0B87C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2095540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B87C) = 1;
            L_2095540:
            if (MEM64(this + 0x38) == 0) goto L_20955F4;
            this.currentTargetSector = MEM64(MEM64(this + 0x38) + 0x20);
            IL2CPP_WRITE_BARRIER((this + 0x68), MEM64(MEM64(this + 0x38) + 0x20));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64((this + 0x68));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2095578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64((this + 0x68));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2095578:
            if (*(0x3B07B16) != 0) goto L_2095598;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2095598:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20955AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20955AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20955F4;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(x20, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4), 0, x3, x4);
            this.currentTargetSectorPosition = f0;
            MEM64(this + 0x60) = f1;
            MEM32(this + 0x60) = f2;
            return;
            L_20955F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20953D0 Offset: 0x20953D0
        private void SetTargetToWormhole(Wormhole wormhole)
        {
            t1 = UnityEngine.Time.get_time();
            this.lastTimeChangedTargetSector = t1;
            if (MEM64(this + 0x38) == 0) goto L_209550C;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) goto L_209550C;
            if (wormhole == 0) goto L_209550C;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0);
                goto L_209550C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0), MEM64(wormhole + 0x68), 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x19 = this;
                x20 = wormhole;
                goto L_209545C;
            }
            this.currentTargetSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0);
            this.currentTargetWormhole = wormhole;
            IL2CPP_WRITE_BARRIER((this + 0x70), wormhole); // tail call
            return;
            L_209545C:
            if (MEM64(wormhole + 0x68) == 0) goto L_209550C;
            MEM64(x19 + 0x68) = MEM64(MEM64(wormhole + 0x68) + 0x20);
            IL2CPP_WRITE_BARRIER((x19 + 0x68), MEM64(MEM64(wormhole + 0x68) + 0x20));
            if (MEM64(wormhole + 0x68) == 0) {
                x0 = MEM64(wormhole + 0x68);
                goto L_209550C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(wormhole + 0x68)) + 0x1B8))(MEM64(wormhole + 0x68), MEM64(MEM64(MEM64(wormhole + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(wormhole + 0x68) == 0) {
                x0 = MEM64(wormhole + 0x68);
                goto L_209550C;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(wormhole + 0x68));
            if (t4 == 0) {
                x0 = t4;
                goto L_209550C;
            }
            UnityEngine.Transform.get_forward(t4);
            t5 = UnityEngine.Random.Range(0, x1);
            MEM64(x19 + 0x58) = (f0 + (f0 * t5));
            MEM64(x19 + 0x60) = (f1 + (f1 * t5));
            MEM32(x19 + 0x60) = (f2 + (f2 * t5));
            return;
            L_209550C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2095058 Offset: 0x2095058
        private Wormhole GetBestWormholeInCurrentSector(bool considerExploredWormholes)
        {
            if ((*(0x3B0B87D) & 1) != 0) {
                x0 = this;
                x1 = considerExploredWormholes;
                x19 = considerExploredWormholes;
                x20 = this;
                goto L_20950DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B87D) = 1;
            L_20950DC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM64(this + 0x38) == 0) goto L_2095310;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) goto L_2095310;
            if (MEM64(MEM64(this + 0x38) + 0x20) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x20);
                goto L_2095310;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(MEM64(MEM64(this + 0x38) + 0x20), 8);
            if (t1 == 0) goto L_20952CC;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            f0 = 0;
            x0 = t2;
            x21 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xA0);
            x22 = &slot(typeof(System.Math));
            x23 = 0;
            x24 = 0;
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = (considerExploredWormholes ^ 1);
            L_209515C:
            f14 = f0;
            x19 = x23;
            x25 = x24;
            L_2095168:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20952B4;
            }
            if (x29 == 0) {
                x0 = t3;
                goto L_2095304;
            }
            if (local_bb8 == 0) {
                x0 = t3;
                goto L_2095308;
            }
            if (MEM8(local_bb8 + 0x30) != 0) {
                x0 = t3;
                goto L_2095168;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = local_bb8;
                x24 = MEM64(local_bb8 + 0x18);
                goto L_20951A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = local_bb8;
            x24 = MEM64(local_bb8 + 0x18);
            L_20951A4:
            t4 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_2095168;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_209530C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.HasWormholeBeenEntered(x21, local_bb8);
            if (((t5 & x28) & 1) != 0) {
                x0 = t5;
                goto L_2095168;
            }
            t6 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder.CanEnterWormhole(this, x23);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2095168;
            }
            if (MEM64(x23 + 0x68) == 0) {
                x0 = MEM64(x23 + 0x68);
                goto L_2095314;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(x23 + 0x68)) + 0x1B8))(MEM64(x23 + 0x68), MEM64(MEM64(MEM64(x23 + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2095318;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x24 = t5;
                goto L_2095248;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            x24 = t5;
            L_2095248:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2095258;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2095258:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2095268;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2095268:
            t9 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t9 & 1) != 0) {
                f0 = sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))));
                x0 = t9;
                goto L_209515C;
            }
            if (((x25 & ~ x24) & 1) == 0) {
                x0 = t9;
                goto L_2095168;
            }
            if (sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) >= 0) {
                x0 = t9;
                goto L_2095168;
            }
            f0 = sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))));
            x0 = t9;
            goto L_209515C;
            L_20952B4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20952D0;
            L_20952CC:
            x19 = 0;
            L_20952D0:
            return x19;
            L_2095304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2095308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209530C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2095310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2095314:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2095318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_209535C;
            L_209535C:
            if (x1 != 1) {
                x20 = x0;
                goto L_2095398;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_20952D0;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x20 = x0;
            L_2095398:
            x21 = 0;
            goto L_20953A4;
            L_20953A4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20953C4;
            _Unwind_Resume(x20);
            L_20953C4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2095618 Offset: 0x2095618
        private bool CanEnterWormhole(Wormhole wormhole)
        {
            if ((*(0x3B0B87E) & 1) != 0) {
                x0 = this;
                x1 = wormhole;
                x19 = this;
                x20 = wormhole;
                goto L_2095648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0B87E) = 1;
            L_2095648:
            if (wormhole == 0) goto L_20956E4;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20956E4;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(MEM64(this + 0x38));
            if ((t1 & 1) == 0) {
                x0 = t1;
                x20 = MEM64(wormhole + 0x18);
                goto L_20956A0;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20956E4;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(MEM64(this + 0x38));
            if (t2 == 0) {
                x0 = t2;
                goto L_20956E4;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceToAdjustedForDisconnected(t2, MEM64(wormhole + 0x18));
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            if (t3 <= t4) {
                x0 = t4;
                x20 = MEM64(wormhole + 0x18);
                goto L_20956A0;
            }
            x0 = t4;
            x8 = 0;
            goto L_20956D4;
            L_20956A0:
            if (MEM64(this + 0x38) == 0) goto L_20956E4;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) goto L_20956E4;
            if (x20 == 0) goto L_20956E4;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0);
                goto L_20956E4;
            }
            t5 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0), MEM32(x20 + 0x70));
            x0 = t5;
            x8 = (t5 ^ 1);
            L_20956D4:
            return (x8 & 1);
            L_20956E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2095758 Offset: 0x2095758
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B87F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_209578C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B87F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_209578C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentTargetSector;
                goto L_20957A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentTargetSector;
            L_20957A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20957DC;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2095830;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, this.currentTargetSector, 0); // tail call
            return;
            L_20957DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentTargetWormhole;
                goto L_20957F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentTargetWormhole;
            L_20957F0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2095824;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2095830;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToWormhole(MEM64(this + 0x38), this, this.currentTargetWormhole); // tail call
            return;
            L_2095824:
            return;
            L_2095830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2095834 Offset: 0x2095834
        public override float get_BaseTargetInterceptionScoreMultiplier()
        {
            return this;
        }

        // RVA: 0x2095840 Offset: 0x2095840
        public override void OnFleetFailedToFindPathToTarget()
        {
            this.currentTargetSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0);
            this.currentTargetWormhole = 0;
            IL2CPP_WRITE_BARRIER((this + 0x70), 0); // tail call
            return;
        }

        // RVA: 0x2095868 Offset: 0x2095868
        public Vector3 get_CurrentTargetSectorPosition()
        {
            return this;
        }

        // RVA: 0x2095874 Offset: 0x2095874
        public void set_CurrentTargetSectorPosition(Vector3 value)
        {
            this.currentTargetSectorPosition = f0;
            MEM64(this + 0x60) = f1;
            MEM32(this + 0x60) = f2;
            return;
        }

        // RVA: 0x2095880 Offset: 0x2095880
        public Sector get_CurrentTargetSector()
        {
            return this.currentTargetSector;
        }

        // RVA: 0x2095888 Offset: 0x2095888
        public void set_CurrentTargetSector(Sector value)
        {
            this.currentTargetSector = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x2095890 Offset: 0x2095890
        public Wormhole get_CurrentTargetWormhole()
        {
            return this.currentTargetWormhole;
        }

        // RVA: 0x2095898 Offset: 0x2095898
        public void set_CurrentTargetWormhole(Wormhole value)
        {
            this.currentTargetWormhole = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x20958A0 Offset: 0x20958A0
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_20958CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_20958CC:
            this.currentTargetSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x60) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x2095900 Offset: 0x2095900
        private static void .cctor()
        {
            if ((*(0x3B0B880) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<Wormhole>));
                goto L_2095948;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Wormhole>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Wormhole>));
            *(0x3B0B880) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Wormhole>));
            L_2095948:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2095994;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder) + 0xB8), x0); // tail call
            return;
            L_2095994:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
