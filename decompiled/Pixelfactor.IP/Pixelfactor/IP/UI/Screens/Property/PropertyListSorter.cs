// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Property
// TypeDefIndex: 546
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Property
{
    public class PropertyListSorter : ListSorter, IComparer<Unit>
    {
        // ---- Fields ----
        public PropertySortMode SortMode; // 0x24

        // ---- Methods ----

        // RVA: 0x21C57D0 Offset: 0x21C57D0
        public override int GetSortMode()
        {
            return this.SortMode;
        }

        // RVA: 0x21C57D8 Offset: 0x21C57D8
        public override void SetSortMode(int sortType)
        {
            this.SortMode = sortType;
            return;
        }

        // RVA: 0x21C57E0 Offset: 0x21C57E0
        public override List<string> GetSortOptionNames()
        {
            if ((*(0x3B0C3F6) & 1) != 0) {
                x19 = &slot(typevar(Pixelfactor.IP.UI.Screens.Property.PropertySortMode));
                x20 = &slot(typeof(System.Type));
                goto L_21C5870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Property.PropertySortMode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.<>c.<GetSortOptionNames>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.<>c));
            *(0x3B0C3F6) = 1;
            x19 = &slot(typevar(Pixelfactor.IP.UI.Screens.Property.PropertySortMode));
            x20 = &slot(typeof(System.Type));
            L_21C5870:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(x19);
                x20 = &slot(typeof(System.Enum));
                goto L_21C588C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(x19);
            x20 = &slot(typeof(System.Enum));
            L_21C588C:
            t1 = System.Type.GetTypeFromHandle(x19);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.<>c));
                goto L_21C58B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.<>c));
            L_21C58B8:
            t2 = System.Enum.GetNames(x19);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t2;
                x8 = MEM64(x22);
                goto L_21C58E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t2;
            x8 = MEM64(x22);
            L_21C58E0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_21C594C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<string, string>));
                goto L_21C5908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<string, string>));
            x8 = MEM64(x22);
            L_21C5908:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21C5980;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.<>c.<GetSortOptionNames>b__3_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_21C594C:
            System.Linq.Enumerable.Select<object, object>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_21C5980:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C5984 Offset: 0x21C5984
        public float GetUnitCargoSpace(Unit unit)
        {
            if ((*(0x3B0C3F7) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                goto L_21C59B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3F7) = 1;
            L_21C59B0:
            if (unit == 0) goto L_21C5A1C;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_21C59E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_21C59E0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21C5A0C;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_21C5A1C;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpacePercentage(x19); // tail call
            L_21C5A0C:
            return x0;
            L_21C5A1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C5A20 Offset: 0x21C5A20
        public float GetUnitCargoValue(Unit unit)
        {
            if ((*(0x3B0C3F8) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                goto L_21C5A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3F8) = 1;
            L_21C5A4C:
            if (unit == 0) goto L_21C5AA8;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_21C5A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_21C5A7C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21C5A9C;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_21C5AA8;
            }
            x0 = t2;
            L_21C5A9C:
            return x0;
            L_21C5AA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C5AAC Offset: 0x21C5AAC
        public float GetUnitAmmoLoad(Unit unit)
        {
            if ((*(0x3B0C3F9) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                goto L_21C5AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3F9) = 1;
            L_21C5AD8:
            if (unit == 0) goto L_21C5B44;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_21C5B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_21C5B08:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21C5B34;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_21C5B44;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_EquipmentLoad01(x19); // tail call
            L_21C5B34:
            return x0;
            L_21C5B44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C5B48 Offset: 0x21C5B48
        public int Compare(Unit x, Unit y)
        {
            if ((*(0x3B0C3FA) & 1) != 0) {
                x0 = this;
                x19 = this;
                x2 = y;
                x20 = y;
                x21 = x;
                goto L_21C5BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType));
            *(0x3B0C3FA) = 1;
            L_21C5BAC:
            local_38 = 0;
            local_2c = 0;
            local_28 = 0;
            if (this.SortMode > 8) goto L_21C5CAC;
            goto (0x21c5be4 + MEM8(0x2b45590[this.SortMode])); // indirect jump / switch
            L_21C5CAC:
            t1 = Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.GetUnitName(x0, x);
            t2 = Pixelfactor.IP.UI.Screens.Property.PropertyListSorter.GetUnitName(t1, y);
            if (t1 == 0) {
                x0 = t2;
                goto L_21C6058;
            }
            t3 = System.String.CompareTo(t1, t2);
            x0 = t3;
            goto L_21C5DFC;
            L_21C5DFC:
            return (MEM32(this + 0x20) * x0);
            L_21C6058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C61B4 Offset: 0x21C61B4
        public string GetUnitName(Unit unit)
        {
            if ((*(0x3B0C3FB) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                goto L_21C61E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C3FB) = 1;
            L_21C61E0:
            if (unit == 0) goto L_21C6240;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 1) goto L_21C6210;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_21C6240;
            }
            return MEM64(MEM64(unit + 0x88) + 0x168);
            L_21C6210:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21C6228;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21C6228:
            return Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0); // tail call
            L_21C6240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C605C Offset: 0x21C605C
        private float GetDistanceBetweenUnits(Unit unit1, Unit unit2)
        {
            if ((*(0x3B0C3FC) & 1) != 0) {
                x0 = this;
                x1 = unit1;
                x19 = unit2;
                x2 = unit2;
                x20 = unit1;
                goto L_21C609C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3FC) = 1;
            L_21C609C:
            if (unit1 == 0) goto L_21C61B0;
            if (unit2 == 0) goto L_21C61B0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit1 + 0x20);
                x22 = MEM64(unit2 + 0x20);
                goto L_21C60C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit1 + 0x20);
            x22 = MEM64(unit2 + 0x20);
            L_21C60C4:
            t1 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t1 & 1) == 0) goto L_21C6170;
            t2 = INDIRECT_CALL(MEM64(MEM64(unit1) + 0x1B8))(unit1, MEM64(MEM64(unit1) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(unit2) + 0x1B8))(unit2, MEM64(MEM64(unit2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21C6130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_21C6130:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                x0 = typeof(System.Math);
                goto L_21C6154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_21C6154:
            goto L_21C6194;
            L_21C6170:
            if (MEM64(unit1 + 0x20) == 0) {
                x0 = MEM64(unit1 + 0x20);
                goto L_21C61B0;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(unit1 + 0x20), MEM64(x19 + 0x20));
            x0 = t4;
            L_21C6194:
            return x0;
            L_21C61B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C6244 Offset: 0x21C6244
        public void .ctor()
        {
            Pixelfactor.IP.UI.Controls.ListSorter.ctor(this); // tail call
            return;
        }
    }
}
