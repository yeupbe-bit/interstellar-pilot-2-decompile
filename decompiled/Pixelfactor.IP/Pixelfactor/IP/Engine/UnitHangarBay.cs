// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1221
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitHangarBay : MonoBehaviour
    {
        // ---- Fields ----
        public int BayId; // 0x18
        public ShipHullType MaxHullType; // 0x1C
        private UnitComponentHolder dockedUnit; // 0x20
        private UnitHangar hangar; // 0x28

        // ---- Methods ----

        // RVA: 0x1F61C08 Offset: 0x1F61C08
        public void Init()
        {
            if ((*(0x3B0AE6F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F61C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Hangar bay does not have a parent hangar" /* string literal */);
            *(0x3B0AE6F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F61C54:
            t1 = Pixelfactor.IP.Engine.UnitHangarBay.FindHangar(this);
            Pixelfactor.IP.Engine.UnitHangarBay.set_Hangar(this, t1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.hangar;
                goto L_1F61C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.hangar;
            L_1F61C7C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F61CC8;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Hangar bay does not have a parent hangar" /* string literal */);
                goto L_1F61CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Hangar bay does not have a parent hangar" /* string literal */);
            L_1F61CB0:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F61CC8:
            return;
        }

        // RVA: 0x1F6320C Offset: 0x1F6320C
        public UnitHangar get_Hangar()
        {
            return this.hangar;
        }

        // RVA: 0x1F6317C Offset: 0x1F6317C
        public void set_Hangar(UnitHangar value)
        {
            if ((*(0x3B0AE70) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F631B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE70) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F631B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x21 = this.hangar;
                goto L_1F631CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x28);
            x21 = this.hangar;
            L_1F631CC:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F631FC;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_1F631FC:
            return;
        }

        // RVA: 0x1F6312C Offset: 0x1F6312C
        public UnitHangar FindHangar()
        {
            if ((*(0x3B0AE71) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<UnitHangar>()));
                goto L_1F63160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<UnitHangar>()));
            *(0x3B0AE71) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<UnitHangar>()));
            L_1F63160:
            UnityEngine.Component.get_gameObject(this);
            return Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(x0); // tail call
        }

        // RVA: 0x1F63214 Offset: 0x1F63214
        public UnitComponentHolder get_DockedUnit()
        {
            return this.dockedUnit;
        }

        // RVA: 0x1F50320 Offset: 0x1F50320
        public void set_DockedUnit(UnitComponentHolder value)
        {
            if ((*(0x3B0AE72) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F5035C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE72) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F5035C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.dockedUnit;
                goto L_1F50374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x20);
            x21 = this.dockedUnit;
            L_1F50374:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F5045C;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F503AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F503AC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F503FC;
            if (x21 == 0) {
                x0 = t2;
                goto L_1F5046C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xF0);
                goto L_1F503D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21 + 0xF0);
            L_1F503D8:
            t3 = UnityEngine.Object.op_Equality(x22, this);
            if ((t3 & 1) == 0) goto L_1F503FC;
            Pixelfactor.IP.Engine.UnitComponentHolder.SetDockedInHangarBay(x21, 0, 1);
            L_1F503FC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1F50410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_1F50410:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1F50438;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F5046C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.SetDockedInHangarBay(MEM64(x20), this, 1);
            L_1F50438:
            if (this.hangar == 0) {
                x0 = this.hangar;
                goto L_1F5046C;
            }
            Pixelfactor.IP.Engine.UnitHangar.OnDockedUnitsChanged(this.hangar, this, x21, this.dockedUnit); // tail call
            return;
            L_1F5045C:
            return;
            L_1F5046C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6321C Offset: 0x1F6321C
        public bool CanUnitFit(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_1F63254;
            }
            if (MEM64(unit + 0x188) == 0) goto L_1F63254;
            if (MEM64(MEM64(unit + 0x188) + 0xE0) == 0) goto L_1F63254;
            if (this.hangar == 0) goto L_1F63254;
            return (MEM32(MEM64(MEM64(unit + 0x188) + 0xE0) + 0x9C) <= MEM32(this.hangar + 0x40) ? 1 : 0);
            L_1F63254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F63258 Offset: 0x1F63258
        public void AutoNameGameObject()
        {
            if ((*(0x3B0AE73) & 1) != 0) {
                x19 = this;
                x20 = &slot(typevar(Pixelfactor.IP.ShipHullType));
                x21 = &slot(typeof(System.Type));
                x22 = &slot(typeof(int));
                goto L_1F632E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT("Bay_{0}_{1}" /* string literal */);
            *(0x3B0AE73) = 1;
            x20 = &slot(typevar(Pixelfactor.IP.ShipHullType));
            x21 = &slot(typeof(System.Type));
            x22 = &slot(typeof(int));
            L_1F632E0:
            local_c = this.BayId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(x20);
                x22 = &slot(typeof(System.Enum));
                x24 = &slot(typeof(Pixelfactor.IP.ShipHullType));
                goto L_1F63320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = x0;
            x21 = MEM64(x20);
            x22 = &slot(typeof(System.Enum));
            x24 = &slot(typeof(Pixelfactor.IP.ShipHullType));
            L_1F63320:
            t1 = System.Type.GetTypeFromHandle(x21);
            local_8 = this.MaxHullType;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t1;
                x22 = x0;
                x23 = &slot("Bay_{0}_{1}" /* string literal */);
                goto L_1F63364;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t1;
            x22 = x0;
            x23 = &slot("Bay_{0}_{1}" /* string literal */);
            L_1F63364:
            t2 = System.Enum.GetName(x21, x22);
            t3 = System.String.Format(MEM64(x23), x20, t2);
            UnityEngine.Object.set_name(this, t3);
            return;
        }

        // RVA: 0x1F633B0 Offset: 0x1F633B0
        public void .ctor()
        {
            this.MaxHullType = 0x10;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
