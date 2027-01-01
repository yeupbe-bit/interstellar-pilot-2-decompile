// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1895
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveMoveToSectorOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public MoveToSectorOrder MoveToSectorOrder; // 0x50

        // ---- Methods ----

        // RVA: 0x2099F20 Offset: 0x2099F20
        public override bool get_IsValid()
        {
            if ((*(0x3B0B8B3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2099F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8B3) = 1;
            L_2099F4C:
            if (this.MoveToSectorOrder == 0) goto L_2099F88;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.MoveToSectorOrder + 0x58);
                goto L_2099F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.MoveToSectorOrder + 0x58);
            L_2099F70:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_2099F88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099F8C Offset: 0x2099F8C
        protected override void onInit()
        {
            if ((*(0x3B0B8B4) & 1) != 0) {
                x19 = this;
                goto L_2099FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("] is excluded from navigation" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Target sector [" /* string literal */);
            *(0x3B0B8B4) = 1;
            L_2099FC4:
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToSectorOrder.IsTargetSectorExcludedFromNavigation(this);
            if ((t1 & 1) == 0) goto L_209A018;
            if (this.MoveToSectorOrder == 0) {
                x0 = t1;
                goto L_209A024;
            }
            if (MEM64(this.MoveToSectorOrder + 0x58) == 0) {
                x0 = t1;
                goto L_209A024;
            }
            t2 = System.String.Concat("Target sector [" /* string literal */, MEM64(MEM64(this.MoveToSectorOrder + 0x58) + 0xB0), "] is excluded from navigation" /* string literal */);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, t2); // tail call
            return;
            L_209A018:
            return;
            L_209A024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209A0C0 Offset: 0x209A0C0
        protected override void onFleetReachedTarget()
        {
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
        }

        // RVA: 0x209A028 Offset: 0x209A028
        private bool IsTargetSectorExcludedFromNavigation()
        {
            if ((*(0x3B0B8B5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209A060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0B8B5) = 1;
            L_209A060:
            if (MEM64(this + 0x38) == 0) goto L_209A0BC;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) goto L_209A0BC;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0);
                goto L_209A0BC;
            }
            if (MEM32(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0) + 0x20) == 0) goto L_209A0AC;
            if (this.MoveToSectorOrder == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0);
                goto L_209A0BC;
            }
            if (MEM64(this.MoveToSectorOrder + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0);
                goto L_209A0BC;
            }
            return System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0), MEM32(MEM64(this.MoveToSectorOrder + 0x58) + 0x70)); // tail call
            L_209A0AC:
            return 0;
            L_209A0BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209A0D4 Offset: 0x209A0D4
        protected override void tick(float elapsedTime)
        {
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                x1 = elapsedTime;
                goto L_209A154;
            }
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209A154;
            }
            if (MEM8(MEM64(MEM64(this + 0x38) + 0x190) + 0x28) != 0) {
                x0 = MEM64(this + 0x38);
                x19 = this;
                goto L_209A114;
            }
            if (MEM8(this + 0x28) == 1) {
                x0 = MEM64(this + 0x38);
                goto L_209A114;
            }
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this);
            x0 = MEM64(this + 0x38);
            L_209A114:
            if (this.MoveToSectorOrder == 0) goto L_209A154;
            if (x0 == 0) goto L_209A154;
            t1 = Pixelfactor.IP.Engine.Fleet.AllUnitsInSector(x0, MEM64(this.MoveToSectorOrder + 0x58));
            if ((t1 & 1) == 0) goto L_209A14C;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_209A14C:
            return;
            L_209A154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209A158 Offset: 0x209A158
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8B6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209A188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8B6) = 1;
            L_209A188:
            if (this.MoveToSectorOrder == 0) goto L_209A23C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.MoveToSectorOrder + 0x58);
                goto L_209A1AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.MoveToSectorOrder + 0x58);
            L_209A1AC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209A22C;
            if (this.MoveToSectorOrder == 0) {
                x0 = t1;
                goto L_209A23C;
            }
            if (*(0x3B0666F) != 0) {
                x0 = t1;
                x20 = MEM64(this + 0x38);
                x21 = MEM64(this.MoveToSectorOrder + 0x58);
                goto L_209A1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = MEM64(this + 0x38);
            x21 = MEM64(this.MoveToSectorOrder + 0x58);
            L_209A1F0:
            if (x20 == 0) goto L_209A23C;
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(x20, this, x21, 0); // tail call
            return;
            L_209A22C:
            return;
            L_209A23C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209A240 Offset: 0x209A240
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
