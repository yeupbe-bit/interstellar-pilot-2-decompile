// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2170
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class GamePlayerStats : MonoBehaviour
    {
        // ---- Fields ----
        private HashSet<int> visitedSectorIds; // 0x18
        private long <TotalBountyClaimed>k__BackingField; // 0x20
        private int <ShipsMinedToDeath>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x21301CC Offset: 0x21301CC
        public long get_TotalBountyClaimed()
        {
            return this.<TotalBountyClaimed>k__BackingField;
        }

        // RVA: 0x21301D4 Offset: 0x21301D4
        public void set_TotalBountyClaimed(long value)
        {
            this.<TotalBountyClaimed>k__BackingField = value;
            return;
        }

        // RVA: 0x21301DC Offset: 0x21301DC
        public int get_ShipsMinedToDeath()
        {
            return this.<ShipsMinedToDeath>k__BackingField;
        }

        // RVA: 0x21301E4 Offset: 0x21301E4
        public void set_ShipsMinedToDeath(int value)
        {
            this.<ShipsMinedToDeath>k__BackingField = value;
            return;
        }

        // RVA: 0x21301EC Offset: 0x21301EC
        public int get_SectorsVisitedCount()
        {
            if ((*(0x3B0BE16) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2130218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0BE16) = 1;
            L_2130218:
            if (this.visitedSectorIds == 0) goto L_2130230;
            return MEM32(this.visitedSectorIds + 0x20);
            L_2130230:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2130234 Offset: 0x2130234
        public IEnumerable<int> get_VisistedSectorIds()
        {
            return this.visitedSectorIds;
        }

        // RVA: 0x213023C Offset: 0x213023C
        internal void AddVisitedSector(Sector sector)
        {
            if ((*(0x3B0BE17) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_2130278;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0BE17) = 1;
            L_2130278:
            if (sector == 0) goto L_21302CC;
            if (this.visitedSectorIds == 0) {
                x0 = this.visitedSectorIds;
                goto L_21302CC;
            }
            t1 = System.Collections.Generic.HashSet<int>.Contains(this.visitedSectorIds, MEM32(sector + 0x70));
            if ((t1 & 1) == 0) goto L_21302A8;
            return;
            L_21302A8:
            if (this.visitedSectorIds == 0) {
                x0 = this.visitedSectorIds;
                goto L_21302CC;
            }
            return System.Collections.Generic.HashSet<int>.Add(this.visitedSectorIds, MEM32(sector + 0x70)); // tail call
            L_21302CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21302D0 Offset: 0x21302D0
        public void ClearVisitedSectors()
        {
            if ((*(0x3B0BE18) & 1) != 0) {
                x19 = this;
                goto L_21302FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            *(0x3B0BE18) = 1;
            L_21302FC:
            if (this.visitedSectorIds == 0) {
                x0 = this.visitedSectorIds;
                goto L_213031C;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.visitedSectorIds); // tail call
            return;
            L_213031C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2130320 Offset: 0x2130320
        public void .ctor()
        {
            if ((*(0x3B0BE19) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_2130360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            *(0x3B0BE19) = 1;
            x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_2130360:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21303A8;
            System.Collections.Generic.HashSet<int>.ctor(x0, 0x14);
            this.visitedSectorIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_21303A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
