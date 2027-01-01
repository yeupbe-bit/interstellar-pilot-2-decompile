// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2142
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class HyperdriveComponent : TurretComponent
    {
        // ---- Fields ----
        private float chargeProgress; // 0x80
        public HyperdriveClass HyperdriveClass; // 0x88
        private HyperdriveComponent.HyperDriveState state; // 0x90
        private Vector3 velocity; // 0x94

        // ---- Methods ----

        // RVA: 0x2123EF4 Offset: 0x2123EF4
        public float get_ChargeProgress()
        {
            return this;
        }

        // RVA: 0x2123EFC Offset: 0x2123EFC
        public void set_ChargeProgress(float value)
        {
            this.chargeProgress = f0;
            return;
        }

        // RVA: 0x2123F04 Offset: 0x2123F04
        public HyperdriveComponent.HyperDriveState get_State()
        {
            return this.state;
        }

        // RVA: 0x2123F0C Offset: 0x2123F0C
        public void set_State(HyperdriveComponent.HyperDriveState value)
        {
            if (this.state == value) goto L_2123F38;
            this.state = value;
            if (value == 2) {
                x0 = this;
                goto L_2123F30;
            }
            if (value != 0) goto L_2123F38;
            this.chargeProgress = 0;
            return;
            L_2123F30:
            this.chargeProgress = 0x3f800000;
            L_2123F38:
            return;
        }

        // RVA: 0x2123F3C Offset: 0x2123F3C
        public override bool get_IsFiring()
        {
            return (this.state != 0 ? 1 : 0);
        }

        // RVA: 0x2123F4C Offset: 0x2123F4C
        public bool get_IsActivated()
        {
            return (this.state == 2 ? 1 : 0);
        }

        // RVA: 0x2123F5C Offset: 0x2123F5C
        public override bool CanCancelFire()
        {
            return (this.state == 2 ? 1 : 0);
        }

        // RVA: 0x2123F6C Offset: 0x2123F6C
        protected override void onFired(Unit target)
        {
            if (this.state == 1) {
                x0 = this;
                goto L_2123F80;
            }
            this.state = 1;
            L_2123F80:
            this.chargeProgress = 0;
            return;
        }

        // RVA: 0x2123F88 Offset: 0x2123F88
        protected override void OnFiringCancelled()
        {
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.OnFiringCancelled(this);
            if (this.state == 0) {
                x19 = this;
                goto L_2123FA4;
            }
            this.state = 0;
            this.chargeProgress = 0;
            L_2123FA4:
            this.chargeProgress = 0;
            return;
        }

        // RVA: 0x2124034 Offset: 0x2124034
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.onAttachedToUnit(this, unit);
            if (unit == 0) goto L_2124064;
            Pixelfactor.IP.Engine.UnitComponentHolder.set_Hyperdrive(unit, this); // tail call
            return;
            L_2124064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124068 Offset: 0x2124068
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.onDetachedFromUnit(this, unit);
            if (unit == 0) goto L_212408C;
            Pixelfactor.IP.Engine.UnitComponentHolder.set_Hyperdrive(unit, 0); // tail call
            return;
            L_212408C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124090 Offset: 0x2124090
        protected override void rechargeTick(float elapsedTime)
        {
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.rechargeTick(this, elapsedTime);
            if (this.state == 2) {
                f8 = f0;
                x19 = this;
                goto L_2124104;
            }
            if (this.state != 1) goto L_21240F4;
            if (this.HyperdriveClass == 0) goto L_2124160;
            this.chargeProgress = (this.chargeProgress + (f0 / MEM32(this.HyperdriveClass + 0x108)));
            if ((this.chargeProgress + (f0 / MEM32(this.HyperdriveClass + 0x108))) < ?) goto L_21240F4;
            this.state = 2;
            this.chargeProgress = 0x3f800000;
            L_21240F4:
            return;
            L_2124104:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2124160;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2124160;
            }
            UnityEngine.Transform.get_position(t2);
            UnityEngine.Transform.set_position(t2, 0); // tail call
            return;
            L_2124160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21241B0 Offset: 0x21241B0
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_21241DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_21241DC:
            MEM8(this + 0x20) = 1;
            MEM32(this + 0x30) = 0x3f800000;
            MEM32(this + 0x38) = 0x3f800000;
            this.velocity = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x9C) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            MEM8(this + 0x48) = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
