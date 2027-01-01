// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Fleets
// TypeDefIndex: 734
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Fleets
{
    public class FleetListItemShipIcon : MonoBehaviour
    {
        // ---- Fields ----
        public Image ShipImage; // 0x18
        public UnitConditionControllerUI ConditionControllerUI; // 0x20
        private Unit unit; // 0x28

        // ---- Methods ----

        // RVA: 0x1E7E86C Offset: 0x1E7E86C
        public void SetUnit(Unit unit)
        {
            if ((*(0x3B0A513) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E7E8A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A513) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E7E8A8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x28);
                x22 = this.unit;
                goto L_1E7E8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x28);
            x22 = this.unit;
            L_1E7E8C0:
            t1 = UnityEngine.Object.op_Inequality(unit, x22);
            if ((t1 & 1) == 0) goto L_1E7E92C;
            this.unit = unit;
            IL2CPP_WRITE_BARRIER(x21, unit);
            if (this.ConditionControllerUI == 0) {
                x0 = this.ConditionControllerUI;
                goto L_1E7E93C;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.ConditionControllerUI, this.unit);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1E7E93C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetIconSprite(this.unit);
            if (this.ShipImage == 0) {
                x0 = t2;
                goto L_1E7E93C;
            }
            UnityEngine.UI.Image.set_sprite(this.ShipImage, t2); // tail call
            return;
            L_1E7E92C:
            return;
            L_1E7E93C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7E940 Offset: 0x1E7E940
        public void Refresh()
        {
            if ((*(0x3B0A514) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1E7E974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A514) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E7E974:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1E7E988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1E7E988:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsShieldDamaged(x20);
            if ((t1 & 1) == 0) goto L_1E7E9A0;
            x20 = 1;
            goto L_1E7E9C4;
            L_1E7E9A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1E7E9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1E7E9B4:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsHullDamaged(x20);
            x20 = t2;
            L_1E7E9C4:
            if (this.ConditionControllerUI == 0) {
                x0 = this.ConditionControllerUI;
                goto L_1E7E9EC;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ConditionControllerUI);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E7E9EC;
            }
            UnityEngine.GameObject.SetActive(t3, (x20 & 1)); // tail call
            return;
            L_1E7E9EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7EACC Offset: 0x1E7EACC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
