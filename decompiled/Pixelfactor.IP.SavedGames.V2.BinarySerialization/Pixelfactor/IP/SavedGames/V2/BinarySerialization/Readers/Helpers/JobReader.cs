// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
// TypeDefIndex: 7885
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
{
    public static class JobReader
    {
        // ---- Methods ----

        // RVA: 0x1E4FE9C Offset: 0x1E4FE9C
        public static ModelJob Read(BinaryReader reader, JobType jobType, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelUnit> units)
        {
            if ((*(0x3B0A3A0) & 1) != 0) {
                x19 = jobType;
                x2 = sectors;
                x20 = reader;
                x21 = units;
                x23 = factions;
                x3 = factions;
                x4 = units;
                goto L_1E4FF28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelBreakdownJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelCourierJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDeliverShipJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob));
            *(0x3B0A3A0) = 1;
            L_1E4FF28:
            t1 = Pixelfactor.IP.SavedGames.V2.Model.CreateJobFromJobType.CreateJob(jobType);
            if (reader == 0) {
                x0 = t1;
                goto L_1E5029C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t2;
                x19 = t1;
                goto L_1E5029C;
            }
            MEM32(t1 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(units, t3);
            MEM64(t1 + 0x30) = t4;
            IL2CPP_WRITE_BARRIER((t1 + 0x30), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(factions, t5);
            MEM64(t1 + 0x28) = t6;
            IL2CPP_WRITE_BARRIER((t1 + 0x28), t6);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(t1 + 0x18) = f0;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(t1 + 0x20) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(t1 + 0x24) = t9;
            t10 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x178))(t1, MEM64(MEM64(t1) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t10 - 1) > 3) {
                x19 = t1;
                goto L_1E50284;
            }
            goto (0x1e5004c + MEM8(0x2b41d60[(t10 - 1)])); // indirect jump / switch
            L_1E50284:
            return x19;
            L_1E5029C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(x19);
        }
    }
}
