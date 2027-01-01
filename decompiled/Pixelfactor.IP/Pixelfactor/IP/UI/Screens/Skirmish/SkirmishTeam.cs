// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish
// TypeDefIndex: 504
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish
{
    public class SkirmishTeam
    {
        // ---- Fields ----
        public List<SkirmishShipItem> Ships; // 0x10
        private string <TeamName>k__BackingField; // 0x18
        private int <TeamIndex>k__BackingField; // 0x20
        private Color <TeamColor>k__BackingField; // 0x24

        // ---- Methods ----

        // RVA: 0x21B6F10 Offset: 0x21B6F10
        public string get_TeamName()
        {
            return this.<TeamName>k__BackingField;
        }

        // RVA: 0x21B6F18 Offset: 0x21B6F18
        public void set_TeamName(string value)
        {
            this.<TeamName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x21B6F20 Offset: 0x21B6F20
        public int get_TeamIndex()
        {
            return this.<TeamIndex>k__BackingField;
        }

        // RVA: 0x21B6F28 Offset: 0x21B6F28
        public void set_TeamIndex(int value)
        {
            this.<TeamIndex>k__BackingField = value;
            return;
        }

        // RVA: 0x21B6F30 Offset: 0x21B6F30
        public Color get_TeamColor()
        {
            return this;
        }

        // RVA: 0x21B6F3C Offset: 0x21B6F3C
        public void set_TeamColor(Color value)
        {
            this.<TeamColor>k__BackingField = f0;
            MEM64(this + 0x2C) = f1;
            MEM64(this + 0x2C) = f2;
            MEM64(this + 0x34) = f3;
            return;
        }

        // RVA: 0x21B58A4 Offset: 0x21B58A4
        public void .ctor()
        {
            if ((*(0x3B0C349) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<SkirmishShipItem>));
                goto L_21B58E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SkirmishShipItem>));
            *(0x3B0C349) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<SkirmishShipItem>));
            L_21B58E4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B5928;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Ships = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_21B5928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
