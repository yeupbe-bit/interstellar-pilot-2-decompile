// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9876
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelDamageType
    {
        // ---- Fields ----
        private float <Damage>k__BackingField; // 0x10
        private float <MiningDamage>k__BackingField; // 0x14
        private ShieldDamageType <ShieldDamageType>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E59E70 Offset: 0x1E59E70
        public float get_Damage()
        {
            return this;
        }

        // RVA: 0x1E59E78 Offset: 0x1E59E78
        public void set_Damage(float value)
        {
            this.<Damage>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E59E80 Offset: 0x1E59E80
        public float get_MiningDamage()
        {
            return this;
        }

        // RVA: 0x1E59E88 Offset: 0x1E59E88
        public void set_MiningDamage(float value)
        {
            this.<MiningDamage>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E59E90 Offset: 0x1E59E90
        public ShieldDamageType get_ShieldDamageType()
        {
            return this.<ShieldDamageType>k__BackingField;
        }

        // RVA: 0x1E59E98 Offset: 0x1E59E98
        public void set_ShieldDamageType(ShieldDamageType value)
        {
            this.<ShieldDamageType>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59EA0 Offset: 0x1E59EA0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
