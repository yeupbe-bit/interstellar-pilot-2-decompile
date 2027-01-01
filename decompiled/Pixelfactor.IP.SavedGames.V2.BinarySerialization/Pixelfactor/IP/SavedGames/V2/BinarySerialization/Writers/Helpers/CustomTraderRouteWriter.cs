// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7757
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class CustomTraderRouteWriter
    {
        // ---- Methods ----

        // RVA: 0x1D98D04 Offset: 0x1D98D04
        public static void Write(BinaryWriter writer, ModelCustomTradeRoute customTradeRoute)
        {
            if (customTradeRoute == 0) {
                x0 = writer;
                x1 = customTradeRoute;
                goto L_1D98DA4;
            }
            if (writer == 0) goto L_1D98DA4;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(customTradeRoute + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customTradeRoute + 0x18) == 0) {
                x19 = writer;
                x20 = customTradeRoute;
                goto L_1D98D44;
            }
            x1 = MEM32(MEM64(customTradeRoute + 0x18) + 0x10);
            goto L_1D98D48;
            L_1D98D44:
            x1 = -1;
            L_1D98D48:
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customTradeRoute + 0x20) == 0) goto L_1D98D6C;
            x1 = MEM32(MEM64(customTradeRoute + 0x20) + 0x10);
            goto L_1D98D70;
            L_1D98D6C:
            x1 = -1;
            L_1D98D70:
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_1D98DA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
