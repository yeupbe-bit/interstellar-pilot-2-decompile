// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1655
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class FormationSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float AIFormationMinUnitDist; // 0x18
        public float AIFormationUnitRadiusMultiplier; // 0x1C
        public List<FleetFormationStyle> FormationStyles; // 0x20
        public FleetFormationStyle DefaultFormationStyle; // 0x28
        public float MaxFormationScale; // 0x30
        public float MinFormationScale; // 0x34
        public List<NpcFleetFormationStylePreference> NpcFleetFormationStylePreferences; // 0x38

        // ---- Methods ----

        // RVA: 0x2025F28 Offset: 0x2025F28
        public void .ctor()
        {
            if ((*(0x3B0B514) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<FleetFormationStyle>));
                goto L_2025F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetFormationStyle>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FleetFormationStyle>));
            *(0x3B0B514) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<FleetFormationStyle>));
            L_2025F68:
            this.AIFormationMinUnitDist = *(0x2B43AE0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2025FC4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.FormationStyles = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.MaxFormationScale = *(0x2B43AE8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2025FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
