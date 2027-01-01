// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7762
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class JobWriter
    {
        // ---- Methods ----

        // RVA: 0x1D93A50 Offset: 0x1D93A50
        public static void Write(BinaryWriter writer, ModelJob job)
        {
            if ((*(0x3B09E2D) & 1) != 0) {
                x0 = writer;
                x1 = job;
                x19 = writer;
                x20 = job;
                goto L_1D93AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelBreakdownJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelCourierJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDeliverShipJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob));
            *(0x3B09E2D) = 1;
            L_1D93AA4:
            if (job == 0) goto L_1D93D84;
            if (writer == 0) goto L_1D93D84;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(job + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(job + 0x30) == 0) goto L_1D93AD4;
            x1 = MEM32(MEM64(job + 0x30) + 0x10);
            goto L_1D93AD8;
            L_1D93AD4:
            x1 = -1;
            L_1D93AD8:
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(job + 0x28) == 0) goto L_1D93AFC;
            x1 = MEM32(MEM64(job + 0x28) + 0x10);
            goto L_1D93B00;
            L_1D93AFC:
            x1 = -1;
            L_1D93B00:
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(job + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(job + 0x24), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(job) + 0x178))(job, MEM64(MEM64(job) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t7 - 1) > 3) goto L_1D93CD4;
            goto (0x1d93b90 + MEM8(0x2b41898[(t7 - 1)])); // indirect jump / switch
            L_1D93CD4:
            return;
            L_1D93D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(job);
        }
    }
}
