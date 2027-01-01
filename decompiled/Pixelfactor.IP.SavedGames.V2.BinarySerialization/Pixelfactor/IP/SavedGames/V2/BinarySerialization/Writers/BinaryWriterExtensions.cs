// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers
// TypeDefIndex: 7749
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers
{
    public static class BinaryWriterExtensions
    {
        // ---- Methods ----

        // RVA: 0x1D7FFB0 Offset: 0x1D7FFB0
        public static void WriteVec2(BinaryWriter writer, Vec2 vector3)
        {
            if (writer == 0) {
                x0 = writer;
                x1 = vector3;
                goto L_1D7FFF4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_1D7FFF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7FFF8 Offset: 0x1D7FFF8
        public static void WriteVec3(BinaryWriter writer, Vec3 vector3)
        {
            if (writer == 0) {
                x0 = writer;
                x1 = vector3;
                goto L_1D80058;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_1D80058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8005C Offset: 0x1D8005C
        public static void WriteVec4(BinaryWriter writer, Vec4 vector4)
        {
            if (writer == 0) {
                x0 = writer;
                x1 = vector4;
                goto L_1D800E0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_1D800E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D800E4 Offset: 0x1D800E4
        public static void WriteNullableVec3(BinaryWriter writer, Nullable<Vec3> vector3)
        {
            local_0 = vector3;
            local_8 = x2;
            if ((*(0x3B09DAA) & 1) != 0) {
                x0 = writer;
                x1 = vector3;
                x19 = writer;
                x20 = vector3;
                x21 = 0x3b09000;
                goto L_1D80128;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>.get_Value()));
            *(0x3B09DAA) = 1;
            x21 = 0x3b09000;
            L_1D80128:
            if (writer == 0) goto L_1D80178;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, ((vector3 & 0xff) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if ((vector3 & 0xff) == 0) goto L_1D80168;
            System.Nullable<Vec3>.get_Value(sp);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            L_1D80168:
            return;
            L_1D80178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8017C Offset: 0x1D8017C
        public static void WriteStringOrEmpty(BinaryWriter writer, string str)
        {
            if ((*(0x3B09DAB) & 1) != 0) {
                x0 = writer;
                x1 = str;
                x19 = writer;
                x20 = str;
                goto L_1D801AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B09DAB) = 1;
            L_1D801AC:
            if (str == 0) goto L_1D801CC;
            if (writer == 0) goto L_1D80200;
            goto L_1D801F4;
            L_1D801CC:
            if (writer == 0) goto L_1D80200;
            L_1D801F4:
            goto MEM64(MEM64(writer) + 0x2C8); // indirect jump / switch
            L_1D80200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D80204 Offset: 0x1D80204
        public static void WriteDamageType(BinaryWriter writer, ModelDamageType damageType)
        {
            if (damageType == 0) {
                x0 = writer;
                x1 = damageType;
                goto L_1D8026C;
            }
            if (writer == 0) goto L_1D8026C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D8026C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D80270 Offset: 0x1D80270
        public static void WriteUnitId(BinaryWriter writer, ModelUnit unit)
        {
            if (unit == 0) {
                x0 = writer;
                goto L_1D80294;
            }
            if (writer == 0) {
                x1 = MEM32(unit + 0x10);
                goto L_1D8029C;
            }
            L_1D80280:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D80294:
            if (writer != 0) goto L_1D80280;
            x1 = -1;
            L_1D8029C:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D802A0 Offset: 0x1D802A0
        public static void WriteDialogId(BinaryWriter writer, ModelDialog dialog)
        {
            if (dialog == 0) {
                x0 = writer;
                goto L_1D802C4;
            }
            if (writer == 0) {
                x1 = MEM32(dialog + 0x20);
                goto L_1D802CC;
            }
            L_1D802B0:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D802C4:
            if (writer != 0) goto L_1D802B0;
            x1 = -1;
            L_1D802CC:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D802D0 Offset: 0x1D802D0
        public static void WriteDialogStageId(BinaryWriter writer, ModelDialogStage dialogStage)
        {
            if (dialogStage == 0) {
                x0 = writer;
                goto L_1D802F4;
            }
            if (writer == 0) {
                x1 = MEM32(dialogStage + 0x20);
                goto L_1D802FC;
            }
            L_1D802E0:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D802F4:
            if (writer != 0) goto L_1D802E0;
            x1 = -1;
            L_1D802FC:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D80300 Offset: 0x1D80300
        public static void WriteDialogOptionId(BinaryWriter writer, ModelDialogOption dialogOption)
        {
            if (dialogOption == 0) {
                x0 = writer;
                goto L_1D80324;
            }
            if (writer == 0) {
                x1 = MEM32(dialogOption + 0x2C);
                goto L_1D8032C;
            }
            L_1D80310:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D80324:
            if (writer != 0) goto L_1D80310;
            x1 = -1;
            L_1D8032C:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D80330 Offset: 0x1D80330
        public static void WriteMissionId(BinaryWriter writer, ModelMission mission)
        {
            if (mission == 0) {
                x0 = writer;
                goto L_1D80354;
            }
            if (writer == 0) {
                x1 = MEM32(mission + 0x14);
                goto L_1D8035C;
            }
            L_1D80340:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D80354:
            if (writer != 0) goto L_1D80340;
            x1 = -1;
            L_1D8035C:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D80360 Offset: 0x1D80360
        public static void WriteMissionObjectiveId(BinaryWriter writer, ModelMissionObjective missionObjective)
        {
            if (missionObjective == 0) {
                x0 = writer;
                goto L_1D80384;
            }
            if (writer == 0) {
                x1 = MEM32(missionObjective + 0x10);
                goto L_1D8038C;
            }
            L_1D80370:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D80384:
            if (writer != 0) goto L_1D80370;
            x1 = -1;
            L_1D8038C:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D80390 Offset: 0x1D80390
        public static void WriteTriggerGroupId(BinaryWriter writer, ModelTriggerGroup triggerGroup)
        {
            if (triggerGroup == 0) {
                x0 = writer;
                goto L_1D803B4;
            }
            if (writer == 0) {
                x1 = MEM32(triggerGroup + 0x10);
                goto L_1D803BC;
            }
            L_1D803A0:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D803B4:
            if (writer != 0) goto L_1D803A0;
            x1 = -1;
            L_1D803BC:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D803C0 Offset: 0x1D803C0
        public static void WriteFactionId(BinaryWriter writer, ModelFaction faction)
        {
            if (faction == 0) {
                x0 = writer;
                goto L_1D803E4;
            }
            if (writer == 0) {
                x1 = MEM32(faction + 0x10);
                goto L_1D803EC;
            }
            L_1D803D0:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D803E4:
            if (writer != 0) goto L_1D803D0;
            x1 = -1;
            L_1D803EC:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D803F0 Offset: 0x1D803F0
        public static void WriteSectorId(BinaryWriter writer, ModelSector sector)
        {
            if (sector == 0) {
                x0 = writer;
                goto L_1D80414;
            }
            if (writer == 0) {
                x1 = MEM32(sector + 0x10);
                goto L_1D8041C;
            }
            L_1D80400:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D80414:
            if (writer != 0) goto L_1D80400;
            x1 = -1;
            L_1D8041C:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D80420 Offset: 0x1D80420
        public static void WritePersonId(BinaryWriter writer, ModelPerson person)
        {
            if (person == 0) {
                x0 = writer;
                goto L_1D80444;
            }
            if (writer == 0) {
                x1 = MEM32(person + 0x20);
                goto L_1D8044C;
            }
            L_1D80430:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D80444:
            if (writer != 0) goto L_1D80430;
            x1 = -1;
            L_1D8044C:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D80450 Offset: 0x1D80450
        public static void WriteFleetId(BinaryWriter writer, ModelFleet fleet)
        {
            if (fleet == 0) {
                x0 = writer;
                goto L_1D80474;
            }
            if (writer == 0) {
                x1 = MEM32(fleet + 0x10);
                goto L_1D8047C;
            }
            L_1D80460:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D80474:
            if (writer != 0) goto L_1D80460;
            x1 = -1;
            L_1D8047C:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D80480 Offset: 0x1D80480
        public static void WritePassengerGroupId(BinaryWriter writer, ModelPassengerGroup passengerGroup)
        {
            if (passengerGroup == 0) {
                x0 = writer;
                goto L_1D804A4;
            }
            if (writer == 0) {
                x1 = MEM32(passengerGroup + 0x10);
                goto L_1D804AC;
            }
            L_1D80490:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D804A4:
            if (writer != 0) goto L_1D80490;
            x1 = -1;
            L_1D804AC:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D804B0 Offset: 0x1D804B0
        public static void WriteVersion(BinaryWriter writer, Version version)
        {
            if (version == 0) {
                x0 = writer;
                x1 = version;
                goto L_1D80518;
            }
            if (writer == 0) goto L_1D80518;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(version + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(version + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D80518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D8051C Offset: 0x1D8051C
        public static void WriteSectorPatrolPathId(BinaryWriter writer, ModelSectorPatrolPath patrolPath)
        {
            if (patrolPath == 0) {
                x0 = writer;
                goto L_1D80540;
            }
            if (writer == 0) {
                x1 = MEM32(patrolPath + 0x10);
                goto L_1D80548;
            }
            L_1D8052C:
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_1D80540:
            if (writer != 0) goto L_1D8052C;
            x1 = -1;
            L_1D80548:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x1D8054C Offset: 0x1D8054C
        public static void WriteCustomVariant(BinaryWriter writer, ModelCustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B09DAC) & 1) != 0) {
                x0 = writer;
                x1 = customUnitVariant;
                x19 = customUnitVariant;
                x20 = writer;
                goto L_1D805A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>.get_Item()));
            *(0x3B09DAC) = 1;
            L_1D805A4:
            if (writer == 0) goto L_1D80740;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (customUnitVariant != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (customUnitVariant == 0) goto L_1D80744;
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(customUnitVariant + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(customUnitVariant + 0x10));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(customUnitVariant + 0x18));
            if (MEM64(customUnitVariant + 0x28) == 0) goto L_1D80740;
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(customUnitVariant + 0x28) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customUnitVariant + 0x28) == 0) {
                x0 = MEM64(customUnitVariant + 0x28);
                goto L_1D80740;
            }
            x0 = MEM64(customUnitVariant + 0x28);
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>.get_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>.get_Item()));
            L_1D80630:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1D806A4;
            t4 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D80740;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t4 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customUnitVariant + 0x28) == 0) {
                x0 = MEM64(customUnitVariant + 0x28);
                goto L_1D80740;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(customUnitVariant + 0x28), x21);
            if (t6 == 0) {
                x0 = t6;
                goto L_1D80740;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t6 + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customUnitVariant + 0x28) != 0) {
                x0 = MEM64(customUnitVariant + 0x28);
                x21 = (x21 + 1);
                goto L_1D80630;
            }
            x0 = MEM64(customUnitVariant + 0x28);
            goto L_1D80740;
            L_1D806A4:
            if (MEM64(customUnitVariant + 0x30) == 0) goto L_1D80740;
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(customUnitVariant + 0x30) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customUnitVariant + 0x30) == 0) {
                x0 = MEM64(customUnitVariant + 0x30);
                goto L_1D80740;
            }
            x0 = MEM64(customUnitVariant + 0x30);
            x21 = 0;
            L_1D806D0:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1D80744;
            t9 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t9 == 0) {
                x0 = t9;
                goto L_1D80740;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t9 + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customUnitVariant + 0x30) == 0) {
                x0 = MEM64(customUnitVariant + 0x30);
                goto L_1D80740;
            }
            t11 = System.Collections.Generic.List<object>.get_Item(MEM64(customUnitVariant + 0x30), x21);
            if (t11 == 0) {
                x0 = t11;
                goto L_1D80740;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(t11 + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(customUnitVariant + 0x30) != 0) {
                x0 = MEM64(customUnitVariant + 0x30);
                x21 = (x21 + 1);
                goto L_1D806D0;
            }
            x0 = MEM64(customUnitVariant + 0x30);
            L_1D80740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D80744:
            return;
        }

        // RVA: 0x1D80754 Offset: 0x1D80754
        public static void WriteSectorTarget(BinaryWriter writer, ModelSectorTarget sectorTarget)
        {
            if (writer == 0) {
                x0 = writer;
                x1 = sectorTarget;
                goto L_1D807A0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, (sectorTarget != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (sectorTarget == 0) goto L_1D80794;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.SectorTargetWriter.Write(writer, sectorTarget); // tail call
            return;
            L_1D80794:
            return;
            L_1D807A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
