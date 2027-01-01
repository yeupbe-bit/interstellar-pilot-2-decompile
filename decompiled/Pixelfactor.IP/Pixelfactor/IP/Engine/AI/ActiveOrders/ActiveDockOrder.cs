// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1884
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveDockOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public DockOrder DockObjective; // 0x50
        private float lastTimeRequestedDockPermission; // 0x58
        private const float requestDockPermissionFrequency = 5;

        // ---- Methods ----

        // RVA: 0x209464C Offset: 0x209464C
        protected override void tick(float elapsedTime)
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastTimeRequestedDockPermission + ?)) goto L_20946AC;
            t2 = UnityEngine.Time.get_time();
            this.lastTimeRequestedDockPermission = t2;
            if (this.DockObjective == 0) goto L_20946C0;
            if (MEM64(this.DockObjective + 0x58) == 0) {
                x1 = MEM64(this.DockObjective + 0x58);
                goto L_20946C0;
            }
            if (MEM64(this + 0x38) == 0) {
                x1 = MEM64(this.DockObjective + 0x58);
                goto L_20946C0;
            }
            if (MEM64(MEM64(this.DockObjective + 0x58) + 0xA8) == 0) {
                x0 = MEM64(MEM64(this.DockObjective + 0x58) + 0xA8);
                x1 = MEM64(this.DockObjective + 0x58);
                goto L_20946C0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(MEM64(MEM64(this.DockObjective + 0x58) + 0xA8), MEM64(this.DockObjective + 0x58), MEM64(MEM64(this + 0x38) + 0x148));
            if ((t3 & 1) == 0) {
                x19 = this;
                goto L_20946B4;
            }
            L_20946AC:
            return;
            L_20946B4:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveDockOrder.OnInvalidBecauseNoDockPermission(this); // tail call
            return;
            L_20946C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094710 Offset: 0x2094710
        public override bool get_IsValid()
        {
            if ((*(0x3B0B872) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209473C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B872) = 1;
            L_209473C:
            if (this.DockObjective == 0) goto L_20947A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.DockObjective + 0x58);
                goto L_2094760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.DockObjective + 0x58);
            L_2094760:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2094794;
            if (this.DockObjective == 0) {
                x0 = t1;
                goto L_20947A4;
            }
            if (MEM64(this.DockObjective + 0x58) == 0) {
                x0 = MEM64(this.DockObjective + 0x58);
                goto L_20947A4;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsDockable(MEM64(this.DockObjective + 0x58)); // tail call
            L_2094794:
            return 0;
            L_20947A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20947A8 Offset: 0x20947A8
        protected override void onFleetReachedTarget()
        {
            if (this.DockObjective == 0) {
                x0 = this;
                goto L_20947F4;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20947F4;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(MEM64(this + 0x38), MEM64(this.DockObjective + 0x58));
            if ((t1 & 1) == 0) goto L_20947EC;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_20947EC:
            return;
            L_20947F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20947F8 Offset: 0x20947F8
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B873) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2094824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B873) = 1;
            L_2094824:
            if (this.DockObjective == 0) goto L_2094890;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.DockObjective + 0x58);
                goto L_2094848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.DockObjective + 0x58);
            L_2094848:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2094884;
            if (this.DockObjective == 0) {
                x0 = t1;
                goto L_2094890;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2094890;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, MEM64(this.DockObjective + 0x58)); // tail call
            return;
            L_2094884:
            return;
            L_2094890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094894 Offset: 0x2094894
        public override void OnNpcUnableToDockAtNavpoint(NpcPilot controller, Unit unit, UnableToDockReason unableToDockReason)
        {
            if (unableToDockReason != 1) {
                x0 = this;
                goto L_20948A0;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveDockOrder.OnInvalidBecauseNoDockPermission(this); // tail call
            return;
            L_20948A0:
            if (MEM8(this + 0x28) != 1) goto L_20948B0;
            return;
            L_20948B0:
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
        }

        // RVA: 0x20946C8 Offset: 0x20946C8
        private void OnInvalidBecauseNoDockPermission()
        {
            if ((*(0x3B0B874) & 1) != 0) {
                x19 = this;
                x21 = &slot("Denied docking permission" /* string literal */);
                goto L_20946FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Denied docking permission" /* string literal */);
            *(0x3B0B874) = 1;
            x21 = &slot("Denied docking permission" /* string literal */);
            L_20946FC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, MEM64(x21)); // tail call
            return;
        }

        // RVA: 0x20948D8 Offset: 0x20948D8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
