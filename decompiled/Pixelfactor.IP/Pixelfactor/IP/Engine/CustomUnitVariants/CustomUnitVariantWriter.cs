// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CustomUnitVariants
// TypeDefIndex: 2125
// ============================================================================
namespace Pixelfactor.IP.Engine.CustomUnitVariants
{
    public class CustomUnitVariantWriter
    {
        // ---- Methods ----

        // RVA: 0x211DF04 Offset: 0x211DF04
        public void Write(CustomUnitVariant customUnitVariant, BinaryWriter writer)
        {
            if ((*(0x3B0BD5D) & 1) != 0) {
                x0 = this;
                x1 = customUnitVariant;
                x19 = writer;
                x2 = writer;
                x20 = customUnitVariant;
                goto L_211DF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.get_Item()));
            *(0x3B0BD5D) = 1;
            L_211DF60:
            if (customUnitVariant == 0) goto L_211E0AC;
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(customUnitVariant + 0x10));
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(customUnitVariant + 0x18));
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitClassId(writer, MEM64(customUnitVariant + 0x20));
            if (MEM64(customUnitVariant + 0x28) == 0) goto L_211E0AC;
            if (writer == 0) goto L_211E0AC;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(customUnitVariant + 0x28) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customUnitVariant + 0x28) == 0) {
                x0 = MEM64(customUnitVariant + 0x28);
                goto L_211E0AC;
            }
            x0 = MEM64(customUnitVariant + 0x28);
            x21 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<CargoBayItem>.get_Item()));
            x24 = &slot(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.get_Item()));
            L_211DFD4:
            if (x21 >= MEM32(x0 + 0x18)) goto L_211E02C;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_211E0AC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t2 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteComponentClassId(writer, MEM64(t2 + 0x18));
            if (MEM64(customUnitVariant + 0x28) != 0) {
                x0 = MEM64(customUnitVariant + 0x28);
                x21 = (x21 + 1);
                goto L_211DFD4;
            }
            x0 = MEM64(customUnitVariant + 0x28);
            goto L_211E0AC;
            L_211E02C:
            if (MEM64(customUnitVariant + 0x30) == 0) goto L_211E0AC;
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(customUnitVariant + 0x30) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customUnitVariant + 0x30) == 0) {
                x0 = MEM64(customUnitVariant + 0x30);
                goto L_211E0AC;
            }
            x0 = MEM64(customUnitVariant + 0x30);
            x21 = 0;
            L_211E058:
            if (x21 >= MEM32(x0 + 0x18)) goto L_211E0B0;
            t5 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t5 == 0) {
                x0 = t5;
                goto L_211E0AC;
            }
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteCargoClassId(writer, MEM64(t5 + 0x10));
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t5 + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customUnitVariant + 0x30) != 0) {
                x0 = MEM64(customUnitVariant + 0x30);
                x21 = (x21 + 1);
                goto L_211E058;
            }
            x0 = MEM64(customUnitVariant + 0x30);
            L_211E0AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211E0B0:
            return;
        }

        // RVA: 0x211DEFC Offset: 0x211DEFC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
