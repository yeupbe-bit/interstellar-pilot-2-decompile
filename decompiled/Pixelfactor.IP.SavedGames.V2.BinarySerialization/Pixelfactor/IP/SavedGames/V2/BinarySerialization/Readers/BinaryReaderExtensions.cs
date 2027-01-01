// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
// TypeDefIndex: 7765
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
{
    public static class BinaryReaderExtensions
    {
        // ---- Methods ----

        // RVA: 0x1D9B194 Offset: 0x1D9B194
        public static Vec2 ReadVec2(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = reader;
                goto L_1D9B1E0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            return t2;
            L_1D9B1E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B1E4 Offset: 0x1D9B1E4
        public static Vec3 ReadVec3(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = reader;
                goto L_1D9B24C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            return t3;
            L_1D9B24C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B250 Offset: 0x1D9B250
        public static Vec4 ReadVec4(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = reader;
                goto L_1D9B2DC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            return t4;
            L_1D9B2DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B2E0 Offset: 0x1D9B2E0
        public static Nullable<Vec3> ReadNullableVec3(BinaryReader reader)
        {
            if ((*(0x3B09E2F) & 1) != 0) {
                x0 = reader;
                x19 = reader;
                goto L_1D9B310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>..ctor()));
            *(0x3B09E2F) = 1;
            L_1D9B310:
            if (reader == 0) goto L_1D9B364;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1D9B34C;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vec3>.ctor(sp, methodof(System.Nullable<Vec3>..ctor()));
            goto L_1D9B350;
            L_1D9B34C:
            local_0 = 0;
            local_8 = 0;
            L_1D9B350:
            return 0;
            L_1D9B364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B368 Offset: 0x1D9B368
        public static ModelDamageType ReadDamageType(BinaryReader reader)
        {
            if ((*(0x3B09E30) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDamageType));
                goto L_1D9B39C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDamageType));
            *(0x3B09E30) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDamageType));
            L_1D9B39C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D9B410;
            Pixelfactor.IP.SavedGames.V2.Model.ModelDamageType.ctor(x0);
            if (reader == 0) goto L_1D9B410;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = t3;
            return x0;
            L_1D9B410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B414 Offset: 0x1D9B414
        public static ModelMission ReadMission(BinaryReader reader, Dictionary<int, ModelMission> missionsById)
        {
            if ((*(0x3B09E31) & 1) != 0) {
                x0 = reader;
                x1 = missionsById;
                x19 = missionsById;
                x20 = reader;
                goto L_1D9B444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMission>()));
            *(0x3B09E31) = 1;
            L_1D9B444:
            if (reader == 0) goto L_1D9B47C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(missionsById, t1); // tail call
            L_1D9B47C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B480 Offset: 0x1D9B480
        public static ModelMissionObjective ReadMissionObjective(BinaryReader reader, Dictionary<int, ModelMissionObjective> missionObjectivesById)
        {
            if ((*(0x3B09E32) & 1) != 0) {
                x0 = reader;
                x1 = missionObjectivesById;
                x19 = missionObjectivesById;
                x20 = reader;
                goto L_1D9B4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMissionObjective>()));
            *(0x3B09E32) = 1;
            L_1D9B4B0:
            if (reader == 0) goto L_1D9B4E8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(missionObjectivesById, t1); // tail call
            L_1D9B4E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B4EC Offset: 0x1D9B4EC
        public static ModelTriggerGroup ReadTriggerGroup(BinaryReader reader, Dictionary<int, ModelTriggerGroup> triggersGroupsById)
        {
            if ((*(0x3B09E33) & 1) != 0) {
                x0 = reader;
                x1 = triggersGroupsById;
                x19 = triggersGroupsById;
                x20 = reader;
                goto L_1D9B51C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelTriggerGroup>()));
            *(0x3B09E33) = 1;
            L_1D9B51C:
            if (reader == 0) goto L_1D9B554;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(triggersGroupsById, t1); // tail call
            L_1D9B554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B558 Offset: 0x1D9B558
        public static ModelUnit ReadUnit(BinaryReader reader, Dictionary<int, ModelUnit> unitsById)
        {
            if ((*(0x3B09E34) & 1) != 0) {
                x0 = reader;
                x1 = unitsById;
                x19 = unitsById;
                x20 = reader;
                goto L_1D9B588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B09E34) = 1;
            L_1D9B588:
            if (reader == 0) goto L_1D9B5C0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(unitsById, t1); // tail call
            L_1D9B5C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B5C4 Offset: 0x1D9B5C4
        public static ModelFaction ReadFaction(BinaryReader reader, Dictionary<int, ModelFaction> factions)
        {
            if ((*(0x3B09E35) & 1) != 0) {
                x0 = reader;
                x1 = factions;
                x19 = factions;
                x20 = reader;
                goto L_1D9B5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            *(0x3B09E35) = 1;
            L_1D9B5F4:
            if (reader == 0) goto L_1D9B62C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(factions, t1); // tail call
            L_1D9B62C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B630 Offset: 0x1D9B630
        public static ModelSector ReadSector(BinaryReader reader, Dictionary<int, ModelSector> sectors)
        {
            if ((*(0x3B09E36) & 1) != 0) {
                x0 = reader;
                x1 = sectors;
                x19 = sectors;
                x20 = reader;
                goto L_1D9B660;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            *(0x3B09E36) = 1;
            L_1D9B660:
            if (reader == 0) goto L_1D9B698;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(sectors, t1); // tail call
            L_1D9B698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B69C Offset: 0x1D9B69C
        public static ModelPerson ReadPerson(BinaryReader reader, Dictionary<int, ModelPerson> people)
        {
            if ((*(0x3B09E37) & 1) != 0) {
                x0 = reader;
                x1 = people;
                x19 = people;
                x20 = reader;
                goto L_1D9B6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            *(0x3B09E37) = 1;
            L_1D9B6CC:
            if (reader == 0) goto L_1D9B704;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(people, t1); // tail call
            L_1D9B704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B708 Offset: 0x1D9B708
        public static ModelDialog ReadDialog(BinaryReader reader, Dictionary<int, ModelDialog> dialogs)
        {
            if ((*(0x3B09E38) & 1) != 0) {
                x0 = reader;
                x1 = dialogs;
                x19 = dialogs;
                x20 = reader;
                goto L_1D9B738;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelDialog>()));
            *(0x3B09E38) = 1;
            L_1D9B738:
            if (reader == 0) goto L_1D9B770;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(dialogs, t1); // tail call
            L_1D9B770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B774 Offset: 0x1D9B774
        public static ModelDialogStage ReadDialogStage(BinaryReader reader, Dictionary<int, ModelDialogStage> dialogStages)
        {
            if ((*(0x3B09E39) & 1) != 0) {
                x0 = reader;
                x1 = dialogStages;
                x19 = dialogStages;
                x20 = reader;
                goto L_1D9B7A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelDialogStage>()));
            *(0x3B09E39) = 1;
            L_1D9B7A4:
            if (reader == 0) goto L_1D9B7DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(dialogStages, t1); // tail call
            L_1D9B7DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B7E0 Offset: 0x1D9B7E0
        public static ModelDialogOption ReadDialogOption(BinaryReader reader, Dictionary<int, ModelDialogOption> dialogOptions)
        {
            if ((*(0x3B09E3A) & 1) != 0) {
                x0 = reader;
                x1 = dialogOptions;
                x19 = dialogOptions;
                x20 = reader;
                goto L_1D9B810;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelDialogOption>()));
            *(0x3B09E3A) = 1;
            L_1D9B810:
            if (reader == 0) goto L_1D9B848;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(dialogOptions, t1); // tail call
            L_1D9B848:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B84C Offset: 0x1D9B84C
        public static ModelFleet ReadFleet(BinaryReader reader, Dictionary<int, ModelFleet> fleets)
        {
            if ((*(0x3B09E3B) & 1) != 0) {
                x0 = reader;
                x1 = fleets;
                x19 = fleets;
                x20 = reader;
                goto L_1D9B87C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            *(0x3B09E3B) = 1;
            L_1D9B87C:
            if (reader == 0) goto L_1D9B8B4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(fleets, t1); // tail call
            L_1D9B8B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B8B8 Offset: 0x1D9B8B8
        public static Version ReadVersion(BinaryReader reader)
        {
            if ((*(0x3B09E3C) & 1) != 0) {
                x0 = reader;
                x19 = reader;
                goto L_1D9B8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B09E3C) = 1;
            L_1D9B8E8:
            if (reader == 0) goto L_1D9B978;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Version));
            if (x0 == 0) goto L_1D9B978;
            System.Version.ctor(x0, t1, t2, t3);
            return x0;
            L_1D9B978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9B97C Offset: 0x1D9B97C
        public static ModelCustomUnitVariant ReadCustomUnitVariant(BinaryReader reader)
        {
            if ((*(0x3B09E3D) & 1) != 0) {
                x0 = reader;
                x19 = reader;
                goto L_1D9B9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantBayMod));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantCargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariant));
            *(0x3B09E3D) = 1;
            L_1D9B9E4:
            if (reader == 0) goto L_1D9BC78;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1D9BC58;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariant));
            if (x0 == 0) goto L_1D9BC78;
            Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariant.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x10) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) {
                x20 = x0;
                x21 = t6;
                goto L_1D9BB80;
            }
            x20 = x0;
            x21 = t6;
            x22 = t5;
            x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantBayMod));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>.Add()));
            L_1D9BAC4:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1D9BC78;
            Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantBayMod.ctor(x0);
            MEM32(x0 + 0x10) = x21;
            MEM32(x0 + 0x14) = t7;
            if (MEM64(x20 + 0x28) == 0) goto L_1D9BC78;
            MEM32(MEM64(x20 + 0x28) + 0x1C) = (MEM32(MEM64(x20 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x28) + 0x10) == 0) goto L_1D9BC78;
            if (MEM64(MEM64(x20 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x23 = MEM64(x20 + 0x28);
                x24 = x0;
                x9 = MEM64(x27);
                goto L_1D9BB48;
            }
            MEM32(MEM64(x20 + 0x28) + 0x18) = (MEM64(MEM64(x20 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20), x0);
            goto L_1D9BB60;
            L_1D9BB48:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1D9BB60:
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x20 + 0x28) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x21 = t8;
                x22 = (x22 - 1);
                goto L_1D9BAC4;
            }
            x21 = t8;
            L_1D9BB80:
            if (x21 < 1) goto L_1D9BC5C;
            x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantCargoBayItem));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>.Add()));
            L_1D9BB98:
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1D9BC78;
            Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantCargoBayItem.ctor(x0);
            MEM32(x0 + 0x10) = t9;
            MEM32(x0 + 0x14) = t10;
            if (MEM64(x20 + 0x30) == 0) goto L_1D9BC78;
            MEM32(MEM64(x20 + 0x30) + 0x1C) = (MEM32(MEM64(x20 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x30) + 0x10) == 0) goto L_1D9BC78;
            if (MEM64(MEM64(x20 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x30) + 0x10) + 0x18)) {
                x22 = MEM64(x20 + 0x30);
                x23 = x0;
                x9 = MEM64(x27);
                goto L_1D9BC34;
            }
            MEM32(MEM64(x20 + 0x30) + 0x18) = (MEM64(MEM64(x20 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x30) + 0x10) + MEM64(MEM64(x20 + 0x30) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x30) + 0x10) + MEM64(MEM64(x20 + 0x30) + 0x18)) + 0x20), x0);
            goto L_1D9BC4C;
            L_1D9BC34:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            L_1D9BC4C:
            if (MEM64(MEM64(x20 + 0x30) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x30) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1D9BB98;
            }
            goto L_1D9BC5C;
            L_1D9BC58:
            x20 = 0;
            L_1D9BC5C:
            return x20;
            L_1D9BC78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9BC7C Offset: 0x1D9BC7C
        public static ModelSectorTarget ReadSectorTarget(BinaryReader reader, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = sectors;
                x2 = units;
                x3 = fleets;
                goto L_1D9BCE4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), units, fleets, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1D9BCD0;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, sectors, units, fleets); // tail call
            L_1D9BCD0:
            return 0;
            L_1D9BCE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
