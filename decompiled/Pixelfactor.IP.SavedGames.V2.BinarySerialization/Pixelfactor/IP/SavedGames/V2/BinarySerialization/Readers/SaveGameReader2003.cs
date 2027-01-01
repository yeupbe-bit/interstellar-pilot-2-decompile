// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
// TypeDefIndex: 7825
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
{
    public class SaveGameReader2003 : ISaveGameReader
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

        // RVA: 0x1DE44C0 Offset: 0x1DE44C0
        public static ISavedGame ReadFromPath(string path)
        {
            if ((*(0x3B0A06E) & 1) != 0) {
                x19 = path;
                x20 = &slot(typeof(System.IO.BinaryReader));
                goto L_1DE4510;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            *(0x3B0A06E) = 1;
            x20 = &slot(typeof(System.IO.BinaryReader));
            L_1DE4510:
            t1 = System.IO.File.OpenRead(path);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) {
                x20 = t1;
                goto L_1DE45F4;
            }
            System.IO.BinaryReader.ctor(x0, t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            if (x0 == 0) {
                x19 = x0;
                x20 = x0;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1DE45F8;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ctor(x0);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.Read(x0, x0);
            x0 = t2;
            x19 = x0;
            x20 = 0;
            x21 = t2;
            x22 = &slot(typeof(System.IDisposable));
            L_1DE4584:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1DE45B4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1DE459C:
            if (MEM64(x10 - 0x8) == x1) goto L_1DE45C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1DE459C;
            }
            L_1DE45B4:
            il2cpp_helper_0xB00148(x19);
            goto L_1DE45D0;
            L_1DE45C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1DE45D0:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1DE45FC;
            return x21;
            L_1DE45F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE45F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE45FC:
            il2cpp_helper_0xAF5570(x20);
            L_1DE4608:
            if (x1 != 1) {
                x21 = x0;
                goto L_1DE462C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            x0 = t5;
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1DE4584;
            L_1DE462C:
            x20 = 0;
            L_1DE4630:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1DE4660;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1DE4648:
            if (MEM64(x10 - 0x8) == x1) goto L_1DE4670;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1DE4648;
            }
            L_1DE4660:
            il2cpp_helper_0xB00148(x19);
            goto L_1DE467C;
            L_1DE4670:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1DE467C:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1DE4694;
            _Unwind_Resume(x21);
            L_1DE4694:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            goto L_1DE4630;
        }

        // RVA: 0x1DE46A8 Offset: 0x1DE46A8
        public ISavedGame Read(BinaryReader reader)
        {
            if ((*(0x3B0A06F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
                goto L_1DE4BB0;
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
            IL2CPP_RUNTIME_CLASS_INIT("Loaded cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded fleets" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction AIs / bounty boards" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded wormholes" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded NPC pilots" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded header" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded unit cargo capacity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded ditched units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded auto-fire component data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded auto-turret module data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction relations" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded no destruction units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction opinions" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Loaded faction avatar profile Ids" /* string literal */);
            *(0x3B0A06F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            L_1DE4BB0:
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
            if (x0 == 0) goto L_1DE5F40;
            Pixelfactor.IP.SavedGames.V2.Model.SavedGame.ctor(x0);
            if (this.headerReader == 0) {
                x0 = this.headerReader;
                x23 = x0;
                goto L_1DE5F40;
            }
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019.Read(this.headerReader, reader);
            if (t1 == 0) {
                x23 = x0;
                x8 = t1;
                goto L_1DE4C48;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1DE5F44;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1DE5F44;
            }
            x23 = x0;
            x8 = t1;
            L_1DE4C48:
            MEM64(x23 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x10), x8);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded header" /* string literal */, reader);
            if (reader == 0) goto L_1DE5F40;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadSectors(this, reader);
            if (MEM64(x23 + 0x28) == 0) {
                x0 = t3;
                goto L_1DE5F40;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x23 + 0x28), t3);
            local_10 = x23;
            if (MEM64(x23 + 0x28) == 0) {
                x0 = MEM64(x23 + 0x28);
                goto L_1DE5F40;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x28));
            MEM64((sp + 0xb0) + 0x20) = local_18;
            local_e0 = local_28;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>.Add()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelSector>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>.Add()));
            L_1DE4D2C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xd0));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1DE4D5C;
            }
            if (local_28 == 0) {
                x0 = t5;
                x2 = local_28;
                goto L_1DE5F08;
            }
            if (this.sectorsById == 0) {
                x0 = this.sectorsById;
                x2 = local_28;
                goto L_1DE5F0C;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.sectorsById, MEM32(local_28 + 0x10), local_28);
            goto L_1DE4D2C;
            L_1DE4D5C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded sectors" /* string literal */, reader);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactions(this, reader);
            if (MEM64(x24 + 0x30) == 0) {
                x0 = t7;
                goto L_1DE5F40;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x30), t7);
            if (MEM64(x24 + 0x30) == 0) {
                x0 = MEM64(x24 + 0x30);
                goto L_1DE5F40;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x30));
            MEM64((sp + 0xb0)) = local_18;
            local_c0 = local_28;
            x0 = t8;
            L_1DE4DF8:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1DE4E28;
            }
            if (local_28 == 0) {
                x0 = t9;
                x2 = local_28;
                goto L_1DE5F10;
            }
            if (this.factionsById == 0) {
                x0 = this.factionsById;
                x2 = local_28;
                goto L_1DE5F14;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.factionsById, MEM32(local_28 + 0x10), local_28);
            goto L_1DE4DF8;
            L_1DE4E28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded factions" /* string literal */, reader);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllFactionAvatarProfileIds(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded faction avatar profile Ids" /* string literal */, reader);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPatrolPaths(this, reader);
            if (MEM64(x24 + 0x38) == 0) {
                x0 = t12;
                goto L_1DE5F40;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x38), t12);
            if (MEM64(x24 + 0x38) == 0) {
                x0 = MEM64(x24 + 0x38);
                goto L_1DE5F40;
            }
            t13 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x38));
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t13;
            L_1DE4EF0:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1DE4F20;
            }
            if (local_28 == 0) {
                x0 = t14;
                x2 = local_28;
                goto L_1DE5F18;
            }
            if (this.patrolPathsById == 0) {
                x0 = this.patrolPathsById;
                x2 = local_28;
                goto L_1DE5F1C;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.patrolPathsById, MEM32(local_28 + 0x10), local_28);
            goto L_1DE4EF0;
            L_1DE4F20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded patrol paths" /* string literal */, reader);
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllFactionRelations(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded faction relations" /* string literal */, reader);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllFactionRecentDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded faction recent damage" /* string literal */, reader);
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllFactionOpinions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded faction opinions" /* string literal */, reader);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnits(this, reader, x24);
            if (MEM64(x24 + 0x40) == 0) {
                x0 = MEM64(x24 + 0x40);
                goto L_1DE5F40;
            }
            t19 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x40));
            local_70 = local_18;
            local_80 = local_28;
            x0 = t19;
            L_1DE5034:
            t20 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_1DE5064;
            }
            if (local_28 == 0) {
                x0 = t20;
                x2 = local_28;
                goto L_1DE5F20;
            }
            if (this.unitsById == 0) {
                x0 = this.unitsById;
                x2 = local_28;
                goto L_1DE5F24;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.unitsById, MEM32(local_28 + 0x10), local_28);
            goto L_1DE5034;
            L_1DE5064:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded units" /* string literal */, reader);
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitRadii(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded unit radii" /* string literal */, reader);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadNamedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded named units" /* string literal */, reader);
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllComponentUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded all unit components" /* string literal */, reader);
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitsUnderConstruction(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitTotalDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadModdedComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded modded components" /* string literal */, reader);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitCapacitorCharges(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded unit capacitor charges" /* string literal */, reader);
            t28 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadCloakedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded unit cloak states" /* string literal */, reader);
            t29 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPoweredDownComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded powered down units" /* string literal */, reader);
            t30 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitEngineThrottles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded engine throttle data" /* string literal */, reader);
            t31 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadComponentUnitCargo(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded cargo" /* string literal */, reader);
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllShieldHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded damaged shields" /* string literal */, reader);
            t33 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllUnitComponentHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded damaged components" /* string literal */, reader);
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadActiveUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded active units" /* string literal */, reader);
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllUnitHealthDatas(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded destructable units" /* string literal */, reader);
            t36 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllFactionIntel(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded faction intel" /* string literal */, reader);
            t37 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPassengerGroups(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded passenger groups" /* string literal */, reader);
            t38 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadWormholes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded wormholes" /* string literal */, reader);
            t39 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadHangars(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded hangers" /* string literal */, reader);
            t40 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t41 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFleets(this, reader);
            if (MEM64(x24 + 0x48) == 0) {
                x0 = t41;
                goto L_1DE5F40;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x48), t41);
            if (MEM64(x24 + 0x48) == 0) {
                x0 = MEM64(x24 + 0x48);
                goto L_1DE5F40;
            }
            t42 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x48));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t42;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>.Add()));
            L_1DE54D8:
            t43 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t43 & 1) == 0) {
                x0 = t43;
                goto L_1DE5508;
            }
            if (local_28 == 0) {
                x0 = t43;
                x2 = local_28;
                goto L_1DE5F28;
            }
            if (this.fleetsById == 0) {
                x0 = this.fleetsById;
                x2 = local_28;
                goto L_1DE5F2C;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.fleetsById, MEM32(local_28 + 0x10), local_28);
            goto L_1DE54D8;
            L_1DE5508:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded fleets" /* string literal */, reader);
            t44 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadNamedFleets(this, reader);
            t45 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t46 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPeople(this, reader, (sp + 0xe8));
            if (MEM64(x24 + 0x20) == 0) {
                x0 = t46;
                goto L_1DE5F40;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x20), t46);
            if (t46 == 0) goto L_1DE5F40;
            if (MEM16(MEM64(t46) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
                x22 = t46;
                goto L_1DE55D4;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
            x10 = (MEM64(MEM64(t46) + 0xB0) + 8);
            x22 = t46;
            x8 = MEM64(t46);
            x9 = MEM16(MEM64(t46) + 0x12A);
            L_1DE55BC:
            if (MEM64(x10 - 0x8) == x1) goto L_1DE55E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1DE55BC;
            }
            L_1DE55D4:
            il2cpp_helper_0xB00148(x22);
            goto L_1DE55F0;
            L_1DE55E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1DE55F0:
            t47 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t47 == 0) {
                x0 = t47;
                x23 = t47;
                goto L_1DE5F4C;
            }
            x0 = t47;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            x23 = t47;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>.Add()));
            L_1DE561C:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1DE564C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1DE5634:
            if (MEM64(x10 - 0x8) == x1) goto L_1DE565C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1DE5634;
            }
            L_1DE564C:
            il2cpp_helper_0xB00148(x23);
            goto L_1DE5668;
            L_1DE565C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1DE5668:
            t48 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t48 & 1) == 0) {
                x0 = t48;
                goto L_1DE56F0;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1DE56A8;
            }
            x0 = t48;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1DE5690:
            if (MEM64(x10 - 0x8) == x1) goto L_1DE56B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1DE5690;
            }
            L_1DE56A8:
            il2cpp_helper_0xB00148(x23);
            goto L_1DE56C4;
            L_1DE56B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1DE56C4:
            t49 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t49 == 0) {
                x0 = t49;
                x2 = t49;
                goto L_1DE5F30;
            }
            if (this.peopleById == 0) {
                x0 = this.peopleById;
                x2 = t49;
                goto L_1DE5F34;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.peopleById, MEM32(t49 + 0x20), t49);
            goto L_1DE561C;
            L_1DE56F0:
            if (x23 == 0) {
                x21 = 0x13;
                x24 = 0;
                goto L_1DE575C;
            }
            x21 = 0x13;
            x24 = 0;
            L_1DE56FC:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1DE5734;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1DE571C:
            if (MEM64(x10 - 0x8) == x1) goto L_1DE5744;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1DE571C;
            }
            L_1DE5734:
            il2cpp_helper_0xB00148(x23);
            goto L_1DE5750;
            L_1DE5744:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1DE5750:
            t50 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t50;
            L_1DE575C:
            if (x24 != 0) goto L_1DE61F4;
            if (x21 == 0x13) {
                x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
                goto L_1DE5778;
            }
            if (x21 != 0) goto L_1DE5EE4;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
            L_1DE5778:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded people" /* string literal */, reader);
            t51 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFleetOrders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded fleet orders" /* string literal */, reader);
            t52 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadNpcPilots(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded NPC pilots" /* string literal */, reader);
            t53 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionLeaders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded faction leaders" /* string literal */, reader);
            t54 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadJobs(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded jobs" /* string literal */, reader);
            t55 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllFactionAIsAndBountyBoards(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded faction AIs / bounty boards" /* string literal */, reader);
            t56 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionAIExcludedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded faction excluded unit data" /* string literal */, reader);
            t57 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionMercenaryData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded mercenary data" /* string literal */, reader);
            t58 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t59 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFleetSpawners(this, reader);
            if (MEM64(x24 + 0x50) == 0) {
                x0 = t59;
                goto L_1DE5F40;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x50), t59);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded NPC fleet spawners" /* string literal */, reader);
            t60 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t61 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadMissions(this, reader);
            if (MEM64(x24 + 0x60) == 0) {
                x0 = t61;
                goto L_1DE5F40;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x60), t61);
            if (MEM64(x24 + 0x60) == 0) {
                x0 = MEM64(x24 + 0x60);
                goto L_1DE5F40;
            }
            t62 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x60));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t62;
            x21 = &slot("Loaded jobs" /* string literal */);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.MoveNext()));
            L_1DE59C0:
            t63 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t63 & 1) == 0) {
                x0 = t63;
                goto L_1DE59F0;
            }
            if (local_28 == 0) {
                x0 = t63;
                x2 = local_28;
                goto L_1DE5F38;
            }
            if (this.missionsById == 0) {
                x0 = this.missionsById;
                x2 = local_28;
                goto L_1DE5F3C;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionsById, MEM32(local_28 + 0x14), local_28);
            goto L_1DE59C0;
            L_1DE59F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, MEM64(x21), reader);
            t64 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t65 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t65 & 1) == 0) goto L_1DE5A80;
            t66 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadGamePlayer(this, reader);
            MEM64(x24 + 0x58) = t66;
            IL2CPP_WRITE_BARRIER((x24 + 0x58), t66);
            if (MEM64((x24 + 0x58)) == 0) {
                x0 = MEM64((x24 + 0x58));
                goto L_1DE5F40;
            }
            MEM64(MEM64((x24 + 0x58)) + 0x38) = 0;
            IL2CPP_WRITE_BARRIER((MEM64((x24 + 0x58)) + 0x38), 0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded player data" /* string literal */, reader);
            L_1DE5A80:
            t67 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t68 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x24 + 0x68) = t68;
            IL2CPP_WRITE_BARRIER((x24 + 0x68), t68);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded hud data" /* string literal */, reader);
            t69 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAllFactionTransactions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded all faction transactions" /* string literal */, reader);
            t70 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t71 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadScenarioData(this, reader);
            MEM64(x24 + 0x70) = t71;
            IL2CPP_WRITE_BARRIER((x24 + 0x70), t71);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded world" /* string literal */, reader);
            t72 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t73 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadMoons(this, reader);
            if (MEM64((x24 + 0x70) + 0x8) == 0) {
                x0 = t73;
                goto L_1DE5F40;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64((x24 + 0x70) + 0x8), t73);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded moons" /* string literal */, reader);
            t74 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t75 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadSeedOptions(t74, reader);
            MEM64(x24 + 0x80) = t75;
            IL2CPP_WRITE_BARRIER((x24 + 0x80), t75);
            t76 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAutoTurretModuleData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded auto-turret module data" /* string literal */, reader);
            t77 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAutoFireComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded auto-fire component data" /* string literal */, reader);
            t78 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitCaptureCooldownTimes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded unit capture cooldown times" /* string literal */, reader);
            t79 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPlayerFleetSettings(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded player fleet settings" /* string literal */, reader);
            t80 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadCustomSectorAppearances(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded custom sector appearances" /* string literal */, reader);
            t81 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitMass(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded unit mass" /* string literal */, reader);
            t82 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitCargoCapacity(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded unit cargo capacity" /* string literal */, reader);
            t83 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitScanRange(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded unit scan range" /* string literal */, reader);
            t84 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadInvulnerableUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded invulnerable units" /* string literal */, reader);
            t85 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadNoDestructionUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded no destruction units" /* string literal */, reader);
            t86 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFleetOrderAvailableCredits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded fleet order available credits" /* string literal */, reader);
            t87 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPersonCustomTitles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded person custom titles" /* string literal */, reader);
            t88 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadTriggerGroups(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded trigger groups" /* string literal */, reader);
            t89 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadDitchedUnits(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded ditched units" /* string literal */, reader);
            t90 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t91 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadEngineData(t90, reader);
            MEM64(x24 + 0x90) = t91;
            IL2CPP_WRITE_BARRIER((x24 + 0x90), t91);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.PrintStatus(x0, "Loaded engine data" /* string literal */, reader);
            L_1DE5EE4:
            return x24;
            L_1DE5F08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DE5F44:
            il2cpp_helper_0xB0EE7C(x8);
            L_1DE5F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DE622C;
            L_1DE61F4:
            il2cpp_helper_0xAF5570(x24);
            x24 = 0;
            goto L_1DE6208;
            L_1DE6208:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            if (x24 == 0) goto L_1DE62C0;
            il2cpp_helper_0xAF5570(x24);
            L_1DE622C:
            if (x1 != 1) {
                x22 = x0;
                goto L_1DE6254;
            }
            t92 = __cxa_begin_catch(x0);
            t93 = __cxa_end_catch(t92);
            if (x23 != 0) {
                x0 = t93;
                x21 = 0;
                x22 = x0;
                x24 = MEM64(t92);
                goto L_1DE56FC;
            }
            x0 = t93;
            x21 = 0;
            x22 = x0;
            x24 = MEM64(t92);
            goto L_1DE575C;
            L_1DE6254:
            if (x23 == 0) {
                x24 = 0;
                goto L_1DE62BC;
            }
            x24 = 0;
            L_1DE625C:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1DE6294;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1DE627C:
            if (MEM64(x10 - 0x8) == x1) goto L_1DE62A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1DE627C;
            }
            L_1DE6294:
            il2cpp_helper_0xB00148(x23);
            goto L_1DE62B0;
            L_1DE62A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1DE62B0:
            t94 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1DE62BC:
            if (x24 != 0) goto L_1DE62C8;
            L_1DE62C0:
            _Unwind_Resume(x22);
            L_1DE62C8:
            il2cpp_helper_0xAF5570(x24);
            if (x23 != 0) {
                x22 = x0;
                goto L_1DE625C;
            }
            x22 = x0;
            goto L_1DE62BC;
        }

        // RVA: 0x1DEAAEC Offset: 0x1DEAAEC
        private void ReadDitchedUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A070) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1DEAB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            *(0x3B0A070) = 1;
            L_1DEAB3C:
            if (reader == 0) goto L_1DEAC5C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEAC40;
            x22 = t1;
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            L_1DEAB70:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DEAC38;
            if (savedGame == 0) {
                x0 = t3;
                goto L_1DEAC5C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1DEAC5C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            MEM32((x0 + 0x10) + 0x8) = t3;
            if (MEM64(savedGame + 0x98) == 0) goto L_1DEAC5C;
            MEM32(MEM64(savedGame + 0x98) + 0x1C) = (MEM32(MEM64(savedGame + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x98) + 0x10) == 0) goto L_1DEAC5C;
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x23 = MEM64(savedGame + 0x98);
                x24 = x0;
                x9 = local_b0;
                goto L_1DEAC20;
            }
            MEM32(MEM64(savedGame + 0x98) + 0x18) = (MEM64(MEM64(savedGame + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20), x0);
            goto L_1DEAC38;
            L_1DEAC20:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1DEAC38:
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DEAB70;
            }
            L_1DEAC40:
            return;
            L_1DEAC5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEAC60 Offset: 0x1DEAC60
        private ModelEngineData ReadEngineData(BinaryReader reader)
        {
            if ((*(0x3B0A071) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
                goto L_1DEAC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            *(0x3B0A071) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            L_1DEAC94:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEADE0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData.ctor(x0);
            if (reader == 0) goto L_1DEADE0;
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
            L_1DEADE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA818 Offset: 0x1DEA818
        private void ReadTriggerGroups(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A072) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = savedGame;
                x20 = this;
                x21 = savedGame;
                goto L_1DEA87C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            *(0x3B0A072) = 1;
            L_1DEA87C:
            if (reader == 0) goto L_1DEAAE8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA94C;
            x0 = t1;
            x22 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            L_1DEA8B0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadTriggerGroup(x0, reader);
            if (savedGame == 0) {
                x0 = t2;
                goto L_1DEAAE8;
            }
            if (MEM64(savedGame + 0x88) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1DEAAE8;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x1C) = (MEM32(MEM64(savedGame + 0x88) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x88) + 0x10) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1DEAAE8;
            }
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x0 = MEM64(savedGame + 0x88);
                x23 = t2;
                x9 = MEM64(x24);
                goto L_1DEA914;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x18) = (MEM64(MEM64(savedGame + 0x88) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20), t2);
            if (t2 != 0) {
                x23 = t2;
                goto L_1DEA92C;
            }
            goto L_1DEAAE8;
            L_1DEA914:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            if (x23 == 0) goto L_1DEAAE8;
            L_1DEA92C:
            if (this.triggerGroupsById == 0) {
                x0 = this.triggerGroupsById;
                goto L_1DEAAE8;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.triggerGroupsById, MEM32(x23 + 0x10), x23);
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DEA8B0;
            }
            L_1DEA94C:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1DEAAD0;
            x21 = t3;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            L_1DEA980:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) {
                x22 = t4;
                goto L_1DEAA2C;
            }
            x22 = t4;
            x23 = t5;
            L_1DEA9B4:
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadTrigger(this, reader);
            if (x22 == 0) {
                x0 = t6;
                goto L_1DEAAE8;
            }
            if (MEM64(x22 + 0x38) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1DEAAE8;
            }
            MEM32(MEM64(x22 + 0x38) + 0x1C) = (MEM32(MEM64(x22 + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x38) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1DEAAE8;
            }
            if (MEM64(MEM64(x22 + 0x38) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                x9 = MEM64(x25);
                goto L_1DEAA14;
            }
            MEM32(MEM64(x22 + 0x38) + 0x18) = (MEM64(MEM64(x22 + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20), t6);
            goto L_1DEAA24;
            L_1DEAA14:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DEAA24:
            if (MEM64(MEM64(x22 + 0x38) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DEA9B4;
            }
            L_1DEAA2C:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t7 < 1) goto L_1DEAAC4;
            x23 = t7;
            L_1DEAA4C:
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadAction(this, reader);
            if (x22 == 0) {
                x0 = t8;
                goto L_1DEAAE8;
            }
            if (MEM64(x22 + 0x40) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1DEAAE8;
            }
            MEM32(MEM64(x22 + 0x40) + 0x1C) = (MEM32(MEM64(x22 + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x40) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1DEAAE8;
            }
            if (MEM64(MEM64(x22 + 0x40) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                x9 = MEM64(x26);
                goto L_1DEAAAC;
            }
            MEM32(MEM64(x22 + 0x40) + 0x18) = (MEM64(MEM64(x22 + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20) = t8;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20), t8);
            goto L_1DEAABC;
            L_1DEAAAC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DEAABC:
            if (MEM64(MEM64(x22 + 0x40) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DEAA4C;
            }
            L_1DEAAC4:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1DEA980;
            }
            L_1DEAAD0:
            return;
            L_1DEAAE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEADE4 Offset: 0x1DEADE4
        private ModelTriggerGroup ReadTriggerGroup(BinaryReader reader)
        {
            if ((*(0x3B0A073) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
                goto L_1DEAE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            *(0x3B0A073) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            L_1DEAE18:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEAF04;
            Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup.ctor(x0);
            if (reader == 0) goto L_1DEAF04;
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
            L_1DEAF04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEAF08 Offset: 0x1DEAF08
        private ModelTrigger ReadTrigger(BinaryReader reader)
        {
            if ((*(0x3B0A074) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b0a000;
                x20 = reader;
                x21 = this;
                goto L_1DEAF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            *(0x3B0A074) = 1;
            x19 = 0x3b0a000;
            L_1DEAF54:
            if (reader == 0) goto L_1DEB0C4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Triggers.TriggerUtils.CreateModelTrigger(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1DEB0C4;
            }
            MEM8(t2 + 0x10) = (t3 & 1);
            if (t1 == 0x64) {
                x19 = t2;
                goto L_1DEB064;
            }
            if (t1 == 0x32c8) {
                x19 = t2;
                goto L_1DEB014;
            }
            if (t1 != 0x3e80) {
                x19 = t2;
                goto L_1DEB0B0;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (MEM8(MEM64(t2) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                x19 = t2;
                goto L_1DEB0C8;
            }
            if (MEM64((MEM64(MEM64(t2) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                x19 = t2;
                goto L_1DEB0C8;
            }
            MEM64(t2 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((t2 + 0x18), t4);
            x19 = t2;
            goto L_1DEB0B0;
            L_1DEB014:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1DEB0C8;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1DEB0C8;
            }
            MEM8(x19 + 0x11) = (t5 & 1);
            goto L_1DEB0B0;
            L_1DEB064:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1DEB0C8;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1DEB0C8;
            }
            MEM32(x19 + 0x14) = f0;
            L_1DEB0B0:
            return x19;
            L_1DEB0C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DEB0C8:
            il2cpp_helper_0xB0EE7C(x19);
        }

        // RVA: 0x1DEB0D0 Offset: 0x1DEB0D0
        private ModelAction ReadAction(BinaryReader reader)
        {
            if ((*(0x3B0A075) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b0a000;
                x20 = reader;
                x21 = this;
                goto L_1DEB170;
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
            *(0x3B0A075) = 1;
            x19 = 0x3b0a000;
            L_1DEB170:
            if (reader == 0) goto L_1DEB5A0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Actions.ActionUtils.CreateModelAction(t1);
            if (t1 <= 0x1) {
                x19 = t2;
                x22 = t1;
                goto L_1DEB1F8;
            }
            if (t1 == 0x1) {
                x19 = t2;
                goto L_1DEB3C0;
            }
            if (t1 == 0x1) {
                x19 = t2;
                goto L_1DEB29C;
            }
            if (t1 != 0x1) {
                x19 = t2;
                goto L_1DEB58C;
            }
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1DEB5A0;
            }
            x0 = t3;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            x19 = t2;
            goto L_1DEB37C;
            L_1DEB1F8:
            if (x22 == 0x28a1) goto L_1DEB4A4;
            if (x22 == 0x1) goto L_1DEB360;
            if (x22 != 0x1) goto L_1DEB58C;
            if (x19 == 0) goto L_1DEB5AC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1DEB5A4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1DEB5A4;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(reader, this.missionObjectivesById);
            MEM64(x19 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x19 + 0x10) + 0x8) = (t5 & 1);
            goto L_1DEB58C;
            L_1DEB29C:
            if (x19 == 0) goto L_1DEB2D4;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1DEB5A4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1DEB5A4;
            }
            L_1DEB2D4:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t8 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(MEM64(x21 + 0x50), t6);
            if (t8 == 0) goto L_1DEB58C;
            if (MEM64(t8 + 0x60) == 0) {
                x0 = MEM64(t8 + 0x60);
                x20 = t7;
                goto L_1DEB5A0;
            }
            if (t7 >= MEM32(MEM64(t8 + 0x60) + 0x18)) goto L_1DEB58C;
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(t8 + 0x60), t7);
            if (x19 == 0) {
                x0 = t9;
                x20 = t7;
                goto L_1DEB5A0;
            }
            MEM64(x19 + 0x10) = t9;
            x0 = (x19 + 0x10);
            x1 = t9;
            goto L_1DEB3B8;
            L_1DEB360:
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMission(x20, MEM64(x21 + 0x50));
            if (x19 == 0) {
                x0 = t10;
                goto L_1DEB5A0;
            }
            x0 = t10;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            L_1DEB37C:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x10) + 0x12C)) {
                x1 = MEM64(x10);
                goto L_1DEB5A4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x10) + 0x12C)) - 0x8) != MEM64(x10)) {
                x1 = MEM64(x10);
                goto L_1DEB5A4;
            }
            MEM64(x19 + 0x10) = x0;
            x0 = (x19 + 0x10);
            x1 = x0;
            L_1DEB3B8:
            IL2CPP_WRITE_BARRIER(x0, x1);
            goto L_1DEB58C;
            L_1DEB3C0:
            if (x19 == 0) goto L_1DEB3F8;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1DEB5A4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1DEB5A4;
            }
            L_1DEB3F8:
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x228))(x20, MEM64(MEM64(x20) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t11 < 1) goto L_1DEB58C;
            x22 = t11;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1DEB420:
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            if (t12 == 0) goto L_1DEB498;
            if (x19 == 0) {
                x0 = t12;
                goto L_1DEB5A0;
            }
            if (MEM64(x19 + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                goto L_1DEB5A0;
            }
            MEM32(MEM64(x19 + 0x10) + 0x1C) = (MEM32(MEM64(x19 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                goto L_1DEB5A0;
            }
            if (MEM64(MEM64(x19 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                x9 = MEM64(x23);
                goto L_1DEB488;
            }
            MEM32(MEM64(x19 + 0x10) + 0x18) = (MEM64(MEM64(x19 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20) = t12;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20), t12);
            goto L_1DEB498;
            L_1DEB488:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DEB498:
            if (MEM64(MEM64(x19 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DEB420;
            }
            goto L_1DEB58C;
            L_1DEB4A4:
            if (x19 == 0) goto L_1DEB4DC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1DEB5A4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1DEB5A4;
            }
            L_1DEB4DC:
            t13 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x298))(x20, MEM64(MEM64(x20) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (x19 == 0) {
                x0 = t13;
                goto L_1DEB5A0;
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
            L_1DEB58C:
            return x19;
            L_1DEB5A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DEB5A4:
            il2cpp_helper_0xB0EE7C(x19);
            L_1DEB5AC:
            t18 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            IL2CPP_THROW_NULL_REFERENCE(t18);
        }

        // RVA: 0x1DEA740 Offset: 0x1DEA740
        private void ReadPersonCustomTitles(BinaryReader reader)
        {
            if ((*(0x3B0A076) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DEA778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            *(0x3B0A076) = 1;
            L_1DEA778:
            if (reader == 0) goto L_1DEA814;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA800;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            L_1DEA7A4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t2);
            if (t4 == 0) goto L_1DEA7F8;
            MEM64(t4 + 0x40) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x40), t3);
            L_1DEA7F8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DEA7A4;
            }
            L_1DEA800:
            return;
            L_1DEA814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA600 Offset: 0x1DEA600
        private void ReadFleetOrderAvailableCredits(BinaryReader reader)
        {
            if ((*(0x3B0A077) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DEA654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            *(0x3B0A077) = 1;
            L_1DEA654:
            if (reader == 0) goto L_1DEA73C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA724;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            L_1DEA688:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (((t3 >> 31) & 1) != 0) goto L_1DEA71C;
            if (t5 == 0) goto L_1DEA71C;
            if (MEM64(t5 + 0x68) == 0) {
                x0 = t5;
                goto L_1DEA73C;
            }
            if (MEM64(MEM64(t5 + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(t5 + 0x68) + 0x10);
                goto L_1DEA73C;
            }
            if (t3 >= MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) goto L_1DEA71C;
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(t5 + 0x68) + 0x10), t3);
            if (t6 == 0) {
                x0 = t6;
                goto L_1DEA73C;
            }
            MEM32(t6 + 0x10) = t4;
            L_1DEA71C:
            if (t3 != MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DEA688;
            }
            L_1DEA724:
            return;
            L_1DEA73C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA37C Offset: 0x1DEA37C
        private void ReadUnitCargoCapacity(BinaryReader reader)
        {
            if ((*(0x3B0A078) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DEA3B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A078) = 1;
            L_1DEA3B4:
            if (reader == 0) goto L_1DEA448;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA434;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DEA3E0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DEA42C;
            if (MEM64(t2 + 0x80) == 0) goto L_1DEA42C;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x28) = 0;
            L_1DEA42C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DEA3E0;
            }
            L_1DEA434:
            return;
            L_1DEA448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA44C Offset: 0x1DEA44C
        private void ReadUnitScanRange(BinaryReader reader)
        {
            if ((*(0x3B0A079) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DEA484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0A079) = 1;
            L_1DEA484:
            if (reader == 0) goto L_1DEA51C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA508;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<int>..ctor()));
            L_1DEA4B0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DEA500;
            if (MEM64(t2 + 0x80) == 0) goto L_1DEA500;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0x40) = 0;
            L_1DEA500:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DEA4B0;
            }
            L_1DEA508:
            return;
            L_1DEA51C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA520 Offset: 0x1DEA520
        private void ReadInvulnerableUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DEA58C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA57C;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1DEA55C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1DEA574;
            MEM8(t2 + 0x90) = x22;
            L_1DEA574:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DEA55C;
            }
            L_1DEA57C:
            return;
            L_1DEA58C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA590 Offset: 0x1DEA590
        private void ReadNoDestructionUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DEA5FC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA5EC;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1DEA5CC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1DEA5E4;
            MEM8(t2 + 0x91) = x22;
            L_1DEA5E4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DEA5CC;
            }
            L_1DEA5EC:
            return;
            L_1DEA5FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA2B4 Offset: 0x1DEA2B4
        private void ReadUnitMass(BinaryReader reader)
        {
            if ((*(0x3B0A07A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DEA2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A07A) = 1;
            L_1DEA2EC:
            if (reader == 0) goto L_1DEA378;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA364;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DEA318:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DEA35C;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(t2 + 0xC0) = 0;
            L_1DEA35C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DEA318;
            }
            L_1DEA364:
            return;
            L_1DEA378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE7098 Offset: 0x1DE7098
        private void ReadUnitsUnderConstruction(BinaryReader reader)
        {
            if ((*(0x3B0A07B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE70D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A07B) = 1;
            L_1DE70D4:
            if (reader == 0) goto L_1DE718C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE7174;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1DE7100:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1DE716C;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1DE718C;
            }
            MEM32(MEM64(t5 + 0x80) + 0x50) = (t3 & 0xff);
            MEM32(MEM64(t5 + 0x80) + 0x54) = f0;
            L_1DE716C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE7100;
            }
            L_1DE7174:
            return;
            L_1DE718C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE7190 Offset: 0x1DE7190
        private void ReadUnitTotalDamageReceived(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DE7210;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE7200;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DE71C8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DE71F8;
            MEM32(t2 + 0x94) = f0;
            L_1DE71F8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE71C8;
            }
            L_1DE7200:
            return;
            L_1DE7210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA230 Offset: 0x1DEA230
        private void ReadCustomSectorAppearances(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DEA2B0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA2A0;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DEA268:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadCustomSectorAppearance(t2, reader);
            if (t2 == 0) goto L_1DEA298;
            MEM64(t2 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x88), t3);
            L_1DEA298:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DEA268;
            }
            L_1DEA2A0:
            return;
            L_1DEA2B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEB5C0 Offset: 0x1DEB5C0
        private ModelSectorAppearance ReadCustomSectorAppearance(BinaryReader reader)
        {
            if ((*(0x3B0A07C) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
                goto L_1DEB5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            *(0x3B0A07C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            L_1DEB5F4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEB6E0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance.ctor(x0);
            if (reader == 0) goto L_1DEB6E0;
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
            L_1DEB6E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA0D4 Offset: 0x1DEA0D4
        private void ReadPlayerFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B0A07D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DEA114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B0A07D) = 1;
            L_1DEA114:
            if (reader == 0) goto L_1DEA22C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA210;
            x21 = t1;
            L_1DEA140:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DEA208;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1DEA22C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1DEA22C;
            MEM64(MEM64(t2 + 0x60) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x60) + 0x38), x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1DEA22C;
            if (MEM64(MEM64(t2 + 0x60) + 0x38) == 0) goto L_1DEA22C;
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x10) = (t3 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x11) = (t4 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x12) = (t5 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x13) = (t6 & 1);
            L_1DEA208:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DEA140;
            }
            L_1DEA210:
            return;
            L_1DEA22C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEA004 Offset: 0x1DEA004
        private void ReadUnitCaptureCooldownTimes(BinaryReader reader)
        {
            if ((*(0x3B0A07E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DEA03C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0A07E) = 1;
            L_1DEA03C:
            if (reader == 0) goto L_1DEA0D0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DEA0BC;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<double>..ctor()));
            L_1DEA068:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DEA0B4;
            if (MEM64(t2 + 0x80) == 0) goto L_1DEA0B4;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x10) = 0;
            L_1DEA0B4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DEA068;
            }
            L_1DEA0BC:
            return;
            L_1DEA0D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE9D48 Offset: 0x1DE9D48
        private void ReadAutoTurretModuleData(BinaryReader reader)
        {
            if ((*(0x3B0A07F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE9D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            *(0x3B0A07F) = 1;
            L_1DE9D80:
            if (reader == 0) goto L_1DE9E18;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE9E04;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            L_1DE9DAC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1DE9DFC;
            if (MEM64(t2 + 0x80) == 0) goto L_1DE9DFC;
            local_8 = 0;
            System.Nullable<Int32Enum>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0xBC) = 0;
            L_1DE9DFC:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE9DAC;
            }
            L_1DE9E04:
            return;
            L_1DE9E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE88E4 Offset: 0x1DE88E4
        private void ReadNamedFleets(BinaryReader reader)
        {
            if ((*(0x3B0A080) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE891C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            *(0x3B0A080) = 1;
            L_1DE891C:
            if (reader == 0) goto L_1DE89B8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE89A4;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            L_1DE8948:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (t4 == 0) goto L_1DE899C;
            MEM64(t4 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x18), t3);
            L_1DE899C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE8948;
            }
            L_1DE89A4:
            return;
            L_1DE89B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE6DC0 Offset: 0x1DE6DC0
        private void ReadUnitRadii(BinaryReader reader)
        {
            if ((*(0x3B0A081) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE6E0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A081) = 1;
            L_1DE6E0C:
            if (reader == 0) goto L_1DE6EC8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE6EAC;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DE6E40:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) goto L_1DE6EA4;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x24));
            MEM64(t4 + 0xB8) = 0;
            L_1DE6EA4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE6E40;
            }
            L_1DE6EAC:
            return;
            L_1DE6EC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE9C50 Offset: 0x1DE9C50
        private ModelSeedOptions ReadSeedOptions(BinaryReader reader)
        {
            if ((*(0x3B0A082) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1DE9C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            *(0x3B0A082) = 1;
            L_1DE9C7C:
            if (reader == 0) goto L_1DE9D44;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1DE9D30;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            if (x0 == 0) goto L_1DE9D44;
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
            goto L_1DE9D34;
            L_1DE9D30:
            x20 = 0;
            L_1DE9D34:
            return x20;
            L_1DE9D44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE9BC0 Offset: 0x1DE9BC0
        private IEnumerable<ModelMoon> ReadMoons(BinaryReader reader)
        {
            if ((*(0x3B0A083) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadMoons>d__36));
                goto L_1DE9BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadMoons>d__36));
            *(0x3B0A083) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadMoons>d__36));
            L_1DE9BFC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DE9C4C;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadMoons>d__36.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1DE9C4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE99AC Offset: 0x1DE99AC
        private ModelScenarioData ReadScenarioData(BinaryReader reader)
        {
            if ((*(0x3B0A084) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
                goto L_1DE9A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            *(0x3B0A084) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            L_1DE9A00:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DE9BBC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData.ctor(x0);
            if (reader == 0) goto L_1DE9BBC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            if ((t1 & 1) == 0) {
                x20 = x0;
                goto L_1DE9A50;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x10) = f0;
            x20 = x0;
            L_1DE9A50:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1DE9AB8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            if (x0 == 0) goto L_1DE9BBC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner.ctor(x0);
            MEM64(x20 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x0);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x20)) == 0) {
                x0 = t4;
                goto L_1DE9BBC;
            }
            MEM64(MEM64((x20 + 0x20)) + 0x10) = f0;
            L_1DE9AB8:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) goto L_1DE9B48;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            if (x0 == 0) goto L_1DE9BBC;
            Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData.ctor(x0);
            MEM64(x20 + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t6;
                goto L_1DE9BBC;
            }
            MEM32(MEM64((x20 + 0x28)) + 0x10) = t6;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t7;
                goto L_1DE9BBC;
            }
            MEM64(MEM64((x20 + 0x28)) + 0x18) = t7;
            IL2CPP_WRITE_BARRIER((MEM64((x20 + 0x28)) + 0x18), t7);
            L_1DE9B48:
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x30) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x34) = (t9 & 1);
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x36) = (t10 & 1);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x38) = f0;
            return x20;
            L_1DE9BBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE9874 Offset: 0x1DE9874
        private void ReadAllFactionTransactions(BinaryReader reader)
        {
            if ((*(0x3B0A085) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE98AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            *(0x3B0A085) = 1;
            L_1DE98AC:
            if (reader == 0) goto L_1DE99A8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE9994;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            L_1DE98DC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1DE9988;
            x22 = t2;
            x23 = t3;
            L_1DE9910:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionTransaction(this, reader);
            if (x22 == 0) {
                x0 = t4;
                goto L_1DE99A8;
            }
            if (MEM64(x22 + 0xF0) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1DE99A8;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x1C) = (MEM32(MEM64(x22 + 0xF0) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xF0) + 0x10) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1DE99A8;
            }
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1DE9970;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x18) = (MEM64(MEM64(x22 + 0xF0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20), t4);
            goto L_1DE9980;
            L_1DE9970:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DE9980:
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DE9910;
            }
            L_1DE9988:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1DE98DC;
            }
            L_1DE9994:
            return;
            L_1DE99A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEB6E4 Offset: 0x1DEB6E4
        private ModelFactionTransaction ReadFactionTransaction(BinaryReader reader)
        {
            if ((*(0x3B0A086) & 1) != 0) {
                x1 = reader;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
                goto L_1DEB72C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0A086) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            L_1DEB72C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEB88C;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction.ctor(x0);
            if (reader == 0) goto L_1DEB88C;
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
                goto L_1DEB870;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t10);
            x19 = x0;
            x8 = 0;
            goto L_1DEB874;
            L_1DEB870:
            x8 = 0;
            L_1DEB874:
            MEM64(x19 + 0x40) = x8;
            return x19;
            L_1DEB88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE952C Offset: 0x1DE952C
        private ModelPlayer ReadGamePlayer(BinaryReader reader)
        {
            if ((*(0x3B0A087) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
                goto L_1DE95A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            *(0x3B0A087) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            L_1DE95A8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DE9870;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer.ctor(x0);
            if (reader == 0) goto L_1DE9870;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1DE9668;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1DE95EC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1DE9660;
            if (MEM64(x21 + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1DE9870;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1DE9870;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1DE9650;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DE9660;
            L_1DE9650:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DE9660:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DE95EC;
            }
            L_1DE9668:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1DE9704;
            x22 = t3;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            L_1DE9690:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPlayerMessage(this, reader);
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t4;
                goto L_1DE9870;
            }
            MEM32(MEM64(x21 + 0x18) + 0x1C) = (MEM32(MEM64(x21 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x18) + 0x10) == 0) {
                x0 = t4;
                goto L_1DE9870;
            }
            if (MEM64(MEM64(x21 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x1 = t4;
                x23 = MEM64(x21 + 0x18);
                x9 = MEM64(x24);
                goto L_1DE96E8;
            }
            MEM32(MEM64(x21 + 0x18) + 0x18) = (MEM64(MEM64(x21 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20), t4);
            goto L_1DE96FC;
            L_1DE96E8:
            System.Collections.Generic.List<object>.AddWithResize(x23, x1);
            L_1DE96FC:
            if (MEM64(MEM64(x21 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DE9690;
            }
            L_1DE9704:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) goto L_1DE97EC;
            x22 = t5;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            L_1DE9734:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1DE9870;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage.ctor(x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPlayerMessage(this, reader);
            MEM64(x0 + 0x10) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t7);
            if (MEM64(x21 + 0x20) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1DE9870;
            }
            MEM32(MEM64(x21 + 0x20) + 0x1C) = (MEM32(MEM64(x21 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1DE9870;
            }
            if (MEM64(MEM64(x21 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x20);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1DE97D0;
            }
            MEM32(MEM64(x21 + 0x20) + 0x18) = (MEM64(MEM64(x21 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20), x0);
            goto L_1DE97E4;
            L_1DE97D0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1DE97E4:
            if (MEM64(MEM64(x21 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DE9734;
            }
            L_1DE97EC:
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPlayerWaypointIfSet(this, reader);
            MEM64(x21 + 0x30) = t8;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t8);
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t10 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.missionsById, t9);
            MEM64(x21 + 0x28) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), t10);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPlayerStats(this, reader, x21);
            return x21;
            L_1DE9870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEBB24 Offset: 0x1DEBB24
        private void ReadPlayerStats(BinaryReader reader, ModelPlayer player)
        {
            if ((*(0x3B0A088) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = player;
                x20 = player;
                x21 = this;
                goto L_1DEBB78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            *(0x3B0A088) = 1;
            L_1DEBB78:
            if (reader == 0) goto L_1DEBCD0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x0 = t1;
                goto L_1DEBC78;
            }
            if (player == 0) {
                x0 = t1;
                goto L_1DEBCD0;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t1;
                goto L_1DEBCD0;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) != 0) {
                x22 = t1;
                goto L_1DEBBEC;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelSector>));
            if (x0 == 0) goto L_1DEBCD0;
            System.Collections.Generic.List<object>.ctor(x0, 0x40);
            MEM64((MEM64(player + 0x40) + 0x10)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(player + 0x40) + 0x10), x0);
            x22 = t1;
            L_1DEBBEC:
            x23 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1DEBBF4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DEBC70;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t2;
                goto L_1DEBCD0;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1DEBCD0;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1DEBCD0;
            }
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1DEBC60;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DEBC70;
            L_1DEBC60:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DEBC70:
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DEBBF4;
            }
            L_1DEBC78:
            if (player == 0) goto L_1DEBCD0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x248))(reader, MEM64(MEM64(reader) + 0x250), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t3;
                goto L_1DEBCD0;
            }
            MEM64(MEM64(player + 0x40) + 0x18) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t4;
                goto L_1DEBCD0;
            }
            MEM32(MEM64(player + 0x40) + 0x20) = t4;
            return;
            L_1DEBCD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEBAD4 Offset: 0x1DEBAD4
        private ModelPlayerWaypoint ReadPlayerWaypointIfSet(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DEBB20;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1DEBB10;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPlayerWaypoint(this, reader); // tail call
            L_1DEBB10:
            return 0;
            L_1DEBB20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEBCD4 Offset: 0x1DEBCD4
        public ModelPlayerWaypoint ReadPlayerWaypoint(BinaryReader reader)
        {
            if ((*(0x3B0A089) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
                goto L_1DEBD10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            *(0x3B0A089) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            L_1DEBD10:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEBDAC;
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
            if (reader == 0) goto L_1DEBDAC;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x30) = (t3 & 1);
            return x0;
            L_1DEBDAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEB890 Offset: 0x1DEB890
        public ModelPlayerMessage ReadPlayerMessage(BinaryReader reader)
        {
            if ((*(0x3B0A08A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
                goto L_1DEB8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            *(0x3B0A08A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            L_1DEB8CC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEBAD0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage.ctor(x0);
            if (reader == 0) goto L_1DEBAD0;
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
                goto L_1DEBA24;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = t10;
            x20 = x0;
            goto L_1DEBABC;
            L_1DEBA24:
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
            L_1DEBABC:
            return x20;
            L_1DEBAD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE949C Offset: 0x1DE949C
        private IEnumerable<ModelMission> ReadMissions(BinaryReader reader)
        {
            if ((*(0x3B0A08B) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadMissions>d__45));
                goto L_1DE94D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadMissions>d__45));
            *(0x3B0A08B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadMissions>d__45));
            L_1DE94D8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DE9528;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadMissions>d__45.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1DE9528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE940C Offset: 0x1DE940C
        private IEnumerable<ModelFleetSpawner> ReadFleetSpawners(BinaryReader reader)
        {
            if ((*(0x3B0A08C) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadFleetSpawners>d__46));
                goto L_1DE9448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadFleetSpawners>d__46));
            *(0x3B0A08C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadFleetSpawners>d__46));
            L_1DE9448:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DE9498;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadFleetSpawners>d__46.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1DE9498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE91D4 Offset: 0x1DE91D4
        private void ReadFactionMercenaryData(BinaryReader reader)
        {
            if ((*(0x3B0A08D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE9254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting mercenary faction {0} to have FactionAI" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info for faction {0}" /* string literal */);
            *(0x3B0A08D) = 1;
            L_1DE9254:
            if (reader == 0) goto L_1DE9408;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE93E8;
            x21 = t1;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x27 = &slot("loading mercenary info" /* string literal */);
            x28 = &slot(typeof(int));
            L_1DE9298:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t5 == 0) {
                x22 = t2;
                goto L_1DE935C;
            }
            if (t6 == 0) {
                x22 = t2;
                x23 = t3;
                goto L_1DE9368;
            }
            if (MEM64(t5 + 0xE0) == 0) {
                x22 = t2;
                goto L_1DE93B0;
            }
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1DE9408;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo.ctor(x0);
            MEM64(x0 + 0x18) = f0;
            MEM64(x0 + 0x10) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t6);
            MEM64(MEM64(t5 + 0xE0) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0xE0) + 0x50), x0);
            goto L_1DE93A4;
            L_1DE935C:
            x0 = x22;
            x1 = MEM64(x27);
            goto L_1DE939C;
            L_1DE9368:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t7 = System.String.Format("loading mercenary info for faction {0}" /* string literal */, x0);
            x0 = x23;
            x1 = t7;
            L_1DE939C:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1DE93A4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE9298;
            }
            goto L_1DE93E8;
            L_1DE93B0:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t8 = System.String.Format("Expecting mercenary faction {0} to have FactionAI" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1DE93A4;
            L_1DE93E8:
            return;
            L_1DE9408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE908C Offset: 0x1DE908C
        private void ReadFactionAIExcludedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A08E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE90C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B0A08E) = 1;
            L_1DE90C4:
            if (reader == 0) goto L_1DE91D0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE91BC;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1DE90F4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1DE91B0;
            x22 = t2;
            x23 = t3;
            L_1DE9128:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (x22 == 0) goto L_1DE91A8;
            if (t4 == 0) goto L_1DE91A8;
            if (MEM64(x22 + 0xE0) == 0) goto L_1DE91A8;
            if (MEM64(MEM64(x22 + 0xE0) + 0x48) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1DE91D0;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1DE91D0;
            }
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1DE9198;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20), t4);
            goto L_1DE91A8;
            L_1DE9198:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DE91A8:
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) != MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DE9128;
            }
            L_1DE91B0:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1DE90F4;
            }
            L_1DE91BC:
            return;
            L_1DE91D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE8FA0 Offset: 0x1DE8FA0
        private void ReadAllFactionAIsAndBountyBoards(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DE9088;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE9078;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DE8FD8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x22 = t2;
                goto L_1DE903C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.FactionAIReader.Read(reader, t4, this.sectorsById);
            if (t2 == 0) {
                x0 = t5;
                goto L_1DE9088;
            }
            MEM64(t2 + 0xE0) = t5;
            IL2CPP_WRITE_BARRIER((t2 + 0xE0), t5);
            x22 = t2;
            L_1DE903C:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_1DE9070;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionBountyBoard(this, reader);
            if (x22 == 0) {
                x0 = t7;
                goto L_1DE9088;
            }
            MEM64(x22 + 0xE8) = t7;
            IL2CPP_WRITE_BARRIER((x22 + 0xE8), t7);
            L_1DE9070:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE8FD8;
            }
            L_1DE9078:
            return;
            L_1DE9088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEBDB0 Offset: 0x1DEBDB0
        private ModelFactionBountyBoard ReadFactionBountyBoard(BinaryReader reader)
        {
            if ((*(0x3B0A08F) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
                goto L_1DEBDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            *(0x3B0A08F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            L_1DEBDF8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEBEC4;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard.ctor(x0);
            if (reader == 0) goto L_1DEBEC4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1DEBEB0;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            L_1DEBE3C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionBountyBoardItem(this, reader);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t2;
                goto L_1DEBEC4;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1DEBEC4;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(x21 + 0x10);
                goto L_1DEBE94;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DEBEA8;
            L_1DEBE94:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1DEBEA8:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DEBE3C;
            }
            L_1DEBEB0:
            return x21;
            L_1DEBEC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEBEC8 Offset: 0x1DEBEC8
        private ModelFactionBountyBoardItem ReadFactionBountyBoardItem(BinaryReader reader)
        {
            if ((*(0x3B0A090) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
                goto L_1DEBF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0A090) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            L_1DEBF14:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEC038;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadPerson(reader, this.peopleById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            if (reader == 0) goto L_1DEC038;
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
                goto L_1DEBFFC;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            x21 = x0;
            x8 = 0;
            x9 = 0;
            L_1DEBFFC:
            MEM64(x21 + 0x40) = x9;
            MEM64(x21 + 0x48) = x8;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            MEM64(x21 + 0x50) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t7);
            return x21;
            L_1DEC038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE8E8C Offset: 0x1DE8E8C
        private void ReadJobs(BinaryReader reader)
        {
            if ((*(0x3B0A091) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE8EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            *(0x3B0A091) = 1;
            L_1DE8EC0:
            if (reader == 0) goto L_1DE8F9C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE8F8C;
            x21 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            L_1DE8EEC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.JobReader.Read(reader, t2, this.sectorsById, this.factionsById, this.unitsById);
            if (t3 == 0) {
                x0 = t3;
                goto L_1DE8F9C;
            }
            if (MEM64(t3 + 0x30) == 0) goto L_1DE8F84;
            if (MEM64(MEM64(t3 + 0x30) + 0xA8) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1DE8F9C;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) = (MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1DE8F9C;
            }
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                x9 = MEM64(x22);
                goto L_1DE8F74;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) = (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20), t3);
            goto L_1DE8F84;
            L_1DE8F74:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DE8F84:
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) != MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DE8EEC;
            }
            L_1DE8F8C:
            return;
            L_1DE8F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE8D3C Offset: 0x1DE8D3C
        private void ReadFactionLeaders(BinaryReader reader)
        {
            if ((*(0x3B0A092) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE8D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction leaders" /* string literal */);
            *(0x3B0A092) = 1;
            L_1DE8D90:
            if (reader == 0) goto L_1DE8E88;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE8E70;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            x27 = &slot("loading faction leaders" /* string literal */);
            L_1DE8DCC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t3);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DE8E44;
            }
            if (t5 == 0) {
                x23 = t3;
                goto L_1DE8E58;
            }
            MEM64(t4 + 0xD8) = t5;
            IL2CPP_WRITE_BARRIER((t4 + 0xD8), t5);
            goto L_1DE8E68;
            L_1DE8E44:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x27));
            goto L_1DE8E68;
            L_1DE8E58:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownPersonMessage(x23, MEM64(x27));
            L_1DE8E68:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE8DCC;
            }
            L_1DE8E70:
            return;
            L_1DE8E88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE8BD4 Offset: 0x1DE8BD4
        private void ReadNpcPilots(BinaryReader reader)
        {
            if ((*(0x3B0A093) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE8C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            *(0x3B0A093) = 1;
            L_1DE8C18:
            if (reader == 0) goto L_1DE8D38;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE8D24;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            L_1DE8C4C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadNpcPilot(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DE8D38;
            }
            if (MEM64(t2 + 0x20) == 0) {
                x22 = t2;
                goto L_1DE8C74;
            }
            MEM64(MEM64(t2 + 0x20) + 0x78) = t2;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x20) + 0x78), t2);
            x22 = t2;
            L_1DE8C74:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t3);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (MEM64((x22 + 0x10)) == 0) goto L_1DE8D1C;
            if (MEM64(MEM64((x22 + 0x10)) + 0x78) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1DE8D38;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1DE8D38;
            }
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                x9 = MEM64(x25);
                goto L_1DE8D08;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) = (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20), x22);
            goto L_1DE8D1C;
            L_1DE8D08:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DE8D1C:
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DE8C4C;
            }
            L_1DE8D24:
            return;
            L_1DE8D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEC03C Offset: 0x1DEC03C
        private ModelNpcPilot ReadNpcPilot(BinaryReader reader)
        {
            if ((*(0x3B0A094) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
                goto L_1DEC084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            *(0x3B0A094) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            L_1DEC084:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEC124;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot.ctor(x0);
            if (reader == 0) goto L_1DEC124;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t1);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1DEC124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE89BC Offset: 0x1DE89BC
        private IEnumerable<ModelPerson> ReadPeople(BinaryReader reader, out ModelPerson playerPerson)
        {
            if ((*(0x3B0A095) & 1) != 0) {
                x19 = playerPerson;
                x2 = playerPerson;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
                goto L_1DE8A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPerson>));
            *(0x3B0A095) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
            L_1DE8A1C:
            local_c = 0;
            MEM64(playerPerson) = 0;
            IL2CPP_WRITE_BARRIER(playerPerson, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DE8B2C;
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            if (reader == 0) goto L_1DE8B2C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1DE8B10;
            }
            x22 = x0;
            x23 = t1;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            L_1DE8A80:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPerson(this, reader, (sp + 12));
            if (0 == 0) {
                x0 = t2;
                x24 = t2;
                goto L_1DE8AAC;
            }
            MEM64(playerPerson) = t2;
            IL2CPP_WRITE_BARRIER(playerPerson, t2);
            x24 = t2;
            L_1DE8AAC:
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) goto L_1DE8B2C;
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x9 = MEM64(x25);
                goto L_1DE8AF0;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x24);
            goto L_1DE8B08;
            L_1DE8AF0:
            System.Collections.Generic.List<object>.AddWithResize(x22, x24);
            L_1DE8B08:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DE8A80;
            }
            L_1DE8B10:
            return x22;
            L_1DE8B2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEC128 Offset: 0x1DEC128
        private ModelPerson ReadPerson(BinaryReader reader, out bool isPlayer)
        {
            if ((*(0x3B0A096) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = isPlayer;
                x20 = isPlayer;
                x22 = this;
                goto L_1DEC1A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            IL2CPP_RUNTIME_CLASS_INIT("loading person id {0}" /* string literal */);
            *(0x3B0A096) = 1;
            L_1DEC1A4:
            if (reader == 0) goto L_1DEC5A0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            if (x0 == 0) goto L_1DEC5A0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPerson.ctor(x0);
            MEM32(x0 + 0x20) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x21 = x0;
                x23 = t1;
                x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
                x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                x8 = MEM64(reader);
                goto L_1DEC240;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            x21 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            goto L_1DEC284;
            L_1DEC240:
            t5 = INDIRECT_CALL(MEM64(x8 + 0x298))(reader, MEM64(x8 + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t5);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x38) = t6;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), t6);
            L_1DEC284:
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
                goto L_1DEC3B4;
            }
            if (t15 != 0) {
                x0 = t15;
                x22 = t15;
                goto L_1DEC3B4;
            }
            local_c = x23;
            il2cpp_helper_0xB0EA88(typeof(int));
            t16 = System.String.Format("loading person id {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t14, t16);
            x22 = t15;
            goto L_1DEC418;
            L_1DEC3B4:
            if (x22 == 0) goto L_1DEC418;
            if (MEM64(x22 + 0x80) == 0) goto L_1DEC5A0;
            if (MEM64(MEM64(x22 + 0x80) + 0xB0) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1DEC5A0;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1DEC5A0;
            }
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                x9 = methodof(System.Collections.Generic.List<ModelPerson>.Add());
                goto L_1DEC420;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20), x21);
            goto L_1DEC434;
            L_1DEC418:
            x24 = 1;
            goto L_1DEC448;
            L_1DEC420:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1DEC434:
            MEM64(x21 + 0x68) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), x22);
            x24 = 0;
            L_1DEC448:
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((x24 & 1) != 0) goto L_1DEC484;
            if ((t17 & 1) == 0) goto L_1DEC484;
            if (x22 == 0) {
                x0 = t17;
                goto L_1DEC5A0;
            }
            if (MEM64(x22 + 0x80) == 0) {
                x0 = MEM64(x22 + 0x80);
                goto L_1DEC5A0;
            }
            MEM64(MEM64(x22 + 0x80) + 0xA8) = x21;
            IL2CPP_WRITE_BARRIER((MEM64(x22 + 0x80) + 0xA8), x21);
            MEM8(x21 + 0x70) = (t17 & 1);
            L_1DEC484:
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
            if ((t27 & 1) == 0) goto L_1DEC584;
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadNpcPilotSettings(reader);
            MEM64(x21 + 0x18) = t28;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), t28);
            L_1DEC584:
            return x21;
            L_1DEC5A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEC5A4 Offset: 0x1DEC5A4
        private static ModelNpcPilotSettings ReadNpcPilotSettings(BinaryReader reader)
        {
            if ((*(0x3B0A097) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
                goto L_1DEC5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            *(0x3B0A097) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            L_1DEC5D8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEC664;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings.ctor(x0);
            if (reader == 0) goto L_1DEC664;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1DEC664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE87BC Offset: 0x1DE87BC
        private IEnumerable<ModelFleet> ReadFleets(BinaryReader reader)
        {
            if ((*(0x3B0A098) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE8808;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleet>));
            *(0x3B0A098) = 1;
            L_1DE8808:
            if (reader == 0) goto L_1DE88E0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFleet>));
            if (x0 == 0) goto L_1DE88E0;
            System.Collections.Generic.List<object>.ctor(x0);
            if (t1 < 1) {
                x22 = x0;
                goto L_1DE88CC;
            }
            x21 = t1;
            x22 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            L_1DE8860:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFleet(this, reader);
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x0 = t2;
                goto L_1DE88E0;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1DE88B0;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), t2);
            goto L_1DE88C4;
            L_1DE88B0:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1DE88C4:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DE8860;
            }
            L_1DE88CC:
            return x22;
            L_1DE88E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEC668 Offset: 0x1DEC668
        private ModelFleet ReadFleet(BinaryReader reader)
        {
            if ((*(0x3B0A099) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
                goto L_1DEC6BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            *(0x3B0A099) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            L_1DEC6BC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEC88C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleet.ctor(x0);
            if (reader == 0) goto L_1DEC88C;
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
                goto L_1DEC81C;
            }
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, this.sectorsById, this.unitsById, this.fleetsById);
            MEM64(x0 + 0x50) = t10;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), t10);
            x20 = x0;
            L_1DEC81C:
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x58) = (t11 & 1);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x84) = t12;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) goto L_1DEC878;
            t14 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFleetSettings(t13, reader);
            MEM64(x20 + 0x60) = t14;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t14);
            L_1DEC878:
            return x20;
            L_1DEC88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE8B30 Offset: 0x1DE8B30
        private void ReadFleetOrders(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1DE8BD0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE8BBC;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1DE8B6C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DE8BD0;
            }
            local_0 = this.passengerGroupsById;
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadOrders(reader, MEM32(t2 + 0x10), this.factionsById, this.sectorsById, this.unitsById, this.fleetsById, this.patrolPathsById, this.peopleById);
            MEM64(t2 + 0x68) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x68), t3);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE8B6C;
            }
            L_1DE8BBC:
            return;
            L_1DE8BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEC890 Offset: 0x1DEC890
        private ModelFleetSettings ReadFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B0A09A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
                goto L_1DEC8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            *(0x3B0A09A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            L_1DEC8C4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEC9F8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings.ctor(x0);
            if (reader == 0) goto L_1DEC9F8;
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
            L_1DEC9F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE8394 Offset: 0x1DE8394
        private void ReadHangars(BinaryReader reader)
        {
            if ((*(0x3B0A09B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x20 = this;
                x21 = reader;
                goto L_1DE845C;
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
            *(0x3B0A09B) = 1;
            L_1DE845C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (reader == 0) goto L_1DE8778;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_4 = t1;
            if (t1 < 1) goto L_1DE8758;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = 0;
            L_1DE849C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadHangerItems(t2, reader);
            t4 = System.Linq.Enumerable.ToList<ValueTuple<int, int>>(t3);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) {
                x22 = t2;
                goto L_1DE8730;
            }
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                x23 = t5;
                goto L_1DE8778;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0xA0) != 0) {
                x0 = t5;
                x19 = reader;
                x22 = t2;
                x23 = t5;
                x24 = t4;
                goto L_1DE8530;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData));
            if (x0 == 0) {
                x23 = t5;
                goto L_1DE8778;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0xA0)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0xA0), x0);
            x22 = t2;
            x23 = t5;
            x24 = t4;
            L_1DE8530:
            if (x24 == 0) goto L_1DE8778;
            t6 = System.Collections.Generic.List<ValueTuple<int, int>>.GetEnumerator(x24);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1DE855C:
            t7 = System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1DE868C;
            }
            if (((x24 >> 31) & 1) != 0) {
                x0 = t7;
                goto L_1DE855C;
            }
            t8 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t8 == 0) goto L_1DE862C;
            if (MEM64(x23 + 0x80) == 0) {
                x0 = t8;
                goto L_1DE86A8;
            }
            if (MEM64(MEM64(x23 + 0x80) + 0xA0) == 0) {
                x0 = t8;
                goto L_1DE86C8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem));
            if (x0 == 0) goto L_1DE86C0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem.ctor(x0);
            MEM64(x0 + 0x10) = t8;
            MEM32((x0 + 0x10) + 0x8) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t8);
            if (MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) == 0) goto L_1DE86B0;
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) == 0) goto L_1DE86B8;
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10);
                x25 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>.Add());
                goto L_1DE8670;
            }
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DE855C;
            L_1DE862C:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(typeof(int));
            t9 = System.String.Format("loading hangars. Unknown docked unit inside unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t9);
            goto L_1DE855C;
            L_1DE8670:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            goto L_1DE855C;
            L_1DE868C:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            goto L_1DE8748;
            L_1DE86A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DE8778;
            L_1DE86B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DE8778;
            L_1DE86B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DE8778;
            L_1DE86C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DE8778;
            L_1DE86C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1DE8778;
            L_1DE8730:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, "loading hangars. Unknown hangar unit." /* string literal */);
            L_1DE8748:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1DE849C;
            }
            L_1DE8758:
            return;
            L_1DE8778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x24 = 0;
            goto L_1DE8790;
            L_1DE8790:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            if (x24 != 0) goto L_1DE87B0;
            _Unwind_Resume(x23);
            L_1DE87B0:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1DECDF0 Offset: 0x1DECDF0
        private IEnumerable<ValueTuple<int, int>> ReadHangerItems(BinaryReader reader)
        {
            if ((*(0x3B0A09C) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadHangerItems>d__64));
                goto L_1DECE24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadHangerItems>d__64));
            *(0x3B0A09C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadHangerItems>d__64));
            L_1DECE24:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DECE60;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadHangerItems>d__64.ctor(x0, -2);
            MEM64(x0 + 0x28) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), reader);
            return x0;
            L_1DECE60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE8298 Offset: 0x1DE8298
        private void ReadWormholes(BinaryReader reader)
        {
            if ((*(0x3B0A09D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE82DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data" /* string literal */);
            *(0x3B0A09D) = 1;
            L_1DE82DC:
            if (reader == 0) goto L_1DE8390;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE837C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot("loading wormhole data" /* string literal */);
            L_1DE8310:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadWormholeData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DE8364;
            }
            MEM64(t4 + 0xA0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xA0), t3);
            goto L_1DE8374;
            L_1DE8364:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, MEM64(x25));
            L_1DE8374:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE8310;
            }
            L_1DE837C:
            return;
            L_1DE8390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DECE64 Offset: 0x1DECE64
        private ModelUnitWormholeData ReadWormholeData(BinaryReader reader, int unitId)
        {
            if ((*(0x3B0A09E) & 1) != 0) {
                x1 = reader;
                x19 = unitId;
                x2 = unitId;
                x21 = this;
                x22 = reader;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
                goto L_1DECEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */);
            *(0x3B0A09E) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            L_1DECEE8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DED094;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData.ctor(x0);
            if (reader == 0) goto L_1DED094;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                x25 = &slot(typeof(int));
                x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
                goto L_1DECFA0;
            }
            local_c = unitId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading wormhole data for unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t1, t3);
            x20 = x0;
            x25 = &slot(typeof(int));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            L_1DECFA0:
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
            if (MEM8(x20 + 0x18) == 0) goto L_1DED078;
            if (MEM64((x20 + 0x40)) != 0) goto L_1DED078;
            local_8 = unitId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t8 = System.String.Format("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.MissingSectorMessage(t8);
            L_1DED078:
            return x20;
            L_1DED094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE8168 Offset: 0x1DE8168
        private void ReadPassengerGroups(BinaryReader reader)
        {
            if ((*(0x3B0A09F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE81AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            *(0x3B0A09F) = 1;
            L_1DE81AC:
            if (reader == 0) goto L_1DE8294;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE8280;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            L_1DE81E0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadPassengerGroup(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DE8294;
            }
            if (MEM64(t2 + 0x18) == 0) goto L_1DE8278;
            if (MEM64(MEM64(t2 + 0x18) + 0x98) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1DE8294;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) = (MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1DE8294;
            }
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                x22 = t2;
                x9 = MEM64(x23);
                goto L_1DE824C;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) = (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20), t2);
            x22 = t2;
            goto L_1DE8260;
            L_1DE824C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DE8260:
            if (this.passengerGroupsById == 0) {
                x0 = this.passengerGroupsById;
                goto L_1DE8294;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.passengerGroupsById, MEM32(x22 + 0x10), x22);
            L_1DE8278:
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) != MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DE81E0;
            }
            L_1DE8280:
            return;
            L_1DE8294:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DED098 Offset: 0x1DED098
        private ModelPassengerGroup ReadPassengerGroup(BinaryReader reader)
        {
            if ((*(0x3B0A0A0) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
                goto L_1DED0E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            *(0x3B0A0A0) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            L_1DED0E4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DED22C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup.ctor(x0);
            if (reader == 0) goto L_1DED22C;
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
            L_1DED22C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE806C Offset: 0x1DE806C
        private void ReadAllFactionIntel(BinaryReader reader)
        {
            if ((*(0x3B0A0A1) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE80B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel" /* string literal */);
            *(0x3B0A0A1) = 1;
            L_1DE80B0:
            if (reader == 0) goto L_1DE8164;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE8150;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading intel" /* string literal */);
            L_1DE80E4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionIntel(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DE8138;
            }
            MEM64(t4 + 0xB8) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB8), t3);
            goto L_1DE8148;
            L_1DE8138:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1DE8148:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE80E4;
            }
            L_1DE8150:
            return;
            L_1DE8164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DED230 Offset: 0x1DED230
        private ModelFactionIntel ReadFactionIntel(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A0A2) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
                goto L_1DED2C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel for faction {0}" /* string literal */);
            *(0x3B0A0A2) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            L_1DED2C8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DED600;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel.ctor(x0);
            if (reader == 0) goto L_1DED600;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                x23 = t2;
                x25 = &slot(typeof(int));
                x26 = &slot("loading intel for faction {0}" /* string literal */);
                goto L_1DED408;
            }
            x22 = x0;
            x23 = t2;
            x24 = t1;
            x25 = &slot(typeof(int));
            x26 = &slot("loading intel for faction {0}" /* string literal */);
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1DED33C:
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, x23);
            if (t3 == 0) goto L_1DED3A0;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1DED600;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1DED600;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                x9 = MEM64(x28);
                goto L_1DED3D8;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t3);
            goto L_1DED3E8;
            L_1DED3A0:
            local_1c = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t4 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(x23, t4);
            goto L_1DED3E8;
            L_1DED3D8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DED3E8:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = t5;
                x24 = (x24 - 1);
                goto L_1DED33C;
            }
            x23 = t5;
            L_1DED408:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x23 < 1) {
                x24 = t6;
                x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                x28 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
                goto L_1DED504;
            }
            x24 = t6;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1DED438:
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t7 == 0) goto L_1DED49C;
            if (MEM64(x22 + 0x18) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1DED600;
            }
            MEM32(MEM64(x22 + 0x18) + 0x1C) = (MEM32(MEM64(x22 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x18) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1DED600;
            }
            if (MEM64(MEM64(x22 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                x9 = MEM64(x28);
                goto L_1DED4D4;
            }
            MEM32(MEM64(x22 + 0x18) + 0x18) = (MEM64(MEM64(x22 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20), t7);
            goto L_1DED4E4;
            L_1DED49C:
            local_18 = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t8 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t8);
            goto L_1DED4E4;
            L_1DED4D4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DED4E4:
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                x24 = t9;
                goto L_1DED438;
            }
            x24 = t9;
            L_1DED504:
            if (x24 < 1) goto L_1DED5DC;
            L_1DED50C:
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t11 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t10);
            if (t11 == 0) {
                x23 = t10;
                goto L_1DED58C;
            }
            if (MEM64(x22 + 0x20) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1DED600;
            }
            MEM32(MEM64(x22 + 0x20) + 0x1C) = (MEM32(MEM64(x22 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1DED600;
            }
            if (MEM64(MEM64(x22 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                x9 = MEM64(x28);
                goto L_1DED5C4;
            }
            MEM32(MEM64(x22 + 0x20) + 0x18) = (MEM64(MEM64(x22 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20) = t11;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20), t11);
            goto L_1DED5D4;
            L_1DED58C:
            local_c = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t12 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x23, t12);
            goto L_1DED5D4;
            L_1DED5C4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DED5D4:
            if (MEM64(MEM64(x22 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x24 = (x24 - 1);
                goto L_1DED50C;
            }
            L_1DED5DC:
            return x22;
            L_1DED600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE7F38 Offset: 0x1DE7F38
        private void ReadAllUnitHealthDatas(BinaryReader reader)
        {
            if ((*(0x3B0A0A3) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE7F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading health data for unit {0}" /* string literal */);
            *(0x3B0A0A3) = 1;
            L_1DE7F8C:
            if (reader == 0) goto L_1DE8068;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE8050;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading health data for unit {0}" /* string literal */);
            L_1DE7FC8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DE8014;
            }
            MEM64(t4 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x88), t3);
            goto L_1DE8048;
            L_1DE8014:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DE8048:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE7FC8;
            }
            L_1DE8050:
            return;
            L_1DE8068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DED604 Offset: 0x1DED604
        private ModelUnitHealthData ReadUnitHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A0A4) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
                goto L_1DED638;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            *(0x3B0A0A4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            L_1DED638:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DED694;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData.ctor(x0);
            if (reader == 0) goto L_1DED694;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x10) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            return x0;
            L_1DED694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE7E04 Offset: 0x1DE7E04
        private void ReadActiveUnits(BinaryReader reader)
        {
            if ((*(0x3B0A0A5) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE7E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading active data for unit {0}" /* string literal */);
            *(0x3B0A0A5) = 1;
            L_1DE7E58:
            if (reader == 0) goto L_1DE7F34;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE7F1C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading active data for unit {0}" /* string literal */);
            L_1DE7E94:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadActiveUnitData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DE7EE0;
            }
            MEM64(t4 + 0xB0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB0), t3);
            goto L_1DE7F14;
            L_1DE7EE0:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DE7F14:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE7E94;
            }
            L_1DE7F1C:
            return;
            L_1DE7F34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DED698 Offset: 0x1DED698
        private ModelUnitActiveData ReadActiveUnitData(BinaryReader reader)
        {
            if ((*(0x3B0A0A6) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
                goto L_1DED6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            *(0x3B0A0A6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            L_1DED6CC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DED724;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            if (reader == 0) {
                x0 = t1;
                goto L_1DED724;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = f0;
            return x0;
            L_1DED724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE7CC8 Offset: 0x1DE7CC8
        private void ReadAllUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A0A7) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE7D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading component heatlh data for unit {0}" /* string literal */);
            *(0x3B0A0A7) = 1;
            L_1DE7D1C:
            if (reader == 0) goto L_1DE7E00;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE7DE8;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading component heatlh data for unit {0}" /* string literal */);
            L_1DE7D58:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitComponentHealthData(t3, reader);
            if (t3 == 0) {
                x22 = t2;
                goto L_1DE7DAC;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x1 = t4;
                x22 = t2;
                goto L_1DE7DAC;
            }
            MEM64(MEM64(t3 + 0x80) + 0x98) = t4;
            IL2CPP_WRITE_BARRIER((MEM64(t3 + 0x80) + 0x98), t4);
            goto L_1DE7DE0;
            L_1DE7DAC:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DE7DE0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE7D58;
            }
            L_1DE7DE8:
            return;
            L_1DE7E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DED728 Offset: 0x1DED728
        private ModelComponentUnitComponentHealthData ReadUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A0A8) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
                goto L_1DED77C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            *(0x3B0A0A8) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            L_1DED77C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DED894;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData.ctor(x0);
            if (reader == 0) goto L_1DED894;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1DED87C;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            L_1DED7C8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DED894;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DED894;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DED894;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1DED860;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DED874;
            L_1DED860:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DED874:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DED7C8;
            }
            L_1DED87C:
            return x20;
            L_1DED894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE7B74 Offset: 0x1DE7B74
        private void ReadAllShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A0A9) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE7BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading shield health data for unit {0}" /* string literal */);
            *(0x3B0A0A9) = 1;
            L_1DE7BCC:
            if (reader == 0) goto L_1DE7CC4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE7CA8;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading shield health data for unit {0}" /* string literal */);
            L_1DE7C0C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadShieldHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1DE7C6C;
            }
            if ((t4 == 0 ? x24 : t4) == 0) {
                x0 = t4;
                goto L_1DE7CC4;
            }
            if (MEM64((t4 == 0 ? x24 : t4) + 0x80) == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1DE7C6C;
            }
            MEM64(MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90) = t3;
            IL2CPP_WRITE_BARRIER((MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90), t3);
            x24 = (t4 == 0 ? x24 : t4);
            goto L_1DE7CA0;
            L_1DE7C6C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DE7CA0:
            if (t4 != 0) {
                x21 = (x21 - 1);
                goto L_1DE7C0C;
            }
            L_1DE7CA8:
            return;
            L_1DE7CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DED898 Offset: 0x1DED898
        private ModelComponentUnitShieldHealthData ReadShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A0AA) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1DED8E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            *(0x3B0A0AA) = 1;
            L_1DED8E4:
            if (reader == 0) goto L_1DEDA04;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            if (x0 == 0) goto L_1DEDA04;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData.ctor(x0);
            if (cond_EQ) {
                x20 = x0;
                goto L_1DED9EC;
            }
            x20 = x0;
            x22 = (t1 & 0xff);
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            L_1DED938:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DEDA04;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = (t2 & 0xff);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DEDA04;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DEDA04;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x21 = x0;
                x9 = MEM64(x24);
                goto L_1DED9D0;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DED9E4;
            L_1DED9D0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1DED9E4:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DED938;
            }
            L_1DED9EC:
            return x20;
            L_1DEDA04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE7A18 Offset: 0x1DE7A18
        private void ReadComponentUnitCargo(BinaryReader reader)
        {
            if ((*(0x3B0A0AB) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE7A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cargo data for unit {0}" /* string literal */);
            *(0x3B0A0AB) = 1;
            L_1DE7A70:
            if (reader == 0) goto L_1DE7B70;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE7B54;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading cargo data for unit {0}" /* string literal */);
            L_1DE7AB0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x0 = t3;
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1DE7B10;
            }
            if ((t3 == 0 ? x24 : t3) == 0) {
                x0 = t3;
                goto L_1DE7B70;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadComponentUnitCargoData(t3, reader);
            if (MEM64((t3 == 0 ? x24 : t3) + 0x80) == 0) {
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1DE7B18;
            }
            MEM64(MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88) = t4;
            IL2CPP_WRITE_BARRIER((MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88), t4);
            x24 = (t3 == 0 ? x24 : t3);
            goto L_1DE7B4C;
            L_1DE7B10:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadComponentUnitCargoData(x0, reader);
            L_1DE7B18:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DE7B4C:
            if (t3 != 0) {
                x21 = (x21 - 1);
                goto L_1DE7AB0;
            }
            L_1DE7B54:
            return;
            L_1DE7B70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEDA08 Offset: 0x1DEDA08
        private ModelComponentUnitCargoData ReadComponentUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B0A0AC) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
                goto L_1DEDA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            *(0x3B0A0AC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            L_1DEDA4C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEDB18;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1DEDB18;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1DEDB04;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            L_1DEDA90:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.ComponentUnitCargoDataItemReader.Read(reader);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t2;
                goto L_1DEDB18;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1DEDB18;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x22 = MEM64(x20 + 0x10);
                x9 = MEM64(x23);
                goto L_1DEDAE8;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DEDAFC;
            L_1DEDAE8:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1DEDAFC:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DEDA90;
            }
            L_1DEDB04:
            return x20;
            L_1DEDB18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE78A0 Offset: 0x1DE78A0
        private void ReadUnitEngineThrottles(BinaryReader reader)
        {
            if ((*(0x3B0A0AD) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE7908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading engine throttle data for unit {0}" /* string literal */);
            *(0x3B0A0AD) = 1;
            L_1DE7908:
            if (reader == 0) goto L_1DE7A14;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE79F4;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading engine throttle data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DE794C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DE79B8;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1DE79B8;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x80) = 0;
            goto L_1DE79EC;
            L_1DE79B8:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DE79EC:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE794C;
            }
            L_1DE79F4:
            return;
            L_1DE7A14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE76B8 Offset: 0x1DE76B8
        private void ReadPoweredDownComponents(BinaryReader reader)
        {
            if ((*(0x3B0A0AE) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE7720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading powered-down component data for unit {0}" /* string literal */);
            *(0x3B0A0AE) = 1;
            L_1DE7720:
            if (reader == 0) goto L_1DE789C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE787C;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading powered-down component data for unit {0}" /* string literal */);
            L_1DE7768:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1DE7870;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1DE77B8:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1DE7820;
            if (MEM64(x24 + 0x80) == 0) goto L_1DE7820;
            if (MEM64(MEM64(x24 + 0x80) + 0x70) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1DE789C;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1DE789C;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                x9 = local_b0;
                goto L_1DE7858;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18)) + 0x20) = t5;
            goto L_1DE7868;
            L_1DE7820:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1DE7868;
            L_1DE7858:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1DE7868:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DE77B8;
            }
            L_1DE7870:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1DE7768;
            }
            L_1DE787C:
            return;
            L_1DE789C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE9E1C Offset: 0x1DE9E1C
        private void ReadAutoFireComponents(BinaryReader reader)
        {
            if ((*(0x3B0A0AF) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE9E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading auto-fire component data for unit {0}" /* string literal */);
            *(0x3B0A0AF) = 1;
            L_1DE9E84:
            if (reader == 0) goto L_1DEA000;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE9FE0;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading auto-fire component data for unit {0}" /* string literal */);
            L_1DE9ECC:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1DE9FD4;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1DE9F1C:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1DE9F84;
            if (MEM64(x24 + 0x80) == 0) goto L_1DE9F84;
            if (MEM64(MEM64(x24 + 0x80) + 0x78) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1DEA000;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1DEA000;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                x9 = local_b0;
                goto L_1DE9FBC;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18)) + 0x20) = t5;
            goto L_1DE9FCC;
            L_1DE9F84:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1DE9FCC;
            L_1DE9FBC:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1DE9FCC:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DE9F1C;
            }
            L_1DE9FD4:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1DE9ECC;
            }
            L_1DE9FE0:
            return;
            L_1DEA000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE758C Offset: 0x1DE758C
        private void ReadCloakedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A0B0) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE75E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cloak state data for unit {0}" /* string literal */);
            *(0x3B0A0B0) = 1;
            L_1DE75E0:
            if (reader == 0) goto L_1DE76B4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE769C;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading cloak state data for unit {0}" /* string literal */);
            x26 = 1;
            L_1DE7620:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x22 = t2;
                goto L_1DE7660;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x22 = t2;
                goto L_1DE7660;
            }
            MEM8(MEM64(t3 + 0x80) + 0x68) = x26;
            goto L_1DE7694;
            L_1DE7660:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t4 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t4);
            L_1DE7694:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE7620;
            }
            L_1DE769C:
            return;
            L_1DE76B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE7414 Offset: 0x1DE7414
        private void ReadUnitCapacitorCharges(BinaryReader reader)
        {
            if ((*(0x3B0A0B1) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE747C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading capacitor charge data for unit {0}" /* string literal */);
            *(0x3B0A0B1) = 1;
            L_1DE747C:
            if (reader == 0) goto L_1DE7588;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE7568;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading capacitor charge data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1DE74C0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DE752C;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1DE752C;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x60) = 0;
            goto L_1DE7560;
            L_1DE752C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1DE7560:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE74C0;
            }
            L_1DE7568:
            return;
            L_1DE7588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE7214 Offset: 0x1DE7214
        private void ReadModdedComponents(BinaryReader reader)
        {
            if ((*(0x3B0A0B2) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE7278;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            *(0x3B0A0B2) = 1;
            L_1DE7278:
            if (reader == 0) goto L_1DE7410;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE73F4;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            L_1DE72B4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1DE73EC;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1DE7410;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0x58) != 0) {
                x0 = t5;
                x22 = t3;
                x23 = t4;
                x8 = MEM64(t5 + 0x80);
                goto L_1DE7364;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            if (x0 == 0) goto L_1DE7410;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0x58)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0x58), x0);
            if (MEM64(t5 + 0x80) == 0) goto L_1DE7410;
            x22 = t3;
            x23 = t4;
            x8 = MEM64(t5 + 0x80);
            L_1DE7364:
            if (MEM64(x8 + 0x58) == 0) goto L_1DE7410;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1DE7410;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem.ctor(x0);
            MEM32(x0 + 0x10) = x22;
            MEM32(x0 + 0x14) = x23;
            if (MEM64(MEM64(x8 + 0x58) + 0x10) == 0) goto L_1DE7410;
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) == 0) goto L_1DE7410;
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(x8 + 0x58) + 0x10);
                x25 = x0;
                x9 = MEM64(x28);
                goto L_1DE73D4;
            }
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DE73EC;
            L_1DE73D4:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1DE73EC:
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DE72B4;
            }
            L_1DE73F4:
            return;
            L_1DE7410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE6FD0 Offset: 0x1DE6FD0
        private void ReadAllComponentUnits(BinaryReader reader)
        {
            if ((*(0x3B0A0B3) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE7004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A0B3) = 1;
            L_1DE7004:
            if (reader == 0) goto L_1DE7094;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE7084;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1DE7030:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadComponentUnitData(this, reader);
            if (t3 == 0) {
                x0 = t4;
                goto L_1DE7094;
            }
            MEM64(t3 + 0x80) = t4;
            IL2CPP_WRITE_BARRIER((t3 + 0x80), t4);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE7030;
            }
            L_1DE7084:
            return;
            L_1DE7094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEDB1C Offset: 0x1DEDB1C
        private ModelComponentUnitData ReadComponentUnitData(BinaryReader reader)
        {
            if ((*(0x3B0A0B4) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
                goto L_1DEDB50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            *(0x3B0A0B4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            L_1DEDB50:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEDBEC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData.ctor(x0);
            if (reader == 0) goto L_1DEDBEC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0xB8) = t1;
            if (t1 != 1) {
                x20 = x0;
                goto L_1DEDBB0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            x20 = x0;
            L_1DEDBB0:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1DEDBDC;
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadComponentUnitFactoryData(t3, reader);
            MEM64(x20 + 0x48) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t4);
            L_1DEDBDC:
            return x20;
            L_1DEDBEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEDBF0 Offset: 0x1DEDBF0
        private ModelComponentUnitFactoryData ReadComponentUnitFactoryData(BinaryReader reader)
        {
            if ((*(0x3B0A0B5) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
                goto L_1DEDC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            *(0x3B0A0B5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            L_1DEDC44:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEDD5C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData.ctor(x0);
            if (reader == 0) goto L_1DEDD5C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1DEDD44;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            L_1DEDC90:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DEDD5C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DEDD5C;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DEDD5C;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1DEDD28;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DEDD3C;
            L_1DEDD28:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DEDD3C:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DEDC90;
            }
            L_1DEDD44:
            return x20;
            L_1DEDD5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE6ECC Offset: 0x1DE6ECC
        private void ReadNamedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A0B6) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE6F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A0B6) = 1;
            L_1DE6F04:
            if (reader == 0) goto L_1DE6FCC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE6FB8;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1DE6F30:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1DE6FB0;
            MEM64(t5 + 0x70) = t3;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), t3);
            MEM64(t5 + 0x78) = t4;
            IL2CPP_WRITE_BARRIER((t5 + 0x78), t4);
            L_1DE6FB0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE6F30;
            }
            L_1DE6FB8:
            return;
            L_1DE6FCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE62E0 Offset: 0x1DE62E0
        private void PrintStatus(string message, BinaryReader reader)
        {
            if ((*(0x3B0A0B7) & 1) != 0) {
                x0 = this;
                x1 = message;
                x19 = message;
                x2 = reader;
                x20 = reader;
                goto L_1DE632C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Console));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(long));
            IL2CPP_RUNTIME_CLASS_INIT("{0} - {1} bytes read" /* string literal */);
            *(0x3B0A0B7) = 1;
            L_1DE632C:
            if (reader == 0) goto L_1DE63CC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x188))(reader, MEM64(MEM64(reader) + 0x190), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1DE63CC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1F8))(t1, MEM64(MEM64(t1) + 0x200), x2, x3, x4, x5, x6, x7);
            local_8 = (t2 - 1);
            il2cpp_helper_0xB0EA88(typeof(long));
            t3 = System.String.Format("{0} - {1} bytes read" /* string literal */, message, x0);
            if (MEM32(typeof(System.Console) + 0xE0) != 0) {
                x19 = t3;
                goto L_1DE63B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Console));
            x19 = t3;
            L_1DE63B0:
            System.Console.WriteLine(x19);
            return;
            L_1DE63CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE6CCC Offset: 0x1DE6CCC
        private void ReadUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A0B8) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1DE6D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B0A0B8) = 1;
            L_1DE6D04:
            if (reader == 0) goto L_1DE6DBC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE6DAC;
            if (savedGame == 0) {
                x0 = t1;
                goto L_1DE6DBC;
            }
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1DE6D34:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnit(this, reader, MEM64(savedGame + 0x28), MEM64(savedGame + 0x30), x4);
            if (MEM64(savedGame + 0x40) == 0) {
                x0 = t2;
                goto L_1DE6DBC;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x1C) = (MEM32(MEM64(savedGame + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x40) + 0x10) == 0) {
                x0 = t2;
                goto L_1DE6DBC;
            }
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(savedGame + 0x40);
                goto L_1DE6D90;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x18) = (MEM64(MEM64(savedGame + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20), t2);
            goto L_1DE6DA4;
            L_1DE6D90:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1DE6DA4:
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DE6D34;
            }
            L_1DE6DAC:
            return;
            L_1DE6DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEDD60 Offset: 0x1DEDD60
        private ModelUnit ReadUnit(BinaryReader reader, IEnumerable<ModelSector> sectors, IEnumerable<ModelFaction> factions, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B0A0B9) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = sectors;
                x20 = this;
                x21 = 0x3b0a000;
                x22 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<>c__DisplayClass93_0));
                x24 = sectors;
                x3 = factions;
                x4 = units;
                goto L_1DEDE50;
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
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<>c__DisplayClass93_0.<ReadUnit>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<>c__DisplayClass93_0.<ReadUnit>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<>c__DisplayClass93_0));
            IL2CPP_RUNTIME_CLASS_INIT("loading unit {0}" /* string literal */);
            *(0x3B0A0B9) = 1;
            x21 = 0x3b0a000;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<>c__DisplayClass93_0));
            L_1DEDE50:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DEE238;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<>c__DisplayClass93_0.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
            if (x0 == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
                goto L_1DEE238;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnit.ctor(x0);
            if (reader == 0) {
                x21 = x0;
                goto L_1DEE238;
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
                goto L_1DEDF0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = x0;
            x23 = x0;
            x25 = t3;
            x26 = typevar(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass);
            x27 = &slot(typeof(System.Enum));
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            L_1DEDF0C:
            t4 = System.Type.GetTypeFromHandle(x26);
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = t4;
                x27 = x0;
                goto L_1DEDF48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = t4;
            x27 = x0;
            L_1DEDF48:
            t5 = System.Enum.IsDefined(x26, x27);
            if ((t5 & 1) == 0) goto L_1DEE23C;
            MEM32(x21 + 0x18) = x25;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x23 + 0x10) = t6;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelSector, bool>));
            if (x0 == 0) goto L_1DEE238;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<>c__DisplayClass93_0.<ReadUnit>b__0()));
            t7 = System.Linq.Enumerable.FirstOrDefault<object>(sectors, x0);
            MEM64(x21 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t7);
            if (((MEM32(x23 + 0x10) >> 31) & 1) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1DEE034;
            }
            if (MEM64((x21 + 0x20)) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1DEE034;
            }
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("loading unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(MEM32(x23 + 0x10), t8);
            x26 = &slot("loading unit {0}" /* string literal */);
            x27 = &slot(typeof(int));
            x28 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1DEE034:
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
            if (x0 == 0) goto L_1DEE238;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<>c__DisplayClass93_0.<ReadUnit>b__1()));
            t10 = System.Linq.Enumerable.FirstOrDefault<object>(factions, x0);
            MEM64(x21 + 0x40) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), t10);
            if (((MEM32(x23 + 0x14) >> 31) & 1) != 0) goto L_1DEE110;
            if (MEM64((x21 + 0x40)) != 0) goto L_1DEE110;
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t11 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(MEM32(x23 + 0x14), t11);
            L_1DEE110:
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) goto L_1DEE150;
            t14 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitCargoData(t13, reader);
            MEM64(x21 + 0x48) = t14;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), t14);
            L_1DEE150:
            t15 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t15 & 1) == 0) goto L_1DEE17C;
            t16 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitDebrisData(t15, reader);
            MEM64(x21 + 0x50) = t16;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t16);
            L_1DEE17C:
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t17 & 1) == 0) goto L_1DEE1A8;
            t18 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitAsteroidData(t17, reader);
            MEM64(x21 + 0x68) = t18;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), t18);
            L_1DEE1A8:
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t19 & 1) == 0) goto L_1DEE1D4;
            t20 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadShipTrader(t19, reader);
            MEM64(x21 + 0x58) = t20;
            IL2CPP_WRITE_BARRIER((x21 + 0x58), t20);
            L_1DEE1D4:
            t21 = Pixelfactor.IP.SavedGames.V2.Model.Helpers.UnitHelper.IsProjectile(MEM32(x21 + 0x18));
            if ((t21 & 1) == 0) goto L_1DEE214;
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t22 & 1) == 0) goto L_1DEE214;
            t23 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnitProjectileData(this, reader);
            MEM64(x21 + 0x60) = t23;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t23);
            L_1DEE214:
            return x21;
            L_1DEE238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DEE23C:
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unrecognised unit class {0}" /* string literal */);
            t24 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t24);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadUnit()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1DEE62C Offset: 0x1DEE62C
        private ModelUnitProjectileData ReadUnitProjectileData(BinaryReader reader)
        {
            if ((*(0x3B0A0BA) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
                goto L_1DEE668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            *(0x3B0A0BA) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            L_1DEE668:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEE724;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (reader == 0) goto L_1DEE724;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = f0;
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDamageType(reader);
            MEM64(x0 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t5);
            return x0;
            L_1DEE724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEE4BC Offset: 0x1DEE4BC
        private ModelUnitShipTraderData ReadShipTrader(BinaryReader reader)
        {
            if ((*(0x3B0A0BB) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
                goto L_1DEE510;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            *(0x3B0A0BB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            L_1DEE510:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEE628;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData.ctor(x0);
            if (reader == 0) goto L_1DEE628;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1DEE610;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            L_1DEE55C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DEE628;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t3;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DEE628;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1DEE628;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1DEE5F4;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DEE608;
            L_1DEE5F4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1DEE608:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DEE55C;
            }
            L_1DEE610:
            return x20;
            L_1DEE628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEE440 Offset: 0x1DEE440
        private ModelUnitAsteroidData ReadUnitAsteroidData(BinaryReader reader)
        {
            if ((*(0x3B0A0BC) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
                goto L_1DEE474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            *(0x3B0A0BC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            L_1DEE474:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEE4B8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData.ctor(x0);
            if (reader == 0) goto L_1DEE4B8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            return x0;
            L_1DEE4B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEE37C Offset: 0x1DEE37C
        private ModelUnitDebrisData ReadUnitDebrisData(BinaryReader reader)
        {
            if ((*(0x3B0A0BD) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
                goto L_1DEE3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            *(0x3B0A0BD) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            L_1DEE3B0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEE43C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData.ctor(x0);
            if (reader == 0) goto L_1DEE43C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x14) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t4;
            return x0;
            L_1DEE43C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEE2B8 Offset: 0x1DEE2B8
        private ModelUnitCargoData ReadUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B0A0BE) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
                goto L_1DEE2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            *(0x3B0A0BE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            L_1DEE2EC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEE378;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1DEE378;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            return x0;
            L_1DEE378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE6460 Offset: 0x1DE6460
        private IEnumerable<ModelFaction> ReadFactions(BinaryReader reader)
        {
            if ((*(0x3B0A0BF) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadFactions>d__99));
                goto L_1DE649C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadFactions>d__99));
            *(0x3B0A0BF) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadFactions>d__99));
            L_1DE649C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DE64EC;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadFactions>d__99.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1DE64EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE64F0 Offset: 0x1DE64F0
        private void ReadAllFactionAvatarProfileIds(BinaryReader reader)
        {
            local_8 = this;
            if ((*(0x3B0A0C0) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1DE654C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<byte>));
            *(0x3B0A0C0) = 1;
            L_1DE654C:
            if (reader == 0) goto L_1DE6694;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE6674;
            x21 = t1;
            x26 = 0;
            x27 = &slot(typeof(System.Collections.Generic.List<byte>));
            x28 = &slot(methodof(System.Collections.Generic.List<byte>..ctor()));
            L_1DE658C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (t1 == 1) goto L_1DE6668;
            x20 = (t3 & 0xff);
            x22 = t2;
            x23 = (t2 + 0x100);
            L_1DE65C0:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1DE6660;
            if (MEM64(x23) != 0) {
                x0 = MEM64(x23);
                x24 = t4;
                goto L_1DE6610;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1DE6694;
            System.Collections.Generic.List<byte>.ctor(x0);
            MEM64(x23) = x0;
            IL2CPP_WRITE_BARRIER(x23, x0);
            if (MEM64(x23) == 0) {
                x0 = MEM64(x23);
                goto L_1DE6694;
            }
            x0 = MEM64(x23);
            x24 = t4;
            L_1DE6610:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1DE6694;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = local_b0;
                goto L_1DE664C;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM8((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x24;
            goto L_1DE6660;
            L_1DE664C:
            System.Collections.Generic.List<byte>.AddWithResize(x0, x24);
            L_1DE6660:
            if (MEM64(x0 + 0x18) != MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x20 = (x20 - 1);
                goto L_1DE65C0;
            }
            L_1DE6668:
            if ((x26 + 1) != x21) {
                x26 = (x26 + 1);
                goto L_1DE658C;
            }
            L_1DE6674:
            return;
            L_1DE6694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE63D0 Offset: 0x1DE63D0
        private IEnumerable<ModelSector> ReadSectors(BinaryReader reader)
        {
            if ((*(0x3B0A0C1) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadSectors>d__101));
                goto L_1DE640C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadSectors>d__101));
            *(0x3B0A0C1) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadSectors>d__101));
            L_1DE640C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DE645C;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadSectors>d__101.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1DE645C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE6698 Offset: 0x1DE6698
        private IEnumerable<ModelSectorPatrolPath> ReadPatrolPaths(BinaryReader reader)
        {
            if ((*(0x3B0A0C2) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadPatrolPaths>d__102));
                goto L_1DE66D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadPatrolPaths>d__102));
            *(0x3B0A0C2) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadPatrolPaths>d__102));
            L_1DE66D4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DE6724;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadPatrolPaths>d__102.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1DE6724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE6728 Offset: 0x1DE6728
        private void ReadAllFactionRelations(BinaryReader reader)
        {
            if ((*(0x3B0A0C3) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE676C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relations" /* string literal */);
            *(0x3B0A0C3) = 1;
            L_1DE676C:
            if (reader == 0) goto L_1DE6820;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE680C;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading faction relations" /* string literal */);
            L_1DE67A0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionRelationData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1DE67F4;
            }
            MEM64(t4 + 0xC0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xC0), t3);
            goto L_1DE6804;
            L_1DE67F4:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1DE6804:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1DE67A0;
            }
            L_1DE680C:
            return;
            L_1DE6820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE6824 Offset: 0x1DE6824
        private void ReadAllFactionRecentDamageReceived(BinaryReader reader)
        {
            if ((*(0x3B0A0C4) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE6874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem));
            *(0x3B0A0C4) = 1;
            L_1DE6874:
            if (reader == 0) goto L_1DE69E0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_c = t1;
            if (t1 < 1) goto L_1DE69C0;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            x28 = 0;
            L_1DE68AC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1DE69B0;
            x22 = t2;
            x23 = t3;
            L_1DE68E0:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1DE69A8;
            if (t4 == 0) goto L_1DE69A8;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1DE69E0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem.ctor(x0);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            MEM32((x0 + 0x10) + 0x8) = f0;
            if (MEM64(x22 + 0xC8) == 0) goto L_1DE69E0;
            MEM32(MEM64(x22 + 0xC8) + 0x1C) = (MEM32(MEM64(x22 + 0xC8) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xC8) + 0x10) == 0) goto L_1DE69E0;
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x24 = MEM64(x22 + 0xC8);
                x25 = x0;
                x9 = MEM64(x21);
                goto L_1DE6990;
            }
            MEM32(MEM64(x22 + 0xC8) + 0x18) = (MEM64(MEM64(x22 + 0xC8) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20), x0);
            goto L_1DE69A8;
            L_1DE6990:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1DE69A8:
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DE68E0;
            }
            L_1DE69B0:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1DE68AC;
            }
            L_1DE69C0:
            return;
            L_1DE69E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEE728 Offset: 0x1DEE728
        private ModelFactionRelationData ReadFactionRelationData(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A0C5) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
                goto L_1DEE778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            *(0x3B0A0C5) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            L_1DEE778:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DEE858;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData.ctor(x0);
            if (reader == 0) goto L_1DEE858;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1DEE840;
            }
            x22 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            L_1DEE7BC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionRelationDataItem(this, reader, factionId);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DEE858;
            }
            if (MEM64(t2 + 0x10) == 0) goto L_1DEE838;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1DEE858;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1DEE858;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                x9 = MEM64(x24);
                goto L_1DEE828;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DEE838;
            L_1DEE828:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1DEE838:
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1DEE7BC;
            }
            L_1DEE840:
            return x22;
            L_1DEE858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEE85C Offset: 0x1DEE85C
        private ModelFactionRelationDataItem ReadFactionRelationDataItem(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A0C6) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = factionId;
                x21 = factionId;
                x22 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
                goto L_1DEE8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relation data for faction {0}" /* string literal */);
            *(0x3B0A0C6) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            L_1DEE8C4:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1DEE9EC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem.ctor(x0);
            if (reader == 0) goto L_1DEE9EC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                goto L_1DEE974;
            }
            local_c = factionId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading faction relation data for faction {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(t1, t3);
            x20 = x0;
            L_1DEE974:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x18) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x19) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x1C) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x20) = f0;
            return x20;
            L_1DEE9EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DE69E4 Offset: 0x1DE69E4
        private void ReadAllFactionOpinions(BinaryReader reader)
        {
            if ((*(0x3B0A0C7) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1DE6A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            IL2CPP_RUNTIME_CLASS_INIT("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading faction opinions" /* string literal */);
            *(0x3B0A0C7) = 1;
            L_1DE6A74:
            if (reader == 0) goto L_1DE6CC8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1DE6CA4;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x28 = &slot("loading faction opinions" /* string literal */);
            L_1DE6AB0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x238))(reader, MEM64(MEM64(reader) + 0x240), x2, x3, x4, x5, x6, x7);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t6 == 0) {
                x25 = t2;
                goto L_1DE6BEC;
            }
            if (t7 == t6) {
                x25 = t2;
                goto L_1DE6BF8;
            }
            if (MEM64(t6 + 0xD0) == 0) {
                f8 = f0;
                x22 = t3;
                x23 = t5;
                x24 = t7;
                x26 = (t6 + 0xD0);
                goto L_1DE6C38;
            }
            if (t7 == 0) {
                x22 = t3;
                goto L_1DE6C6C;
            }
            f8 = f0;
            x0 = t7;
            x23 = t5;
            x24 = t7;
            x26 = (t6 + 0xD0);
            L_1DE6B58:
            if (MEM64(x26) == 0) goto L_1DE6CC8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            if (x0 == 0) goto L_1DE6CC8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem.ctor(x0);
            MEM64(x0 + 0x10) = x24;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x24);
            MEM32((x0 + 0x10) + 0x8) = f8;
            MEM64((x0 + 0x10) + 0x10) = (float)(x23);
            if (MEM64(MEM64(x26) + 0x10) == 0) goto L_1DE6CC8;
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) == 0) goto L_1DE6CC8;
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x22 = MEM64(MEM64(x26) + 0x10);
                x25 = x0;
                x9 = local_b0;
                goto L_1DE6C88;
            }
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1DE6C7C;
            L_1DE6BEC:
            x0 = x25;
            x1 = MEM64(x28);
            goto L_1DE6C74;
            L_1DE6BF8:
            local_c = x25;
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1DE6C7C;
            L_1DE6C38:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            if (x0 == 0) goto L_1DE6CC8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData.ctor(x0);
            MEM64(x26) = x0;
            IL2CPP_WRITE_BARRIER(x26, x0);
            if (x24 != 0) goto L_1DE6B58;
            L_1DE6C6C:
            x0 = x22;
            x1 = MEM64(x28);
            L_1DE6C74:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1DE6C7C:
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DE6AB0;
            }
            goto L_1DE6CA4;
            L_1DE6C88:
            System.Collections.Generic.List<object>.AddWithResize(x22, x25);
            goto L_1DE6C7C;
            L_1DE6CA4:
            return;
            L_1DE6CC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEE9F0 Offset: 0x1DEE9F0
        private ModelSector ReadSector(BinaryReader reader)
        {
            if ((*(0x3B0A0C8) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
                goto L_1DEEA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            *(0x3B0A0C8) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            L_1DEEA24:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEEB74;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSector.ctor(x0);
            if (reader == 0) goto L_1DEEB74;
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
            L_1DEEB74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEEB78 Offset: 0x1DEEB78
        private ModelFaction ReadFaction(BinaryReader reader)
        {
            if ((*(0x3B0A0C9) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
                goto L_1DEEBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            *(0x3B0A0C9) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            L_1DEEBD0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEF000;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFaction.ctor(x0);
            if (reader == 0) goto L_1DEF000;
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
                goto L_1DEEEF8;
            }
            t31 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionCustomSettings(t30, reader);
            MEM64(x0 + 0xA0) = t31;
            IL2CPP_WRITE_BARRIER((x0 + 0xA0), t31);
            x21 = x0;
            L_1DEEEF8:
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t32 & 1) == 0) goto L_1DEEF28;
            t33 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionStats(this, reader);
            MEM64(x21 + 0xA8) = t33;
            IL2CPP_WRITE_BARRIER((x21 + 0xA8), t33);
            L_1DEEF28:
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t34 < 1) goto L_1DEEFE8;
            x22 = t34;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1DEEF58:
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t36 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, t35);
            if (MEM64(x21 + 0xB0) == 0) {
                x0 = t36;
                goto L_1DEF000;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x1C) = (MEM32(MEM64(x21 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0xB0) + 0x10) == 0) {
                x0 = t36;
                goto L_1DEF000;
            }
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x1 = t36;
                x10 = MEM64(x24);
                x8 = MEM64(x21 + 0xB0);
                goto L_1DEEFCC;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x18) = (MEM64(MEM64(x21 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20) = t36;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20), t36);
            goto L_1DEEFE0;
            L_1DEEFCC:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1DEEFE0:
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1DEEF58;
            }
            L_1DEEFE8:
            return x21;
            L_1DEF000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEF004 Offset: 0x1DEF004
        private ModelFactionCustomSettings ReadFactionCustomSettings(BinaryReader reader)
        {
            if ((*(0x3B0A0CA) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
                goto L_1DEF038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            *(0x3B0A0CA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            L_1DEF038:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEF288;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings.ctor(x0);
            if (reader == 0) goto L_1DEF288;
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
            L_1DEF288:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEF28C Offset: 0x1DEF28C
        private ModelFactionStats ReadFactionStats(BinaryReader reader)
        {
            if ((*(0x3B0A0CB) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
                goto L_1DEF2C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            *(0x3B0A0CB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            L_1DEF2C0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEF364;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats.ctor(x0);
            if (reader == 0) goto L_1DEF364;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionStatsUnitCounts(t1, reader);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadFactionStatsUnitCounts(x0, reader);
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t5;
            return x0;
            L_1DEF364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEF368 Offset: 0x1DEF368
        private Dictionary<ModelUnitClass, int> ReadFactionStatsUnitCounts(BinaryReader reader)
        {
            if ((*(0x3B0A0CC) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1DEF3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            *(0x3B0A0CC) = 1;
            L_1DEF3B0:
            if (reader == 0) goto L_1DEF464;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            if (x0 == 0) goto L_1DEF464;
            System.Collections.Generic.Dictionary<Int32Enum, int>.ctor(x0);
            if (t1 < 1) {
                x21 = x0;
                goto L_1DEF450;
            }
            x20 = t1;
            x21 = x0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            L_1DEF408:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            System.Collections.Generic.Dictionary<Int32Enum, int>.Add(x21, t2, t3);
            if (t1 != 1) {
                x20 = (x20 - 1);
                goto L_1DEF408;
            }
            L_1DEF450:
            return x21;
            L_1DEF464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEF468 Offset: 0x1DEF468
        private ModelSectorPatrolPath ReadPatrolPath(BinaryReader reader)
        {
            if ((*(0x3B0A0CD) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
                goto L_1DEF4C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            *(0x3B0A0CD) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            L_1DEF4C0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1DEF628;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath.ctor(x0);
            if (reader == 0) goto L_1DEF628;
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
                goto L_1DEF610;
            }
            x20 = x0;
            x21 = t4;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            L_1DEF560:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1DEF628;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode.ctor(x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = t5;
            if (MEM64(x20 + 0x28) == 0) {
                x0 = t5;
                goto L_1DEF628;
            }
            MEM32(MEM64(x20 + 0x28) + 0x1C) = (MEM32(MEM64(x20 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x28) + 0x10) == 0) {
                x0 = t5;
                goto L_1DEF628;
            }
            if (MEM64(MEM64(x20 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x22 = MEM64(x20 + 0x28);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1DEF5F0;
            }
            MEM32(MEM64(x20 + 0x28) + 0x18) = (MEM64(MEM64(x20 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20), x0);
            goto L_1DEF608;
            L_1DEF5F0:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            L_1DEF608:
            if (MEM64(MEM64(x20 + 0x28) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1DEF560;
            }
            L_1DEF610:
            return x20;
            L_1DEF628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEF62C Offset: 0x1DEF62C
        public ModelMission ReadMission(BinaryReader reader, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets)
        {
            if ((*(0x3B0A0CE) & 1) != 0) {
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
                goto L_1DEF6DC;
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
            *(0x3B0A0CE) = 1;
            x20 = 0x3b0a000;
            L_1DEF6DC:
            if (reader == 0) goto L_1DEFD64;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.CreateMissionFromMissionType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x20 = t2;
                goto L_1DEFD64;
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
                goto L_1DEF944;
            }
            x20 = t2;
            x26 = t18;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionStage>.Add()));
            L_1DEF8B4:
            t19 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadMissionStage(reader);
            if (MEM64(x20 + 0x60) == 0) {
                x0 = t19;
                goto L_1DEFD64;
            }
            MEM32(MEM64(x20 + 0x60) + 0x1C) = (MEM32(MEM64(x20 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x60) + 0x10) == 0) {
                x0 = t19;
                goto L_1DEFD64;
            }
            if (MEM64(MEM64(x20 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t19;
                x8 = MEM64(x20 + 0x60);
                goto L_1DEF910;
            }
            MEM32(MEM64(x20 + 0x60) + 0x18) = (MEM64(MEM64(x20 + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20) = t19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20), t19);
            if (t19 != 0) {
                x27 = t19;
                goto L_1DEF92C;
            }
            goto L_1DEFD64;
            L_1DEF910:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1DEFD64;
            L_1DEF92C:
            MEM64(x27 + 0x10) = x20;
            IL2CPP_WRITE_BARRIER((x27 + 0x10), x20);
            if (MEM64(MEM64(x20 + 0x60) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1DEF8B4;
            }
            L_1DEF944:
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t20 < 1) goto L_1DEFA0C;
            x26 = t20;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1DEF974:
            t21 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadMissionObjective(reader);
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t21;
                goto L_1DEFD64;
            }
            MEM32(MEM64(x20 + 0x58) + 0x1C) = (MEM32(MEM64(x20 + 0x58) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x58) + 0x10) == 0) {
                x0 = t21;
                goto L_1DEFD64;
            }
            if (MEM64(MEM64(x20 + 0x58) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t21;
                x8 = MEM64(x20 + 0x58);
                goto L_1DEF9D0;
            }
            MEM32(MEM64(x20 + 0x58) + 0x18) = (MEM64(MEM64(x20 + 0x58) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20) = t21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20), t21);
            if (t21 != 0) {
                x27 = t21;
                goto L_1DEF9EC;
            }
            goto L_1DEFD64;
            L_1DEF9D0:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1DEFD64;
            L_1DEF9EC:
            if (this.missionObjectivesById == 0) {
                x0 = this.missionObjectivesById;
                goto L_1DEFD64;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionObjectivesById, MEM32(x27 + 0x10), x27);
            if (MEM64(MEM64(x20 + 0x58) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1DEF974;
            }
            L_1DEFA0C:
            t22 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x178))(x20, MEM64(MEM64(x20) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t22 - 1) > 3) goto L_1DEFD44;
            goto (0x1defa40 + MEM8(0x2b41b12[(t22 - 1)])); // indirect jump / switch
            L_1DEFD44:
            return x20;
            L_1DEFD64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1DEFE28 Offset: 0x1DEFE28
        private static ModelMissionObjective ReadMissionObjective(BinaryReader reader)
        {
            if ((*(0x3B0A0CF) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
                goto L_1DEFE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            *(0x3B0A0CF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            L_1DEFE5C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEFF78;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective.ctor(x0);
            if (reader == 0) goto L_1DEFF78;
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
            L_1DEFF78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEFD70 Offset: 0x1DEFD70
        private static ModelMissionStage ReadMissionStage(BinaryReader reader)
        {
            if ((*(0x3B0A0D0) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
                goto L_1DEFDA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            *(0x3B0A0D0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            L_1DEFDA4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DEFE24;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage.ctor(x0);
            if (reader == 0) goto L_1DEFE24;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x28) = (t3 & 1);
            return x0;
            L_1DEFE24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DEFF7C Offset: 0x1DEFF7C
        private static JobType GetJobTypeFromJobDataId(JobDataIds jobDataId)
        {
            if (jobDataId > 0x64) {
                x0 = jobDataId;
                goto L_1DEFF98;
            }
            if (jobDataId == 0) goto L_1DEFFB0;
            if (jobDataId != 0x64) goto L_1DEFFC0;
            return 1;
            L_1DEFF98:
            if (x0 == 0x96) goto L_1DEFFB8;
            if (x0 != 0xc8) goto L_1DEFFC0;
            return 3;
            L_1DEFFB0:
            return 2;
            L_1DEFFB8:
            return 4;
            L_1DEFFC0:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.GetJobTypeFromJobDataId()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1DEC9FC Offset: 0x1DEC9FC
        public static ModelFleetOrderCollection ReadOrders(BinaryReader reader, int fleetId, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths, Dictionary<int, ModelPerson> people, Dictionary<int, ModelPassengerGroup> passengerGroups)
        {
            local_34 = fleetId;
            if ((*(0x3B0A0D1) & 1) != 0) {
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
                goto L_1DECA9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} contains an invalid order index {1}" /* string literal */);
            *(0x3B0A0D1) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            L_1DECA9C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1DECD50;
            local_20 = factions;
            Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection.ctor(x0);
            if (reader == 0) goto L_1DECD50;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
                x27 = x0;
                goto L_1DECB64;
            }
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            x27 = x0;
            x28 = t1;
            L_1DECAE4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x27 + 0x10) == 0) {
                x0 = t2;
                goto L_1DECD50;
            }
            MEM32(MEM64(x27 + 0x10) + 0x1C) = (MEM32(MEM64(x27 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x27 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1DECD50;
            }
            if (MEM64(MEM64(x27 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x24);
                x8 = MEM64(x27 + 0x10);
                goto L_1DECB48;
            }
            MEM32(MEM64(x27 + 0x10) + 0x18) = (MEM64(MEM64(x27 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1DECB5C;
            L_1DECB48:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1DECB5C:
            if (MEM64(MEM64(x27 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x28 = (x28 - 1);
                goto L_1DECAE4;
            }
            L_1DECB64:
            local_28 = people;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x8 = MEM64(reader);
                goto L_1DECC98;
            }
            x25 = &slot(typeof(int));
            x28 = t3;
            x8 = MEM64(reader);
            L_1DECB94:
            t4 = INDIRECT_CALL(MEM64(x8 + 0x228))(reader, MEM64(x8 + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t4 >> 31) & 1) != 0) {
                x23 = t4;
                goto L_1DECC20;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                goto L_1DECD50;
            }
            if (t4 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x23 = t4;
                goto L_1DECC20;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t4);
            if (x29 == 0) {
                x0 = t5;
                goto L_1DECD50;
            }
            local_b1c = (local_b1c + 1);
            if (local_b10 == 0) {
                x0 = t5;
                goto L_1DECD50;
            }
            if (local_b18 >= MEM32(local_b10 + 0x18)) {
                x1 = t5;
                x9 = MEM64(x24);
                goto L_1DECC80;
            }
            local_b18 = (local_b18 + 1);
            MEM64((local_b10 + local_b18) + 0x20) = t5;
            IL2CPP_WRITE_BARRIER(((local_b10 + local_b18) + 0x20), t5);
            goto L_1DECC70;
            L_1DECC20:
            local_3c = fleetId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            local_38 = x23;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t6 = System.String.Format("Fleet {0} contains an invalid order index {1}" /* string literal */, x29, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t6);
            L_1DECC70:
            if (local_b18 != MEM32(local_b10 + 0x18)) {
                x28 = (x28 - 1);
                x8 = MEM64(reader);
                goto L_1DECB94;
            }
            x8 = MEM64(reader);
            goto L_1DECC98;
            L_1DECC80:
            System.Collections.Generic.List<object>.AddWithResize(x29, x1);
            goto L_1DECC70;
            L_1DECC98:
            t7 = INDIRECT_CALL(MEM64(x8 + 0x1C8))(reader, MEM64(x8 + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_1DECD2C;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t8 >> 31) & 1) != 0) {
                x28 = t8;
                goto L_1DECD54;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                x28 = t8;
                goto L_1DECD50;
            }
            if (t8 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x28 = t8;
                goto L_1DECD54;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t8);
            local_0 = x24;
            local_8 = x23;
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadActiveOrder(reader, t9, fleetId, factions, sectors, units, fleets, patrolPaths);
            MEM64(x27 + 0x20) = t10;
            IL2CPP_WRITE_BARRIER((x27 + 0x20), t10);
            L_1DECD2C:
            return x27;
            L_1DECD50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DECD54:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadOrders()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1DF1118 Offset: 0x1DF1118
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
                goto L_1DF11D0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(fleetOrder) + 0x178))(fleetOrder, MEM64(MEM64(fleetOrder) + 0x180), fleetId, factions, sectors, units, fleets, patrolPaths);
            local_8 = x27;
            local_10 = 0;
            local_0 = x28;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.ActiveFleetOrderReader.ReadActiveFleetOrder(reader, t1, fleetId, factions, sectors, units, fleets, patrolPaths);
            if (t2 == 0) {
                x0 = t2;
                goto L_1DF11D0;
            }
            MEM64(t2 + 0x20) = fleetOrder;
            IL2CPP_WRITE_BARRIER((t2 + 0x20), fleetOrder);
            return t2;
            L_1DF11D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DF0040 Offset: 0x1DF0040
        public static ModelFleetOrder ReadOrder(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B0A0D2) & 1) != 0) {
                x0 = reader;
                x1 = factions;
                x19 = 0x3b0a000;
                x2 = sectors;
                x20 = reader;
                x3 = units;
                x4 = fleets;
                x5 = patrolPaths;
                goto L_1DF0224;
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
            *(0x3B0A0D2) = 1;
            x19 = 0x3b0a000;
            L_1DF0224:
            if (reader == 0) goto L_1DF107C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.CreateFleetOrderFromType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1DF107C;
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
                goto L_1DF1080;
            }
            goto (0x1df0370 + MEM16(0x2b41b16[(t12 - 1)])); // indirect jump / switch
            L_1DF107C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1DF1080:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadOrder()));
            il2cpp_helper_0xB0EA70(x0);
            il2cpp_helper_0xB0EE7C(t14);
        }

        // RVA: 0x1DF11D4 Offset: 0x1DF11D4
        public static ModelFleetSpawner ReadFleetSpawner(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelPerson> people, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B0A0D3) & 1) != 0) {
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
                goto L_1DF124C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            *(0x3B0A0D3) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            L_1DF124C:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1DF1714;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner.ctor(x0);
            if (reader == 0) goto L_1DF1714;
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
                goto L_1DF1588;
            }
            x24 = x0;
            x25 = t22;
            x27 = &slot(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            L_1DF1510:
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xA8) == 0) {
                x0 = t23;
                goto L_1DF1714;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x1C) = (MEM32(MEM64(x24 + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xA8) + 0x10) == 0) {
                x0 = t23;
                goto L_1DF1714;
            }
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x1 = t23;
                x26 = MEM64(x24 + 0xA8);
                x9 = MEM64(x27);
                goto L_1DF156C;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x18) = (MEM64(MEM64(x24 + 0xA8) + 0x18) + 1);
            MEM32((MEM64(MEM64(x24 + 0xA8) + 0x10) + MEM64(MEM64(x24 + 0xA8) + 0x18)) + 0x20) = t23;
            goto L_1DF1580;
            L_1DF156C:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x26, x1);
            L_1DF1580:
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1DF1510;
            }
            L_1DF1588:
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t24 < 1) goto L_1DF162C;
            x25 = t24;
            x27 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            L_1DF15B0:
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xB0) == 0) {
                x0 = t25;
                goto L_1DF1714;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x1C) = (MEM32(MEM64(x24 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xB0) + 0x10) == 0) {
                x0 = t25;
                goto L_1DF1714;
            }
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x1 = t25;
                x26 = MEM64(x24 + 0xB0);
                x9 = MEM64(x27);
                goto L_1DF1610;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x18) = (MEM64(MEM64(x24 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20) = t25;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20), t25);
            goto L_1DF1624;
            L_1DF1610:
            System.Collections.Generic.List<object>.AddWithResize(x26, x1);
            L_1DF1624:
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1DF15B0;
            }
            L_1DF162C:
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x24 + 0xB8) = t26;
            IL2CPP_WRITE_BARRIER((x24 + 0xB8), t26);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t27 < 1) goto L_1DF16F8;
            x25 = t27;
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            L_1DF1678:
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x24 + 0xC0) == 0) {
                x0 = t28;
                goto L_1DF1714;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x1C) = (MEM32(MEM64(x24 + 0xC0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xC0) + 0x10) == 0) {
                x0 = t28;
                goto L_1DF1714;
            }
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x1 = t28;
                x10 = MEM64(x26);
                x8 = MEM64(x24 + 0xC0);
                goto L_1DF16DC;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x18) = (MEM64(MEM64(x24 + 0xC0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20) = t28;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20), t28);
            goto L_1DF16F0;
            L_1DF16DC:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1DF16F0:
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1DF1678;
            }
            L_1DF16F8:
            return x24;
            L_1DF1714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1DF1718 Offset: 0x1DF1718
        public void .ctor()
        {
            if ((*(0x3B0A0D4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019));
                goto L_1DF183C;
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
            *(0x3B0A0D4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019));
            L_1DF183C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1DF1AD0;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader2019.ctor(x0);
            this.headerReader = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelUnit>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.unitsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSector>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x40);
            this.sectorsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFaction>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.factionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.patrolPathsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPerson>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.peopleById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.passengerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFleet>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.fleetsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMission>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.missionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x14);
            this.missionObjectivesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>));
            if (x0 == 0) goto L_1DF1AD0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.triggerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1DF1AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2003.<ReadMoons>d__36.ctor(x0, x1); // tail call
            return;
        }
    }
}
