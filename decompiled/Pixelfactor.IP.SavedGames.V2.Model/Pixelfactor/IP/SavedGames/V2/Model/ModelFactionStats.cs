// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9889
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFactionStats
    {
        // ---- Fields ----
        private int <TotalShipsClaimed>k__BackingField; // 0x10
        private Dictionary<ModelUnitClass, int> <UnitsDestroyedByClassId>k__BackingField; // 0x18
        private Dictionary<ModelUnitClass, int> <UnitLostByClassId>k__BackingField; // 0x20
        private int <ScratchcardsScratched>k__BackingField; // 0x28
        private int <HighestScratchcardWin>k__BackingField; // 0x2C

        // ---- Methods ----

        // RVA: 0x1E5AAAC Offset: 0x1E5AAAC
        public int get_TotalShipsClaimed()
        {
            return this.<TotalShipsClaimed>k__BackingField;
        }

        // RVA: 0x1E5AAB4 Offset: 0x1E5AAB4
        public void set_TotalShipsClaimed(int value)
        {
            this.<TotalShipsClaimed>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5AABC Offset: 0x1E5AABC
        public Dictionary<ModelUnitClass, int> get_UnitsDestroyedByClassId()
        {
            return this.<UnitsDestroyedByClassId>k__BackingField;
        }

        // RVA: 0x1E5AAC4 Offset: 0x1E5AAC4
        public void set_UnitsDestroyedByClassId(Dictionary<ModelUnitClass, int> value)
        {
            this.<UnitsDestroyedByClassId>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5AACC Offset: 0x1E5AACC
        public Dictionary<ModelUnitClass, int> get_UnitLostByClassId()
        {
            return this.<UnitLostByClassId>k__BackingField;
        }

        // RVA: 0x1E5AAD4 Offset: 0x1E5AAD4
        public void set_UnitLostByClassId(Dictionary<ModelUnitClass, int> value)
        {
            this.<UnitLostByClassId>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5AADC Offset: 0x1E5AADC
        public int get_ScratchcardsScratched()
        {
            return this.<ScratchcardsScratched>k__BackingField;
        }

        // RVA: 0x1E5AAE4 Offset: 0x1E5AAE4
        public void set_ScratchcardsScratched(int value)
        {
            this.<ScratchcardsScratched>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5AAEC Offset: 0x1E5AAEC
        public int get_HighestScratchcardWin()
        {
            return this.<HighestScratchcardWin>k__BackingField;
        }

        // RVA: 0x1E5AAF4 Offset: 0x1E5AAF4
        public void set_HighestScratchcardWin(int value)
        {
            this.<HighestScratchcardWin>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5AAFC Offset: 0x1E5AAFC
        public void .ctor()
        {
            if ((*(0x3B0A3B8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
                goto L_1E5AB40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            *(0x3B0A3B8) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            L_1E5AB40:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5ABB0;
            System.Collections.Generic.Dictionary<Int32Enum, int>.ctor(x0);
            this.<UnitsDestroyedByClassId>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5ABB0;
            System.Collections.Generic.Dictionary<Int32Enum, int>.ctor(x0);
            this.<UnitLostByClassId>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5ABB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
