// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1458
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateEmpireFactionsSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public bool GroupEmpireFactions; // 0x18
        public float MinExpansion; // 0x1C
        public float MaxExpansion; // 0x20
        public float ExpansionPower; // 0x24
        public const float PowerToRequisitionPointConversion = 4000;
        public float MinNumFactionsPerSector; // 0x28
        public float MaxNumFactionsPerSector; // 0x2C
        public float NumFactionsPerSectorPower; // 0x30
        public FactionSpawnerSpawnType EmpireSpawnType; // 0x38
        public int MinSectorDistanceBetweenFactions; // 0x40
        public int MinFactions; // 0x44
        public int MaxFactions; // 0x48
        public float MaxTotalEmpireControlledSectorsLower; // 0x4C
        public float MaxTotalEmpireControlledSectorsUpper; // 0x50
        public float MaxTotalEmpireControlledSectorsPower; // 0x54
        public bool PrioritizeSpecialFactions; // 0x58
        public List<Faction> SpecialFactionPrefabs; // 0x60

        // ---- Methods ----

        // RVA: 0x1FEFB90 Offset: 0x1FEFB90
        public void .ctor()
        {
            if ((*(0x3B0B3A4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_1FEFBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0B3A4) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_1FEFBD0:
            this.GroupEmpireFactions = 1;
            this.MinSectorDistanceBetweenFactions = f0;
            this.NumFactionsPerSectorPower = 0x40800000;
            this.MaxExpansion = *(0x2B43580);
            this.MaxFactions = 10;
            this.MaxTotalEmpireControlledSectorsLower = *(0x2B43620);
            this.MaxTotalEmpireControlledSectorsPower = 0x40000000;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FEFC54;
            System.Collections.Generic.List<object>.ctor(x0);
            this.SpecialFactionPrefabs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FEFC54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
