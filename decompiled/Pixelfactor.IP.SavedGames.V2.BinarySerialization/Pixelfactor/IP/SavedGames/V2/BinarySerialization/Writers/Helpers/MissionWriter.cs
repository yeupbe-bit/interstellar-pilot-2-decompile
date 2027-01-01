// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7763
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class MissionWriter
    {
        // ---- Methods ----

        // RVA: 0x1D925C0 Offset: 0x1D925C0
        public static void Write(BinaryWriter writer, ModelMission mission)
        {
            if ((*(0x3B09E2E) & 1) != 0) {
                x0 = writer;
                x1 = mission;
                x19 = writer;
                x20 = mission;
                goto L_1D926B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionStage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionStage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionStage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission));
            *(0x3B09E2E) = 1;
            L_1D926B8:
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            if (mission == 0) goto L_1D9298C;
            t1 = INDIRECT_CALL(MEM64(MEM64(mission) + 0x178))(mission, MEM64(MEM64(mission) + 0x180), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_1D9298C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, t1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(mission + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(mission + 0x18));
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(mission + 0x20), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(mission + 0x21), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(mission + 0x28), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(mission + 0x24), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(mission + 0x29), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(mission + 0x2A), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(mission + 0x2B), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(mission + 0x30) == 0) goto L_1D927B8;
            x1 = MEM32(MEM64(mission + 0x30) + 0x10);
            goto L_1D927BC;
            L_1D927B8:
            x1 = -1;
            L_1D927BC:
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(mission + 0x38) == 0) goto L_1D927E0;
            x1 = MEM32(MEM64(mission + 0x38) + 0x10);
            goto L_1D927E4;
            L_1D927E0:
            x1 = -1;
            L_1D927E4:
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t15 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(mission + 0x50), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(mission + 0x54), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(mission + 0x60) == 0) {
                x0 = t17;
                goto L_1D9298C;
            }
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(mission + 0x60) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(mission + 0x60) == 0) {
                x0 = MEM64(mission + 0x60);
                goto L_1D9298C;
            }
            t19 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(mission + 0x60));
            local_40 = local_10;
            local_50 = local_20;
            x0 = t19;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMissionStage>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.get_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMissionStage>.MoveNext()));
            L_1D92904:
            t20 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_1D92924;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.MissionWriter.WriteMissionStage(writer, local_20);
            goto L_1D92904;
            L_1D92924:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(mission + 0x58) == 0) goto L_1D9298C;
            t21 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(mission + 0x58) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(mission + 0x58) == 0) {
                x0 = MEM64(mission + 0x58);
                goto L_1D9298C;
            }
            x0 = MEM64(mission + 0x58);
            x21 = 0;
            L_1D9295C:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1D92990;
            t22 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.MissionWriter.WriteMissionObjective(writer, t22);
            if (MEM64(mission + 0x58) != 0) {
                x0 = MEM64(mission + 0x58);
                x21 = (x21 + 1);
                goto L_1D9295C;
            }
            x0 = MEM64(mission + 0x58);
            L_1D9298C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D92990:
            t23 = INDIRECT_CALL(MEM64(MEM64(mission) + 0x178))(mission, MEM64(MEM64(mission) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t23 - 1) > 3) goto L_1D92C60;
            goto (0x1d929c4 + MEM8(0x2b41894[(t23 - 1)])); // indirect jump / switch
            L_1D92C60:
            return;
        }

        // RVA: 0x1D9A0C4 Offset: 0x1D9A0C4
        public static void WriteMissionObjective(BinaryWriter writer, ModelMissionObjective objective)
        {
            if (objective == 0) {
                x0 = writer;
                x1 = objective;
                goto L_1D9A190;
            }
            if (writer == 0) goto L_1D9A190;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(objective + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(objective + 0x18));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(objective + 0x20));
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(objective + 0x28), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(objective + 0x2C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(objective + 0x30), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(objective + 0x31), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(objective + 0x32), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_1D9A190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec2(x0); // tail call
        }

        // RVA: 0x1D9A06C Offset: 0x1D9A06C
        public static void WriteMissionStage(BinaryWriter writer, ModelMissionStage missionStage)
        {
            if (missionStage == 0) {
                x0 = writer;
                x1 = missionStage;
                goto L_1D9A0C0;
            }
            if (writer == 0) goto L_1D9A0C0;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(missionStage + 0x18), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(missionStage + 0x20));
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_1D9A0C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
