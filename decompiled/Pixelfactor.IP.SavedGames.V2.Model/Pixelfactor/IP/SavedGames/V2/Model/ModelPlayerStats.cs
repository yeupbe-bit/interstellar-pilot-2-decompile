// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9907
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPlayerStats
    {
        // ---- Fields ----
        private List<ModelSector> <SectorsVisited>k__BackingField; // 0x10
        private long <TotalBountyClaimed>k__BackingField; // 0x18
        private int <ShipsMinedToDeath>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5BDA0 Offset: 0x1E5BDA0
        public List<ModelSector> get_SectorsVisited()
        {
            return this.<SectorsVisited>k__BackingField;
        }

        // RVA: 0x1E5BDA8 Offset: 0x1E5BDA8
        public void set_SectorsVisited(List<ModelSector> value)
        {
            this.<SectorsVisited>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5BDB0 Offset: 0x1E5BDB0
        public long get_TotalBountyClaimed()
        {
            return this.<TotalBountyClaimed>k__BackingField;
        }

        // RVA: 0x1E5BDB8 Offset: 0x1E5BDB8
        public void set_TotalBountyClaimed(long value)
        {
            this.<TotalBountyClaimed>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5BDC0 Offset: 0x1E5BDC0
        public int get_ShipsMinedToDeath()
        {
            return this.<ShipsMinedToDeath>k__BackingField;
        }

        // RVA: 0x1E5BDC8 Offset: 0x1E5BDC8
        public void set_ShipsMinedToDeath(int value)
        {
            this.<ShipsMinedToDeath>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5BB04 Offset: 0x1E5BB04
        public void .ctor()
        {
            if ((*(0x3B0A3BD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelSector>));
                goto L_1E5BB44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            *(0x3B0A3BD) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelSector>));
            L_1E5BB44:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5BB8C;
            System.Collections.Generic.List<object>.ctor(x0, 0x40);
            this.<SectorsVisited>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5BB8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
