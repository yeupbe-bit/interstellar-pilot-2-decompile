// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2128
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class CapacitorComponent : ComponentBase
    {
        // ---- Fields ----
        public CapacitorClass CapacitorClass; // 0x50
        private float energyUnitsStored; // 0x58

        // ---- Methods ----

        // RVA: 0x211E720 Offset: 0x211E720
        public float get_Charge()
        {
            return this;
        }

        // RVA: 0x211E728 Offset: 0x211E728
        public void set_Charge(float value)
        {
            if (this.CapacitorClass == 0) {
                x0 = this;
                x1 = value;
                goto L_211E770;
            }
            this.energyUnitsStored = (f0 >= 0 ? (MEM32(this.CapacitorClass + 0x88) < 0 ? MEM32(this.CapacitorClass + 0x88) : f0) : 0);
            if ((f0 >= 0 ? (MEM32(this.CapacitorClass + 0x88) < 0 ? MEM32(this.CapacitorClass + 0x88) : f0) : 0) >= 0) goto L_211E768;
            if (MEM64(this + 0x40) == 0) goto L_211E770;
            MEM8(MEM64(this + 0x40) + 0x1B0) = 1;
            L_211E768:
            return;
            L_211E770:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211E774 Offset: 0x211E774
        public override ComponentClass get_ComponentClass()
        {
            return this.CapacitorClass;
        }

        // RVA: 0x211E77C Offset: 0x211E77C
        public float get_ChargeNormalized()
        {
            if (this.CapacitorClass == 0) {
                x0 = this;
                goto L_211E79C;
            }
            return this;
            L_211E79C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211E7A0 Offset: 0x211E7A0
        public void set_ChargeNormalized(float value)
        {
            if (this.CapacitorClass == 0) {
                x0 = this;
                x1 = value;
                goto L_211E7C0;
            }
            this.energyUnitsStored = (MEM32(this.CapacitorClass + 0x88) * f0);
            return;
            L_211E7C0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211E7C4 Offset: 0x211E7C4
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_211E7E4;
            }
            MEM64(unit + 0xC0) = this;
            IL2CPP_WRITE_BARRIER((unit + 0xC0), this); // tail call
            return;
            L_211E7E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211E7EC Offset: 0x211E7EC
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_211E808;
            }
            MEM64(unit + 0xC0) = 0;
            IL2CPP_WRITE_BARRIER((unit + 0xC0), 0); // tail call
            return;
            L_211E808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211E810 Offset: 0x211E810
        protected override void rechargeFull()
        {
            if (this.CapacitorClass == 0) {
                x0 = this;
                goto L_211E828;
            }
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.set_Charge(this, x1); // tail call
            return;
            L_211E828:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211E830 Offset: 0x211E830
        protected override void removeCharge()
        {
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.set_Charge(this, x1); // tail call
            return;
        }

        // RVA: 0x211E838 Offset: 0x211E838
        public bool get_IsFullyCharged()
        {
            if (this.CapacitorClass == 0) {
                x0 = this;
                goto L_211E85C;
            }
            return (this.energyUnitsStored >= MEM32(this.CapacitorClass + 0x88) ? 1 : 0);
            L_211E85C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211E860 Offset: 0x211E860
        public override void OnUpgradedFrom(ComponentBase oldComponent)
        {
            if ((*(0x3B0BD60) & 1) != 0) {
                x0 = this;
                x1 = oldComponent;
                x19 = this;
                x20 = oldComponent;
                goto L_211E890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent));
            *(0x3B0BD60) = 1;
            L_211E890:
            if (oldComponent == 0) goto L_211E8CC;
            if (MEM8(MEM64(oldComponent) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent) + 0x12C)) goto L_211E8CC;
            if (MEM64((MEM64(MEM64(oldComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent)) {
                x8 = (MEM64((MEM64(MEM64(oldComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent) ? oldComponent : 0);
                goto L_211E8D8;
            }
            L_211E8CC:
            return;
            L_211E8D8:
            if (x8 == 0) goto L_211E8F0;
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.set_Charge(this, x1); // tail call
            return;
            L_211E8F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211E8F8 Offset: 0x211E8F8
        public void .ctor()
        {
            MEM8(this + 0x20) = 1;
            MEM32(this + 0x30) = 0x3f800000;
            MEM32(this + 0x38) = 0x3f800000;
            MEM8(this + 0x48) = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
