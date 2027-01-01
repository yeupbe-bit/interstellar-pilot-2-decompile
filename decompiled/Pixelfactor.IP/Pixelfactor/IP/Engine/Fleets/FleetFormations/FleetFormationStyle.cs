// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetFormations
// TypeDefIndex: 1846
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetFormations
{
    public class FleetFormationStyle : MonoBehaviour
    {
        // ---- Fields ----
        public int UniqueId; // 0x18
        public string Name; // 0x20
        private List<FleetFormationDesign> <Formations>k__BackingField; // 0x28
        public Sprite Sprite; // 0x30
        public float ScaleFudge; // 0x38

        // ---- Methods ----

        // RVA: 0x2086CA4 Offset: 0x2086CA4
        public List<FleetFormationDesign> get_Formations()
        {
            return this.<Formations>k__BackingField;
        }

        // RVA: 0x2086CAC Offset: 0x2086CAC
        public void set_Formations(List<FleetFormationDesign> value)
        {
            this.<Formations>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x2086CB4 Offset: 0x2086CB4
        public void .ctor()
        {
            if ((*(0x3B0B7F5) & 1) != 0) {
                x19 = this;
                x21 = &slot("Formation" /* string literal */);
                goto L_2086CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Formation" /* string literal */);
            *(0x3B0B7F5) = 1;
            x21 = &slot("Formation" /* string literal */);
            L_2086CE8:
            this.Name = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(x21));
            this.ScaleFudge = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
