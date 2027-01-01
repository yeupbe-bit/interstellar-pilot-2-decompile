// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2155
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class TractorTurretClass : LaserTurretClass
    {
        // ---- Methods ----

        // RVA: 0x21279B4 Offset: 0x21279B4
        public override bool CanFireAt(Unit target)
        {
        }

        // RVA: 0x21279BC Offset: 0x21279BC
        public static bool IsUnitTractorableType(Unit target)
        {
            if ((*(0x3B0BDCF) & 1) != 0) {
                x19 = target;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2127A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BDCF) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2127A08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2127A18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2127A18:
            if (*(0x3B07B16) != 0) goto L_2127A38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2127A38:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2127A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2127A4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2127B20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2127B20;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x148) == 0) goto L_2127B20;
            if (target == 0) goto L_2127B20;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(target);
            if ((t1 & MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x148) + 0x18)) == 0) goto L_2127ABC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(target + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2127AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(target + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2127AA0:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_2127ACC;
            x0 = 1;
            goto L_2127AC0;
            L_2127ABC:
            x0 = 0;
            L_2127AC0:
            return x0;
            L_2127ACC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2127AE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2127AE4:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(target);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_2127B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_2127B08:
            return UnityEngine.Object.op_Equality(x19, 0); // tail call
            L_2127B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2127B24 Offset: 0x2127B24
        public override float GetMinFireRequiredEnergy()
        {
            return this;
        }

        // RVA: 0x2127B2C Offset: 0x2127B2C
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BDD0) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_2127B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<TractorTurretComponent>()));
            *(0x3B0BDD0) = 1;
            L_2127B5C:
            if (target == 0) goto L_2127BC0;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_2127BC0;
            }
            MEM8(t1 + 0x20) = 1;
            MEM64(t1 + 0x80) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x80), this);
            MEM64(t1 + 0x88) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x88), this);
            MEM64(t1 + 0x78) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x78), this);
            return t1;
            L_2127BC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2127BC4 Offset: 0x2127BC4
        public override bool get_IsWeapon()
        {
            return 0;
        }

        // RVA: 0x2127BCC Offset: 0x2127BCC
        public void .ctor()
        {
            Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass.ctor(this); // tail call
            return;
        }
    }
}
