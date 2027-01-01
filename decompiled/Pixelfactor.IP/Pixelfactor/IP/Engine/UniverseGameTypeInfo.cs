// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1426
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UniverseGameTypeInfo : MonoBehaviour
    {
        // ---- Fields ----
        public string Name; // 0x18
        public UnitClass DisplayIconOverrideUnitClass; // 0x20
        public float DefaultVirtue; // 0x28
        public float SpawnLocationVirtuePreference; // 0x2C
        public string Description; // 0x30
        public UniverseGameType GameType; // 0x38
        public UniverseGameTypeSpawnUnit PlayerSpawnUnit; // 0x40
        public List<UniverseGameTypeSpawnUnit> SpawnUnits; // 0x48
        public int StartingCredits; // 0x50
        public List<IPProduct> RequiredProducts; // 0x58
        public SecurityTypePreference SecurityTypePreference; // 0x60
        public float SecurityTypePreferenceMultiplier; // 0x64
        public float SpawnLocationVirtuePreferenceMultiplier; // 0x68
        public float MinBonusWithSpawnedStationFaction; // 0x6C
        public float MaxBonusWithSpawnedStationFaction; // 0x70

        // ---- Methods ----

        // RVA: 0x1FE5C28 Offset: 0x1FE5C28
        public void .ctor()
        {
            if ((*(0x3B0B364) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<UniverseGameTypeSpawnUnit>));
                goto L_1FE5C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseGameTypeSpawnUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UniverseGameTypeSpawnUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<IPProduct>));
            *(0x3B0B364) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UniverseGameTypeSpawnUnit>));
            L_1FE5C84:
            this.DefaultVirtue = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FE5D24;
            System.Collections.Generic.List<object>.ctor(x0);
            this.SpawnUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            MEM32((this + 0x48) + 0x8) = 0x2710;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<IPProduct>));
            if (x0 == 0) goto L_1FE5D24;
            System.Collections.Generic.List<object>.ctor(x0);
            this.RequiredProducts = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            this.SecurityTypePreferenceMultiplier = *(0x2B43360);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FE5D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
