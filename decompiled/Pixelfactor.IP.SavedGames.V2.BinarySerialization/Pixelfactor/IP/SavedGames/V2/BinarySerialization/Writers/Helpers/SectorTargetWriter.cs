// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7764
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class SectorTargetWriter
    {
        // ---- Methods ----

        // RVA: 0x1D807A4 Offset: 0x1D807A4
        public static void Write(BinaryWriter writer, ModelSectorTarget sectorTarget)
        {
            if (sectorTarget == 0) {
                x0 = writer;
                x1 = sectorTarget;
                goto L_1D80800;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, sectorTarget);
            if (MEM64(sectorTarget + 0x20) == 0) {
                x19 = writer;
                x20 = sectorTarget;
                goto L_1D807F8;
            }
            if (writer == 0) {
                x1 = MEM32(MEM64(sectorTarget + 0x20) + 0x10);
                goto L_1D80800;
            }
            x1 = MEM32(MEM64(sectorTarget + 0x20) + 0x10);
            L_1D807D4:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(sectorTarget + 0x28) == 0) goto L_1D80804;
            x1 = MEM32(MEM64(sectorTarget + 0x28) + 0x10);
            goto L_1D80808;
            L_1D807F8:
            if (writer != 0) {
                x1 = -1;
                goto L_1D807D4;
            }
            x1 = -1;
            L_1D80800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D80804:
            x1 = -1;
            L_1D80808:
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(sectorTarget + 0x30) == 0) goto L_1D8082C;
            x1 = MEM32(MEM64(sectorTarget + 0x30) + 0x10);
            goto L_1D80830;
            L_1D8082C:
            x1 = -1;
            L_1D80830:
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
        }
    }
}
