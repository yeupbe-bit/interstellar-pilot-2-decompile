// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Factions
// TypeDefIndex: 10060
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Factions
{
    public class ModelFactionAI
    {
        // ---- Fields ----
        private double <NextUnitSpawnTime>k__BackingField; // 0x10
        private int <NumFleetsSpawned>k__BackingField; // 0x18
        private int <NumUnitsSpawned>k__BackingField; // 0x1C
        private bool <SpawnOnlyAtOwnedDocks>k__BackingField; // 0x20
        private double <LastBuiltUnitTime>k__BackingField; // 0x28
        private double <LastOrderedPatrolTime>k__BackingField; // 0x30
        private FactionSpawnMode <SpawnMode>k__BackingField; // 0x38
        private List<ModelSector> <SpawnSectors>k__BackingField; // 0x40
        private List<ModelUnit> <ExcludedUnits>k__BackingField; // 0x48
        private ModelFactionMercenaryHireInfo <FactionMercenaryHireInfo>k__BackingField; // 0x50

        // ---- Methods ----

        // RVA: 0x1E5FCD8 Offset: 0x1E5FCD8
        public double get_NextUnitSpawnTime()
        {
            return this;
        }

        // RVA: 0x1E5FCE0 Offset: 0x1E5FCE0
        public void set_NextUnitSpawnTime(double value)
        {
            this.<NextUnitSpawnTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FCE8 Offset: 0x1E5FCE8
        public int get_NumFleetsSpawned()
        {
            return this.<NumFleetsSpawned>k__BackingField;
        }

        // RVA: 0x1E5FCF0 Offset: 0x1E5FCF0
        public void set_NumFleetsSpawned(int value)
        {
            this.<NumFleetsSpawned>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FCF8 Offset: 0x1E5FCF8
        public int get_NumUnitsSpawned()
        {
            return this.<NumUnitsSpawned>k__BackingField;
        }

        // RVA: 0x1E5FD00 Offset: 0x1E5FD00
        public void set_NumUnitsSpawned(int value)
        {
            this.<NumUnitsSpawned>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FD08 Offset: 0x1E5FD08
        public bool get_SpawnOnlyAtOwnedDocks()
        {
            return this.<SpawnOnlyAtOwnedDocks>k__BackingField;
        }

        // RVA: 0x1E5FD10 Offset: 0x1E5FD10
        public void set_SpawnOnlyAtOwnedDocks(bool value)
        {
            this.<SpawnOnlyAtOwnedDocks>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5FD1C Offset: 0x1E5FD1C
        public double get_LastBuiltUnitTime()
        {
            return this;
        }

        // RVA: 0x1E5FD24 Offset: 0x1E5FD24
        public void set_LastBuiltUnitTime(double value)
        {
            this.<LastBuiltUnitTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FD2C Offset: 0x1E5FD2C
        public double get_LastOrderedPatrolTime()
        {
            return this;
        }

        // RVA: 0x1E5FD34 Offset: 0x1E5FD34
        public void set_LastOrderedPatrolTime(double value)
        {
            this.<LastOrderedPatrolTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5FD3C Offset: 0x1E5FD3C
        public FactionSpawnMode get_SpawnMode()
        {
            return this.<SpawnMode>k__BackingField;
        }

        // RVA: 0x1E5FD44 Offset: 0x1E5FD44
        public void set_SpawnMode(FactionSpawnMode value)
        {
            this.<SpawnMode>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5FD4C Offset: 0x1E5FD4C
        public List<ModelSector> get_SpawnSectors()
        {
            return this.<SpawnSectors>k__BackingField;
        }

        // RVA: 0x1E5FD54 Offset: 0x1E5FD54
        public void set_SpawnSectors(List<ModelSector> value)
        {
            this.<SpawnSectors>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5FD5C Offset: 0x1E5FD5C
        public List<ModelUnit> get_ExcludedUnits()
        {
            return this.<ExcludedUnits>k__BackingField;
        }

        // RVA: 0x1E5FD64 Offset: 0x1E5FD64
        public void set_ExcludedUnits(List<ModelUnit> value)
        {
            this.<ExcludedUnits>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5FD6C Offset: 0x1E5FD6C
        public ModelFactionMercenaryHireInfo get_FactionMercenaryHireInfo()
        {
            return this.<FactionMercenaryHireInfo>k__BackingField;
        }

        // RVA: 0x1E5FD74 Offset: 0x1E5FD74
        public void set_FactionMercenaryHireInfo(ModelFactionMercenaryHireInfo value)
        {
            this.<FactionMercenaryHireInfo>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5FD7C Offset: 0x1E5FD7C
        public virtual FactionAIType get_AIType()
        {
            return 5;
        }

        // RVA: 0x1E5FD84 Offset: 0x1E5FD84
        public void .ctor()
        {
            if ((*(0x3B0A3CF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelSector>));
                goto L_1E5FDDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            *(0x3B0A3CF) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelSector>));
            L_1E5FDDC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5FE58;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<SpawnSectors>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelUnit>));
            if (x0 == 0) goto L_1E5FE58;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<ExcludedUnits>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5FE58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
