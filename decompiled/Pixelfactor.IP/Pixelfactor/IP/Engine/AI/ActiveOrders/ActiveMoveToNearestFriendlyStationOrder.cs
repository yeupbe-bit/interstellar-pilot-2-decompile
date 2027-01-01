// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1893
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveMoveToNearestFriendlyStationOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public MoveToNearestFriendlyStationOrder MoveToNearestFriendlyStationObjective; // 0x50
        private Unit targetStation; // 0x58
        private MoveToNearestFriendlyStationSearch search; // 0x60
        private Nullable<Vector3> offsetFromTarget; // 0x68

        // ---- Methods ----

        // RVA: 0x2099158 Offset: 0x2099158
        protected override void onFleetReachedTarget()
        {
            if (this.MoveToNearestFriendlyStationObjective == 0) {
                x0 = this;
                goto L_209918C;
            }
            if (MEM8(this.MoveToNearestFriendlyStationObjective + 0x54) == 0) goto L_2099184;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_2099184:
            return;
            L_209918C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2099190 Offset: 0x2099190
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B8A8) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20991D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.MoveToNearestFriendlyStationSearch));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8A8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20991D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetStation;
                goto L_20991E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetStation;
            L_20991E4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2099230;
            if (this.search == 0) {
                x20 = (this + 0x60);
                goto L_2099260;
            }
            if (MEM8(this.search + 0x10) == 0) goto L_20992C0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder.set_TargetStation(this, MEM64(this.search + 0x18));
            this.search = 0;
            IL2CPP_WRITE_BARRIER((this + 0x60), 0); // tail call
            return;
            L_2099230:
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder.IsTargetStationValid(this, this.targetStation);
            if ((t2 & 1) == 0) goto L_209924C;
            return;
            L_209924C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder.set_TargetStation(this, 0); // tail call
            return;
            L_2099260:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.MoveToNearestFriendlyStationSearch));
            if (x0 == 0) goto L_20992D0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.MoveToNearestFriendlyStationSearch.ctor(x0);
            this.search = x0;
            IL2CPP_WRITE_BARRIER(x20, x0);
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            if (this.search == 0) {
                x0 = t3;
                goto L_20992D0;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.MoveToNearestFriendlyStationSearch.Init(this.search, MEM64(this + 0x38), t3); // tail call
            return;
            L_20992C0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.MoveToNearestFriendlyStationSearch.Search(this.search); // tail call
            return;
            L_20992D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099364 Offset: 0x2099364
        private bool IsTargetStationValid(Unit targetStation)
        {
            if ((*(0x3B0B8A9) & 1) != 0) {
                x1 = targetStation;
                x19 = targetStation;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20993A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8A9) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20993A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20993B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20993B0:
            t1 = UnityEngine.Object.op_Inequality(targetStation, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_209943C;
            }
            if (targetStation == 0) {
                x0 = t1;
                goto L_2099474;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(targetStation);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_209943C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(targetStation + 0xA8);
                goto L_20993EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(targetStation + 0xA8);
            L_20993EC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_209943C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_2099474;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(targetStation + 0xA8);
                x22 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2099420;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(targetStation + 0xA8);
            x22 = MEM64(MEM64(this + 0x38) + 0x148);
            L_2099420:
            t4 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2099454;
            }
            x0 = t4;
            x8 = 1;
            goto L_2099440;
            L_209943C:
            x8 = 0;
            L_2099440:
            return (x8 & 1);
            L_2099454:
            if (MEM64(this + 0x38) == 0) goto L_2099474;
            t5 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(targetStation, MEM64(MEM64(this + 0x38) + 0x148));
            x0 = t5;
            x8 = (t5 ^ 1);
            goto L_2099440;
            L_2099474:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099478 Offset: 0x2099478
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8AA) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20994CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Moving to " /* string literal */);
            *(0x3B0B8AA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20994CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.targetStation;
                goto L_20994E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.targetStation;
            L_20994E0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2099560;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_2099574;
            }
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = this.targetStation;
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = &slot("Moving to " /* string literal */);
                goto L_2099524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = this.targetStation;
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = &slot("Moving to " /* string literal */);
            L_2099524:
            t2 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(localFaction, x21, x20, 1, 0);
            return System.String.Concat(MEM64(x22), t2); // tail call
            L_2099560:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(x20, t2); // tail call
            L_2099574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099578 Offset: 0x2099578
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8AB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20995D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8AB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20995D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetStation;
                goto L_20995E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetStation;
            L_20995E8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2099680;
            if (this.targetStation == 0) {
                x0 = t1;
                x2 = this.targetStation;
                goto L_2099690;
            }
            if (MEM8(this.targetStation + 0x30) == 0) goto L_2099680;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                x2 = this.targetStation;
                goto L_2099690;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorObject(MEM64(this + 0x38), this, this.targetStation);
            if (this.offsetFromTarget != 0) {
                x20 = (this + 0x68);
                goto L_2099654;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder.GetRelativePositionFromTarget(this);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            MEM64((this + 0x68)) = 0;
            x20 = (this + 0x68);
            L_2099654:
            if (MEM64(this + 0x38) == 0) goto L_2099690;
            t2 = System.Nullable<Vector3>.get_Value(x20);
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) {
                x0 = t2;
                goto L_2099690;
            }
            MEM64(MEM64(MEM64(this + 0x38) + 0x190) + 0x38) = f0;
            MEM64(MEM64(MEM64(this + 0x38) + 0x190) + 0x40) = f1;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x40) = f2;
            L_2099680:
            return;
            L_2099690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099794 Offset: 0x2099794
        public Unit get_TargetStation()
        {
            return this.targetStation;
        }

        // RVA: 0x20992D4 Offset: 0x20992D4
        public void set_TargetStation(Unit value)
        {
            if ((*(0x3B0B8AC) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2099310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8AC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2099310:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x58);
                x21 = this.targetStation;
                goto L_2099324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x58);
            x21 = this.targetStation;
            L_2099324:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_2099354;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_2099354:
            return;
        }

        // RVA: 0x2099694 Offset: 0x2099694
        private Vector3 GetRelativePositionFromTarget()
        {
            if ((*(0x3B0B8AD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20996CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            *(0x3B0B8AD) = 1;
            L_20996CC:
            local_8 = 0;
            if (MEM64(this + 0x38) == 0) goto L_2099790;
            UnityEngine.Random.InitState(MEM32(MEM64(this + 0x38) + 0x198));
            t1 = UnityEngine.Random.Range(0, x1);
            t2 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (this.targetStation == 0) {
                x0 = t2;
                goto L_2099790;
            }
            if (MEM64(this.targetStation + 0xE0) == 0) {
                x0 = t2;
                goto L_2099790;
            }
            if (MEM64(MEM64(this.targetStation + 0xE0) + 0x40) == 0) {
                x0 = t2;
                goto L_2099790;
            }
            if (MEM32(typeof(System.DateTime) + 0xE0) != 0) {
                f10 = (f0 * (t1 + MEM32(MEM64(MEM64(this.targetStation + 0xE0) + 0x40) + 0x34)));
                f8 = (f2 * (t1 + MEM32(MEM64(MEM64(this.targetStation + 0xE0) + 0x40) + 0x34)));
                f9 = (f1 * (t1 + MEM32(MEM64(MEM64(this.targetStation + 0xE0) + 0x40) + 0x34)));
                goto L_209974C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.DateTime));
            f10 = (f0 * (t1 + MEM32(MEM64(MEM64(this.targetStation + 0xE0) + 0x40) + 0x34)));
            f8 = (f2 * (t1 + MEM32(MEM64(MEM64(this.targetStation + 0xE0) + 0x40) + 0x34)));
            f9 = (f1 * (t1 + MEM32(MEM64(MEM64(this.targetStation + 0xE0) + 0x40) + 0x34)));
            L_209974C:
            t3 = System.DateTime.get_Now();
            local_8 = t3;
            t4 = System.DateTime.get_Ticks((sp + 8));
            UnityEngine.Random.InitState(t4);
            return x0;
            L_2099790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209979C Offset: 0x209979C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
