// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7756
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class ComponentUnitCargoDataItemWriter
    {
        // ---- Methods ----

        // RVA: 0x1D954C4 Offset: 0x1D954C4
        public static void Write(BinaryWriter writer, ModelComponentUnitCargoDataItem cargoItem)
        {
            if (cargoItem == 0) {
                x0 = writer;
                x1 = cargoItem;
                goto L_1D95514;
            }
            if (writer == 0) goto L_1D95514;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(cargoItem + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D95514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
