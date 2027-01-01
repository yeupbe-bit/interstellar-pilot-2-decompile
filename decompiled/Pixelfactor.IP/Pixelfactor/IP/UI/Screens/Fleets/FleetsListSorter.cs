// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Fleets
// TypeDefIndex: 742
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Fleets
{
    public class FleetsListSorter : ListSorter, IComparer<Fleet>
    {
        // ---- Fields ----
        public FleetsSortMode SortMode; // 0x24

        // ---- Methods ----

        // RVA: 0x1E7F81C Offset: 0x1E7F81C
        public override int GetSortMode()
        {
            return this.SortMode;
        }

        // RVA: 0x1E7F824 Offset: 0x1E7F824
        public override void SetSortMode(int sortType)
        {
            this.SortMode = sortType;
            return;
        }

        // RVA: 0x1E7F82C Offset: 0x1E7F82C
        public override List<string> GetSortOptionNames()
        {
            if ((*(0x3B0A522) & 1) != 0) {
                x19 = &slot(typevar(Pixelfactor.IP.UI.Screens.Fleets.FleetsSortMode));
                x20 = &slot(typeof(System.Type));
                goto L_1E7F8BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Fleets.FleetsSortMode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsListSorter.<>c.<GetSortOptionNames>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsListSorter.<>c));
            *(0x3B0A522) = 1;
            x19 = &slot(typevar(Pixelfactor.IP.UI.Screens.Fleets.FleetsSortMode));
            x20 = &slot(typeof(System.Type));
            L_1E7F8BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(x19);
                x20 = &slot(typeof(System.Enum));
                goto L_1E7F8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(x19);
            x20 = &slot(typeof(System.Enum));
            L_1E7F8D8:
            t1 = System.Type.GetTypeFromHandle(x19);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsListSorter.<>c));
                goto L_1E7F904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsListSorter.<>c));
            L_1E7F904:
            t2 = System.Enum.GetNames(x19);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t2;
                x8 = MEM64(x22);
                goto L_1E7F92C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t2;
            x8 = MEM64(x22);
            L_1E7F92C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1E7F998;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<string, string>));
                goto L_1E7F954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<string, string>));
            x8 = MEM64(x22);
            L_1E7F954:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E7F9CC;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsListSorter.<>c.<GetSortOptionNames>b__3_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E7F998:
            System.Linq.Enumerable.Select<object, object>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_1E7F9CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7F9D0 Offset: 0x1E7F9D0
        public int Compare(Fleet x, Fleet y)
        {
            if ((*(0x3B0A523) & 1) != 0) {
                x0 = this;
                x1 = x;
                x19 = this;
                x2 = y;
                x20 = y;
                x21 = x;
                goto L_1E7FA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A523) = 1;
            L_1E7FA24:
            local_18 = 0;
            local_14 = 0;
            local_c = 0;
            local_10 = 0;
            if (this.SortMode > 7) goto L_1E7FB3C;
            goto (0x1e7fa54 + MEM8(0x2b42164[this.SortMode])); // indirect jump / switch
            L_1E7FB3C:
            if (x == 0) goto L_1E7FDF4;
            t1 = Pixelfactor.IP.Engine.Fleet.GetFriendlyNameNoPrefix(x, 0);
            if (y == 0) {
                x0 = t1;
                goto L_1E7FDF4;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.GetFriendlyNameNoPrefix(y, 0);
            if (t1 == 0) {
                x0 = t2;
                goto L_1E7FDF4;
            }
            t3 = System.String.CompareTo(t1, t2);
            x0 = t3;
            goto L_1E7FD94;
            L_1E7FD94:
            return (MEM32(this + 0x20) * x0);
            L_1E7FDF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7FDF8 Offset: 0x1E7FDF8
        public void .ctor()
        {
            Pixelfactor.IP.UI.Controls.ListSorter.ctor(this); // tail call
            return;
        }
    }
}
