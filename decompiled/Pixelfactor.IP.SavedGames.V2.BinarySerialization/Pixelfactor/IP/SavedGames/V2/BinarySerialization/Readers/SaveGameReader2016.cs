// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
// TypeDefIndex: 7843
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
{
    public class SaveGameReader2016 : ISaveGameReader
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

        // RVA: 0x1E02114 Offset: 0x1E02114
        public static ISavedGame ReadFromPath(string path)
        {
            if ((*(0x3B0A150) & 1) != 0) {
                x19 = path;
                x20 = &slot(typeof(System.IO.BinaryReader));
                goto L_1E02164;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            *(0x3B0A150) = 1;
            x20 = &slot(typeof(System.IO.BinaryReader));
            L_1E02164:
            t1 = System.IO.File.OpenRead(path);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) {
                x20 = t1;
                goto L_1E02248;
            }
            System.IO.BinaryReader.ctor(x0, t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            if (x0 == 0) {
                x19 = x0;
                x20 = x0;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1E0224C;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ctor(x0);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.Read(x0, x0);
            x0 = t2;
            x19 = x0;
            x20 = 0;
            x21 = t2;
            x22 = &slot(typeof(System.IDisposable));
            L_1E021D8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E02208;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E021F0:
            if (MEM64(x10 - 0x8) == x1) goto L_1E02218;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E021F0;
            }
            L_1E02208:
            il2cpp_helper_0xB00148(x19);
            goto L_1E02224;
            L_1E02218:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E02224:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1E02250;
            return x21;
            L_1E02248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E0224C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E02250:
            il2cpp_helper_0xAF5570(x20);
            L_1E0225C:
            if (x1 != 1) {
                x21 = x0;
                goto L_1E02280;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            x0 = t5;
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1E021D8;
            L_1E02280:
            x20 = 0;
            L_1E02284:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E022B4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E0229C:
            if (MEM64(x10 - 0x8) == x1) goto L_1E022C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E0229C;
            }
            L_1E022B4:
            il2cpp_helper_0xB00148(x19);
            goto L_1E022D0;
            L_1E022C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E022D0:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1E022E8;
            _Unwind_Resume(x21);
            L_1E022E8:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            goto L_1E02284;
        }

        // RVA: 0x1E022FC Offset: 0x1E022FC
        public ISavedGame Read(BinaryReader reader)
        {
            if ((*(0x3B0A151) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
                goto L_1E0281C;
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
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction avatar profile Ids" /* string literal */);
            *(0x3B0A151) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            L_1E0281C:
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
            if (x0 == 0) goto L_1E03C1C;
            Pixelfactor.IP.SavedGames.V2.Model.SavedGame.ctor(x0);
            if (this.headerReader == 0) {
                x0 = this.headerReader;
                x23 = x0;
                goto L_1E03C1C;
            }
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019.Read(this.headerReader, reader);
            if (t1 == 0) {
                x23 = x0;
                x8 = t1;
                goto L_1E028B4;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1E03C20;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1E03C20;
            }
            x23 = x0;
            x8 = t1;
            L_1E028B4:
            MEM64(x23 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x10), x8);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded header" /* string literal */, reader);
            if (reader == 0) goto L_1E03C1C;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadSectors(this, reader);
            if (MEM64(x23 + 0x28) == 0) {
                x0 = t3;
                goto L_1E03C1C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x23 + 0x28), t3);
            local_10 = x23;
            if (MEM64(x23 + 0x28) == 0) {
                x0 = MEM64(x23 + 0x28);
                goto L_1E03C1C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x28));
            MEM64((sp + 0xb0) + 0x20) = local_18;
            local_e0 = local_28;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>.Add()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelSector>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSectorPatrolPath>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            L_1E02998:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xd0));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E029C8;
            }
            if (local_28 == 0) {
                x0 = t5;
                x2 = local_28;
                goto L_1E03BE4;
            }
            if (this.sectorsById == 0) {
                x0 = this.sectorsById;
                x2 = local_28;
                goto L_1E03BE8;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.sectorsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E02998;
            L_1E029C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded sectors" /* string literal */, reader);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactions(this, reader);
            if (MEM64(x24 + 0x30) == 0) {
                x0 = t7;
                goto L_1E03C1C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x30), t7);
            if (MEM64(x24 + 0x30) == 0) {
                x0 = MEM64(x24 + 0x30);
                goto L_1E03C1C;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x30));
            MEM64((sp + 0xb0)) = local_18;
            local_c0 = local_28;
            x0 = t8;
            L_1E02A64:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1E02A94;
            }
            if (local_28 == 0) {
                x0 = t9;
                x2 = local_28;
                goto L_1E03BEC;
            }
            if (this.factionsById == 0) {
                x0 = this.factionsById;
                x2 = local_28;
                goto L_1E03BF0;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.factionsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E02A64;
            L_1E02A94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded factions" /* string literal */, reader);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllFactionAvatarProfileIds(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded faction avatar profile Ids" /* string literal */, reader);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPatrolPaths(this, reader);
            if (MEM64(x24 + 0x38) == 0) {
                x0 = t12;
                goto L_1E03C1C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x38), t12);
            if (MEM64(x24 + 0x38) == 0) {
                x0 = MEM64(x24 + 0x38);
                goto L_1E03C1C;
            }
            t13 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x38));
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t13;
            L_1E02B5C:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1E02B8C;
            }
            if (local_28 == 0) {
                x0 = t14;
                x2 = local_28;
                goto L_1E03BF4;
            }
            if (this.patrolPathsById == 0) {
                x0 = this.patrolPathsById;
                x2 = local_28;
                goto L_1E03BF8;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.patrolPathsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E02B5C;
            L_1E02B8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded patrol paths" /* string literal */, reader);
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllFactionRelations(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded faction relations" /* string literal */, reader);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllFactionRecentDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded faction recent damage" /* string literal */, reader);
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllFactionOpinions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded faction opinions" /* string literal */, reader);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnits(this, reader, x24);
            if (MEM64(x24 + 0x40) == 0) {
                x0 = MEM64(x24 + 0x40);
                goto L_1E03C1C;
            }
            t19 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x40));
            local_70 = local_18;
            local_80 = local_28;
            x0 = t19;
            L_1E02CA0:
            t20 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_1E02CD0;
            }
            if (local_28 == 0) {
                x0 = t20;
                x2 = local_28;
                goto L_1E03BFC;
            }
            if (this.unitsById == 0) {
                x0 = this.unitsById;
                x2 = local_28;
                goto L_1E03C00;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.unitsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E02CA0;
            L_1E02CD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded units" /* string literal */, reader);
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitRadii(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded unit radii" /* string literal */, reader);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadNamedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded named units" /* string literal */, reader);
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllComponentUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded all unit components" /* string literal */, reader);
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitsUnderConstruction(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitTotalDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadModdedComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded modded components" /* string literal */, reader);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitCapacitorCharges(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded unit capacitor charges" /* string literal */, reader);
            t28 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadCloakedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded unit cloak states" /* string literal */, reader);
            t29 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPoweredDownComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded powered down units" /* string literal */, reader);
            t30 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitEngineThrottles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded engine throttle data" /* string literal */, reader);
            t31 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadComponentUnitCargo(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded cargo" /* string literal */, reader);
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllShieldHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded damaged shields" /* string literal */, reader);
            t33 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllUnitComponentHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded damaged components" /* string literal */, reader);
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadActiveUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded active units" /* string literal */, reader);
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllUnitHealthDatas(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded destructable units" /* string literal */, reader);
            t36 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllFactionIntel(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded faction intel" /* string literal */, reader);
            t37 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPassengerGroups(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded passenger groups" /* string literal */, reader);
            t38 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadWormholes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded wormholes" /* string literal */, reader);
            t39 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadHangars(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded hangers" /* string literal */, reader);
            t40 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t41 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFleets(this, reader);
            if (MEM64(x24 + 0x48) == 0) {
                x0 = t41;
                goto L_1E03C1C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x48), t41);
            if (MEM64(x24 + 0x48) == 0) {
                x0 = MEM64(x24 + 0x48);
                goto L_1E03C1C;
            }
            t42 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x48));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t42;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>.Add()));
            L_1E03144:
            t43 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t43 & 1) == 0) {
                x0 = t43;
                goto L_1E03174;
            }
            if (local_28 == 0) {
                x0 = t43;
                x2 = local_28;
                goto L_1E03C04;
            }
            if (this.fleetsById == 0) {
                x0 = this.fleetsById;
                x2 = local_28;
                goto L_1E03C08;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.fleetsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E03144;
            L_1E03174:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded fleets" /* string literal */, reader);
            t44 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadNamedFleets(this, reader);
            t45 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t46 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPeople(this, reader, (sp + 0xe8));
            if (MEM64(x24 + 0x20) == 0) {
                x0 = t46;
                goto L_1E03C1C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x20), t46);
            if (t46 == 0) goto L_1E03C1C;
            if (MEM16(MEM64(t46) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
                x22 = t46;
                goto L_1E03240;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
            x10 = (MEM64(MEM64(t46) + 0xB0) + 8);
            x22 = t46;
            x8 = MEM64(t46);
            x9 = MEM16(MEM64(t46) + 0x12A);
            L_1E03228:
            if (MEM64(x10 - 0x8) == x1) goto L_1E03250;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E03228;
            }
            L_1E03240:
            il2cpp_helper_0xB00148(x22);
            goto L_1E0325C;
            L_1E03250:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E0325C:
            t47 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t47 == 0) {
                x0 = t47;
                x23 = t47;
                goto L_1E03C28;
            }
            x0 = t47;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            x23 = t47;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>.Add()));
            L_1E03288:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1E032B8;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E032A0:
            if (MEM64(x10 - 0x8) == x1) goto L_1E032C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E032A0;
            }
            L_1E032B8:
            il2cpp_helper_0xB00148(x23);
            goto L_1E032D4;
            L_1E032C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E032D4:
            t48 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t48 & 1) == 0) {
                x0 = t48;
                goto L_1E0335C;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E03314;
            }
            x0 = t48;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E032FC:
            if (MEM64(x10 - 0x8) == x1) goto L_1E03324;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E032FC;
            }
            L_1E03314:
            il2cpp_helper_0xB00148(x23);
            goto L_1E03330;
            L_1E03324:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E03330:
            t49 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t49 == 0) {
                x0 = t49;
                x2 = t49;
                goto L_1E03C0C;
            }
            if (this.peopleById == 0) {
                x0 = this.peopleById;
                x2 = t49;
                goto L_1E03C10;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.peopleById, MEM32(t49 + 0x20), t49);
            goto L_1E03288;
            L_1E0335C:
            if (x23 == 0) {
                x21 = 0x13;
                x24 = 0;
                goto L_1E033C8;
            }
            x21 = 0x13;
            x24 = 0;
            L_1E03368:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1E033A0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E03388:
            if (MEM64(x10 - 0x8) == x1) goto L_1E033B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E03388;
            }
            L_1E033A0:
            il2cpp_helper_0xB00148(x23);
            goto L_1E033BC;
            L_1E033B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E033BC:
            t50 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t50;
            L_1E033C8:
            if (x24 != 0) goto L_1E03ED0;
            if (x21 == 0x13) {
                x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
                goto L_1E033E4;
            }
            if (x21 != 0) goto L_1E03BC0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
            L_1E033E4:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded people" /* string literal */, reader);
            t51 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFleetOrders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded fleet orders" /* string literal */, reader);
            t52 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadNpcPilots(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded NPC pilots" /* string literal */, reader);
            t53 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionLeaders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded faction leaders" /* string literal */, reader);
            t54 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadJobs(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded jobs" /* string literal */, reader);
            t55 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllFactionAIsAndBountyBoards(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded faction AIs / bounty boards" /* string literal */, reader);
            t56 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionAIExcludedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded faction excluded unit data" /* string literal */, reader);
            t57 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionMercenaryData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded mercenary data" /* string literal */, reader);
            t58 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t59 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFleetSpawners(this, reader);
            if (MEM64(x24 + 0x50) == 0) {
                x0 = t59;
                goto L_1E03C1C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x50), t59);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded NPC fleet spawners" /* string literal */, reader);
            t60 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t61 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadMissions(this, reader);
            if (MEM64(x24 + 0x60) == 0) {
                x0 = t61;
                goto L_1E03C1C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x60), t61);
            if (MEM64(x24 + 0x60) == 0) {
                x0 = MEM64(x24 + 0x60);
                goto L_1E03C1C;
            }
            t62 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x60));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t62;
            x21 = &slot("Loaded jobs" /* string literal */);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.MoveNext()));
            L_1E0362C:
            t63 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t63 & 1) == 0) {
                x0 = t63;
                goto L_1E0365C;
            }
            if (local_28 == 0) {
                x0 = t63;
                x2 = local_28;
                goto L_1E03C14;
            }
            if (this.missionsById == 0) {
                x0 = this.missionsById;
                x2 = local_28;
                goto L_1E03C18;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionsById, MEM32(local_28 + 0x14), local_28);
            goto L_1E0362C;
            L_1E0365C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, MEM64(x21), reader);
            t64 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t65 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t65 & 1) == 0) goto L_1E036EC;
            t66 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadGamePlayer(this, reader);
            MEM64(x24 + 0x58) = t66;
            IL2CPP_WRITE_BARRIER((x24 + 0x58), t66);
            if (MEM64((x24 + 0x58)) == 0) {
                x0 = MEM64((x24 + 0x58));
                goto L_1E03C1C;
            }
            MEM64(MEM64((x24 + 0x58)) + 0x38) = 0;
            IL2CPP_WRITE_BARRIER((MEM64((x24 + 0x58)) + 0x38), 0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded player data" /* string literal */, reader);
            L_1E036EC:
            t67 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t68 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x24 + 0x68) = t68;
            IL2CPP_WRITE_BARRIER((x24 + 0x68), t68);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded hud data" /* string literal */, reader);
            t69 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAllFactionTransactions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded all faction transactions" /* string literal */, reader);
            t70 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t71 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadScenarioData(this, reader);
            MEM64(x24 + 0x70) = t71;
            IL2CPP_WRITE_BARRIER((x24 + 0x70), t71);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded world" /* string literal */, reader);
            t72 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t73 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadMoons(this, reader);
            if (MEM64((x24 + 0x70) + 0x8) == 0) {
                x0 = t73;
                goto L_1E03C1C;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64((x24 + 0x70) + 0x8), t73);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded moons" /* string literal */, reader);
            t74 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t75 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadSeedOptions(t74, reader);
            MEM64(x24 + 0x80) = t75;
            IL2CPP_WRITE_BARRIER((x24 + 0x80), t75);
            t76 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAutoTurretModuleData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded auto-turret module data" /* string literal */, reader);
            t77 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAutoFireComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded auto-fire component data" /* string literal */, reader);
            t78 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitCaptureCooldownTimes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded unit capture cooldown times" /* string literal */, reader);
            t79 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerFleetSettings(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded player fleet settings" /* string literal */, reader);
            t80 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadCustomSectorAppearances(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded custom sector appearances" /* string literal */, reader);
            t81 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitMass(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded unit mass" /* string literal */, reader);
            t82 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitCargoCapacity(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded unit cargo capacity" /* string literal */, reader);
            t83 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitScanRange(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded unit scan range" /* string literal */, reader);
            t84 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadInvulnerableUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded invulnerable units" /* string literal */, reader);
            t85 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadNoDestructionUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded no destruction units" /* string literal */, reader);
            t86 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFleetOrderAvailableCredits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded fleet order available credits" /* string literal */, reader);
            t87 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPersonCustomTitles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded person custom titles" /* string literal */, reader);
            t88 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadTriggerGroups(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded trigger groups" /* string literal */, reader);
            t89 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadDitchedUnits(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded ditched units" /* string literal */, reader);
            t90 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t91 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadEngineData(t90, reader);
            MEM64(x24 + 0x90) = t91;
            IL2CPP_WRITE_BARRIER((x24 + 0x90), t91);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded engine data" /* string literal */, reader);
            t92 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerUnitFleetSettings(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded player unit fleet settings" /* string literal */, reader);
            t93 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerDefaultFleetSettings(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.PrintStatus(x0, "Loaded player default fleet settings" /* string literal */, reader);
            L_1E03BC0:
            return x24;
            L_1E03BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03BEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03BF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03BF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03BFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03C04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03C0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03C14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E03C20:
            il2cpp_helper_0xB0EE7C(x8);
            L_1E03C28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E03F08;
            L_1E03ED0:
            il2cpp_helper_0xAF5570(x24);
            x24 = 0;
            goto L_1E03EE4;
            L_1E03EE4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            if (x24 == 0) goto L_1E03F9C;
            il2cpp_helper_0xAF5570(x24);
            L_1E03F08:
            if (x1 != 1) {
                x22 = x0;
                goto L_1E03F30;
            }
            t94 = __cxa_begin_catch(x0);
            t95 = __cxa_end_catch(t94);
            if (x23 != 0) {
                x0 = t95;
                x21 = 0;
                x22 = x0;
                x24 = MEM64(t94);
                goto L_1E03368;
            }
            x0 = t95;
            x21 = 0;
            x22 = x0;
            x24 = MEM64(t94);
            goto L_1E033C8;
            L_1E03F30:
            if (x23 == 0) {
                x24 = 0;
                goto L_1E03F98;
            }
            x24 = 0;
            L_1E03F38:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1E03F70;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E03F58:
            if (MEM64(x10 - 0x8) == x1) goto L_1E03F80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E03F58;
            }
            L_1E03F70:
            il2cpp_helper_0xB00148(x23);
            goto L_1E03F8C;
            L_1E03F80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E03F8C:
            t96 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E03F98:
            if (x24 != 0) goto L_1E03FA4;
            L_1E03F9C:
            _Unwind_Resume(x22);
            L_1E03FA4:
            il2cpp_helper_0xAF5570(x24);
            if (x23 != 0) {
                x22 = x0;
                goto L_1E03F38;
            }
            x22 = x0;
            goto L_1E03F98;
        }

        // RVA: 0x1E08CB0 Offset: 0x1E08CB0
        private void ReadPlayerDefaultFleetSettings(BinaryReader reader, SavedGame savedGame)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                goto L_1E08D10;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), savedGame, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E08D04;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerFleetSettingsCombined(this, reader);
            if (savedGame == 0) {
                x0 = t2;
                goto L_1E08D10;
            }
            MEM64(savedGame + 0xA8) = t2;
            IL2CPP_WRITE_BARRIER((savedGame + 0xA8), t2); // tail call
            return;
            L_1E08D04:
            return;
            L_1E08D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E08AF0 Offset: 0x1E08AF0
        private void ReadPlayerUnitFleetSettings(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A152) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E08B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            *(0x3B0A152) = 1;
            L_1E08B54:
            if (savedGame == 0) goto L_1E08CAC;
            if (MEM64(savedGame + 0xA0) != 0) {
                x19 = (savedGame + 0xA0);
                goto L_1E08B98;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            if (x0 == 0) goto L_1E08CAC;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64((savedGame + 0xA0)) = x0;
            IL2CPP_WRITE_BARRIER((savedGame + 0xA0), x0);
            x19 = (savedGame + 0xA0);
            L_1E08B98:
            if (reader == 0) goto L_1E08CAC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E08C94;
            x22 = t1;
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add()));
            L_1E08BCC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1E08CAC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerFleetSettingsCombined(this, reader);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1E08CAC;
            }
            MEM32(MEM64(x19) + 0x1C) = (MEM32(MEM64(x19) + 0x1C) + 1);
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = MEM64(x19);
                goto L_1E08CAC;
            }
            if (MEM64(MEM64(x19) + 0x18) >= MEM32(MEM64(MEM64(x19) + 0x10) + 0x18)) {
                x0 = MEM64(x19);
                x23 = x0;
                x9 = MEM64(x26);
                goto L_1E08C78;
            }
            MEM32(MEM64(x19) + 0x18) = (MEM64(MEM64(x19) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19) + 0x10) + MEM64(MEM64(x19) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19) + 0x10) + MEM64(MEM64(x19) + 0x18)) + 0x20), x0);
            goto L_1E08C8C;
            L_1E08C78:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1E08C8C:
            if (MEM64(MEM64(x19) + 0x18) != MEM32(MEM64(MEM64(x19) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E08BCC;
            }
            L_1E08C94:
            return;
            L_1E08CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E08D14 Offset: 0x1E08D14
        private ModelPlayerFleetSettingsCombined ReadPlayerFleetSettingsCombined(BinaryReader reader)
        {
            if ((*(0x3B0A153) & 1) != 0) {
                x19 = this;
                x20 = reader;
                goto L_1E08D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            *(0x3B0A153) = 1;
            L_1E08D48:
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadSectorTarget(this, reader);
            if (reader == 0) {
                x0 = t1;
                goto L_1E08E00;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFleetSettings(t2, reader);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerFleetSettingsItem(t3, reader);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            if (x0 == 0) goto L_1E08E00;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined.ctor(x0);
            MEM32(x0 + 0x20) = t2;
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            if (MEM64((x0 + 0x18)) == 0) {
                x0 = MEM64((x0 + 0x18));
                goto L_1E08E00;
            }
            MEM64(MEM64((x0 + 0x18)) + 0x38) = t4;
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x18)) + 0x38), t4);
            return x0;
            L_1E08E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E08E04 Offset: 0x1E08E04
        private ModelSectorTarget ReadSectorTarget(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E08E58;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E08E48;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, this.sectorsById, this.unitsById, this.fleetsById); // tail call
            L_1E08E48:
            return 0;
            L_1E08E58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E087F8 Offset: 0x1E087F8
        private void ReadDitchedUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A154) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E08848;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            *(0x3B0A154) = 1;
            L_1E08848:
            if (reader == 0) goto L_1E08968;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E0894C;
            x22 = t1;
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            L_1E0887C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E08944;
            if (savedGame == 0) {
                x0 = t3;
                goto L_1E08968;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1E08968;
            Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            MEM32((x0 + 0x10) + 0x8) = t3;
            if (MEM64(savedGame + 0x98) == 0) goto L_1E08968;
            MEM32(MEM64(savedGame + 0x98) + 0x1C) = (MEM32(MEM64(savedGame + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x98) + 0x10) == 0) goto L_1E08968;
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x23 = MEM64(savedGame + 0x98);
                x24 = x0;
                x9 = local_b0;
                goto L_1E0892C;
            }
            MEM32(MEM64(savedGame + 0x98) + 0x18) = (MEM64(MEM64(savedGame + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20), x0);
            goto L_1E08944;
            L_1E0892C:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1E08944:
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E0887C;
            }
            L_1E0894C:
            return;
            L_1E08968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0896C Offset: 0x1E0896C
        private ModelEngineData ReadEngineData(BinaryReader reader)
        {
            if ((*(0x3B0A155) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
                goto L_1E089A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            *(0x3B0A155) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            L_1E089A0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E08AEC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData.ctor(x0);
            if (reader == 0) goto L_1E08AEC;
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
            L_1E08AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E08524 Offset: 0x1E08524
        private void ReadTriggerGroups(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A156) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = savedGame;
                x20 = this;
                x21 = savedGame;
                goto L_1E08588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            *(0x3B0A156) = 1;
            L_1E08588:
            if (reader == 0) goto L_1E087F4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E08658;
            x0 = t1;
            x22 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            L_1E085BC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadTriggerGroup(x0, reader);
            if (savedGame == 0) {
                x0 = t2;
                goto L_1E087F4;
            }
            if (MEM64(savedGame + 0x88) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1E087F4;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x1C) = (MEM32(MEM64(savedGame + 0x88) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x88) + 0x10) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1E087F4;
            }
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x0 = MEM64(savedGame + 0x88);
                x23 = t2;
                x9 = MEM64(x24);
                goto L_1E08620;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x18) = (MEM64(MEM64(savedGame + 0x88) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20), t2);
            if (t2 != 0) {
                x23 = t2;
                goto L_1E08638;
            }
            goto L_1E087F4;
            L_1E08620:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            if (x23 == 0) goto L_1E087F4;
            L_1E08638:
            if (this.triggerGroupsById == 0) {
                x0 = this.triggerGroupsById;
                goto L_1E087F4;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.triggerGroupsById, MEM32(x23 + 0x10), x23);
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E085BC;
            }
            L_1E08658:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E087DC;
            x21 = t3;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            L_1E0868C:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) {
                x22 = t4;
                goto L_1E08738;
            }
            x22 = t4;
            x23 = t5;
            L_1E086C0:
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadTrigger(this, reader);
            if (x22 == 0) {
                x0 = t6;
                goto L_1E087F4;
            }
            if (MEM64(x22 + 0x38) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1E087F4;
            }
            MEM32(MEM64(x22 + 0x38) + 0x1C) = (MEM32(MEM64(x22 + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x38) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1E087F4;
            }
            if (MEM64(MEM64(x22 + 0x38) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                x9 = MEM64(x25);
                goto L_1E08720;
            }
            MEM32(MEM64(x22 + 0x38) + 0x18) = (MEM64(MEM64(x22 + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20), t6);
            goto L_1E08730;
            L_1E08720:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E08730:
            if (MEM64(MEM64(x22 + 0x38) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E086C0;
            }
            L_1E08738:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t7 < 1) goto L_1E087D0;
            x23 = t7;
            L_1E08758:
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadAction(this, reader);
            if (x22 == 0) {
                x0 = t8;
                goto L_1E087F4;
            }
            if (MEM64(x22 + 0x40) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1E087F4;
            }
            MEM32(MEM64(x22 + 0x40) + 0x1C) = (MEM32(MEM64(x22 + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x40) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1E087F4;
            }
            if (MEM64(MEM64(x22 + 0x40) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                x9 = MEM64(x26);
                goto L_1E087B8;
            }
            MEM32(MEM64(x22 + 0x40) + 0x18) = (MEM64(MEM64(x22 + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20) = t8;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20), t8);
            goto L_1E087C8;
            L_1E087B8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E087C8:
            if (MEM64(MEM64(x22 + 0x40) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E08758;
            }
            L_1E087D0:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1E0868C;
            }
            L_1E087DC:
            return;
            L_1E087F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E090A8 Offset: 0x1E090A8
        private ModelTriggerGroup ReadTriggerGroup(BinaryReader reader)
        {
            if ((*(0x3B0A157) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
                goto L_1E090DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            *(0x3B0A157) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            L_1E090DC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E091C8;
            Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup.ctor(x0);
            if (reader == 0) goto L_1E091C8;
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
            L_1E091C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E091CC Offset: 0x1E091CC
        private ModelTrigger ReadTrigger(BinaryReader reader)
        {
            if ((*(0x3B0A158) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b0a000;
                x20 = reader;
                x21 = this;
                goto L_1E09218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            *(0x3B0A158) = 1;
            x19 = 0x3b0a000;
            L_1E09218:
            if (reader == 0) goto L_1E09388;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Triggers.TriggerUtils.CreateModelTrigger(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1E09388;
            }
            MEM8(t2 + 0x10) = (t3 & 1);
            if (t1 == 0x64) {
                x19 = t2;
                goto L_1E09328;
            }
            if (t1 == 0x32c8) {
                x19 = t2;
                goto L_1E092D8;
            }
            if (t1 != 0x3e80) {
                x19 = t2;
                goto L_1E09374;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (MEM8(MEM64(t2) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                x19 = t2;
                goto L_1E0938C;
            }
            if (MEM64((MEM64(MEM64(t2) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                x19 = t2;
                goto L_1E0938C;
            }
            MEM64(t2 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((t2 + 0x18), t4);
            x19 = t2;
            goto L_1E09374;
            L_1E092D8:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1E0938C;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1E0938C;
            }
            MEM8(x19 + 0x11) = (t5 & 1);
            goto L_1E09374;
            L_1E09328:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1E0938C;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1E0938C;
            }
            MEM32(x19 + 0x14) = f0;
            L_1E09374:
            return x19;
            L_1E09388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E0938C:
            il2cpp_helper_0xB0EE7C(x19);
        }

        // RVA: 0x1E09394 Offset: 0x1E09394
        private ModelAction ReadAction(BinaryReader reader)
        {
            if ((*(0x3B0A159) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b0a000;
                x20 = reader;
                x21 = this;
                goto L_1E09434;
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
            *(0x3B0A159) = 1;
            x19 = 0x3b0a000;
            L_1E09434:
            if (reader == 0) goto L_1E09864;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Actions.ActionUtils.CreateModelAction(t1);
            if (t1 <= 0x1) {
                x19 = t2;
                x22 = t1;
                goto L_1E094BC;
            }
            if (t1 == 0x1) {
                x19 = t2;
                goto L_1E09684;
            }
            if (t1 == 0x1) {
                x19 = t2;
                goto L_1E09560;
            }
            if (t1 != 0x1) {
                x19 = t2;
                goto L_1E09850;
            }
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1E09864;
            }
            x0 = t3;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            x19 = t2;
            goto L_1E09640;
            L_1E094BC:
            if (x22 == 0x28a1) goto L_1E09768;
            if (x22 == 0x1) goto L_1E09624;
            if (x22 != 0x1) goto L_1E09850;
            if (x19 == 0) goto L_1E09870;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1E09868;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1E09868;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(reader, this.missionObjectivesById);
            MEM64(x19 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x19 + 0x10) + 0x8) = (t5 & 1);
            goto L_1E09850;
            L_1E09560:
            if (x19 == 0) goto L_1E09598;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1E09868;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1E09868;
            }
            L_1E09598:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t8 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(MEM64(x21 + 0x50), t6);
            if (t8 == 0) goto L_1E09850;
            if (MEM64(t8 + 0x60) == 0) {
                x0 = MEM64(t8 + 0x60);
                x20 = t7;
                goto L_1E09864;
            }
            if (t7 >= MEM32(MEM64(t8 + 0x60) + 0x18)) goto L_1E09850;
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(t8 + 0x60), t7);
            if (x19 == 0) {
                x0 = t9;
                x20 = t7;
                goto L_1E09864;
            }
            MEM64(x19 + 0x10) = t9;
            x0 = (x19 + 0x10);
            x1 = t9;
            goto L_1E0967C;
            L_1E09624:
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMission(x20, MEM64(x21 + 0x50));
            if (x19 == 0) {
                x0 = t10;
                goto L_1E09864;
            }
            x0 = t10;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            L_1E09640:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x10) + 0x12C)) {
                x1 = MEM64(x10);
                goto L_1E09868;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x10) + 0x12C)) - 0x8) != MEM64(x10)) {
                x1 = MEM64(x10);
                goto L_1E09868;
            }
            MEM64(x19 + 0x10) = x0;
            x0 = (x19 + 0x10);
            x1 = x0;
            L_1E0967C:
            IL2CPP_WRITE_BARRIER(x0, x1);
            goto L_1E09850;
            L_1E09684:
            if (x19 == 0) goto L_1E096BC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1E09868;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1E09868;
            }
            L_1E096BC:
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x228))(x20, MEM64(MEM64(x20) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t11 < 1) goto L_1E09850;
            x22 = t11;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1E096E4:
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            if (t12 == 0) goto L_1E0975C;
            if (x19 == 0) {
                x0 = t12;
                goto L_1E09864;
            }
            if (MEM64(x19 + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                goto L_1E09864;
            }
            MEM32(MEM64(x19 + 0x10) + 0x1C) = (MEM32(MEM64(x19 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                goto L_1E09864;
            }
            if (MEM64(MEM64(x19 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                x9 = MEM64(x23);
                goto L_1E0974C;
            }
            MEM32(MEM64(x19 + 0x10) + 0x18) = (MEM64(MEM64(x19 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20) = t12;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20), t12);
            goto L_1E0975C;
            L_1E0974C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E0975C:
            if (MEM64(MEM64(x19 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E096E4;
            }
            goto L_1E09850;
            L_1E09768:
            if (x19 == 0) goto L_1E097A0;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1E09868;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1E09868;
            }
            L_1E097A0:
            t13 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x298))(x20, MEM64(MEM64(x20) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (x19 == 0) {
                x0 = t13;
                goto L_1E09864;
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
            L_1E09850:
            return x19;
            L_1E09864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E09868:
            il2cpp_helper_0xB0EE7C(x19);
            L_1E09870:
            t18 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            IL2CPP_THROW_NULL_REFERENCE(t18);
        }

        // RVA: 0x1E0844C Offset: 0x1E0844C
        private void ReadPersonCustomTitles(BinaryReader reader)
        {
            if ((*(0x3B0A15A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E08484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            *(0x3B0A15A) = 1;
            L_1E08484:
            if (reader == 0) goto L_1E08520;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E0850C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            L_1E084B0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t2);
            if (t4 == 0) goto L_1E08504;
            MEM64(t4 + 0x40) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x40), t3);
            L_1E08504:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E084B0;
            }
            L_1E0850C:
            return;
            L_1E08520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0830C Offset: 0x1E0830C
        private void ReadFleetOrderAvailableCredits(BinaryReader reader)
        {
            if ((*(0x3B0A15B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E08360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            *(0x3B0A15B) = 1;
            L_1E08360:
            if (reader == 0) goto L_1E08448;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E08430;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            L_1E08394:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (((t3 >> 31) & 1) != 0) goto L_1E08428;
            if (t5 == 0) goto L_1E08428;
            if (MEM64(t5 + 0x68) == 0) {
                x0 = t5;
                goto L_1E08448;
            }
            if (MEM64(MEM64(t5 + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(t5 + 0x68) + 0x10);
                goto L_1E08448;
            }
            if (t3 >= MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) goto L_1E08428;
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(t5 + 0x68) + 0x10), t3);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E08448;
            }
            MEM32(t6 + 0x10) = t4;
            L_1E08428:
            if (t3 != MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E08394;
            }
            L_1E08430:
            return;
            L_1E08448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E08088 Offset: 0x1E08088
        private void ReadUnitCargoCapacity(BinaryReader reader)
        {
            if ((*(0x3B0A15C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E080C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A15C) = 1;
            L_1E080C0:
            if (reader == 0) goto L_1E08154;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E08140;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E080EC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E08138;
            if (MEM64(t2 + 0x80) == 0) goto L_1E08138;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x28) = 0;
            L_1E08138:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E080EC;
            }
            L_1E08140:
            return;
            L_1E08154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E08158 Offset: 0x1E08158
        private void ReadUnitScanRange(BinaryReader reader)
        {
            if ((*(0x3B0A15D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E08190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0A15D) = 1;
            L_1E08190:
            if (reader == 0) goto L_1E08228;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E08214;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<int>..ctor()));
            L_1E081BC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E0820C;
            if (MEM64(t2 + 0x80) == 0) goto L_1E0820C;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0x40) = 0;
            L_1E0820C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E081BC;
            }
            L_1E08214:
            return;
            L_1E08228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0822C Offset: 0x1E0822C
        private void ReadInvulnerableUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E08298;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E08288;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1E08268:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1E08280;
            MEM8(t2 + 0x90) = x22;
            L_1E08280:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E08268;
            }
            L_1E08288:
            return;
            L_1E08298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0829C Offset: 0x1E0829C
        private void ReadNoDestructionUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E08308;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E082F8;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1E082D8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1E082F0;
            MEM8(t2 + 0x91) = x22;
            L_1E082F0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E082D8;
            }
            L_1E082F8:
            return;
            L_1E08308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07FC0 Offset: 0x1E07FC0
        private void ReadUnitMass(BinaryReader reader)
        {
            if ((*(0x3B0A15E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E07FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A15E) = 1;
            L_1E07FF8:
            if (reader == 0) goto L_1E08084;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E08070;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E08024:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E08068;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(t2 + 0xC0) = 0;
            L_1E08068:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E08024;
            }
            L_1E08070:
            return;
            L_1E08084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E04D74 Offset: 0x1E04D74
        private void ReadUnitsUnderConstruction(BinaryReader reader)
        {
            if ((*(0x3B0A15F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E04DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A15F) = 1;
            L_1E04DB0:
            if (reader == 0) goto L_1E04E68;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E04E50;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E04DDC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1E04E48;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1E04E68;
            }
            MEM32(MEM64(t5 + 0x80) + 0x50) = (t3 & 0xff);
            MEM32(MEM64(t5 + 0x80) + 0x54) = f0;
            L_1E04E48:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E04DDC;
            }
            L_1E04E50:
            return;
            L_1E04E68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E04E6C Offset: 0x1E04E6C
        private void ReadUnitTotalDamageReceived(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E04EEC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E04EDC;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E04EA4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E04ED4;
            MEM32(t2 + 0x94) = f0;
            L_1E04ED4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E04EA4;
            }
            L_1E04EDC:
            return;
            L_1E04EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07F3C Offset: 0x1E07F3C
        private void ReadCustomSectorAppearances(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E07FBC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E07FAC;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E07F74:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadCustomSectorAppearance(t2, reader);
            if (t2 == 0) goto L_1E07FA4;
            MEM64(t2 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x88), t3);
            L_1E07FA4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E07F74;
            }
            L_1E07FAC:
            return;
            L_1E07FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E09884 Offset: 0x1E09884
        private ModelSectorAppearance ReadCustomSectorAppearance(BinaryReader reader)
        {
            if ((*(0x3B0A160) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
                goto L_1E098B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            *(0x3B0A160) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            L_1E098B8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E099A4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance.ctor(x0);
            if (reader == 0) goto L_1E099A4;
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
            L_1E099A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07DE0 Offset: 0x1E07DE0
        private void ReadPlayerFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B0A161) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E07E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B0A161) = 1;
            L_1E07E20:
            if (reader == 0) goto L_1E07F38;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E07F1C;
            x21 = t1;
            L_1E07E4C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E07F14;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E07F38;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1E07F38;
            MEM64(MEM64(t2 + 0x60) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x60) + 0x38), x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1E07F38;
            if (MEM64(MEM64(t2 + 0x60) + 0x38) == 0) goto L_1E07F38;
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x10) = (t3 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x11) = (t4 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x12) = (t5 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x13) = (t6 & 1);
            L_1E07F14:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E07E4C;
            }
            L_1E07F1C:
            return;
            L_1E07F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E08FC8 Offset: 0x1E08FC8
        private ModelPlayerFleetSettings ReadPlayerFleetSettingsItem(BinaryReader reader)
        {
            if ((*(0x3B0A162) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E08FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B0A162) = 1;
            L_1E08FF8:
            if (reader == 0) goto L_1E090A4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            if (x0 == 0) goto L_1E090A4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            MEM8(x0 + 0x10) = (t1 & 1);
            MEM8(x0 + 0x11) = (t2 & 1);
            MEM8(x0 + 0x12) = (t3 & 1);
            MEM8(x0 + 0x13) = (t4 & 1);
            return x0;
            L_1E090A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07D10 Offset: 0x1E07D10
        private void ReadUnitCaptureCooldownTimes(BinaryReader reader)
        {
            if ((*(0x3B0A163) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E07D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0A163) = 1;
            L_1E07D48:
            if (reader == 0) goto L_1E07DDC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E07DC8;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<double>..ctor()));
            L_1E07D74:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E07DC0;
            if (MEM64(t2 + 0x80) == 0) goto L_1E07DC0;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x10) = 0;
            L_1E07DC0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E07D74;
            }
            L_1E07DC8:
            return;
            L_1E07DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07A54 Offset: 0x1E07A54
        private void ReadAutoTurretModuleData(BinaryReader reader)
        {
            if ((*(0x3B0A164) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E07A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            *(0x3B0A164) = 1;
            L_1E07A8C:
            if (reader == 0) goto L_1E07B24;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E07B10;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            L_1E07AB8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E07B08;
            if (MEM64(t2 + 0x80) == 0) goto L_1E07B08;
            local_8 = 0;
            System.Nullable<Int32Enum>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0xBC) = 0;
            L_1E07B08:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E07AB8;
            }
            L_1E07B10:
            return;
            L_1E07B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E065C0 Offset: 0x1E065C0
        private void ReadNamedFleets(BinaryReader reader)
        {
            if ((*(0x3B0A165) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E065F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            *(0x3B0A165) = 1;
            L_1E065F8:
            if (reader == 0) goto L_1E06694;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E06680;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            L_1E06624:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (t4 == 0) goto L_1E06678;
            MEM64(t4 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x18), t3);
            L_1E06678:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E06624;
            }
            L_1E06680:
            return;
            L_1E06694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E04A9C Offset: 0x1E04A9C
        private void ReadUnitRadii(BinaryReader reader)
        {
            if ((*(0x3B0A166) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E04AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A166) = 1;
            L_1E04AE8:
            if (reader == 0) goto L_1E04BA4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E04B88;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E04B1C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) goto L_1E04B80;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x24));
            MEM64(t4 + 0xB8) = 0;
            L_1E04B80:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E04B1C;
            }
            L_1E04B88:
            return;
            L_1E04BA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0795C Offset: 0x1E0795C
        private ModelSeedOptions ReadSeedOptions(BinaryReader reader)
        {
            if ((*(0x3B0A167) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E07988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            *(0x3B0A167) = 1;
            L_1E07988:
            if (reader == 0) goto L_1E07A50;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E07A3C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            if (x0 == 0) goto L_1E07A50;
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
            goto L_1E07A40;
            L_1E07A3C:
            x20 = 0;
            L_1E07A40:
            return x20;
            L_1E07A50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E078CC Offset: 0x1E078CC
        private IEnumerable<ModelMoon> ReadMoons(BinaryReader reader)
        {
            if ((*(0x3B0A168) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadMoons>d__41));
                goto L_1E07908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadMoons>d__41));
            *(0x3B0A168) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadMoons>d__41));
            L_1E07908:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E07958;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadMoons>d__41.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E07958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07688 Offset: 0x1E07688
        private ModelScenarioData ReadScenarioData(BinaryReader reader)
        {
            if ((*(0x3B0A169) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
                goto L_1E076DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            *(0x3B0A169) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            L_1E076DC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E078C8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData.ctor(x0);
            if (reader == 0) goto L_1E078C8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            if ((t1 & 1) == 0) {
                x20 = x0;
                goto L_1E0772C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x10) = f0;
            x20 = x0;
            L_1E0772C:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1E07794;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            if (x0 == 0) goto L_1E078C8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner.ctor(x0);
            MEM64(x20 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x0);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x20)) == 0) {
                x0 = t4;
                goto L_1E078C8;
            }
            MEM64(MEM64((x20 + 0x20)) + 0x10) = f0;
            L_1E07794:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) goto L_1E07824;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            if (x0 == 0) goto L_1E078C8;
            Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData.ctor(x0);
            MEM64(x20 + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t6;
                goto L_1E078C8;
            }
            MEM32(MEM64((x20 + 0x28)) + 0x10) = t6;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t7;
                goto L_1E078C8;
            }
            MEM64(MEM64((x20 + 0x28)) + 0x18) = t7;
            IL2CPP_WRITE_BARRIER((MEM64((x20 + 0x28)) + 0x18), t7);
            L_1E07824:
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
            L_1E078C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07550 Offset: 0x1E07550
        private void ReadAllFactionTransactions(BinaryReader reader)
        {
            if ((*(0x3B0A16A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E07588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            *(0x3B0A16A) = 1;
            L_1E07588:
            if (reader == 0) goto L_1E07684;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E07670;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            L_1E075B8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E07664;
            x22 = t2;
            x23 = t3;
            L_1E075EC:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionTransaction(this, reader);
            if (x22 == 0) {
                x0 = t4;
                goto L_1E07684;
            }
            if (MEM64(x22 + 0xF0) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1E07684;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x1C) = (MEM32(MEM64(x22 + 0xF0) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xF0) + 0x10) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1E07684;
            }
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1E0764C;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x18) = (MEM64(MEM64(x22 + 0xF0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20), t4);
            goto L_1E0765C;
            L_1E0764C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E0765C:
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E075EC;
            }
            L_1E07664:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1E075B8;
            }
            L_1E07670:
            return;
            L_1E07684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E099A8 Offset: 0x1E099A8
        private ModelFactionTransaction ReadFactionTransaction(BinaryReader reader)
        {
            if ((*(0x3B0A16B) & 1) != 0) {
                x1 = reader;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
                goto L_1E099F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0A16B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            L_1E099F0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E09B50;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction.ctor(x0);
            if (reader == 0) goto L_1E09B50;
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
                goto L_1E09B34;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t10);
            x19 = x0;
            x8 = 0;
            goto L_1E09B38;
            L_1E09B34:
            x8 = 0;
            L_1E09B38:
            MEM64(x19 + 0x40) = x8;
            return x19;
            L_1E09B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07208 Offset: 0x1E07208
        private ModelPlayer ReadGamePlayer(BinaryReader reader)
        {
            if ((*(0x3B0A16C) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
                goto L_1E07284;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            *(0x3B0A16C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            L_1E07284:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0754C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer.ctor(x0);
            if (reader == 0) goto L_1E0754C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1E07344;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E072C8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1E0733C;
            if (MEM64(x21 + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1E0754C;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1E0754C;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1E0732C;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E0733C;
            L_1E0732C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E0733C:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E072C8;
            }
            L_1E07344:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E073E0;
            x22 = t3;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            L_1E0736C:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerMessage(this, reader);
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t4;
                goto L_1E0754C;
            }
            MEM32(MEM64(x21 + 0x18) + 0x1C) = (MEM32(MEM64(x21 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x18) + 0x10) == 0) {
                x0 = t4;
                goto L_1E0754C;
            }
            if (MEM64(MEM64(x21 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x1 = t4;
                x23 = MEM64(x21 + 0x18);
                x9 = MEM64(x24);
                goto L_1E073C4;
            }
            MEM32(MEM64(x21 + 0x18) + 0x18) = (MEM64(MEM64(x21 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20), t4);
            goto L_1E073D8;
            L_1E073C4:
            System.Collections.Generic.List<object>.AddWithResize(x23, x1);
            L_1E073D8:
            if (MEM64(MEM64(x21 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E0736C;
            }
            L_1E073E0:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) goto L_1E074C8;
            x22 = t5;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            L_1E07410:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E0754C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage.ctor(x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerMessage(this, reader);
            MEM64(x0 + 0x10) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t7);
            if (MEM64(x21 + 0x20) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1E0754C;
            }
            MEM32(MEM64(x21 + 0x20) + 0x1C) = (MEM32(MEM64(x21 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1E0754C;
            }
            if (MEM64(MEM64(x21 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x20);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1E074AC;
            }
            MEM32(MEM64(x21 + 0x20) + 0x18) = (MEM64(MEM64(x21 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20), x0);
            goto L_1E074C0;
            L_1E074AC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1E074C0:
            if (MEM64(MEM64(x21 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E07410;
            }
            L_1E074C8:
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerWaypointIfSet(this, reader);
            MEM64(x21 + 0x30) = t8;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t8);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t10 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.missionsById, t9);
            MEM64(x21 + 0x28) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), t10);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerStats(this, reader, x21);
            return x21;
            L_1E0754C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E09DE8 Offset: 0x1E09DE8
        private void ReadPlayerStats(BinaryReader reader, ModelPlayer player)
        {
            if ((*(0x3B0A16D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = player;
                x20 = player;
                x21 = this;
                goto L_1E09E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            *(0x3B0A16D) = 1;
            L_1E09E3C:
            if (reader == 0) goto L_1E09F94;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x0 = t1;
                goto L_1E09F3C;
            }
            if (player == 0) {
                x0 = t1;
                goto L_1E09F94;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t1;
                goto L_1E09F94;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) != 0) {
                x22 = t1;
                goto L_1E09EB0;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelSector>));
            if (x0 == 0) goto L_1E09F94;
            System.Collections.Generic.List<object>.ctor(x0, 0x40);
            MEM64((MEM64(player + 0x40) + 0x10)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(player + 0x40) + 0x10), x0);
            x22 = t1;
            L_1E09EB0:
            x23 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1E09EB8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E09F34;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t2;
                goto L_1E09F94;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1E09F94;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1E09F94;
            }
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1E09F24;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E09F34;
            L_1E09F24:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E09F34:
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E09EB8;
            }
            L_1E09F3C:
            if (player == 0) goto L_1E09F94;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x248))(reader, MEM64(MEM64(reader) + 0x250), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t3;
                goto L_1E09F94;
            }
            MEM64(MEM64(player + 0x40) + 0x18) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t4;
                goto L_1E09F94;
            }
            MEM32(MEM64(player + 0x40) + 0x20) = t4;
            return;
            L_1E09F94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E09D98 Offset: 0x1E09D98
        private ModelPlayerWaypoint ReadPlayerWaypointIfSet(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E09DE4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E09DD4;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPlayerWaypoint(this, reader); // tail call
            L_1E09DD4:
            return 0;
            L_1E09DE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E09F98 Offset: 0x1E09F98
        public ModelPlayerWaypoint ReadPlayerWaypoint(BinaryReader reader)
        {
            if ((*(0x3B0A16E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
                goto L_1E09FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            *(0x3B0A16E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            L_1E09FD4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0A070;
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
            if (reader == 0) goto L_1E0A070;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x30) = (t3 & 1);
            return x0;
            L_1E0A070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E09B54 Offset: 0x1E09B54
        public ModelPlayerMessage ReadPlayerMessage(BinaryReader reader)
        {
            if ((*(0x3B0A16F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
                goto L_1E09B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            *(0x3B0A16F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            L_1E09B90:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E09D94;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage.ctor(x0);
            if (reader == 0) goto L_1E09D94;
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
                goto L_1E09CE8;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = t10;
            x20 = x0;
            goto L_1E09D80;
            L_1E09CE8:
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
            L_1E09D80:
            return x20;
            L_1E09D94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07178 Offset: 0x1E07178
        private IEnumerable<ModelMission> ReadMissions(BinaryReader reader)
        {
            if ((*(0x3B0A170) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadMissions>d__50));
                goto L_1E071B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadMissions>d__50));
            *(0x3B0A170) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadMissions>d__50));
            L_1E071B4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E07204;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadMissions>d__50.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E07204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E070E8 Offset: 0x1E070E8
        private IEnumerable<ModelFleetSpawner> ReadFleetSpawners(BinaryReader reader)
        {
            if ((*(0x3B0A171) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadFleetSpawners>d__51));
                goto L_1E07124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadFleetSpawners>d__51));
            *(0x3B0A171) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadFleetSpawners>d__51));
            L_1E07124:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E07174;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadFleetSpawners>d__51.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E07174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E06EB0 Offset: 0x1E06EB0
        private void ReadFactionMercenaryData(BinaryReader reader)
        {
            if ((*(0x3B0A172) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E06F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting mercenary faction {0} to have FactionAI" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info for faction {0}" /* string literal */);
            *(0x3B0A172) = 1;
            L_1E06F30:
            if (reader == 0) goto L_1E070E4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E070C4;
            x21 = t1;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x27 = &slot("loading mercenary info" /* string literal */);
            x28 = &slot(typeof(int));
            L_1E06F74:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t5 == 0) {
                x22 = t2;
                goto L_1E07038;
            }
            if (t6 == 0) {
                x22 = t2;
                x23 = t3;
                goto L_1E07044;
            }
            if (MEM64(t5 + 0xE0) == 0) {
                x22 = t2;
                goto L_1E0708C;
            }
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E070E4;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo.ctor(x0);
            MEM64(x0 + 0x18) = f0;
            MEM64(x0 + 0x10) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t6);
            MEM64(MEM64(t5 + 0xE0) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0xE0) + 0x50), x0);
            goto L_1E07080;
            L_1E07038:
            x0 = x22;
            x1 = MEM64(x27);
            goto L_1E07078;
            L_1E07044:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t7 = System.String.Format("loading mercenary info for faction {0}" /* string literal */, x0);
            x0 = x23;
            x1 = t7;
            L_1E07078:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1E07080:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E06F74;
            }
            goto L_1E070C4;
            L_1E0708C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t8 = System.String.Format("Expecting mercenary faction {0} to have FactionAI" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1E07080;
            L_1E070C4:
            return;
            L_1E070E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E06D68 Offset: 0x1E06D68
        private void ReadFactionAIExcludedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A173) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E06DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B0A173) = 1;
            L_1E06DA0:
            if (reader == 0) goto L_1E06EAC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E06E98;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E06DD0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E06E8C;
            x22 = t2;
            x23 = t3;
            L_1E06E04:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (x22 == 0) goto L_1E06E84;
            if (t4 == 0) goto L_1E06E84;
            if (MEM64(x22 + 0xE0) == 0) goto L_1E06E84;
            if (MEM64(MEM64(x22 + 0xE0) + 0x48) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1E06EAC;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1E06EAC;
            }
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1E06E74;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20), t4);
            goto L_1E06E84;
            L_1E06E74:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E06E84:
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) != MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E06E04;
            }
            L_1E06E8C:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1E06DD0;
            }
            L_1E06E98:
            return;
            L_1E06EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E06C7C Offset: 0x1E06C7C
        private void ReadAllFactionAIsAndBountyBoards(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E06D64;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E06D54;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E06CB4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x22 = t2;
                goto L_1E06D18;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.FactionAIReader.Read(reader, t4, this.sectorsById);
            if (t2 == 0) {
                x0 = t5;
                goto L_1E06D64;
            }
            MEM64(t2 + 0xE0) = t5;
            IL2CPP_WRITE_BARRIER((t2 + 0xE0), t5);
            x22 = t2;
            L_1E06D18:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_1E06D4C;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionBountyBoard(this, reader);
            if (x22 == 0) {
                x0 = t7;
                goto L_1E06D64;
            }
            MEM64(x22 + 0xE8) = t7;
            IL2CPP_WRITE_BARRIER((x22 + 0xE8), t7);
            L_1E06D4C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E06CB4;
            }
            L_1E06D54:
            return;
            L_1E06D64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0A074 Offset: 0x1E0A074
        private ModelFactionBountyBoard ReadFactionBountyBoard(BinaryReader reader)
        {
            if ((*(0x3B0A174) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
                goto L_1E0A0BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            *(0x3B0A174) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            L_1E0A0BC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0A188;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard.ctor(x0);
            if (reader == 0) goto L_1E0A188;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1E0A174;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            L_1E0A100:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionBountyBoardItem(this, reader);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t2;
                goto L_1E0A188;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1E0A188;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(x21 + 0x10);
                goto L_1E0A158;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E0A16C;
            L_1E0A158:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E0A16C:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E0A100;
            }
            L_1E0A174:
            return x21;
            L_1E0A188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0A18C Offset: 0x1E0A18C
        private ModelFactionBountyBoardItem ReadFactionBountyBoardItem(BinaryReader reader)
        {
            if ((*(0x3B0A175) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
                goto L_1E0A1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0A175) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            L_1E0A1D8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0A2FC;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadPerson(reader, this.peopleById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            if (reader == 0) goto L_1E0A2FC;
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
                goto L_1E0A2C0;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            x21 = x0;
            x8 = 0;
            x9 = 0;
            L_1E0A2C0:
            MEM64(x21 + 0x40) = x9;
            MEM64(x21 + 0x48) = x8;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            MEM64(x21 + 0x50) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t7);
            return x21;
            L_1E0A2FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E06B68 Offset: 0x1E06B68
        private void ReadJobs(BinaryReader reader)
        {
            if ((*(0x3B0A176) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E06B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            *(0x3B0A176) = 1;
            L_1E06B9C:
            if (reader == 0) goto L_1E06C78;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E06C68;
            x21 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            L_1E06BC8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.JobReader.Read(reader, t2, this.sectorsById, this.factionsById, this.unitsById);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E06C78;
            }
            if (MEM64(t3 + 0x30) == 0) goto L_1E06C60;
            if (MEM64(MEM64(t3 + 0x30) + 0xA8) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1E06C78;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) = (MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1E06C78;
            }
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                x9 = MEM64(x22);
                goto L_1E06C50;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) = (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20), t3);
            goto L_1E06C60;
            L_1E06C50:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E06C60:
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) != MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E06BC8;
            }
            L_1E06C68:
            return;
            L_1E06C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E06A18 Offset: 0x1E06A18
        private void ReadFactionLeaders(BinaryReader reader)
        {
            if ((*(0x3B0A177) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E06A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction leaders" /* string literal */);
            *(0x3B0A177) = 1;
            L_1E06A6C:
            if (reader == 0) goto L_1E06B64;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E06B4C;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            x27 = &slot("loading faction leaders" /* string literal */);
            L_1E06AA8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t3);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E06B20;
            }
            if (t5 == 0) {
                x23 = t3;
                goto L_1E06B34;
            }
            MEM64(t4 + 0xD8) = t5;
            IL2CPP_WRITE_BARRIER((t4 + 0xD8), t5);
            goto L_1E06B44;
            L_1E06B20:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x27));
            goto L_1E06B44;
            L_1E06B34:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownPersonMessage(x23, MEM64(x27));
            L_1E06B44:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E06AA8;
            }
            L_1E06B4C:
            return;
            L_1E06B64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E068B0 Offset: 0x1E068B0
        private void ReadNpcPilots(BinaryReader reader)
        {
            if ((*(0x3B0A178) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E068F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            *(0x3B0A178) = 1;
            L_1E068F4:
            if (reader == 0) goto L_1E06A14;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E06A00;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            L_1E06928:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadNpcPilot(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E06A14;
            }
            if (MEM64(t2 + 0x20) == 0) {
                x22 = t2;
                goto L_1E06950;
            }
            MEM64(MEM64(t2 + 0x20) + 0x78) = t2;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x20) + 0x78), t2);
            x22 = t2;
            L_1E06950:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t3);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (MEM64((x22 + 0x10)) == 0) goto L_1E069F8;
            if (MEM64(MEM64((x22 + 0x10)) + 0x78) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1E06A14;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1E06A14;
            }
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                x9 = MEM64(x25);
                goto L_1E069E4;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) = (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20), x22);
            goto L_1E069F8;
            L_1E069E4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E069F8:
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E06928;
            }
            L_1E06A00:
            return;
            L_1E06A14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0A300 Offset: 0x1E0A300
        private ModelNpcPilot ReadNpcPilot(BinaryReader reader)
        {
            if ((*(0x3B0A179) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
                goto L_1E0A348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            *(0x3B0A179) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            L_1E0A348:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0A3E8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot.ctor(x0);
            if (reader == 0) goto L_1E0A3E8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t1);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1E0A3E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E06698 Offset: 0x1E06698
        private IEnumerable<ModelPerson> ReadPeople(BinaryReader reader, out ModelPerson playerPerson)
        {
            if ((*(0x3B0A17A) & 1) != 0) {
                x19 = playerPerson;
                x2 = playerPerson;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
                goto L_1E066F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPerson>));
            *(0x3B0A17A) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
            L_1E066F8:
            local_c = 0;
            MEM64(playerPerson) = 0;
            IL2CPP_WRITE_BARRIER(playerPerson, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E06808;
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            if (reader == 0) goto L_1E06808;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1E067EC;
            }
            x22 = x0;
            x23 = t1;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            L_1E0675C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPerson(this, reader, (sp + 12));
            if (0 == 0) {
                x0 = t2;
                x24 = t2;
                goto L_1E06788;
            }
            MEM64(playerPerson) = t2;
            IL2CPP_WRITE_BARRIER(playerPerson, t2);
            x24 = t2;
            L_1E06788:
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) goto L_1E06808;
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x9 = MEM64(x25);
                goto L_1E067CC;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x24);
            goto L_1E067E4;
            L_1E067CC:
            System.Collections.Generic.List<object>.AddWithResize(x22, x24);
            L_1E067E4:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E0675C;
            }
            L_1E067EC:
            return x22;
            L_1E06808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0A3EC Offset: 0x1E0A3EC
        private ModelPerson ReadPerson(BinaryReader reader, out bool isPlayer)
        {
            if ((*(0x3B0A17B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = isPlayer;
                x20 = isPlayer;
                x22 = this;
                goto L_1E0A468;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            IL2CPP_RUNTIME_CLASS_INIT("loading person id {0}" /* string literal */);
            *(0x3B0A17B) = 1;
            L_1E0A468:
            if (reader == 0) goto L_1E0A864;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            if (x0 == 0) goto L_1E0A864;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPerson.ctor(x0);
            MEM32(x0 + 0x20) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x21 = x0;
                x23 = t1;
                x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
                x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                x8 = MEM64(reader);
                goto L_1E0A504;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            x21 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            goto L_1E0A548;
            L_1E0A504:
            t5 = INDIRECT_CALL(MEM64(x8 + 0x298))(reader, MEM64(x8 + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t5);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x38) = t6;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), t6);
            L_1E0A548:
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
                goto L_1E0A678;
            }
            if (t15 != 0) {
                x0 = t15;
                x22 = t15;
                goto L_1E0A678;
            }
            local_c = x23;
            il2cpp_helper_0xB0EA88(typeof(int));
            t16 = System.String.Format("loading person id {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t14, t16);
            x22 = t15;
            goto L_1E0A6DC;
            L_1E0A678:
            if (x22 == 0) goto L_1E0A6DC;
            if (MEM64(x22 + 0x80) == 0) goto L_1E0A864;
            if (MEM64(MEM64(x22 + 0x80) + 0xB0) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1E0A864;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1E0A864;
            }
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                x9 = methodof(System.Collections.Generic.List<ModelPerson>.Add());
                goto L_1E0A6E4;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20), x21);
            goto L_1E0A6F8;
            L_1E0A6DC:
            x24 = 1;
            goto L_1E0A70C;
            L_1E0A6E4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1E0A6F8:
            MEM64(x21 + 0x68) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), x22);
            x24 = 0;
            L_1E0A70C:
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((x24 & 1) != 0) goto L_1E0A748;
            if ((t17 & 1) == 0) goto L_1E0A748;
            if (x22 == 0) {
                x0 = t17;
                goto L_1E0A864;
            }
            if (MEM64(x22 + 0x80) == 0) {
                x0 = MEM64(x22 + 0x80);
                goto L_1E0A864;
            }
            MEM64(MEM64(x22 + 0x80) + 0xA8) = x21;
            IL2CPP_WRITE_BARRIER((MEM64(x22 + 0x80) + 0xA8), x21);
            MEM8(x21 + 0x70) = (t17 & 1);
            L_1E0A748:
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
            if ((t27 & 1) == 0) goto L_1E0A848;
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadNpcPilotSettings(reader);
            MEM64(x21 + 0x18) = t28;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), t28);
            L_1E0A848:
            return x21;
            L_1E0A864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0A868 Offset: 0x1E0A868
        private static ModelNpcPilotSettings ReadNpcPilotSettings(BinaryReader reader)
        {
            if ((*(0x3B0A17C) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
                goto L_1E0A89C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            *(0x3B0A17C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            L_1E0A89C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0A928;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings.ctor(x0);
            if (reader == 0) goto L_1E0A928;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1E0A928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E06498 Offset: 0x1E06498
        private IEnumerable<ModelFleet> ReadFleets(BinaryReader reader)
        {
            if ((*(0x3B0A17D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E064E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleet>));
            *(0x3B0A17D) = 1;
            L_1E064E4:
            if (reader == 0) goto L_1E065BC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFleet>));
            if (x0 == 0) goto L_1E065BC;
            System.Collections.Generic.List<object>.ctor(x0);
            if (t1 < 1) {
                x22 = x0;
                goto L_1E065A8;
            }
            x21 = t1;
            x22 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            L_1E0653C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFleet(this, reader);
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x0 = t2;
                goto L_1E065BC;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1E0658C;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), t2);
            goto L_1E065A0;
            L_1E0658C:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1E065A0:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E0653C;
            }
            L_1E065A8:
            return x22;
            L_1E065BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0A92C Offset: 0x1E0A92C
        private ModelFleet ReadFleet(BinaryReader reader)
        {
            if ((*(0x3B0A17E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
                goto L_1E0A980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            *(0x3B0A17E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            L_1E0A980:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0AB50;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleet.ctor(x0);
            if (reader == 0) goto L_1E0AB50;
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
                goto L_1E0AAE0;
            }
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, this.sectorsById, this.unitsById, this.fleetsById);
            MEM64(x0 + 0x50) = t10;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), t10);
            x20 = x0;
            L_1E0AAE0:
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x58) = (t11 & 1);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x84) = t12;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) goto L_1E0AB3C;
            t14 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFleetSettings(t13, reader);
            MEM64(x20 + 0x60) = t14;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t14);
            L_1E0AB3C:
            return x20;
            L_1E0AB50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0680C Offset: 0x1E0680C
        private void ReadFleetOrders(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E068AC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E06898;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E06848:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E068AC;
            }
            local_0 = this.passengerGroupsById;
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadOrders(reader, MEM32(t2 + 0x10), this.factionsById, this.sectorsById, this.unitsById, this.fleetsById, this.patrolPathsById, this.peopleById);
            MEM64(t2 + 0x68) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x68), t3);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E06848;
            }
            L_1E06898:
            return;
            L_1E068AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E08E5C Offset: 0x1E08E5C
        private ModelFleetSettings ReadFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B0A17F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
                goto L_1E08E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            *(0x3B0A17F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            L_1E08E90:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E08FC4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings.ctor(x0);
            if (reader == 0) goto L_1E08FC4;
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
            L_1E08FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E06070 Offset: 0x1E06070
        private void ReadHangars(BinaryReader reader)
        {
            if ((*(0x3B0A180) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x20 = this;
                x21 = reader;
                goto L_1E06138;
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
            *(0x3B0A180) = 1;
            L_1E06138:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (reader == 0) goto L_1E06454;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_4 = t1;
            if (t1 < 1) goto L_1E06434;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = 0;
            L_1E06178:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadHangerItems(t2, reader);
            t4 = System.Linq.Enumerable.ToList<ValueTuple<int, int>>(t3);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) {
                x22 = t2;
                goto L_1E0640C;
            }
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                x23 = t5;
                goto L_1E06454;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0xA0) != 0) {
                x0 = t5;
                x19 = reader;
                x22 = t2;
                x23 = t5;
                x24 = t4;
                goto L_1E0620C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData));
            if (x0 == 0) {
                x23 = t5;
                goto L_1E06454;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0xA0)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0xA0), x0);
            x22 = t2;
            x23 = t5;
            x24 = t4;
            L_1E0620C:
            if (x24 == 0) goto L_1E06454;
            t6 = System.Collections.Generic.List<ValueTuple<int, int>>.GetEnumerator(x24);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1E06238:
            t7 = System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1E06368;
            }
            if (((x24 >> 31) & 1) != 0) {
                x0 = t7;
                goto L_1E06238;
            }
            t8 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t8 == 0) goto L_1E06308;
            if (MEM64(x23 + 0x80) == 0) {
                x0 = t8;
                goto L_1E06384;
            }
            if (MEM64(MEM64(x23 + 0x80) + 0xA0) == 0) {
                x0 = t8;
                goto L_1E063A4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem));
            if (x0 == 0) goto L_1E0639C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem.ctor(x0);
            MEM64(x0 + 0x10) = t8;
            MEM32((x0 + 0x10) + 0x8) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t8);
            if (MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) == 0) goto L_1E0638C;
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) == 0) goto L_1E06394;
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10);
                x25 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>.Add());
                goto L_1E0634C;
            }
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E06238;
            L_1E06308:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(typeof(int));
            t9 = System.String.Format("loading hangars. Unknown docked unit inside unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t9);
            goto L_1E06238;
            L_1E0634C:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            goto L_1E06238;
            L_1E06368:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            goto L_1E06424;
            L_1E06384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E06454;
            L_1E0638C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E06454;
            L_1E06394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E06454;
            L_1E0639C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E06454;
            L_1E063A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E06454;
            L_1E0640C:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, "loading hangars. Unknown hangar unit." /* string literal */);
            L_1E06424:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1E06178;
            }
            L_1E06434:
            return;
            L_1E06454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x24 = 0;
            goto L_1E0646C;
            L_1E0646C:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            if (x24 != 0) goto L_1E0648C;
            _Unwind_Resume(x23);
            L_1E0648C:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E0AF48 Offset: 0x1E0AF48
        private IEnumerable<ValueTuple<int, int>> ReadHangerItems(BinaryReader reader)
        {
            if ((*(0x3B0A181) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadHangerItems>d__69));
                goto L_1E0AF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadHangerItems>d__69));
            *(0x3B0A181) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadHangerItems>d__69));
            L_1E0AF7C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0AFB8;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadHangerItems>d__69.ctor(x0, -2);
            MEM64(x0 + 0x28) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), reader);
            return x0;
            L_1E0AFB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E05F74 Offset: 0x1E05F74
        private void ReadWormholes(BinaryReader reader)
        {
            if ((*(0x3B0A182) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E05FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data" /* string literal */);
            *(0x3B0A182) = 1;
            L_1E05FB8:
            if (reader == 0) goto L_1E0606C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E06058;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot("loading wormhole data" /* string literal */);
            L_1E05FEC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadWormholeData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E06040;
            }
            MEM64(t4 + 0xA0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xA0), t3);
            goto L_1E06050;
            L_1E06040:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, MEM64(x25));
            L_1E06050:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E05FEC;
            }
            L_1E06058:
            return;
            L_1E0606C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0AFBC Offset: 0x1E0AFBC
        private ModelUnitWormholeData ReadWormholeData(BinaryReader reader, int unitId)
        {
            if ((*(0x3B0A183) & 1) != 0) {
                x1 = reader;
                x19 = unitId;
                x2 = unitId;
                x21 = this;
                x22 = reader;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
                goto L_1E0B040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */);
            *(0x3B0A183) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            L_1E0B040:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E0B1EC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData.ctor(x0);
            if (reader == 0) goto L_1E0B1EC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                x25 = &slot(typeof(int));
                x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
                goto L_1E0B0F8;
            }
            local_c = unitId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading wormhole data for unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t1, t3);
            x20 = x0;
            x25 = &slot(typeof(int));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            L_1E0B0F8:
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
            if (MEM8(x20 + 0x18) == 0) goto L_1E0B1D0;
            if (MEM64((x20 + 0x40)) != 0) goto L_1E0B1D0;
            local_8 = unitId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t8 = System.String.Format("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.MissingSectorMessage(t8);
            L_1E0B1D0:
            return x20;
            L_1E0B1EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E05E44 Offset: 0x1E05E44
        private void ReadPassengerGroups(BinaryReader reader)
        {
            if ((*(0x3B0A184) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E05E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            *(0x3B0A184) = 1;
            L_1E05E88:
            if (reader == 0) goto L_1E05F70;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05F5C;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            L_1E05EBC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadPassengerGroup(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E05F70;
            }
            if (MEM64(t2 + 0x18) == 0) goto L_1E05F54;
            if (MEM64(MEM64(t2 + 0x18) + 0x98) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1E05F70;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) = (MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1E05F70;
            }
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                x22 = t2;
                x9 = MEM64(x23);
                goto L_1E05F28;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) = (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20), t2);
            x22 = t2;
            goto L_1E05F3C;
            L_1E05F28:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E05F3C:
            if (this.passengerGroupsById == 0) {
                x0 = this.passengerGroupsById;
                goto L_1E05F70;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.passengerGroupsById, MEM32(x22 + 0x10), x22);
            L_1E05F54:
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) != MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E05EBC;
            }
            L_1E05F5C:
            return;
            L_1E05F70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0B1F0 Offset: 0x1E0B1F0
        private ModelPassengerGroup ReadPassengerGroup(BinaryReader reader)
        {
            if ((*(0x3B0A185) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
                goto L_1E0B23C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            *(0x3B0A185) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            L_1E0B23C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0B384;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup.ctor(x0);
            if (reader == 0) goto L_1E0B384;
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
            L_1E0B384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E05D48 Offset: 0x1E05D48
        private void ReadAllFactionIntel(BinaryReader reader)
        {
            if ((*(0x3B0A186) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E05D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel" /* string literal */);
            *(0x3B0A186) = 1;
            L_1E05D8C:
            if (reader == 0) goto L_1E05E40;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05E2C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading intel" /* string literal */);
            L_1E05DC0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionIntel(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E05E14;
            }
            MEM64(t4 + 0xB8) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB8), t3);
            goto L_1E05E24;
            L_1E05E14:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1E05E24:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E05DC0;
            }
            L_1E05E2C:
            return;
            L_1E05E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0B388 Offset: 0x1E0B388
        private ModelFactionIntel ReadFactionIntel(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A187) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
                goto L_1E0B420;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel for faction {0}" /* string literal */);
            *(0x3B0A187) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            L_1E0B420:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E0B758;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel.ctor(x0);
            if (reader == 0) goto L_1E0B758;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                x23 = t2;
                x25 = &slot(typeof(int));
                x26 = &slot("loading intel for faction {0}" /* string literal */);
                goto L_1E0B560;
            }
            x22 = x0;
            x23 = t2;
            x24 = t1;
            x25 = &slot(typeof(int));
            x26 = &slot("loading intel for faction {0}" /* string literal */);
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1E0B494:
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, x23);
            if (t3 == 0) goto L_1E0B4F8;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1E0B758;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1E0B758;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                x9 = MEM64(x28);
                goto L_1E0B530;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t3);
            goto L_1E0B540;
            L_1E0B4F8:
            local_1c = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t4 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(x23, t4);
            goto L_1E0B540;
            L_1E0B530:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E0B540:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = t5;
                x24 = (x24 - 1);
                goto L_1E0B494;
            }
            x23 = t5;
            L_1E0B560:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x23 < 1) {
                x24 = t6;
                x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                x28 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
                goto L_1E0B65C;
            }
            x24 = t6;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E0B590:
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t7 == 0) goto L_1E0B5F4;
            if (MEM64(x22 + 0x18) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1E0B758;
            }
            MEM32(MEM64(x22 + 0x18) + 0x1C) = (MEM32(MEM64(x22 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x18) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1E0B758;
            }
            if (MEM64(MEM64(x22 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                x9 = MEM64(x28);
                goto L_1E0B62C;
            }
            MEM32(MEM64(x22 + 0x18) + 0x18) = (MEM64(MEM64(x22 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20), t7);
            goto L_1E0B63C;
            L_1E0B5F4:
            local_18 = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t8 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t8);
            goto L_1E0B63C;
            L_1E0B62C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E0B63C:
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                x24 = t9;
                goto L_1E0B590;
            }
            x24 = t9;
            L_1E0B65C:
            if (x24 < 1) goto L_1E0B734;
            L_1E0B664:
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t11 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t10);
            if (t11 == 0) {
                x23 = t10;
                goto L_1E0B6E4;
            }
            if (MEM64(x22 + 0x20) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1E0B758;
            }
            MEM32(MEM64(x22 + 0x20) + 0x1C) = (MEM32(MEM64(x22 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1E0B758;
            }
            if (MEM64(MEM64(x22 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                x9 = MEM64(x28);
                goto L_1E0B71C;
            }
            MEM32(MEM64(x22 + 0x20) + 0x18) = (MEM64(MEM64(x22 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20) = t11;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20), t11);
            goto L_1E0B72C;
            L_1E0B6E4:
            local_c = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t12 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x23, t12);
            goto L_1E0B72C;
            L_1E0B71C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E0B72C:
            if (MEM64(MEM64(x22 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x24 = (x24 - 1);
                goto L_1E0B664;
            }
            L_1E0B734:
            return x22;
            L_1E0B758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E05C14 Offset: 0x1E05C14
        private void ReadAllUnitHealthDatas(BinaryReader reader)
        {
            if ((*(0x3B0A188) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E05C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading health data for unit {0}" /* string literal */);
            *(0x3B0A188) = 1;
            L_1E05C68:
            if (reader == 0) goto L_1E05D44;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05D2C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading health data for unit {0}" /* string literal */);
            L_1E05CA4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E05CF0;
            }
            MEM64(t4 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x88), t3);
            goto L_1E05D24;
            L_1E05CF0:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E05D24:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E05CA4;
            }
            L_1E05D2C:
            return;
            L_1E05D44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0B75C Offset: 0x1E0B75C
        private ModelUnitHealthData ReadUnitHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A189) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
                goto L_1E0B790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            *(0x3B0A189) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            L_1E0B790:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0B7EC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData.ctor(x0);
            if (reader == 0) goto L_1E0B7EC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x10) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            return x0;
            L_1E0B7EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E05AE0 Offset: 0x1E05AE0
        private void ReadActiveUnits(BinaryReader reader)
        {
            if ((*(0x3B0A18A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E05B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading active data for unit {0}" /* string literal */);
            *(0x3B0A18A) = 1;
            L_1E05B34:
            if (reader == 0) goto L_1E05C10;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05BF8;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading active data for unit {0}" /* string literal */);
            L_1E05B70:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadActiveUnitData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E05BBC;
            }
            MEM64(t4 + 0xB0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB0), t3);
            goto L_1E05BF0;
            L_1E05BBC:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E05BF0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E05B70;
            }
            L_1E05BF8:
            return;
            L_1E05C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0B7F0 Offset: 0x1E0B7F0
        private ModelUnitActiveData ReadActiveUnitData(BinaryReader reader)
        {
            if ((*(0x3B0A18B) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
                goto L_1E0B824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            *(0x3B0A18B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            L_1E0B824:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0B87C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            if (reader == 0) {
                x0 = t1;
                goto L_1E0B87C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = f0;
            return x0;
            L_1E0B87C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E059A4 Offset: 0x1E059A4
        private void ReadAllUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A18C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E059F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading component heatlh data for unit {0}" /* string literal */);
            *(0x3B0A18C) = 1;
            L_1E059F8:
            if (reader == 0) goto L_1E05ADC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05AC4;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading component heatlh data for unit {0}" /* string literal */);
            L_1E05A34:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitComponentHealthData(t3, reader);
            if (t3 == 0) {
                x22 = t2;
                goto L_1E05A88;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x1 = t4;
                x22 = t2;
                goto L_1E05A88;
            }
            MEM64(MEM64(t3 + 0x80) + 0x98) = t4;
            IL2CPP_WRITE_BARRIER((MEM64(t3 + 0x80) + 0x98), t4);
            goto L_1E05ABC;
            L_1E05A88:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E05ABC:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E05A34;
            }
            L_1E05AC4:
            return;
            L_1E05ADC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0B880 Offset: 0x1E0B880
        private ModelComponentUnitComponentHealthData ReadUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A18D) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
                goto L_1E0B8D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            *(0x3B0A18D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            L_1E0B8D4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0B9EC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData.ctor(x0);
            if (reader == 0) goto L_1E0B9EC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E0B9D4;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            L_1E0B920:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E0B9EC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E0B9EC;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E0B9EC;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1E0B9B8;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E0B9CC;
            L_1E0B9B8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E0B9CC:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E0B920;
            }
            L_1E0B9D4:
            return x20;
            L_1E0B9EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E05850 Offset: 0x1E05850
        private void ReadAllShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A18E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E058A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading shield health data for unit {0}" /* string literal */);
            *(0x3B0A18E) = 1;
            L_1E058A8:
            if (reader == 0) goto L_1E059A0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05984;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading shield health data for unit {0}" /* string literal */);
            L_1E058E8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadShieldHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1E05948;
            }
            if ((t4 == 0 ? x24 : t4) == 0) {
                x0 = t4;
                goto L_1E059A0;
            }
            if (MEM64((t4 == 0 ? x24 : t4) + 0x80) == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1E05948;
            }
            MEM64(MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90) = t3;
            IL2CPP_WRITE_BARRIER((MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90), t3);
            x24 = (t4 == 0 ? x24 : t4);
            goto L_1E0597C;
            L_1E05948:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E0597C:
            if (t4 != 0) {
                x21 = (x21 - 1);
                goto L_1E058E8;
            }
            L_1E05984:
            return;
            L_1E059A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0B9F0 Offset: 0x1E0B9F0
        private ModelComponentUnitShieldHealthData ReadShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A18F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E0BA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            *(0x3B0A18F) = 1;
            L_1E0BA3C:
            if (reader == 0) goto L_1E0BB5C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            if (x0 == 0) goto L_1E0BB5C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData.ctor(x0);
            if (cond_EQ) {
                x20 = x0;
                goto L_1E0BB44;
            }
            x20 = x0;
            x22 = (t1 & 0xff);
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            L_1E0BA90:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E0BB5C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = (t2 & 0xff);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E0BB5C;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E0BB5C;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x21 = x0;
                x9 = MEM64(x24);
                goto L_1E0BB28;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E0BB3C;
            L_1E0BB28:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1E0BB3C:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E0BA90;
            }
            L_1E0BB44:
            return x20;
            L_1E0BB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E056F4 Offset: 0x1E056F4
        private void ReadComponentUnitCargo(BinaryReader reader)
        {
            if ((*(0x3B0A190) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E0574C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cargo data for unit {0}" /* string literal */);
            *(0x3B0A190) = 1;
            L_1E0574C:
            if (reader == 0) goto L_1E0584C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05830;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading cargo data for unit {0}" /* string literal */);
            L_1E0578C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x0 = t3;
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1E057EC;
            }
            if ((t3 == 0 ? x24 : t3) == 0) {
                x0 = t3;
                goto L_1E0584C;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadComponentUnitCargoData(t3, reader);
            if (MEM64((t3 == 0 ? x24 : t3) + 0x80) == 0) {
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1E057F4;
            }
            MEM64(MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88) = t4;
            IL2CPP_WRITE_BARRIER((MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88), t4);
            x24 = (t3 == 0 ? x24 : t3);
            goto L_1E05828;
            L_1E057EC:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadComponentUnitCargoData(x0, reader);
            L_1E057F4:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E05828:
            if (t3 != 0) {
                x21 = (x21 - 1);
                goto L_1E0578C;
            }
            L_1E05830:
            return;
            L_1E0584C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0BB60 Offset: 0x1E0BB60
        private ModelComponentUnitCargoData ReadComponentUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B0A191) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
                goto L_1E0BBA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            *(0x3B0A191) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            L_1E0BBA4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0BC70;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1E0BC70;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E0BC5C;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            L_1E0BBE8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.ComponentUnitCargoDataItemReader.Read(reader);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t2;
                goto L_1E0BC70;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1E0BC70;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x22 = MEM64(x20 + 0x10);
                x9 = MEM64(x23);
                goto L_1E0BC40;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E0BC54;
            L_1E0BC40:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1E0BC54:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E0BBE8;
            }
            L_1E0BC5C:
            return x20;
            L_1E0BC70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0557C Offset: 0x1E0557C
        private void ReadUnitEngineThrottles(BinaryReader reader)
        {
            if ((*(0x3B0A192) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E055E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading engine throttle data for unit {0}" /* string literal */);
            *(0x3B0A192) = 1;
            L_1E055E4:
            if (reader == 0) goto L_1E056F0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E056D0;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading engine throttle data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E05628:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E05694;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1E05694;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x80) = 0;
            goto L_1E056C8;
            L_1E05694:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E056C8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E05628;
            }
            L_1E056D0:
            return;
            L_1E056F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E05394 Offset: 0x1E05394
        private void ReadPoweredDownComponents(BinaryReader reader)
        {
            if ((*(0x3B0A193) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E053FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading powered-down component data for unit {0}" /* string literal */);
            *(0x3B0A193) = 1;
            L_1E053FC:
            if (reader == 0) goto L_1E05578;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05558;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading powered-down component data for unit {0}" /* string literal */);
            L_1E05444:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1E0554C;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1E05494:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1E054FC;
            if (MEM64(x24 + 0x80) == 0) goto L_1E054FC;
            if (MEM64(MEM64(x24 + 0x80) + 0x70) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1E05578;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1E05578;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                x9 = local_b0;
                goto L_1E05534;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18)) + 0x20) = t5;
            goto L_1E05544;
            L_1E054FC:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1E05544;
            L_1E05534:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1E05544:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E05494;
            }
            L_1E0554C:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1E05444;
            }
            L_1E05558:
            return;
            L_1E05578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E07B28 Offset: 0x1E07B28
        private void ReadAutoFireComponents(BinaryReader reader)
        {
            if ((*(0x3B0A194) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E07B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading auto-fire component data for unit {0}" /* string literal */);
            *(0x3B0A194) = 1;
            L_1E07B90:
            if (reader == 0) goto L_1E07D0C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E07CEC;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading auto-fire component data for unit {0}" /* string literal */);
            L_1E07BD8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1E07CE0;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1E07C28:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1E07C90;
            if (MEM64(x24 + 0x80) == 0) goto L_1E07C90;
            if (MEM64(MEM64(x24 + 0x80) + 0x78) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1E07D0C;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1E07D0C;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                x9 = local_b0;
                goto L_1E07CC8;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18)) + 0x20) = t5;
            goto L_1E07CD8;
            L_1E07C90:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1E07CD8;
            L_1E07CC8:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1E07CD8:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E07C28;
            }
            L_1E07CE0:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1E07BD8;
            }
            L_1E07CEC:
            return;
            L_1E07D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E05268 Offset: 0x1E05268
        private void ReadCloakedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A195) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E052BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cloak state data for unit {0}" /* string literal */);
            *(0x3B0A195) = 1;
            L_1E052BC:
            if (reader == 0) goto L_1E05390;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05378;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading cloak state data for unit {0}" /* string literal */);
            x26 = 1;
            L_1E052FC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x22 = t2;
                goto L_1E0533C;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x22 = t2;
                goto L_1E0533C;
            }
            MEM8(MEM64(t3 + 0x80) + 0x68) = x26;
            goto L_1E05370;
            L_1E0533C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t4 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t4);
            L_1E05370:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E052FC;
            }
            L_1E05378:
            return;
            L_1E05390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E050F0 Offset: 0x1E050F0
        private void ReadUnitCapacitorCharges(BinaryReader reader)
        {
            if ((*(0x3B0A196) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E05158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading capacitor charge data for unit {0}" /* string literal */);
            *(0x3B0A196) = 1;
            L_1E05158:
            if (reader == 0) goto L_1E05264;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E05244;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading capacitor charge data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E0519C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E05208;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1E05208;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x60) = 0;
            goto L_1E0523C;
            L_1E05208:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E0523C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E0519C;
            }
            L_1E05244:
            return;
            L_1E05264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E04EF0 Offset: 0x1E04EF0
        private void ReadModdedComponents(BinaryReader reader)
        {
            if ((*(0x3B0A197) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E04F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            *(0x3B0A197) = 1;
            L_1E04F54:
            if (reader == 0) goto L_1E050EC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E050D0;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            L_1E04F90:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1E050C8;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1E050EC;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0x58) != 0) {
                x0 = t5;
                x22 = t3;
                x23 = t4;
                x8 = MEM64(t5 + 0x80);
                goto L_1E05040;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            if (x0 == 0) goto L_1E050EC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0x58)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0x58), x0);
            if (MEM64(t5 + 0x80) == 0) goto L_1E050EC;
            x22 = t3;
            x23 = t4;
            x8 = MEM64(t5 + 0x80);
            L_1E05040:
            if (MEM64(x8 + 0x58) == 0) goto L_1E050EC;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E050EC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem.ctor(x0);
            MEM32(x0 + 0x10) = x22;
            MEM32(x0 + 0x14) = x23;
            if (MEM64(MEM64(x8 + 0x58) + 0x10) == 0) goto L_1E050EC;
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) == 0) goto L_1E050EC;
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(x8 + 0x58) + 0x10);
                x25 = x0;
                x9 = MEM64(x28);
                goto L_1E050B0;
            }
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E050C8;
            L_1E050B0:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1E050C8:
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E04F90;
            }
            L_1E050D0:
            return;
            L_1E050EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E04CAC Offset: 0x1E04CAC
        private void ReadAllComponentUnits(BinaryReader reader)
        {
            if ((*(0x3B0A198) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E04CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A198) = 1;
            L_1E04CE0:
            if (reader == 0) goto L_1E04D70;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E04D60;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E04D0C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadComponentUnitData(this, reader);
            if (t3 == 0) {
                x0 = t4;
                goto L_1E04D70;
            }
            MEM64(t3 + 0x80) = t4;
            IL2CPP_WRITE_BARRIER((t3 + 0x80), t4);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E04D0C;
            }
            L_1E04D60:
            return;
            L_1E04D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0BC74 Offset: 0x1E0BC74
        private ModelComponentUnitData ReadComponentUnitData(BinaryReader reader)
        {
            if ((*(0x3B0A199) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
                goto L_1E0BCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            *(0x3B0A199) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            L_1E0BCA8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0BD44;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData.ctor(x0);
            if (reader == 0) goto L_1E0BD44;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0xB8) = t1;
            if (t1 != 1) {
                x20 = x0;
                goto L_1E0BD08;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            x20 = x0;
            L_1E0BD08:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1E0BD34;
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadComponentUnitFactoryData(t3, reader);
            MEM64(x20 + 0x48) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t4);
            L_1E0BD34:
            return x20;
            L_1E0BD44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0BD48 Offset: 0x1E0BD48
        private ModelComponentUnitFactoryData ReadComponentUnitFactoryData(BinaryReader reader)
        {
            if ((*(0x3B0A19A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
                goto L_1E0BD9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            *(0x3B0A19A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            L_1E0BD9C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0BEB4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData.ctor(x0);
            if (reader == 0) goto L_1E0BEB4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E0BE9C;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            L_1E0BDE8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E0BEB4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E0BEB4;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E0BEB4;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1E0BE80;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E0BE94;
            L_1E0BE80:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E0BE94:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E0BDE8;
            }
            L_1E0BE9C:
            return x20;
            L_1E0BEB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E04BA8 Offset: 0x1E04BA8
        private void ReadNamedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A19B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E04BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A19B) = 1;
            L_1E04BE0:
            if (reader == 0) goto L_1E04CA8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E04C94;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E04C0C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1E04C8C;
            MEM64(t5 + 0x70) = t3;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), t3);
            MEM64(t5 + 0x78) = t4;
            IL2CPP_WRITE_BARRIER((t5 + 0x78), t4);
            L_1E04C8C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E04C0C;
            }
            L_1E04C94:
            return;
            L_1E04CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E03FBC Offset: 0x1E03FBC
        private void PrintStatus(string message, BinaryReader reader)
        {
            if ((*(0x3B0A19C) & 1) != 0) {
                x0 = this;
                x1 = message;
                x19 = message;
                x2 = reader;
                x20 = reader;
                goto L_1E04008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Console));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(long));
            IL2CPP_RUNTIME_CLASS_INIT("{0} - {1} bytes read" /* string literal */);
            *(0x3B0A19C) = 1;
            L_1E04008:
            if (reader == 0) goto L_1E040A8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x188))(reader, MEM64(MEM64(reader) + 0x190), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E040A8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1F8))(t1, MEM64(MEM64(t1) + 0x200), x2, x3, x4, x5, x6, x7);
            local_8 = (t2 - 1);
            il2cpp_helper_0xB0EA88(typeof(long));
            t3 = System.String.Format("{0} - {1} bytes read" /* string literal */, message, x0);
            if (MEM32(typeof(System.Console) + 0xE0) != 0) {
                x19 = t3;
                goto L_1E0408C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Console));
            x19 = t3;
            L_1E0408C:
            System.Console.WriteLine(x19);
            return;
            L_1E040A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E049A8 Offset: 0x1E049A8
        private void ReadUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A19D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E049E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B0A19D) = 1;
            L_1E049E0:
            if (reader == 0) goto L_1E04A98;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E04A88;
            if (savedGame == 0) {
                x0 = t1;
                goto L_1E04A98;
            }
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E04A10:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnit(this, reader, MEM64(savedGame + 0x28), MEM64(savedGame + 0x30), x4);
            if (MEM64(savedGame + 0x40) == 0) {
                x0 = t2;
                goto L_1E04A98;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x1C) = (MEM32(MEM64(savedGame + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x40) + 0x10) == 0) {
                x0 = t2;
                goto L_1E04A98;
            }
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(savedGame + 0x40);
                goto L_1E04A6C;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x18) = (MEM64(MEM64(savedGame + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20), t2);
            goto L_1E04A80;
            L_1E04A6C:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E04A80:
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E04A10;
            }
            L_1E04A88:
            return;
            L_1E04A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0BEB8 Offset: 0x1E0BEB8
        private ModelUnit ReadUnit(BinaryReader reader, IEnumerable<ModelSector> sectors, IEnumerable<ModelFaction> factions, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B0A19E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = sectors;
                x20 = this;
                x21 = 0x3b0a000;
                x22 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<>c__DisplayClass98_0));
                x24 = sectors;
                x3 = factions;
                x4 = units;
                goto L_1E0BFA8;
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
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<>c__DisplayClass98_0.<ReadUnit>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<>c__DisplayClass98_0.<ReadUnit>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<>c__DisplayClass98_0));
            IL2CPP_RUNTIME_CLASS_INIT("loading unit {0}" /* string literal */);
            *(0x3B0A19E) = 1;
            x21 = 0x3b0a000;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<>c__DisplayClass98_0));
            L_1E0BFA8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E0C390;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<>c__DisplayClass98_0.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
            if (x0 == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
                goto L_1E0C390;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnit.ctor(x0);
            if (reader == 0) {
                x21 = x0;
                goto L_1E0C390;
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
                goto L_1E0C064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = x0;
            x23 = x0;
            x25 = t3;
            x26 = typevar(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass);
            x27 = &slot(typeof(System.Enum));
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            L_1E0C064:
            t4 = System.Type.GetTypeFromHandle(x26);
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = t4;
                x27 = x0;
                goto L_1E0C0A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = t4;
            x27 = x0;
            L_1E0C0A0:
            t5 = System.Enum.IsDefined(x26, x27);
            if ((t5 & 1) == 0) goto L_1E0C394;
            MEM32(x21 + 0x18) = x25;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x23 + 0x10) = t6;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelSector, bool>));
            if (x0 == 0) goto L_1E0C390;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<>c__DisplayClass98_0.<ReadUnit>b__0()));
            t7 = System.Linq.Enumerable.FirstOrDefault<object>(sectors, x0);
            MEM64(x21 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t7);
            if (((MEM32(x23 + 0x10) >> 31) & 1) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1E0C18C;
            }
            if (MEM64((x21 + 0x20)) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1E0C18C;
            }
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("loading unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(MEM32(x23 + 0x10), t8);
            x26 = &slot("loading unit {0}" /* string literal */);
            x27 = &slot(typeof(int));
            x28 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1E0C18C:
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
            if (x0 == 0) goto L_1E0C390;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<>c__DisplayClass98_0.<ReadUnit>b__1()));
            t10 = System.Linq.Enumerable.FirstOrDefault<object>(factions, x0);
            MEM64(x21 + 0x40) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), t10);
            if (((MEM32(x23 + 0x14) >> 31) & 1) != 0) goto L_1E0C268;
            if (MEM64((x21 + 0x40)) != 0) goto L_1E0C268;
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t11 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(MEM32(x23 + 0x14), t11);
            L_1E0C268:
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) goto L_1E0C2A8;
            t14 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitCargoData(t13, reader);
            MEM64(x21 + 0x48) = t14;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), t14);
            L_1E0C2A8:
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t15 & 1) == 0) goto L_1E0C2D4;
            t16 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitDebrisData(t15, reader);
            MEM64(x21 + 0x50) = t16;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t16);
            L_1E0C2D4:
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t17 & 1) == 0) goto L_1E0C300;
            t18 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitAsteroidData(t17, reader);
            MEM64(x21 + 0x68) = t18;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), t18);
            L_1E0C300:
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t19 & 1) == 0) goto L_1E0C32C;
            t20 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadShipTrader(t19, reader);
            MEM64(x21 + 0x58) = t20;
            IL2CPP_WRITE_BARRIER((x21 + 0x58), t20);
            L_1E0C32C:
            t21 = Pixelfactor.IP.SavedGames.V2.Model.Helpers.UnitHelper.IsProjectile(MEM32(x21 + 0x18));
            if ((t21 & 1) == 0) goto L_1E0C36C;
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t22 & 1) == 0) goto L_1E0C36C;
            t23 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnitProjectileData(this, reader);
            MEM64(x21 + 0x60) = t23;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t23);
            L_1E0C36C:
            return x21;
            L_1E0C390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E0C394:
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unrecognised unit class {0}" /* string literal */);
            t24 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t24);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadUnit()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E0C784 Offset: 0x1E0C784
        private ModelUnitProjectileData ReadUnitProjectileData(BinaryReader reader)
        {
            if ((*(0x3B0A19F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
                goto L_1E0C7C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            *(0x3B0A19F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            L_1E0C7C0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0C87C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (reader == 0) goto L_1E0C87C;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = f0;
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDamageType(reader);
            MEM64(x0 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t5);
            return x0;
            L_1E0C87C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0C614 Offset: 0x1E0C614
        private ModelUnitShipTraderData ReadShipTrader(BinaryReader reader)
        {
            if ((*(0x3B0A1A0) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
                goto L_1E0C668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            *(0x3B0A1A0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            L_1E0C668:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0C780;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData.ctor(x0);
            if (reader == 0) goto L_1E0C780;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E0C768;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            L_1E0C6B4:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E0C780;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t3;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E0C780;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E0C780;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1E0C74C;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E0C760;
            L_1E0C74C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E0C760:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E0C6B4;
            }
            L_1E0C768:
            return x20;
            L_1E0C780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0C598 Offset: 0x1E0C598
        private ModelUnitAsteroidData ReadUnitAsteroidData(BinaryReader reader)
        {
            if ((*(0x3B0A1A1) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
                goto L_1E0C5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            *(0x3B0A1A1) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            L_1E0C5CC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0C610;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData.ctor(x0);
            if (reader == 0) goto L_1E0C610;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            return x0;
            L_1E0C610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0C4D4 Offset: 0x1E0C4D4
        private ModelUnitDebrisData ReadUnitDebrisData(BinaryReader reader)
        {
            if ((*(0x3B0A1A2) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
                goto L_1E0C508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            *(0x3B0A1A2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            L_1E0C508:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0C594;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData.ctor(x0);
            if (reader == 0) goto L_1E0C594;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x14) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t4;
            return x0;
            L_1E0C594:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0C410 Offset: 0x1E0C410
        private ModelUnitCargoData ReadUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B0A1A3) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
                goto L_1E0C444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            *(0x3B0A1A3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            L_1E0C444:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0C4D0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1E0C4D0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            return x0;
            L_1E0C4D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0413C Offset: 0x1E0413C
        private IEnumerable<ModelFaction> ReadFactions(BinaryReader reader)
        {
            if ((*(0x3B0A1A4) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadFactions>d__104));
                goto L_1E04178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadFactions>d__104));
            *(0x3B0A1A4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadFactions>d__104));
            L_1E04178:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E041C8;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadFactions>d__104.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E041C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E041CC Offset: 0x1E041CC
        private void ReadAllFactionAvatarProfileIds(BinaryReader reader)
        {
            local_8 = this;
            if ((*(0x3B0A1A5) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E04228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<byte>));
            *(0x3B0A1A5) = 1;
            L_1E04228:
            if (reader == 0) goto L_1E04370;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E04350;
            x21 = t1;
            x26 = 0;
            x27 = &slot(typeof(System.Collections.Generic.List<byte>));
            x28 = &slot(methodof(System.Collections.Generic.List<byte>..ctor()));
            L_1E04268:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (t1 == 1) goto L_1E04344;
            x20 = (t3 & 0xff);
            x22 = t2;
            x23 = (t2 + 0x100);
            L_1E0429C:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1E0433C;
            if (MEM64(x23) != 0) {
                x0 = MEM64(x23);
                x24 = t4;
                goto L_1E042EC;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1E04370;
            System.Collections.Generic.List<byte>.ctor(x0);
            MEM64(x23) = x0;
            IL2CPP_WRITE_BARRIER(x23, x0);
            if (MEM64(x23) == 0) {
                x0 = MEM64(x23);
                goto L_1E04370;
            }
            x0 = MEM64(x23);
            x24 = t4;
            L_1E042EC:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1E04370;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = local_b0;
                goto L_1E04328;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM8((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x24;
            goto L_1E0433C;
            L_1E04328:
            System.Collections.Generic.List<byte>.AddWithResize(x0, x24);
            L_1E0433C:
            if (MEM64(x0 + 0x18) != MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x20 = (x20 - 1);
                goto L_1E0429C;
            }
            L_1E04344:
            if ((x26 + 1) != x21) {
                x26 = (x26 + 1);
                goto L_1E04268;
            }
            L_1E04350:
            return;
            L_1E04370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E040AC Offset: 0x1E040AC
        private IEnumerable<ModelSector> ReadSectors(BinaryReader reader)
        {
            if ((*(0x3B0A1A6) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadSectors>d__106));
                goto L_1E040E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadSectors>d__106));
            *(0x3B0A1A6) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadSectors>d__106));
            L_1E040E8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E04138;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadSectors>d__106.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E04138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E04374 Offset: 0x1E04374
        private IEnumerable<ModelSectorPatrolPath> ReadPatrolPaths(BinaryReader reader)
        {
            if ((*(0x3B0A1A7) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadPatrolPaths>d__107));
                goto L_1E043B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadPatrolPaths>d__107));
            *(0x3B0A1A7) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadPatrolPaths>d__107));
            L_1E043B0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E04400;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.<ReadPatrolPaths>d__107.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E04400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E04404 Offset: 0x1E04404
        private void ReadAllFactionRelations(BinaryReader reader)
        {
            if ((*(0x3B0A1A8) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E04448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relations" /* string literal */);
            *(0x3B0A1A8) = 1;
            L_1E04448:
            if (reader == 0) goto L_1E044FC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E044E8;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading faction relations" /* string literal */);
            L_1E0447C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionRelationData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E044D0;
            }
            MEM64(t4 + 0xC0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xC0), t3);
            goto L_1E044E0;
            L_1E044D0:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1E044E0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E0447C;
            }
            L_1E044E8:
            return;
            L_1E044FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E04500 Offset: 0x1E04500
        private void ReadAllFactionRecentDamageReceived(BinaryReader reader)
        {
            if ((*(0x3B0A1A9) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E04550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem));
            *(0x3B0A1A9) = 1;
            L_1E04550:
            if (reader == 0) goto L_1E046BC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_c = t1;
            if (t1 < 1) goto L_1E0469C;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            x28 = 0;
            L_1E04588:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E0468C;
            x22 = t2;
            x23 = t3;
            L_1E045BC:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1E04684;
            if (t4 == 0) goto L_1E04684;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E046BC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem.ctor(x0);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            MEM32((x0 + 0x10) + 0x8) = f0;
            if (MEM64(x22 + 0xC8) == 0) goto L_1E046BC;
            MEM32(MEM64(x22 + 0xC8) + 0x1C) = (MEM32(MEM64(x22 + 0xC8) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xC8) + 0x10) == 0) goto L_1E046BC;
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x24 = MEM64(x22 + 0xC8);
                x25 = x0;
                x9 = MEM64(x21);
                goto L_1E0466C;
            }
            MEM32(MEM64(x22 + 0xC8) + 0x18) = (MEM64(MEM64(x22 + 0xC8) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20), x0);
            goto L_1E04684;
            L_1E0466C:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1E04684:
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E045BC;
            }
            L_1E0468C:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1E04588;
            }
            L_1E0469C:
            return;
            L_1E046BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0C880 Offset: 0x1E0C880
        private ModelFactionRelationData ReadFactionRelationData(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A1AA) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
                goto L_1E0C8D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            *(0x3B0A1AA) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            L_1E0C8D0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E0C9B0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData.ctor(x0);
            if (reader == 0) goto L_1E0C9B0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1E0C998;
            }
            x22 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            L_1E0C914:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionRelationDataItem(this, reader, factionId);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E0C9B0;
            }
            if (MEM64(t2 + 0x10) == 0) goto L_1E0C990;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1E0C9B0;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1E0C9B0;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                x9 = MEM64(x24);
                goto L_1E0C980;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E0C990;
            L_1E0C980:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E0C990:
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E0C914;
            }
            L_1E0C998:
            return x22;
            L_1E0C9B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0C9B4 Offset: 0x1E0C9B4
        private ModelFactionRelationDataItem ReadFactionRelationDataItem(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A1AB) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = factionId;
                x21 = factionId;
                x22 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
                goto L_1E0CA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relation data for faction {0}" /* string literal */);
            *(0x3B0A1AB) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            L_1E0CA1C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E0CB44;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem.ctor(x0);
            if (reader == 0) goto L_1E0CB44;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                goto L_1E0CACC;
            }
            local_c = factionId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading faction relation data for faction {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(t1, t3);
            x20 = x0;
            L_1E0CACC:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x18) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x19) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x1C) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x20) = f0;
            return x20;
            L_1E0CB44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E046C0 Offset: 0x1E046C0
        private void ReadAllFactionOpinions(BinaryReader reader)
        {
            if ((*(0x3B0A1AC) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E04750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            IL2CPP_RUNTIME_CLASS_INIT("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading faction opinions" /* string literal */);
            *(0x3B0A1AC) = 1;
            L_1E04750:
            if (reader == 0) goto L_1E049A4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E04980;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x28 = &slot("loading faction opinions" /* string literal */);
            L_1E0478C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x238))(reader, MEM64(MEM64(reader) + 0x240), x2, x3, x4, x5, x6, x7);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t6 == 0) {
                x25 = t2;
                goto L_1E048C8;
            }
            if (t7 == t6) {
                x25 = t2;
                goto L_1E048D4;
            }
            if (MEM64(t6 + 0xD0) == 0) {
                f8 = f0;
                x22 = t3;
                x23 = t5;
                x24 = t7;
                x26 = (t6 + 0xD0);
                goto L_1E04914;
            }
            if (t7 == 0) {
                x22 = t3;
                goto L_1E04948;
            }
            f8 = f0;
            x0 = t7;
            x23 = t5;
            x24 = t7;
            x26 = (t6 + 0xD0);
            L_1E04834:
            if (MEM64(x26) == 0) goto L_1E049A4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            if (x0 == 0) goto L_1E049A4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem.ctor(x0);
            MEM64(x0 + 0x10) = x24;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x24);
            MEM32((x0 + 0x10) + 0x8) = f8;
            MEM64((x0 + 0x10) + 0x10) = (float)(x23);
            if (MEM64(MEM64(x26) + 0x10) == 0) goto L_1E049A4;
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) == 0) goto L_1E049A4;
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x22 = MEM64(MEM64(x26) + 0x10);
                x25 = x0;
                x9 = local_b0;
                goto L_1E04964;
            }
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E04958;
            L_1E048C8:
            x0 = x25;
            x1 = MEM64(x28);
            goto L_1E04950;
            L_1E048D4:
            local_c = x25;
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1E04958;
            L_1E04914:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            if (x0 == 0) goto L_1E049A4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData.ctor(x0);
            MEM64(x26) = x0;
            IL2CPP_WRITE_BARRIER(x26, x0);
            if (x24 != 0) goto L_1E04834;
            L_1E04948:
            x0 = x22;
            x1 = MEM64(x28);
            L_1E04950:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1E04958:
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E0478C;
            }
            goto L_1E04980;
            L_1E04964:
            System.Collections.Generic.List<object>.AddWithResize(x22, x25);
            goto L_1E04958;
            L_1E04980:
            return;
            L_1E049A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0CB48 Offset: 0x1E0CB48
        private ModelSector ReadSector(BinaryReader reader)
        {
            if ((*(0x3B0A1AD) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
                goto L_1E0CB7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            *(0x3B0A1AD) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            L_1E0CB7C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0CCCC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSector.ctor(x0);
            if (reader == 0) goto L_1E0CCCC;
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
            L_1E0CCCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0CCD0 Offset: 0x1E0CCD0
        private ModelFaction ReadFaction(BinaryReader reader)
        {
            if ((*(0x3B0A1AE) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
                goto L_1E0CD28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            *(0x3B0A1AE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            L_1E0CD28:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0D158;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFaction.ctor(x0);
            if (reader == 0) goto L_1E0D158;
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
                goto L_1E0D050;
            }
            t31 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionCustomSettings(t30, reader);
            MEM64(x0 + 0xA0) = t31;
            IL2CPP_WRITE_BARRIER((x0 + 0xA0), t31);
            x21 = x0;
            L_1E0D050:
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t32 & 1) == 0) goto L_1E0D080;
            t33 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionStats(this, reader);
            MEM64(x21 + 0xA8) = t33;
            IL2CPP_WRITE_BARRIER((x21 + 0xA8), t33);
            L_1E0D080:
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t34 < 1) goto L_1E0D140;
            x22 = t34;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1E0D0B0:
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t36 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, t35);
            if (MEM64(x21 + 0xB0) == 0) {
                x0 = t36;
                goto L_1E0D158;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x1C) = (MEM32(MEM64(x21 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0xB0) + 0x10) == 0) {
                x0 = t36;
                goto L_1E0D158;
            }
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x1 = t36;
                x10 = MEM64(x24);
                x8 = MEM64(x21 + 0xB0);
                goto L_1E0D124;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x18) = (MEM64(MEM64(x21 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20) = t36;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20), t36);
            goto L_1E0D138;
            L_1E0D124:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E0D138:
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E0D0B0;
            }
            L_1E0D140:
            return x21;
            L_1E0D158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0D15C Offset: 0x1E0D15C
        private ModelFactionCustomSettings ReadFactionCustomSettings(BinaryReader reader)
        {
            if ((*(0x3B0A1AF) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
                goto L_1E0D190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            *(0x3B0A1AF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            L_1E0D190:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0D3E0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings.ctor(x0);
            if (reader == 0) goto L_1E0D3E0;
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
            L_1E0D3E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0D3E4 Offset: 0x1E0D3E4
        private ModelFactionStats ReadFactionStats(BinaryReader reader)
        {
            if ((*(0x3B0A1B0) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
                goto L_1E0D418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            *(0x3B0A1B0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            L_1E0D418:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0D4BC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats.ctor(x0);
            if (reader == 0) goto L_1E0D4BC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionStatsUnitCounts(t1, reader);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadFactionStatsUnitCounts(x0, reader);
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t5;
            return x0;
            L_1E0D4BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0D4C0 Offset: 0x1E0D4C0
        private Dictionary<ModelUnitClass, int> ReadFactionStatsUnitCounts(BinaryReader reader)
        {
            if ((*(0x3B0A1B1) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E0D508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            *(0x3B0A1B1) = 1;
            L_1E0D508:
            if (reader == 0) goto L_1E0D5BC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            if (x0 == 0) goto L_1E0D5BC;
            System.Collections.Generic.Dictionary<Int32Enum, int>.ctor(x0);
            if (t1 < 1) {
                x21 = x0;
                goto L_1E0D5A8;
            }
            x20 = t1;
            x21 = x0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            L_1E0D560:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            System.Collections.Generic.Dictionary<Int32Enum, int>.Add(x21, t2, t3);
            if (t1 != 1) {
                x20 = (x20 - 1);
                goto L_1E0D560;
            }
            L_1E0D5A8:
            return x21;
            L_1E0D5BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0D5C0 Offset: 0x1E0D5C0
        private ModelSectorPatrolPath ReadPatrolPath(BinaryReader reader)
        {
            if ((*(0x3B0A1B2) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
                goto L_1E0D618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            *(0x3B0A1B2) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            L_1E0D618:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E0D780;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath.ctor(x0);
            if (reader == 0) goto L_1E0D780;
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
                goto L_1E0D768;
            }
            x20 = x0;
            x21 = t4;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            L_1E0D6B8:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E0D780;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode.ctor(x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = t5;
            if (MEM64(x20 + 0x28) == 0) {
                x0 = t5;
                goto L_1E0D780;
            }
            MEM32(MEM64(x20 + 0x28) + 0x1C) = (MEM32(MEM64(x20 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x28) + 0x10) == 0) {
                x0 = t5;
                goto L_1E0D780;
            }
            if (MEM64(MEM64(x20 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x22 = MEM64(x20 + 0x28);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1E0D748;
            }
            MEM32(MEM64(x20 + 0x28) + 0x18) = (MEM64(MEM64(x20 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20), x0);
            goto L_1E0D760;
            L_1E0D748:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            L_1E0D760:
            if (MEM64(MEM64(x20 + 0x28) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E0D6B8;
            }
            L_1E0D768:
            return x20;
            L_1E0D780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0D784 Offset: 0x1E0D784
        public ModelMission ReadMission(BinaryReader reader, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets)
        {
            if ((*(0x3B0A1B3) & 1) != 0) {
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
                goto L_1E0D834;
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
            *(0x3B0A1B3) = 1;
            x20 = 0x3b0a000;
            L_1E0D834:
            if (reader == 0) goto L_1E0DEBC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.CreateMissionFromMissionType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x20 = t2;
                goto L_1E0DEBC;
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
                goto L_1E0DA9C;
            }
            x20 = t2;
            x26 = t18;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionStage>.Add()));
            L_1E0DA0C:
            t19 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadMissionStage(reader);
            if (MEM64(x20 + 0x60) == 0) {
                x0 = t19;
                goto L_1E0DEBC;
            }
            MEM32(MEM64(x20 + 0x60) + 0x1C) = (MEM32(MEM64(x20 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x60) + 0x10) == 0) {
                x0 = t19;
                goto L_1E0DEBC;
            }
            if (MEM64(MEM64(x20 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t19;
                x8 = MEM64(x20 + 0x60);
                goto L_1E0DA68;
            }
            MEM32(MEM64(x20 + 0x60) + 0x18) = (MEM64(MEM64(x20 + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20) = t19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20), t19);
            if (t19 != 0) {
                x27 = t19;
                goto L_1E0DA84;
            }
            goto L_1E0DEBC;
            L_1E0DA68:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1E0DEBC;
            L_1E0DA84:
            MEM64(x27 + 0x10) = x20;
            IL2CPP_WRITE_BARRIER((x27 + 0x10), x20);
            if (MEM64(MEM64(x20 + 0x60) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1E0DA0C;
            }
            L_1E0DA9C:
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t20 < 1) goto L_1E0DB64;
            x26 = t20;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1E0DACC:
            t21 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadMissionObjective(reader);
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t21;
                goto L_1E0DEBC;
            }
            MEM32(MEM64(x20 + 0x58) + 0x1C) = (MEM32(MEM64(x20 + 0x58) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x58) + 0x10) == 0) {
                x0 = t21;
                goto L_1E0DEBC;
            }
            if (MEM64(MEM64(x20 + 0x58) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t21;
                x8 = MEM64(x20 + 0x58);
                goto L_1E0DB28;
            }
            MEM32(MEM64(x20 + 0x58) + 0x18) = (MEM64(MEM64(x20 + 0x58) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20) = t21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20), t21);
            if (t21 != 0) {
                x27 = t21;
                goto L_1E0DB44;
            }
            goto L_1E0DEBC;
            L_1E0DB28:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1E0DEBC;
            L_1E0DB44:
            if (this.missionObjectivesById == 0) {
                x0 = this.missionObjectivesById;
                goto L_1E0DEBC;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionObjectivesById, MEM32(x27 + 0x10), x27);
            if (MEM64(MEM64(x20 + 0x58) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1E0DACC;
            }
            L_1E0DB64:
            t22 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x178))(x20, MEM64(MEM64(x20) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t22 - 1) > 3) goto L_1E0DE9C;
            goto (0x1e0db98 + MEM8(0x2b41ba6[(t22 - 1)])); // indirect jump / switch
            L_1E0DE9C:
            return x20;
            L_1E0DEBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1E0DF80 Offset: 0x1E0DF80
        private static ModelMissionObjective ReadMissionObjective(BinaryReader reader)
        {
            if ((*(0x3B0A1B4) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
                goto L_1E0DFB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            *(0x3B0A1B4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            L_1E0DFB4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0E0D0;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective.ctor(x0);
            if (reader == 0) goto L_1E0E0D0;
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
            L_1E0E0D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0DEC8 Offset: 0x1E0DEC8
        private static ModelMissionStage ReadMissionStage(BinaryReader reader)
        {
            if ((*(0x3B0A1B5) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
                goto L_1E0DEFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            *(0x3B0A1B5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            L_1E0DEFC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0DF7C;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage.ctor(x0);
            if (reader == 0) goto L_1E0DF7C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x28) = (t3 & 1);
            return x0;
            L_1E0DF7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0E0D4 Offset: 0x1E0E0D4
        private static JobType GetJobTypeFromJobDataId(JobDataIds jobDataId)
        {
            if (jobDataId > 0x64) {
                x0 = jobDataId;
                goto L_1E0E0F0;
            }
            if (jobDataId == 0) goto L_1E0E108;
            if (jobDataId != 0x64) goto L_1E0E118;
            return 1;
            L_1E0E0F0:
            if (x0 == 0x96) goto L_1E0E110;
            if (x0 != 0xc8) goto L_1E0E118;
            return 3;
            L_1E0E108:
            return 2;
            L_1E0E110:
            return 4;
            L_1E0E118:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.GetJobTypeFromJobDataId()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E0AB54 Offset: 0x1E0AB54
        public static ModelFleetOrderCollection ReadOrders(BinaryReader reader, int fleetId, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths, Dictionary<int, ModelPerson> people, Dictionary<int, ModelPassengerGroup> passengerGroups)
        {
            local_34 = fleetId;
            if ((*(0x3B0A1B6) & 1) != 0) {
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
                goto L_1E0ABF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} contains an invalid order index {1}" /* string literal */);
            *(0x3B0A1B6) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            L_1E0ABF4:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E0AEA8;
            local_20 = factions;
            Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection.ctor(x0);
            if (reader == 0) goto L_1E0AEA8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
                x27 = x0;
                goto L_1E0ACBC;
            }
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            x27 = x0;
            x28 = t1;
            L_1E0AC3C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x27 + 0x10) == 0) {
                x0 = t2;
                goto L_1E0AEA8;
            }
            MEM32(MEM64(x27 + 0x10) + 0x1C) = (MEM32(MEM64(x27 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x27 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1E0AEA8;
            }
            if (MEM64(MEM64(x27 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x24);
                x8 = MEM64(x27 + 0x10);
                goto L_1E0ACA0;
            }
            MEM32(MEM64(x27 + 0x10) + 0x18) = (MEM64(MEM64(x27 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E0ACB4;
            L_1E0ACA0:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E0ACB4:
            if (MEM64(MEM64(x27 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x28 = (x28 - 1);
                goto L_1E0AC3C;
            }
            L_1E0ACBC:
            local_28 = people;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x8 = MEM64(reader);
                goto L_1E0ADF0;
            }
            x25 = &slot(typeof(int));
            x28 = t3;
            x8 = MEM64(reader);
            L_1E0ACEC:
            t4 = INDIRECT_CALL(MEM64(x8 + 0x228))(reader, MEM64(x8 + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t4 >> 31) & 1) != 0) {
                x23 = t4;
                goto L_1E0AD78;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                goto L_1E0AEA8;
            }
            if (t4 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x23 = t4;
                goto L_1E0AD78;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t4);
            if (x29 == 0) {
                x0 = t5;
                goto L_1E0AEA8;
            }
            local_b1c = (local_b1c + 1);
            if (local_b10 == 0) {
                x0 = t5;
                goto L_1E0AEA8;
            }
            if (local_b18 >= MEM32(local_b10 + 0x18)) {
                x1 = t5;
                x9 = MEM64(x24);
                goto L_1E0ADD8;
            }
            local_b18 = (local_b18 + 1);
            MEM64((local_b10 + local_b18) + 0x20) = t5;
            IL2CPP_WRITE_BARRIER(((local_b10 + local_b18) + 0x20), t5);
            goto L_1E0ADC8;
            L_1E0AD78:
            local_3c = fleetId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            local_38 = x23;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t6 = System.String.Format("Fleet {0} contains an invalid order index {1}" /* string literal */, x29, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t6);
            L_1E0ADC8:
            if (local_b18 != MEM32(local_b10 + 0x18)) {
                x28 = (x28 - 1);
                x8 = MEM64(reader);
                goto L_1E0ACEC;
            }
            x8 = MEM64(reader);
            goto L_1E0ADF0;
            L_1E0ADD8:
            System.Collections.Generic.List<object>.AddWithResize(x29, x1);
            goto L_1E0ADC8;
            L_1E0ADF0:
            t7 = INDIRECT_CALL(MEM64(x8 + 0x1C8))(reader, MEM64(x8 + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_1E0AE84;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t8 >> 31) & 1) != 0) {
                x28 = t8;
                goto L_1E0AEAC;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                x28 = t8;
                goto L_1E0AEA8;
            }
            if (t8 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x28 = t8;
                goto L_1E0AEAC;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t8);
            local_0 = x24;
            local_8 = x23;
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadActiveOrder(reader, t9, fleetId, factions, sectors, units, fleets, patrolPaths);
            MEM64(x27 + 0x20) = t10;
            IL2CPP_WRITE_BARRIER((x27 + 0x20), t10);
            L_1E0AE84:
            return x27;
            L_1E0AEA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E0AEAC:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadOrders()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E0F270 Offset: 0x1E0F270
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
                goto L_1E0F328;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(fleetOrder) + 0x178))(fleetOrder, MEM64(MEM64(fleetOrder) + 0x180), fleetId, factions, sectors, units, fleets, patrolPaths);
            local_8 = x27;
            local_10 = 0;
            local_0 = x28;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.ActiveFleetOrderReader.ReadActiveFleetOrder(reader, t1, fleetId, factions, sectors, units, fleets, patrolPaths);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E0F328;
            }
            MEM64(t2 + 0x20) = fleetOrder;
            IL2CPP_WRITE_BARRIER((t2 + 0x20), fleetOrder);
            return t2;
            L_1E0F328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0E198 Offset: 0x1E0E198
        public static ModelFleetOrder ReadOrder(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B0A1B7) & 1) != 0) {
                x0 = reader;
                x1 = factions;
                x19 = 0x3b0a000;
                x2 = sectors;
                x20 = reader;
                x3 = units;
                x4 = fleets;
                x5 = patrolPaths;
                goto L_1E0E37C;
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
            *(0x3B0A1B7) = 1;
            x19 = 0x3b0a000;
            L_1E0E37C:
            if (reader == 0) goto L_1E0F1D4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.CreateFleetOrderFromType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1E0F1D4;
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
            t12 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x178))(t2, MEM64(MEM64(t2) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t12 - 1) > 0x22) {
                x19 = t2;
                goto L_1E0F1D8;
            }
            goto (0x1e0e4c8 + MEM16(0x2b41baa[(t12 - 1)])); // indirect jump / switch
            L_1E0F1D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E0F1D8:
            il2cpp_helper_0x8B28EC(x19);
            t13 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x178))(x19, MEM64(MEM64(x19) + 0x180), x2, x3, x4, x5, x6, x7);
            local_c = t13;
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unable to read data for objective of type {0}. Unknown type" /* string literal */);
            t14 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t14);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadOrder()));
            il2cpp_helper_0xB0EA70(x0);
            il2cpp_helper_0xB0EE7C(t14);
        }

        // RVA: 0x1E0F32C Offset: 0x1E0F32C
        public static ModelFleetSpawner ReadFleetSpawner(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelPerson> people, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B0A1B8) & 1) != 0) {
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
                goto L_1E0F3A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            *(0x3B0A1B8) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            L_1E0F3A4:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1E0F86C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner.ctor(x0);
            if (reader == 0) goto L_1E0F86C;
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
                goto L_1E0F6E0;
            }
            x24 = x0;
            x25 = t22;
            x27 = &slot(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            L_1E0F668:
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xA8) == 0) {
                x0 = t23;
                goto L_1E0F86C;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x1C) = (MEM32(MEM64(x24 + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xA8) + 0x10) == 0) {
                x0 = t23;
                goto L_1E0F86C;
            }
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x1 = t23;
                x26 = MEM64(x24 + 0xA8);
                x9 = MEM64(x27);
                goto L_1E0F6C4;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x18) = (MEM64(MEM64(x24 + 0xA8) + 0x18) + 1);
            MEM32((MEM64(MEM64(x24 + 0xA8) + 0x10) + MEM64(MEM64(x24 + 0xA8) + 0x18)) + 0x20) = t23;
            goto L_1E0F6D8;
            L_1E0F6C4:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x26, x1);
            L_1E0F6D8:
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1E0F668;
            }
            L_1E0F6E0:
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t24 < 1) goto L_1E0F784;
            x25 = t24;
            x27 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            L_1E0F708:
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xB0) == 0) {
                x0 = t25;
                goto L_1E0F86C;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x1C) = (MEM32(MEM64(x24 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xB0) + 0x10) == 0) {
                x0 = t25;
                goto L_1E0F86C;
            }
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x1 = t25;
                x26 = MEM64(x24 + 0xB0);
                x9 = MEM64(x27);
                goto L_1E0F768;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x18) = (MEM64(MEM64(x24 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20) = t25;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20), t25);
            goto L_1E0F77C;
            L_1E0F768:
            System.Collections.Generic.List<object>.AddWithResize(x26, x1);
            L_1E0F77C:
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1E0F708;
            }
            L_1E0F784:
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x24 + 0xB8) = t26;
            IL2CPP_WRITE_BARRIER((x24 + 0xB8), t26);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t27 < 1) goto L_1E0F850;
            x25 = t27;
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            L_1E0F7D0:
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2016.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x24 + 0xC0) == 0) {
                x0 = t28;
                goto L_1E0F86C;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x1C) = (MEM32(MEM64(x24 + 0xC0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xC0) + 0x10) == 0) {
                x0 = t28;
                goto L_1E0F86C;
            }
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x1 = t28;
                x10 = MEM64(x26);
                x8 = MEM64(x24 + 0xC0);
                goto L_1E0F834;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x18) = (MEM64(MEM64(x24 + 0xC0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20) = t28;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20), t28);
            goto L_1E0F848;
            L_1E0F834:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E0F848:
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1E0F7D0;
            }
            L_1E0F850:
            return x24;
            L_1E0F86C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E0F870 Offset: 0x1E0F870
        public void .ctor()
        {
            if ((*(0x3B0A1B9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019));
                goto L_1E0F994;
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
            *(0x3B0A1B9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019));
            L_1E0F994:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E0FC28;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019.ctor(x0);
            this.headerReader = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelUnit>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.unitsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSector>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x40);
            this.sectorsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFaction>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.factionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.patrolPathsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPerson>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.peopleById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.passengerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFleet>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.fleetsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMission>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.missionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x14);
            this.missionObjectivesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>));
            if (x0 == 0) goto L_1E0FC28;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.triggerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E0FC28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
