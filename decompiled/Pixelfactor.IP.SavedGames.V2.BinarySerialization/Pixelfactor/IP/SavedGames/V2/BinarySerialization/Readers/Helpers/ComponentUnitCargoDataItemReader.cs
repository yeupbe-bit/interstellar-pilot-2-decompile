// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
// TypeDefIndex: 7881
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
{
    public static class ComponentUnitCargoDataItemReader
    {
        // ---- Methods ----

        // RVA: 0x1E4F854 Offset: 0x1E4F854
        public static ModelComponentUnitCargoDataItem Read(BinaryReader reader)
        {
            if ((*(0x3B0A39B) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
                goto L_1E4F888;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
            *(0x3B0A39B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
            L_1E4F888:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E4F8E4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem.ctor(x0);
            if (reader == 0) goto L_1E4F8E4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t2;
            return x0;
            L_1E4F8E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
