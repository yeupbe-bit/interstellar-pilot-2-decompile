// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 794
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class ManageUnitVariantItemWrapper
    {
        // ---- Fields ----
        private CustomUnitVariant <CustomUnitVariant>k__BackingField; // 0x10
        private string <FileNameWithoutDirectory>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E93090 Offset: 0x1E93090
        public CustomUnitVariant get_CustomUnitVariant()
        {
            return this.<CustomUnitVariant>k__BackingField;
        }

        // RVA: 0x1E93098 Offset: 0x1E93098
        public void set_CustomUnitVariant(CustomUnitVariant value)
        {
            this.<CustomUnitVariant>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E930A0 Offset: 0x1E930A0
        public string get_FileNameWithoutDirectory()
        {
            return this.<FileNameWithoutDirectory>k__BackingField;
        }

        // RVA: 0x1E930A8 Offset: 0x1E930A8
        public void set_FileNameWithoutDirectory(string value)
        {
            this.<FileNameWithoutDirectory>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E930B0 Offset: 0x1E930B0
        public override bool Equals(object obj)
        {
            if ((*(0x3B0A603) & 1) != 0) {
                x0 = this;
                x1 = obj;
                x19 = this;
                x20 = obj;
                goto L_1E930E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantItemWrapper));
            *(0x3B0A603) = 1;
            L_1E930E0:
            if (obj == 0) goto L_1E9311C;
            if (MEM8(MEM64(obj) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantItemWrapper) + 0x12C)) goto L_1E9311C;
            if (MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantItemWrapper) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantItemWrapper)) {
                x8 = (MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantItemWrapper) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantItemWrapper) ? obj : 0);
                goto L_1E93130;
            }
            L_1E9311C:
            x8 = 0;
            L_1E93120:
            return x8;
            L_1E93130:
            if (x8 == 0) goto L_1E93170;
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x8 = (((this.<CustomUnitVariant>k__BackingField == 0 ? 1 : 0) ^ (MEM64(x8 + 0x10) == 0 ? 1 : 0)) ^ 1);
                goto L_1E93120;
            }
            if (MEM64(x8 + 0x10) == 0) {
                x8 = (((this.<CustomUnitVariant>k__BackingField == 0 ? 1 : 0) ^ (MEM64(x8 + 0x10) == 0 ? 1 : 0)) ^ 1);
                goto L_1E93120;
            }
            goto MEM64(MEM64(this.<CustomUnitVariant>k__BackingField) + 0x138); // indirect jump / switch
            L_1E93170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E93174 Offset: 0x1E93174
        public override int GetHashCode()
        {
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x8 = this;
                goto L_1E9318C;
            }
            goto MEM64(MEM64(this.<CustomUnitVariant>k__BackingField) + 0x158); // indirect jump / switch
            L_1E9318C:
            return System.Object.GetHashCode(x8); // tail call
        }

        // RVA: 0x1E93198 Offset: 0x1E93198
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
