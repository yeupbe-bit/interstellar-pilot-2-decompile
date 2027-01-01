// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CustomUnitVariants
// TypeDefIndex: 2113
// ============================================================================
namespace Pixelfactor.IP.Engine.CustomUnitVariants
{
    public class CustomUnitVariantBayMod
    {
        // ---- Fields ----
        private int <BayId>k__BackingField; // 0x10
        private ComponentClass <ComponentClass>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x2119228 Offset: 0x2119228
        public int get_BayId()
        {
            return this.<BayId>k__BackingField;
        }

        // RVA: 0x2119230 Offset: 0x2119230
        public void set_BayId(int value)
        {
            this.<BayId>k__BackingField = value;
            return;
        }

        // RVA: 0x2119238 Offset: 0x2119238
        public ComponentClass get_ComponentClass()
        {
            return this.<ComponentClass>k__BackingField;
        }

        // RVA: 0x2119240 Offset: 0x2119240
        public void set_ComponentClass(ComponentClass value)
        {
            this.<ComponentClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2118F50 Offset: 0x2118F50
        public CustomUnitVariantBayMod Clone()
        {
            if ((*(0x3B0BD33) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod));
                goto L_2118F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod));
            *(0x3B0BD33) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod));
            L_2118F84:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2118FC4;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = this.<BayId>k__BackingField;
            MEM64(x0 + 0x18) = this.<ComponentClass>k__BackingField;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this.<ComponentClass>k__BackingField);
            return x0;
            L_2118FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2119248 Offset: 0x2119248
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
