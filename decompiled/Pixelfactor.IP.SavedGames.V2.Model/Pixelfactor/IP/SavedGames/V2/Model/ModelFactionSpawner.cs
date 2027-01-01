// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9888
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelFactionSpawner
    {
        // ---- Fields ----
        private double <NextFactionSpawnTime>k__BackingField; // 0x10
        private double <NextFreelancerSpawnTime>k__BackingField; // 0x18
        private List<ModelFactionTypeSpawnSetting> <FactionTypeSpawnSettings>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5A9EC Offset: 0x1E5A9EC
        public double get_NextFactionSpawnTime()
        {
            return this;
        }

        // RVA: 0x1E5A9F4 Offset: 0x1E5A9F4
        public void set_NextFactionSpawnTime(double value)
        {
            this.<NextFactionSpawnTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5A9FC Offset: 0x1E5A9FC
        public double get_NextFreelancerSpawnTime()
        {
            return this;
        }

        // RVA: 0x1E5AA04 Offset: 0x1E5AA04
        public void set_NextFreelancerSpawnTime(double value)
        {
            this.<NextFreelancerSpawnTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5AA0C Offset: 0x1E5AA0C
        public List<ModelFactionTypeSpawnSetting> get_FactionTypeSpawnSettings()
        {
            return this.<FactionTypeSpawnSettings>k__BackingField;
        }

        // RVA: 0x1E5AA14 Offset: 0x1E5AA14
        public void set_FactionTypeSpawnSettings(List<ModelFactionTypeSpawnSetting> value)
        {
            this.<FactionTypeSpawnSettings>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5AA1C Offset: 0x1E5AA1C
        public void .ctor()
        {
            if ((*(0x3B0A3B7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>));
                goto L_1E5AA5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>));
            *(0x3B0A3B7) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>));
            L_1E5AA5C:
            this.<NextFactionSpawnTime>k__BackingField = ?;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E5AAA8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<FactionTypeSpawnSettings>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5AAA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
