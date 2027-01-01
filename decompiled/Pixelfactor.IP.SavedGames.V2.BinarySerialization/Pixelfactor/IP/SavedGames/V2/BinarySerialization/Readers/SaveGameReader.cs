// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
// TypeDefIndex: 7780
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
{
    public class SaveGameReader : ISaveGameReader
    {
        // ---- Fields ----
        private readonly HeaderReader headerReader; // 0x10
        private Dictionary<int, ModelUnit> unitsById; // 0x18
        private Dictionary<int, ModelSector> sectorsById; // 0x20
        private Dictionary<int, ModelFaction> factionsById; // 0x28
        private Dictionary<int, ModelSectorPatrolPath> patrolPathsById; // 0x30
        private Dictionary<int, ModelPerson> peopleById; // 0x38
        private Dictionary<int, ModelPassengerGroup> passengerGroupsById; // 0x40
        private Dictionary<int, ModelFleet> fleetsById; // 0x48
        private Dictionary<int, ModelMission> missionsById; // 0x50
        private Dictionary<int, ModelMissionObjective> missionObjectivesById; // 0x58
        private Dictionary<int, ModelTriggerGroup> triggerGroupsById; // 0x60
        private Dictionary<int, ModelDialog> dialogsById; // 0x68
        private Dictionary<int, ModelDialogStage> dialogStagesById; // 0x70
        private Dictionary<int, ModelDialogOption> dialogOptionsById; // 0x78

        // ---- Methods ----

        // RVA: 0x1D9C94C Offset: 0x1D9C94C
        public static ISavedGame ReadFromPath(string path)
        {
            if ((*(0x3B09E42) & 1) != 0) {
                x19 = path;
                x20 = &slot(typeof(System.IO.BinaryReader));
                goto L_1D9C99C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            *(0x3B09E42) = 1;
            x20 = &slot(typeof(System.IO.BinaryReader));
            L_1D9C99C:
            t1 = System.IO.File.OpenRead(path);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) {
                x20 = t1;
                goto L_1D9CA78;
            }
            System.IO.BinaryReader.ctor(x0, t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            if (x0 == 0) {
                x19 = x0;
                x20 = x0;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1D9CA7C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ctor(x0);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.Read(x0, x0);
            x0 = t2;
            x19 = x0;
            x20 = 0;
            x21 = t2;
            x22 = &slot(typeof(System.IDisposable));
            L_1D9CA08:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D9CA38;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D9CA20:
            if (MEM64(x10 - 0x8) == x1) goto L_1D9CA48;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D9CA20;
            }
            L_1D9CA38:
            il2cpp_helper_0xB00148(x19);
            goto L_1D9CA54;
            L_1D9CA48:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D9CA54:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1D9CA80;
            return x21;
            L_1D9CA78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9CA7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9CA80:
            il2cpp_helper_0xAF5570(x20);
            L_1D9CA8C:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D9CAB0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            x0 = t5;
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1D9CA08;
            L_1D9CAB0:
            x20 = 0;
            L_1D9CAB4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D9CAE4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D9CACC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D9CAF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D9CACC;
            }
            L_1D9CAE4:
            il2cpp_helper_0xB00148(x19);
            goto L_1D9CB00;
            L_1D9CAF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D9CB00:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1D9CB18;
            _Unwind_Resume(x21);
            L_1D9CB18:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            goto L_1D9CAB4;
        }

        // RVA: 0x1D9CFE4 Offset: 0x1D9CFE4
        public ISavedGame Read(BinaryReader reader)
        {
            if ((*(0x3B09E43) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
                goto L_1D9D540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPath>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetSpawner>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMission>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMoon>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMission>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPath>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction leaders" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded damaged components" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded engine throttle data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded moons" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded custom sector appearances" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction excluded unit data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded NPC fleet spawners" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded powered down units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded named units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded sectors" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded destructable units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded patrol paths" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded all faction transactions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit capacitor charges" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit capture cooldown times" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded fleet orders" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded dialog" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded hud data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded passenger groups" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded factions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded invulnerable units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded active units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded all unit components" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded people" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded damaged shields" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit cloak states" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded modded components" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded player fleet settings" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded mercenary data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit radii" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded units under construction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded hangers" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction intel" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit turn rates" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit mass" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded jobs" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit scan range" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded custom unit class names" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded player data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction recent damage" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded fleet order available credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded world" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded person custom titles" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded trigger groups" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded engine data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded player default fleet settings" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded fleets" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction AIs / bounty boards" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded wormholes" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded claims" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded NPC pilots" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded header" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded player unit fleet settings" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit cargo capacity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded ditched units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded auto-fire component data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded auto-turret module data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction relations" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded no destruction units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction opinions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit tractorer info" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction avatar profile Ids" /* string literal */);
            *(0x3B09E43) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            L_1D9D540:
            local_e0 = 0;
            local_e8 = 0;
            local_d0 = 0;
            local_d8 = 0;
            local_b8 = 0;
            local_c0 = 0;
            local_b0 = 0;
            local_98 = 0;
            local_a0 = 0;
            local_90 = 0;
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D9EAB0;
            Pixelfactor.IP.SavedGames.V2.Model.SavedGame.ctor(x0);
            if (this.headerReader == 0) {
                x23 = x0;
                goto L_1D9EAB0;
            }
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader.Read(x0, reader);
            if (t1 == 0) {
                x23 = x0;
                x8 = t1;
                goto L_1D9D5D4;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1D9EAB4;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1D9EAB4;
            }
            x23 = x0;
            x8 = t1;
            L_1D9D5D4:
            MEM64(x23 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x10), x8);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded header" /* string literal */, reader);
            if (reader == 0) goto L_1D9EAB0;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x23 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x23 + 0x18), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadSectors(this, reader);
            if (MEM64((x23 + 0x18) + 0x10) == 0) {
                x0 = t4;
                goto L_1D9EAB0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64((x23 + 0x18) + 0x10), t4);
            local_10 = x23;
            if (MEM64(x23 + 0x28) == 0) {
                x0 = MEM64(x23 + 0x28);
                goto L_1D9EAB0;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x28));
            MEM64((sp + 0xb0) + 0x20) = local_18;
            local_e0 = local_28;
            x0 = t5;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>.Add()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelSector>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            L_1D9D6E0:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xd0));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1D9D710;
            }
            if (local_28 == 0) {
                x0 = t6;
                x2 = local_28;
                goto L_1D9EA78;
            }
            if (this.sectorsById == 0) {
                x0 = this.sectorsById;
                x2 = local_28;
                goto L_1D9EA7C;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.sectorsById, MEM32(local_28 + 0x10), local_28);
            goto L_1D9D6E0;
            L_1D9D710:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded sectors" /* string literal */, reader);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactions(this, reader);
            if (MEM64(x23 + 0x30) == 0) {
                x0 = t8;
                goto L_1D9EAB0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x23 + 0x30), t8);
            if (MEM64(x23 + 0x30) == 0) {
                x0 = MEM64(x23 + 0x30);
                goto L_1D9EAB0;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x30));
            MEM64((sp + 0xb0)) = local_18;
            local_c0 = local_28;
            x0 = t9;
            L_1D9D7AC:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1D9D7DC;
            }
            if (local_28 == 0) {
                x0 = t10;
                x2 = local_28;
                goto L_1D9EA80;
            }
            if (this.factionsById == 0) {
                x0 = this.factionsById;
                x2 = local_28;
                goto L_1D9EA84;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.factionsById, MEM32(local_28 + 0x10), local_28);
            goto L_1D9D7AC;
            L_1D9D7DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded factions" /* string literal */, reader);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllFactionAvatarProfileIds(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded faction avatar profile Ids" /* string literal */, reader);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t13 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPatrolPaths(this, reader);
            if (MEM64(x23 + 0x38) == 0) {
                x0 = t13;
                goto L_1D9EAB0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x23 + 0x38), t13);
            if (MEM64(x23 + 0x38) == 0) {
                x0 = MEM64(x23 + 0x38);
                goto L_1D9EAB0;
            }
            t14 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x38));
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t14;
            L_1D9D8A4:
            t15 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1D9D8D4;
            }
            if (local_28 == 0) {
                x0 = t15;
                x2 = local_28;
                goto L_1D9EA88;
            }
            if (this.patrolPathsById == 0) {
                x0 = this.patrolPathsById;
                x2 = local_28;
                goto L_1D9EA8C;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.patrolPathsById, MEM32(local_28 + 0x10), local_28);
            goto L_1D9D8A4;
            L_1D9D8D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded patrol paths" /* string literal */, reader);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllFactionRelations(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded faction relations" /* string literal */, reader);
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllFactionRecentDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded faction recent damage" /* string literal */, reader);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllFactionOpinions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded faction opinions" /* string literal */, reader);
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnits(this, reader, x23);
            if (MEM64(x23 + 0x40) == 0) {
                x0 = MEM64(x23 + 0x40);
                goto L_1D9EAB0;
            }
            t20 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x40));
            local_70 = local_18;
            local_80 = local_28;
            x0 = t20;
            L_1D9D9E8:
            t21 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_1D9DA18;
            }
            if (local_28 == 0) {
                x0 = t21;
                x2 = local_28;
                goto L_1D9EA90;
            }
            if (this.unitsById == 0) {
                x0 = this.unitsById;
                x2 = local_28;
                goto L_1D9EA94;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.unitsById, MEM32(local_28 + 0x10), local_28);
            goto L_1D9D9E8;
            L_1D9DA18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded units" /* string literal */, reader);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitRadii(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded unit radii" /* string literal */, reader);
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadNamedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded named units" /* string literal */, reader);
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllComponentUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded all unit components" /* string literal */, reader);
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitsUnderConstruction(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitTotalDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadModdedComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded modded components" /* string literal */, reader);
            t28 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitCapacitorCharges(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded unit capacitor charges" /* string literal */, reader);
            t29 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadCloakedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded unit cloak states" /* string literal */, reader);
            t30 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPoweredDownComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded powered down units" /* string literal */, reader);
            t31 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitEngineThrottles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded engine throttle data" /* string literal */, reader);
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadComponentUnitCargo(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded cargo" /* string literal */, reader);
            t33 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllShieldHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded damaged shields" /* string literal */, reader);
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllUnitComponentHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded damaged components" /* string literal */, reader);
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadActiveUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded active units" /* string literal */, reader);
            t36 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllUnitHealthDatas(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded destructable units" /* string literal */, reader);
            t37 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllFactionIntel(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded faction intel" /* string literal */, reader);
            t38 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPassengerGroups(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded passenger groups" /* string literal */, reader);
            t39 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadWormholes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded wormholes" /* string literal */, reader);
            t40 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadHangars(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded hangers" /* string literal */, reader);
            t41 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t42 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFleets(this, reader);
            if (MEM64(x23 + 0x48) == 0) {
                x0 = t42;
                goto L_1D9EAB0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x23 + 0x48), t42);
            if (MEM64(x23 + 0x48) == 0) {
                x0 = MEM64(x23 + 0x48);
                goto L_1D9EAB0;
            }
            t43 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x48));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t43;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>.Add()));
            L_1D9DE8C:
            t44 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t44 & 1) == 0) {
                x0 = t44;
                goto L_1D9DEBC;
            }
            if (local_28 == 0) {
                x0 = t44;
                x2 = local_28;
                goto L_1D9EA98;
            }
            if (this.fleetsById == 0) {
                x0 = this.fleetsById;
                x2 = local_28;
                goto L_1D9EA9C;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.fleetsById, MEM32(local_28 + 0x10), local_28);
            goto L_1D9DE8C;
            L_1D9DEBC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded fleets" /* string literal */, reader);
            t45 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadNamedFleets(this, reader);
            t46 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadDialog(this, reader, x23);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadDialogOptionStageLinks(this, reader, x2);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded dialog" /* string literal */, reader);
            t47 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t48 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPeople(this, reader, (sp + 0xe8));
            if (MEM64(x23 + 0x20) == 0) {
                x0 = t48;
                goto L_1D9EAB0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x23 + 0x20), t48);
            if (t48 == 0) goto L_1D9EAB0;
            if (MEM16(MEM64(t48) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
                x22 = t48;
                goto L_1D9DFCC;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
            x10 = (MEM64(MEM64(t48) + 0xB0) + 8);
            x22 = t48;
            x8 = MEM64(t48);
            x9 = MEM16(MEM64(t48) + 0x12A);
            L_1D9DFB4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D9DFDC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D9DFB4;
            }
            L_1D9DFCC:
            il2cpp_helper_0xB00148(x22);
            goto L_1D9DFE8;
            L_1D9DFDC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D9DFE8:
            t49 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t49 == 0) {
                x0 = t49;
                x23 = t49;
                goto L_1D9EABC;
            }
            x0 = t49;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            x23 = t49;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>.Add()));
            L_1D9E014:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1D9E044;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1D9E02C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D9E054;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D9E02C;
            }
            L_1D9E044:
            il2cpp_helper_0xB00148(x23);
            goto L_1D9E060;
            L_1D9E054:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D9E060:
            t50 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t50 & 1) == 0) {
                x0 = t50;
                goto L_1D9E0E8;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D9E0A0;
            }
            x0 = t50;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1D9E088:
            if (MEM64(x10 - 0x8) == x1) goto L_1D9E0B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D9E088;
            }
            L_1D9E0A0:
            il2cpp_helper_0xB00148(x23);
            goto L_1D9E0BC;
            L_1D9E0B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D9E0BC:
            t51 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t51 == 0) {
                x0 = t51;
                x2 = t51;
                goto L_1D9EAA0;
            }
            if (this.peopleById == 0) {
                x0 = this.peopleById;
                x2 = t51;
                goto L_1D9EAA4;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.peopleById, MEM32(t51 + 0x20), t51);
            goto L_1D9E014;
            L_1D9E0E8:
            if (x23 == 0) {
                x21 = 0x13;
                x24 = 0;
                goto L_1D9E154;
            }
            x21 = 0x13;
            x24 = 0;
            L_1D9E0F4:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1D9E12C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1D9E114:
            if (MEM64(x10 - 0x8) == x1) goto L_1D9E13C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D9E114;
            }
            L_1D9E12C:
            il2cpp_helper_0xB00148(x23);
            goto L_1D9E148;
            L_1D9E13C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D9E148:
            t52 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t52;
            L_1D9E154:
            if (x24 != 0) goto L_1D9EAC0;
            if (x21 == 0x13) goto L_1D9E168;
            if (x21 != 0) goto L_1D9EA54;
            L_1D9E168:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded people" /* string literal */, reader);
            t53 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadDialogOwners(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded people" /* string literal */, reader);
            t54 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFleetOrders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded fleet orders" /* string literal */, reader);
            t55 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadNpcPilots(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded NPC pilots" /* string literal */, reader);
            t56 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionLeaders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded faction leaders" /* string literal */, reader);
            t57 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadJobs(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded jobs" /* string literal */, reader);
            t58 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllFactionAIsAndBountyBoards(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded faction AIs / bounty boards" /* string literal */, reader);
            t59 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionAIExcludedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded faction excluded unit data" /* string literal */, reader);
            t60 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionMercenaryData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded mercenary data" /* string literal */, reader);
            t61 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t62 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFleetSpawners(this, reader);
            if (MEM64(x23 + 0x50) == 0) {
                x0 = t62;
                goto L_1D9EAB0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x23 + 0x50), t62);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded NPC fleet spawners" /* string literal */, reader);
            t63 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t64 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadMissions(this, reader);
            if (MEM64(x23 + 0x60) == 0) {
                x0 = t64;
                goto L_1D9EAB0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x23 + 0x60), t64);
            if (MEM64(x23 + 0x60) == 0) {
                x0 = MEM64(x23 + 0x60);
                goto L_1D9EAB0;
            }
            t65 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x60));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t65;
            x21 = &slot("Loaded jobs" /* string literal */);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
            L_1D9E3E8:
            t66 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t66 & 1) == 0) {
                x0 = t66;
                goto L_1D9E418;
            }
            if (local_28 == 0) {
                x0 = t66;
                x2 = local_28;
                goto L_1D9EAA8;
            }
            if (this.missionsById == 0) {
                x0 = this.missionsById;
                x2 = local_28;
                goto L_1D9EAAC;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionsById, MEM32(local_28 + 0x14), local_28);
            goto L_1D9E3E8;
            L_1D9E418:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, MEM64(x21), reader);
            t67 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t68 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t68 & 1) == 0) goto L_1D9E4AC;
            t69 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadGamePlayer(this, reader);
            MEM64(x23 + 0x58) = t69;
            IL2CPP_WRITE_BARRIER((x23 + 0x58), t69);
            if (MEM64((x23 + 0x58)) == 0) {
                x0 = MEM64((x23 + 0x58));
                goto L_1D9EAB0;
            }
            MEM64(MEM64((x23 + 0x58)) + 0x38) = 0;
            IL2CPP_WRITE_BARRIER((MEM64((x23 + 0x58)) + 0x38), 0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded player data" /* string literal */, reader);
            L_1D9E4AC:
            t70 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t71 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x23 + 0x68) = t71;
            IL2CPP_WRITE_BARRIER((x23 + 0x68), t71);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded hud data" /* string literal */, reader);
            t72 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAllFactionTransactions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded all faction transactions" /* string literal */, reader);
            t73 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t74 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadScenarioData(this, reader);
            MEM64(x23 + 0x70) = t74;
            IL2CPP_WRITE_BARRIER((x23 + 0x70), t74);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded world" /* string literal */, reader);
            t75 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t76 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadMoons(this, reader);
            if (MEM64((x23 + 0x70) + 0x8) == 0) {
                x0 = t76;
                goto L_1D9EAB0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64((x23 + 0x70) + 0x8), t76);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded moons" /* string literal */, reader);
            t77 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t78 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadSeedOptions(t77, reader);
            MEM64(x23 + 0x80) = t78;
            IL2CPP_WRITE_BARRIER((x23 + 0x80), t78);
            t79 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAutoTurretModuleData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded auto-turret module data" /* string literal */, reader);
            t80 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAutoFireComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded auto-fire component data" /* string literal */, reader);
            t81 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitCaptureCooldownTimes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded unit capture cooldown times" /* string literal */, reader);
            t82 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerFleetSettings(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded player fleet settings" /* string literal */, reader);
            t83 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadCustomSectorAppearances(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded custom sector appearances" /* string literal */, reader);
            t84 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitMass(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded unit mass" /* string literal */, reader);
            t85 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitTurnRates(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded unit turn rates" /* string literal */, reader);
            t86 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitCargoCapacity(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded unit cargo capacity" /* string literal */, reader);
            t87 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitScanRange(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded unit scan range" /* string literal */, reader);
            t88 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadInvulnerableUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded invulnerable units" /* string literal */, reader);
            t89 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadNoDestructionUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded no destruction units" /* string literal */, reader);
            t90 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFleetOrderAvailableCredits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded fleet order available credits" /* string literal */, reader);
            t91 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPersonCustomTitles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded person custom titles" /* string literal */, reader);
            t92 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadTriggerGroups(this, reader, x23);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded trigger groups" /* string literal */, reader);
            t93 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadDitchedUnits(this, reader, x23);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded ditched units" /* string literal */, reader);
            t94 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t95 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadEngineData(t94, reader);
            MEM64(x23 + 0x90) = t95;
            IL2CPP_WRITE_BARRIER((x23 + 0x90), t95);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded engine data" /* string literal */, reader);
            t96 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerUnitFleetSettings(this, reader, x23);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded player unit fleet settings" /* string literal */, reader);
            t97 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerDefaultFleetSettings(this, reader, x23);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded player default fleet settings" /* string literal */, reader);
            t98 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitTractorerInfo(this, reader, x23);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded unit tractorer info" /* string literal */, reader);
            t99 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadCustomUnitClasses(this, reader, x2);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded custom unit class names" /* string literal */, reader);
            t100 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadClaims(this, reader, x23);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.PrintStatus(x0, "Loaded claims" /* string literal */, reader);
            L_1D9EA54:
            return x23;
            L_1D9EA78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EA7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EA80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EA84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EA88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EA8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EA90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EA94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EA98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EA9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EAA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EAA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EAAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EAB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EAB4:
            il2cpp_helper_0xB0EE7C(x8);
            L_1D9EABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D9EAC0:
            il2cpp_helper_0xAF5570(x24);
            goto L_1D9ED9C;
            L_1D9ED9C:
            if (x1 != 1) {
                x22 = x0;
                goto L_1D9EDC4;
            }
            t101 = __cxa_begin_catch(x0);
            t102 = __cxa_end_catch(t101);
            if (x23 != 0) {
                x0 = t102;
                x21 = 0;
                x24 = MEM64(t101);
                goto L_1D9E0F4;
            }
            x0 = t102;
            x21 = 0;
            x24 = MEM64(t101);
            goto L_1D9E154;
            L_1D9EDC4:
            if (x23 == 0) {
                x24 = 0;
                goto L_1D9EE2C;
            }
            x24 = 0;
            L_1D9EDCC:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1D9EE04;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1D9EDEC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D9EE14;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D9EDEC;
            }
            L_1D9EE04:
            il2cpp_helper_0xB00148(x23);
            goto L_1D9EE20;
            L_1D9EE14:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D9EE20:
            t103 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D9EE2C:
            if (x24 != 0) goto L_1D9EE38;
            _Unwind_Resume(x22);
            L_1D9EE38:
            il2cpp_helper_0xAF5570(x24);
            if (x23 != 0) {
                x22 = x0;
                goto L_1D9EDCC;
            }
            x22 = x0;
            goto L_1D9EE2C;
        }

        // RVA: 0x1DA154C Offset: 0x1DA154C
        private void ReadDialog(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B09E44) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                x22 = savedGame;
                goto L_1DA166C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialogStage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialogOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialog>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ModelDialogStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelDialogStage, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogOption));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialog));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_0.<ReadDialog>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_1.<ReadDialog>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_1.<ReadDialog>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_1));
            *(0x3B09E44) = 1;
            L_1DA166C:
            if (reader == 0) goto L_1DA1D74;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_10 = t1;
            if (t1 < 1) goto L_1DA1D54;
            local_8 = savedGame;
            x19 = &slot(methodof(System.Collections.Generic.List<ModelDialogMessage>.Add()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelDialogOption>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelDialogOption>.Add()));
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogOption));
            x9 = 0;
            L_1DA16B8:
            local_14 = x9;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_0));
            if (x0 == 0) goto L_1DA1D74;
            local_18 = x0;
            System.Object.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialog));
            if (x0 == 0) goto L_1DA1D74;
            Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialog.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x10) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_24 = t4;
            if (t4 < 1) {
                x28 = x0;
                goto L_1DA1C34;
            }
            local_28 = x0;
            L_1DA1754:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogStage));
            if (x0 == 0) goto L_1DA1D74;
            Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogStage.ctor(x0);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t5;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x30) = (t7 & 1);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t8 < 1) {
                x26 = x0;
                goto L_1DA18D8;
            }
            x26 = x0;
            x27 = t8;
            L_1DA17DC:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogMessage));
            if (x0 == 0) goto L_1DA1D74;
            Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogMessage.ctor(x0);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t9;
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x24) = (t10 & 1);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = t11;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t11);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x18) + 0x8) = t12;
            if (MEM64(x26 + 0x10) == 0) {
                x0 = MEM64(x26 + 0x10);
                goto L_1DA1D74;
            }
            MEM32(MEM64(x26 + 0x10) + 0x1C) = (MEM32(MEM64(x26 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x26 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x26 + 0x10);
                goto L_1DA1D74;
            }
            if (MEM64(MEM64(x26 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x26 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x26 + 0x10);
                x28 = x0;
                x9 = MEM64(x19);
                goto L_1DA18BC;
            }
            MEM32(MEM64(x26 + 0x10) + 0x18) = (MEM64(MEM64(x26 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x26 + 0x10) + 0x10) + MEM64(MEM64(x26 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x26 + 0x10) + 0x10) + MEM64(MEM64(x26 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DA18D0;
            L_1DA18BC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x28);
            L_1DA18D0:
            if (MEM64(MEM64(x26 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x26 + 0x10) + 0x10) + 0x18)) {
                x27 = (x27 - 1);
                goto L_1DA17DC;
            }
            L_1DA18D8:
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t13 < 1) goto L_1DA1A04;
            x27 = t13;
            L_1DA18F8:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1DA1D74;
            Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogOption.ctor(x0);
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t14;
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t15;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t15);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x20) - 0x10) = t16;
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x20) + 0x8) = t17;
            if (this.dialogOptionsById == 0) {
                x0 = this.dialogOptionsById;
                goto L_1DA1D74;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.dialogOptionsById, MEM32(x0 + 0x2C), x0);
            if (MEM64(x26 + 0x18) == 0) {
                x0 = MEM64(x26 + 0x18);
                goto L_1DA1D74;
            }
            MEM32(MEM64(x26 + 0x18) + 0x1C) = (MEM32(MEM64(x26 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x26 + 0x18) + 0x10) == 0) {
                x0 = MEM64(x26 + 0x18);
                goto L_1DA1D74;
            }
            if (MEM64(MEM64(x26 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x26 + 0x18) + 0x10) + 0x18)) {
                x0 = MEM64(x26 + 0x18);
                x28 = x0;
                x9 = MEM64(x24);
                goto L_1DA19E8;
            }
            MEM32(MEM64(x26 + 0x18) + 0x18) = (MEM64(MEM64(x26 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x26 + 0x18) + 0x10) + MEM64(MEM64(x26 + 0x18) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x26 + 0x18) + 0x10) + MEM64(MEM64(x26 + 0x18) + 0x18)) + 0x20), x0);
            goto L_1DA19FC;
            L_1DA19E8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x28);
            L_1DA19FC:
            if (MEM64(MEM64(x26 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x26 + 0x18) + 0x10) + 0x18)) {
                x27 = (x27 - 1);
                goto L_1DA18F8;
            }
            L_1DA1A04:
            if (this.dialogStagesById == 0) {
                x0 = this.dialogStagesById;
                goto L_1DA1D74;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.dialogStagesById, MEM32(x26 + 0x20), x26);
            if (MEM64(x28 + 0x28) == 0) {
                x0 = MEM64(x28 + 0x28);
                goto L_1DA1D74;
            }
            MEM32(MEM64(x28 + 0x28) + 0x1C) = (MEM32(MEM64(x28 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x28 + 0x28) + 0x10) == 0) {
                x0 = MEM64(x28 + 0x28);
                goto L_1DA1D74;
            }
            if (MEM64(MEM64(x28 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x28 + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(x28 + 0x28);
                x9 = methodof(System.Collections.Generic.List<ModelDialogStage>.Add());
                goto L_1DA1A80;
            }
            MEM32(MEM64(x28 + 0x28) + 0x18) = (MEM64(MEM64(x28 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x28 + 0x28) + 0x10) + MEM64(MEM64(x28 + 0x28) + 0x18)) + 0x20) = x26;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x28 + 0x28) + 0x10) + MEM64(MEM64(x28 + 0x28) + 0x18)) + 0x20), x26);
            goto L_1DA1A94;
            L_1DA1A80:
            System.Collections.Generic.List<object>.AddWithResize(x0, x26);
            L_1DA1A94:
            if (x29 != t4) goto L_1DA1754;
            if (t4 < 1) goto L_1DA1C34;
            x26 = 0;
            L_1DA1AB4:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_1));
            if (x0 == 0) goto L_1DA1D74;
            System.Object.ctor(x0);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t18;
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t19;
            if (((MEM32(x0 + 0x10) >> 31) & 1) != 0) {
                x0 = t19;
                x27 = x0;
                goto L_1DA1B98;
            }
            if (MEM64(x28 + 0x28) == 0) {
                x0 = MEM64(x28 + 0x28);
                goto L_1DA1D74;
            }
            t20 = System.Collections.Generic.List<object>.get_Item(MEM64(x28 + 0x28), x26);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelDialogStage, bool>));
            if (x0 == 0) goto L_1DA1D74;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_1.<ReadDialog>b__1()));
            t21 = System.Linq.Enumerable.FirstOrDefault<object>(x29, x0);
            if (t20 == 0) {
                x0 = t21;
                goto L_1DA1D74;
            }
            MEM64(t20 + 0x28) = t21;
            IL2CPP_WRITE_BARRIER((t20 + 0x28), t21);
            x0 = MEM32(x0 + 0x14);
            x27 = x0;
            x28 = (t20 + 0x28);
            L_1DA1B98:
            if (((x0 >> 31) & 1) != 0) goto L_1DA1C24;
            if (MEM64(x28 + 0x28) == 0) {
                x0 = MEM64(x28 + 0x28);
                goto L_1DA1D74;
            }
            t22 = System.Collections.Generic.List<object>.get_Item(MEM64(x28 + 0x28), x26);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelDialogStage, bool>));
            if (x0 == 0) goto L_1DA1D74;
            System.Func<object, bool>.ctor(x0, x27, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_1.<ReadDialog>b__2()));
            t23 = System.Linq.Enumerable.FirstOrDefault<object>(x29, x0);
            if (t22 == 0) {
                x0 = t23;
                goto L_1DA1D74;
            }
            MEM64(t22 + 0x38) = t23;
            IL2CPP_WRITE_BARRIER((t22 + 0x38), t23);
            x28 = (t22 + 0x38);
            L_1DA1C24:
            if (t4 != (x26 + 1)) {
                x26 = (x26 + 1);
                goto L_1DA1AB4;
            }
            L_1DA1C34:
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t24;
            if (((t24 >> 31) & 1) != 0) goto L_1DA1CB0;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelDialogStage, bool>));
            if (x0 == 0) goto L_1DA1D74;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass16_0.<ReadDialog>b__0()));
            t25 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(x28 + 0x28), x0);
            MEM64(x28 + 0x18) = t25;
            IL2CPP_WRITE_BARRIER((x28 + 0x18), t25);
            L_1DA1CB0:
            if (this.dialogsById == 0) {
                x0 = this.dialogsById;
                goto L_1DA1D74;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.dialogsById, MEM32(x28 + 0x20), x28);
            if (x0 == 0) goto L_1DA1D74;
            if (MEM64(x0 + 0xC0) == 0) {
                x0 = MEM64(x0 + 0xC0);
                goto L_1DA1D74;
            }
            MEM32(MEM64(x0 + 0xC0) + 0x1C) = (MEM32(MEM64(x0 + 0xC0) + 0x1C) + 1);
            if (MEM64(MEM64(x0 + 0xC0) + 0x10) == 0) {
                x0 = MEM64(x0 + 0xC0);
                goto L_1DA1D74;
            }
            if (MEM64(MEM64(x0 + 0xC0) + 0x18) >= MEM32(MEM64(MEM64(x0 + 0xC0) + 0x10) + 0x18)) {
                x0 = MEM64(x0 + 0xC0);
                x9 = methodof(System.Collections.Generic.List<ModelDialog>.Add());
                goto L_1DA1D30;
            }
            MEM32(MEM64(x0 + 0xC0) + 0x18) = (MEM64(MEM64(x0 + 0xC0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x0 + 0xC0) + 0x10) + MEM64(MEM64(x0 + 0xC0) + 0x18)) + 0x20) = x28;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x0 + 0xC0) + 0x10) + MEM64(MEM64(x0 + 0xC0) + 0x18)) + 0x20), x28);
            goto L_1DA1D44;
            L_1DA1D30:
            System.Collections.Generic.List<object>.AddWithResize(x0, x28);
            L_1DA1D44:
            if ((x9 + 1) != t1) {
                x9 = (x9 + 1);
                goto L_1DA16B8;
            }
            L_1DA1D54:
            return;
            L_1DA1D74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA1D78 Offset: 0x1DA1D78
        private void ReadDialogOptionStageLinks(BinaryReader reader, SavedGame savedGame)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                goto L_1DA1DFC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), savedGame, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA1DEC;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DA1DB0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDialogOption(reader, this.dialogOptionsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDialogStage(reader, this.dialogStagesById);
            if (t2 == 0) goto L_1DA1DE4;
            if (t3 == 0) goto L_1DA1DE4;
            MEM64(t2 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x18), t3);
            L_1DA1DE4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA1DB0;
            }
            L_1DA1DEC:
            return;
            L_1DA1DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA4BA4 Offset: 0x1DA4BA4
        private void ReadClaims(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B09E45) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                x24 = savedGame;
                goto L_1DA4C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaim>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaimFaction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaimFaction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaim));
            *(0x3B09E45) = 1;
            L_1DA4C14:
            if (reader == 0) goto L_1DA4E38;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_c = t1;
            if (t1 < 1) goto L_1DA4E14;
            local_0 = savedGame;
            x19 = &slot(methodof(System.Collections.Generic.List<ModelClaimFaction>.Add()));
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaimFaction));
            L_1DA4C50:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaim));
            if (x0 == 0) goto L_1DA4E38;
            Pixelfactor.IP.SavedGames.V2.Model.ModelClaim.ctor(x0);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (t3 < 1) {
                x23 = x0;
                goto L_1DA4D90;
            }
            x23 = x0;
            x24 = t3;
            L_1DA4CB4:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA4E38;
            Pixelfactor.IP.SavedGames.V2.Model.ModelClaimFaction.ctor(x0);
            MEM64(x0 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t4);
            MEM64((x0 + 0x18) - 0x8) = f0;
            MEM64((x0 + 0x18)) = f0;
            if (MEM64(x23 + 0x10) == 0) goto L_1DA4E38;
            MEM32(MEM64(x23 + 0x10) + 0x1C) = (MEM32(MEM64(x23 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x23 + 0x10) + 0x10) == 0) goto L_1DA4E38;
            if (MEM64(MEM64(x23 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x23 + 0x10) + 0x10) + 0x18)) {
                x25 = MEM64(x23 + 0x10);
                x26 = x0;
                x9 = MEM64(x19);
                goto L_1DA4D70;
            }
            MEM32(MEM64(x23 + 0x10) + 0x18) = (MEM64(MEM64(x23 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x23 + 0x10) + 0x10) + MEM64(MEM64(x23 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x23 + 0x10) + 0x10) + MEM64(MEM64(x23 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DA4D88;
            L_1DA4D70:
            System.Collections.Generic.List<object>.AddWithResize(x25, x26);
            L_1DA4D88:
            if (MEM64(MEM64(x23 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x23 + 0x10) + 0x10) + 0x18)) {
                x24 = (x24 - 1);
                goto L_1DA4CB4;
            }
            L_1DA4D90:
            if ((x24 - 1) == 0) goto L_1DA4E38;
            if (MEM64((x24 - 1) + 0xB8) == 0) {
                x0 = MEM64((x24 - 1) + 0xB8);
                goto L_1DA4E38;
            }
            MEM32(MEM64((x24 - 1) + 0xB8) + 0x1C) = (MEM32(MEM64((x24 - 1) + 0xB8) + 0x1C) + 1);
            if (MEM64(MEM64((x24 - 1) + 0xB8) + 0x10) == 0) {
                x0 = MEM64((x24 - 1) + 0xB8);
                goto L_1DA4E38;
            }
            if (MEM64(MEM64((x24 - 1) + 0xB8) + 0x18) >= MEM32(MEM64(MEM64((x24 - 1) + 0xB8) + 0x10) + 0x18)) {
                x0 = MEM64((x24 - 1) + 0xB8);
                x9 = methodof(System.Collections.Generic.List<ModelClaim>.Add());
                goto L_1DA4DF0;
            }
            MEM32(MEM64((x24 - 1) + 0xB8) + 0x18) = (MEM64(MEM64((x24 - 1) + 0xB8) + 0x18) + 1);
            MEM64((MEM64(MEM64((x24 - 1) + 0xB8) + 0x10) + MEM64(MEM64((x24 - 1) + 0xB8) + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64((x24 - 1) + 0xB8) + 0x10) + MEM64(MEM64((x24 - 1) + 0xB8) + 0x18)) + 0x20), x23);
            goto L_1DA4E04;
            L_1DA4DF0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1DA4E04:
            if (x29 != t1) goto L_1DA4C50;
            L_1DA4E14:
            return;
            L_1DA4E38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA4B18 Offset: 0x1DA4B18
        private void ReadCustomUnitClasses(BinaryReader reader, SavedGame savedGame)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                goto L_1DA4BA0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), savedGame, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA4B90;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DA4B50:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DA4B88;
            MEM64(t2 + 0xC8) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0xC8), t3);
            L_1DA4B88:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA4B50;
            }
            L_1DA4B90:
            return;
            L_1DA4BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA499C Offset: 0x1DA499C
        private void ReadUnitTractorerInfo(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B09E46) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1DA49EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTractorerDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem));
            *(0x3B09E46) = 1;
            L_1DA49EC:
            if (reader == 0) goto L_1DA4B14;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA4AF8;
            x22 = t1;
            x27 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelTractorerDataItem>.Add()));
            L_1DA4A20:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == t3) goto L_1DA4AF0;
            if (t2 == 0) goto L_1DA4AF0;
            if (t3 == 0) goto L_1DA4AF0;
            if (savedGame == 0) {
                x0 = t3;
                goto L_1DA4B14;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1DA4B14;
            Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem.ctor(x0);
            MEM64(x0 + 0x10) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t3);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (MEM64(savedGame + 0xB0) == 0) goto L_1DA4B14;
            MEM32(MEM64(savedGame + 0xB0) + 0x1C) = (MEM32(MEM64(savedGame + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0xB0) + 0x10) == 0) goto L_1DA4B14;
            if (MEM64(MEM64(savedGame + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0xB0) + 0x10) + 0x18)) {
                x23 = MEM64(savedGame + 0xB0);
                x24 = x0;
                x9 = MEM64(x28);
                goto L_1DA4AD8;
            }
            MEM32(MEM64(savedGame + 0xB0) + 0x18) = (MEM64(MEM64(savedGame + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0xB0) + 0x10) + MEM64(MEM64(savedGame + 0xB0) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0xB0) + 0x10) + MEM64(MEM64(savedGame + 0xB0) + 0x18)) + 0x20), x0);
            goto L_1DA4AF0;
            L_1DA4AD8:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1DA4AF0:
            if (MEM64(MEM64(savedGame + 0xB0) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0xB0) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA4A20;
            }
            L_1DA4AF8:
            return;
            L_1DA4B14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA4938 Offset: 0x1DA4938
        private void ReadPlayerDefaultFleetSettings(BinaryReader reader, SavedGame savedGame)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                goto L_1DA4998;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), savedGame, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1DA498C;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerFleetSettingsCombined(this, reader);
            if (savedGame == 0) {
                x0 = t2;
                goto L_1DA4998;
            }
            MEM64(savedGame + 0xA8) = t2;
            IL2CPP_WRITE_BARRIER((savedGame + 0xA8), t2); // tail call
            return;
            L_1DA498C:
            return;
            L_1DA4998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA477C Offset: 0x1DA477C
        private void ReadPlayerUnitFleetSettings(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B09E47) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1DA47E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            *(0x3B09E47) = 1;
            L_1DA47E0:
            if (savedGame == 0) goto L_1DA4934;
            if (MEM64(savedGame + 0xA0) != 0) {
                x19 = (savedGame + 0xA0);
                goto L_1DA4824;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            if (x0 == 0) goto L_1DA4934;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64((savedGame + 0xA0)) = x0;
            IL2CPP_WRITE_BARRIER((savedGame + 0xA0), x0);
            x19 = (savedGame + 0xA0);
            L_1DA4824:
            if (reader == 0) goto L_1DA4934;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA491C;
            x22 = t1;
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add()));
            L_1DA4858:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1DA4934;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerFleetSettingsCombined(this, reader);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1DA4934;
            }
            MEM32(MEM64(x19) + 0x1C) = (MEM32(MEM64(x19) + 0x1C) + 1);
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = MEM64(x19);
                goto L_1DA4934;
            }
            if (MEM64(MEM64(x19) + 0x18) >= MEM32(MEM64(MEM64(x19) + 0x10) + 0x18)) {
                x0 = MEM64(x19);
                x23 = x0;
                x9 = MEM64(x26);
                goto L_1DA4900;
            }
            MEM32(MEM64(x19) + 0x18) = (MEM64(MEM64(x19) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19) + 0x10) + MEM64(MEM64(x19) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19) + 0x10) + MEM64(MEM64(x19) + 0x18)) + 0x20), x0);
            goto L_1DA4914;
            L_1DA4900:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1DA4914:
            if (MEM64(MEM64(x19) + 0x18) != MEM32(MEM64(MEM64(x19) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA4858;
            }
            L_1DA491C:
            return;
            L_1DA4934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA4E4C Offset: 0x1DA4E4C
        private ModelPlayerFleetSettingsCombined ReadPlayerFleetSettingsCombined(BinaryReader reader)
        {
            if ((*(0x3B09E48) & 1) != 0) {
                x19 = this;
                x20 = reader;
                goto L_1DA4E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            *(0x3B09E48) = 1;
            L_1DA4E80:
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadSectorTarget(this, reader);
            if (reader == 0) {
                x0 = t1;
                goto L_1DA4F38;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFleetSettings(t2, reader);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerFleetSettingsItem(t3, reader);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            if (x0 == 0) goto L_1DA4F38;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined.ctor(x0);
            MEM32(x0 + 0x20) = t2;
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            if (MEM64((x0 + 0x18)) == 0) {
                x0 = MEM64((x0 + 0x18));
                goto L_1DA4F38;
            }
            MEM64(MEM64((x0 + 0x18)) + 0x38) = t4;
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x18)) + 0x38), t4);
            return x0;
            L_1DA4F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA4F3C Offset: 0x1DA4F3C
        private ModelSectorTarget ReadSectorTarget(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DA4F90;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1DA4F80;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, this.sectorsById, this.unitsById, this.fleetsById); // tail call
            L_1DA4F80:
            return 0;
            L_1DA4F90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA4488 Offset: 0x1DA4488
        private void ReadDitchedUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B09E49) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1DA44D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            *(0x3B09E49) = 1;
            L_1DA44D8:
            if (reader == 0) goto L_1DA45F4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA45D8;
            x22 = t1;
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            L_1DA450C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DA45D0;
            if (savedGame == 0) {
                x0 = t3;
                goto L_1DA45F4;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1DA45F4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            MEM32((x0 + 0x10) + 0x8) = t3;
            if (MEM64(savedGame + 0x98) == 0) goto L_1DA45F4;
            MEM32(MEM64(savedGame + 0x98) + 0x1C) = (MEM32(MEM64(savedGame + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x98) + 0x10) == 0) goto L_1DA45F4;
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x23 = MEM64(savedGame + 0x98);
                x24 = x0;
                x9 = local_b0;
                goto L_1DA45B8;
            }
            MEM32(MEM64(savedGame + 0x98) + 0x18) = (MEM64(MEM64(savedGame + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20), x0);
            goto L_1DA45D0;
            L_1DA45B8:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1DA45D0:
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA450C;
            }
            L_1DA45D8:
            return;
            L_1DA45F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA45F8 Offset: 0x1DA45F8
        private ModelEngineData ReadEngineData(BinaryReader reader)
        {
            if ((*(0x3B09E4A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
                goto L_1DA462C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            *(0x3B09E4A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            L_1DA462C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA4778;
            Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData.ctor(x0);
            if (reader == 0) goto L_1DA4778;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t5;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x30) = t9;
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x34) = t10;
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = t11;
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x3C) = t12;
            return x0;
            L_1DA4778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA41B8 Offset: 0x1DA41B8
        private void ReadTriggerGroups(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B09E4B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = savedGame;
                x20 = this;
                x21 = savedGame;
                goto L_1DA421C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            *(0x3B09E4B) = 1;
            L_1DA421C:
            if (reader == 0) goto L_1DA4484;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA42EC;
            x0 = t1;
            x22 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            L_1DA4250:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadTriggerGroup(x0, reader);
            if (savedGame == 0) {
                x0 = t2;
                goto L_1DA4484;
            }
            if (MEM64(savedGame + 0x88) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1DA4484;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x1C) = (MEM32(MEM64(savedGame + 0x88) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x88) + 0x10) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1DA4484;
            }
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x0 = MEM64(savedGame + 0x88);
                x23 = t2;
                x9 = MEM64(x24);
                goto L_1DA42B4;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x18) = (MEM64(MEM64(savedGame + 0x88) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20), t2);
            if (t2 != 0) {
                x23 = t2;
                goto L_1DA42CC;
            }
            goto L_1DA4484;
            L_1DA42B4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            if (x23 == 0) goto L_1DA4484;
            L_1DA42CC:
            if (this.triggerGroupsById == 0) {
                x0 = this.triggerGroupsById;
                goto L_1DA4484;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.triggerGroupsById, MEM32(x23 + 0x10), x23);
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA4250;
            }
            L_1DA42EC:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1DA446C;
            x21 = t3;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            L_1DA4320:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) {
                x22 = t4;
                goto L_1DA43C8;
            }
            x22 = t4;
            x23 = t5;
            L_1DA4350:
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadTrigger(this, reader);
            if (x22 == 0) {
                x0 = t6;
                goto L_1DA4484;
            }
            if (MEM64(x22 + 0x38) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1DA4484;
            }
            MEM32(MEM64(x22 + 0x38) + 0x1C) = (MEM32(MEM64(x22 + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x38) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1DA4484;
            }
            if (MEM64(MEM64(x22 + 0x38) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                x9 = MEM64(x25);
                goto L_1DA43B0;
            }
            MEM32(MEM64(x22 + 0x38) + 0x18) = (MEM64(MEM64(x22 + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20), t6);
            goto L_1DA43C0;
            L_1DA43B0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA43C0:
            if (MEM64(MEM64(x22 + 0x38) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA4350;
            }
            L_1DA43C8:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t7 < 1) goto L_1DA4460;
            x23 = t7;
            L_1DA43E8:
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadAction(this, reader);
            if (x22 == 0) {
                x0 = t8;
                goto L_1DA4484;
            }
            if (MEM64(x22 + 0x40) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1DA4484;
            }
            MEM32(MEM64(x22 + 0x40) + 0x1C) = (MEM32(MEM64(x22 + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x40) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1DA4484;
            }
            if (MEM64(MEM64(x22 + 0x40) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                x9 = MEM64(x26);
                goto L_1DA4448;
            }
            MEM32(MEM64(x22 + 0x40) + 0x18) = (MEM64(MEM64(x22 + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20) = t8;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20), t8);
            goto L_1DA4458;
            L_1DA4448:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA4458:
            if (MEM64(MEM64(x22 + 0x40) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA43E8;
            }
            L_1DA4460:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1DA4320;
            }
            L_1DA446C:
            return;
            L_1DA4484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA51E0 Offset: 0x1DA51E0
        private ModelTriggerGroup ReadTriggerGroup(BinaryReader reader)
        {
            if ((*(0x3B09E4C) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
                goto L_1DA5214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            *(0x3B09E4C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            L_1DA5214:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA5300;
            Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup.ctor(x0);
            if (reader == 0) goto L_1DA5300;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x30) = (t8 & 0xff);
            return x0;
            L_1DA5300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA5304 Offset: 0x1DA5304
        private ModelTrigger ReadTrigger(BinaryReader reader)
        {
            if ((*(0x3B09E4D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b09000;
                x20 = reader;
                x21 = this;
                goto L_1DA535C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            *(0x3B09E4D) = 1;
            x19 = 0x3b09000;
            L_1DA535C:
            if (reader == 0) goto L_1DA54F8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Triggers.TriggerUtils.CreateModelTrigger(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1DA54F8;
            }
            MEM8(t2 + 0x10) = (t3 & 1);
            if (t1 <= 0x32c8) {
                x19 = t2;
                x22 = t1;
                goto L_1DA53DC;
            }
            if (t1 == 0xcb20) {
                x19 = t2;
                goto L_1DA5440;
            }
            if (t1 != 0x3e80) {
                x19 = t2;
                goto L_1DA54E4;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            x0 = t4;
            x19 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            goto L_1DA5454;
            L_1DA53DC:
            if (x22 == 0x64) goto L_1DA5498;
            if (x22 != 0x32c8) goto L_1DA54E4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1DA54FC;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1DA54FC;
            }
            MEM8(x19 + 0x11) = (t5 & 1);
            goto L_1DA54E4;
            L_1DA5440:
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDialogOption(reader, MEM64(x21 + 0x78));
            x0 = t6;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed));
            L_1DA5454:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x21) + 0x12C)) {
                x1 = MEM64(x21);
                goto L_1DA54FC;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x21) + 0x12C)) - 0x8) != MEM64(x21)) {
                x1 = MEM64(x21);
                goto L_1DA54FC;
            }
            MEM64(x19 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((x19 + 0x18), x0);
            goto L_1DA54E4;
            L_1DA5498:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1DA54FC;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1DA54FC;
            }
            MEM32(x19 + 0x14) = f0;
            L_1DA54E4:
            return x19;
            L_1DA54F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DA54FC:
            il2cpp_helper_0xB0EE7C(x19);
        }

        // RVA: 0x1DA5504 Offset: 0x1DA5504
        private ModelAction ReadAction(BinaryReader reader)
        {
            if ((*(0x3B09E4E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b09000;
                x20 = reader;
                x21 = this;
                goto L_1DA55B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            *(0x3B09E4E) = 1;
            x19 = 0x3b09000;
            L_1DA55B0:
            if (reader == 0) goto L_1DA5A04;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Actions.ActionUtils.CreateModelAction(t1);
            if (t1 <= 0x1) {
                x19 = t2;
                x22 = t1;
                goto L_1DA5630;
            }
            if (t1 <= 11) {
                x19 = t2;
                x22 = t1;
                goto L_1DA5674;
            }
            if (t1 == 0x1) {
                x19 = t2;
                goto L_1DA58CC;
            }
            if (t1 != 0x1) {
                x19 = t2;
                goto L_1DA58B8;
            }
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1DA5A04;
            }
            x0 = t3;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            x19 = t2;
            goto L_1DA5878;
            L_1DA5630:
            if (x22 == 0x28a0) goto L_1DA5860;
            if (x22 == 0x28a1) goto L_1DA5774;
            if (x22 != 0x1) goto L_1DA58B8;
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMission(reader, this.missionsById);
            if (x19 == 0) {
                x0 = t4;
                goto L_1DA5A04;
            }
            x0 = t4;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            goto L_1DA5878;
            L_1DA5674:
            if (x22 == 0x1) goto L_1DA5990;
            if (x22 != 0x1) goto L_1DA58B8;
            if (x19 == 0) goto L_1DA56CC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1DA5A08;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1DA5A08;
            }
            L_1DA56CC:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) goto L_1DA58B8;
            x22 = t5;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1DA56F4:
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(reader, this.missionObjectivesById);
            if (t6 == 0) goto L_1DA5768;
            if (x19 == 0) {
                x0 = t6;
                goto L_1DA5A04;
            }
            if (MEM64(x19 + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t6;
                goto L_1DA5A04;
            }
            MEM32(MEM64(x19 + 0x10) + 0x1C) = (MEM32(MEM64(x19 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t6;
                goto L_1DA5A04;
            }
            if (MEM64(MEM64(x19 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x10);
                x1 = t6;
                x9 = MEM64(x23);
                goto L_1DA5758;
            }
            MEM32(MEM64(x19 + 0x10) + 0x18) = (MEM64(MEM64(x19 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20), t6);
            goto L_1DA5768;
            L_1DA5758:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA5768:
            if (MEM64(MEM64(x19 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA56F4;
            }
            goto L_1DA58B8;
            L_1DA5774:
            if (x19 == 0) goto L_1DA57AC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1DA5A08;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1DA5A08;
            }
            L_1DA57AC:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (x19 == 0) {
                x0 = t7;
                goto L_1DA5A04;
            }
            MEM64(x19 + 0x18) = t7;
            IL2CPP_WRITE_BARRIER((x19 + 0x18), t7);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x19 + 0x30) = t8;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t8);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x19 + 0x28) = t9;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), t9);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x19 + 0x20) = t10;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), t10);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x19 + 0x20) - 0x10) = (t11 & 1);
            goto L_1DA58B8;
            L_1DA5860:
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerMessage(x21, reader);
            if (x19 == 0) {
                x0 = t12;
                goto L_1DA5A04;
            }
            x0 = t12;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage));
            L_1DA5878:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x10) + 0x12C)) {
                x1 = MEM64(x10);
                goto L_1DA5A08;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x10) + 0x12C)) - 0x8) != MEM64(x10)) {
                x1 = MEM64(x10);
                goto L_1DA5A08;
            }
            MEM64(x19 + 0x10) = x0;
            x0 = (x19 + 0x10);
            x1 = x0;
            L_1DA58B4:
            IL2CPP_WRITE_BARRIER(x0, x1);
            L_1DA58B8:
            return x19;
            L_1DA58CC:
            if (x19 == 0) goto L_1DA5904;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1DA5A08;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1DA5A08;
            }
            L_1DA5904:
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t15 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(MEM64(x21 + 0x50), t13);
            if (t15 == 0) goto L_1DA58B8;
            if (MEM64(t15 + 0x60) == 0) {
                x0 = MEM64(t15 + 0x60);
                x20 = t14;
                goto L_1DA5A04;
            }
            if (t14 >= MEM32(MEM64(t15 + 0x60) + 0x18)) goto L_1DA58B8;
            t16 = System.Collections.Generic.List<object>.get_Item(MEM64(t15 + 0x60), t14);
            if (x19 == 0) {
                x0 = t16;
                x20 = t14;
                goto L_1DA5A04;
            }
            MEM64(x19 + 0x10) = t16;
            x0 = (x19 + 0x10);
            x1 = t16;
            goto L_1DA58B4;
            L_1DA5990:
            if (x19 == 0) goto L_1DA5A10;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1DA5A08;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1DA5A08;
            }
            t17 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            MEM64(x19 + 0x10) = t17;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t17);
            t18 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1C8))(x20, MEM64(MEM64(x20) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x19 + 0x10) + 0x8) = (t18 & 1);
            goto L_1DA58B8;
            L_1DA5A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DA5A08:
            il2cpp_helper_0xB0EE7C(x19);
            L_1DA5A10:
            t19 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            IL2CPP_THROW_NULL_REFERENCE(t19);
        }

        // RVA: 0x1DA40E0 Offset: 0x1DA40E0
        private void ReadPersonCustomTitles(BinaryReader reader)
        {
            if ((*(0x3B09E4F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA4118;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            *(0x3B09E4F) = 1;
            L_1DA4118:
            if (reader == 0) goto L_1DA41B4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA41A0;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            L_1DA4144:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t2);
            if (t4 == 0) goto L_1DA4198;
            MEM64(t4 + 0x40) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x40), t3);
            L_1DA4198:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA4144;
            }
            L_1DA41A0:
            return;
            L_1DA41B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA3FA0 Offset: 0x1DA3FA0
        private void ReadFleetOrderAvailableCredits(BinaryReader reader)
        {
            if ((*(0x3B09E50) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA3FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            *(0x3B09E50) = 1;
            L_1DA3FF4:
            if (reader == 0) goto L_1DA40DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA40C4;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            L_1DA4028:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (((t3 >> 31) & 1) != 0) goto L_1DA40BC;
            if (t5 == 0) goto L_1DA40BC;
            if (MEM64(t5 + 0x68) == 0) {
                x0 = t5;
                goto L_1DA40DC;
            }
            if (MEM64(MEM64(t5 + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(t5 + 0x68) + 0x10);
                goto L_1DA40DC;
            }
            if (t3 >= MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) goto L_1DA40BC;
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(t5 + 0x68) + 0x10), t3);
            if (t6 == 0) {
                x0 = t6;
                goto L_1DA40DC;
            }
            MEM32(t6 + 0x10) = t4;
            L_1DA40BC:
            if (t3 != MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA4028;
            }
            L_1DA40C4:
            return;
            L_1DA40DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA3D2C Offset: 0x1DA3D2C
        private void ReadUnitCargoCapacity(BinaryReader reader)
        {
            if ((*(0x3B09E51) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA3D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B09E51) = 1;
            L_1DA3D64:
            if (reader == 0) goto L_1DA3DF4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3DE0;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DA3D90:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DA3DD8;
            if (MEM64(t2 + 0x80) == 0) goto L_1DA3DD8;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x28) = 0;
            L_1DA3DD8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA3D90;
            }
            L_1DA3DE0:
            return;
            L_1DA3DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA3DF8 Offset: 0x1DA3DF8
        private void ReadUnitScanRange(BinaryReader reader)
        {
            if ((*(0x3B09E52) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA3E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B09E52) = 1;
            L_1DA3E30:
            if (reader == 0) goto L_1DA3EC4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3EB0;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<int>..ctor()));
            L_1DA3E5C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DA3EA8;
            if (MEM64(t2 + 0x80) == 0) goto L_1DA3EA8;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0x40) = 0;
            L_1DA3EA8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA3E5C;
            }
            L_1DA3EB0:
            return;
            L_1DA3EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA3EC8 Offset: 0x1DA3EC8
        private void ReadInvulnerableUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DA3F30;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3F20;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1DA3F04:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1DA3F18;
            MEM8(t2 + 0x90) = x22;
            L_1DA3F18:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA3F04;
            }
            L_1DA3F20:
            return;
            L_1DA3F30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA3F34 Offset: 0x1DA3F34
        private void ReadNoDestructionUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DA3F9C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3F8C;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1DA3F70:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1DA3F84;
            MEM8(t2 + 0x91) = x22;
            L_1DA3F84:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA3F70;
            }
            L_1DA3F8C:
            return;
            L_1DA3F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA3B40 Offset: 0x1DA3B40
        private void ReadUnitMass(BinaryReader reader)
        {
            if ((*(0x3B09E53) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA3B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B09E53) = 1;
            L_1DA3B78:
            if (reader == 0) goto L_1DA3C00;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3BEC;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DA3BA4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DA3BE4;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(t2 + 0xC0) = 0;
            L_1DA3BE4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA3BA4;
            }
            L_1DA3BEC:
            return;
            L_1DA3C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA3C04 Offset: 0x1DA3C04
        private void ReadUnitTurnRates(BinaryReader reader)
        {
            if ((*(0x3B09E54) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA3C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B09E54) = 1;
            L_1DA3C40:
            if (reader == 0) goto L_1DA3D28;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3D10;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DA3C6C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DA3D08;
            if (MEM64(t2 + 0x80) == 0) goto L_1DA3D08;
            if (f0 <= 0) {
                f8 = f0;
                x0 = t4;
                x22 = t2;
                goto L_1DA3CDC;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x30) = 0;
            f8 = f0;
            x22 = t2;
            L_1DA3CDC:
            if (f8 <= 0) goto L_1DA3D08;
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x23));
            if (MEM64(x22 + 0x80) == 0) goto L_1DA3D28;
            MEM64(MEM64(x22 + 0x80) + 0x38) = 0;
            L_1DA3D08:
            if (f8 != 0) {
                x21 = (x21 - 1);
                goto L_1DA3C6C;
            }
            L_1DA3D10:
            return;
            L_1DA3D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9FC2C Offset: 0x1D9FC2C
        private void ReadUnitsUnderConstruction(BinaryReader reader)
        {
            if ((*(0x3B09E55) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1D9FC68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B09E55) = 1;
            L_1D9FC68:
            if (reader == 0) goto L_1D9FD20;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9FD08;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1D9FC94:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1D9FD00;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1D9FD20;
            }
            MEM32(MEM64(t5 + 0x80) + 0x50) = (t3 & 0xff);
            MEM32(MEM64(t5 + 0x80) + 0x54) = f0;
            L_1D9FD00:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1D9FC94;
            }
            L_1D9FD08:
            return;
            L_1D9FD20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9FD24 Offset: 0x1D9FD24
        private void ReadUnitTotalDamageReceived(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1D9FDA0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9FD90;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1D9FD5C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1D9FD88;
            MEM32(t2 + 0x94) = f0;
            L_1D9FD88:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1D9FD5C;
            }
            L_1D9FD90:
            return;
            L_1D9FDA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA3AC0 Offset: 0x1DA3AC0
        private void ReadCustomSectorAppearances(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DA3B3C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3B2C;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DA3AF8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadCustomSectorAppearance(t2, reader);
            if (t2 == 0) goto L_1DA3B24;
            MEM64(t2 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x88), t3);
            L_1DA3B24:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA3AF8;
            }
            L_1DA3B2C:
            return;
            L_1DA3B3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA5C68 Offset: 0x1DA5C68
        private ModelSectorAppearance ReadCustomSectorAppearance(BinaryReader reader)
        {
            if ((*(0x3B09E56) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
                goto L_1DA5C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            *(0x3B09E56) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            L_1DA5C9C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA5D88;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance.ctor(x0);
            if (reader == 0) goto L_1DA5D88;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = t5;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = f0;
            return x0;
            L_1DA5D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA3968 Offset: 0x1DA3968
        private void ReadPlayerFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B09E57) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA39A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B09E57) = 1;
            L_1DA39A8:
            if (reader == 0) goto L_1DA3ABC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3AA0;
            x21 = t1;
            L_1DA39D4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DA3A98;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1DA3ABC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1DA3ABC;
            MEM64(MEM64(t2 + 0x60) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x60) + 0x38), x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1DA3ABC;
            if (MEM64(MEM64(t2 + 0x60) + 0x38) == 0) goto L_1DA3ABC;
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x10) = (t3 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x11) = (t4 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x12) = (t5 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x13) = (t6 & 1);
            L_1DA3A98:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA39D4;
            }
            L_1DA3AA0:
            return;
            L_1DA3ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA5100 Offset: 0x1DA5100
        private ModelPlayerFleetSettings ReadPlayerFleetSettingsItem(BinaryReader reader)
        {
            if ((*(0x3B09E58) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1DA5130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B09E58) = 1;
            L_1DA5130:
            if (reader == 0) goto L_1DA51DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            if (x0 == 0) goto L_1DA51DC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            MEM8(x0 + 0x10) = (t1 & 1);
            MEM8(x0 + 0x11) = (t2 & 1);
            MEM8(x0 + 0x12) = (t3 & 1);
            MEM8(x0 + 0x13) = (t4 & 1);
            return x0;
            L_1DA51DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA389C Offset: 0x1DA389C
        private void ReadUnitCaptureCooldownTimes(BinaryReader reader)
        {
            if ((*(0x3B09E59) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA38D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B09E59) = 1;
            L_1DA38D4:
            if (reader == 0) goto L_1DA3964;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3950;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<double>..ctor()));
            L_1DA3900:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DA3948;
            if (MEM64(t2 + 0x80) == 0) goto L_1DA3948;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x10) = 0;
            L_1DA3948:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA3900;
            }
            L_1DA3950:
            return;
            L_1DA3964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA35E4 Offset: 0x1DA35E4
        private void ReadAutoTurretModuleData(BinaryReader reader)
        {
            if ((*(0x3B09E5A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA361C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            *(0x3B09E5A) = 1;
            L_1DA361C:
            if (reader == 0) goto L_1DA36B0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA369C;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            L_1DA3648:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DA3694;
            if (MEM64(t2 + 0x80) == 0) goto L_1DA3694;
            local_8 = 0;
            System.Nullable<Int32Enum>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0xBC) = 0;
            L_1DA3694:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA3648;
            }
            L_1DA369C:
            return;
            L_1DA36B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA1474 Offset: 0x1DA1474
        private void ReadNamedFleets(BinaryReader reader)
        {
            if ((*(0x3B09E5B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA14AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            *(0x3B09E5B) = 1;
            L_1DA14AC:
            if (reader == 0) goto L_1DA1548;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA1534;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            L_1DA14D8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (t4 == 0) goto L_1DA152C;
            MEM64(t4 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x18), t3);
            L_1DA152C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA14D8;
            }
            L_1DA1534:
            return;
            L_1DA1548:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9F954 Offset: 0x1D9F954
        private void ReadUnitRadii(BinaryReader reader)
        {
            if ((*(0x3B09E5C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1D9F9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B09E5C) = 1;
            L_1D9F9A0:
            if (reader == 0) goto L_1D9FA5C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9FA40;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1D9F9D4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) goto L_1D9FA38;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x24));
            MEM64(t4 + 0xB8) = 0;
            L_1D9FA38:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1D9F9D4;
            }
            L_1D9FA40:
            return;
            L_1D9FA5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA333C Offset: 0x1DA333C
        private ModelSeedOptions ReadSeedOptions(BinaryReader reader)
        {
            if ((*(0x3B09E5D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1DA3368;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            *(0x3B09E5D) = 1;
            L_1DA3368:
            if (reader == 0) goto L_1DA35E0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1DA35CC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            if (x0 == 0) goto L_1DA35E0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x10) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x11) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x12) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x13) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x14) = (t6 & 1);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x15) = (t7 & 1);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x16) = (t8 & 1);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x17) = (t9 & 1);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t10 & 1);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t11 & 1);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x1A) = (t12 & 1);
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x1B) = (t13 & 1);
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x1D) = (t14 & 1);
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x1C) = (t15 & 1);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x1E) = (t16 & 1);
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x1F) = (t17 & 1);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x20) = (t18 & 1);
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x21) = (t19 & 1);
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x22) = (t20 & 1);
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x23) = (t21 & 1);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x25) = (t22 & 1);
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x24) = (t23 & 1);
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x26) = (t24 & 1);
            x20 = x0;
            goto L_1DA35D0;
            L_1DA35CC:
            x20 = 0;
            L_1DA35D0:
            return x20;
            L_1DA35E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA329C Offset: 0x1DA329C
        private IEnumerable<ModelMoon> ReadMoons(BinaryReader reader)
        {
            if ((*(0x3B09E5E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadMoons>d__50));
                goto L_1DA32D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadMoons>d__50));
            *(0x3B09E5E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadMoons>d__50));
            L_1DA32D8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA3338;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1DA3338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA2EB0 Offset: 0x1DA2EB0
        private ModelScenarioData ReadScenarioData(BinaryReader reader)
        {
            if ((*(0x3B09E5F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
                goto L_1DA2F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionTypeSpawnSetting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            *(0x3B09E5F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            L_1DA2F24:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA3298;
            Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData.ctor(x0);
            if (reader == 0) goto L_1DA3298;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            if ((t1 & 1) == 0) {
                x20 = x0;
                goto L_1DA2F74;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x10) = f0;
            x20 = x0;
            L_1DA2F74:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1DA3100;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            if (x0 == 0) goto L_1DA3298;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner.ctor(x0);
            MEM64(x20 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x0);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x20)) == 0) {
                x0 = t4;
                goto L_1DA3298;
            }
            MEM64(MEM64((x20 + 0x20)) + 0x10) = f0;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x20)) == 0) {
                x0 = t5;
                goto L_1DA3298;
            }
            MEM64(MEM64((x20 + 0x20)) + 0x18) = f0;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t6 < 1) goto L_1DA3100;
            x22 = (x20 + 0x20);
            x23 = t6;
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionTypeSpawnSetting));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.Add()));
            L_1DA302C:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1DA3298;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionTypeSpawnSetting.ctor(x0);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t9 & 1);
            if (MEM64(x22) == 0) {
                x0 = t9;
                goto L_1DA3298;
            }
            if (MEM64(MEM64(x22) + 0x20) == 0) {
                x0 = MEM64(MEM64(x22) + 0x20);
                goto L_1DA3298;
            }
            MEM32(MEM64(MEM64(x22) + 0x20) + 0x1C) = (MEM32(MEM64(MEM64(x22) + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22) + 0x20);
                goto L_1DA3298;
            }
            if (MEM64(MEM64(MEM64(x22) + 0x20) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22) + 0x20);
                x24 = x0;
                x9 = MEM64(x26);
                goto L_1DA30E4;
            }
            MEM32(MEM64(MEM64(x22) + 0x20) + 0x18) = (MEM64(MEM64(MEM64(x22) + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + MEM64(MEM64(MEM64(x22) + 0x20) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + MEM64(MEM64(MEM64(x22) + 0x20) + 0x18)) + 0x20), x0);
            goto L_1DA30F8;
            L_1DA30E4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x24);
            L_1DA30F8:
            if (MEM64(MEM64(MEM64(x22) + 0x20) + 0x18) != MEM32(MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA302C;
            }
            L_1DA3100:
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t10 & 1) == 0) goto L_1DA318C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            if (x0 == 0) goto L_1DA3298;
            Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData.ctor(x0);
            MEM64(x20 + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x0);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t11;
                goto L_1DA3298;
            }
            MEM32(MEM64((x20 + 0x28)) + 0x10) = t11;
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t12;
                goto L_1DA3298;
            }
            MEM64(MEM64((x20 + 0x28)) + 0x18) = t12;
            IL2CPP_WRITE_BARRIER((MEM64((x20 + 0x28)) + 0x18), t12);
            L_1DA318C:
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x30) = t13;
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x35) = (t14 & 1);
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x34) = (t15 & 1);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x36) = (t16 & 1);
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x38) = f0;
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x3C) = f0;
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x40) = (t19 & 1);
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x41) = (t20 & 1);
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x42) = (t21 & 1);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x43) = (t22 & 1);
            return x20;
            L_1DA3298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA2D7C Offset: 0x1DA2D7C
        private void ReadAllFactionTransactions(BinaryReader reader)
        {
            if ((*(0x3B09E60) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA2DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            *(0x3B09E60) = 1;
            L_1DA2DB4:
            if (reader == 0) goto L_1DA2EAC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA2E98;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            L_1DA2DE4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1DA2E8C;
            x22 = t2;
            x23 = t3;
            L_1DA2E14:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionTransaction(this, reader);
            if (x22 == 0) {
                x0 = t4;
                goto L_1DA2EAC;
            }
            if (MEM64(x22 + 0xF0) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1DA2EAC;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x1C) = (MEM32(MEM64(x22 + 0xF0) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xF0) + 0x10) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1DA2EAC;
            }
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1DA2E74;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x18) = (MEM64(MEM64(x22 + 0xF0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20), t4);
            goto L_1DA2E84;
            L_1DA2E74:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA2E84:
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA2E14;
            }
            L_1DA2E8C:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1DA2DE4;
            }
            L_1DA2E98:
            return;
            L_1DA2EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA5DC0 Offset: 0x1DA5DC0
        private ModelFactionTransaction ReadFactionTransaction(BinaryReader reader)
        {
            if ((*(0x3B09E61) & 1) != 0) {
                x1 = reader;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
                goto L_1DA5E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B09E61) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            L_1DA5E08:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA5F60;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction.ctor(x0);
            if (reader == 0) goto L_1DA5F60;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = t3;
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x20) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t4);
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            MEM64(x0 + 0x28) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t5);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x28) + 0x8) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x28) + 0xC) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64((x0 + 0x28) + 0x10) = f0;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x28) - 0x14) = t9;
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t10 >> 31) & 1) != 0) {
                x19 = x0;
                goto L_1DA5F44;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t10);
            x19 = x0;
            x8 = 0;
            goto L_1DA5F48;
            L_1DA5F44:
            x8 = 0;
            L_1DA5F48:
            MEM64(x19 + 0x40) = x8;
            return x19;
            L_1DA5F60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA2A08 Offset: 0x1DA2A08
        private ModelPlayer ReadGamePlayer(BinaryReader reader)
        {
            if ((*(0x3B09E62) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
                goto L_1DA2A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            *(0x3B09E62) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            L_1DA2A84:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA2D78;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer.ctor(x0);
            if (reader == 0) goto L_1DA2D78;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1DA2B40;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1DA2AC8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1DA2B38;
            if (MEM64(x21 + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1DA2D78;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1DA2D78;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1DA2B28;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DA2B38;
            L_1DA2B28:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA2B38:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA2AC8;
            }
            L_1DA2B40:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1DA2BDC;
            x22 = t3;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            L_1DA2B68:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerMessage(this, reader);
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t4;
                goto L_1DA2D78;
            }
            MEM32(MEM64(x21 + 0x18) + 0x1C) = (MEM32(MEM64(x21 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x18) + 0x10) == 0) {
                x0 = t4;
                goto L_1DA2D78;
            }
            if (MEM64(MEM64(x21 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x1 = t4;
                x23 = MEM64(x21 + 0x18);
                x9 = MEM64(x24);
                goto L_1DA2BC0;
            }
            MEM32(MEM64(x21 + 0x18) + 0x18) = (MEM64(MEM64(x21 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20), t4);
            goto L_1DA2BD4;
            L_1DA2BC0:
            System.Collections.Generic.List<object>.AddWithResize(x23, x1);
            L_1DA2BD4:
            if (MEM64(MEM64(x21 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA2B68;
            }
            L_1DA2BDC:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) goto L_1DA2CF4;
            x22 = t5;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            L_1DA2C0C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1DA2D78;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage.ctor(x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x20) = (t7 & 1);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x21) = (t8 & 1);
            t9 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerMessage(this, reader);
            MEM64(x0 + 0x10) = t9;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t9);
            if (MEM64(x21 + 0x20) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1DA2D78;
            }
            MEM32(MEM64(x21 + 0x20) + 0x1C) = (MEM32(MEM64(x21 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1DA2D78;
            }
            if (MEM64(MEM64(x21 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x20);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1DA2CD8;
            }
            MEM32(MEM64(x21 + 0x20) + 0x18) = (MEM64(MEM64(x21 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20), x0);
            goto L_1DA2CEC;
            L_1DA2CD8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1DA2CEC:
            if (MEM64(MEM64(x21 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA2C0C;
            }
            L_1DA2CF4:
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerWaypointIfSet(this, reader);
            MEM64(x21 + 0x30) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t10);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t12 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.missionsById, t11);
            MEM64(x21 + 0x28) = t12;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), t12);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerStats(this, reader, x21);
            return x21;
            L_1DA2D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA5FB4 Offset: 0x1DA5FB4
        private void ReadPlayerStats(BinaryReader reader, ModelPlayer player)
        {
            if ((*(0x3B09E63) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = player;
                x20 = player;
                x21 = this;
                goto L_1DA6008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            *(0x3B09E63) = 1;
            L_1DA6008:
            if (reader == 0) goto L_1DA615C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x0 = t1;
                goto L_1DA6104;
            }
            if (player == 0) {
                x0 = t1;
                goto L_1DA615C;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t1;
                goto L_1DA615C;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) != 0) {
                x22 = t1;
                goto L_1DA607C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelSector>));
            if (x0 == 0) goto L_1DA615C;
            System.Collections.Generic.List<object>.ctor(x0, 0x40);
            MEM64((MEM64(player + 0x40) + 0x10)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(player + 0x40) + 0x10), x0);
            x22 = t1;
            L_1DA607C:
            x23 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1DA6084:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DA60FC;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t2;
                goto L_1DA615C;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1DA615C;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1DA615C;
            }
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1DA60EC;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DA60FC;
            L_1DA60EC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA60FC:
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA6084;
            }
            L_1DA6104:
            if (player == 0) goto L_1DA615C;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x248))(reader, MEM64(MEM64(reader) + 0x250), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t3;
                goto L_1DA615C;
            }
            MEM64(MEM64(player + 0x40) + 0x18) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t4;
                goto L_1DA615C;
            }
            MEM32(MEM64(player + 0x40) + 0x20) = t4;
            return;
            L_1DA615C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA5F64 Offset: 0x1DA5F64
        private ModelPlayerWaypoint ReadPlayerWaypointIfSet(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DA5FB0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1DA5FA0;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPlayerWaypoint(this, reader); // tail call
            L_1DA5FA0:
            return 0;
            L_1DA5FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA6160 Offset: 0x1DA6160
        public ModelPlayerWaypoint ReadPlayerWaypoint(BinaryReader reader)
        {
            if ((*(0x3B09E64) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
                goto L_1DA619C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            *(0x3B09E64) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            L_1DA619C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA622C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint.ctor(x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x28) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t2);
            if (reader == 0) goto L_1DA622C;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x30) = (t3 & 1);
            return x0;
            L_1DA622C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA5A20 Offset: 0x1DA5A20
        public ModelPlayerMessage ReadPlayerMessage(BinaryReader reader)
        {
            if ((*(0x3B09E65) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
                goto L_1DA5A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            *(0x3B09E65) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            L_1DA5A5C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA5C64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage.ctor(x0);
            if (reader == 0) goto L_1DA5C64;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x20) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x21) = (t4 & 1);
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x28) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t5);
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            MEM64(x0 + 0x60) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t6);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x68) = f0;
            MEM64(x0 + 0x70) = f1;
            MEM32(x0 + 0x70) = f2;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadPerson(reader, this.peopleById);
            MEM64(x0 + 0x90) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), t7);
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x30) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t8);
            t9 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            MEM64(x0 + 0x78) = t9;
            IL2CPP_WRITE_BARRIER((x0 + 0x78), t9);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64((x0 + 0x78) + 0x8) = f0;
            MEM64((x0 + 0x78) + 0x10) = f1;
            MEM32((x0 + 0x78) + 0x10) = f2;
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t10 & 1) == 0) {
                x20 = x0;
                goto L_1DA5BB8;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = t11;
            x20 = x0;
            goto L_1DA5C50;
            L_1DA5BB8:
            MEM32(x20 + 0x38) = -1;
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x40) = t12;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t12);
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x48) = t13;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t13);
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x50) = t14;
            IL2CPP_WRITE_BARRIER((x20 + 0x50), t14);
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x58) = t15;
            IL2CPP_WRITE_BARRIER((x20 + 0x58), t15);
            L_1DA5C50:
            return x20;
            L_1DA5C64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA2968 Offset: 0x1DA2968
        private IEnumerable<ModelMission> ReadMissions(BinaryReader reader)
        {
            if ((*(0x3B09E66) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadMissions>d__59));
                goto L_1DA29A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadMissions>d__59));
            *(0x3B09E66) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadMissions>d__59));
            L_1DA29A4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA2A04;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1DA2A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA28C8 Offset: 0x1DA28C8
        private IEnumerable<ModelFleetSpawner> ReadFleetSpawners(BinaryReader reader)
        {
            if ((*(0x3B09E67) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadFleetSpawners>d__60));
                goto L_1DA2904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadFleetSpawners>d__60));
            *(0x3B09E67) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadFleetSpawners>d__60));
            L_1DA2904:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA2964;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1DA2964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA2690 Offset: 0x1DA2690
        private void ReadFactionMercenaryData(BinaryReader reader)
        {
            if ((*(0x3B09E68) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA2710;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting mercenary faction {0} to have FactionAI" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info for faction {0}" /* string literal */);
            *(0x3B09E68) = 1;
            L_1DA2710:
            if (reader == 0) goto L_1DA28C4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA28A4;
            x21 = t1;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x27 = &slot("loading mercenary info" /* string literal */);
            x28 = &slot(typeof(int));
            L_1DA2754:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t5 == 0) {
                x22 = t2;
                goto L_1DA2818;
            }
            if (t6 == 0) {
                x22 = t2;
                x23 = t3;
                goto L_1DA2824;
            }
            if (MEM64(t5 + 0xE0) == 0) {
                x22 = t2;
                goto L_1DA286C;
            }
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1DA28C4;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo.ctor(x0);
            MEM64(x0 + 0x18) = f0;
            MEM64(x0 + 0x10) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t6);
            MEM64(MEM64(t5 + 0xE0) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0xE0) + 0x50), x0);
            goto L_1DA2860;
            L_1DA2818:
            x0 = x22;
            x1 = MEM64(x27);
            goto L_1DA2858;
            L_1DA2824:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t7 = System.String.Format("loading mercenary info for faction {0}" /* string literal */, x0);
            x0 = x23;
            x1 = t7;
            L_1DA2858:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1DA2860:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA2754;
            }
            goto L_1DA28A4;
            L_1DA286C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t8 = System.String.Format("Expecting mercenary faction {0} to have FactionAI" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1DA2860;
            L_1DA28A4:
            return;
            L_1DA28C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA2550 Offset: 0x1DA2550
        private void ReadFactionAIExcludedUnits(BinaryReader reader)
        {
            if ((*(0x3B09E69) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA2588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B09E69) = 1;
            L_1DA2588:
            if (reader == 0) goto L_1DA268C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA2678;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1DA25B8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1DA266C;
            x22 = t2;
            x23 = t3;
            L_1DA25E8:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (x22 == 0) goto L_1DA2664;
            if (t4 == 0) goto L_1DA2664;
            if (MEM64(x22 + 0xE0) == 0) goto L_1DA2664;
            if (MEM64(MEM64(x22 + 0xE0) + 0x48) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1DA268C;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1DA268C;
            }
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1DA2654;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20), t4);
            goto L_1DA2664;
            L_1DA2654:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA2664:
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) != MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA25E8;
            }
            L_1DA266C:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1DA25B8;
            }
            L_1DA2678:
            return;
            L_1DA268C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA2468 Offset: 0x1DA2468
        private void ReadAllFactionAIsAndBountyBoards(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DA254C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA253C;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DA24A0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x22 = t2;
                goto L_1DA2500;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.FactionAIReader.Read(reader, t4, this.sectorsById);
            if (t2 == 0) {
                x0 = t5;
                goto L_1DA254C;
            }
            MEM64(t2 + 0xE0) = t5;
            IL2CPP_WRITE_BARRIER((t2 + 0xE0), t5);
            x22 = t2;
            L_1DA2500:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_1DA2534;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionBountyBoard(this, reader);
            if (x22 == 0) {
                x0 = t7;
                goto L_1DA254C;
            }
            MEM64(x22 + 0xE8) = t7;
            IL2CPP_WRITE_BARRIER((x22 + 0xE8), t7);
            L_1DA2534:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA24A0;
            }
            L_1DA253C:
            return;
            L_1DA254C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA6298 Offset: 0x1DA6298
        private ModelFactionBountyBoard ReadFactionBountyBoard(BinaryReader reader)
        {
            if ((*(0x3B09E6A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
                goto L_1DA62E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            *(0x3B09E6A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            L_1DA62E0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA63AC;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard.ctor(x0);
            if (reader == 0) goto L_1DA63AC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1DA6398;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            L_1DA6324:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionBountyBoardItem(this, reader);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t2;
                goto L_1DA63AC;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1DA63AC;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(x21 + 0x10);
                goto L_1DA637C;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DA6390;
            L_1DA637C:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1DA6390:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA6324;
            }
            L_1DA6398:
            return x21;
            L_1DA63AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA63B0 Offset: 0x1DA63B0
        private ModelFactionBountyBoardItem ReadFactionBountyBoardItem(BinaryReader reader)
        {
            if ((*(0x3B09E6B) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
                goto L_1DA63FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B09E6B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            L_1DA63FC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA6510;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadPerson(reader, this.peopleById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            if (reader == 0) goto L_1DA6510;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = t2;
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            MEM64(x0 + 0x28) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t4);
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadNullableVec3(reader);
            MEM64((x0 + 0x28) + 0x8) = t5;
            MEM64((x0 + 0x28) + 0x10) = x1;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (f0 >= 0) {
                x21 = x0;
                goto L_1DA64BC;
            }
            x21 = x0;
            x8 = 0;
            x9 = 0;
            goto L_1DA64D8;
            L_1DA64BC:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            x8 = 0;
            x9 = 0;
            L_1DA64D8:
            MEM64(x21 + 0x40) = x9;
            MEM64(x21 + 0x48) = x8;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            MEM64(x21 + 0x50) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t7);
            return x21;
            L_1DA6510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA2354 Offset: 0x1DA2354
        private void ReadJobs(BinaryReader reader)
        {
            if ((*(0x3B09E6C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA2388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            *(0x3B09E6C) = 1;
            L_1DA2388:
            if (reader == 0) goto L_1DA2464;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA2454;
            x21 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            L_1DA23B4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.JobReader.Read(reader, t2, this.sectorsById, this.factionsById, this.unitsById);
            if (t3 == 0) {
                x0 = t3;
                goto L_1DA2464;
            }
            if (MEM64(t3 + 0x30) == 0) goto L_1DA244C;
            if (MEM64(MEM64(t3 + 0x30) + 0xA8) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1DA2464;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) = (MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1DA2464;
            }
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                x9 = MEM64(x22);
                goto L_1DA243C;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) = (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20), t3);
            goto L_1DA244C;
            L_1DA243C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA244C:
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) != MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA23B4;
            }
            L_1DA2454:
            return;
            L_1DA2464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA2204 Offset: 0x1DA2204
        private void ReadFactionLeaders(BinaryReader reader)
        {
            if ((*(0x3B09E6D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA2258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction leaders" /* string literal */);
            *(0x3B09E6D) = 1;
            L_1DA2258:
            if (reader == 0) goto L_1DA2350;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA2338;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            x27 = &slot("loading faction leaders" /* string literal */);
            L_1DA2294:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t3);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DA230C;
            }
            if (t5 == 0) {
                x23 = t3;
                goto L_1DA2320;
            }
            MEM64(t4 + 0xD8) = t5;
            IL2CPP_WRITE_BARRIER((t4 + 0xD8), t5);
            goto L_1DA2330;
            L_1DA230C:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x27));
            goto L_1DA2330;
            L_1DA2320:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownPersonMessage(x23, MEM64(x27));
            L_1DA2330:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA2294;
            }
            L_1DA2338:
            return;
            L_1DA2350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA209C Offset: 0x1DA209C
        private void ReadNpcPilots(BinaryReader reader)
        {
            if ((*(0x3B09E6E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA20E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            *(0x3B09E6E) = 1;
            L_1DA20E0:
            if (reader == 0) goto L_1DA2200;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA21EC;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            L_1DA2114:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadNpcPilot(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DA2200;
            }
            if (MEM64(t2 + 0x20) == 0) {
                x22 = t2;
                goto L_1DA213C;
            }
            MEM64(MEM64(t2 + 0x20) + 0x78) = t2;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x20) + 0x78), t2);
            x22 = t2;
            L_1DA213C:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t3);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (MEM64((x22 + 0x10)) == 0) goto L_1DA21E4;
            if (MEM64(MEM64((x22 + 0x10)) + 0x78) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1DA2200;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1DA2200;
            }
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                x9 = MEM64(x25);
                goto L_1DA21D0;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) = (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20), x22);
            goto L_1DA21E4;
            L_1DA21D0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DA21E4:
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA2114;
            }
            L_1DA21EC:
            return;
            L_1DA2200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA6514 Offset: 0x1DA6514
        private ModelNpcPilot ReadNpcPilot(BinaryReader reader)
        {
            if ((*(0x3B09E6F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
                goto L_1DA655C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            *(0x3B09E6F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            L_1DA655C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA65FC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot.ctor(x0);
            if (reader == 0) goto L_1DA65FC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t1);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1DA65FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA1F74 Offset: 0x1DA1F74
        private void ReadDialogOwners(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DA1FF8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA1FE8;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DA1FAC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDialog(reader, this.dialogsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadPerson(reader, this.peopleById);
            if (t2 == 0) goto L_1DA1FE0;
            if (t3 == 0) goto L_1DA1FE0;
            MEM64(t2 + 0x30) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x30), t3);
            L_1DA1FE0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA1FAC;
            }
            L_1DA1FE8:
            return;
            L_1DA1FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA1E00 Offset: 0x1DA1E00
        private IEnumerable<ModelPerson> ReadPeople(BinaryReader reader, out ModelPerson playerPerson)
        {
            if ((*(0x3B09E70) & 1) != 0) {
                x19 = playerPerson;
                x2 = playerPerson;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
                goto L_1DA1E60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPerson>));
            *(0x3B09E70) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
            L_1DA1E60:
            local_c = 0;
            MEM64(playerPerson) = 0;
            IL2CPP_WRITE_BARRIER(playerPerson, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA1F70;
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            if (reader == 0) goto L_1DA1F70;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1DA1F54;
            }
            x22 = x0;
            x23 = t1;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            L_1DA1EC4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPerson(this, reader, (sp + 12));
            if (0 == 0) {
                x0 = t2;
                x24 = t2;
                goto L_1DA1EF0;
            }
            MEM64(playerPerson) = t2;
            IL2CPP_WRITE_BARRIER(playerPerson, t2);
            x24 = t2;
            L_1DA1EF0:
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) goto L_1DA1F70;
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x9 = MEM64(x25);
                goto L_1DA1F34;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x24);
            goto L_1DA1F4C;
            L_1DA1F34:
            System.Collections.Generic.List<object>.AddWithResize(x22, x24);
            L_1DA1F4C:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA1EC4;
            }
            L_1DA1F54:
            return x22;
            L_1DA1F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA6600 Offset: 0x1DA6600
        private ModelPerson ReadPerson(BinaryReader reader, out bool isPlayer)
        {
            if ((*(0x3B09E71) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = isPlayer;
                x20 = isPlayer;
                x22 = this;
                goto L_1DA667C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            IL2CPP_RUNTIME_CLASS_INIT("loading person id {0}" /* string literal */);
            *(0x3B09E71) = 1;
            L_1DA667C:
            if (reader == 0) goto L_1DA6A80;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            if (x0 == 0) goto L_1DA6A80;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPerson.ctor(x0);
            MEM32(x0 + 0x20) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x21 = x0;
                x23 = t1;
                x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
                x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                x8 = MEM64(reader);
                goto L_1DA6718;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            x21 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            goto L_1DA675C;
            L_1DA6718:
            t5 = INDIRECT_CALL(MEM64(x8 + 0x298))(reader, MEM64(x8 + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t5);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x38) = t6;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), t6);
            L_1DA675C:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x10) = t7;
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDialog(reader, this.dialogsById);
            MEM64(x21 + 0x48) = t8;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), t8);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x21 + 0x14) = (t9 & 1);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x21 + 0x15) = (t10 & 1);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t12 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t11);
            MEM64(x21 + 0x50) = t12;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t12);
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x21 + 0x50) + 0x8) = (t13 & 1);
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t15 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t14);
            if (((t14 >> 31) & 1) != 0) {
                x0 = t15;
                x22 = t15;
                goto L_1DA6894;
            }
            if (t15 != 0) {
                x0 = t15;
                x22 = t15;
                goto L_1DA6894;
            }
            local_c = x23;
            il2cpp_helper_0xB0EA88(typeof(int));
            t16 = System.String.Format("loading person id {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t14, t16);
            x22 = t15;
            goto L_1DA68F8;
            L_1DA6894:
            if (x22 == 0) goto L_1DA68F8;
            if (MEM64(x22 + 0x80) == 0) goto L_1DA6A80;
            if (MEM64(MEM64(x22 + 0x80) + 0xB0) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1DA6A80;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1DA6A80;
            }
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                x9 = methodof(System.Collections.Generic.List<ModelPerson>.Add());
                goto L_1DA6900;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20), x21);
            goto L_1DA6914;
            L_1DA68F8:
            x24 = 1;
            goto L_1DA6928;
            L_1DA6900:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1DA6914:
            MEM64(x21 + 0x68) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), x22);
            x24 = 0;
            L_1DA6928:
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((x24 & 1) != 0) goto L_1DA6964;
            if ((t17 & 1) == 0) goto L_1DA6964;
            if (x22 == 0) {
                x0 = t17;
                goto L_1DA6A80;
            }
            if (MEM64(x22 + 0x80) == 0) {
                x0 = MEM64(x22 + 0x80);
                goto L_1DA6A80;
            }
            MEM64(MEM64(x22 + 0x80) + 0xA8) = x21;
            IL2CPP_WRITE_BARRIER((MEM64(x22 + 0x80) + 0xA8), x21);
            MEM8(x21 + 0x70) = (t17 & 1);
            L_1DA6964:
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x5C) = t18;
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x60) = t19;
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x80) = f0;
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x84) = f0;
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x88) = f0;
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x8C) = t23;
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1E8))(reader, MEM64(MEM64(reader) + 0x1F0), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x90) = (sbyte)(t24);
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1E8))(reader, MEM64(MEM64(reader) + 0x1F0), x2, x3, x4, x5, x6, x7);
            MEM8(x21 + 0x94) = t25;
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(isPlayer) = (t26 & 1);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t27 & 1) == 0) goto L_1DA6A64;
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadNpcPilotSettings(reader);
            MEM64(x21 + 0x18) = t28;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), t28);
            L_1DA6A64:
            return x21;
            L_1DA6A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA6A84 Offset: 0x1DA6A84
        private static ModelNpcPilotSettings ReadNpcPilotSettings(BinaryReader reader)
        {
            if ((*(0x3B09E72) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
                goto L_1DA6AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            *(0x3B09E72) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            L_1DA6AB8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA6B44;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings.ctor(x0);
            if (reader == 0) goto L_1DA6B44;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1DA6B44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA134C Offset: 0x1DA134C
        private IEnumerable<ModelFleet> ReadFleets(BinaryReader reader)
        {
            if ((*(0x3B09E73) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA1398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleet>));
            *(0x3B09E73) = 1;
            L_1DA1398:
            if (reader == 0) goto L_1DA1470;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFleet>));
            if (x0 == 0) goto L_1DA1470;
            System.Collections.Generic.List<object>.ctor(x0);
            if (t1 < 1) {
                x22 = x0;
                goto L_1DA145C;
            }
            x21 = t1;
            x22 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            L_1DA13F0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFleet(this, reader);
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x0 = t2;
                goto L_1DA1470;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1DA1440;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), t2);
            goto L_1DA1454;
            L_1DA1440:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1DA1454:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA13F0;
            }
            L_1DA145C:
            return x22;
            L_1DA1470:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA6B48 Offset: 0x1DA6B48
        private ModelFleet ReadFleet(BinaryReader reader)
        {
            if ((*(0x3B09E74) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
                goto L_1DA6B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            *(0x3B09E74) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            L_1DA6B9C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA6D64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleet.ctor(x0);
            if (reader == 0) goto L_1DA6D64;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x70) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x80) = t3;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x20) = f0;
            MEM64(x0 + 0x28) = f1;
            MEM32(x0 + 0x28) = f2;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec4(reader);
            MEM64(x0 + 0x2C) = f0;
            MEM64(x0 + 0x34) = f1;
            MEM64(x0 + 0x34) = f2;
            MEM64(x0 + 0x3C) = f3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, t4);
            MEM64(x0 + 0x40) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t5);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t6);
            MEM64(x0 + 0x48) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x48), t7);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x48) + 0x40) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x20 = x0;
                goto L_1DA6CF4;
            }
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, this.sectorsById, this.unitsById, this.fleetsById);
            MEM64(x0 + 0x50) = t10;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), t10);
            x20 = x0;
            L_1DA6CF4:
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x58) = (t11 & 1);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x84) = t12;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) goto L_1DA6D50;
            t14 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFleetSettings(t13, reader);
            MEM64(x20 + 0x60) = t14;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t14);
            L_1DA6D50:
            return x20;
            L_1DA6D64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA1FFC Offset: 0x1DA1FFC
        private void ReadFleetOrders(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DA2098;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA2084;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DA2038:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DA2098;
            }
            local_0 = this.passengerGroupsById;
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadOrders(reader, MEM32(t2 + 0x10), this.factionsById, this.sectorsById, this.unitsById, this.fleetsById, this.patrolPathsById, this.peopleById);
            MEM64(t2 + 0x68) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x68), t3);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA2038;
            }
            L_1DA2084:
            return;
            L_1DA2098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA4F94 Offset: 0x1DA4F94
        private ModelFleetSettings ReadFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B09E75) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
                goto L_1DA4FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            *(0x3B09E75) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            L_1DA4FC8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA50FC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings.ctor(x0);
            if (reader == 0) goto L_1DA50FC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x20) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = (t2 & 0xff);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x11) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = f0;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = f0;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x10) = (t8 & 1);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x2C) = (t9 & 1);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x30) = f0;
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x34) = t11;
            return x0;
            L_1DA50FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0F24 Offset: 0x1DA0F24
        private void ReadHangars(BinaryReader reader)
        {
            if ((*(0x3B09E76) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x20 = this;
                x21 = reader;
                goto L_1DA0FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ValueTuple<int, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<int, int>>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData));
            IL2CPP_RUNTIME_CLASS_INIT("loading hangars. Unknown docked unit inside unit {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading hangars. Unknown hangar unit." /* string literal */);
            *(0x3B09E76) = 1;
            L_1DA0FEC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (reader == 0) goto L_1DA1308;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_4 = t1;
            if (t1 < 1) goto L_1DA12E8;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = 0;
            L_1DA102C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadHangerItems(t2, reader);
            t4 = System.Linq.Enumerable.ToList<ValueTuple<int, int>>(t3);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) {
                x22 = t2;
                goto L_1DA12C0;
            }
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                x23 = t5;
                goto L_1DA1308;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0xA0) != 0) {
                x0 = t5;
                x19 = reader;
                x22 = t2;
                x23 = t5;
                x24 = t4;
                goto L_1DA10C0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData));
            if (x0 == 0) {
                x23 = t5;
                goto L_1DA1308;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0xA0)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0xA0), x0);
            x22 = t2;
            x23 = t5;
            x24 = t4;
            L_1DA10C0:
            if (x24 == 0) goto L_1DA1308;
            t6 = System.Collections.Generic.List<ValueTuple<int, int>>.GetEnumerator(x24);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1DA10EC:
            t7 = System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1DA121C;
            }
            if (((x24 >> 31) & 1) != 0) {
                x0 = t7;
                goto L_1DA10EC;
            }
            t8 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t8 == 0) goto L_1DA11BC;
            if (MEM64(x23 + 0x80) == 0) {
                x0 = t8;
                goto L_1DA1238;
            }
            if (MEM64(MEM64(x23 + 0x80) + 0xA0) == 0) {
                x0 = t8;
                goto L_1DA1258;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem));
            if (x0 == 0) goto L_1DA1250;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem.ctor(x0);
            MEM64(x0 + 0x10) = t8;
            MEM32((x0 + 0x10) + 0x8) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t8);
            if (MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) == 0) goto L_1DA1240;
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) == 0) goto L_1DA1248;
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10);
                x25 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>.Add());
                goto L_1DA1200;
            }
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DA10EC;
            L_1DA11BC:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(typeof(int));
            t9 = System.String.Format("loading hangars. Unknown docked unit inside unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t9);
            goto L_1DA10EC;
            L_1DA1200:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            goto L_1DA10EC;
            L_1DA121C:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            goto L_1DA12D8;
            L_1DA1238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DA1308;
            L_1DA1240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DA1308;
            L_1DA1248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DA1308;
            L_1DA1250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DA1308;
            L_1DA1258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DA1308;
            L_1DA12C0:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, "loading hangars. Unknown hangar unit." /* string literal */);
            L_1DA12D8:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1DA102C;
            }
            L_1DA12E8:
            return;
            L_1DA1308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x24 = 0;
            goto L_1DA1320;
            L_1DA1320:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            if (x24 != 0) goto L_1DA1340;
            _Unwind_Resume(x23);
            L_1DA1340:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1DA715C Offset: 0x1DA715C
        private IEnumerable<ValueTuple<int, int>> ReadHangerItems(BinaryReader reader)
        {
            if ((*(0x3B09E77) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadHangerItems>d__79));
                goto L_1DA7190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadHangerItems>d__79));
            *(0x3B09E77) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadHangerItems>d__79));
            L_1DA7190:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA71DC;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x1C) = t1;
            MEM64(x0 + 0x28) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), reader);
            return x0;
            L_1DA71DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0E28 Offset: 0x1DA0E28
        private void ReadWormholes(BinaryReader reader)
        {
            if ((*(0x3B09E78) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA0E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data" /* string literal */);
            *(0x3B09E78) = 1;
            L_1DA0E6C:
            if (reader == 0) goto L_1DA0F20;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA0F0C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot("loading wormhole data" /* string literal */);
            L_1DA0EA0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadWormholeData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DA0EF4;
            }
            MEM64(t4 + 0xA0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xA0), t3);
            goto L_1DA0F04;
            L_1DA0EF4:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, MEM64(x25));
            L_1DA0F04:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA0EA0;
            }
            L_1DA0F0C:
            return;
            L_1DA0F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA7214 Offset: 0x1DA7214
        private ModelUnitWormholeData ReadWormholeData(BinaryReader reader, int unitId)
        {
            if ((*(0x3B09E79) & 1) != 0) {
                x1 = reader;
                x19 = unitId;
                x2 = unitId;
                x21 = this;
                x22 = reader;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
                goto L_1DA7298;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */);
            *(0x3B09E79) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            L_1DA7298:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DA743C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData.ctor(x0);
            if (reader == 0) goto L_1DA743C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                x25 = &slot(typeof(int));
                x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
                goto L_1DA7350;
            }
            local_c = unitId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading wormhole data for unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t1, t3);
            x20 = x0;
            x25 = &slot(typeof(int));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            L_1DA7350:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x18) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x20) = f0;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x20 + 0x28) = f0;
            MEM64(x20 + 0x30) = f1;
            MEM32(x20 + 0x30) = f2;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x20 + 0x34) = f0;
            MEM64(x20 + 0x3C) = f1;
            MEM32(x20 + 0x3C) = f2;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, t6);
            MEM64(x20 + 0x40) = t7;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t7);
            if (MEM8(x20 + 0x18) == 0) goto L_1DA7420;
            if (MEM64((x20 + 0x40)) != 0) goto L_1DA7420;
            local_8 = unitId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t8 = System.String.Format("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.MissingSectorMessage(t8);
            L_1DA7420:
            return x20;
            L_1DA743C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0CF8 Offset: 0x1DA0CF8
        private void ReadPassengerGroups(BinaryReader reader)
        {
            if ((*(0x3B09E7A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA0D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            *(0x3B09E7A) = 1;
            L_1DA0D3C:
            if (reader == 0) goto L_1DA0E24;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA0E10;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            L_1DA0D70:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadPassengerGroup(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DA0E24;
            }
            if (MEM64(t2 + 0x18) == 0) goto L_1DA0E08;
            if (MEM64(MEM64(t2 + 0x18) + 0x98) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1DA0E24;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) = (MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1DA0E24;
            }
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                x22 = t2;
                x9 = MEM64(x23);
                goto L_1DA0DDC;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) = (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20), t2);
            x22 = t2;
            goto L_1DA0DF0;
            L_1DA0DDC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DA0DF0:
            if (this.passengerGroupsById == 0) {
                x0 = this.passengerGroupsById;
                goto L_1DA0E24;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.passengerGroupsById, MEM32(x22 + 0x10), x22);
            L_1DA0E08:
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) != MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA0D70;
            }
            L_1DA0E10:
            return;
            L_1DA0E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA7440 Offset: 0x1DA7440
        private ModelPassengerGroup ReadPassengerGroup(BinaryReader reader)
        {
            if ((*(0x3B09E7B) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
                goto L_1DA748C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            *(0x3B09E7B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            L_1DA748C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA75D4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup.ctor(x0);
            if (reader == 0) goto L_1DA75D4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            MEM64(x0 + 0x18) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t5);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t3);
            MEM64(x0 + 0x20) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t6);
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t4);
            MEM64(x0 + 0x28) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t7);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x30) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x38) = f0;
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x40) = t10;
            return x0;
            L_1DA75D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0BFC Offset: 0x1DA0BFC
        private void ReadAllFactionIntel(BinaryReader reader)
        {
            if ((*(0x3B09E7C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA0C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel" /* string literal */);
            *(0x3B09E7C) = 1;
            L_1DA0C40:
            if (reader == 0) goto L_1DA0CF4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA0CE0;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading intel" /* string literal */);
            L_1DA0C74:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionIntel(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DA0CC8;
            }
            MEM64(t4 + 0xB8) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB8), t3);
            goto L_1DA0CD8;
            L_1DA0CC8:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1DA0CD8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA0C74;
            }
            L_1DA0CE0:
            return;
            L_1DA0CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA75D8 Offset: 0x1DA75D8
        private ModelFactionIntel ReadFactionIntel(BinaryReader reader, int factionId)
        {
            if ((*(0x3B09E7D) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
                goto L_1DA7680;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionShipIntel>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel for faction {0}" /* string literal */);
            *(0x3B09E7D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            L_1DA7680:
            local_20 = f0;
            local_28 = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA7B84;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel.ctor(x0);
            if (reader == 0) goto L_1DA7B84;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                x23 = t2;
                x27 = &slot(typeof(int));
                goto L_1DA77C8;
            }
            x22 = x0;
            x23 = t2;
            x24 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            x27 = &slot(typeof(int));
            L_1DA76FC:
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, x23);
            if (t3 == 0) goto L_1DA7760;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1DA7B84;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1DA7B84;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                x9 = MEM64(x26);
                goto L_1DA7798;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t3);
            goto L_1DA77A8;
            L_1DA7760:
            local_60 = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t4 = System.String.Format(local_b0, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(x23, t4);
            goto L_1DA77A8;
            L_1DA7798:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA77A8:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = t5;
                x24 = (x24 - 1);
                goto L_1DA76FC;
            }
            x23 = t5;
            L_1DA77C8:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x23 < 1) {
                x24 = t6;
                x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
                x28 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                goto L_1DA78C4;
            }
            x24 = t6;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1DA77F8:
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t7 == 0) goto L_1DA785C;
            if (MEM64(x22 + 0x18) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1DA7B84;
            }
            MEM32(MEM64(x22 + 0x18) + 0x1C) = (MEM32(MEM64(x22 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x18) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1DA7B84;
            }
            if (MEM64(MEM64(x22 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                x9 = MEM64(x25);
                goto L_1DA7894;
            }
            MEM32(MEM64(x22 + 0x18) + 0x18) = (MEM64(MEM64(x22 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20), t7);
            goto L_1DA78A4;
            L_1DA785C:
            local_60 = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t8 = System.String.Format(local_b0, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t8);
            goto L_1DA78A4;
            L_1DA7894:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA78A4:
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                x24 = t9;
                goto L_1DA77F8;
            }
            x24 = t9;
            L_1DA78C4:
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 < 1) {
                x23 = t10;
                goto L_1DA79B0;
            }
            x23 = t10;
            L_1DA78E4:
            t11 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x23);
            if (t11 == 0) goto L_1DA7948;
            if (MEM64(x22 + 0x20) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1DA7B84;
            }
            MEM32(MEM64(x22 + 0x20) + 0x1C) = (MEM32(MEM64(x22 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1DA7B84;
            }
            if (MEM64(MEM64(x22 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                x9 = MEM64(x25);
                goto L_1DA7980;
            }
            MEM32(MEM64(x22 + 0x20) + 0x18) = (MEM64(MEM64(x22 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20) = t11;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20), t11);
            goto L_1DA7990;
            L_1DA7948:
            local_60 = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t12 = System.String.Format(local_b0, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x23, t12);
            goto L_1DA7990;
            L_1DA7980:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA7990:
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x23 = t13;
                x24 = (x24 - 1);
                goto L_1DA78E4;
            }
            x23 = t13;
            x24 = (x24 - 1);
            L_1DA79B0:
            if (x23 < 1) goto L_1DA7B5C;
            x24 = ((sp + 0x20) | 8);
            L_1DA79C8:
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t15 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t19 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t14);
            if (t19 == 0) {
                x25 = t14;
                goto L_1DA7AEC;
            }
            MEM64(x24) = 0;
            MEM64(x24 + 0x8) = 0;
            MEM64(x24 + 0x10) = 0;
            local_20 = t19;
            IL2CPP_WRITE_BARRIER((sp + 0x20), t19);
            local_28 = t15;
            IL2CPP_WRITE_BARRIER(x24, t15);
            local_30 = f0;
            local_34 = 0;
            local_38 = f0;
            local_3c = t18;
            local_0 = t19;
            local_8 = t15;
            if (MEM64(x22 + 0x28) == 0) goto L_1DA7B84;
            local_40 = t19;
            local_48 = t15;
            MEM32(MEM64(x22 + 0x28) + 0x1C) = (MEM32(MEM64(x22 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x28) + 0x10) == 0) goto L_1DA7B84;
            if (MEM64(MEM64(x22 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x28) + 0x10) + 0x18)) {
                x10 = local_b0;
                x25 = MEM64(x22 + 0x28);
                goto L_1DA7B34;
            }
            MEM32(MEM64(x22 + 0x28) + 0x18) = (MEM64(MEM64(x22 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x28) + 0x10) + MEM64(MEM64(x22 + 0x28) + 0x18)) + 0x20) = t19;
            MEM64((MEM64(MEM64(x22 + 0x28) + 0x10) + MEM64(MEM64(x22 + 0x28) + 0x18)) + 0x28) = t15;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x28) + 0x10) + MEM64(MEM64(x22 + 0x28) + 0x18)) + 0x20), 0);
            goto L_1DA7B54;
            L_1DA7AEC:
            local_60 = factionId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t20 = System.String.Format("loading intel for faction {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x25, t20);
            goto L_1DA7B54;
            L_1DA7B34:
            local_60 = t19;
            local_68 = t15;
            System.Collections.Generic.List<ModelFactionShipIntel>.AddWithResize(x25, (sp + 0x60));
            L_1DA7B54:
            if (MEM64(MEM64(x22 + 0x28) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x28) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA79C8;
            }
            L_1DA7B5C:
            return x22;
            L_1DA7B84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0AC8 Offset: 0x1DA0AC8
        private void ReadAllUnitHealthDatas(BinaryReader reader)
        {
            if ((*(0x3B09E7E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA0B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading health data for unit {0}" /* string literal */);
            *(0x3B09E7E) = 1;
            L_1DA0B1C:
            if (reader == 0) goto L_1DA0BF8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA0BE0;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading health data for unit {0}" /* string literal */);
            L_1DA0B58:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DA0BA4;
            }
            MEM64(t4 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x88), t3);
            goto L_1DA0BD8;
            L_1DA0BA4:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DA0BD8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA0B58;
            }
            L_1DA0BE0:
            return;
            L_1DA0BF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA7B88 Offset: 0x1DA7B88
        private ModelUnitHealthData ReadUnitHealthData(BinaryReader reader)
        {
            if ((*(0x3B09E7F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
                goto L_1DA7BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B09E7F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            L_1DA7BCC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA7C68;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData.ctor(x0);
            if (reader == 0) goto L_1DA7C68;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x10) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (f0 < 0) {
                x20 = x0;
                goto L_1DA7C54;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            MEM64(x0 + 0x18) = 0;
            x20 = x0;
            L_1DA7C54:
            return x20;
            L_1DA7C68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0994 Offset: 0x1DA0994
        private void ReadActiveUnits(BinaryReader reader)
        {
            if ((*(0x3B09E80) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA09E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading active data for unit {0}" /* string literal */);
            *(0x3B09E80) = 1;
            L_1DA09E8:
            if (reader == 0) goto L_1DA0AC4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA0AAC;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading active data for unit {0}" /* string literal */);
            L_1DA0A24:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadActiveUnitData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DA0A70;
            }
            MEM64(t4 + 0xB0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB0), t3);
            goto L_1DA0AA4;
            L_1DA0A70:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DA0AA4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA0A24;
            }
            L_1DA0AAC:
            return;
            L_1DA0AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA7C6C Offset: 0x1DA7C6C
        private ModelUnitActiveData ReadActiveUnitData(BinaryReader reader)
        {
            if ((*(0x3B09E81) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
                goto L_1DA7CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            *(0x3B09E81) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            L_1DA7CA0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA7CF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            if (reader == 0) {
                x0 = t1;
                goto L_1DA7CF4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = f0;
            return x0;
            L_1DA7CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0858 Offset: 0x1DA0858
        private void ReadAllUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B09E82) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA08AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading component heatlh data for unit {0}" /* string literal */);
            *(0x3B09E82) = 1;
            L_1DA08AC:
            if (reader == 0) goto L_1DA0990;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA0978;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading component heatlh data for unit {0}" /* string literal */);
            L_1DA08E8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitComponentHealthData(t3, reader);
            if (t3 == 0) {
                x22 = t2;
                goto L_1DA093C;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x1 = t4;
                x22 = t2;
                goto L_1DA093C;
            }
            MEM64(MEM64(t3 + 0x80) + 0x98) = t4;
            IL2CPP_WRITE_BARRIER((MEM64(t3 + 0x80) + 0x98), t4);
            goto L_1DA0970;
            L_1DA093C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DA0970:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA08E8;
            }
            L_1DA0978:
            return;
            L_1DA0990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA7CF8 Offset: 0x1DA7CF8
        private ModelComponentUnitComponentHealthData ReadUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B09E83) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
                goto L_1DA7D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            *(0x3B09E83) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            L_1DA7D4C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA7E64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData.ctor(x0);
            if (reader == 0) goto L_1DA7E64;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1DA7E4C;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            L_1DA7D98:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DA7E64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DA7E64;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DA7E64;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1DA7E30;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DA7E44;
            L_1DA7E30:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DA7E44:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA7D98;
            }
            L_1DA7E4C:
            return x20;
            L_1DA7E64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0704 Offset: 0x1DA0704
        private void ReadAllShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B09E84) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA075C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading shield health data for unit {0}" /* string literal */);
            *(0x3B09E84) = 1;
            L_1DA075C:
            if (reader == 0) goto L_1DA0854;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA0838;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading shield health data for unit {0}" /* string literal */);
            L_1DA079C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadShieldHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1DA07FC;
            }
            if ((t4 == 0 ? x24 : t4) == 0) {
                x0 = t4;
                goto L_1DA0854;
            }
            if (MEM64((t4 == 0 ? x24 : t4) + 0x80) == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1DA07FC;
            }
            MEM64(MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90) = t3;
            IL2CPP_WRITE_BARRIER((MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90), t3);
            x24 = (t4 == 0 ? x24 : t4);
            goto L_1DA0830;
            L_1DA07FC:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DA0830:
            if (t4 != 0) {
                x21 = (x21 - 1);
                goto L_1DA079C;
            }
            L_1DA0838:
            return;
            L_1DA0854:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA7E68 Offset: 0x1DA7E68
        private ModelComponentUnitShieldHealthData ReadShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B09E85) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1DA7EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            *(0x3B09E85) = 1;
            L_1DA7EB4:
            if (reader == 0) goto L_1DA7FD4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            if (x0 == 0) goto L_1DA7FD4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData.ctor(x0);
            if (cond_EQ) {
                x20 = x0;
                goto L_1DA7FBC;
            }
            x20 = x0;
            x22 = (t1 & 0xff);
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            L_1DA7F08:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DA7FD4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = (t2 & 0xff);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DA7FD4;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DA7FD4;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x21 = x0;
                x9 = MEM64(x24);
                goto L_1DA7FA0;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DA7FB4;
            L_1DA7FA0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1DA7FB4:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA7F08;
            }
            L_1DA7FBC:
            return x20;
            L_1DA7FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA05A8 Offset: 0x1DA05A8
        private void ReadComponentUnitCargo(BinaryReader reader)
        {
            if ((*(0x3B09E86) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA0600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cargo data for unit {0}" /* string literal */);
            *(0x3B09E86) = 1;
            L_1DA0600:
            if (reader == 0) goto L_1DA0700;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA06E4;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading cargo data for unit {0}" /* string literal */);
            L_1DA0640:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x0 = t3;
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1DA06A0;
            }
            if ((t3 == 0 ? x24 : t3) == 0) {
                x0 = t3;
                goto L_1DA0700;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadComponentUnitCargoData(t3, reader);
            if (MEM64((t3 == 0 ? x24 : t3) + 0x80) == 0) {
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1DA06A8;
            }
            MEM64(MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88) = t4;
            IL2CPP_WRITE_BARRIER((MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88), t4);
            x24 = (t3 == 0 ? x24 : t3);
            goto L_1DA06DC;
            L_1DA06A0:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadComponentUnitCargoData(x0, reader);
            L_1DA06A8:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DA06DC:
            if (t3 != 0) {
                x21 = (x21 - 1);
                goto L_1DA0640;
            }
            L_1DA06E4:
            return;
            L_1DA0700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA7FD8 Offset: 0x1DA7FD8
        private ModelComponentUnitCargoData ReadComponentUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B09E87) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
                goto L_1DA801C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            *(0x3B09E87) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            L_1DA801C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA80E8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1DA80E8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1DA80D4;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            L_1DA8060:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.ComponentUnitCargoDataItemReader.Read(reader);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t2;
                goto L_1DA80E8;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1DA80E8;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x22 = MEM64(x20 + 0x10);
                x9 = MEM64(x23);
                goto L_1DA80B8;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DA80CC;
            L_1DA80B8:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1DA80CC:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA8060;
            }
            L_1DA80D4:
            return x20;
            L_1DA80E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0430 Offset: 0x1DA0430
        private void ReadUnitEngineThrottles(BinaryReader reader)
        {
            if ((*(0x3B09E88) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA0498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading engine throttle data for unit {0}" /* string literal */);
            *(0x3B09E88) = 1;
            L_1DA0498:
            if (reader == 0) goto L_1DA05A4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA0584;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading engine throttle data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DA04DC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DA0548;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1DA0548;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x80) = 0;
            goto L_1DA057C;
            L_1DA0548:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DA057C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA04DC;
            }
            L_1DA0584:
            return;
            L_1DA05A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA0248 Offset: 0x1DA0248
        private void ReadPoweredDownComponents(BinaryReader reader)
        {
            if ((*(0x3B09E89) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA02B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading powered-down component data for unit {0}" /* string literal */);
            *(0x3B09E89) = 1;
            L_1DA02B0:
            if (reader == 0) goto L_1DA042C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA040C;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading powered-down component data for unit {0}" /* string literal */);
            L_1DA02F8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1DA0400;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1DA0348:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1DA03B0;
            if (MEM64(x24 + 0x80) == 0) goto L_1DA03B0;
            if (MEM64(MEM64(x24 + 0x80) + 0x70) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1DA042C;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1DA042C;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                x9 = local_b0;
                goto L_1DA03E8;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18)) + 0x20) = t5;
            goto L_1DA03F8;
            L_1DA03B0:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1DA03F8;
            L_1DA03E8:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1DA03F8:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA0348;
            }
            L_1DA0400:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1DA02F8;
            }
            L_1DA040C:
            return;
            L_1DA042C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA36B4 Offset: 0x1DA36B4
        private void ReadAutoFireComponents(BinaryReader reader)
        {
            if ((*(0x3B09E8A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA371C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading auto-fire component data for unit {0}" /* string literal */);
            *(0x3B09E8A) = 1;
            L_1DA371C:
            if (reader == 0) goto L_1DA3898;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA3878;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading auto-fire component data for unit {0}" /* string literal */);
            L_1DA3764:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1DA386C;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1DA37B4:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1DA381C;
            if (MEM64(x24 + 0x80) == 0) goto L_1DA381C;
            if (MEM64(MEM64(x24 + 0x80) + 0x78) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1DA3898;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1DA3898;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                x9 = local_b0;
                goto L_1DA3854;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18)) + 0x20) = t5;
            goto L_1DA3864;
            L_1DA381C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1DA3864;
            L_1DA3854:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1DA3864:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA37B4;
            }
            L_1DA386C:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1DA3764;
            }
            L_1DA3878:
            return;
            L_1DA3898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA011C Offset: 0x1DA011C
        private void ReadCloakedUnits(BinaryReader reader)
        {
            if ((*(0x3B09E8B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA0170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cloak state data for unit {0}" /* string literal */);
            *(0x3B09E8B) = 1;
            L_1DA0170:
            if (reader == 0) goto L_1DA0244;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA022C;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading cloak state data for unit {0}" /* string literal */);
            x26 = 1;
            L_1DA01B0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x22 = t2;
                goto L_1DA01F0;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x22 = t2;
                goto L_1DA01F0;
            }
            MEM8(MEM64(t3 + 0x80) + 0x68) = x26;
            goto L_1DA0224;
            L_1DA01F0:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t4 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t4);
            L_1DA0224:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA01B0;
            }
            L_1DA022C:
            return;
            L_1DA0244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9FFA4 Offset: 0x1D9FFA4
        private void ReadUnitCapacitorCharges(BinaryReader reader)
        {
            if ((*(0x3B09E8C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DA000C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading capacitor charge data for unit {0}" /* string literal */);
            *(0x3B09E8C) = 1;
            L_1DA000C:
            if (reader == 0) goto L_1DA0118;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA00F8;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading capacitor charge data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DA0050:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DA00BC;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1DA00BC;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x60) = 0;
            goto L_1DA00F0;
            L_1DA00BC:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DA00F0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DA0050;
            }
            L_1DA00F8:
            return;
            L_1DA0118:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9FDA4 Offset: 0x1D9FDA4
        private void ReadModdedComponents(BinaryReader reader)
        {
            if ((*(0x3B09E8D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1D9FE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            *(0x3B09E8D) = 1;
            L_1D9FE08:
            if (reader == 0) goto L_1D9FFA0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9FF84;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            L_1D9FE44:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1D9FF7C;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1D9FFA0;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0x58) != 0) {
                x0 = t5;
                x22 = t3;
                x23 = t4;
                x8 = MEM64(t5 + 0x80);
                goto L_1D9FEF4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            if (x0 == 0) goto L_1D9FFA0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0x58)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0x58), x0);
            if (MEM64(t5 + 0x80) == 0) goto L_1D9FFA0;
            x22 = t3;
            x23 = t4;
            x8 = MEM64(t5 + 0x80);
            L_1D9FEF4:
            if (MEM64(x8 + 0x58) == 0) goto L_1D9FFA0;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1D9FFA0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem.ctor(x0);
            MEM32(x0 + 0x10) = x22;
            MEM32(x0 + 0x14) = x23;
            if (MEM64(MEM64(x8 + 0x58) + 0x10) == 0) goto L_1D9FFA0;
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) == 0) goto L_1D9FFA0;
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(x8 + 0x58) + 0x10);
                x25 = x0;
                x9 = MEM64(x28);
                goto L_1D9FF64;
            }
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1D9FF7C;
            L_1D9FF64:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1D9FF7C:
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1D9FE44;
            }
            L_1D9FF84:
            return;
            L_1D9FFA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9FB64 Offset: 0x1D9FB64
        private void ReadAllComponentUnits(BinaryReader reader)
        {
            if ((*(0x3B09E8E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1D9FB98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B09E8E) = 1;
            L_1D9FB98:
            if (reader == 0) goto L_1D9FC28;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9FC18;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1D9FBC4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadComponentUnitData(this, reader);
            if (t3 == 0) {
                x0 = t4;
                goto L_1D9FC28;
            }
            MEM64(t3 + 0x80) = t4;
            IL2CPP_WRITE_BARRIER((t3 + 0x80), t4);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1D9FBC4;
            }
            L_1D9FC18:
            return;
            L_1D9FC28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA80EC Offset: 0x1DA80EC
        private ModelComponentUnitData ReadComponentUnitData(BinaryReader reader)
        {
            if ((*(0x3B09E8F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
                goto L_1DA8120;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            *(0x3B09E8F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            L_1DA8120:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA81C8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData.ctor(x0);
            if (reader == 0) goto L_1DA81C8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0xB8) = t1;
            if (t1 != 1) {
                x20 = x0;
                goto L_1DA8180;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            x20 = x0;
            L_1DA8180:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1DA81AC;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadComponentUnitFactoryData(t3, reader);
            MEM64(x20 + 0x48) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t4);
            L_1DA81AC:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadComponentBayUpgradeData(x0, reader, x20);
            return x20;
            L_1DA81C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA833C Offset: 0x1DA833C
        private void ReadComponentBayUpgradeData(BinaryReader reader, ModelComponentUnitData componentUnitData)
        {
            if ((*(0x3B09E90) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = componentUnitData;
                x2 = componentUnitData;
                x20 = reader;
                goto L_1DA83A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade));
            *(0x3B09E90) = 1;
            L_1DA83A4:
            if (reader == 0) goto L_1DA854C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DA852C;
            x21 = t1;
            x22 = (componentUnitData + 0xc8);
            L_1DA83D4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (componentUnitData == 0) {
                x0 = t6;
                goto L_1DA854C;
            }
            if (MEM64(x22) != 0) {
                f8 = f0;
                x23 = t2;
                x24 = t3;
                x25 = t5;
                x26 = MEM64(x22);
                x27 = t6;
                goto L_1DA8498;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
            if (x0 == 0) goto L_1DA854C;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            MEM64(x22) = x0;
            IL2CPP_WRITE_BARRIER(x22, x0);
            f8 = f0;
            x23 = t2;
            x24 = t3;
            x25 = t5;
            x26 = MEM64(x22);
            x27 = t6;
            L_1DA8498:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade));
            if (x0 == 0) goto L_1DA854C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade.ctor(x0);
            MEM32(x0 + 0x10) = x23;
            MEM32(x0 + 0x14) = x24;
            MEM32(x0 + 0x18) = f8;
            MEM32(x0 + 0x1C) = x27;
            MEM32(x0 + 0x20) = x25;
            if (x26 == 0) goto L_1DA854C;
            MEM32(x26 + 0x1C) = (MEM32(x26 + 0x1C) + 1);
            if (MEM64(x26 + 0x10) == 0) goto L_1DA854C;
            if (MEM64(x26 + 0x18) >= MEM32(MEM64(x26 + 0x10) + 0x18)) {
                x28 = x0;
                x9 = local_b0;
                goto L_1DA850C;
            }
            MEM32(x26 + 0x18) = (MEM64(x26 + 0x18) + 1);
            MEM64((MEM64(x26 + 0x10) + MEM64(x26 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x26 + 0x10) + MEM64(x26 + 0x18)) + 0x20), x0);
            goto L_1DA8524;
            L_1DA850C:
            System.Collections.Generic.List<object>.AddWithResize(x26, x28);
            L_1DA8524:
            if (MEM64(x26 + 0x18) != MEM32(MEM64(x26 + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA83D4;
            }
            L_1DA852C:
            return;
            L_1DA854C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA81CC Offset: 0x1DA81CC
        private ModelComponentUnitFactoryData ReadComponentUnitFactoryData(BinaryReader reader)
        {
            if ((*(0x3B09E91) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
                goto L_1DA8220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            *(0x3B09E91) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            L_1DA8220:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA8338;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData.ctor(x0);
            if (reader == 0) goto L_1DA8338;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1DA8320;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            L_1DA826C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DA8338;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DA8338;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DA8338;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1DA8304;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DA8318;
            L_1DA8304:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DA8318:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA826C;
            }
            L_1DA8320:
            return x20;
            L_1DA8338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9FA60 Offset: 0x1D9FA60
        private void ReadNamedUnits(BinaryReader reader)
        {
            if ((*(0x3B09E92) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1D9FA98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B09E92) = 1;
            L_1D9FA98:
            if (reader == 0) goto L_1D9FB60;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9FB4C;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1D9FAC4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1D9FB44;
            MEM64(t5 + 0x70) = t3;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), t3);
            MEM64(t5 + 0x78) = t4;
            IL2CPP_WRITE_BARRIER((t5 + 0x78), t4);
            L_1D9FB44:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1D9FAC4;
            }
            L_1D9FB4C:
            return;
            L_1D9FB60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9EE50 Offset: 0x1D9EE50
        private void PrintStatus(string message, BinaryReader reader)
        {
            if ((*(0x3B09E93) & 1) != 0) {
                x0 = this;
                x1 = message;
                x19 = message;
                x2 = reader;
                x20 = reader;
                goto L_1D9EE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Console));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(long));
            IL2CPP_RUNTIME_CLASS_INIT("{0} - {1} bytes read" /* string literal */);
            *(0x3B09E93) = 1;
            L_1D9EE9C:
            if (reader == 0) goto L_1D9EF3C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x188))(reader, MEM64(MEM64(reader) + 0x190), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D9EF3C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1F8))(t1, MEM64(MEM64(t1) + 0x200), x2, x3, x4, x5, x6, x7);
            local_8 = (t2 - 1);
            il2cpp_helper_0xB0EA88(typeof(long));
            t3 = System.String.Format("{0} - {1} bytes read" /* string literal */, message, x0);
            if (MEM32(typeof(System.Console) + 0xE0) != 0) {
                x19 = t3;
                goto L_1D9EF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Console));
            x19 = t3;
            L_1D9EF20:
            System.Console.WriteLine(x19);
            return;
            L_1D9EF3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9F860 Offset: 0x1D9F860
        private void ReadUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B09E94) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1D9F898;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B09E94) = 1;
            L_1D9F898:
            if (reader == 0) goto L_1D9F950;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9F940;
            if (savedGame == 0) {
                x0 = t1;
                goto L_1D9F950;
            }
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1D9F8C8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnit(this, reader, MEM64(savedGame + 0x28), MEM64(savedGame + 0x30), x4);
            if (MEM64(savedGame + 0x40) == 0) {
                x0 = t2;
                goto L_1D9F950;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x1C) = (MEM32(MEM64(savedGame + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x40) + 0x10) == 0) {
                x0 = t2;
                goto L_1D9F950;
            }
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(savedGame + 0x40);
                goto L_1D9F924;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x18) = (MEM64(MEM64(savedGame + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20), t2);
            goto L_1D9F938;
            L_1D9F924:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1D9F938:
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1D9F8C8;
            }
            L_1D9F940:
            return;
            L_1D9F950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA8550 Offset: 0x1DA8550
        private ModelUnit ReadUnit(BinaryReader reader, IEnumerable<ModelSector> sectors, IEnumerable<ModelFaction> factions, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B09E95) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = sectors;
                x20 = this;
                x21 = 0x3b09000;
                x22 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass109_0));
                x24 = sectors;
                x3 = factions;
                x4 = units;
                goto L_1DA8640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelSector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass109_0.<ReadUnit>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass109_0.<ReadUnit>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass109_0));
            IL2CPP_RUNTIME_CLASS_INIT("loading unit {0}" /* string literal */);
            *(0x3B09E95) = 1;
            x21 = 0x3b09000;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass109_0));
            L_1DA8640:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DA8A0C;
            System.Object.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
            if (x0 == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
                goto L_1DA8A0C;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnit.ctor(x0);
            if (reader == 0) {
                x21 = x0;
                goto L_1DA8A0C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x21 = x0;
                x23 = x0;
                x25 = t3;
                x26 = typevar(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass);
                x27 = &slot(typeof(System.Enum));
                x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
                goto L_1DA86FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = x0;
            x23 = x0;
            x25 = t3;
            x26 = typevar(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass);
            x27 = &slot(typeof(System.Enum));
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            L_1DA86FC:
            t4 = System.Type.GetTypeFromHandle(x26);
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = t4;
                x27 = x0;
                goto L_1DA8738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = t4;
            x27 = x0;
            L_1DA8738:
            t5 = System.Enum.IsDefined(x26, x27);
            if ((t5 & 1) == 0) goto L_1DA8A10;
            MEM32(x21 + 0x18) = x25;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x23 + 0x10) = t6;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelSector, bool>));
            if (x0 == 0) goto L_1DA8A0C;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass109_0.<ReadUnit>b__0()));
            t7 = System.Linq.Enumerable.FirstOrDefault<object>(sectors, x0);
            MEM64(x21 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t7);
            if (((MEM32(x23 + 0x10) >> 31) & 1) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1DA8824;
            }
            if (MEM64((x21 + 0x20)) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1DA8824;
            }
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("loading unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(MEM32(x23 + 0x10), t8);
            x26 = &slot("loading unit {0}" /* string literal */);
            x27 = &slot(typeof(int));
            x28 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1DA8824:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x21 + 0x28) = f0;
            MEM64(x21 + 0x30) = f1;
            MEM32(x21 + 0x30) = f2;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x21 + 0x34) = f0;
            MEM64(x21 + 0x3C) = f1;
            MEM32(x21 + 0x3C) = f2;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x23 + 0x14) = t9;
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1DA8A0C;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<>c__DisplayClass109_0.<ReadUnit>b__1()));
            t10 = System.Linq.Enumerable.FirstOrDefault<object>(factions, x0);
            MEM64(x21 + 0x40) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), t10);
            if (((MEM32(x23 + 0x14) >> 31) & 1) != 0) goto L_1DA88F8;
            if (MEM64((x21 + 0x40)) != 0) goto L_1DA88F8;
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t11 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(MEM32(x23 + 0x14), t11);
            L_1DA88F8:
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t12 & 1) == 0) goto L_1DA8924;
            t13 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitCargoData(t12, reader);
            MEM64(x21 + 0x48) = t13;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), t13);
            L_1DA8924:
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t14 & 1) == 0) goto L_1DA8950;
            t15 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitDebrisData(t14, reader);
            MEM64(x21 + 0x50) = t15;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t15);
            L_1DA8950:
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t16 & 1) == 0) goto L_1DA897C;
            t17 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitAsteroidData(t16, reader);
            MEM64(x21 + 0x68) = t17;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), t17);
            L_1DA897C:
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t18 & 1) == 0) goto L_1DA89A8;
            t19 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadShipTrader(t18, reader);
            MEM64(x21 + 0x58) = t19;
            IL2CPP_WRITE_BARRIER((x21 + 0x58), t19);
            L_1DA89A8:
            t20 = Pixelfactor.IP.SavedGames.V2.Model.Helpers.UnitHelper.IsProjectile(MEM32(x21 + 0x18));
            if ((t20 & 1) == 0) goto L_1DA89E8;
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t21 & 1) == 0) goto L_1DA89E8;
            t22 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnitProjectileData(this, reader);
            MEM64(x21 + 0x60) = t22;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t22);
            L_1DA89E8:
            return x21;
            L_1DA8A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DA8A10:
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unrecognised unit class {0}" /* string literal */);
            t23 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t23);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadUnit()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1DA8E08 Offset: 0x1DA8E08
        private ModelUnitProjectileData ReadUnitProjectileData(BinaryReader reader)
        {
            if ((*(0x3B09E96) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
                goto L_1DA8E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            *(0x3B09E96) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            L_1DA8E44:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA8EF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (reader == 0) goto L_1DA8EF4;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = f0;
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDamageType(reader);
            MEM64(x0 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t5);
            return x0;
            L_1DA8EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA8C98 Offset: 0x1DA8C98
        private ModelUnitShipTraderData ReadShipTrader(BinaryReader reader)
        {
            if ((*(0x3B09E97) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
                goto L_1DA8CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            *(0x3B09E97) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            L_1DA8CEC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA8E04;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData.ctor(x0);
            if (reader == 0) goto L_1DA8E04;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1DA8DEC;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            L_1DA8D38:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DA8E04;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t3;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DA8E04;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DA8E04;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1DA8DD0;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DA8DE4;
            L_1DA8DD0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DA8DE4:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA8D38;
            }
            L_1DA8DEC:
            return x20;
            L_1DA8E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA8C1C Offset: 0x1DA8C1C
        private ModelUnitAsteroidData ReadUnitAsteroidData(BinaryReader reader)
        {
            if ((*(0x3B09E98) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
                goto L_1DA8C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            *(0x3B09E98) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            L_1DA8C50:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA8C94;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData.ctor(x0);
            if (reader == 0) goto L_1DA8C94;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            return x0;
            L_1DA8C94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA8B58 Offset: 0x1DA8B58
        private ModelUnitDebrisData ReadUnitDebrisData(BinaryReader reader)
        {
            if ((*(0x3B09E99) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
                goto L_1DA8B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            *(0x3B09E99) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            L_1DA8B8C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA8C18;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData.ctor(x0);
            if (reader == 0) goto L_1DA8C18;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x14) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t4;
            return x0;
            L_1DA8C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA8A94 Offset: 0x1DA8A94
        private ModelUnitCargoData ReadUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B09E9A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
                goto L_1DA8AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            *(0x3B09E9A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            L_1DA8AC8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA8B54;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1DA8B54;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            return x0;
            L_1DA8B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9EFE0 Offset: 0x1D9EFE0
        private IEnumerable<ModelFaction> ReadFactions(BinaryReader reader)
        {
            if ((*(0x3B09E9B) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadFactions>d__115));
                goto L_1D9F01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadFactions>d__115));
            *(0x3B09E9B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadFactions>d__115));
            L_1D9F01C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D9F07C;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1D9F07C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9F080 Offset: 0x1D9F080
        private void ReadAllFactionAvatarProfileIds(BinaryReader reader)
        {
            local_8 = this;
            if ((*(0x3B09E9C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1D9F0DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<byte>));
            *(0x3B09E9C) = 1;
            L_1D9F0DC:
            if (reader == 0) goto L_1D9F220;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9F200;
            x21 = t1;
            x26 = 0;
            x27 = &slot(typeof(System.Collections.Generic.List<byte>));
            x28 = &slot(methodof(System.Collections.Generic.List<byte>..ctor()));
            L_1D9F11C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (t1 == 1) goto L_1D9F1F4;
            x20 = (t3 & 0xff);
            x22 = t2;
            x23 = (t2 + 0x100);
            L_1D9F14C:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1D9F1EC;
            if (MEM64(x23) != 0) {
                x0 = MEM64(x23);
                x24 = t4;
                goto L_1D9F19C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1D9F220;
            System.Collections.Generic.List<byte>.ctor(x0);
            MEM64(x23) = x0;
            IL2CPP_WRITE_BARRIER(x23, x0);
            if (MEM64(x23) == 0) {
                x0 = MEM64(x23);
                goto L_1D9F220;
            }
            x0 = MEM64(x23);
            x24 = t4;
            L_1D9F19C:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1D9F220;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = local_b0;
                goto L_1D9F1D8;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM8((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x24;
            goto L_1D9F1EC;
            L_1D9F1D8:
            System.Collections.Generic.List<byte>.AddWithResize(x0, x24);
            L_1D9F1EC:
            if (MEM64(x0 + 0x18) != MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x20 = (x20 - 1);
                goto L_1D9F14C;
            }
            L_1D9F1F4:
            if ((x26 + 1) != x21) {
                x26 = (x26 + 1);
                goto L_1D9F11C;
            }
            L_1D9F200:
            return;
            L_1D9F220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9EF40 Offset: 0x1D9EF40
        private IEnumerable<ModelSector> ReadSectors(BinaryReader reader)
        {
            if ((*(0x3B09E9D) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadSectors>d__117));
                goto L_1D9EF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadSectors>d__117));
            *(0x3B09E9D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadSectors>d__117));
            L_1D9EF7C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D9EFDC;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1D9EFDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9F224 Offset: 0x1D9F224
        private IEnumerable<ModelSectorPatrolPath> ReadPatrolPaths(BinaryReader reader)
        {
            if ((*(0x3B09E9E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadPatrolPaths>d__118));
                goto L_1D9F260;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadPatrolPaths>d__118));
            *(0x3B09E9E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.<ReadPatrolPaths>d__118));
            L_1D9F260:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D9F2C0;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1D9F2C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9F2C4 Offset: 0x1D9F2C4
        private void ReadAllFactionRelations(BinaryReader reader)
        {
            if ((*(0x3B09E9F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1D9F308;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relations" /* string literal */);
            *(0x3B09E9F) = 1;
            L_1D9F308:
            if (reader == 0) goto L_1D9F3BC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9F3A8;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading faction relations" /* string literal */);
            L_1D9F33C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionRelationData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1D9F390;
            }
            MEM64(t4 + 0xC0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xC0), t3);
            goto L_1D9F3A0;
            L_1D9F390:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1D9F3A0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1D9F33C;
            }
            L_1D9F3A8:
            return;
            L_1D9F3BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9F3C0 Offset: 0x1D9F3C0
        private void ReadAllFactionRecentDamageReceived(BinaryReader reader)
        {
            if ((*(0x3B09EA0) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1D9F410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem));
            *(0x3B09EA0) = 1;
            L_1D9F410:
            if (reader == 0) goto L_1D9F574;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_c = t1;
            if (t1 < 1) goto L_1D9F554;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            x28 = 0;
            L_1D9F448:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1D9F544;
            x22 = t2;
            x23 = t3;
            L_1D9F478:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1D9F53C;
            if (t4 == 0) goto L_1D9F53C;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1D9F574;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem.ctor(x0);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            MEM32((x0 + 0x10) + 0x8) = f0;
            if (MEM64(x22 + 0xC8) == 0) goto L_1D9F574;
            MEM32(MEM64(x22 + 0xC8) + 0x1C) = (MEM32(MEM64(x22 + 0xC8) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xC8) + 0x10) == 0) goto L_1D9F574;
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x24 = MEM64(x22 + 0xC8);
                x25 = x0;
                x9 = MEM64(x21);
                goto L_1D9F524;
            }
            MEM32(MEM64(x22 + 0xC8) + 0x18) = (MEM64(MEM64(x22 + 0xC8) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20), x0);
            goto L_1D9F53C;
            L_1D9F524:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1D9F53C:
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1D9F478;
            }
            L_1D9F544:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1D9F448;
            }
            L_1D9F554:
            return;
            L_1D9F574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA8F94 Offset: 0x1DA8F94
        private ModelFactionRelationData ReadFactionRelationData(BinaryReader reader, int factionId)
        {
            if ((*(0x3B09EA1) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
                goto L_1DA8FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            *(0x3B09EA1) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            L_1DA8FE4:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DA90C4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData.ctor(x0);
            if (reader == 0) goto L_1DA90C4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1DA90AC;
            }
            x22 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            L_1DA9028:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionRelationDataItem(this, reader, factionId);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DA90C4;
            }
            if (MEM64(t2 + 0x10) == 0) goto L_1DA90A4;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1DA90C4;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1DA90C4;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                x9 = MEM64(x24);
                goto L_1DA9094;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DA90A4;
            L_1DA9094:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DA90A4:
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DA9028;
            }
            L_1DA90AC:
            return x22;
            L_1DA90C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA90C8 Offset: 0x1DA90C8
        private ModelFactionRelationDataItem ReadFactionRelationDataItem(BinaryReader reader, int factionId)
        {
            if ((*(0x3B09EA2) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = factionId;
                x21 = factionId;
                x22 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
                goto L_1DA9130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relation data for faction {0}" /* string literal */);
            *(0x3B09EA2) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            L_1DA9130:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DA9258;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem.ctor(x0);
            if (reader == 0) goto L_1DA9258;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                goto L_1DA91E0;
            }
            local_c = factionId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading faction relation data for faction {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(t1, t3);
            x20 = x0;
            L_1DA91E0:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x18) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x19) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x1C) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x20) = f0;
            return x20;
            L_1DA9258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9F578 Offset: 0x1D9F578
        private void ReadAllFactionOpinions(BinaryReader reader)
        {
            if ((*(0x3B09EA3) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1D9F608;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            IL2CPP_RUNTIME_CLASS_INIT("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading faction opinions" /* string literal */);
            *(0x3B09EA3) = 1;
            L_1D9F608:
            if (reader == 0) goto L_1D9F85C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1D9F838;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x28 = &slot("loading faction opinions" /* string literal */);
            L_1D9F644:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x238))(reader, MEM64(MEM64(reader) + 0x240), x2, x3, x4, x5, x6, x7);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t6 == 0) {
                x25 = t2;
                goto L_1D9F780;
            }
            if (t7 == t6) {
                x25 = t2;
                goto L_1D9F78C;
            }
            if (MEM64(t6 + 0xD0) == 0) {
                f8 = f0;
                x22 = t3;
                x23 = t5;
                x24 = t7;
                x26 = (t6 + 0xD0);
                goto L_1D9F7CC;
            }
            if (t7 == 0) {
                x22 = t3;
                goto L_1D9F800;
            }
            f8 = f0;
            x0 = t7;
            x23 = t5;
            x24 = t7;
            x26 = (t6 + 0xD0);
            L_1D9F6EC:
            if (MEM64(x26) == 0) goto L_1D9F85C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            if (x0 == 0) goto L_1D9F85C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem.ctor(x0);
            MEM64(x0 + 0x10) = x24;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x24);
            MEM32((x0 + 0x10) + 0x8) = f8;
            MEM64((x0 + 0x10) + 0x10) = (float)(x23);
            if (MEM64(MEM64(x26) + 0x10) == 0) goto L_1D9F85C;
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) == 0) goto L_1D9F85C;
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x22 = MEM64(MEM64(x26) + 0x10);
                x25 = x0;
                x9 = local_b0;
                goto L_1D9F81C;
            }
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1D9F810;
            L_1D9F780:
            x0 = x25;
            x1 = MEM64(x28);
            goto L_1D9F808;
            L_1D9F78C:
            local_c = x25;
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1D9F810;
            L_1D9F7CC:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            if (x0 == 0) goto L_1D9F85C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData.ctor(x0);
            MEM64(x26) = x0;
            IL2CPP_WRITE_BARRIER(x26, x0);
            if (x24 != 0) goto L_1D9F6EC;
            L_1D9F800:
            x0 = x22;
            x1 = MEM64(x28);
            L_1D9F808:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1D9F810:
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1D9F644;
            }
            goto L_1D9F838;
            L_1D9F81C:
            System.Collections.Generic.List<object>.AddWithResize(x22, x25);
            goto L_1D9F810;
            L_1D9F838:
            return;
            L_1D9F85C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA925C Offset: 0x1DA925C
        private ModelSector ReadSector(BinaryReader reader)
        {
            if ((*(0x3B09EA4) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
                goto L_1DA9290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            *(0x3B09EA4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            L_1DA9290:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA93E4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSector.ctor(x0);
            if (reader == 0) goto L_1DA93E4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x20) = f0;
            MEM64(x0 + 0x28) = f1;
            MEM32(x0 + 0x28) = f2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x30) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = f0;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x3C) = t5;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x40) = f0;
            MEM64(x0 + 0x48) = f1;
            MEM32(x0 + 0x48) = f2;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x68) = f0;
            MEM64(x0 + 0x70) = f1;
            MEM32(x0 + 0x70) = f2;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x58) = f0;
            MEM64(x0 + 0x60) = f1;
            MEM32(x0 + 0x60) = f2;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x4C) = f0;
            MEM64(x0 + 0x54) = f1;
            MEM32(x0 + 0x54) = f2;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x64) = f0;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x78) = f0;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x80) = f0;
            return x0;
            L_1DA93E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA93E8 Offset: 0x1DA93E8
        private ModelFaction ReadFaction(BinaryReader reader)
        {
            if ((*(0x3B09EA5) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
                goto L_1DA9440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            *(0x3B09EA5) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            L_1DA9440:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA9868;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFaction.ctor(x0);
            if (reader == 0) goto L_1DA9868;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x30) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x34) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x38) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x40) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t5);
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            MEM64(x0 + 0x18) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t6);
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadNullableVec3(reader);
            MEM64(x0 + 0x20) = t7;
            MEM64(x0 + 0x28) = x1;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x48) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x50) = t9;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), t9);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x0 + 0x50) + 0x8) = (t10 & 1);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0xC) = t11;
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0x10) = f0;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0x14) = f0;
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0x18) = f0;
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0x1C) = f0;
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0x20) = f0;
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x0 + 0x50) + 0x24) = (t17 & 1);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x0 + 0x50) + 0x25) = (t18 & 1);
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x0 + 0x50) + 0x26) = (t19 & 1);
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0x28) = f0;
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x0 + 0x50) + 0x2C) = (t21 & 1);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0x30) = f0;
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0x34) = f0;
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0x38) = t24;
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x0 + 0x50) + 0x3C) = (t25 & 1);
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64((x0 + 0x50) + 0x40) = f0;
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x248))(reader, MEM64(MEM64(reader) + 0x250), x2, x3, x4, x5, x6, x7);
            MEM64((x0 + 0x50) + 0x48) = t27;
            t28 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0xA8) = t28;
            t29 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((x0 + 0x50) + 0xAC) = t29;
            t30 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t30 & 1) == 0) {
                x21 = x0;
                goto L_1DA9760;
            }
            t31 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionCustomSettings(t30, reader);
            MEM64(x0 + 0xA0) = t31;
            IL2CPP_WRITE_BARRIER((x0 + 0xA0), t31);
            x21 = x0;
            L_1DA9760:
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t32 & 1) == 0) goto L_1DA9790;
            t33 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionStats(this, reader);
            MEM64(x21 + 0xA8) = t33;
            IL2CPP_WRITE_BARRIER((x21 + 0xA8), t33);
            L_1DA9790:
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t34 < 1) goto L_1DA9850;
            x22 = t34;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1DA97C0:
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t36 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, t35);
            if (MEM64(x21 + 0xB0) == 0) {
                x0 = t36;
                goto L_1DA9868;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x1C) = (MEM32(MEM64(x21 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0xB0) + 0x10) == 0) {
                x0 = t36;
                goto L_1DA9868;
            }
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x1 = t36;
                x10 = MEM64(x24);
                x8 = MEM64(x21 + 0xB0);
                goto L_1DA9834;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x18) = (MEM64(MEM64(x21 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20) = t36;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20), t36);
            goto L_1DA9848;
            L_1DA9834:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1DA9848:
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DA97C0;
            }
            L_1DA9850:
            return x21;
            L_1DA9868:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA986C Offset: 0x1DA986C
        private ModelFactionCustomSettings ReadFactionCustomSettings(BinaryReader reader)
        {
            if ((*(0x3B09EA6) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
                goto L_1DA98A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            *(0x3B09EA6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            L_1DA98A0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA9B0C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings.ctor(x0);
            if (reader == 0) goto L_1DA9B0C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x11) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x10) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x12) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x13) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x14) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = f0;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = f0;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = f0;
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t10;
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x2C) = (t11 & 1);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x30) = t12;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x34) = t13;
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = f0;
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x3C) = (t15 & 1);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x40) = f0;
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x44) = f0;
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x60) = f0;
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x48) = (t19 & 1);
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x50) = t20;
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x54) = t21;
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x4C) = t22;
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x58) = t23;
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x5C) = f0;
            return x0;
            L_1DA9B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA9B10 Offset: 0x1DA9B10
        private ModelFactionStats ReadFactionStats(BinaryReader reader)
        {
            if ((*(0x3B09EA7) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
                goto L_1DA9B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            *(0x3B09EA7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            L_1DA9B44:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DA9BE8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats.ctor(x0);
            if (reader == 0) goto L_1DA9BE8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionStatsUnitCounts(t1, reader);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadFactionStatsUnitCounts(x0, reader);
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t5;
            return x0;
            L_1DA9BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA9BEC Offset: 0x1DA9BEC
        private Dictionary<ModelUnitClass, int> ReadFactionStatsUnitCounts(BinaryReader reader)
        {
            if ((*(0x3B09EA8) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1DA9C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            *(0x3B09EA8) = 1;
            L_1DA9C34:
            if (reader == 0) goto L_1DA9CE8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            if (x0 == 0) goto L_1DA9CE8;
            System.Collections.Generic.Dictionary<Int32Enum, int>.ctor(x0);
            if (t1 < 1) {
                x21 = x0;
                goto L_1DA9CD4;
            }
            x20 = t1;
            x21 = x0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            L_1DA9C8C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            System.Collections.Generic.Dictionary<Int32Enum, int>.Add(x21, t2, t3);
            if (t1 != 1) {
                x20 = (x20 - 1);
                goto L_1DA9C8C;
            }
            L_1DA9CD4:
            return x21;
            L_1DA9CE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA9CEC Offset: 0x1DA9CEC
        private ModelSectorPatrolPath ReadPatrolPath(BinaryReader reader)
        {
            if ((*(0x3B09EA9) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
                goto L_1DA9D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            *(0x3B09EA9) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            L_1DA9D44:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DA9EA4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath.ctor(x0);
            if (reader == 0) goto L_1DA9EA4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x0 + 0x18) + 0x8) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t4 < 1) {
                x20 = x0;
                goto L_1DA9E8C;
            }
            x20 = x0;
            x21 = t4;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            L_1DA9DE0:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1DA9EA4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode.ctor(x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = t5;
            if (MEM64(x20 + 0x28) == 0) {
                x0 = t5;
                goto L_1DA9EA4;
            }
            MEM32(MEM64(x20 + 0x28) + 0x1C) = (MEM32(MEM64(x20 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x28) + 0x10) == 0) {
                x0 = t5;
                goto L_1DA9EA4;
            }
            if (MEM64(MEM64(x20 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x22 = MEM64(x20 + 0x28);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1DA9E6C;
            }
            MEM32(MEM64(x20 + 0x28) + 0x18) = (MEM64(MEM64(x20 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20), x0);
            goto L_1DA9E84;
            L_1DA9E6C:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            L_1DA9E84:
            if (MEM64(MEM64(x20 + 0x28) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DA9DE0;
            }
            L_1DA9E8C:
            return x20;
            L_1DA9EA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DA9EA8 Offset: 0x1DA9EA8
        public ModelMission ReadMission(BinaryReader reader, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets)
        {
            if ((*(0x3B09EAA) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = sectors;
                x20 = 0x3b09000;
                x24 = factions;
                x25 = this;
                x3 = factions;
                x4 = units;
                x5 = fleets;
                goto L_1DA9F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission));
            *(0x3B09EAA) = 1;
            x20 = 0x3b09000;
            L_1DA9F58:
            if (reader == 0) goto L_1DAA5D0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.CreateMissionFromMissionType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x20 = t2;
                goto L_1DAA5D0;
            }
            MEM32(t2 + 0x14) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(t2 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((t2 + 0x18), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t2 + 0x20) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t2 + 0x21) = (t6 & 1);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t2 + 0x28) = (t7 & 1);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(t2 + 0x24) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t2 + 0x29) = (t9 & 1);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t2 + 0x2A) = (t10 & 1);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t2 + 0x2B) = (t11 & 1);
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, factions);
            MEM64(t2 + 0x30) = t12;
            IL2CPP_WRITE_BARRIER((t2 + 0x30), t12);
            t13 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, factions);
            MEM64(t2 + 0x38) = t13;
            IL2CPP_WRITE_BARRIER((t2 + 0x38), t13);
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((t2 + 0x38) + 0x8) = f0;
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32((t2 + 0x38) + 0xC) = f0;
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64((t2 + 0x38) + 0x10) = f0;
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((t2 + 0x38) + 0x18) = t17;
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32((t2 + 0x38) + 0x1C) = t18;
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t19 < 1) {
                x20 = t2;
                goto L_1DAA1D0;
            }
            x20 = t2;
            x26 = t19;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionStage>.Add()));
            L_1DAA140:
            t20 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadMissionStage(reader);
            if (MEM64(x20 + 0x60) == 0) {
                x0 = t20;
                goto L_1DAA5D0;
            }
            MEM32(MEM64(x20 + 0x60) + 0x1C) = (MEM32(MEM64(x20 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x60) + 0x10) == 0) {
                x0 = t20;
                goto L_1DAA5D0;
            }
            if (MEM64(MEM64(x20 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t20;
                x8 = MEM64(x20 + 0x60);
                goto L_1DAA19C;
            }
            MEM32(MEM64(x20 + 0x60) + 0x18) = (MEM64(MEM64(x20 + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20) = t20;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20), t20);
            if (t20 != 0) {
                x27 = t20;
                goto L_1DAA1B8;
            }
            goto L_1DAA5D0;
            L_1DAA19C:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1DAA5D0;
            L_1DAA1B8:
            MEM64(x27 + 0x10) = x20;
            IL2CPP_WRITE_BARRIER((x27 + 0x10), x20);
            if (MEM64(MEM64(x20 + 0x60) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1DAA140;
            }
            L_1DAA1D0:
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t21 < 1) goto L_1DAA298;
            x26 = t21;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1DAA200:
            t22 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadMissionObjective(reader);
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t22;
                goto L_1DAA5D0;
            }
            MEM32(MEM64(x20 + 0x58) + 0x1C) = (MEM32(MEM64(x20 + 0x58) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x58) + 0x10) == 0) {
                x0 = t22;
                goto L_1DAA5D0;
            }
            if (MEM64(MEM64(x20 + 0x58) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t22;
                x8 = MEM64(x20 + 0x58);
                goto L_1DAA25C;
            }
            MEM32(MEM64(x20 + 0x58) + 0x18) = (MEM64(MEM64(x20 + 0x58) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20) = t22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20), t22);
            if (t22 != 0) {
                x27 = t22;
                goto L_1DAA278;
            }
            goto L_1DAA5D0;
            L_1DAA25C:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1DAA5D0;
            L_1DAA278:
            if (this.missionObjectivesById == 0) {
                x0 = this.missionObjectivesById;
                goto L_1DAA5D0;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionObjectivesById, MEM32(x27 + 0x10), x27);
            if (MEM64(MEM64(x20 + 0x58) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1DAA200;
            }
            L_1DAA298:
            t23 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x178))(x20, MEM64(MEM64(x20) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t23 - 1) > 3) goto L_1DAA5B0;
            goto (0x1daa2cc + MEM8(0x2b41930[(t23 - 1)])); // indirect jump / switch
            L_1DAA5B0:
            return x20;
            L_1DAA5D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1DAA694 Offset: 0x1DAA694
        private static ModelMissionObjective ReadMissionObjective(BinaryReader reader)
        {
            if ((*(0x3B09EAB) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
                goto L_1DAA6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            *(0x3B09EAB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            L_1DAA6C8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DAA7E4;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective.ctor(x0);
            if (reader == 0) goto L_1DAA7E4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x28) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t5;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x30) = (t6 & 1);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x31) = (t7 & 1);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x32) = (t8 & 1);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x33) = (t9 & 1);
            return x0;
            L_1DAA7E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DAA5DC Offset: 0x1DAA5DC
        private static ModelMissionStage ReadMissionStage(BinaryReader reader)
        {
            if ((*(0x3B09EAC) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
                goto L_1DAA610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            *(0x3B09EAC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            L_1DAA610:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DAA690;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage.ctor(x0);
            if (reader == 0) goto L_1DAA690;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x28) = (t3 & 1);
            return x0;
            L_1DAA690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DAA7E8 Offset: 0x1DAA7E8
        private static JobType GetJobTypeFromJobDataId(JobDataIds jobDataId)
        {
            if (jobDataId > 0x64) {
                x0 = jobDataId;
                goto L_1DAA804;
            }
            if (jobDataId == 0) goto L_1DAA81C;
            if (jobDataId != 0x64) goto L_1DAA82C;
            return 1;
            L_1DAA804:
            if (x0 == 0x96) goto L_1DAA824;
            if (x0 != 0xc8) goto L_1DAA82C;
            return 3;
            L_1DAA81C:
            return 2;
            L_1DAA824:
            return 4;
            L_1DAA82C:
            local_-20 = x20;
            local_10 = x19;
            local_18 = x30;
            local_c = x0;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unknown job data id {0}" /* string literal */);
            t1 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.NotImplementedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.NotImplementedException.ctor(x0, t1);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.GetJobTypeFromJobDataId()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1DA6D68 Offset: 0x1DA6D68
        public static ModelFleetOrderCollection ReadOrders(BinaryReader reader, int fleetId, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths, Dictionary<int, ModelPerson> people, Dictionary<int, ModelPassengerGroup> passengerGroups)
        {
            local_34 = fleetId;
            if ((*(0x3B09EAD) & 1) != 0) {
                x1 = fleetId;
                x19 = patrolPaths;
                x2 = factions;
                x20 = fleets;
                x21 = units;
                x22 = sectors;
                x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
                x25 = people;
                x26 = reader;
                x28 = factions;
                x3 = sectors;
                x4 = units;
                x5 = fleets;
                x6 = patrolPaths;
                x7 = people;
                goto L_1DA6E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} contains an invalid order index {1}" /* string literal */);
            *(0x3B09EAD) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            L_1DA6E08:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1DA70BC;
            local_20 = factions;
            Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection.ctor(x0);
            if (reader == 0) goto L_1DA70BC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
                x27 = x0;
                goto L_1DA6ED0;
            }
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            x27 = x0;
            x28 = t1;
            L_1DA6E50:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x27 + 0x10) == 0) {
                x0 = t2;
                goto L_1DA70BC;
            }
            MEM32(MEM64(x27 + 0x10) + 0x1C) = (MEM32(MEM64(x27 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x27 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1DA70BC;
            }
            if (MEM64(MEM64(x27 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x24);
                x8 = MEM64(x27 + 0x10);
                goto L_1DA6EB4;
            }
            MEM32(MEM64(x27 + 0x10) + 0x18) = (MEM64(MEM64(x27 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DA6EC8;
            L_1DA6EB4:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1DA6EC8:
            if (MEM64(MEM64(x27 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x28 = (x28 - 1);
                goto L_1DA6E50;
            }
            L_1DA6ED0:
            local_28 = people;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x8 = MEM64(reader);
                goto L_1DA7004;
            }
            x25 = &slot(typeof(int));
            x28 = t3;
            x8 = MEM64(reader);
            L_1DA6F00:
            t4 = INDIRECT_CALL(MEM64(x8 + 0x228))(reader, MEM64(x8 + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t4 >> 31) & 1) != 0) {
                x23 = t4;
                goto L_1DA6F8C;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                goto L_1DA70BC;
            }
            if (t4 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x23 = t4;
                goto L_1DA6F8C;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t4);
            if (x29 == 0) {
                x0 = t5;
                goto L_1DA70BC;
            }
            local_b1c = (local_b1c + 1);
            if (local_b10 == 0) {
                x0 = t5;
                goto L_1DA70BC;
            }
            if (local_b18 >= MEM32(local_b10 + 0x18)) {
                x1 = t5;
                x9 = MEM64(x24);
                goto L_1DA6FEC;
            }
            local_b18 = (local_b18 + 1);
            MEM64((local_b10 + local_b18) + 0x20) = t5;
            IL2CPP_WRITE_BARRIER(((local_b10 + local_b18) + 0x20), t5);
            goto L_1DA6FDC;
            L_1DA6F8C:
            local_3c = fleetId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            local_38 = x23;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t6 = System.String.Format("Fleet {0} contains an invalid order index {1}" /* string literal */, x29, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t6);
            L_1DA6FDC:
            if (local_b18 != MEM32(local_b10 + 0x18)) {
                x28 = (x28 - 1);
                x8 = MEM64(reader);
                goto L_1DA6F00;
            }
            x8 = MEM64(reader);
            goto L_1DA7004;
            L_1DA6FEC:
            System.Collections.Generic.List<object>.AddWithResize(x29, x1);
            goto L_1DA6FDC;
            L_1DA7004:
            t7 = INDIRECT_CALL(MEM64(x8 + 0x1C8))(reader, MEM64(x8 + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_1DA7098;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t8 >> 31) & 1) != 0) {
                x28 = t8;
                goto L_1DA70C0;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                x28 = t8;
                goto L_1DA70BC;
            }
            if (t8 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x28 = t8;
                goto L_1DA70C0;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t8);
            local_0 = x24;
            local_8 = x23;
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadActiveOrder(reader, t9, fleetId, factions, sectors, units, fleets, patrolPaths);
            MEM64(x27 + 0x20) = t10;
            IL2CPP_WRITE_BARRIER((x27 + 0x20), t10);
            L_1DA7098:
            return x27;
            L_1DA70BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DA70C0:
            local_3c = fleetId;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            local_38 = x28;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Fleet {0} contains an invalid order index {1}" /* string literal */);
            t11 = System.String.Format(x0, x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t11);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadOrders()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1DABA0C Offset: 0x1DABA0C
        public static ModelActiveFleetOrder ReadActiveOrder(BinaryReader reader, ModelFleetOrder fleetOrder, int fleetId, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths, Dictionary<int, ModelPerson> people, Dictionary<int, ModelPassengerGroup> passengerGroups)
        {
            if (fleetOrder == 0) {
                x0 = reader;
                x1 = fleetOrder;
                x2 = fleetId;
                x3 = factions;
                x4 = sectors;
                x5 = units;
                x6 = fleets;
                x7 = patrolPaths;
                goto L_1DABAA8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(fleetOrder) + 0x178))(fleetOrder, MEM64(MEM64(fleetOrder) + 0x180), fleetId, factions, sectors, units, fleets, patrolPaths);
            local_0 = x26;
            local_8 = x25;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadActiveFleetOrder(reader, t1, x2, factions, sectors, units, fleets, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DABAA8;
            }
            MEM64(t2 + 0x20) = fleetOrder;
            IL2CPP_WRITE_BARRIER((t2 + 0x20), fleetOrder);
            return t2;
            L_1DABAA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DABAAC Offset: 0x1DABAAC
        public static ModelActiveFleetOrder ReadActiveFleetOrder(BinaryReader reader, FleetOrderType fleetOrderType, int fleetId, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths, Dictionary<int, ModelPerson> people, Dictionary<int, ModelPassengerGroup> passengerGroups)
        {
            if ((*(0x3B09EAE) & 1) != 0) {
                x19 = 0x3b09000;
                x2 = fleetId;
                x20 = reader;
                x25 = fleetOrderType;
                x3 = factions;
                x4 = sectors;
                x5 = units;
                x6 = fleets;
                x7 = patrolPaths;
                goto L_1DABC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPassengerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vec3>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActivePatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRearmFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniversePassengerTransportOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseRoamOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitOrder));
            *(0x3B09EAE) = 1;
            x19 = 0x3b09000;
            L_1DABC20:
            t1 = Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.CreateActiveFleetOrderFromType.Create(fleetOrderType);
            if (reader == 0) {
                x0 = t1;
                goto L_1DAC504;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t2;
                x19 = t1;
                goto L_1DAC504;
            }
            MEM64(t1 + 0x10) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(t1 + 0x18) = f0;
            if ((fleetOrderType - 3) > 0x23) {
                x19 = t1;
                goto L_1DAC468;
            }
            goto (0x1dabc94 + MEM16(0x2b41980[(fleetOrderType - 3)])); // indirect jump / switch
            L_1DAC468:
            return x19;
            L_1DAC504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(x19);
            il2cpp_helper_0xB0EE7C(x19);
        }

        // RVA: 0x1DAA8AC Offset: 0x1DAA8AC
        public static ModelFleetOrder ReadOrder(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B09EAF) & 1) != 0) {
                x0 = reader;
                x1 = factions;
                x19 = 0x3b09000;
                x2 = sectors;
                x20 = reader;
                x3 = units;
                x4 = fleets;
                x5 = patrolPaths;
                goto L_1DAAAA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSectorPatrolPath>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelBuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelClaimUnitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelCollectCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRearmFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualSellShipOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolPathOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRearmAtNearestFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRepairAtNearestStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitOrder));
            *(0x3B09EAF) = 1;
            x19 = 0x3b09000;
            L_1DAAAA8:
            if (reader == 0) goto L_1DAB970;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.CreateFleetOrderFromType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1DAB970;
            }
            MEM32(t2 + 0x18) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(t2 + 0x1C) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t2 + 0x20) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(t2 + 0x24) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(t2 + 0x28) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t2 + 0x2C) = (t8 & 1);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(t2 + 0x30) = f0;
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(t2 + 0x34) = f0;
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(t2 + 0x14) = f0;
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t2 + 0x38) = (t12 & 1);
            t13 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x178))(t2, MEM64(MEM64(t2) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t13 - 1) > 0x25) {
                x19 = t2;
                goto L_1DAB974;
            }
            goto (0x1daac0c + MEM16(0x2b41934[(t13 - 1)])); // indirect jump / switch
            L_1DAB970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DAB974:
            il2cpp_helper_0x8B28EC(x19);
            t14 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x178))(x19, MEM64(MEM64(x19) + 0x180), x2, x3, x4, x5, x6, x7);
            local_c = t14;
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unable to read data for objective of type {0}. Unknown type" /* string literal */);
            t15 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t15);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadOrder()));
            il2cpp_helper_0xB0EA70(x0);
            il2cpp_helper_0xB0EE7C(t15);
        }

        // RVA: 0x1DAC51C Offset: 0x1DAC51C
        public static ModelFleetSpawner ReadFleetSpawner(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelPerson> people, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B09EB0) & 1) != 0) {
                x1 = factions;
                x19 = patrolPaths;
                x2 = sectors;
                x20 = fleets;
                x21 = units;
                x22 = sectors;
                x23 = reader;
                x25 = factions;
                x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
                x3 = units;
                x4 = fleets;
                x5 = people;
                x6 = patrolPaths;
                goto L_1DAC594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            *(0x3B09EB0) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            L_1DAC594:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1DACA3C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner.ctor(x0);
            if (reader == 0) goto L_1DACA3C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x18) = f0;
            MEM64(x0 + 0x20) = f1;
            MEM32(x0 + 0x20) = f2;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec4(reader);
            MEM64(x0 + 0x24) = f0;
            MEM64(x0 + 0x2C) = f1;
            MEM64(x0 + 0x2C) = f2;
            MEM64(x0 + 0x34) = f3;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x34) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x40) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x48) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x48), t5);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x50) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), t6);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x58) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x5C) = (t8 & 1);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x5D) = (t9 & 1);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x5E) = (t10 & 1);
            t11 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, units);
            MEM64(x0 + 0x60) = t11;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t11);
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, sectors);
            MEM64(x0 + 0x68) = t12;
            IL2CPP_WRITE_BARRIER((x0 + 0x68), t12);
            t13 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, factions);
            MEM64(x0 + 0x70) = t13;
            IL2CPP_WRITE_BARRIER((x0 + 0x70), t13);
            t14 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, sectors);
            MEM64(x0 + 0x78) = t14;
            IL2CPP_WRITE_BARRIER((x0 + 0x78), t14);
            t15 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, units);
            MEM64(x0 + 0x80) = t15;
            IL2CPP_WRITE_BARRIER((x0 + 0x80), t15);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x88) = f0;
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x90) = f0;
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x94) = f0;
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x98) = t19;
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x9C) = t20;
            t21 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, fleets);
            MEM64(x0 + 0xA0) = t21;
            IL2CPP_WRITE_BARRIER((x0 + 0xA0), t21);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t22 < 1) {
                x24 = x0;
                goto L_1DAC8B0;
            }
            x24 = x0;
            x25 = t22;
            x27 = &slot(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            L_1DAC838:
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xA8) == 0) {
                x0 = t23;
                goto L_1DACA3C;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x1C) = (MEM32(MEM64(x24 + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xA8) + 0x10) == 0) {
                x0 = t23;
                goto L_1DACA3C;
            }
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x1 = t23;
                x26 = MEM64(x24 + 0xA8);
                x9 = MEM64(x27);
                goto L_1DAC894;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x18) = (MEM64(MEM64(x24 + 0xA8) + 0x18) + 1);
            MEM32((MEM64(MEM64(x24 + 0xA8) + 0x10) + MEM64(MEM64(x24 + 0xA8) + 0x18)) + 0x20) = t23;
            goto L_1DAC8A8;
            L_1DAC894:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x26, x1);
            L_1DAC8A8:
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1DAC838;
            }
            L_1DAC8B0:
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t24 < 1) goto L_1DAC954;
            x25 = t24;
            x27 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            L_1DAC8D8:
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xB0) == 0) {
                x0 = t25;
                goto L_1DACA3C;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x1C) = (MEM32(MEM64(x24 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xB0) + 0x10) == 0) {
                x0 = t25;
                goto L_1DACA3C;
            }
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x1 = t25;
                x26 = MEM64(x24 + 0xB0);
                x9 = MEM64(x27);
                goto L_1DAC938;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x18) = (MEM64(MEM64(x24 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20) = t25;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20), t25);
            goto L_1DAC94C;
            L_1DAC938:
            System.Collections.Generic.List<object>.AddWithResize(x26, x1);
            L_1DAC94C:
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1DAC8D8;
            }
            L_1DAC954:
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x24 + 0xB8) = t26;
            IL2CPP_WRITE_BARRIER((x24 + 0xB8), t26);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t27 < 1) goto L_1DACA20;
            x25 = t27;
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            L_1DAC9A0:
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x24 + 0xC0) == 0) {
                x0 = t28;
                goto L_1DACA3C;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x1C) = (MEM32(MEM64(x24 + 0xC0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xC0) + 0x10) == 0) {
                x0 = t28;
                goto L_1DACA3C;
            }
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x1 = t28;
                x10 = MEM64(x26);
                x8 = MEM64(x24 + 0xC0);
                goto L_1DACA04;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x18) = (MEM64(MEM64(x24 + 0xC0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20) = t28;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20), t28);
            goto L_1DACA18;
            L_1DACA04:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1DACA18:
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1DAC9A0;
            }
            L_1DACA20:
            return x24;
            L_1DACA3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D9CB2C Offset: 0x1D9CB2C
        public void .ctor()
        {
            if ((*(0x3B09EB1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader));
                goto L_1D9CC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelMission>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialog>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialogStage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialogOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelDialog>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelDialogOption>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelMission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelDialogStage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader));
            *(0x3B09EB1) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader));
            L_1D9CC98:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D9CFE0;
            System.Object.ctor(x0);
            this.headerReader = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelUnit>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.unitsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSector>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x40);
            this.sectorsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFaction>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.factionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.patrolPathsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPerson>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.peopleById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.passengerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFleet>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.fleetsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMission>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.missionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x14);
            this.missionObjectivesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.triggerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelDialog>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.dialogsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelDialogStage>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.dialogStagesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x70), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelDialogOption>));
            if (x0 == 0) goto L_1D9CFE0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.dialogOptionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1D9CFE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
