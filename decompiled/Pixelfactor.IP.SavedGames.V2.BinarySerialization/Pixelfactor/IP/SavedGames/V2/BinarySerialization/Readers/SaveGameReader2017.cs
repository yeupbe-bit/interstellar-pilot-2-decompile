// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
// TypeDefIndex: 7852
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
{
    public class SaveGameReader2017 : ISaveGameReader
    {
        // ---- Fields ----
        private readonly HeaderReader2019 headerReader; // 0x10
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

        // ---- Methods ----

        // RVA: 0x1E10C00 Offset: 0x1E10C00
        public static ISavedGame ReadFromPath(string path)
        {
            if ((*(0x3B0A1C4) & 1) != 0) {
                x19 = path;
                x20 = &slot(typeof(System.IO.BinaryReader));
                goto L_1E10C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            *(0x3B0A1C4) = 1;
            x20 = &slot(typeof(System.IO.BinaryReader));
            L_1E10C50:
            t1 = System.IO.File.OpenRead(path);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) {
                x20 = t1;
                goto L_1E10D34;
            }
            System.IO.BinaryReader.ctor(x0, t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            if (x0 == 0) {
                x19 = x0;
                x20 = x0;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1E10D38;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ctor(x0);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.Read(x0, x0);
            x0 = t2;
            x19 = x0;
            x20 = 0;
            x21 = t2;
            x22 = &slot(typeof(System.IDisposable));
            L_1E10CC4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E10CF4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E10CDC:
            if (MEM64(x10 - 0x8) == x1) goto L_1E10D04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E10CDC;
            }
            L_1E10CF4:
            il2cpp_helper_0xB00148(x19);
            goto L_1E10D10;
            L_1E10D04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E10D10:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1E10D3C;
            return x21;
            L_1E10D34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E10D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E10D3C:
            il2cpp_helper_0xAF5570(x20);
            L_1E10D48:
            if (x1 != 1) {
                x21 = x0;
                goto L_1E10D6C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            x0 = t5;
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1E10CC4;
            L_1E10D6C:
            x20 = 0;
            L_1E10D70:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E10DA0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E10D88:
            if (MEM64(x10 - 0x8) == x1) goto L_1E10DB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E10D88;
            }
            L_1E10DA0:
            il2cpp_helper_0xB00148(x19);
            goto L_1E10DBC;
            L_1E10DB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E10DBC:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1E10DD4;
            _Unwind_Resume(x21);
            L_1E10DD4:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            goto L_1E10D70;
        }

        // RVA: 0x1E10DE8 Offset: 0x1E10DE8
        public ISavedGame Read(BinaryReader reader)
        {
            if ((*(0x3B0A1C5) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
                goto L_1E11314;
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
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit mass" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded jobs" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit scan range" /* string literal */);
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
            *(0x3B0A1C5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            L_1E11314:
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
            if (x0 == 0) goto L_1E1274C;
            Pixelfactor.IP.SavedGames.V2.Model.SavedGame.ctor(x0);
            if (this.headerReader == 0) {
                x0 = this.headerReader;
                x23 = x0;
                goto L_1E1274C;
            }
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019.Read(this.headerReader, reader);
            if (t1 == 0) {
                x23 = x0;
                x8 = t1;
                goto L_1E113AC;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1E12750;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1E12750;
            }
            x23 = x0;
            x8 = t1;
            L_1E113AC:
            MEM64(x23 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x10), x8);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded header" /* string literal */, reader);
            if (reader == 0) goto L_1E1274C;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadSectors(this, reader);
            if (MEM64(x23 + 0x28) == 0) {
                x0 = t3;
                goto L_1E1274C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x23 + 0x28), t3);
            local_10 = x23;
            if (MEM64(x23 + 0x28) == 0) {
                x0 = MEM64(x23 + 0x28);
                goto L_1E1274C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x28));
            MEM64((sp + 0xb0) + 0x20) = local_18;
            local_e0 = local_28;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>.Add()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelSector>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            L_1E11490:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xd0));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E114C0;
            }
            if (local_28 == 0) {
                x0 = t5;
                x2 = local_28;
                goto L_1E12714;
            }
            if (this.sectorsById == 0) {
                x0 = this.sectorsById;
                x2 = local_28;
                goto L_1E12718;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.sectorsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E11490;
            L_1E114C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded sectors" /* string literal */, reader);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactions(this, reader);
            if (MEM64(x24 + 0x30) == 0) {
                x0 = t7;
                goto L_1E1274C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x30), t7);
            if (MEM64(x24 + 0x30) == 0) {
                x0 = MEM64(x24 + 0x30);
                goto L_1E1274C;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x30));
            MEM64((sp + 0xb0)) = local_18;
            local_c0 = local_28;
            x0 = t8;
            L_1E1155C:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1E1158C;
            }
            if (local_28 == 0) {
                x0 = t9;
                x2 = local_28;
                goto L_1E1271C;
            }
            if (this.factionsById == 0) {
                x0 = this.factionsById;
                x2 = local_28;
                goto L_1E12720;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.factionsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E1155C;
            L_1E1158C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded factions" /* string literal */, reader);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllFactionAvatarProfileIds(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded faction avatar profile Ids" /* string literal */, reader);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPatrolPaths(this, reader);
            if (MEM64(x24 + 0x38) == 0) {
                x0 = t12;
                goto L_1E1274C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x38), t12);
            if (MEM64(x24 + 0x38) == 0) {
                x0 = MEM64(x24 + 0x38);
                goto L_1E1274C;
            }
            t13 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x38));
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t13;
            L_1E11654:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1E11684;
            }
            if (local_28 == 0) {
                x0 = t14;
                x2 = local_28;
                goto L_1E12724;
            }
            if (this.patrolPathsById == 0) {
                x0 = this.patrolPathsById;
                x2 = local_28;
                goto L_1E12728;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.patrolPathsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E11654;
            L_1E11684:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded patrol paths" /* string literal */, reader);
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllFactionRelations(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded faction relations" /* string literal */, reader);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllFactionRecentDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded faction recent damage" /* string literal */, reader);
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllFactionOpinions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded faction opinions" /* string literal */, reader);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnits(this, reader, x24);
            if (MEM64(x24 + 0x40) == 0) {
                x0 = MEM64(x24 + 0x40);
                goto L_1E1274C;
            }
            t19 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x40));
            local_70 = local_18;
            local_80 = local_28;
            x0 = t19;
            L_1E11798:
            t20 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_1E117C8;
            }
            if (local_28 == 0) {
                x0 = t20;
                x2 = local_28;
                goto L_1E1272C;
            }
            if (this.unitsById == 0) {
                x0 = this.unitsById;
                x2 = local_28;
                goto L_1E12730;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.unitsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E11798;
            L_1E117C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded units" /* string literal */, reader);
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitRadii(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded unit radii" /* string literal */, reader);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadNamedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded named units" /* string literal */, reader);
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllComponentUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded all unit components" /* string literal */, reader);
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitsUnderConstruction(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitTotalDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadModdedComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded modded components" /* string literal */, reader);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitCapacitorCharges(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded unit capacitor charges" /* string literal */, reader);
            t28 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadCloakedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded unit cloak states" /* string literal */, reader);
            t29 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPoweredDownComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded powered down units" /* string literal */, reader);
            t30 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitEngineThrottles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded engine throttle data" /* string literal */, reader);
            t31 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadComponentUnitCargo(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded cargo" /* string literal */, reader);
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllShieldHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded damaged shields" /* string literal */, reader);
            t33 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllUnitComponentHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded damaged components" /* string literal */, reader);
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadActiveUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded active units" /* string literal */, reader);
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllUnitHealthDatas(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded destructable units" /* string literal */, reader);
            t36 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllFactionIntel(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded faction intel" /* string literal */, reader);
            t37 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPassengerGroups(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded passenger groups" /* string literal */, reader);
            t38 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadWormholes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded wormholes" /* string literal */, reader);
            t39 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadHangars(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded hangers" /* string literal */, reader);
            t40 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t41 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFleets(this, reader);
            if (MEM64(x24 + 0x48) == 0) {
                x0 = t41;
                goto L_1E1274C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x48), t41);
            if (MEM64(x24 + 0x48) == 0) {
                x0 = MEM64(x24 + 0x48);
                goto L_1E1274C;
            }
            t42 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x48));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t42;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>.Add()));
            L_1E11C3C:
            t43 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t43 & 1) == 0) {
                x0 = t43;
                goto L_1E11C6C;
            }
            if (local_28 == 0) {
                x0 = t43;
                x2 = local_28;
                goto L_1E12734;
            }
            if (this.fleetsById == 0) {
                x0 = this.fleetsById;
                x2 = local_28;
                goto L_1E12738;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.fleetsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E11C3C;
            L_1E11C6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded fleets" /* string literal */, reader);
            t44 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadNamedFleets(this, reader);
            t45 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t46 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPeople(this, reader, (sp + 0xe8));
            if (MEM64(x24 + 0x20) == 0) {
                x0 = t46;
                goto L_1E1274C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x20), t46);
            if (t46 == 0) goto L_1E1274C;
            if (MEM16(MEM64(t46) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
                x22 = t46;
                goto L_1E11D38;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
            x10 = (MEM64(MEM64(t46) + 0xB0) + 8);
            x22 = t46;
            x8 = MEM64(t46);
            x9 = MEM16(MEM64(t46) + 0x12A);
            L_1E11D20:
            if (MEM64(x10 - 0x8) == x1) goto L_1E11D48;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E11D20;
            }
            L_1E11D38:
            il2cpp_helper_0xB00148(x22);
            goto L_1E11D54;
            L_1E11D48:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E11D54:
            t47 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t47 == 0) {
                x0 = t47;
                x23 = t47;
                goto L_1E12758;
            }
            x0 = t47;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            x23 = t47;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>.Add()));
            L_1E11D80:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1E11DB0;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E11D98:
            if (MEM64(x10 - 0x8) == x1) goto L_1E11DC0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E11D98;
            }
            L_1E11DB0:
            il2cpp_helper_0xB00148(x23);
            goto L_1E11DCC;
            L_1E11DC0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E11DCC:
            t48 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t48 & 1) == 0) {
                x0 = t48;
                goto L_1E11E54;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E11E0C;
            }
            x0 = t48;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E11DF4:
            if (MEM64(x10 - 0x8) == x1) goto L_1E11E1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E11DF4;
            }
            L_1E11E0C:
            il2cpp_helper_0xB00148(x23);
            goto L_1E11E28;
            L_1E11E1C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E11E28:
            t49 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t49 == 0) {
                x0 = t49;
                x2 = t49;
                goto L_1E1273C;
            }
            if (this.peopleById == 0) {
                x0 = this.peopleById;
                x2 = t49;
                goto L_1E12740;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.peopleById, MEM32(t49 + 0x20), t49);
            goto L_1E11D80;
            L_1E11E54:
            if (x23 == 0) {
                x21 = 0x13;
                x24 = 0;
                goto L_1E11EC0;
            }
            x21 = 0x13;
            x24 = 0;
            L_1E11E60:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1E11E98;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E11E80:
            if (MEM64(x10 - 0x8) == x1) goto L_1E11EA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E11E80;
            }
            L_1E11E98:
            il2cpp_helper_0xB00148(x23);
            goto L_1E11EB4;
            L_1E11EA8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E11EB4:
            t50 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t50;
            L_1E11EC0:
            if (x24 != 0) goto L_1E12A00;
            if (x21 == 0x13) {
                x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
                goto L_1E11EDC;
            }
            if (x21 != 0) goto L_1E126F0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
            L_1E11EDC:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded people" /* string literal */, reader);
            t51 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFleetOrders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded fleet orders" /* string literal */, reader);
            t52 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadNpcPilots(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded NPC pilots" /* string literal */, reader);
            t53 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionLeaders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded faction leaders" /* string literal */, reader);
            t54 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadJobs(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded jobs" /* string literal */, reader);
            t55 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllFactionAIsAndBountyBoards(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded faction AIs / bounty boards" /* string literal */, reader);
            t56 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionAIExcludedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded faction excluded unit data" /* string literal */, reader);
            t57 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionMercenaryData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded mercenary data" /* string literal */, reader);
            t58 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t59 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFleetSpawners(this, reader);
            if (MEM64(x24 + 0x50) == 0) {
                x0 = t59;
                goto L_1E1274C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x50), t59);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded NPC fleet spawners" /* string literal */, reader);
            t60 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t61 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadMissions(this, reader);
            if (MEM64(x24 + 0x60) == 0) {
                x0 = t61;
                goto L_1E1274C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x60), t61);
            if (MEM64(x24 + 0x60) == 0) {
                x0 = MEM64(x24 + 0x60);
                goto L_1E1274C;
            }
            t62 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x60));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t62;
            x21 = &slot("Loaded jobs" /* string literal */);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.MoveNext()));
            L_1E12124:
            t63 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t63 & 1) == 0) {
                x0 = t63;
                goto L_1E12154;
            }
            if (local_28 == 0) {
                x0 = t63;
                x2 = local_28;
                goto L_1E12744;
            }
            if (this.missionsById == 0) {
                x0 = this.missionsById;
                x2 = local_28;
                goto L_1E12748;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionsById, MEM32(local_28 + 0x14), local_28);
            goto L_1E12124;
            L_1E12154:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, MEM64(x21), reader);
            t64 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t65 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t65 & 1) == 0) goto L_1E121E4;
            t66 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadGamePlayer(this, reader);
            MEM64(x24 + 0x58) = t66;
            IL2CPP_WRITE_BARRIER((x24 + 0x58), t66);
            if (MEM64((x24 + 0x58)) == 0) {
                x0 = MEM64((x24 + 0x58));
                goto L_1E1274C;
            }
            MEM64(MEM64((x24 + 0x58)) + 0x38) = 0;
            IL2CPP_WRITE_BARRIER((MEM64((x24 + 0x58)) + 0x38), 0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded player data" /* string literal */, reader);
            L_1E121E4:
            t67 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t68 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x24 + 0x68) = t68;
            IL2CPP_WRITE_BARRIER((x24 + 0x68), t68);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded hud data" /* string literal */, reader);
            t69 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAllFactionTransactions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded all faction transactions" /* string literal */, reader);
            t70 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t71 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadScenarioData(this, reader);
            MEM64(x24 + 0x70) = t71;
            IL2CPP_WRITE_BARRIER((x24 + 0x70), t71);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded world" /* string literal */, reader);
            t72 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t73 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadMoons(this, reader);
            if (MEM64((x24 + 0x70) + 0x8) == 0) {
                x0 = t73;
                goto L_1E1274C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64((x24 + 0x70) + 0x8), t73);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded moons" /* string literal */, reader);
            t74 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t75 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadSeedOptions(t74, reader);
            MEM64(x24 + 0x80) = t75;
            IL2CPP_WRITE_BARRIER((x24 + 0x80), t75);
            t76 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAutoTurretModuleData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded auto-turret module data" /* string literal */, reader);
            t77 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAutoFireComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded auto-fire component data" /* string literal */, reader);
            t78 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitCaptureCooldownTimes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded unit capture cooldown times" /* string literal */, reader);
            t79 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerFleetSettings(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded player fleet settings" /* string literal */, reader);
            t80 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadCustomSectorAppearances(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded custom sector appearances" /* string literal */, reader);
            t81 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitMass(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded unit mass" /* string literal */, reader);
            t82 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitCargoCapacity(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded unit cargo capacity" /* string literal */, reader);
            t83 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitScanRange(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded unit scan range" /* string literal */, reader);
            t84 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadInvulnerableUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded invulnerable units" /* string literal */, reader);
            t85 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadNoDestructionUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded no destruction units" /* string literal */, reader);
            t86 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFleetOrderAvailableCredits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded fleet order available credits" /* string literal */, reader);
            t87 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPersonCustomTitles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded person custom titles" /* string literal */, reader);
            t88 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadTriggerGroups(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded trigger groups" /* string literal */, reader);
            t89 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadDitchedUnits(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded ditched units" /* string literal */, reader);
            t90 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t91 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadEngineData(t90, reader);
            MEM64(x24 + 0x90) = t91;
            IL2CPP_WRITE_BARRIER((x24 + 0x90), t91);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded engine data" /* string literal */, reader);
            t92 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerUnitFleetSettings(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded player unit fleet settings" /* string literal */, reader);
            t93 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerDefaultFleetSettings(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded player default fleet settings" /* string literal */, reader);
            t94 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitTractorerInfo(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.PrintStatus(x0, "Loaded unit tractorer info" /* string literal */, reader);
            L_1E126F0:
            return x24;
            L_1E12714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E1271C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12720:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E1272C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E1273C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E1274C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E12750:
            il2cpp_helper_0xB0EE7C(x8);
            L_1E12758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E12A38;
            L_1E12A00:
            il2cpp_helper_0xAF5570(x24);
            x24 = 0;
            goto L_1E12A14;
            L_1E12A14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            if (x24 == 0) goto L_1E12ACC;
            il2cpp_helper_0xAF5570(x24);
            L_1E12A38:
            if (x1 != 1) {
                x22 = x0;
                goto L_1E12A60;
            }
            t95 = __cxa_begin_catch(x0);
            t96 = __cxa_end_catch(t95);
            if (x23 != 0) {
                x0 = t96;
                x21 = 0;
                x22 = x0;
                x24 = MEM64(t95);
                goto L_1E11E60;
            }
            x0 = t96;
            x21 = 0;
            x22 = x0;
            x24 = MEM64(t95);
            goto L_1E11EC0;
            L_1E12A60:
            if (x23 == 0) {
                x24 = 0;
                goto L_1E12AC8;
            }
            x24 = 0;
            L_1E12A68:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1E12AA0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E12A88:
            if (MEM64(x10 - 0x8) == x1) goto L_1E12AB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E12A88;
            }
            L_1E12AA0:
            il2cpp_helper_0xB00148(x23);
            goto L_1E12ABC;
            L_1E12AB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E12ABC:
            t97 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E12AC8:
            if (x24 != 0) goto L_1E12AD4;
            L_1E12ACC:
            _Unwind_Resume(x22);
            L_1E12AD4:
            il2cpp_helper_0xAF5570(x24);
            if (x23 != 0) {
                x22 = x0;
                goto L_1E12A68;
            }
            x22 = x0;
            goto L_1E12AC8;
        }

        // RVA: 0x1E178A4 Offset: 0x1E178A4
        private void ReadUnitTractorerInfo(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A1C6) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E178F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTractorerDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem));
            *(0x3B0A1C6) = 1;
            L_1E178F4:
            if (reader == 0) goto L_1E17A24;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E17A08;
            x22 = t1;
            x27 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelTractorerDataItem>.Add()));
            L_1E17928:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == t3) goto L_1E17A00;
            if (t2 == 0) goto L_1E17A00;
            if (t3 == 0) goto L_1E17A00;
            if (savedGame == 0) {
                x0 = t3;
                goto L_1E17A24;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1E17A24;
            Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem.ctor(x0);
            MEM64(x0 + 0x10) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t3);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (MEM64(savedGame + 0xB0) == 0) goto L_1E17A24;
            MEM32(MEM64(savedGame + 0xB0) + 0x1C) = (MEM32(MEM64(savedGame + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0xB0) + 0x10) == 0) goto L_1E17A24;
            if (MEM64(MEM64(savedGame + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0xB0) + 0x10) + 0x18)) {
                x23 = MEM64(savedGame + 0xB0);
                x24 = x0;
                x9 = MEM64(x28);
                goto L_1E179E8;
            }
            MEM32(MEM64(savedGame + 0xB0) + 0x18) = (MEM64(MEM64(savedGame + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0xB0) + 0x10) + MEM64(MEM64(savedGame + 0xB0) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0xB0) + 0x10) + MEM64(MEM64(savedGame + 0xB0) + 0x18)) + 0x20), x0);
            goto L_1E17A00;
            L_1E179E8:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1E17A00:
            if (MEM64(MEM64(savedGame + 0xB0) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0xB0) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E17928;
            }
            L_1E17A08:
            return;
            L_1E17A24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E17840 Offset: 0x1E17840
        private void ReadPlayerDefaultFleetSettings(BinaryReader reader, SavedGame savedGame)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                goto L_1E178A0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), savedGame, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E17894;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerFleetSettingsCombined(this, reader);
            if (savedGame == 0) {
                x0 = t2;
                goto L_1E178A0;
            }
            MEM64(savedGame + 0xA8) = t2;
            IL2CPP_WRITE_BARRIER((savedGame + 0xA8), t2); // tail call
            return;
            L_1E17894:
            return;
            L_1E178A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E17680 Offset: 0x1E17680
        private void ReadPlayerUnitFleetSettings(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A1C7) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E176E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            *(0x3B0A1C7) = 1;
            L_1E176E4:
            if (savedGame == 0) goto L_1E1783C;
            if (MEM64(savedGame + 0xA0) != 0) {
                x19 = (savedGame + 0xA0);
                goto L_1E17728;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            if (x0 == 0) goto L_1E1783C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64((savedGame + 0xA0)) = x0;
            IL2CPP_WRITE_BARRIER((savedGame + 0xA0), x0);
            x19 = (savedGame + 0xA0);
            L_1E17728:
            if (reader == 0) goto L_1E1783C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E17824;
            x22 = t1;
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add()));
            L_1E1775C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1E1783C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerFleetSettingsCombined(this, reader);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1E1783C;
            }
            MEM32(MEM64(x19) + 0x1C) = (MEM32(MEM64(x19) + 0x1C) + 1);
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = MEM64(x19);
                goto L_1E1783C;
            }
            if (MEM64(MEM64(x19) + 0x18) >= MEM32(MEM64(MEM64(x19) + 0x10) + 0x18)) {
                x0 = MEM64(x19);
                x23 = x0;
                x9 = MEM64(x26);
                goto L_1E17808;
            }
            MEM32(MEM64(x19) + 0x18) = (MEM64(MEM64(x19) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19) + 0x10) + MEM64(MEM64(x19) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19) + 0x10) + MEM64(MEM64(x19) + 0x18)) + 0x20), x0);
            goto L_1E1781C;
            L_1E17808:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1E1781C:
            if (MEM64(MEM64(x19) + 0x18) != MEM32(MEM64(MEM64(x19) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E1775C;
            }
            L_1E17824:
            return;
            L_1E1783C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E17A28 Offset: 0x1E17A28
        private ModelPlayerFleetSettingsCombined ReadPlayerFleetSettingsCombined(BinaryReader reader)
        {
            if ((*(0x3B0A1C8) & 1) != 0) {
                x19 = this;
                x20 = reader;
                goto L_1E17A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            *(0x3B0A1C8) = 1;
            L_1E17A5C:
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadSectorTarget(this, reader);
            if (reader == 0) {
                x0 = t1;
                goto L_1E17B14;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFleetSettings(t2, reader);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerFleetSettingsItem(t3, reader);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            if (x0 == 0) goto L_1E17B14;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined.ctor(x0);
            MEM32(x0 + 0x20) = t2;
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            if (MEM64((x0 + 0x18)) == 0) {
                x0 = MEM64((x0 + 0x18));
                goto L_1E17B14;
            }
            MEM64(MEM64((x0 + 0x18)) + 0x38) = t4;
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x18)) + 0x38), t4);
            return x0;
            L_1E17B14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E17B18 Offset: 0x1E17B18
        private ModelSectorTarget ReadSectorTarget(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E17B6C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E17B5C;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, this.sectorsById, this.unitsById, this.fleetsById); // tail call
            L_1E17B5C:
            return 0;
            L_1E17B6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E17388 Offset: 0x1E17388
        private void ReadDitchedUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A1C9) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E173D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            *(0x3B0A1C9) = 1;
            L_1E173D8:
            if (reader == 0) goto L_1E174F8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E174DC;
            x22 = t1;
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            L_1E1740C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E174D4;
            if (savedGame == 0) {
                x0 = t3;
                goto L_1E174F8;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1E174F8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            MEM32((x0 + 0x10) + 0x8) = t3;
            if (MEM64(savedGame + 0x98) == 0) goto L_1E174F8;
            MEM32(MEM64(savedGame + 0x98) + 0x1C) = (MEM32(MEM64(savedGame + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x98) + 0x10) == 0) goto L_1E174F8;
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x23 = MEM64(savedGame + 0x98);
                x24 = x0;
                x9 = local_b0;
                goto L_1E174BC;
            }
            MEM32(MEM64(savedGame + 0x98) + 0x18) = (MEM64(MEM64(savedGame + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20), x0);
            goto L_1E174D4;
            L_1E174BC:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1E174D4:
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E1740C;
            }
            L_1E174DC:
            return;
            L_1E174F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E174FC Offset: 0x1E174FC
        private ModelEngineData ReadEngineData(BinaryReader reader)
        {
            if ((*(0x3B0A1CA) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
                goto L_1E17530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            *(0x3B0A1CA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            L_1E17530:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1767C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData.ctor(x0);
            if (reader == 0) goto L_1E1767C;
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
            L_1E1767C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E170B4 Offset: 0x1E170B4
        private void ReadTriggerGroups(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A1CB) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = savedGame;
                x20 = this;
                x21 = savedGame;
                goto L_1E17118;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            *(0x3B0A1CB) = 1;
            L_1E17118:
            if (reader == 0) goto L_1E17384;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E171E8;
            x0 = t1;
            x22 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            L_1E1714C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadTriggerGroup(x0, reader);
            if (savedGame == 0) {
                x0 = t2;
                goto L_1E17384;
            }
            if (MEM64(savedGame + 0x88) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1E17384;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x1C) = (MEM32(MEM64(savedGame + 0x88) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x88) + 0x10) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1E17384;
            }
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x0 = MEM64(savedGame + 0x88);
                x23 = t2;
                x9 = MEM64(x24);
                goto L_1E171B0;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x18) = (MEM64(MEM64(savedGame + 0x88) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20), t2);
            if (t2 != 0) {
                x23 = t2;
                goto L_1E171C8;
            }
            goto L_1E17384;
            L_1E171B0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            if (x23 == 0) goto L_1E17384;
            L_1E171C8:
            if (this.triggerGroupsById == 0) {
                x0 = this.triggerGroupsById;
                goto L_1E17384;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.triggerGroupsById, MEM32(x23 + 0x10), x23);
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E1714C;
            }
            L_1E171E8:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E1736C;
            x21 = t3;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            L_1E1721C:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) {
                x22 = t4;
                goto L_1E172C8;
            }
            x22 = t4;
            x23 = t5;
            L_1E17250:
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadTrigger(this, reader);
            if (x22 == 0) {
                x0 = t6;
                goto L_1E17384;
            }
            if (MEM64(x22 + 0x38) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1E17384;
            }
            MEM32(MEM64(x22 + 0x38) + 0x1C) = (MEM32(MEM64(x22 + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x38) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1E17384;
            }
            if (MEM64(MEM64(x22 + 0x38) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                x9 = MEM64(x25);
                goto L_1E172B0;
            }
            MEM32(MEM64(x22 + 0x38) + 0x18) = (MEM64(MEM64(x22 + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20), t6);
            goto L_1E172C0;
            L_1E172B0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E172C0:
            if (MEM64(MEM64(x22 + 0x38) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E17250;
            }
            L_1E172C8:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t7 < 1) goto L_1E17360;
            x23 = t7;
            L_1E172E8:
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadAction(this, reader);
            if (x22 == 0) {
                x0 = t8;
                goto L_1E17384;
            }
            if (MEM64(x22 + 0x40) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1E17384;
            }
            MEM32(MEM64(x22 + 0x40) + 0x1C) = (MEM32(MEM64(x22 + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x40) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1E17384;
            }
            if (MEM64(MEM64(x22 + 0x40) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                x9 = MEM64(x26);
                goto L_1E17348;
            }
            MEM32(MEM64(x22 + 0x40) + 0x18) = (MEM64(MEM64(x22 + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20) = t8;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20), t8);
            goto L_1E17358;
            L_1E17348:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E17358:
            if (MEM64(MEM64(x22 + 0x40) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E172E8;
            }
            L_1E17360:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1E1721C;
            }
            L_1E1736C:
            return;
            L_1E17384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E17DBC Offset: 0x1E17DBC
        private ModelTriggerGroup ReadTriggerGroup(BinaryReader reader)
        {
            if ((*(0x3B0A1CC) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
                goto L_1E17DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            *(0x3B0A1CC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            L_1E17DF0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E17EDC;
            Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup.ctor(x0);
            if (reader == 0) goto L_1E17EDC;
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
            L_1E17EDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E17EE0 Offset: 0x1E17EE0
        private ModelTrigger ReadTrigger(BinaryReader reader)
        {
            if ((*(0x3B0A1CD) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b0a000;
                x20 = reader;
                x21 = this;
                goto L_1E17F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            *(0x3B0A1CD) = 1;
            x19 = 0x3b0a000;
            L_1E17F2C:
            if (reader == 0) goto L_1E1809C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Triggers.TriggerUtils.CreateModelTrigger(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1E1809C;
            }
            MEM8(t2 + 0x10) = (t3 & 1);
            if (t1 == 0x64) {
                x19 = t2;
                goto L_1E1803C;
            }
            if (t1 == 0x32c8) {
                x19 = t2;
                goto L_1E17FEC;
            }
            if (t1 != 0x3e80) {
                x19 = t2;
                goto L_1E18088;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (MEM8(MEM64(t2) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                x19 = t2;
                goto L_1E180A0;
            }
            if (MEM64((MEM64(MEM64(t2) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                x19 = t2;
                goto L_1E180A0;
            }
            MEM64(t2 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((t2 + 0x18), t4);
            x19 = t2;
            goto L_1E18088;
            L_1E17FEC:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1E180A0;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1E180A0;
            }
            MEM8(x19 + 0x11) = (t5 & 1);
            goto L_1E18088;
            L_1E1803C:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1E180A0;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1E180A0;
            }
            MEM32(x19 + 0x14) = f0;
            L_1E18088:
            return x19;
            L_1E1809C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E180A0:
            il2cpp_helper_0xB0EE7C(x19);
        }

        // RVA: 0x1E180A8 Offset: 0x1E180A8
        private ModelAction ReadAction(BinaryReader reader)
        {
            if ((*(0x3B0A1CE) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b0a000;
                x20 = reader;
                x21 = this;
                goto L_1E18148;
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
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            *(0x3B0A1CE) = 1;
            x19 = 0x3b0a000;
            L_1E18148:
            if (reader == 0) goto L_1E18578;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Actions.ActionUtils.CreateModelAction(t1);
            if (t1 <= 0x1) {
                x19 = t2;
                x22 = t1;
                goto L_1E181D0;
            }
            if (t1 == 0x1) {
                x19 = t2;
                goto L_1E18398;
            }
            if (t1 == 0x1) {
                x19 = t2;
                goto L_1E18274;
            }
            if (t1 != 0x1) {
                x19 = t2;
                goto L_1E18564;
            }
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1E18578;
            }
            x0 = t3;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            x19 = t2;
            goto L_1E18354;
            L_1E181D0:
            if (x22 == 0x28a1) goto L_1E1847C;
            if (x22 == 0x1) goto L_1E18338;
            if (x22 != 0x1) goto L_1E18564;
            if (x19 == 0) goto L_1E18584;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1E1857C;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1E1857C;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(reader, this.missionObjectivesById);
            MEM64(x19 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x19 + 0x10) + 0x8) = (t5 & 1);
            goto L_1E18564;
            L_1E18274:
            if (x19 == 0) goto L_1E182AC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1E1857C;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1E1857C;
            }
            L_1E182AC:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t8 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(MEM64(x21 + 0x50), t6);
            if (t8 == 0) goto L_1E18564;
            if (MEM64(t8 + 0x60) == 0) {
                x0 = MEM64(t8 + 0x60);
                x20 = t7;
                goto L_1E18578;
            }
            if (t7 >= MEM32(MEM64(t8 + 0x60) + 0x18)) goto L_1E18564;
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(t8 + 0x60), t7);
            if (x19 == 0) {
                x0 = t9;
                x20 = t7;
                goto L_1E18578;
            }
            MEM64(x19 + 0x10) = t9;
            x0 = (x19 + 0x10);
            x1 = t9;
            goto L_1E18390;
            L_1E18338:
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMission(x20, MEM64(x21 + 0x50));
            if (x19 == 0) {
                x0 = t10;
                goto L_1E18578;
            }
            x0 = t10;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            L_1E18354:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x10) + 0x12C)) {
                x1 = MEM64(x10);
                goto L_1E1857C;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x10) + 0x12C)) - 0x8) != MEM64(x10)) {
                x1 = MEM64(x10);
                goto L_1E1857C;
            }
            MEM64(x19 + 0x10) = x0;
            x0 = (x19 + 0x10);
            x1 = x0;
            L_1E18390:
            IL2CPP_WRITE_BARRIER(x0, x1);
            goto L_1E18564;
            L_1E18398:
            if (x19 == 0) goto L_1E183D0;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1E1857C;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1E1857C;
            }
            L_1E183D0:
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x228))(x20, MEM64(MEM64(x20) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t11 < 1) goto L_1E18564;
            x22 = t11;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1E183F8:
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            if (t12 == 0) goto L_1E18470;
            if (x19 == 0) {
                x0 = t12;
                goto L_1E18578;
            }
            if (MEM64(x19 + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                goto L_1E18578;
            }
            MEM32(MEM64(x19 + 0x10) + 0x1C) = (MEM32(MEM64(x19 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                goto L_1E18578;
            }
            if (MEM64(MEM64(x19 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                x9 = MEM64(x23);
                goto L_1E18460;
            }
            MEM32(MEM64(x19 + 0x10) + 0x18) = (MEM64(MEM64(x19 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20) = t12;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20), t12);
            goto L_1E18470;
            L_1E18460:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E18470:
            if (MEM64(MEM64(x19 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E183F8;
            }
            goto L_1E18564;
            L_1E1847C:
            if (x19 == 0) goto L_1E184B4;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1E1857C;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1E1857C;
            }
            L_1E184B4:
            t13 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x298))(x20, MEM64(MEM64(x20) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (x19 == 0) {
                x0 = t13;
                goto L_1E18578;
            }
            MEM64(x19 + 0x18) = t13;
            IL2CPP_WRITE_BARRIER((x19 + 0x18), t13);
            t14 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x298))(x20, MEM64(MEM64(x20) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x19 + 0x30) = t14;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t14);
            t15 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x298))(x20, MEM64(MEM64(x20) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x19 + 0x28) = t15;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), t15);
            t16 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x298))(x20, MEM64(MEM64(x20) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x19 + 0x20) = t16;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), t16);
            t17 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1C8))(x20, MEM64(MEM64(x20) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x19 + 0x20) - 0x10) = (t17 & 1);
            L_1E18564:
            return x19;
            L_1E18578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E1857C:
            il2cpp_helper_0xB0EE7C(x19);
            L_1E18584:
            t18 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            IL2CPP_THROW_NULL_REFERENCE(t18);
        }

        // RVA: 0x1E16FDC Offset: 0x1E16FDC
        private void ReadPersonCustomTitles(BinaryReader reader)
        {
            if ((*(0x3B0A1CF) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E17014;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            *(0x3B0A1CF) = 1;
            L_1E17014:
            if (reader == 0) goto L_1E170B0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E1709C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            L_1E17040:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t2);
            if (t4 == 0) goto L_1E17094;
            MEM64(t4 + 0x40) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x40), t3);
            L_1E17094:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E17040;
            }
            L_1E1709C:
            return;
            L_1E170B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E16E9C Offset: 0x1E16E9C
        private void ReadFleetOrderAvailableCredits(BinaryReader reader)
        {
            if ((*(0x3B0A1D0) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E16EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            *(0x3B0A1D0) = 1;
            L_1E16EF0:
            if (reader == 0) goto L_1E16FD8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E16FC0;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            L_1E16F24:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (((t3 >> 31) & 1) != 0) goto L_1E16FB8;
            if (t5 == 0) goto L_1E16FB8;
            if (MEM64(t5 + 0x68) == 0) {
                x0 = t5;
                goto L_1E16FD8;
            }
            if (MEM64(MEM64(t5 + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(t5 + 0x68) + 0x10);
                goto L_1E16FD8;
            }
            if (t3 >= MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) goto L_1E16FB8;
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(t5 + 0x68) + 0x10), t3);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E16FD8;
            }
            MEM32(t6 + 0x10) = t4;
            L_1E16FB8:
            if (t3 != MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E16F24;
            }
            L_1E16FC0:
            return;
            L_1E16FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E16C18 Offset: 0x1E16C18
        private void ReadUnitCargoCapacity(BinaryReader reader)
        {
            if ((*(0x3B0A1D1) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E16C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A1D1) = 1;
            L_1E16C50:
            if (reader == 0) goto L_1E16CE4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E16CD0;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E16C7C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E16CC8;
            if (MEM64(t2 + 0x80) == 0) goto L_1E16CC8;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x28) = 0;
            L_1E16CC8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E16C7C;
            }
            L_1E16CD0:
            return;
            L_1E16CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E16CE8 Offset: 0x1E16CE8
        private void ReadUnitScanRange(BinaryReader reader)
        {
            if ((*(0x3B0A1D2) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E16D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0A1D2) = 1;
            L_1E16D20:
            if (reader == 0) goto L_1E16DB8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E16DA4;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<int>..ctor()));
            L_1E16D4C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E16D9C;
            if (MEM64(t2 + 0x80) == 0) goto L_1E16D9C;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0x40) = 0;
            L_1E16D9C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E16D4C;
            }
            L_1E16DA4:
            return;
            L_1E16DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E16DBC Offset: 0x1E16DBC
        private void ReadInvulnerableUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E16E28;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E16E18;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1E16DF8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1E16E10;
            MEM8(t2 + 0x90) = x22;
            L_1E16E10:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E16DF8;
            }
            L_1E16E18:
            return;
            L_1E16E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E16E2C Offset: 0x1E16E2C
        private void ReadNoDestructionUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E16E98;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E16E88;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1E16E68:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1E16E80;
            MEM8(t2 + 0x91) = x22;
            L_1E16E80:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E16E68;
            }
            L_1E16E88:
            return;
            L_1E16E98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E16B50 Offset: 0x1E16B50
        private void ReadUnitMass(BinaryReader reader)
        {
            if ((*(0x3B0A1D3) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E16B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A1D3) = 1;
            L_1E16B88:
            if (reader == 0) goto L_1E16C14;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E16C00;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E16BB4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E16BF8;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(t2 + 0xC0) = 0;
            L_1E16BF8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E16BB4;
            }
            L_1E16C00:
            return;
            L_1E16C14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E138D4 Offset: 0x1E138D4
        private void ReadUnitsUnderConstruction(BinaryReader reader)
        {
            if ((*(0x3B0A1D4) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E13910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A1D4) = 1;
            L_1E13910:
            if (reader == 0) goto L_1E139C8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E139B0;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E1393C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1E139A8;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1E139C8;
            }
            MEM32(MEM64(t5 + 0x80) + 0x50) = (t3 & 0xff);
            MEM32(MEM64(t5 + 0x80) + 0x54) = f0;
            L_1E139A8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E1393C;
            }
            L_1E139B0:
            return;
            L_1E139C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E139CC Offset: 0x1E139CC
        private void ReadUnitTotalDamageReceived(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E13A4C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E13A3C;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E13A04:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E13A34;
            MEM32(t2 + 0x94) = f0;
            L_1E13A34:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E13A04;
            }
            L_1E13A3C:
            return;
            L_1E13A4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E16ACC Offset: 0x1E16ACC
        private void ReadCustomSectorAppearances(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E16B4C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E16B3C;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E16B04:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadCustomSectorAppearance(t2, reader);
            if (t2 == 0) goto L_1E16B34;
            MEM64(t2 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x88), t3);
            L_1E16B34:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E16B04;
            }
            L_1E16B3C:
            return;
            L_1E16B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E18598 Offset: 0x1E18598
        private ModelSectorAppearance ReadCustomSectorAppearance(BinaryReader reader)
        {
            if ((*(0x3B0A1D5) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
                goto L_1E185CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            *(0x3B0A1D5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            L_1E185CC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E186B8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance.ctor(x0);
            if (reader == 0) goto L_1E186B8;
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
            L_1E186B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E16970 Offset: 0x1E16970
        private void ReadPlayerFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B0A1D6) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E169B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B0A1D6) = 1;
            L_1E169B0:
            if (reader == 0) goto L_1E16AC8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E16AAC;
            x21 = t1;
            L_1E169DC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E16AA4;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E16AC8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1E16AC8;
            MEM64(MEM64(t2 + 0x60) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x60) + 0x38), x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1E16AC8;
            if (MEM64(MEM64(t2 + 0x60) + 0x38) == 0) goto L_1E16AC8;
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x10) = (t3 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x11) = (t4 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x12) = (t5 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x13) = (t6 & 1);
            L_1E16AA4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E169DC;
            }
            L_1E16AAC:
            return;
            L_1E16AC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E17CDC Offset: 0x1E17CDC
        private ModelPlayerFleetSettings ReadPlayerFleetSettingsItem(BinaryReader reader)
        {
            if ((*(0x3B0A1D7) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E17D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B0A1D7) = 1;
            L_1E17D0C:
            if (reader == 0) goto L_1E17DB8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            if (x0 == 0) goto L_1E17DB8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            MEM8(x0 + 0x10) = (t1 & 1);
            MEM8(x0 + 0x11) = (t2 & 1);
            MEM8(x0 + 0x12) = (t3 & 1);
            MEM8(x0 + 0x13) = (t4 & 1);
            return x0;
            L_1E17DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E168A0 Offset: 0x1E168A0
        private void ReadUnitCaptureCooldownTimes(BinaryReader reader)
        {
            if ((*(0x3B0A1D8) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E168D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0A1D8) = 1;
            L_1E168D8:
            if (reader == 0) goto L_1E1696C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E16958;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<double>..ctor()));
            L_1E16904:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E16950;
            if (MEM64(t2 + 0x80) == 0) goto L_1E16950;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x10) = 0;
            L_1E16950:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E16904;
            }
            L_1E16958:
            return;
            L_1E1696C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E165E4 Offset: 0x1E165E4
        private void ReadAutoTurretModuleData(BinaryReader reader)
        {
            if ((*(0x3B0A1D9) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E1661C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            *(0x3B0A1D9) = 1;
            L_1E1661C:
            if (reader == 0) goto L_1E166B4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E166A0;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            L_1E16648:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E16698;
            if (MEM64(t2 + 0x80) == 0) goto L_1E16698;
            local_8 = 0;
            System.Nullable<Int32Enum>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0xBC) = 0;
            L_1E16698:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E16648;
            }
            L_1E166A0:
            return;
            L_1E166B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E15120 Offset: 0x1E15120
        private void ReadNamedFleets(BinaryReader reader)
        {
            if ((*(0x3B0A1DA) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E15158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            *(0x3B0A1DA) = 1;
            L_1E15158:
            if (reader == 0) goto L_1E151F4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E151E0;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            L_1E15184:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (t4 == 0) goto L_1E151D8;
            MEM64(t4 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x18), t3);
            L_1E151D8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E15184;
            }
            L_1E151E0:
            return;
            L_1E151F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E135FC Offset: 0x1E135FC
        private void ReadUnitRadii(BinaryReader reader)
        {
            if ((*(0x3B0A1DB) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E13648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A1DB) = 1;
            L_1E13648:
            if (reader == 0) goto L_1E13704;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E136E8;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E1367C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) goto L_1E136E0;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x24));
            MEM64(t4 + 0xB8) = 0;
            L_1E136E0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E1367C;
            }
            L_1E136E8:
            return;
            L_1E13704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E164EC Offset: 0x1E164EC
        private ModelSeedOptions ReadSeedOptions(BinaryReader reader)
        {
            if ((*(0x3B0A1DC) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E16518;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            *(0x3B0A1DC) = 1;
            L_1E16518:
            if (reader == 0) goto L_1E165E0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E165CC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            if (x0 == 0) goto L_1E165E0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x25) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x24) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x1F) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x1D) = (t6 & 1);
            x20 = x0;
            goto L_1E165D0;
            L_1E165CC:
            x20 = 0;
            L_1E165D0:
            return x20;
            L_1E165E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1644C Offset: 0x1E1644C
        private IEnumerable<ModelMoon> ReadMoons(BinaryReader reader)
        {
            if ((*(0x3B0A1DD) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadMoons>d__42));
                goto L_1E16488;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadMoons>d__42));
            *(0x3B0A1DD) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadMoons>d__42));
            L_1E16488:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E164E8;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E164E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E16208 Offset: 0x1E16208
        private ModelScenarioData ReadScenarioData(BinaryReader reader)
        {
            if ((*(0x3B0A1DE) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
                goto L_1E1625C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            *(0x3B0A1DE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            L_1E1625C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E16448;
            Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData.ctor(x0);
            if (reader == 0) goto L_1E16448;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            if ((t1 & 1) == 0) {
                x20 = x0;
                goto L_1E162AC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x10) = f0;
            x20 = x0;
            L_1E162AC:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1E16314;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            if (x0 == 0) goto L_1E16448;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner.ctor(x0);
            MEM64(x20 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x0);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x20)) == 0) {
                x0 = t4;
                goto L_1E16448;
            }
            MEM64(MEM64((x20 + 0x20)) + 0x10) = f0;
            L_1E16314:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) goto L_1E163A4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            if (x0 == 0) goto L_1E16448;
            Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData.ctor(x0);
            MEM64(x20 + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t6;
                goto L_1E16448;
            }
            MEM32(MEM64((x20 + 0x28)) + 0x10) = t6;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t7;
                goto L_1E16448;
            }
            MEM64(MEM64((x20 + 0x28)) + 0x18) = t7;
            IL2CPP_WRITE_BARRIER((MEM64((x20 + 0x28)) + 0x18), t7);
            L_1E163A4:
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x30) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x35) = (t9 & 1);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x34) = (t10 & 1);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x36) = (t11 & 1);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x38) = f0;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x3C) = f0;
            return x20;
            L_1E16448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E160D0 Offset: 0x1E160D0
        private void ReadAllFactionTransactions(BinaryReader reader)
        {
            if ((*(0x3B0A1DF) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E16108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            *(0x3B0A1DF) = 1;
            L_1E16108:
            if (reader == 0) goto L_1E16204;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E161F0;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            L_1E16138:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E161E4;
            x22 = t2;
            x23 = t3;
            L_1E1616C:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionTransaction(this, reader);
            if (x22 == 0) {
                x0 = t4;
                goto L_1E16204;
            }
            if (MEM64(x22 + 0xF0) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1E16204;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x1C) = (MEM32(MEM64(x22 + 0xF0) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xF0) + 0x10) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1E16204;
            }
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1E161CC;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x18) = (MEM64(MEM64(x22 + 0xF0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20), t4);
            goto L_1E161DC;
            L_1E161CC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E161DC:
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E1616C;
            }
            L_1E161E4:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1E16138;
            }
            L_1E161F0:
            return;
            L_1E16204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E186F0 Offset: 0x1E186F0
        private ModelFactionTransaction ReadFactionTransaction(BinaryReader reader)
        {
            if ((*(0x3B0A1E0) & 1) != 0) {
                x1 = reader;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
                goto L_1E18738;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0A1E0) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            L_1E18738:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E18898;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction.ctor(x0);
            if (reader == 0) goto L_1E18898;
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
                goto L_1E1887C;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t10);
            x19 = x0;
            x8 = 0;
            goto L_1E18880;
            L_1E1887C:
            x8 = 0;
            L_1E18880:
            MEM64(x19 + 0x40) = x8;
            return x19;
            L_1E18898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E15D88 Offset: 0x1E15D88
        private ModelPlayer ReadGamePlayer(BinaryReader reader)
        {
            if ((*(0x3B0A1E1) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
                goto L_1E15E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            *(0x3B0A1E1) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            L_1E15E04:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E160CC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer.ctor(x0);
            if (reader == 0) goto L_1E160CC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1E15EC4;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E15E48:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1E15EBC;
            if (MEM64(x21 + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1E160CC;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1E160CC;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1E15EAC;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E15EBC;
            L_1E15EAC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E15EBC:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E15E48;
            }
            L_1E15EC4:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E15F60;
            x22 = t3;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            L_1E15EEC:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerMessage(this, reader);
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t4;
                goto L_1E160CC;
            }
            MEM32(MEM64(x21 + 0x18) + 0x1C) = (MEM32(MEM64(x21 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x18) + 0x10) == 0) {
                x0 = t4;
                goto L_1E160CC;
            }
            if (MEM64(MEM64(x21 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x1 = t4;
                x23 = MEM64(x21 + 0x18);
                x9 = MEM64(x24);
                goto L_1E15F44;
            }
            MEM32(MEM64(x21 + 0x18) + 0x18) = (MEM64(MEM64(x21 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20), t4);
            goto L_1E15F58;
            L_1E15F44:
            System.Collections.Generic.List<object>.AddWithResize(x23, x1);
            L_1E15F58:
            if (MEM64(MEM64(x21 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E15EEC;
            }
            L_1E15F60:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) goto L_1E16048;
            x22 = t5;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            L_1E15F90:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E160CC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage.ctor(x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerMessage(this, reader);
            MEM64(x0 + 0x10) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t7);
            if (MEM64(x21 + 0x20) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1E160CC;
            }
            MEM32(MEM64(x21 + 0x20) + 0x1C) = (MEM32(MEM64(x21 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1E160CC;
            }
            if (MEM64(MEM64(x21 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x20);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1E1602C;
            }
            MEM32(MEM64(x21 + 0x20) + 0x18) = (MEM64(MEM64(x21 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20), x0);
            goto L_1E16040;
            L_1E1602C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1E16040:
            if (MEM64(MEM64(x21 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E15F90;
            }
            L_1E16048:
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerWaypointIfSet(this, reader);
            MEM64(x21 + 0x30) = t8;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t8);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t10 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.missionsById, t9);
            MEM64(x21 + 0x28) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), t10);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerStats(this, reader, x21);
            return x21;
            L_1E160CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E18B30 Offset: 0x1E18B30
        private void ReadPlayerStats(BinaryReader reader, ModelPlayer player)
        {
            if ((*(0x3B0A1E2) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = player;
                x20 = player;
                x21 = this;
                goto L_1E18B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            *(0x3B0A1E2) = 1;
            L_1E18B84:
            if (reader == 0) goto L_1E18CDC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x0 = t1;
                goto L_1E18C84;
            }
            if (player == 0) {
                x0 = t1;
                goto L_1E18CDC;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t1;
                goto L_1E18CDC;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) != 0) {
                x22 = t1;
                goto L_1E18BF8;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelSector>));
            if (x0 == 0) goto L_1E18CDC;
            System.Collections.Generic.List<object>.ctor(x0, 0x40);
            MEM64((MEM64(player + 0x40) + 0x10)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(player + 0x40) + 0x10), x0);
            x22 = t1;
            L_1E18BF8:
            x23 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1E18C00:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E18C7C;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t2;
                goto L_1E18CDC;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1E18CDC;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1E18CDC;
            }
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1E18C6C;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E18C7C;
            L_1E18C6C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E18C7C:
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E18C00;
            }
            L_1E18C84:
            if (player == 0) goto L_1E18CDC;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x248))(reader, MEM64(MEM64(reader) + 0x250), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t3;
                goto L_1E18CDC;
            }
            MEM64(MEM64(player + 0x40) + 0x18) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t4;
                goto L_1E18CDC;
            }
            MEM32(MEM64(player + 0x40) + 0x20) = t4;
            return;
            L_1E18CDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E18AE0 Offset: 0x1E18AE0
        private ModelPlayerWaypoint ReadPlayerWaypointIfSet(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E18B2C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E18B1C;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPlayerWaypoint(this, reader); // tail call
            L_1E18B1C:
            return 0;
            L_1E18B2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E18CE0 Offset: 0x1E18CE0
        public ModelPlayerWaypoint ReadPlayerWaypoint(BinaryReader reader)
        {
            if ((*(0x3B0A1E3) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
                goto L_1E18D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            *(0x3B0A1E3) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            L_1E18D1C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E18DB8;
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
            if (reader == 0) goto L_1E18DB8;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x30) = (t3 & 1);
            return x0;
            L_1E18DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1889C Offset: 0x1E1889C
        public ModelPlayerMessage ReadPlayerMessage(BinaryReader reader)
        {
            if ((*(0x3B0A1E4) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
                goto L_1E188D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            *(0x3B0A1E4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            L_1E188D8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E18ADC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage.ctor(x0);
            if (reader == 0) goto L_1E18ADC;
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
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x30) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t7);
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            MEM64(x0 + 0x78) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x78), t8);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64((x0 + 0x78) + 0x8) = f0;
            MEM64((x0 + 0x78) + 0x10) = f1;
            MEM32((x0 + 0x78) + 0x10) = f2;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x20 = x0;
                goto L_1E18A30;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = t10;
            x20 = x0;
            goto L_1E18AC8;
            L_1E18A30:
            MEM32(x20 + 0x38) = -1;
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x40) = t11;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t11);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x48) = t12;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t12);
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x50) = t13;
            IL2CPP_WRITE_BARRIER((x20 + 0x50), t13);
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x58) = t14;
            IL2CPP_WRITE_BARRIER((x20 + 0x58), t14);
            L_1E18AC8:
            return x20;
            L_1E18ADC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E15CE8 Offset: 0x1E15CE8
        private IEnumerable<ModelMission> ReadMissions(BinaryReader reader)
        {
            if ((*(0x3B0A1E5) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadMissions>d__51));
                goto L_1E15D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadMissions>d__51));
            *(0x3B0A1E5) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadMissions>d__51));
            L_1E15D24:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E15D84;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E15D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E15C48 Offset: 0x1E15C48
        private IEnumerable<ModelFleetSpawner> ReadFleetSpawners(BinaryReader reader)
        {
            if ((*(0x3B0A1E6) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadFleetSpawners>d__52));
                goto L_1E15C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadFleetSpawners>d__52));
            *(0x3B0A1E6) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadFleetSpawners>d__52));
            L_1E15C84:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E15CE4;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E15CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E15A10 Offset: 0x1E15A10
        private void ReadFactionMercenaryData(BinaryReader reader)
        {
            if ((*(0x3B0A1E7) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E15A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting mercenary faction {0} to have FactionAI" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info for faction {0}" /* string literal */);
            *(0x3B0A1E7) = 1;
            L_1E15A90:
            if (reader == 0) goto L_1E15C44;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E15C24;
            x21 = t1;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x27 = &slot("loading mercenary info" /* string literal */);
            x28 = &slot(typeof(int));
            L_1E15AD4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t5 == 0) {
                x22 = t2;
                goto L_1E15B98;
            }
            if (t6 == 0) {
                x22 = t2;
                x23 = t3;
                goto L_1E15BA4;
            }
            if (MEM64(t5 + 0xE0) == 0) {
                x22 = t2;
                goto L_1E15BEC;
            }
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E15C44;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo.ctor(x0);
            MEM64(x0 + 0x18) = f0;
            MEM64(x0 + 0x10) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t6);
            MEM64(MEM64(t5 + 0xE0) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0xE0) + 0x50), x0);
            goto L_1E15BE0;
            L_1E15B98:
            x0 = x22;
            x1 = MEM64(x27);
            goto L_1E15BD8;
            L_1E15BA4:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t7 = System.String.Format("loading mercenary info for faction {0}" /* string literal */, x0);
            x0 = x23;
            x1 = t7;
            L_1E15BD8:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1E15BE0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E15AD4;
            }
            goto L_1E15C24;
            L_1E15BEC:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t8 = System.String.Format("Expecting mercenary faction {0} to have FactionAI" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1E15BE0;
            L_1E15C24:
            return;
            L_1E15C44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E158C8 Offset: 0x1E158C8
        private void ReadFactionAIExcludedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A1E8) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E15900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B0A1E8) = 1;
            L_1E15900:
            if (reader == 0) goto L_1E15A0C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E159F8;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E15930:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E159EC;
            x22 = t2;
            x23 = t3;
            L_1E15964:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (x22 == 0) goto L_1E159E4;
            if (t4 == 0) goto L_1E159E4;
            if (MEM64(x22 + 0xE0) == 0) goto L_1E159E4;
            if (MEM64(MEM64(x22 + 0xE0) + 0x48) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1E15A0C;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1E15A0C;
            }
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1E159D4;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20), t4);
            goto L_1E159E4;
            L_1E159D4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E159E4:
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) != MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E15964;
            }
            L_1E159EC:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1E15930;
            }
            L_1E159F8:
            return;
            L_1E15A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E157DC Offset: 0x1E157DC
        private void ReadAllFactionAIsAndBountyBoards(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E158C4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E158B4;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E15814:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x22 = t2;
                goto L_1E15878;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.FactionAIReader.Read(reader, t4, this.sectorsById);
            if (t2 == 0) {
                x0 = t5;
                goto L_1E158C4;
            }
            MEM64(t2 + 0xE0) = t5;
            IL2CPP_WRITE_BARRIER((t2 + 0xE0), t5);
            x22 = t2;
            L_1E15878:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_1E158AC;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionBountyBoard(this, reader);
            if (x22 == 0) {
                x0 = t7;
                goto L_1E158C4;
            }
            MEM64(x22 + 0xE8) = t7;
            IL2CPP_WRITE_BARRIER((x22 + 0xE8), t7);
            L_1E158AC:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E15814;
            }
            L_1E158B4:
            return;
            L_1E158C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E18E24 Offset: 0x1E18E24
        private ModelFactionBountyBoard ReadFactionBountyBoard(BinaryReader reader)
        {
            if ((*(0x3B0A1E9) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
                goto L_1E18E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            *(0x3B0A1E9) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            L_1E18E6C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E18F38;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard.ctor(x0);
            if (reader == 0) goto L_1E18F38;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1E18F24;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            L_1E18EB0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionBountyBoardItem(this, reader);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t2;
                goto L_1E18F38;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1E18F38;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(x21 + 0x10);
                goto L_1E18F08;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E18F1C;
            L_1E18F08:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E18F1C:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E18EB0;
            }
            L_1E18F24:
            return x21;
            L_1E18F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E18F3C Offset: 0x1E18F3C
        private ModelFactionBountyBoardItem ReadFactionBountyBoardItem(BinaryReader reader)
        {
            if ((*(0x3B0A1EA) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
                goto L_1E18F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0A1EA) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            L_1E18F88:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E190AC;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadPerson(reader, this.peopleById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            if (reader == 0) goto L_1E190AC;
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
            if (f0 < 0) {
                x21 = x0;
                x8 = 0;
                x9 = 0;
                goto L_1E19070;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            x21 = x0;
            x8 = 0;
            x9 = 0;
            L_1E19070:
            MEM64(x21 + 0x40) = x9;
            MEM64(x21 + 0x48) = x8;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            MEM64(x21 + 0x50) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t7);
            return x21;
            L_1E190AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E156C8 Offset: 0x1E156C8
        private void ReadJobs(BinaryReader reader)
        {
            if ((*(0x3B0A1EB) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E156FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            *(0x3B0A1EB) = 1;
            L_1E156FC:
            if (reader == 0) goto L_1E157D8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E157C8;
            x21 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            L_1E15728:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.JobReader.Read(reader, t2, this.sectorsById, this.factionsById, this.unitsById);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E157D8;
            }
            if (MEM64(t3 + 0x30) == 0) goto L_1E157C0;
            if (MEM64(MEM64(t3 + 0x30) + 0xA8) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1E157D8;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) = (MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1E157D8;
            }
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                x9 = MEM64(x22);
                goto L_1E157B0;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) = (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20), t3);
            goto L_1E157C0;
            L_1E157B0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E157C0:
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) != MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E15728;
            }
            L_1E157C8:
            return;
            L_1E157D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E15578 Offset: 0x1E15578
        private void ReadFactionLeaders(BinaryReader reader)
        {
            if ((*(0x3B0A1EC) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E155CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction leaders" /* string literal */);
            *(0x3B0A1EC) = 1;
            L_1E155CC:
            if (reader == 0) goto L_1E156C4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E156AC;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            x27 = &slot("loading faction leaders" /* string literal */);
            L_1E15608:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t3);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E15680;
            }
            if (t5 == 0) {
                x23 = t3;
                goto L_1E15694;
            }
            MEM64(t4 + 0xD8) = t5;
            IL2CPP_WRITE_BARRIER((t4 + 0xD8), t5);
            goto L_1E156A4;
            L_1E15680:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x27));
            goto L_1E156A4;
            L_1E15694:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownPersonMessage(x23, MEM64(x27));
            L_1E156A4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E15608;
            }
            L_1E156AC:
            return;
            L_1E156C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E15410 Offset: 0x1E15410
        private void ReadNpcPilots(BinaryReader reader)
        {
            if ((*(0x3B0A1ED) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E15454;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            *(0x3B0A1ED) = 1;
            L_1E15454:
            if (reader == 0) goto L_1E15574;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E15560;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            L_1E15488:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadNpcPilot(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E15574;
            }
            if (MEM64(t2 + 0x20) == 0) {
                x22 = t2;
                goto L_1E154B0;
            }
            MEM64(MEM64(t2 + 0x20) + 0x78) = t2;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x20) + 0x78), t2);
            x22 = t2;
            L_1E154B0:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t3);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (MEM64((x22 + 0x10)) == 0) goto L_1E15558;
            if (MEM64(MEM64((x22 + 0x10)) + 0x78) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1E15574;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1E15574;
            }
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                x9 = MEM64(x25);
                goto L_1E15544;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) = (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20), x22);
            goto L_1E15558;
            L_1E15544:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E15558:
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E15488;
            }
            L_1E15560:
            return;
            L_1E15574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E190B0 Offset: 0x1E190B0
        private ModelNpcPilot ReadNpcPilot(BinaryReader reader)
        {
            if ((*(0x3B0A1EE) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
                goto L_1E190F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            *(0x3B0A1EE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            L_1E190F8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E19198;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot.ctor(x0);
            if (reader == 0) goto L_1E19198;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t1);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1E19198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E151F8 Offset: 0x1E151F8
        private IEnumerable<ModelPerson> ReadPeople(BinaryReader reader, out ModelPerson playerPerson)
        {
            if ((*(0x3B0A1EF) & 1) != 0) {
                x19 = playerPerson;
                x2 = playerPerson;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
                goto L_1E15258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPerson>));
            *(0x3B0A1EF) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
            L_1E15258:
            local_c = 0;
            MEM64(playerPerson) = 0;
            IL2CPP_WRITE_BARRIER(playerPerson, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E15368;
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            if (reader == 0) goto L_1E15368;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1E1534C;
            }
            x22 = x0;
            x23 = t1;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            L_1E152BC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPerson(this, reader, (sp + 12));
            if (0 == 0) {
                x0 = t2;
                x24 = t2;
                goto L_1E152E8;
            }
            MEM64(playerPerson) = t2;
            IL2CPP_WRITE_BARRIER(playerPerson, t2);
            x24 = t2;
            L_1E152E8:
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) goto L_1E15368;
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x9 = MEM64(x25);
                goto L_1E1532C;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x24);
            goto L_1E15344;
            L_1E1532C:
            System.Collections.Generic.List<object>.AddWithResize(x22, x24);
            L_1E15344:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E152BC;
            }
            L_1E1534C:
            return x22;
            L_1E15368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1919C Offset: 0x1E1919C
        private ModelPerson ReadPerson(BinaryReader reader, out bool isPlayer)
        {
            if ((*(0x3B0A1F0) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = isPlayer;
                x20 = isPlayer;
                x22 = this;
                goto L_1E19218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            IL2CPP_RUNTIME_CLASS_INIT("loading person id {0}" /* string literal */);
            *(0x3B0A1F0) = 1;
            L_1E19218:
            if (reader == 0) goto L_1E19614;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            if (x0 == 0) goto L_1E19614;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPerson.ctor(x0);
            MEM32(x0 + 0x20) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x21 = x0;
                x23 = t1;
                x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
                x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                x8 = MEM64(reader);
                goto L_1E192B4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            x21 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            goto L_1E192F8;
            L_1E192B4:
            t5 = INDIRECT_CALL(MEM64(x8 + 0x298))(reader, MEM64(x8 + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t5);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x38) = t6;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), t6);
            L_1E192F8:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x10) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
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
                goto L_1E19428;
            }
            if (t15 != 0) {
                x0 = t15;
                x22 = t15;
                goto L_1E19428;
            }
            local_c = x23;
            il2cpp_helper_0xB0EA88(typeof(int));
            t16 = System.String.Format("loading person id {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t14, t16);
            x22 = t15;
            goto L_1E1948C;
            L_1E19428:
            if (x22 == 0) goto L_1E1948C;
            if (MEM64(x22 + 0x80) == 0) goto L_1E19614;
            if (MEM64(MEM64(x22 + 0x80) + 0xB0) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1E19614;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1E19614;
            }
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                x9 = methodof(System.Collections.Generic.List<ModelPerson>.Add());
                goto L_1E19494;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20), x21);
            goto L_1E194A8;
            L_1E1948C:
            x24 = 1;
            goto L_1E194BC;
            L_1E19494:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1E194A8:
            MEM64(x21 + 0x68) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), x22);
            x24 = 0;
            L_1E194BC:
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((x24 & 1) != 0) goto L_1E194F8;
            if ((t17 & 1) == 0) goto L_1E194F8;
            if (x22 == 0) {
                x0 = t17;
                goto L_1E19614;
            }
            if (MEM64(x22 + 0x80) == 0) {
                x0 = MEM64(x22 + 0x80);
                goto L_1E19614;
            }
            MEM64(MEM64(x22 + 0x80) + 0xA8) = x21;
            IL2CPP_WRITE_BARRIER((MEM64(x22 + 0x80) + 0xA8), x21);
            MEM8(x21 + 0x70) = (t17 & 1);
            L_1E194F8:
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
            if ((t27 & 1) == 0) goto L_1E195F8;
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadNpcPilotSettings(reader);
            MEM64(x21 + 0x18) = t28;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), t28);
            L_1E195F8:
            return x21;
            L_1E19614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E19618 Offset: 0x1E19618
        private static ModelNpcPilotSettings ReadNpcPilotSettings(BinaryReader reader)
        {
            if ((*(0x3B0A1F1) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
                goto L_1E1964C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            *(0x3B0A1F1) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            L_1E1964C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E196D8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings.ctor(x0);
            if (reader == 0) goto L_1E196D8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1E196D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E14FF8 Offset: 0x1E14FF8
        private IEnumerable<ModelFleet> ReadFleets(BinaryReader reader)
        {
            if ((*(0x3B0A1F2) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E15044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleet>));
            *(0x3B0A1F2) = 1;
            L_1E15044:
            if (reader == 0) goto L_1E1511C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFleet>));
            if (x0 == 0) goto L_1E1511C;
            System.Collections.Generic.List<object>.ctor(x0);
            if (t1 < 1) {
                x22 = x0;
                goto L_1E15108;
            }
            x21 = t1;
            x22 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            L_1E1509C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFleet(this, reader);
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x0 = t2;
                goto L_1E1511C;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1E150EC;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), t2);
            goto L_1E15100;
            L_1E150EC:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1E15100:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E1509C;
            }
            L_1E15108:
            return x22;
            L_1E1511C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E196DC Offset: 0x1E196DC
        private ModelFleet ReadFleet(BinaryReader reader)
        {
            if ((*(0x3B0A1F3) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
                goto L_1E19730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            *(0x3B0A1F3) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            L_1E19730:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E19900;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleet.ctor(x0);
            if (reader == 0) goto L_1E19900;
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
                goto L_1E19890;
            }
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, this.sectorsById, this.unitsById, this.fleetsById);
            MEM64(x0 + 0x50) = t10;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), t10);
            x20 = x0;
            L_1E19890:
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x58) = (t11 & 1);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x84) = t12;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) goto L_1E198EC;
            t14 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFleetSettings(t13, reader);
            MEM64(x20 + 0x60) = t14;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t14);
            L_1E198EC:
            return x20;
            L_1E19900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1536C Offset: 0x1E1536C
        private void ReadFleetOrders(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E1540C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E153F8;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E153A8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E1540C;
            }
            local_0 = this.passengerGroupsById;
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadOrders(reader, MEM32(t2 + 0x10), this.factionsById, this.sectorsById, this.unitsById, this.fleetsById, this.patrolPathsById, this.peopleById);
            MEM64(t2 + 0x68) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x68), t3);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E153A8;
            }
            L_1E153F8:
            return;
            L_1E1540C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E17B70 Offset: 0x1E17B70
        private ModelFleetSettings ReadFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B0A1F4) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
                goto L_1E17BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            *(0x3B0A1F4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            L_1E17BA4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E17CD8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings.ctor(x0);
            if (reader == 0) goto L_1E17CD8;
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
            L_1E17CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E14BD0 Offset: 0x1E14BD0
        private void ReadHangars(BinaryReader reader)
        {
            if ((*(0x3B0A1F5) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x20 = this;
                x21 = reader;
                goto L_1E14C98;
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
            *(0x3B0A1F5) = 1;
            L_1E14C98:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (reader == 0) goto L_1E14FB4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_4 = t1;
            if (t1 < 1) goto L_1E14F94;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = 0;
            L_1E14CD8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadHangerItems(t2, reader);
            t4 = System.Linq.Enumerable.ToList<ValueTuple<int, int>>(t3);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) {
                x22 = t2;
                goto L_1E14F6C;
            }
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                x23 = t5;
                goto L_1E14FB4;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0xA0) != 0) {
                x0 = t5;
                x19 = reader;
                x22 = t2;
                x23 = t5;
                x24 = t4;
                goto L_1E14D6C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData));
            if (x0 == 0) {
                x23 = t5;
                goto L_1E14FB4;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0xA0)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0xA0), x0);
            x22 = t2;
            x23 = t5;
            x24 = t4;
            L_1E14D6C:
            if (x24 == 0) goto L_1E14FB4;
            t6 = System.Collections.Generic.List<ValueTuple<int, int>>.GetEnumerator(x24);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1E14D98:
            t7 = System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1E14EC8;
            }
            if (((x24 >> 31) & 1) != 0) {
                x0 = t7;
                goto L_1E14D98;
            }
            t8 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t8 == 0) goto L_1E14E68;
            if (MEM64(x23 + 0x80) == 0) {
                x0 = t8;
                goto L_1E14EE4;
            }
            if (MEM64(MEM64(x23 + 0x80) + 0xA0) == 0) {
                x0 = t8;
                goto L_1E14F04;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem));
            if (x0 == 0) goto L_1E14EFC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem.ctor(x0);
            MEM64(x0 + 0x10) = t8;
            MEM32((x0 + 0x10) + 0x8) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t8);
            if (MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) == 0) goto L_1E14EEC;
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) == 0) goto L_1E14EF4;
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10);
                x25 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>.Add());
                goto L_1E14EAC;
            }
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E14D98;
            L_1E14E68:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(typeof(int));
            t9 = System.String.Format("loading hangars. Unknown docked unit inside unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t9);
            goto L_1E14D98;
            L_1E14EAC:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            goto L_1E14D98;
            L_1E14EC8:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            goto L_1E14F84;
            L_1E14EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E14FB4;
            L_1E14EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E14FB4;
            L_1E14EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E14FB4;
            L_1E14EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E14FB4;
            L_1E14F04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E14FB4;
            L_1E14F6C:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, "loading hangars. Unknown hangar unit." /* string literal */);
            L_1E14F84:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1E14CD8;
            }
            L_1E14F94:
            return;
            L_1E14FB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x24 = 0;
            goto L_1E14FCC;
            L_1E14FCC:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            if (x24 != 0) goto L_1E14FEC;
            _Unwind_Resume(x23);
            L_1E14FEC:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E19CF8 Offset: 0x1E19CF8
        private IEnumerable<ValueTuple<int, int>> ReadHangerItems(BinaryReader reader)
        {
            if ((*(0x3B0A1F6) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadHangerItems>d__70));
                goto L_1E19D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadHangerItems>d__70));
            *(0x3B0A1F6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadHangerItems>d__70));
            L_1E19D2C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E19D78;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x1C) = t1;
            MEM64(x0 + 0x28) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), reader);
            return x0;
            L_1E19D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E14AD4 Offset: 0x1E14AD4
        private void ReadWormholes(BinaryReader reader)
        {
            if ((*(0x3B0A1F7) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E14B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data" /* string literal */);
            *(0x3B0A1F7) = 1;
            L_1E14B18:
            if (reader == 0) goto L_1E14BCC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E14BB8;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot("loading wormhole data" /* string literal */);
            L_1E14B4C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadWormholeData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E14BA0;
            }
            MEM64(t4 + 0xA0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xA0), t3);
            goto L_1E14BB0;
            L_1E14BA0:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, MEM64(x25));
            L_1E14BB0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E14B4C;
            }
            L_1E14BB8:
            return;
            L_1E14BCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E19DB0 Offset: 0x1E19DB0
        private ModelUnitWormholeData ReadWormholeData(BinaryReader reader, int unitId)
        {
            if ((*(0x3B0A1F8) & 1) != 0) {
                x1 = reader;
                x19 = unitId;
                x2 = unitId;
                x21 = this;
                x22 = reader;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
                goto L_1E19E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */);
            *(0x3B0A1F8) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            L_1E19E34:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E19FE0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData.ctor(x0);
            if (reader == 0) goto L_1E19FE0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                x25 = &slot(typeof(int));
                x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
                goto L_1E19EEC;
            }
            local_c = unitId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading wormhole data for unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t1, t3);
            x20 = x0;
            x25 = &slot(typeof(int));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            L_1E19EEC:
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
            if (MEM8(x20 + 0x18) == 0) goto L_1E19FC4;
            if (MEM64((x20 + 0x40)) != 0) goto L_1E19FC4;
            local_8 = unitId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t8 = System.String.Format("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.MissingSectorMessage(t8);
            L_1E19FC4:
            return x20;
            L_1E19FE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E149A4 Offset: 0x1E149A4
        private void ReadPassengerGroups(BinaryReader reader)
        {
            if ((*(0x3B0A1F9) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E149E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            *(0x3B0A1F9) = 1;
            L_1E149E8:
            if (reader == 0) goto L_1E14AD0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E14ABC;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            L_1E14A1C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadPassengerGroup(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E14AD0;
            }
            if (MEM64(t2 + 0x18) == 0) goto L_1E14AB4;
            if (MEM64(MEM64(t2 + 0x18) + 0x98) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1E14AD0;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) = (MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1E14AD0;
            }
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                x22 = t2;
                x9 = MEM64(x23);
                goto L_1E14A88;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) = (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20), t2);
            x22 = t2;
            goto L_1E14A9C;
            L_1E14A88:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E14A9C:
            if (this.passengerGroupsById == 0) {
                x0 = this.passengerGroupsById;
                goto L_1E14AD0;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.passengerGroupsById, MEM32(x22 + 0x10), x22);
            L_1E14AB4:
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) != MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E14A1C;
            }
            L_1E14ABC:
            return;
            L_1E14AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E19FE4 Offset: 0x1E19FE4
        private ModelPassengerGroup ReadPassengerGroup(BinaryReader reader)
        {
            il2cpp_helper_0x1E2D6EC(this); // tail call
            return x0;
        }

        // RVA: 0x1E148A8 Offset: 0x1E148A8
        private void ReadAllFactionIntel(BinaryReader reader)
        {
            if ((*(0x3B0A1FB) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E148EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel" /* string literal */);
            *(0x3B0A1FB) = 1;
            L_1E148EC:
            if (reader == 0) goto L_1E149A0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E1498C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading intel" /* string literal */);
            L_1E14920:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionIntel(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E14974;
            }
            MEM64(t4 + 0xB8) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB8), t3);
            goto L_1E14984;
            L_1E14974:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1E14984:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E14920;
            }
            L_1E1498C:
            return;
            L_1E149A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1A17C Offset: 0x1E1A17C
        private ModelFactionIntel ReadFactionIntel(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A1FC) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
                goto L_1E1A214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel for faction {0}" /* string literal */);
            *(0x3B0A1FC) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            L_1E1A214:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E1A54C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel.ctor(x0);
            if (reader == 0) goto L_1E1A54C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                x23 = t2;
                x25 = &slot(typeof(int));
                x26 = &slot("loading intel for faction {0}" /* string literal */);
                goto L_1E1A354;
            }
            x22 = x0;
            x23 = t2;
            x24 = t1;
            x25 = &slot(typeof(int));
            x26 = &slot("loading intel for faction {0}" /* string literal */);
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1E1A288:
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, x23);
            if (t3 == 0) goto L_1E1A2EC;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1E1A54C;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1E1A54C;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                x9 = MEM64(x28);
                goto L_1E1A324;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t3);
            goto L_1E1A334;
            L_1E1A2EC:
            local_1c = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t4 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(x23, t4);
            goto L_1E1A334;
            L_1E1A324:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E1A334:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = t5;
                x24 = (x24 - 1);
                goto L_1E1A288;
            }
            x23 = t5;
            L_1E1A354:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x23 < 1) {
                x24 = t6;
                x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                x28 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
                goto L_1E1A450;
            }
            x24 = t6;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E1A384:
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t7 == 0) goto L_1E1A3E8;
            if (MEM64(x22 + 0x18) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1E1A54C;
            }
            MEM32(MEM64(x22 + 0x18) + 0x1C) = (MEM32(MEM64(x22 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x18) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1E1A54C;
            }
            if (MEM64(MEM64(x22 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                x9 = MEM64(x28);
                goto L_1E1A420;
            }
            MEM32(MEM64(x22 + 0x18) + 0x18) = (MEM64(MEM64(x22 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20), t7);
            goto L_1E1A430;
            L_1E1A3E8:
            local_18 = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t8 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t8);
            goto L_1E1A430;
            L_1E1A420:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E1A430:
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                x24 = t9;
                goto L_1E1A384;
            }
            x24 = t9;
            L_1E1A450:
            if (x24 < 1) goto L_1E1A528;
            L_1E1A458:
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t11 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t10);
            if (t11 == 0) {
                x23 = t10;
                goto L_1E1A4D8;
            }
            if (MEM64(x22 + 0x20) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1E1A54C;
            }
            MEM32(MEM64(x22 + 0x20) + 0x1C) = (MEM32(MEM64(x22 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1E1A54C;
            }
            if (MEM64(MEM64(x22 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                x9 = MEM64(x28);
                goto L_1E1A510;
            }
            MEM32(MEM64(x22 + 0x20) + 0x18) = (MEM64(MEM64(x22 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20) = t11;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20), t11);
            goto L_1E1A520;
            L_1E1A4D8:
            local_c = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t12 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x23, t12);
            goto L_1E1A520;
            L_1E1A510:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E1A520:
            if (MEM64(MEM64(x22 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x24 = (x24 - 1);
                goto L_1E1A458;
            }
            L_1E1A528:
            return x22;
            L_1E1A54C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E14774 Offset: 0x1E14774
        private void ReadAllUnitHealthDatas(BinaryReader reader)
        {
            if ((*(0x3B0A1FD) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E147C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading health data for unit {0}" /* string literal */);
            *(0x3B0A1FD) = 1;
            L_1E147C8:
            if (reader == 0) goto L_1E148A4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E1488C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading health data for unit {0}" /* string literal */);
            L_1E14804:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E14850;
            }
            MEM64(t4 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x88), t3);
            goto L_1E14884;
            L_1E14850:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E14884:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E14804;
            }
            L_1E1488C:
            return;
            L_1E148A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1A550 Offset: 0x1E1A550
        private ModelUnitHealthData ReadUnitHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A1FE) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
                goto L_1E1A584;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            *(0x3B0A1FE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            L_1E1A584:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1A5E0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData.ctor(x0);
            if (reader == 0) goto L_1E1A5E0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x10) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            return x0;
            L_1E1A5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E14640 Offset: 0x1E14640
        private void ReadActiveUnits(BinaryReader reader)
        {
            if ((*(0x3B0A1FF) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E14694;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading active data for unit {0}" /* string literal */);
            *(0x3B0A1FF) = 1;
            L_1E14694:
            if (reader == 0) goto L_1E14770;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E14758;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading active data for unit {0}" /* string literal */);
            L_1E146D0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadActiveUnitData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E1471C;
            }
            MEM64(t4 + 0xB0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB0), t3);
            goto L_1E14750;
            L_1E1471C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E14750:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E146D0;
            }
            L_1E14758:
            return;
            L_1E14770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1A5E4 Offset: 0x1E1A5E4
        private ModelUnitActiveData ReadActiveUnitData(BinaryReader reader)
        {
            if ((*(0x3B0A200) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
                goto L_1E1A618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            *(0x3B0A200) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            L_1E1A618:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1A670;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            if (reader == 0) {
                x0 = t1;
                goto L_1E1A670;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = f0;
            return x0;
            L_1E1A670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E14504 Offset: 0x1E14504
        private void ReadAllUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A201) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E14558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading component heatlh data for unit {0}" /* string literal */);
            *(0x3B0A201) = 1;
            L_1E14558:
            if (reader == 0) goto L_1E1463C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E14624;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading component heatlh data for unit {0}" /* string literal */);
            L_1E14594:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitComponentHealthData(t3, reader);
            if (t3 == 0) {
                x22 = t2;
                goto L_1E145E8;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x1 = t4;
                x22 = t2;
                goto L_1E145E8;
            }
            MEM64(MEM64(t3 + 0x80) + 0x98) = t4;
            IL2CPP_WRITE_BARRIER((MEM64(t3 + 0x80) + 0x98), t4);
            goto L_1E1461C;
            L_1E145E8:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E1461C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E14594;
            }
            L_1E14624:
            return;
            L_1E1463C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1A674 Offset: 0x1E1A674
        private ModelComponentUnitComponentHealthData ReadUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A202) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
                goto L_1E1A6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            *(0x3B0A202) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            L_1E1A6C8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1A7E0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData.ctor(x0);
            if (reader == 0) goto L_1E1A7E0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E1A7C8;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            L_1E1A714:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E1A7E0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E1A7E0;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E1A7E0;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1E1A7AC;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E1A7C0;
            L_1E1A7AC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E1A7C0:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E1A714;
            }
            L_1E1A7C8:
            return x20;
            L_1E1A7E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E143B0 Offset: 0x1E143B0
        private void ReadAllShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A203) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E14408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading shield health data for unit {0}" /* string literal */);
            *(0x3B0A203) = 1;
            L_1E14408:
            if (reader == 0) goto L_1E14500;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E144E4;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading shield health data for unit {0}" /* string literal */);
            L_1E14448:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadShieldHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1E144A8;
            }
            if ((t4 == 0 ? x24 : t4) == 0) {
                x0 = t4;
                goto L_1E14500;
            }
            if (MEM64((t4 == 0 ? x24 : t4) + 0x80) == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1E144A8;
            }
            MEM64(MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90) = t3;
            IL2CPP_WRITE_BARRIER((MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90), t3);
            x24 = (t4 == 0 ? x24 : t4);
            goto L_1E144DC;
            L_1E144A8:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E144DC:
            if (t4 != 0) {
                x21 = (x21 - 1);
                goto L_1E14448;
            }
            L_1E144E4:
            return;
            L_1E14500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1A7E4 Offset: 0x1E1A7E4
        private ModelComponentUnitShieldHealthData ReadShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A204) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E1A830;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            *(0x3B0A204) = 1;
            L_1E1A830:
            if (reader == 0) goto L_1E1A950;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            if (x0 == 0) goto L_1E1A950;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData.ctor(x0);
            if (cond_EQ) {
                x20 = x0;
                goto L_1E1A938;
            }
            x20 = x0;
            x22 = (t1 & 0xff);
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            L_1E1A884:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E1A950;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = (t2 & 0xff);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E1A950;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E1A950;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x21 = x0;
                x9 = MEM64(x24);
                goto L_1E1A91C;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E1A930;
            L_1E1A91C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1E1A930:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E1A884;
            }
            L_1E1A938:
            return x20;
            L_1E1A950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E14254 Offset: 0x1E14254
        private void ReadComponentUnitCargo(BinaryReader reader)
        {
            if ((*(0x3B0A205) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E142AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cargo data for unit {0}" /* string literal */);
            *(0x3B0A205) = 1;
            L_1E142AC:
            if (reader == 0) goto L_1E143AC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E14390;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading cargo data for unit {0}" /* string literal */);
            L_1E142EC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x0 = t3;
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1E1434C;
            }
            if ((t3 == 0 ? x24 : t3) == 0) {
                x0 = t3;
                goto L_1E143AC;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadComponentUnitCargoData(t3, reader);
            if (MEM64((t3 == 0 ? x24 : t3) + 0x80) == 0) {
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1E14354;
            }
            MEM64(MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88) = t4;
            IL2CPP_WRITE_BARRIER((MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88), t4);
            x24 = (t3 == 0 ? x24 : t3);
            goto L_1E14388;
            L_1E1434C:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadComponentUnitCargoData(x0, reader);
            L_1E14354:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E14388:
            if (t3 != 0) {
                x21 = (x21 - 1);
                goto L_1E142EC;
            }
            L_1E14390:
            return;
            L_1E143AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1A954 Offset: 0x1E1A954
        private ModelComponentUnitCargoData ReadComponentUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B0A206) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
                goto L_1E1A998;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            *(0x3B0A206) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            L_1E1A998:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1AA64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1E1AA64;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E1AA50;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            L_1E1A9DC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.ComponentUnitCargoDataItemReader.Read(reader);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t2;
                goto L_1E1AA64;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1E1AA64;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x22 = MEM64(x20 + 0x10);
                x9 = MEM64(x23);
                goto L_1E1AA34;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E1AA48;
            L_1E1AA34:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1E1AA48:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E1A9DC;
            }
            L_1E1AA50:
            return x20;
            L_1E1AA64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E140DC Offset: 0x1E140DC
        private void ReadUnitEngineThrottles(BinaryReader reader)
        {
            if ((*(0x3B0A207) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E14144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading engine throttle data for unit {0}" /* string literal */);
            *(0x3B0A207) = 1;
            L_1E14144:
            if (reader == 0) goto L_1E14250;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E14230;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading engine throttle data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E14188:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E141F4;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1E141F4;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x80) = 0;
            goto L_1E14228;
            L_1E141F4:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E14228:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E14188;
            }
            L_1E14230:
            return;
            L_1E14250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E13EF4 Offset: 0x1E13EF4
        private void ReadPoweredDownComponents(BinaryReader reader)
        {
            if ((*(0x3B0A208) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E13F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading powered-down component data for unit {0}" /* string literal */);
            *(0x3B0A208) = 1;
            L_1E13F5C:
            if (reader == 0) goto L_1E140D8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E140B8;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading powered-down component data for unit {0}" /* string literal */);
            L_1E13FA4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1E140AC;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1E13FF4:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1E1405C;
            if (MEM64(x24 + 0x80) == 0) goto L_1E1405C;
            if (MEM64(MEM64(x24 + 0x80) + 0x70) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1E140D8;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1E140D8;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                x9 = local_b0;
                goto L_1E14094;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18)) + 0x20) = t5;
            goto L_1E140A4;
            L_1E1405C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1E140A4;
            L_1E14094:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1E140A4:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E13FF4;
            }
            L_1E140AC:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1E13FA4;
            }
            L_1E140B8:
            return;
            L_1E140D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E166B8 Offset: 0x1E166B8
        private void ReadAutoFireComponents(BinaryReader reader)
        {
            if ((*(0x3B0A209) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E16720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading auto-fire component data for unit {0}" /* string literal */);
            *(0x3B0A209) = 1;
            L_1E16720:
            if (reader == 0) goto L_1E1689C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E1687C;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading auto-fire component data for unit {0}" /* string literal */);
            L_1E16768:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1E16870;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1E167B8:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1E16820;
            if (MEM64(x24 + 0x80) == 0) goto L_1E16820;
            if (MEM64(MEM64(x24 + 0x80) + 0x78) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1E1689C;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1E1689C;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                x9 = local_b0;
                goto L_1E16858;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18)) + 0x20) = t5;
            goto L_1E16868;
            L_1E16820:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1E16868;
            L_1E16858:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1E16868:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E167B8;
            }
            L_1E16870:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1E16768;
            }
            L_1E1687C:
            return;
            L_1E1689C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E13DC8 Offset: 0x1E13DC8
        private void ReadCloakedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A20A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E13E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cloak state data for unit {0}" /* string literal */);
            *(0x3B0A20A) = 1;
            L_1E13E1C:
            if (reader == 0) goto L_1E13EF0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E13ED8;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading cloak state data for unit {0}" /* string literal */);
            x26 = 1;
            L_1E13E5C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x22 = t2;
                goto L_1E13E9C;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x22 = t2;
                goto L_1E13E9C;
            }
            MEM8(MEM64(t3 + 0x80) + 0x68) = x26;
            goto L_1E13ED0;
            L_1E13E9C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t4 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t4);
            L_1E13ED0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E13E5C;
            }
            L_1E13ED8:
            return;
            L_1E13EF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E13C50 Offset: 0x1E13C50
        private void ReadUnitCapacitorCharges(BinaryReader reader)
        {
            if ((*(0x3B0A20B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E13CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading capacitor charge data for unit {0}" /* string literal */);
            *(0x3B0A20B) = 1;
            L_1E13CB8:
            if (reader == 0) goto L_1E13DC4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E13DA4;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading capacitor charge data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E13CFC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E13D68;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1E13D68;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x60) = 0;
            goto L_1E13D9C;
            L_1E13D68:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E13D9C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E13CFC;
            }
            L_1E13DA4:
            return;
            L_1E13DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E13A50 Offset: 0x1E13A50
        private void ReadModdedComponents(BinaryReader reader)
        {
            if ((*(0x3B0A20C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E13AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            *(0x3B0A20C) = 1;
            L_1E13AB4:
            if (reader == 0) goto L_1E13C4C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E13C30;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            L_1E13AF0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1E13C28;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1E13C4C;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0x58) != 0) {
                x0 = t5;
                x22 = t3;
                x23 = t4;
                x8 = MEM64(t5 + 0x80);
                goto L_1E13BA0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            if (x0 == 0) goto L_1E13C4C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0x58)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0x58), x0);
            if (MEM64(t5 + 0x80) == 0) goto L_1E13C4C;
            x22 = t3;
            x23 = t4;
            x8 = MEM64(t5 + 0x80);
            L_1E13BA0:
            if (MEM64(x8 + 0x58) == 0) goto L_1E13C4C;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E13C4C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem.ctor(x0);
            MEM32(x0 + 0x10) = x22;
            MEM32(x0 + 0x14) = x23;
            if (MEM64(MEM64(x8 + 0x58) + 0x10) == 0) goto L_1E13C4C;
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) == 0) goto L_1E13C4C;
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(x8 + 0x58) + 0x10);
                x25 = x0;
                x9 = MEM64(x28);
                goto L_1E13C10;
            }
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E13C28;
            L_1E13C10:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1E13C28:
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E13AF0;
            }
            L_1E13C30:
            return;
            L_1E13C4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1380C Offset: 0x1E1380C
        private void ReadAllComponentUnits(BinaryReader reader)
        {
            if ((*(0x3B0A20D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E13840;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A20D) = 1;
            L_1E13840:
            if (reader == 0) goto L_1E138D0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E138C0;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E1386C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadComponentUnitData(this, reader);
            if (t3 == 0) {
                x0 = t4;
                goto L_1E138D0;
            }
            MEM64(t3 + 0x80) = t4;
            IL2CPP_WRITE_BARRIER((t3 + 0x80), t4);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E1386C;
            }
            L_1E138C0:
            return;
            L_1E138D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1AA68 Offset: 0x1E1AA68
        private ModelComponentUnitData ReadComponentUnitData(BinaryReader reader)
        {
            if ((*(0x3B0A20E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
                goto L_1E1AA9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            *(0x3B0A20E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            L_1E1AA9C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1AB38;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData.ctor(x0);
            if (reader == 0) goto L_1E1AB38;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0xB8) = t1;
            if (t1 != 1) {
                x20 = x0;
                goto L_1E1AAFC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            x20 = x0;
            L_1E1AAFC:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1E1AB28;
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadComponentUnitFactoryData(t3, reader);
            MEM64(x20 + 0x48) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t4);
            L_1E1AB28:
            return x20;
            L_1E1AB38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1AB3C Offset: 0x1E1AB3C
        private ModelComponentUnitFactoryData ReadComponentUnitFactoryData(BinaryReader reader)
        {
            if ((*(0x3B0A20F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
                goto L_1E1AB90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            *(0x3B0A20F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            L_1E1AB90:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1ACA8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData.ctor(x0);
            if (reader == 0) goto L_1E1ACA8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E1AC90;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            L_1E1ABDC:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E1ACA8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E1ACA8;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E1ACA8;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1E1AC74;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E1AC88;
            L_1E1AC74:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E1AC88:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E1ABDC;
            }
            L_1E1AC90:
            return x20;
            L_1E1ACA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E13708 Offset: 0x1E13708
        private void ReadNamedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A210) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E13740;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A210) = 1;
            L_1E13740:
            if (reader == 0) goto L_1E13808;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E137F4;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E1376C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1E137EC;
            MEM64(t5 + 0x70) = t3;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), t3);
            MEM64(t5 + 0x78) = t4;
            IL2CPP_WRITE_BARRIER((t5 + 0x78), t4);
            L_1E137EC:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E1376C;
            }
            L_1E137F4:
            return;
            L_1E13808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E12AEC Offset: 0x1E12AEC
        private void PrintStatus(string message, BinaryReader reader)
        {
            if ((*(0x3B0A211) & 1) != 0) {
                x0 = this;
                x1 = message;
                x19 = message;
                x2 = reader;
                x20 = reader;
                goto L_1E12B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Console));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(long));
            IL2CPP_RUNTIME_CLASS_INIT("{0} - {1} bytes read" /* string literal */);
            *(0x3B0A211) = 1;
            L_1E12B38:
            if (reader == 0) goto L_1E12BD8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x188))(reader, MEM64(MEM64(reader) + 0x190), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E12BD8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1F8))(t1, MEM64(MEM64(t1) + 0x200), x2, x3, x4, x5, x6, x7);
            local_8 = (t2 - 1);
            il2cpp_helper_0xB0EA88(typeof(long));
            t3 = System.String.Format("{0} - {1} bytes read" /* string literal */, message, x0);
            if (MEM32(typeof(System.Console) + 0xE0) != 0) {
                x19 = t3;
                goto L_1E12BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Console));
            x19 = t3;
            L_1E12BBC:
            System.Console.WriteLine(x19);
            return;
            L_1E12BD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E13508 Offset: 0x1E13508
        private void ReadUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A212) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E13540;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B0A212) = 1;
            L_1E13540:
            if (reader == 0) goto L_1E135F8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E135E8;
            if (savedGame == 0) {
                x0 = t1;
                goto L_1E135F8;
            }
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E13570:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnit(this, reader, MEM64(savedGame + 0x28), MEM64(savedGame + 0x30), x4);
            if (MEM64(savedGame + 0x40) == 0) {
                x0 = t2;
                goto L_1E135F8;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x1C) = (MEM32(MEM64(savedGame + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x40) + 0x10) == 0) {
                x0 = t2;
                goto L_1E135F8;
            }
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(savedGame + 0x40);
                goto L_1E135CC;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x18) = (MEM64(MEM64(savedGame + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20), t2);
            goto L_1E135E0;
            L_1E135CC:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E135E0:
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E13570;
            }
            L_1E135E8:
            return;
            L_1E135F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1ACAC Offset: 0x1E1ACAC
        private ModelUnit ReadUnit(BinaryReader reader, IEnumerable<ModelSector> sectors, IEnumerable<ModelFaction> factions, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B0A213) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = sectors;
                x20 = this;
                x21 = 0x3b0a000;
                x22 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<>c__DisplayClass99_0));
                x24 = sectors;
                x3 = factions;
                x4 = units;
                goto L_1E1AD9C;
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
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<>c__DisplayClass99_0.<ReadUnit>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<>c__DisplayClass99_0.<ReadUnit>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<>c__DisplayClass99_0));
            IL2CPP_RUNTIME_CLASS_INIT("loading unit {0}" /* string literal */);
            *(0x3B0A213) = 1;
            x21 = 0x3b0a000;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<>c__DisplayClass99_0));
            L_1E1AD9C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E1B184;
            System.Object.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
            if (x0 == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
                goto L_1E1B184;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnit.ctor(x0);
            if (reader == 0) {
                x21 = x0;
                goto L_1E1B184;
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
                goto L_1E1AE58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = x0;
            x23 = x0;
            x25 = t3;
            x26 = typevar(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass);
            x27 = &slot(typeof(System.Enum));
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            L_1E1AE58:
            t4 = System.Type.GetTypeFromHandle(x26);
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = t4;
                x27 = x0;
                goto L_1E1AE94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = t4;
            x27 = x0;
            L_1E1AE94:
            t5 = System.Enum.IsDefined(x26, x27);
            if ((t5 & 1) == 0) goto L_1E1B188;
            MEM32(x21 + 0x18) = x25;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x23 + 0x10) = t6;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelSector, bool>));
            if (x0 == 0) goto L_1E1B184;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<>c__DisplayClass99_0.<ReadUnit>b__0()));
            t7 = System.Linq.Enumerable.FirstOrDefault<object>(sectors, x0);
            MEM64(x21 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t7);
            if (((MEM32(x23 + 0x10) >> 31) & 1) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1E1AF80;
            }
            if (MEM64((x21 + 0x20)) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1E1AF80;
            }
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("loading unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(MEM32(x23 + 0x10), t8);
            x26 = &slot("loading unit {0}" /* string literal */);
            x27 = &slot(typeof(int));
            x28 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1E1AF80:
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
            if (x0 == 0) goto L_1E1B184;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<>c__DisplayClass99_0.<ReadUnit>b__1()));
            t10 = System.Linq.Enumerable.FirstOrDefault<object>(factions, x0);
            MEM64(x21 + 0x40) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), t10);
            if (((MEM32(x23 + 0x14) >> 31) & 1) != 0) goto L_1E1B05C;
            if (MEM64((x21 + 0x40)) != 0) goto L_1E1B05C;
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t11 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(MEM32(x23 + 0x14), t11);
            L_1E1B05C:
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) goto L_1E1B09C;
            t14 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitCargoData(t13, reader);
            MEM64(x21 + 0x48) = t14;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), t14);
            L_1E1B09C:
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t15 & 1) == 0) goto L_1E1B0C8;
            t16 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitDebrisData(t15, reader);
            MEM64(x21 + 0x50) = t16;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t16);
            L_1E1B0C8:
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t17 & 1) == 0) goto L_1E1B0F4;
            t18 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitAsteroidData(t17, reader);
            MEM64(x21 + 0x68) = t18;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), t18);
            L_1E1B0F4:
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t19 & 1) == 0) goto L_1E1B120;
            t20 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadShipTrader(t19, reader);
            MEM64(x21 + 0x58) = t20;
            IL2CPP_WRITE_BARRIER((x21 + 0x58), t20);
            L_1E1B120:
            t21 = Pixelfactor.IP.SavedGames.V2.Model.Helpers.UnitHelper.IsProjectile(MEM32(x21 + 0x18));
            if ((t21 & 1) == 0) goto L_1E1B160;
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t22 & 1) == 0) goto L_1E1B160;
            t23 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnitProjectileData(this, reader);
            MEM64(x21 + 0x60) = t23;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t23);
            L_1E1B160:
            return x21;
            L_1E1B184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E1B188:
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unrecognised unit class {0}" /* string literal */);
            t24 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t24);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadUnit()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E1B580 Offset: 0x1E1B580
        private ModelUnitProjectileData ReadUnitProjectileData(BinaryReader reader)
        {
            if ((*(0x3B0A214) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
                goto L_1E1B5BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            *(0x3B0A214) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            L_1E1B5BC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E1B678;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (reader == 0) goto L_1E1B678;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = f0;
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDamageType(reader);
            MEM64(x0 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t5);
            return x0;
            L_1E1B678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1B410 Offset: 0x1E1B410
        private ModelUnitShipTraderData ReadShipTrader(BinaryReader reader)
        {
            if ((*(0x3B0A215) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
                goto L_1E1B464;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            *(0x3B0A215) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            L_1E1B464:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1B57C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData.ctor(x0);
            if (reader == 0) goto L_1E1B57C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E1B564;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            L_1E1B4B0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E1B57C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t3;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E1B57C;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E1B57C;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1E1B548;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E1B55C;
            L_1E1B548:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E1B55C:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E1B4B0;
            }
            L_1E1B564:
            return x20;
            L_1E1B57C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1B394 Offset: 0x1E1B394
        private ModelUnitAsteroidData ReadUnitAsteroidData(BinaryReader reader)
        {
            if ((*(0x3B0A216) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
                goto L_1E1B3C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            *(0x3B0A216) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            L_1E1B3C8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1B40C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData.ctor(x0);
            if (reader == 0) goto L_1E1B40C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            return x0;
            L_1E1B40C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1B2D0 Offset: 0x1E1B2D0
        private ModelUnitDebrisData ReadUnitDebrisData(BinaryReader reader)
        {
            if ((*(0x3B0A217) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
                goto L_1E1B304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            *(0x3B0A217) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            L_1E1B304:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1B390;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData.ctor(x0);
            if (reader == 0) goto L_1E1B390;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x14) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t4;
            return x0;
            L_1E1B390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1B20C Offset: 0x1E1B20C
        private ModelUnitCargoData ReadUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B0A218) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
                goto L_1E1B240;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            *(0x3B0A218) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            L_1E1B240:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1B2CC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1E1B2CC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            return x0;
            L_1E1B2CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E12C7C Offset: 0x1E12C7C
        private IEnumerable<ModelFaction> ReadFactions(BinaryReader reader)
        {
            if ((*(0x3B0A219) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadFactions>d__105));
                goto L_1E12CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadFactions>d__105));
            *(0x3B0A219) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadFactions>d__105));
            L_1E12CB8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E12D18;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E12D18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E12D1C Offset: 0x1E12D1C
        private void ReadAllFactionAvatarProfileIds(BinaryReader reader)
        {
            local_8 = this;
            if ((*(0x3B0A21A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E12D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<byte>));
            *(0x3B0A21A) = 1;
            L_1E12D78:
            if (reader == 0) goto L_1E12EC0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E12EA0;
            x21 = t1;
            x26 = 0;
            x27 = &slot(typeof(System.Collections.Generic.List<byte>));
            x28 = &slot(methodof(System.Collections.Generic.List<byte>..ctor()));
            L_1E12DB8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (t1 == 1) goto L_1E12E94;
            x20 = (t3 & 0xff);
            x22 = t2;
            x23 = (t2 + 0x100);
            L_1E12DEC:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1E12E8C;
            if (MEM64(x23) != 0) {
                x0 = MEM64(x23);
                x24 = t4;
                goto L_1E12E3C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1E12EC0;
            System.Collections.Generic.List<byte>.ctor(x0);
            MEM64(x23) = x0;
            IL2CPP_WRITE_BARRIER(x23, x0);
            if (MEM64(x23) == 0) {
                x0 = MEM64(x23);
                goto L_1E12EC0;
            }
            x0 = MEM64(x23);
            x24 = t4;
            L_1E12E3C:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1E12EC0;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = local_b0;
                goto L_1E12E78;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM8((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x24;
            goto L_1E12E8C;
            L_1E12E78:
            System.Collections.Generic.List<byte>.AddWithResize(x0, x24);
            L_1E12E8C:
            if (MEM64(x0 + 0x18) != MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x20 = (x20 - 1);
                goto L_1E12DEC;
            }
            L_1E12E94:
            if ((x26 + 1) != x21) {
                x26 = (x26 + 1);
                goto L_1E12DB8;
            }
            L_1E12EA0:
            return;
            L_1E12EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E12BDC Offset: 0x1E12BDC
        private IEnumerable<ModelSector> ReadSectors(BinaryReader reader)
        {
            if ((*(0x3B0A21B) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadSectors>d__107));
                goto L_1E12C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadSectors>d__107));
            *(0x3B0A21B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadSectors>d__107));
            L_1E12C18:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E12C78;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E12C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E12EC4 Offset: 0x1E12EC4
        private IEnumerable<ModelSectorPatrolPath> ReadPatrolPaths(BinaryReader reader)
        {
            if ((*(0x3B0A21C) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadPatrolPaths>d__108));
                goto L_1E12F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadPatrolPaths>d__108));
            *(0x3B0A21C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.<ReadPatrolPaths>d__108));
            L_1E12F00:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E12F60;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E12F60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E12F64 Offset: 0x1E12F64
        private void ReadAllFactionRelations(BinaryReader reader)
        {
            if ((*(0x3B0A21D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E12FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relations" /* string literal */);
            *(0x3B0A21D) = 1;
            L_1E12FA8:
            if (reader == 0) goto L_1E1305C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E13048;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading faction relations" /* string literal */);
            L_1E12FDC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionRelationData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E13030;
            }
            MEM64(t4 + 0xC0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xC0), t3);
            goto L_1E13040;
            L_1E13030:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1E13040:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E12FDC;
            }
            L_1E13048:
            return;
            L_1E1305C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E13060 Offset: 0x1E13060
        private void ReadAllFactionRecentDamageReceived(BinaryReader reader)
        {
            if ((*(0x3B0A21E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E130B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem));
            *(0x3B0A21E) = 1;
            L_1E130B0:
            if (reader == 0) goto L_1E1321C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_c = t1;
            if (t1 < 1) goto L_1E131FC;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            x28 = 0;
            L_1E130E8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E131EC;
            x22 = t2;
            x23 = t3;
            L_1E1311C:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1E131E4;
            if (t4 == 0) goto L_1E131E4;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E1321C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem.ctor(x0);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            MEM32((x0 + 0x10) + 0x8) = f0;
            if (MEM64(x22 + 0xC8) == 0) goto L_1E1321C;
            MEM32(MEM64(x22 + 0xC8) + 0x1C) = (MEM32(MEM64(x22 + 0xC8) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xC8) + 0x10) == 0) goto L_1E1321C;
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x24 = MEM64(x22 + 0xC8);
                x25 = x0;
                x9 = MEM64(x21);
                goto L_1E131CC;
            }
            MEM32(MEM64(x22 + 0xC8) + 0x18) = (MEM64(MEM64(x22 + 0xC8) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20), x0);
            goto L_1E131E4;
            L_1E131CC:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1E131E4:
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E1311C;
            }
            L_1E131EC:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1E130E8;
            }
            L_1E131FC:
            return;
            L_1E1321C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1B718 Offset: 0x1E1B718
        private ModelFactionRelationData ReadFactionRelationData(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A21F) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
                goto L_1E1B768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            *(0x3B0A21F) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            L_1E1B768:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E1B848;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData.ctor(x0);
            if (reader == 0) goto L_1E1B848;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1E1B830;
            }
            x22 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            L_1E1B7AC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionRelationDataItem(this, reader, factionId);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E1B848;
            }
            if (MEM64(t2 + 0x10) == 0) goto L_1E1B828;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1E1B848;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1E1B848;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                x9 = MEM64(x24);
                goto L_1E1B818;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E1B828;
            L_1E1B818:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E1B828:
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E1B7AC;
            }
            L_1E1B830:
            return x22;
            L_1E1B848:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1B84C Offset: 0x1E1B84C
        private ModelFactionRelationDataItem ReadFactionRelationDataItem(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A220) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = factionId;
                x21 = factionId;
                x22 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
                goto L_1E1B8B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relation data for faction {0}" /* string literal */);
            *(0x3B0A220) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            L_1E1B8B4:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E1B9DC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem.ctor(x0);
            if (reader == 0) goto L_1E1B9DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                goto L_1E1B964;
            }
            local_c = factionId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading faction relation data for faction {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(t1, t3);
            x20 = x0;
            L_1E1B964:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x18) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x19) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x1C) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x20) = f0;
            return x20;
            L_1E1B9DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E13220 Offset: 0x1E13220
        private void ReadAllFactionOpinions(BinaryReader reader)
        {
            if ((*(0x3B0A221) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E132B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            IL2CPP_RUNTIME_CLASS_INIT("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading faction opinions" /* string literal */);
            *(0x3B0A221) = 1;
            L_1E132B0:
            if (reader == 0) goto L_1E13504;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E134E0;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x28 = &slot("loading faction opinions" /* string literal */);
            L_1E132EC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x238))(reader, MEM64(MEM64(reader) + 0x240), x2, x3, x4, x5, x6, x7);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t6 == 0) {
                x25 = t2;
                goto L_1E13428;
            }
            if (t7 == t6) {
                x25 = t2;
                goto L_1E13434;
            }
            if (MEM64(t6 + 0xD0) == 0) {
                f8 = f0;
                x22 = t3;
                x23 = t5;
                x24 = t7;
                x26 = (t6 + 0xD0);
                goto L_1E13474;
            }
            if (t7 == 0) {
                x22 = t3;
                goto L_1E134A8;
            }
            f8 = f0;
            x0 = t7;
            x23 = t5;
            x24 = t7;
            x26 = (t6 + 0xD0);
            L_1E13394:
            if (MEM64(x26) == 0) goto L_1E13504;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            if (x0 == 0) goto L_1E13504;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem.ctor(x0);
            MEM64(x0 + 0x10) = x24;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x24);
            MEM32((x0 + 0x10) + 0x8) = f8;
            MEM64((x0 + 0x10) + 0x10) = (float)(x23);
            if (MEM64(MEM64(x26) + 0x10) == 0) goto L_1E13504;
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) == 0) goto L_1E13504;
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x22 = MEM64(MEM64(x26) + 0x10);
                x25 = x0;
                x9 = local_b0;
                goto L_1E134C4;
            }
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E134B8;
            L_1E13428:
            x0 = x25;
            x1 = MEM64(x28);
            goto L_1E134B0;
            L_1E13434:
            local_c = x25;
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1E134B8;
            L_1E13474:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            if (x0 == 0) goto L_1E13504;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData.ctor(x0);
            MEM64(x26) = x0;
            IL2CPP_WRITE_BARRIER(x26, x0);
            if (x24 != 0) goto L_1E13394;
            L_1E134A8:
            x0 = x22;
            x1 = MEM64(x28);
            L_1E134B0:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1E134B8:
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E132EC;
            }
            goto L_1E134E0;
            L_1E134C4:
            System.Collections.Generic.List<object>.AddWithResize(x22, x25);
            goto L_1E134B8;
            L_1E134E0:
            return;
            L_1E13504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1B9E0 Offset: 0x1E1B9E0
        private ModelSector ReadSector(BinaryReader reader)
        {
            if ((*(0x3B0A222) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
                goto L_1E1BA14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            *(0x3B0A222) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            L_1E1BA14:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1BB64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSector.ctor(x0);
            if (reader == 0) goto L_1E1BB64;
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
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x78) = f0;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x80) = f0;
            return x0;
            L_1E1BB64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1BB68 Offset: 0x1E1BB68
        private ModelFaction ReadFaction(BinaryReader reader)
        {
            if ((*(0x3B0A223) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
                goto L_1E1BBC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            *(0x3B0A223) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            L_1E1BBC0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E1BFF0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFaction.ctor(x0);
            if (reader == 0) goto L_1E1BFF0;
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
                goto L_1E1BEE8;
            }
            t31 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionCustomSettings(t30, reader);
            MEM64(x0 + 0xA0) = t31;
            IL2CPP_WRITE_BARRIER((x0 + 0xA0), t31);
            x21 = x0;
            L_1E1BEE8:
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t32 & 1) == 0) goto L_1E1BF18;
            t33 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionStats(this, reader);
            MEM64(x21 + 0xA8) = t33;
            IL2CPP_WRITE_BARRIER((x21 + 0xA8), t33);
            L_1E1BF18:
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t34 < 1) goto L_1E1BFD8;
            x22 = t34;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1E1BF48:
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t36 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, t35);
            if (MEM64(x21 + 0xB0) == 0) {
                x0 = t36;
                goto L_1E1BFF0;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x1C) = (MEM32(MEM64(x21 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0xB0) + 0x10) == 0) {
                x0 = t36;
                goto L_1E1BFF0;
            }
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x1 = t36;
                x10 = MEM64(x24);
                x8 = MEM64(x21 + 0xB0);
                goto L_1E1BFBC;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x18) = (MEM64(MEM64(x21 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20) = t36;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20), t36);
            goto L_1E1BFD0;
            L_1E1BFBC:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E1BFD0:
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E1BF48;
            }
            L_1E1BFD8:
            return x21;
            L_1E1BFF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1BFF4 Offset: 0x1E1BFF4
        private ModelFactionCustomSettings ReadFactionCustomSettings(BinaryReader reader)
        {
            if ((*(0x3B0A224) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
                goto L_1E1C028;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            *(0x3B0A224) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            L_1E1C028:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1C278;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings.ctor(x0);
            if (reader == 0) goto L_1E1C278;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x11) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x12) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x13) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = t5;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = f0;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = f0;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = f0;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t9;
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x2C) = (t10 & 1);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x30) = t11;
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x34) = t12;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = f0;
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x3C) = (t14 & 1);
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x40) = f0;
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x44) = f0;
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x60) = f0;
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x48) = (t18 & 1);
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x50) = t19;
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x54) = t20;
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x4C) = t21;
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x58) = t22;
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x5C) = f0;
            return x0;
            L_1E1C278:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1C27C Offset: 0x1E1C27C
        private ModelFactionStats ReadFactionStats(BinaryReader reader)
        {
            if ((*(0x3B0A225) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
                goto L_1E1C2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            *(0x3B0A225) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            L_1E1C2B0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1C354;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats.ctor(x0);
            if (reader == 0) goto L_1E1C354;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionStatsUnitCounts(t1, reader);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadFactionStatsUnitCounts(x0, reader);
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t5;
            return x0;
            L_1E1C354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1C358 Offset: 0x1E1C358
        private Dictionary<ModelUnitClass, int> ReadFactionStatsUnitCounts(BinaryReader reader)
        {
            if ((*(0x3B0A226) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E1C3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            *(0x3B0A226) = 1;
            L_1E1C3A0:
            if (reader == 0) goto L_1E1C454;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            if (x0 == 0) goto L_1E1C454;
            System.Collections.Generic.Dictionary<Int32Enum, int>.ctor(x0);
            if (t1 < 1) {
                x21 = x0;
                goto L_1E1C440;
            }
            x20 = t1;
            x21 = x0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            L_1E1C3F8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            System.Collections.Generic.Dictionary<Int32Enum, int>.Add(x21, t2, t3);
            if (t1 != 1) {
                x20 = (x20 - 1);
                goto L_1E1C3F8;
            }
            L_1E1C440:
            return x21;
            L_1E1C454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1C458 Offset: 0x1E1C458
        private ModelSectorPatrolPath ReadPatrolPath(BinaryReader reader)
        {
            if ((*(0x3B0A227) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
                goto L_1E1C4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            *(0x3B0A227) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            L_1E1C4B0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E1C618;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath.ctor(x0);
            if (reader == 0) goto L_1E1C618;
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
                goto L_1E1C600;
            }
            x20 = x0;
            x21 = t4;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            L_1E1C550:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E1C618;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode.ctor(x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = t5;
            if (MEM64(x20 + 0x28) == 0) {
                x0 = t5;
                goto L_1E1C618;
            }
            MEM32(MEM64(x20 + 0x28) + 0x1C) = (MEM32(MEM64(x20 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x28) + 0x10) == 0) {
                x0 = t5;
                goto L_1E1C618;
            }
            if (MEM64(MEM64(x20 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x22 = MEM64(x20 + 0x28);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1E1C5E0;
            }
            MEM32(MEM64(x20 + 0x28) + 0x18) = (MEM64(MEM64(x20 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20), x0);
            goto L_1E1C5F8;
            L_1E1C5E0:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            L_1E1C5F8:
            if (MEM64(MEM64(x20 + 0x28) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E1C550;
            }
            L_1E1C600:
            return x20;
            L_1E1C618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1C61C Offset: 0x1E1C61C
        public ModelMission ReadMission(BinaryReader reader, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets)
        {
            if ((*(0x3B0A228) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = sectors;
                x20 = 0x3b0a000;
                x24 = factions;
                x25 = this;
                x3 = factions;
                x4 = units;
                x5 = fleets;
                goto L_1E1C6CC;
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
            *(0x3B0A228) = 1;
            x20 = 0x3b0a000;
            L_1E1C6CC:
            if (reader == 0) goto L_1E1CD54;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.CreateMissionFromMissionType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x20 = t2;
                goto L_1E1CD54;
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
            if (t18 < 1) {
                x20 = t2;
                goto L_1E1C934;
            }
            x20 = t2;
            x26 = t18;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionStage>.Add()));
            L_1E1C8A4:
            t19 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadMissionStage(reader);
            if (MEM64(x20 + 0x60) == 0) {
                x0 = t19;
                goto L_1E1CD54;
            }
            MEM32(MEM64(x20 + 0x60) + 0x1C) = (MEM32(MEM64(x20 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x60) + 0x10) == 0) {
                x0 = t19;
                goto L_1E1CD54;
            }
            if (MEM64(MEM64(x20 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t19;
                x8 = MEM64(x20 + 0x60);
                goto L_1E1C900;
            }
            MEM32(MEM64(x20 + 0x60) + 0x18) = (MEM64(MEM64(x20 + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20) = t19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20), t19);
            if (t19 != 0) {
                x27 = t19;
                goto L_1E1C91C;
            }
            goto L_1E1CD54;
            L_1E1C900:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1E1CD54;
            L_1E1C91C:
            MEM64(x27 + 0x10) = x20;
            IL2CPP_WRITE_BARRIER((x27 + 0x10), x20);
            if (MEM64(MEM64(x20 + 0x60) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1E1C8A4;
            }
            L_1E1C934:
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t20 < 1) goto L_1E1C9FC;
            x26 = t20;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1E1C964:
            t21 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadMissionObjective(reader);
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t21;
                goto L_1E1CD54;
            }
            MEM32(MEM64(x20 + 0x58) + 0x1C) = (MEM32(MEM64(x20 + 0x58) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x58) + 0x10) == 0) {
                x0 = t21;
                goto L_1E1CD54;
            }
            if (MEM64(MEM64(x20 + 0x58) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t21;
                x8 = MEM64(x20 + 0x58);
                goto L_1E1C9C0;
            }
            MEM32(MEM64(x20 + 0x58) + 0x18) = (MEM64(MEM64(x20 + 0x58) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20) = t21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20), t21);
            if (t21 != 0) {
                x27 = t21;
                goto L_1E1C9DC;
            }
            goto L_1E1CD54;
            L_1E1C9C0:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1E1CD54;
            L_1E1C9DC:
            if (this.missionObjectivesById == 0) {
                x0 = this.missionObjectivesById;
                goto L_1E1CD54;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionObjectivesById, MEM32(x27 + 0x10), x27);
            if (MEM64(MEM64(x20 + 0x58) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1E1C964;
            }
            L_1E1C9FC:
            t22 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x178))(x20, MEM64(MEM64(x20) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t22 - 1) > 3) goto L_1E1CD34;
            goto (0x1e1ca30 + MEM8(0x2b41bf0[(t22 - 1)])); // indirect jump / switch
            L_1E1CD34:
            return x20;
            L_1E1CD54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1E1CE18 Offset: 0x1E1CE18
        private static ModelMissionObjective ReadMissionObjective(BinaryReader reader)
        {
            if ((*(0x3B0A229) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
                goto L_1E1CE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            *(0x3B0A229) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            L_1E1CE4C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1CF68;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective.ctor(x0);
            if (reader == 0) goto L_1E1CF68;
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
            L_1E1CF68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1CD60 Offset: 0x1E1CD60
        private static ModelMissionStage ReadMissionStage(BinaryReader reader)
        {
            if ((*(0x3B0A22A) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
                goto L_1E1CD94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            *(0x3B0A22A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            L_1E1CD94:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1CE14;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage.ctor(x0);
            if (reader == 0) goto L_1E1CE14;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x28) = (t3 & 1);
            return x0;
            L_1E1CE14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1CF6C Offset: 0x1E1CF6C
        private static JobType GetJobTypeFromJobDataId(JobDataIds jobDataId)
        {
            if (jobDataId > 0x64) {
                x0 = jobDataId;
                goto L_1E1CF88;
            }
            if (jobDataId == 0) goto L_1E1CFA0;
            if (jobDataId != 0x64) goto L_1E1CFB0;
            return 1;
            L_1E1CF88:
            if (x0 == 0x96) goto L_1E1CFA8;
            if (x0 != 0xc8) goto L_1E1CFB0;
            return 3;
            L_1E1CFA0:
            return 2;
            L_1E1CFA8:
            return 4;
            L_1E1CFB0:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.GetJobTypeFromJobDataId()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E19904 Offset: 0x1E19904
        public static ModelFleetOrderCollection ReadOrders(BinaryReader reader, int fleetId, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths, Dictionary<int, ModelPerson> people, Dictionary<int, ModelPassengerGroup> passengerGroups)
        {
            local_34 = fleetId;
            if ((*(0x3B0A22B) & 1) != 0) {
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
                goto L_1E199A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} contains an invalid order index {1}" /* string literal */);
            *(0x3B0A22B) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            L_1E199A4:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E19C58;
            local_20 = factions;
            Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection.ctor(x0);
            if (reader == 0) goto L_1E19C58;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
                x27 = x0;
                goto L_1E19A6C;
            }
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            x27 = x0;
            x28 = t1;
            L_1E199EC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x27 + 0x10) == 0) {
                x0 = t2;
                goto L_1E19C58;
            }
            MEM32(MEM64(x27 + 0x10) + 0x1C) = (MEM32(MEM64(x27 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x27 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1E19C58;
            }
            if (MEM64(MEM64(x27 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x24);
                x8 = MEM64(x27 + 0x10);
                goto L_1E19A50;
            }
            MEM32(MEM64(x27 + 0x10) + 0x18) = (MEM64(MEM64(x27 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E19A64;
            L_1E19A50:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E19A64:
            if (MEM64(MEM64(x27 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x28 = (x28 - 1);
                goto L_1E199EC;
            }
            L_1E19A6C:
            local_28 = people;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x8 = MEM64(reader);
                goto L_1E19BA0;
            }
            x25 = &slot(typeof(int));
            x28 = t3;
            x8 = MEM64(reader);
            L_1E19A9C:
            t4 = INDIRECT_CALL(MEM64(x8 + 0x228))(reader, MEM64(x8 + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t4 >> 31) & 1) != 0) {
                x23 = t4;
                goto L_1E19B28;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                goto L_1E19C58;
            }
            if (t4 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x23 = t4;
                goto L_1E19B28;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t4);
            if (x29 == 0) {
                x0 = t5;
                goto L_1E19C58;
            }
            local_b1c = (local_b1c + 1);
            if (local_b10 == 0) {
                x0 = t5;
                goto L_1E19C58;
            }
            if (local_b18 >= MEM32(local_b10 + 0x18)) {
                x1 = t5;
                x9 = MEM64(x24);
                goto L_1E19B88;
            }
            local_b18 = (local_b18 + 1);
            MEM64((local_b10 + local_b18) + 0x20) = t5;
            IL2CPP_WRITE_BARRIER(((local_b10 + local_b18) + 0x20), t5);
            goto L_1E19B78;
            L_1E19B28:
            local_3c = fleetId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            local_38 = x23;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t6 = System.String.Format("Fleet {0} contains an invalid order index {1}" /* string literal */, x29, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t6);
            L_1E19B78:
            if (local_b18 != MEM32(local_b10 + 0x18)) {
                x28 = (x28 - 1);
                x8 = MEM64(reader);
                goto L_1E19A9C;
            }
            x8 = MEM64(reader);
            goto L_1E19BA0;
            L_1E19B88:
            System.Collections.Generic.List<object>.AddWithResize(x29, x1);
            goto L_1E19B78;
            L_1E19BA0:
            t7 = INDIRECT_CALL(MEM64(x8 + 0x1C8))(reader, MEM64(x8 + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_1E19C34;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t8 >> 31) & 1) != 0) {
                x28 = t8;
                goto L_1E19C5C;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                x28 = t8;
                goto L_1E19C58;
            }
            if (t8 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x28 = t8;
                goto L_1E19C5C;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t8);
            local_0 = x24;
            local_8 = x23;
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadActiveOrder(reader, t9, fleetId, factions, sectors, units, fleets, patrolPaths);
            MEM64(x27 + 0x20) = t10;
            IL2CPP_WRITE_BARRIER((x27 + 0x20), t10);
            L_1E19C34:
            return x27;
            L_1E19C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E19C5C:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadOrders()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E1E120 Offset: 0x1E1E120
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
                goto L_1E1E1D8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(fleetOrder) + 0x178))(fleetOrder, MEM64(MEM64(fleetOrder) + 0x180), fleetId, factions, sectors, units, fleets, patrolPaths);
            local_8 = x27;
            local_10 = 0;
            local_0 = x28;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.ActiveFleetOrderReader.ReadActiveFleetOrder(reader, t1, fleetId, factions, sectors, units, fleets, patrolPaths);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E1E1D8;
            }
            MEM64(t2 + 0x20) = fleetOrder;
            IL2CPP_WRITE_BARRIER((t2 + 0x20), fleetOrder);
            return t2;
            L_1E1E1D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1D030 Offset: 0x1E1D030
        public static ModelFleetOrder ReadOrder(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B0A22C) & 1) != 0) {
                x0 = reader;
                x1 = factions;
                x19 = 0x3b0a000;
                x2 = sectors;
                x20 = reader;
                x3 = units;
                x4 = fleets;
                x5 = patrolPaths;
                goto L_1E1D214;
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
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitOrder));
            *(0x3B0A22C) = 1;
            x19 = 0x3b0a000;
            L_1E1D214:
            if (reader == 0) goto L_1E1E084;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.CreateFleetOrderFromType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1E1E084;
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
            if ((t13 - 1) > 0x22) {
                x19 = t2;
                goto L_1E1E088;
            }
            goto (0x1e1d378 + MEM16(0x2b41bf4[(t13 - 1)])); // indirect jump / switch
            L_1E1E084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E1E088:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadOrder()));
            il2cpp_helper_0xB0EA70(x0);
            il2cpp_helper_0xB0EE7C(t15);
        }

        // RVA: 0x1E1E1DC Offset: 0x1E1E1DC
        public static ModelFleetSpawner ReadFleetSpawner(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelPerson> people, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B0A22D) & 1) != 0) {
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
                goto L_1E1E254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            *(0x3B0A22D) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            L_1E1E254:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1E1E71C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner.ctor(x0);
            if (reader == 0) goto L_1E1E71C;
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
                goto L_1E1E590;
            }
            x24 = x0;
            x25 = t22;
            x27 = &slot(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            L_1E1E518:
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xA8) == 0) {
                x0 = t23;
                goto L_1E1E71C;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x1C) = (MEM32(MEM64(x24 + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xA8) + 0x10) == 0) {
                x0 = t23;
                goto L_1E1E71C;
            }
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x1 = t23;
                x26 = MEM64(x24 + 0xA8);
                x9 = MEM64(x27);
                goto L_1E1E574;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x18) = (MEM64(MEM64(x24 + 0xA8) + 0x18) + 1);
            MEM32((MEM64(MEM64(x24 + 0xA8) + 0x10) + MEM64(MEM64(x24 + 0xA8) + 0x18)) + 0x20) = t23;
            goto L_1E1E588;
            L_1E1E574:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x26, x1);
            L_1E1E588:
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1E1E518;
            }
            L_1E1E590:
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t24 < 1) goto L_1E1E634;
            x25 = t24;
            x27 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            L_1E1E5B8:
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xB0) == 0) {
                x0 = t25;
                goto L_1E1E71C;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x1C) = (MEM32(MEM64(x24 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xB0) + 0x10) == 0) {
                x0 = t25;
                goto L_1E1E71C;
            }
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x1 = t25;
                x26 = MEM64(x24 + 0xB0);
                x9 = MEM64(x27);
                goto L_1E1E618;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x18) = (MEM64(MEM64(x24 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20) = t25;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20), t25);
            goto L_1E1E62C;
            L_1E1E618:
            System.Collections.Generic.List<object>.AddWithResize(x26, x1);
            L_1E1E62C:
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1E1E5B8;
            }
            L_1E1E634:
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x24 + 0xB8) = t26;
            IL2CPP_WRITE_BARRIER((x24 + 0xB8), t26);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t27 < 1) goto L_1E1E700;
            x25 = t27;
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            L_1E1E680:
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2017.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x24 + 0xC0) == 0) {
                x0 = t28;
                goto L_1E1E71C;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x1C) = (MEM32(MEM64(x24 + 0xC0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xC0) + 0x10) == 0) {
                x0 = t28;
                goto L_1E1E71C;
            }
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x1 = t28;
                x10 = MEM64(x26);
                x8 = MEM64(x24 + 0xC0);
                goto L_1E1E6E4;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x18) = (MEM64(MEM64(x24 + 0xC0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20) = t28;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20), t28);
            goto L_1E1E6F8;
            L_1E1E6E4:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E1E6F8:
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1E1E680;
            }
            L_1E1E700:
            return x24;
            L_1E1E71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E1E720 Offset: 0x1E1E720
        public void .ctor()
        {
            if ((*(0x3B0A22E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019));
                goto L_1E1E844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelMission>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelMission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019));
            *(0x3B0A22E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019));
            L_1E1E844:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E1EAD8;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019.ctor(x0);
            this.headerReader = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelUnit>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.unitsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSector>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x40);
            this.sectorsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFaction>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.factionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.patrolPathsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPerson>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.peopleById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.passengerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFleet>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.fleetsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMission>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.missionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x14);
            this.missionObjectivesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>));
            if (x0 == 0) goto L_1E1EAD8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.triggerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E1EAD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
