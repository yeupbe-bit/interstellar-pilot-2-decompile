// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
// TypeDefIndex: 7879
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers
{
    public class SaveGameReader2051 : ISaveGameReader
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

        // ---- Methods ----

        // RVA: 0x1E3E50C Offset: 0x1E3E50C
        public static ISavedGame ReadFromPath(string path)
        {
            if ((*(0x3B0A323) & 1) != 0) {
                x19 = path;
                x20 = &slot(typeof(System.IO.BinaryReader));
                goto L_1E3E55C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            *(0x3B0A323) = 1;
            x20 = &slot(typeof(System.IO.BinaryReader));
            L_1E3E55C:
            t1 = System.IO.File.OpenRead(path);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) {
                x20 = t1;
                goto L_1E3E640;
            }
            System.IO.BinaryReader.ctor(x0, t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader));
            if (x0 == 0) {
                x19 = x0;
                x20 = x0;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1E3E644;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.ctor(x0);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader.Read(x0, x0);
            x0 = t2;
            x19 = x0;
            x20 = 0;
            x21 = t2;
            x22 = &slot(typeof(System.IDisposable));
            L_1E3E5D0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E3E600;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E3E5E8:
            if (MEM64(x10 - 0x8) == x1) goto L_1E3E610;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E3E5E8;
            }
            L_1E3E600:
            il2cpp_helper_0xB00148(x19);
            goto L_1E3E61C;
            L_1E3E610:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E3E61C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1E3E648;
            return x21;
            L_1E3E640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E3E644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E3E648:
            il2cpp_helper_0xAF5570(x20);
            L_1E3E654:
            if (x1 != 1) {
                x21 = x0;
                goto L_1E3E678;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            x0 = t5;
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1E3E5D0;
            L_1E3E678:
            x20 = 0;
            L_1E3E67C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E3E6AC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1E3E694:
            if (MEM64(x10 - 0x8) == x1) goto L_1E3E6BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E3E694;
            }
            L_1E3E6AC:
            il2cpp_helper_0xB00148(x19);
            goto L_1E3E6C8;
            L_1E3E6BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E3E6C8:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1E3E6E0;
            _Unwind_Resume(x21);
            L_1E3E6E0:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            goto L_1E3E67C;
        }

        // RVA: 0x1E3E6F4 Offset: 0x1E3E6F4
        public ISavedGame Read(BinaryReader reader)
        {
            if ((*(0x3B0A324) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
                goto L_1E3EC38;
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
            *(0x3B0A324) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            L_1E3EC38:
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
            if (x0 == 0) goto L_1E40104;
            Pixelfactor.IP.SavedGames.V2.Model.SavedGame.ctor(x0);
            if (this.headerReader == 0) {
                x0 = this.headerReader;
                x23 = x0;
                goto L_1E40104;
            }
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader.Read(this.headerReader, reader);
            if (t1 == 0) {
                x23 = x0;
                x8 = t1;
                goto L_1E3ECD0;
            }
            if (MEM8(MEM64(t1) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1E40108;
            }
            if (MEM64((MEM64(MEM64(t1) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader);
                x23 = x0;
                x8 = t1;
                goto L_1E40108;
            }
            x23 = x0;
            x8 = t1;
            L_1E3ECD0:
            MEM64(x23 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x10), x8);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded header" /* string literal */, reader);
            if (reader == 0) goto L_1E40104;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x23 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x23 + 0x18), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadSectors(this, reader);
            if (MEM64((x23 + 0x18) + 0x10) == 0) {
                x0 = t4;
                goto L_1E40104;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64((x23 + 0x18) + 0x10), t4);
            local_10 = x23;
            if (MEM64(x23 + 0x28) == 0) {
                x0 = MEM64(x23 + 0x28);
                goto L_1E40104;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x28));
            MEM64((sp + 0xb0) + 0x20) = local_18;
            local_e0 = local_28;
            x0 = t5;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>.Add()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelSector>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleet>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnit>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFaction>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>.Add()));
            L_1E3EDDC:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xd0));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1E3EE0C;
            }
            if (local_28 == 0) {
                x0 = t6;
                x2 = local_28;
                goto L_1E400CC;
            }
            if (this.sectorsById == 0) {
                x0 = this.sectorsById;
                x2 = local_28;
                goto L_1E400D0;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.sectorsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E3EDDC;
            L_1E3EE0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded sectors" /* string literal */, reader);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactions(this, reader);
            if (MEM64(x24 + 0x30) == 0) {
                x0 = t8;
                goto L_1E40104;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x30), t8);
            if (MEM64(x24 + 0x30) == 0) {
                x0 = MEM64(x24 + 0x30);
                goto L_1E40104;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x30));
            MEM64((sp + 0xb0)) = local_18;
            local_c0 = local_28;
            x0 = t9;
            L_1E3EEA8:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1E3EED8;
            }
            if (local_28 == 0) {
                x0 = t10;
                x2 = local_28;
                goto L_1E400D4;
            }
            if (this.factionsById == 0) {
                x0 = this.factionsById;
                x2 = local_28;
                goto L_1E400D8;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.factionsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E3EEA8;
            L_1E3EED8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xb0));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded factions" /* string literal */, reader);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllFactionAvatarProfileIds(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded faction avatar profile Ids" /* string literal */, reader);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t13 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPatrolPaths(this, reader);
            if (MEM64(x24 + 0x38) == 0) {
                x0 = t13;
                goto L_1E40104;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x38), t13);
            if (MEM64(x24 + 0x38) == 0) {
                x0 = MEM64(x24 + 0x38);
                goto L_1E40104;
            }
            t14 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x38));
            local_90 = local_18;
            local_a0 = local_28;
            x0 = t14;
            L_1E3EFA0:
            t15 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x90));
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1E3EFD0;
            }
            if (local_28 == 0) {
                x0 = t15;
                x2 = local_28;
                goto L_1E400DC;
            }
            if (this.patrolPathsById == 0) {
                x0 = this.patrolPathsById;
                x2 = local_28;
                goto L_1E400E0;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.patrolPathsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E3EFA0;
            L_1E3EFD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x90));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded patrol paths" /* string literal */, reader);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllFactionRelations(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded faction relations" /* string literal */, reader);
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllFactionRecentDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded faction recent damage" /* string literal */, reader);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllFactionOpinions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded faction opinions" /* string literal */, reader);
            t19 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnits(this, reader, x24);
            if (MEM64(x24 + 0x40) == 0) {
                x0 = MEM64(x24 + 0x40);
                goto L_1E40104;
            }
            t20 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x40));
            local_70 = local_18;
            local_80 = local_28;
            x0 = t20;
            L_1E3F0E4:
            t21 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x70));
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_1E3F114;
            }
            if (local_28 == 0) {
                x0 = t21;
                x2 = local_28;
                goto L_1E400E4;
            }
            if (this.unitsById == 0) {
                x0 = this.unitsById;
                x2 = local_28;
                goto L_1E400E8;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.unitsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E3F0E4;
            L_1E3F114:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x70));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded units" /* string literal */, reader);
            t22 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitRadii(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded unit radii" /* string literal */, reader);
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadNamedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded named units" /* string literal */, reader);
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllComponentUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded all unit components" /* string literal */, reader);
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitsUnderConstruction(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitTotalDamageReceived(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded units under construction" /* string literal */, reader);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadModdedComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded modded components" /* string literal */, reader);
            t28 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitCapacitorCharges(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded unit capacitor charges" /* string literal */, reader);
            t29 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadCloakedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded unit cloak states" /* string literal */, reader);
            t30 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPoweredDownComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded powered down units" /* string literal */, reader);
            t31 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitEngineThrottles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded engine throttle data" /* string literal */, reader);
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadComponentUnitCargo(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded cargo" /* string literal */, reader);
            t33 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllShieldHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded damaged shields" /* string literal */, reader);
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllUnitComponentHealthData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded damaged components" /* string literal */, reader);
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadActiveUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded active units" /* string literal */, reader);
            t36 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllUnitHealthDatas(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded destructable units" /* string literal */, reader);
            t37 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllFactionIntel(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded faction intel" /* string literal */, reader);
            t38 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPassengerGroups(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded passenger groups" /* string literal */, reader);
            t39 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadWormholes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded wormholes" /* string literal */, reader);
            t40 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadHangars(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded hangers" /* string literal */, reader);
            t41 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t42 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFleets(this, reader);
            if (MEM64(x24 + 0x48) == 0) {
                x0 = t42;
                goto L_1E40104;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x48), t42);
            if (MEM64(x24 + 0x48) == 0) {
                x0 = MEM64(x24 + 0x48);
                goto L_1E40104;
            }
            t43 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x48));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t43;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>.Add()));
            L_1E3F588:
            t44 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t44 & 1) == 0) {
                x0 = t44;
                goto L_1E3F5B8;
            }
            if (local_28 == 0) {
                x0 = t44;
                x2 = local_28;
                goto L_1E400EC;
            }
            if (this.fleetsById == 0) {
                x0 = this.fleetsById;
                x2 = local_28;
                goto L_1E400F0;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.fleetsById, MEM32(local_28 + 0x10), local_28);
            goto L_1E3F588;
            L_1E3F5B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded fleets" /* string literal */, reader);
            t45 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadNamedFleets(this, reader);
            t46 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t47 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPeople(this, reader, (sp + 0xe8));
            if (MEM64(x24 + 0x20) == 0) {
                x0 = t47;
                goto L_1E40104;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x20), t47);
            if (t47 == 0) goto L_1E40104;
            if (MEM16(MEM64(t47) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
                x22 = t47;
                goto L_1E3F684;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelPerson>);
            x10 = (MEM64(MEM64(t47) + 0xB0) + 8);
            x22 = t47;
            x8 = MEM64(t47);
            x9 = MEM16(MEM64(t47) + 0x12A);
            L_1E3F66C:
            if (MEM64(x10 - 0x8) == x1) goto L_1E3F694;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E3F66C;
            }
            L_1E3F684:
            il2cpp_helper_0xB00148(x22);
            goto L_1E3F6A0;
            L_1E3F694:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E3F6A0:
            t48 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t48 == 0) {
                x0 = t48;
                x23 = t48;
                goto L_1E40110;
            }
            x0 = t48;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelPerson>));
            x23 = t48;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>.Add()));
            L_1E3F6CC:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1E3F6FC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E3F6E4:
            if (MEM64(x10 - 0x8) == x1) goto L_1E3F70C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E3F6E4;
            }
            L_1E3F6FC:
            il2cpp_helper_0xB00148(x23);
            goto L_1E3F718;
            L_1E3F70C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E3F718:
            t49 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t49 & 1) == 0) {
                x0 = t49;
                goto L_1E3F7A0;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E3F758;
            }
            x0 = t49;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E3F740:
            if (MEM64(x10 - 0x8) == x1) goto L_1E3F768;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E3F740;
            }
            L_1E3F758:
            il2cpp_helper_0xB00148(x23);
            goto L_1E3F774;
            L_1E3F768:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E3F774:
            t50 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t50 == 0) {
                x0 = t50;
                x2 = t50;
                goto L_1E400F4;
            }
            if (this.peopleById == 0) {
                x0 = this.peopleById;
                x2 = t50;
                goto L_1E400F8;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.peopleById, MEM32(t50 + 0x20), t50);
            goto L_1E3F6CC;
            L_1E3F7A0:
            if (x23 == 0) {
                x21 = 0x13;
                x24 = 0;
                goto L_1E3F80C;
            }
            x21 = 0x13;
            x24 = 0;
            L_1E3F7AC:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1E3F7E4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E3F7CC:
            if (MEM64(x10 - 0x8) == x1) goto L_1E3F7F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E3F7CC;
            }
            L_1E3F7E4:
            il2cpp_helper_0xB00148(x23);
            goto L_1E3F800;
            L_1E3F7F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E3F800:
            t51 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t51;
            L_1E3F80C:
            if (x24 != 0) goto L_1E403B8;
            if (x21 == 0x13) {
                x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
                goto L_1E3F828;
            }
            if (x21 != 0) goto L_1E400A8;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelMission>.Add()));
            L_1E3F828:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded people" /* string literal */, reader);
            t52 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFleetOrders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded fleet orders" /* string literal */, reader);
            t53 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadNpcPilots(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded NPC pilots" /* string literal */, reader);
            t54 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionLeaders(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded faction leaders" /* string literal */, reader);
            t55 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadJobs(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded jobs" /* string literal */, reader);
            t56 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllFactionAIsAndBountyBoards(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded faction AIs / bounty boards" /* string literal */, reader);
            t57 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionAIExcludedUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded faction excluded unit data" /* string literal */, reader);
            t58 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionMercenaryData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded mercenary data" /* string literal */, reader);
            t59 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t60 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFleetSpawners(this, reader);
            if (MEM64(x24 + 0x50) == 0) {
                x0 = t60;
                goto L_1E40104;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x50), t60);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded NPC fleet spawners" /* string literal */, reader);
            t61 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t62 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadMissions(this, reader);
            if (MEM64(x24 + 0x60) == 0) {
                x0 = t62;
                goto L_1E40104;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x24 + 0x60), t62);
            if (MEM64(x24 + 0x60) == 0) {
                x0 = MEM64(x24 + 0x60);
                goto L_1E40104;
            }
            t63 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x60));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t63;
            x21 = &slot("Loaded jobs" /* string literal */);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMission>.MoveNext()));
            L_1E3FA70:
            t64 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t64 & 1) == 0) {
                x0 = t64;
                goto L_1E3FAA0;
            }
            if (local_28 == 0) {
                x0 = t64;
                x2 = local_28;
                goto L_1E400FC;
            }
            if (this.missionsById == 0) {
                x0 = this.missionsById;
                x2 = local_28;
                goto L_1E40100;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionsById, MEM32(local_28 + 0x14), local_28);
            goto L_1E3FA70;
            L_1E3FAA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, MEM64(x21), reader);
            t65 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t66 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t66 & 1) == 0) goto L_1E3FB30;
            t67 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadGamePlayer(this, reader);
            MEM64(x24 + 0x58) = t67;
            IL2CPP_WRITE_BARRIER((x24 + 0x58), t67);
            if (MEM64((x24 + 0x58)) == 0) {
                x0 = MEM64((x24 + 0x58));
                goto L_1E40104;
            }
            MEM64(MEM64((x24 + 0x58)) + 0x38) = 0;
            IL2CPP_WRITE_BARRIER((MEM64((x24 + 0x58)) + 0x38), 0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded player data" /* string literal */, reader);
            L_1E3FB30:
            t68 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t69 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x24 + 0x68) = t69;
            IL2CPP_WRITE_BARRIER((x24 + 0x68), t69);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded hud data" /* string literal */, reader);
            t70 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAllFactionTransactions(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded all faction transactions" /* string literal */, reader);
            t71 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t72 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadScenarioData(this, reader);
            MEM64(x24 + 0x70) = t72;
            IL2CPP_WRITE_BARRIER((x24 + 0x70), t72);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded world" /* string literal */, reader);
            t73 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t74 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadMoons(this, reader);
            if (MEM64((x24 + 0x70) + 0x8) == 0) {
                x0 = t74;
                goto L_1E40104;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64((x24 + 0x70) + 0x8), t74);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded moons" /* string literal */, reader);
            t75 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t76 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadSeedOptions(t75, reader);
            MEM64(x24 + 0x80) = t76;
            IL2CPP_WRITE_BARRIER((x24 + 0x80), t76);
            t77 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAutoTurretModuleData(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded auto-turret module data" /* string literal */, reader);
            t78 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAutoFireComponents(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded auto-fire component data" /* string literal */, reader);
            t79 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitCaptureCooldownTimes(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded unit capture cooldown times" /* string literal */, reader);
            t80 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerFleetSettings(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded player fleet settings" /* string literal */, reader);
            t81 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadCustomSectorAppearances(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded custom sector appearances" /* string literal */, reader);
            t82 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitMass(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded unit mass" /* string literal */, reader);
            t83 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitCargoCapacity(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded unit cargo capacity" /* string literal */, reader);
            t84 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitScanRange(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded unit scan range" /* string literal */, reader);
            t85 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadInvulnerableUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded invulnerable units" /* string literal */, reader);
            t86 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadNoDestructionUnits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded no destruction units" /* string literal */, reader);
            t87 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFleetOrderAvailableCredits(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded fleet order available credits" /* string literal */, reader);
            t88 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPersonCustomTitles(this, reader);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded person custom titles" /* string literal */, reader);
            t89 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadTriggerGroups(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded trigger groups" /* string literal */, reader);
            t90 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadDitchedUnits(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded ditched units" /* string literal */, reader);
            t91 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t92 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadEngineData(t91, reader);
            MEM64(x24 + 0x90) = t92;
            IL2CPP_WRITE_BARRIER((x24 + 0x90), t92);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded engine data" /* string literal */, reader);
            t93 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerUnitFleetSettings(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded player unit fleet settings" /* string literal */, reader);
            t94 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerDefaultFleetSettings(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded player default fleet settings" /* string literal */, reader);
            t95 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitTractorerInfo(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded unit tractorer info" /* string literal */, reader);
            t96 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadCustomUnitClasses(this, reader, x2);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded custom unit class names" /* string literal */, reader);
            t97 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadClaims(this, reader, x24);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.PrintStatus(x0, "Loaded claims" /* string literal */, reader);
            L_1E400A8:
            return x24;
            L_1E400CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E400FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E40100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E40104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E40108:
            il2cpp_helper_0xB0EE7C(x8);
            L_1E40110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E403F0;
            L_1E403B8:
            il2cpp_helper_0xAF5570(x24);
            x24 = 0;
            goto L_1E403CC;
            L_1E403CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xd0));
            if (x24 == 0) goto L_1E40484;
            il2cpp_helper_0xAF5570(x24);
            L_1E403F0:
            if (x1 != 1) {
                x22 = x0;
                goto L_1E40418;
            }
            t98 = __cxa_begin_catch(x0);
            t99 = __cxa_end_catch(t98);
            if (x23 != 0) {
                x0 = t99;
                x21 = 0;
                x22 = x0;
                x24 = MEM64(t98);
                goto L_1E3F7AC;
            }
            x0 = t99;
            x21 = 0;
            x22 = x0;
            x24 = MEM64(t98);
            goto L_1E3F80C;
            L_1E40418:
            if (x23 == 0) {
                x24 = 0;
                goto L_1E40480;
            }
            x24 = 0;
            L_1E40420:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1E40458;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1E40440:
            if (MEM64(x10 - 0x8) == x1) goto L_1E40468;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E40440;
            }
            L_1E40458:
            il2cpp_helper_0xB00148(x23);
            goto L_1E40474;
            L_1E40468:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E40474:
            t100 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E40480:
            if (x24 != 0) goto L_1E4048C;
            L_1E40484:
            _Unwind_Resume(x22);
            L_1E4048C:
            il2cpp_helper_0xAF5570(x24);
            if (x23 != 0) {
                x22 = x0;
                goto L_1E40420;
            }
            x22 = x0;
            goto L_1E40480;
        }

        // RVA: 0x1E4579C Offset: 0x1E4579C
        private void ReadClaims(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A325) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                x24 = savedGame;
                goto L_1E4580C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaim>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaimFaction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaimFaction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaim));
            *(0x3B0A325) = 1;
            L_1E4580C:
            if (reader == 0) goto L_1E45A38;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_c = t1;
            if (t1 < 1) goto L_1E45A14;
            local_0 = savedGame;
            x19 = &slot(methodof(System.Collections.Generic.List<ModelClaimFaction>.Add()));
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaimFaction));
            L_1E45848:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaim));
            if (x0 == 0) goto L_1E45A38;
            Pixelfactor.IP.SavedGames.V2.Model.ModelClaim.ctor(x0);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (t3 < 1) {
                x23 = x0;
                goto L_1E45990;
            }
            x23 = x0;
            x24 = t3;
            L_1E458B0:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E45A38;
            Pixelfactor.IP.SavedGames.V2.Model.ModelClaimFaction.ctor(x0);
            MEM64(x0 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t4);
            MEM64((x0 + 0x18) - 0x8) = f0;
            MEM64((x0 + 0x18)) = f0;
            if (MEM64(x23 + 0x10) == 0) goto L_1E45A38;
            MEM32(MEM64(x23 + 0x10) + 0x1C) = (MEM32(MEM64(x23 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x23 + 0x10) + 0x10) == 0) goto L_1E45A38;
            if (MEM64(MEM64(x23 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x23 + 0x10) + 0x10) + 0x18)) {
                x25 = MEM64(x23 + 0x10);
                x26 = x0;
                x9 = MEM64(x19);
                goto L_1E45970;
            }
            MEM32(MEM64(x23 + 0x10) + 0x18) = (MEM64(MEM64(x23 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x23 + 0x10) + 0x10) + MEM64(MEM64(x23 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x23 + 0x10) + 0x10) + MEM64(MEM64(x23 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E45988;
            L_1E45970:
            System.Collections.Generic.List<object>.AddWithResize(x25, x26);
            L_1E45988:
            if (MEM64(MEM64(x23 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x23 + 0x10) + 0x10) + 0x18)) {
                x24 = (x24 - 1);
                goto L_1E458B0;
            }
            L_1E45990:
            if ((x24 - 1) == 0) goto L_1E45A38;
            if (MEM64((x24 - 1) + 0xB8) == 0) {
                x0 = MEM64((x24 - 1) + 0xB8);
                goto L_1E45A38;
            }
            MEM32(MEM64((x24 - 1) + 0xB8) + 0x1C) = (MEM32(MEM64((x24 - 1) + 0xB8) + 0x1C) + 1);
            if (MEM64(MEM64((x24 - 1) + 0xB8) + 0x10) == 0) {
                x0 = MEM64((x24 - 1) + 0xB8);
                goto L_1E45A38;
            }
            if (MEM64(MEM64((x24 - 1) + 0xB8) + 0x18) >= MEM32(MEM64(MEM64((x24 - 1) + 0xB8) + 0x10) + 0x18)) {
                x0 = MEM64((x24 - 1) + 0xB8);
                x9 = methodof(System.Collections.Generic.List<ModelClaim>.Add());
                goto L_1E459F0;
            }
            MEM32(MEM64((x24 - 1) + 0xB8) + 0x18) = (MEM64(MEM64((x24 - 1) + 0xB8) + 0x18) + 1);
            MEM64((MEM64(MEM64((x24 - 1) + 0xB8) + 0x10) + MEM64(MEM64((x24 - 1) + 0xB8) + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64((x24 - 1) + 0xB8) + 0x10) + MEM64(MEM64((x24 - 1) + 0xB8) + 0x18)) + 0x20), x23);
            goto L_1E45A04;
            L_1E459F0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1E45A04:
            if (x29 != t1) goto L_1E45848;
            L_1E45A14:
            return;
            L_1E45A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4570C Offset: 0x1E4570C
        private void ReadCustomUnitClasses(BinaryReader reader, SavedGame savedGame)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                goto L_1E45798;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), savedGame, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E45788;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E45744:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E45780;
            MEM64(t2 + 0xC8) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0xC8), t3);
            L_1E45780:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E45744;
            }
            L_1E45788:
            return;
            L_1E45798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E45588 Offset: 0x1E45588
        private void ReadUnitTractorerInfo(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A326) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E455D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTractorerDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem));
            *(0x3B0A326) = 1;
            L_1E455D8:
            if (reader == 0) goto L_1E45708;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E456EC;
            x22 = t1;
            x27 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelTractorerDataItem>.Add()));
            L_1E4560C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == t3) goto L_1E456E4;
            if (t2 == 0) goto L_1E456E4;
            if (t3 == 0) goto L_1E456E4;
            if (savedGame == 0) {
                x0 = t3;
                goto L_1E45708;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1E45708;
            Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem.ctor(x0);
            MEM64(x0 + 0x10) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t3);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (MEM64(savedGame + 0xB0) == 0) goto L_1E45708;
            MEM32(MEM64(savedGame + 0xB0) + 0x1C) = (MEM32(MEM64(savedGame + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0xB0) + 0x10) == 0) goto L_1E45708;
            if (MEM64(MEM64(savedGame + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0xB0) + 0x10) + 0x18)) {
                x23 = MEM64(savedGame + 0xB0);
                x24 = x0;
                x9 = MEM64(x28);
                goto L_1E456CC;
            }
            MEM32(MEM64(savedGame + 0xB0) + 0x18) = (MEM64(MEM64(savedGame + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0xB0) + 0x10) + MEM64(MEM64(savedGame + 0xB0) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0xB0) + 0x10) + MEM64(MEM64(savedGame + 0xB0) + 0x18)) + 0x20), x0);
            goto L_1E456E4;
            L_1E456CC:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1E456E4:
            if (MEM64(MEM64(savedGame + 0xB0) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0xB0) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E4560C;
            }
            L_1E456EC:
            return;
            L_1E45708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E45524 Offset: 0x1E45524
        private void ReadPlayerDefaultFleetSettings(BinaryReader reader, SavedGame savedGame)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = savedGame;
                goto L_1E45584;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), savedGame, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E45578;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerFleetSettingsCombined(this, reader);
            if (savedGame == 0) {
                x0 = t2;
                goto L_1E45584;
            }
            MEM64(savedGame + 0xA8) = t2;
            IL2CPP_WRITE_BARRIER((savedGame + 0xA8), t2); // tail call
            return;
            L_1E45578:
            return;
            L_1E45584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E45364 Offset: 0x1E45364
        private void ReadPlayerUnitFleetSettings(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A327) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E453C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            *(0x3B0A327) = 1;
            L_1E453C8:
            if (savedGame == 0) goto L_1E45520;
            if (MEM64(savedGame + 0xA0) != 0) {
                x19 = (savedGame + 0xA0);
                goto L_1E4540C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>));
            if (x0 == 0) goto L_1E45520;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64((savedGame + 0xA0)) = x0;
            IL2CPP_WRITE_BARRIER((savedGame + 0xA0), x0);
            x19 = (savedGame + 0xA0);
            L_1E4540C:
            if (reader == 0) goto L_1E45520;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E45508;
            x22 = t1;
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add()));
            L_1E45440:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1E45520;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerFleetSettingsCombined(this, reader);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1E45520;
            }
            MEM32(MEM64(x19) + 0x1C) = (MEM32(MEM64(x19) + 0x1C) + 1);
            if (MEM64(MEM64(x19) + 0x10) == 0) {
                x0 = MEM64(x19);
                goto L_1E45520;
            }
            if (MEM64(MEM64(x19) + 0x18) >= MEM32(MEM64(MEM64(x19) + 0x10) + 0x18)) {
                x0 = MEM64(x19);
                x23 = x0;
                x9 = MEM64(x26);
                goto L_1E454EC;
            }
            MEM32(MEM64(x19) + 0x18) = (MEM64(MEM64(x19) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19) + 0x10) + MEM64(MEM64(x19) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19) + 0x10) + MEM64(MEM64(x19) + 0x18)) + 0x20), x0);
            goto L_1E45500;
            L_1E454EC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1E45500:
            if (MEM64(MEM64(x19) + 0x18) != MEM32(MEM64(MEM64(x19) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E45440;
            }
            L_1E45508:
            return;
            L_1E45520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E45A3C Offset: 0x1E45A3C
        private ModelPlayerFleetSettingsCombined ReadPlayerFleetSettingsCombined(BinaryReader reader)
        {
            if ((*(0x3B0A328) & 1) != 0) {
                x19 = this;
                x20 = reader;
                goto L_1E45A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            *(0x3B0A328) = 1;
            L_1E45A70:
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadSectorTarget(this, reader);
            if (reader == 0) {
                x0 = t1;
                goto L_1E45B28;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFleetSettings(t2, reader);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerFleetSettingsItem(t3, reader);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            if (x0 == 0) goto L_1E45B28;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined.ctor(x0);
            MEM32(x0 + 0x20) = t2;
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            if (MEM64((x0 + 0x18)) == 0) {
                x0 = MEM64((x0 + 0x18));
                goto L_1E45B28;
            }
            MEM64(MEM64((x0 + 0x18)) + 0x38) = t4;
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x18)) + 0x38), t4);
            return x0;
            L_1E45B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E45B2C Offset: 0x1E45B2C
        private ModelSectorTarget ReadSectorTarget(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E45B80;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E45B70;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, this.sectorsById, this.unitsById, this.fleetsById); // tail call
            L_1E45B70:
            return 0;
            L_1E45B80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4506C Offset: 0x1E4506C
        private void ReadDitchedUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A329) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E450BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            *(0x3B0A329) = 1;
            L_1E450BC:
            if (reader == 0) goto L_1E451DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E451C0;
            x22 = t1;
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            L_1E450F0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E451B8;
            if (savedGame == 0) {
                x0 = t3;
                goto L_1E451DC;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1E451DC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            MEM32((x0 + 0x10) + 0x8) = t3;
            if (MEM64(savedGame + 0x98) == 0) goto L_1E451DC;
            MEM32(MEM64(savedGame + 0x98) + 0x1C) = (MEM32(MEM64(savedGame + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x98) + 0x10) == 0) goto L_1E451DC;
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x23 = MEM64(savedGame + 0x98);
                x24 = x0;
                x9 = local_b0;
                goto L_1E451A0;
            }
            MEM32(MEM64(savedGame + 0x98) + 0x18) = (MEM64(MEM64(savedGame + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x98) + 0x10) + MEM64(MEM64(savedGame + 0x98) + 0x18)) + 0x20), x0);
            goto L_1E451B8;
            L_1E451A0:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1E451B8:
            if (MEM64(MEM64(savedGame + 0x98) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x98) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E450F0;
            }
            L_1E451C0:
            return;
            L_1E451DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E451E0 Offset: 0x1E451E0
        private ModelEngineData ReadEngineData(BinaryReader reader)
        {
            if ((*(0x3B0A32A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
                goto L_1E45214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            *(0x3B0A32A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            L_1E45214:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E45360;
            Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData.ctor(x0);
            if (reader == 0) goto L_1E45360;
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
            L_1E45360:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E44D98 Offset: 0x1E44D98
        private void ReadTriggerGroups(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A32B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = savedGame;
                x20 = this;
                x21 = savedGame;
                goto L_1E44DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            *(0x3B0A32B) = 1;
            L_1E44DFC:
            if (reader == 0) goto L_1E45068;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44ECC;
            x0 = t1;
            x22 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            L_1E44E30:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadTriggerGroup(x0, reader);
            if (savedGame == 0) {
                x0 = t2;
                goto L_1E45068;
            }
            if (MEM64(savedGame + 0x88) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1E45068;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x1C) = (MEM32(MEM64(savedGame + 0x88) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x88) + 0x10) == 0) {
                x0 = MEM64(savedGame + 0x88);
                goto L_1E45068;
            }
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x0 = MEM64(savedGame + 0x88);
                x23 = t2;
                x9 = MEM64(x24);
                goto L_1E44E94;
            }
            MEM32(MEM64(savedGame + 0x88) + 0x18) = (MEM64(MEM64(savedGame + 0x88) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x88) + 0x10) + MEM64(MEM64(savedGame + 0x88) + 0x18)) + 0x20), t2);
            if (t2 != 0) {
                x23 = t2;
                goto L_1E44EAC;
            }
            goto L_1E45068;
            L_1E44E94:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            if (x23 == 0) goto L_1E45068;
            L_1E44EAC:
            if (this.triggerGroupsById == 0) {
                x0 = this.triggerGroupsById;
                goto L_1E45068;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.triggerGroupsById, MEM32(x23 + 0x10), x23);
            if (MEM64(MEM64(savedGame + 0x88) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x88) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E44E30;
            }
            L_1E44ECC:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E45050;
            x21 = t3;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            L_1E44F00:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) {
                x22 = t4;
                goto L_1E44FAC;
            }
            x22 = t4;
            x23 = t5;
            L_1E44F34:
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadTrigger(this, reader);
            if (x22 == 0) {
                x0 = t6;
                goto L_1E45068;
            }
            if (MEM64(x22 + 0x38) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1E45068;
            }
            MEM32(MEM64(x22 + 0x38) + 0x1C) = (MEM32(MEM64(x22 + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x38) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                goto L_1E45068;
            }
            if (MEM64(MEM64(x22 + 0x38) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x38);
                x1 = t6;
                x9 = MEM64(x25);
                goto L_1E44F94;
            }
            MEM32(MEM64(x22 + 0x38) + 0x18) = (MEM64(MEM64(x22 + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x38) + 0x10) + MEM64(MEM64(x22 + 0x38) + 0x18)) + 0x20), t6);
            goto L_1E44FA4;
            L_1E44F94:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E44FA4:
            if (MEM64(MEM64(x22 + 0x38) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x38) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E44F34;
            }
            L_1E44FAC:
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t7 < 1) goto L_1E45044;
            x23 = t7;
            L_1E44FCC:
            t8 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadAction(this, reader);
            if (x22 == 0) {
                x0 = t8;
                goto L_1E45068;
            }
            if (MEM64(x22 + 0x40) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1E45068;
            }
            MEM32(MEM64(x22 + 0x40) + 0x1C) = (MEM32(MEM64(x22 + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x40) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                goto L_1E45068;
            }
            if (MEM64(MEM64(x22 + 0x40) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x40);
                x1 = t8;
                x9 = MEM64(x26);
                goto L_1E4502C;
            }
            MEM32(MEM64(x22 + 0x40) + 0x18) = (MEM64(MEM64(x22 + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20) = t8;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x40) + 0x10) + MEM64(MEM64(x22 + 0x40) + 0x18)) + 0x20), t8);
            goto L_1E4503C;
            L_1E4502C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E4503C:
            if (MEM64(MEM64(x22 + 0x40) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x40) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E44FCC;
            }
            L_1E45044:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1E44F00;
            }
            L_1E45050:
            return;
            L_1E45068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E45DD0 Offset: 0x1E45DD0
        private ModelTriggerGroup ReadTriggerGroup(BinaryReader reader)
        {
            if ((*(0x3B0A32C) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
                goto L_1E45E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            *(0x3B0A32C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            L_1E45E04:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E45EF0;
            Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup.ctor(x0);
            if (reader == 0) goto L_1E45EF0;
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
            L_1E45EF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E45EF4 Offset: 0x1E45EF4
        private ModelTrigger ReadTrigger(BinaryReader reader)
        {
            if ((*(0x3B0A32D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b0a000;
                x20 = reader;
                x21 = this;
                goto L_1E45F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            *(0x3B0A32D) = 1;
            x19 = 0x3b0a000;
            L_1E45F40:
            if (reader == 0) goto L_1E460B0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Triggers.TriggerUtils.CreateModelTrigger(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1E460B0;
            }
            MEM8(t2 + 0x10) = (t3 & 1);
            if (t1 == 0x64) {
                x19 = t2;
                goto L_1E46050;
            }
            if (t1 == 0x32c8) {
                x19 = t2;
                goto L_1E46000;
            }
            if (t1 != 0x3e80) {
                x19 = t2;
                goto L_1E4609C;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (MEM8(MEM64(t2) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                x19 = t2;
                goto L_1E460B4;
            }
            if (MEM64((MEM64(MEM64(t2) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget);
                x19 = t2;
                goto L_1E460B4;
            }
            MEM64(t2 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((t2 + 0x18), t4);
            x19 = t2;
            goto L_1E4609C;
            L_1E46000:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1E460B4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_1E460B4;
            }
            MEM8(x19 + 0x11) = (t5 & 1);
            goto L_1E4609C;
            L_1E46050:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1E460B4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_1E460B4;
            }
            MEM32(x19 + 0x14) = f0;
            L_1E4609C:
            return x19;
            L_1E460B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E460B4:
            il2cpp_helper_0xB0EE7C(x19);
        }

        // RVA: 0x1E460BC Offset: 0x1E460BC
        private ModelAction ReadAction(BinaryReader reader)
        {
            if ((*(0x3B0A32E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = 0x3b0a000;
                x20 = reader;
                x21 = this;
                goto L_1E4615C;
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
            *(0x3B0A32E) = 1;
            x19 = 0x3b0a000;
            L_1E4615C:
            if (reader == 0) goto L_1E4658C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Actions.ActionUtils.CreateModelAction(t1);
            if (t1 <= 0x1) {
                x19 = t2;
                x22 = t1;
                goto L_1E461E4;
            }
            if (t1 == 0x1) {
                x19 = t2;
                goto L_1E463AC;
            }
            if (t1 == 0x1) {
                x19 = t2;
                goto L_1E46288;
            }
            if (t1 != 0x1) {
                x19 = t2;
                goto L_1E46578;
            }
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadTriggerGroup(reader, this.triggerGroupsById);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1E4658C;
            }
            x0 = t3;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            x19 = t2;
            goto L_1E46368;
            L_1E461E4:
            if (x22 == 0x28a1) goto L_1E46490;
            if (x22 == 0x1) goto L_1E4634C;
            if (x22 != 0x1) goto L_1E46578;
            if (x19 == 0) goto L_1E46598;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1E46590;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_1E46590;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(reader, this.missionObjectivesById);
            MEM64(x19 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8((x19 + 0x10) + 0x8) = (t5 & 1);
            goto L_1E46578;
            L_1E46288:
            if (x19 == 0) goto L_1E462C0;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1E46590;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_1E46590;
            }
            L_1E462C0:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t8 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(MEM64(x21 + 0x50), t6);
            if (t8 == 0) goto L_1E46578;
            if (MEM64(t8 + 0x60) == 0) {
                x0 = MEM64(t8 + 0x60);
                x20 = t7;
                goto L_1E4658C;
            }
            if (t7 >= MEM32(MEM64(t8 + 0x60) + 0x18)) goto L_1E46578;
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(t8 + 0x60), t7);
            if (x19 == 0) {
                x0 = t9;
                x20 = t7;
                goto L_1E4658C;
            }
            MEM64(x19 + 0x10) = t9;
            x0 = (x19 + 0x10);
            x1 = t9;
            goto L_1E463A4;
            L_1E4634C:
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMission(x20, MEM64(x21 + 0x50));
            if (x19 == 0) {
                x0 = t10;
                goto L_1E4658C;
            }
            x0 = t10;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            L_1E46368:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x10) + 0x12C)) {
                x1 = MEM64(x10);
                goto L_1E46590;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x10) + 0x12C)) - 0x8) != MEM64(x10)) {
                x1 = MEM64(x10);
                goto L_1E46590;
            }
            MEM64(x19 + 0x10) = x0;
            x0 = (x19 + 0x10);
            x1 = x0;
            L_1E463A4:
            IL2CPP_WRITE_BARRIER(x0, x1);
            goto L_1E46578;
            L_1E463AC:
            if (x19 == 0) goto L_1E463E4;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1E46590;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_1E46590;
            }
            L_1E463E4:
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x228))(x20, MEM64(MEM64(x20) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t11 < 1) goto L_1E46578;
            x22 = t11;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1E4640C:
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            if (t12 == 0) goto L_1E46484;
            if (x19 == 0) {
                x0 = t12;
                goto L_1E4658C;
            }
            if (MEM64(x19 + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                goto L_1E4658C;
            }
            MEM32(MEM64(x19 + 0x10) + 0x1C) = (MEM32(MEM64(x19 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                goto L_1E4658C;
            }
            if (MEM64(MEM64(x19 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x10);
                x1 = t12;
                x9 = MEM64(x23);
                goto L_1E46474;
            }
            MEM32(MEM64(x19 + 0x10) + 0x18) = (MEM64(MEM64(x19 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20) = t12;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20), t12);
            goto L_1E46484;
            L_1E46474:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E46484:
            if (MEM64(MEM64(x19 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E4640C;
            }
            goto L_1E46578;
            L_1E46490:
            if (x19 == 0) goto L_1E464C8;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1E46590;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_1E46590;
            }
            L_1E464C8:
            t13 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x298))(x20, MEM64(MEM64(x20) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (x19 == 0) {
                x0 = t13;
                goto L_1E4658C;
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
            L_1E46578:
            return x19;
            L_1E4658C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E46590:
            il2cpp_helper_0xB0EE7C(x19);
            L_1E46598:
            t18 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadMissionObjective(x20, MEM64(x21 + 0x58));
            IL2CPP_THROW_NULL_REFERENCE(t18);
        }

        // RVA: 0x1E44CC0 Offset: 0x1E44CC0
        private void ReadPersonCustomTitles(BinaryReader reader)
        {
            if ((*(0x3B0A32F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E44CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            *(0x3B0A32F) = 1;
            L_1E44CF8:
            if (reader == 0) goto L_1E44D94;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44D80;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            L_1E44D24:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t2);
            if (t4 == 0) goto L_1E44D78;
            MEM64(t4 + 0x40) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x40), t3);
            L_1E44D78:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E44D24;
            }
            L_1E44D80:
            return;
            L_1E44D94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E44B80 Offset: 0x1E44B80
        private void ReadFleetOrderAvailableCredits(BinaryReader reader)
        {
            if ((*(0x3B0A330) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E44BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            *(0x3B0A330) = 1;
            L_1E44BD4:
            if (reader == 0) goto L_1E44CBC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44CA4;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            L_1E44C08:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (((t3 >> 31) & 1) != 0) goto L_1E44C9C;
            if (t5 == 0) goto L_1E44C9C;
            if (MEM64(t5 + 0x68) == 0) {
                x0 = t5;
                goto L_1E44CBC;
            }
            if (MEM64(MEM64(t5 + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(t5 + 0x68) + 0x10);
                goto L_1E44CBC;
            }
            if (t3 >= MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) goto L_1E44C9C;
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(t5 + 0x68) + 0x10), t3);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E44CBC;
            }
            MEM32(t6 + 0x10) = t4;
            L_1E44C9C:
            if (t3 != MEM32(MEM64(MEM64(t5 + 0x68) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E44C08;
            }
            L_1E44CA4:
            return;
            L_1E44CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E448FC Offset: 0x1E448FC
        private void ReadUnitCargoCapacity(BinaryReader reader)
        {
            if ((*(0x3B0A331) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E44934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A331) = 1;
            L_1E44934:
            if (reader == 0) goto L_1E449C8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E449B4;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E44960:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E449AC;
            if (MEM64(t2 + 0x80) == 0) goto L_1E449AC;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x28) = 0;
            L_1E449AC:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E44960;
            }
            L_1E449B4:
            return;
            L_1E449C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E449CC Offset: 0x1E449CC
        private void ReadUnitScanRange(BinaryReader reader)
        {
            if ((*(0x3B0A332) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E44A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0A332) = 1;
            L_1E44A04:
            if (reader == 0) goto L_1E44A9C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44A88;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<int>..ctor()));
            L_1E44A30:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E44A80;
            if (MEM64(t2 + 0x80) == 0) goto L_1E44A80;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0x40) = 0;
            L_1E44A80:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E44A30;
            }
            L_1E44A88:
            return;
            L_1E44A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E44AA0 Offset: 0x1E44AA0
        private void ReadInvulnerableUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E44B0C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44AFC;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1E44ADC:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1E44AF4;
            MEM8(t2 + 0x90) = x22;
            L_1E44AF4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E44ADC;
            }
            L_1E44AFC:
            return;
            L_1E44B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E44B10 Offset: 0x1E44B10
        private void ReadNoDestructionUnits(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E44B7C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44B6C;
            x19 = reader;
            x20 = this;
            x21 = t1;
            x22 = 1;
            L_1E44B4C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1E44B64;
            MEM8(t2 + 0x91) = x22;
            L_1E44B64:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E44B4C;
            }
            L_1E44B6C:
            return;
            L_1E44B7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E44834 Offset: 0x1E44834
        private void ReadUnitMass(BinaryReader reader)
        {
            if ((*(0x3B0A333) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E4486C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A333) = 1;
            L_1E4486C:
            if (reader == 0) goto L_1E448F8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E448E4;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E44898:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E448DC;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x23));
            MEM64(t2 + 0xC0) = 0;
            L_1E448DC:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E44898;
            }
            L_1E448E4:
            return;
            L_1E448F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4125C Offset: 0x1E4125C
        private void ReadUnitsUnderConstruction(BinaryReader reader)
        {
            if ((*(0x3B0A334) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E41298;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A334) = 1;
            L_1E41298:
            if (reader == 0) goto L_1E41350;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E41338;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E412C4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1E41330;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1E41350;
            }
            MEM32(MEM64(t5 + 0x80) + 0x50) = (t3 & 0xff);
            MEM32(MEM64(t5 + 0x80) + 0x54) = f0;
            L_1E41330:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E412C4;
            }
            L_1E41338:
            return;
            L_1E41350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E41354 Offset: 0x1E41354
        private void ReadUnitTotalDamageReceived(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E413D4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E413C4;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E4138C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E413BC;
            MEM32(t2 + 0x94) = f0;
            L_1E413BC:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E4138C;
            }
            L_1E413C4:
            return;
            L_1E413D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E447B0 Offset: 0x1E447B0
        private void ReadCustomSectorAppearances(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E44830;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44820;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E447E8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadCustomSectorAppearance(t2, reader);
            if (t2 == 0) goto L_1E44818;
            MEM64(t2 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x88), t3);
            L_1E44818:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E447E8;
            }
            L_1E44820:
            return;
            L_1E44830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E465AC Offset: 0x1E465AC
        private ModelSectorAppearance ReadCustomSectorAppearance(BinaryReader reader)
        {
            if ((*(0x3B0A335) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
                goto L_1E465E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            *(0x3B0A335) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            L_1E465E0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E466CC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance.ctor(x0);
            if (reader == 0) goto L_1E466CC;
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
            L_1E466CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E44654 Offset: 0x1E44654
        private void ReadPlayerFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B0A336) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E44694;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B0A336) = 1;
            L_1E44694:
            if (reader == 0) goto L_1E447AC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44790;
            x21 = t1;
            L_1E446C0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E44788;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E447AC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1E447AC;
            MEM64(MEM64(t2 + 0x60) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x60) + 0x38), x0);
            if (MEM64(t2 + 0x60) == 0) goto L_1E447AC;
            if (MEM64(MEM64(t2 + 0x60) + 0x38) == 0) goto L_1E447AC;
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x10) = (t3 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x11) = (t4 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x12) = (t5 & 1);
            MEM8(MEM64(MEM64(t2 + 0x60) + 0x38) + 0x13) = (t6 & 1);
            L_1E44788:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E446C0;
            }
            L_1E44790:
            return;
            L_1E447AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E45CF0 Offset: 0x1E45CF0
        private ModelPlayerFleetSettings ReadPlayerFleetSettingsItem(BinaryReader reader)
        {
            if ((*(0x3B0A337) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E45D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B0A337) = 1;
            L_1E45D20:
            if (reader == 0) goto L_1E45DCC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            if (x0 == 0) goto L_1E45DCC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            MEM8(x0 + 0x10) = (t1 & 1);
            MEM8(x0 + 0x11) = (t2 & 1);
            MEM8(x0 + 0x12) = (t3 & 1);
            MEM8(x0 + 0x13) = (t4 & 1);
            return x0;
            L_1E45DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E44584 Offset: 0x1E44584
        private void ReadUnitCaptureCooldownTimes(BinaryReader reader)
        {
            if ((*(0x3B0A338) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E445BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0A338) = 1;
            L_1E445BC:
            if (reader == 0) goto L_1E44650;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E4463C;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<double>..ctor()));
            L_1E445E8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E44634;
            if (MEM64(t2 + 0x80) == 0) goto L_1E44634;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, MEM64(x23));
            MEM64(MEM64(t2 + 0x80) + 0x10) = 0;
            L_1E44634:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E445E8;
            }
            L_1E4463C:
            return;
            L_1E44650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E442C8 Offset: 0x1E442C8
        private void ReadAutoTurretModuleData(BinaryReader reader)
        {
            if ((*(0x3B0A339) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E44300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            *(0x3B0A339) = 1;
            L_1E44300:
            if (reader == 0) goto L_1E44398;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44384;
            x21 = t1;
            x23 = &slot(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            L_1E4432C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1E4437C;
            if (MEM64(t2 + 0x80) == 0) goto L_1E4437C;
            local_8 = 0;
            System.Nullable<Int32Enum>.ctor((sp + 8), t3);
            MEM64(MEM64(t2 + 0x80) + 0xBC) = 0;
            L_1E4437C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E4432C;
            }
            L_1E44384:
            return;
            L_1E44398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E42AA8 Offset: 0x1E42AA8
        private void ReadNamedFleets(BinaryReader reader)
        {
            if ((*(0x3B0A33A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E42AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            *(0x3B0A33A) = 1;
            L_1E42AE0:
            if (reader == 0) goto L_1E42B7C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E42B68;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            L_1E42B0C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t2);
            if (t4 == 0) goto L_1E42B60;
            MEM64(t4 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x18), t3);
            L_1E42B60:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E42B0C;
            }
            L_1E42B68:
            return;
            L_1E42B7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E40F84 Offset: 0x1E40F84
        private void ReadUnitRadii(BinaryReader reader)
        {
            if ((*(0x3B0A33B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E40FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0A33B) = 1;
            L_1E40FD0:
            if (reader == 0) goto L_1E4108C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E41070;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E41004:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) goto L_1E41068;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x24));
            MEM64(t4 + 0xB8) = 0;
            L_1E41068:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E41004;
            }
            L_1E41070:
            return;
            L_1E4108C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E44020 Offset: 0x1E44020
        private ModelSeedOptions ReadSeedOptions(BinaryReader reader)
        {
            if ((*(0x3B0A33C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E4404C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            *(0x3B0A33C) = 1;
            L_1E4404C:
            if (reader == 0) goto L_1E442C4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E442B0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            if (x0 == 0) goto L_1E442C4;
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
            goto L_1E442B4;
            L_1E442B0:
            x20 = 0;
            L_1E442B4:
            return x20;
            L_1E442C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E43F90 Offset: 0x1E43F90
        private IEnumerable<ModelMoon> ReadMoons(BinaryReader reader)
        {
            if ((*(0x3B0A33D) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadMoons>d__44));
                goto L_1E43FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadMoons>d__44));
            *(0x3B0A33D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadMoons>d__44));
            L_1E43FCC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E4401C;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadMoons>d__44.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E4401C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E43BA0 Offset: 0x1E43BA0
        private ModelScenarioData ReadScenarioData(BinaryReader reader)
        {
            if ((*(0x3B0A33E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
                goto L_1E43C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionTypeSpawnSetting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            *(0x3B0A33E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            L_1E43C14:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E43F8C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData.ctor(x0);
            if (reader == 0) goto L_1E43F8C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            if ((t1 & 1) == 0) {
                x20 = x0;
                goto L_1E43C64;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x10) = f0;
            x20 = x0;
            L_1E43C64:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1E43DF0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            if (x0 == 0) goto L_1E43F8C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner.ctor(x0);
            MEM64(x20 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x0);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x20)) == 0) {
                x0 = t4;
                goto L_1E43F8C;
            }
            MEM64(MEM64((x20 + 0x20)) + 0x10) = f0;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x20)) == 0) {
                x0 = t5;
                goto L_1E43F8C;
            }
            MEM64(MEM64((x20 + 0x20)) + 0x18) = f0;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t6 < 1) goto L_1E43DF0;
            x22 = (x20 + 0x20);
            x23 = t6;
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionTypeSpawnSetting));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.Add()));
            L_1E43D1C:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1E43F8C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionTypeSpawnSetting.ctor(x0);
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t9 & 1);
            if (MEM64(x22) == 0) {
                x0 = t9;
                goto L_1E43F8C;
            }
            if (MEM64(MEM64(x22) + 0x20) == 0) {
                x0 = MEM64(MEM64(x22) + 0x20);
                goto L_1E43F8C;
            }
            MEM32(MEM64(MEM64(x22) + 0x20) + 0x1C) = (MEM32(MEM64(MEM64(x22) + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22) + 0x20);
                goto L_1E43F8C;
            }
            if (MEM64(MEM64(MEM64(x22) + 0x20) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22) + 0x20);
                x24 = x0;
                x9 = MEM64(x26);
                goto L_1E43DD4;
            }
            MEM32(MEM64(MEM64(x22) + 0x20) + 0x18) = (MEM64(MEM64(MEM64(x22) + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + MEM64(MEM64(MEM64(x22) + 0x20) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + MEM64(MEM64(MEM64(x22) + 0x20) + 0x18)) + 0x20), x0);
            goto L_1E43DE8;
            L_1E43DD4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x24);
            L_1E43DE8:
            if (MEM64(MEM64(MEM64(x22) + 0x20) + 0x18) != MEM32(MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E43D1C;
            }
            L_1E43DF0:
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t10 & 1) == 0) goto L_1E43E80;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            if (x0 == 0) goto L_1E43F8C;
            Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData.ctor(x0);
            MEM64(x20 + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x0);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t11;
                goto L_1E43F8C;
            }
            MEM32(MEM64((x20 + 0x28)) + 0x10) = t11;
            t12 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            if (MEM64((x20 + 0x28)) == 0) {
                x0 = t12;
                goto L_1E43F8C;
            }
            MEM64(MEM64((x20 + 0x28)) + 0x18) = t12;
            IL2CPP_WRITE_BARRIER((MEM64((x20 + 0x28)) + 0x18), t12);
            L_1E43E80:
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
            L_1E43F8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E43A68 Offset: 0x1E43A68
        private void ReadAllFactionTransactions(BinaryReader reader)
        {
            if ((*(0x3B0A33F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E43AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            *(0x3B0A33F) = 1;
            L_1E43AA0:
            if (reader == 0) goto L_1E43B9C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E43B88;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionTransaction>.Add()));
            L_1E43AD0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E43B7C;
            x22 = t2;
            x23 = t3;
            L_1E43B04:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionTransaction(this, reader);
            if (x22 == 0) {
                x0 = t4;
                goto L_1E43B9C;
            }
            if (MEM64(x22 + 0xF0) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1E43B9C;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x1C) = (MEM32(MEM64(x22 + 0xF0) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xF0) + 0x10) == 0) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                goto L_1E43B9C;
            }
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0xF0);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1E43B64;
            }
            MEM32(MEM64(x22 + 0xF0) + 0x18) = (MEM64(MEM64(x22 + 0xF0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xF0) + 0x10) + MEM64(MEM64(x22 + 0xF0) + 0x18)) + 0x20), t4);
            goto L_1E43B74;
            L_1E43B64:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E43B74:
            if (MEM64(MEM64(x22 + 0xF0) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xF0) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E43B04;
            }
            L_1E43B7C:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1E43AD0;
            }
            L_1E43B88:
            return;
            L_1E43B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E466D0 Offset: 0x1E466D0
        private ModelFactionTransaction ReadFactionTransaction(BinaryReader reader)
        {
            if ((*(0x3B0A340) & 1) != 0) {
                x1 = reader;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
                goto L_1E46718;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0A340) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            L_1E46718:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E46878;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction.ctor(x0);
            if (reader == 0) goto L_1E46878;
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
                goto L_1E4685C;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t10);
            x19 = x0;
            x8 = 0;
            goto L_1E46860;
            L_1E4685C:
            x8 = 0;
            L_1E46860:
            MEM64(x19 + 0x40) = x8;
            return x19;
            L_1E46878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E436F0 Offset: 0x1E436F0
        private ModelPlayer ReadGamePlayer(BinaryReader reader)
        {
            if ((*(0x3B0A341) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
                goto L_1E4376C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            *(0x3B0A341) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            L_1E4376C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E43A64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer.ctor(x0);
            if (reader == 0) goto L_1E43A64;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1E4382C;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E437B0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (t2 == 0) goto L_1E43824;
            if (MEM64(x21 + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1E43A64;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                goto L_1E43A64;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1E43814;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E43824;
            L_1E43814:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E43824:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E437B0;
            }
            L_1E4382C:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E438C8;
            x22 = t3;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelPlayerMessage>.Add()));
            L_1E43854:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerMessage(this, reader);
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t4;
                goto L_1E43A64;
            }
            MEM32(MEM64(x21 + 0x18) + 0x1C) = (MEM32(MEM64(x21 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x18) + 0x10) == 0) {
                x0 = t4;
                goto L_1E43A64;
            }
            if (MEM64(MEM64(x21 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x1 = t4;
                x23 = MEM64(x21 + 0x18);
                x9 = MEM64(x24);
                goto L_1E438AC;
            }
            MEM32(MEM64(x21 + 0x18) + 0x18) = (MEM64(MEM64(x21 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x18) + 0x10) + MEM64(MEM64(x21 + 0x18) + 0x18)) + 0x20), t4);
            goto L_1E438C0;
            L_1E438AC:
            System.Collections.Generic.List<object>.AddWithResize(x23, x1);
            L_1E438C0:
            if (MEM64(MEM64(x21 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x18) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E43854;
            }
            L_1E438C8:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t5 < 1) goto L_1E439E0;
            x22 = t5;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>.Add()));
            L_1E438F8:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E43A64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage.ctor(x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x20) = (t7 & 1);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x21) = (t8 & 1);
            t9 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerMessage(this, reader);
            MEM64(x0 + 0x10) = t9;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t9);
            if (MEM64(x21 + 0x20) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1E43A64;
            }
            MEM32(MEM64(x21 + 0x20) + 0x1C) = (MEM32(MEM64(x21 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x20);
                goto L_1E43A64;
            }
            if (MEM64(MEM64(x21 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x20);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1E439C4;
            }
            MEM32(MEM64(x21 + 0x20) + 0x18) = (MEM64(MEM64(x21 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x20) + 0x10) + MEM64(MEM64(x21 + 0x20) + 0x18)) + 0x20), x0);
            goto L_1E439D8;
            L_1E439C4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1E439D8:
            if (MEM64(MEM64(x21 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x20) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E438F8;
            }
            L_1E439E0:
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerWaypointIfSet(this, reader);
            MEM64(x21 + 0x30) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t10);
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t12 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.missionsById, t11);
            MEM64(x21 + 0x28) = t12;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), t12);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerStats(this, reader, x21);
            return x21;
            L_1E43A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E46B10 Offset: 0x1E46B10
        private void ReadPlayerStats(BinaryReader reader, ModelPlayer player)
        {
            if ((*(0x3B0A342) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = player;
                x20 = player;
                x21 = this;
                goto L_1E46B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelSector>));
            *(0x3B0A342) = 1;
            L_1E46B64:
            if (reader == 0) goto L_1E46CBC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x0 = t1;
                goto L_1E46C64;
            }
            if (player == 0) {
                x0 = t1;
                goto L_1E46CBC;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t1;
                goto L_1E46CBC;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) != 0) {
                x22 = t1;
                goto L_1E46BD8;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelSector>));
            if (x0 == 0) goto L_1E46CBC;
            System.Collections.Generic.List<object>.ctor(x0, 0x40);
            MEM64((MEM64(player + 0x40) + 0x10)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(player + 0x40) + 0x10), x0);
            x22 = t1;
            L_1E46BD8:
            x23 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1E46BE0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E46C5C;
            }
            if (MEM64(player + 0x40) == 0) {
                x0 = t2;
                goto L_1E46CBC;
            }
            if (MEM64(MEM64(player + 0x40) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1E46CBC;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                goto L_1E46CBC;
            }
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(player + 0x40) + 0x10);
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1E46C4C;
            }
            MEM32(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E46C5C;
            L_1E46C4C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E46C5C:
            if (MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(player + 0x40) + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E46BE0;
            }
            L_1E46C64:
            if (player == 0) goto L_1E46CBC;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x248))(reader, MEM64(MEM64(reader) + 0x250), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t3;
                goto L_1E46CBC;
            }
            MEM64(MEM64(player + 0x40) + 0x18) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(player + 0x40) == 0) {
                x0 = t4;
                goto L_1E46CBC;
            }
            MEM32(MEM64(player + 0x40) + 0x20) = t4;
            return;
            L_1E46CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E46AC0 Offset: 0x1E46AC0
        private ModelPlayerWaypoint ReadPlayerWaypointIfSet(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E46B0C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1E46AFC;
            return Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPlayerWaypoint(this, reader); // tail call
            L_1E46AFC:
            return 0;
            L_1E46B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E46CC0 Offset: 0x1E46CC0
        public ModelPlayerWaypoint ReadPlayerWaypoint(BinaryReader reader)
        {
            if ((*(0x3B0A343) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
                goto L_1E46CFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            *(0x3B0A343) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            L_1E46CFC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E46D98;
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
            if (reader == 0) goto L_1E46D98;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x30) = (t3 & 1);
            return x0;
            L_1E46D98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4687C Offset: 0x1E4687C
        public ModelPlayerMessage ReadPlayerMessage(BinaryReader reader)
        {
            if ((*(0x3B0A344) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
                goto L_1E468B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            *(0x3B0A344) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            L_1E468B8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E46ABC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage.ctor(x0);
            if (reader == 0) goto L_1E46ABC;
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
                goto L_1E46A10;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x38) = t10;
            x20 = x0;
            goto L_1E46AA8;
            L_1E46A10:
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
            L_1E46AA8:
            return x20;
            L_1E46ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E43660 Offset: 0x1E43660
        private IEnumerable<ModelMission> ReadMissions(BinaryReader reader)
        {
            if ((*(0x3B0A345) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadMissions>d__53));
                goto L_1E4369C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadMissions>d__53));
            *(0x3B0A345) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadMissions>d__53));
            L_1E4369C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E436EC;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadMissions>d__53.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E436EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E435D0 Offset: 0x1E435D0
        private IEnumerable<ModelFleetSpawner> ReadFleetSpawners(BinaryReader reader)
        {
            if ((*(0x3B0A346) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadFleetSpawners>d__54));
                goto L_1E4360C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadFleetSpawners>d__54));
            *(0x3B0A346) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadFleetSpawners>d__54));
            L_1E4360C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E4365C;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadFleetSpawners>d__54.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E4365C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E43398 Offset: 0x1E43398
        private void ReadFactionMercenaryData(BinaryReader reader)
        {
            if ((*(0x3B0A347) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E43418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting mercenary faction {0} to have FactionAI" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading mercenary info for faction {0}" /* string literal */);
            *(0x3B0A347) = 1;
            L_1E43418:
            if (reader == 0) goto L_1E435CC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E435AC;
            x21 = t1;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x27 = &slot("loading mercenary info" /* string literal */);
            x28 = &slot(typeof(int));
            L_1E4345C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t5 == 0) {
                x22 = t2;
                goto L_1E43520;
            }
            if (t6 == 0) {
                x22 = t2;
                x23 = t3;
                goto L_1E4352C;
            }
            if (MEM64(t5 + 0xE0) == 0) {
                x22 = t2;
                goto L_1E43574;
            }
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E435CC;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo.ctor(x0);
            MEM64(x0 + 0x18) = f0;
            MEM64(x0 + 0x10) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t6);
            MEM64(MEM64(t5 + 0xE0) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0xE0) + 0x50), x0);
            goto L_1E43568;
            L_1E43520:
            x0 = x22;
            x1 = MEM64(x27);
            goto L_1E43560;
            L_1E4352C:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t7 = System.String.Format("loading mercenary info for faction {0}" /* string literal */, x0);
            x0 = x23;
            x1 = t7;
            L_1E43560:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1E43568:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E4345C;
            }
            goto L_1E435AC;
            L_1E43574:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x28));
            t8 = System.String.Format("Expecting mercenary faction {0} to have FactionAI" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1E43568;
            L_1E435AC:
            return;
            L_1E435CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E43250 Offset: 0x1E43250
        private void ReadFactionAIExcludedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A348) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E43288;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B0A348) = 1;
            L_1E43288:
            if (reader == 0) goto L_1E43394;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E43380;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E432B8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E43374;
            x22 = t2;
            x23 = t3;
            L_1E432EC:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            if (x22 == 0) goto L_1E4336C;
            if (t4 == 0) goto L_1E4336C;
            if (MEM64(x22 + 0xE0) == 0) goto L_1E4336C;
            if (MEM64(MEM64(x22 + 0xE0) + 0x48) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1E43394;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                goto L_1E43394;
            }
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x48);
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1E4335C;
            }
            MEM32(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18)) + 0x20), t4);
            goto L_1E4336C;
            L_1E4335C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E4336C:
            if (MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x18) != MEM32(MEM64(MEM64(MEM64(x22 + 0xE0) + 0x48) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E432EC;
            }
            L_1E43374:
            if ((x24 + 1) != x21) {
                x24 = (x24 + 1);
                goto L_1E432B8;
            }
            L_1E43380:
            return;
            L_1E43394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E43164 Offset: 0x1E43164
        private void ReadAllFactionAIsAndBountyBoards(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E4324C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E4323C;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E4319C:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x22 = t2;
                goto L_1E43200;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.FactionAIReader.Read(reader, t4, this.sectorsById);
            if (t2 == 0) {
                x0 = t5;
                goto L_1E4324C;
            }
            MEM64(t2 + 0xE0) = t5;
            IL2CPP_WRITE_BARRIER((t2 + 0xE0), t5);
            x22 = t2;
            L_1E43200:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_1E43234;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionBountyBoard(this, reader);
            if (x22 == 0) {
                x0 = t7;
                goto L_1E4324C;
            }
            MEM64(x22 + 0xE8) = t7;
            IL2CPP_WRITE_BARRIER((x22 + 0xE8), t7);
            L_1E43234:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E4319C;
            }
            L_1E4323C:
            return;
            L_1E4324C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E46D9C Offset: 0x1E46D9C
        private ModelFactionBountyBoard ReadFactionBountyBoard(BinaryReader reader)
        {
            if ((*(0x3B0A349) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
                goto L_1E46DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            *(0x3B0A349) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            L_1E46DE4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E46EB0;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard.ctor(x0);
            if (reader == 0) goto L_1E46EB0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x21 = x0;
                goto L_1E46E9C;
            }
            x21 = x0;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFactionBountyBoardItem>.Add()));
            L_1E46E28:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionBountyBoardItem(this, reader);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t2;
                goto L_1E46EB0;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1E46EB0;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(x21 + 0x10);
                goto L_1E46E80;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E46E94;
            L_1E46E80:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E46E94:
            if (MEM64(MEM64(x21 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E46E28;
            }
            L_1E46E9C:
            return x21;
            L_1E46EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E46EB4 Offset: 0x1E46EB4
        private ModelFactionBountyBoardItem ReadFactionBountyBoardItem(BinaryReader reader)
        {
            if ((*(0x3B0A34A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
                goto L_1E46F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            *(0x3B0A34A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            L_1E46F00:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E47024;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadPerson(reader, this.peopleById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            if (reader == 0) goto L_1E47024;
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
                goto L_1E46FE8;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            x21 = x0;
            x8 = 0;
            x9 = 0;
            L_1E46FE8:
            MEM64(x21 + 0x40) = x9;
            MEM64(x21 + 0x48) = x8;
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            MEM64(x21 + 0x50) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t7);
            return x21;
            L_1E47024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E43050 Offset: 0x1E43050
        private void ReadJobs(BinaryReader reader)
        {
            if ((*(0x3B0A34B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E43084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            *(0x3B0A34B) = 1;
            L_1E43084:
            if (reader == 0) goto L_1E43160;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E43150;
            x21 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            L_1E430B0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.JobReader.Read(reader, t2, this.sectorsById, this.factionsById, this.unitsById);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E43160;
            }
            if (MEM64(t3 + 0x30) == 0) goto L_1E43148;
            if (MEM64(MEM64(t3 + 0x30) + 0xA8) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1E43160;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) = (MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) == 0) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                goto L_1E43160;
            }
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t3 + 0x30) + 0xA8);
                x1 = t3;
                x9 = MEM64(x22);
                goto L_1E43138;
            }
            MEM32(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) = (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18)) + 0x20), t3);
            goto L_1E43148;
            L_1E43138:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E43148:
            if (MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x18) != MEM32(MEM64(MEM64(MEM64(t3 + 0x30) + 0xA8) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E430B0;
            }
            L_1E43150:
            return;
            L_1E43160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E42F00 Offset: 0x1E42F00
        private void ReadFactionLeaders(BinaryReader reader)
        {
            if ((*(0x3B0A34C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E42F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction leaders" /* string literal */);
            *(0x3B0A34C) = 1;
            L_1E42F54:
            if (reader == 0) goto L_1E4304C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E43034;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            x27 = &slot("loading faction leaders" /* string literal */);
            L_1E42F90:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t3);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E43008;
            }
            if (t5 == 0) {
                x23 = t3;
                goto L_1E4301C;
            }
            MEM64(t4 + 0xD8) = t5;
            IL2CPP_WRITE_BARRIER((t4 + 0xD8), t5);
            goto L_1E4302C;
            L_1E43008:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x27));
            goto L_1E4302C;
            L_1E4301C:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownPersonMessage(x23, MEM64(x27));
            L_1E4302C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E42F90;
            }
            L_1E43034:
            return;
            L_1E4304C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E42D98 Offset: 0x1E42D98
        private void ReadNpcPilots(BinaryReader reader)
        {
            if ((*(0x3B0A34D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E42DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            *(0x3B0A34D) = 1;
            L_1E42DDC:
            if (reader == 0) goto L_1E42EFC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E42EE8;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            L_1E42E10:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadNpcPilot(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E42EFC;
            }
            if (MEM64(t2 + 0x20) == 0) {
                x22 = t2;
                goto L_1E42E38;
            }
            MEM64(MEM64(t2 + 0x20) + 0x78) = t2;
            IL2CPP_WRITE_BARRIER((MEM64(t2 + 0x20) + 0x78), t2);
            x22 = t2;
            L_1E42E38:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t3);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (MEM64((x22 + 0x10)) == 0) goto L_1E42EE0;
            if (MEM64(MEM64((x22 + 0x10)) + 0x78) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1E42EFC;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                goto L_1E42EFC;
            }
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64((x22 + 0x10)) + 0x78);
                x9 = MEM64(x25);
                goto L_1E42ECC;
            }
            MEM32(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) = (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18)) + 0x20), x22);
            goto L_1E42EE0;
            L_1E42ECC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E42EE0:
            if (MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64((x22 + 0x10)) + 0x78) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E42E10;
            }
            L_1E42EE8:
            return;
            L_1E42EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E47028 Offset: 0x1E47028
        private ModelNpcPilot ReadNpcPilot(BinaryReader reader)
        {
            if ((*(0x3B0A34E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
                goto L_1E47070;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            *(0x3B0A34E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            L_1E47070:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E47110;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot.ctor(x0);
            if (reader == 0) goto L_1E47110;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t1);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1E47110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E42B80 Offset: 0x1E42B80
        private IEnumerable<ModelPerson> ReadPeople(BinaryReader reader, out ModelPerson playerPerson)
        {
            if ((*(0x3B0A34F) & 1) != 0) {
                x19 = playerPerson;
                x2 = playerPerson;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
                goto L_1E42BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPerson>));
            *(0x3B0A34F) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<ModelPerson>));
            L_1E42BE0:
            local_c = 0;
            MEM64(playerPerson) = 0;
            IL2CPP_WRITE_BARRIER(playerPerson, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E42CF0;
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            if (reader == 0) goto L_1E42CF0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1E42CD4;
            }
            x22 = x0;
            x23 = t1;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            L_1E42C44:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPerson(this, reader, (sp + 12));
            if (0 == 0) {
                x0 = t2;
                x24 = t2;
                goto L_1E42C70;
            }
            MEM64(playerPerson) = t2;
            IL2CPP_WRITE_BARRIER(playerPerson, t2);
            x24 = t2;
            L_1E42C70:
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) goto L_1E42CF0;
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x9 = MEM64(x25);
                goto L_1E42CB4;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x24);
            goto L_1E42CCC;
            L_1E42CB4:
            System.Collections.Generic.List<object>.AddWithResize(x22, x24);
            L_1E42CCC:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E42C44;
            }
            L_1E42CD4:
            return x22;
            L_1E42CF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E47114 Offset: 0x1E47114
        private ModelPerson ReadPerson(BinaryReader reader, out bool isPlayer)
        {
            if ((*(0x3B0A350) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x2 = isPlayer;
                x20 = isPlayer;
                x22 = this;
                goto L_1E47190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            IL2CPP_RUNTIME_CLASS_INIT("loading person id {0}" /* string literal */);
            *(0x3B0A350) = 1;
            L_1E47190:
            if (reader == 0) goto L_1E4758C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            if (x0 == 0) goto L_1E4758C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPerson.ctor(x0);
            MEM32(x0 + 0x20) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x21 = x0;
                x23 = t1;
                x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
                x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                x8 = MEM64(reader);
                goto L_1E4722C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x24) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            x21 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            goto L_1E47270;
            L_1E4722C:
            t5 = INDIRECT_CALL(MEM64(x8 + 0x298))(reader, MEM64(x8 + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t5);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x38) = t6;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), t6);
            L_1E47270:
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
                goto L_1E473A0;
            }
            if (t15 != 0) {
                x0 = t15;
                x22 = t15;
                goto L_1E473A0;
            }
            local_c = x23;
            il2cpp_helper_0xB0EA88(typeof(int));
            t16 = System.String.Format("loading person id {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t14, t16);
            x22 = t15;
            goto L_1E47404;
            L_1E473A0:
            if (x22 == 0) goto L_1E47404;
            if (MEM64(x22 + 0x80) == 0) goto L_1E4758C;
            if (MEM64(MEM64(x22 + 0x80) + 0xB0) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1E4758C;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) = (MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) == 0) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                goto L_1E4758C;
            }
            if (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x22 + 0x80) + 0xB0);
                x9 = methodof(System.Collections.Generic.List<ModelPerson>.Add());
                goto L_1E4740C;
            }
            MEM32(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) = (MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x10) + MEM64(MEM64(MEM64(x22 + 0x80) + 0xB0) + 0x18)) + 0x20), x21);
            goto L_1E47420;
            L_1E47404:
            x24 = 1;
            goto L_1E47434;
            L_1E4740C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1E47420:
            MEM64(x21 + 0x68) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), x22);
            x24 = 0;
            L_1E47434:
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((x24 & 1) != 0) goto L_1E47470;
            if ((t17 & 1) == 0) goto L_1E47470;
            if (x22 == 0) {
                x0 = t17;
                goto L_1E4758C;
            }
            if (MEM64(x22 + 0x80) == 0) {
                x0 = MEM64(x22 + 0x80);
                goto L_1E4758C;
            }
            MEM64(MEM64(x22 + 0x80) + 0xA8) = x21;
            IL2CPP_WRITE_BARRIER((MEM64(x22 + 0x80) + 0xA8), x21);
            MEM8(x21 + 0x70) = (t17 & 1);
            L_1E47470:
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
            if ((t27 & 1) == 0) goto L_1E47570;
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadNpcPilotSettings(reader);
            MEM64(x21 + 0x18) = t28;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), t28);
            L_1E47570:
            return x21;
            L_1E4758C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E47590 Offset: 0x1E47590
        private static ModelNpcPilotSettings ReadNpcPilotSettings(BinaryReader reader)
        {
            if ((*(0x3B0A351) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
                goto L_1E475C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            *(0x3B0A351) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            L_1E475C4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E47650;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings.ctor(x0);
            if (reader == 0) goto L_1E47650;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x19) = (t4 & 1);
            return x0;
            L_1E47650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E42980 Offset: 0x1E42980
        private IEnumerable<ModelFleet> ReadFleets(BinaryReader reader)
        {
            if ((*(0x3B0A352) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E429CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleet>));
            *(0x3B0A352) = 1;
            L_1E429CC:
            if (reader == 0) goto L_1E42AA4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelFleet>));
            if (x0 == 0) goto L_1E42AA4;
            System.Collections.Generic.List<object>.ctor(x0);
            if (t1 < 1) {
                x22 = x0;
                goto L_1E42A90;
            }
            x21 = t1;
            x22 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            L_1E42A24:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFleet(this, reader);
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x0 = t2;
                goto L_1E42AA4;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = t2;
                x9 = MEM64(x23);
                goto L_1E42A74;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), t2);
            goto L_1E42A88;
            L_1E42A74:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1E42A88:
            if (MEM64(x22 + 0x18) != MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E42A24;
            }
            L_1E42A90:
            return x22;
            L_1E42AA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E47654 Offset: 0x1E47654
        private ModelFleet ReadFleet(BinaryReader reader)
        {
            if ((*(0x3B0A353) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
                goto L_1E476A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            *(0x3B0A353) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            L_1E476A8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E47878;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleet.ctor(x0);
            if (reader == 0) goto L_1E47878;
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
                goto L_1E47808;
            }
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.SectorTargetReader.Read(reader, this.sectorsById, this.unitsById, this.fleetsById);
            MEM64(x0 + 0x50) = t10;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), t10);
            x20 = x0;
            L_1E47808:
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x58) = (t11 & 1);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x84) = t12;
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t13 & 1) == 0) goto L_1E47864;
            t14 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFleetSettings(t13, reader);
            MEM64(x20 + 0x60) = t14;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t14);
            L_1E47864:
            return x20;
            L_1E47878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E42CF4 Offset: 0x1E42CF4
        private void ReadFleetOrders(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                goto L_1E42D94;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E42D80;
            x19 = reader;
            x20 = this;
            x21 = t1;
            L_1E42D30:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFleet(reader, this.fleetsById);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E42D94;
            }
            local_0 = this.passengerGroupsById;
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadOrders(reader, MEM32(t2 + 0x10), this.factionsById, this.sectorsById, this.unitsById, this.fleetsById, this.patrolPathsById, this.peopleById);
            MEM64(t2 + 0x68) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x68), t3);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E42D30;
            }
            L_1E42D80:
            return;
            L_1E42D94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E45B84 Offset: 0x1E45B84
        private ModelFleetSettings ReadFleetSettings(BinaryReader reader)
        {
            if ((*(0x3B0A354) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
                goto L_1E45BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            *(0x3B0A354) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            L_1E45BB8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E45CEC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings.ctor(x0);
            if (reader == 0) goto L_1E45CEC;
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
            L_1E45CEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E42558 Offset: 0x1E42558
        private void ReadHangars(BinaryReader reader)
        {
            if ((*(0x3B0A355) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x20 = this;
                x21 = reader;
                goto L_1E42620;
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
            *(0x3B0A355) = 1;
            L_1E42620:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (reader == 0) goto L_1E4293C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_4 = t1;
            if (t1 < 1) goto L_1E4291C;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = 0;
            L_1E42660:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadHangerItems(t2, reader);
            t4 = System.Linq.Enumerable.ToList<ValueTuple<int, int>>(t3);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) {
                x22 = t2;
                goto L_1E428F4;
            }
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                x23 = t5;
                goto L_1E4293C;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0xA0) != 0) {
                x0 = t5;
                x19 = reader;
                x22 = t2;
                x23 = t5;
                x24 = t4;
                goto L_1E426F4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData));
            if (x0 == 0) {
                x23 = t5;
                goto L_1E4293C;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0xA0)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0xA0), x0);
            x22 = t2;
            x23 = t5;
            x24 = t4;
            L_1E426F4:
            if (x24 == 0) goto L_1E4293C;
            t6 = System.Collections.Generic.List<ValueTuple<int, int>>.GetEnumerator(x24);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1E42720:
            t7 = System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1E42850;
            }
            if (((x24 >> 31) & 1) != 0) {
                x0 = t7;
                goto L_1E42720;
            }
            t8 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t8 == 0) goto L_1E427F0;
            if (MEM64(x23 + 0x80) == 0) {
                x0 = t8;
                goto L_1E4286C;
            }
            if (MEM64(MEM64(x23 + 0x80) + 0xA0) == 0) {
                x0 = t8;
                goto L_1E4288C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem));
            if (x0 == 0) goto L_1E42884;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem.ctor(x0);
            MEM64(x0 + 0x10) = t8;
            MEM32((x0 + 0x10) + 0x8) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t8);
            if (MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) == 0) goto L_1E42874;
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) == 0) goto L_1E4287C;
            if (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10);
                x25 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelComponentUnitDockDataItem>.Add());
                goto L_1E42834;
            }
            MEM32(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x23 + 0x80) + 0xA0) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E42720;
            L_1E427F0:
            local_8 = x22;
            il2cpp_helper_0xB0EA88(typeof(int));
            t9 = System.String.Format("loading hangars. Unknown docked unit inside unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t9);
            goto L_1E42720;
            L_1E42834:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            goto L_1E42720;
            L_1E42850:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            goto L_1E4290C;
            L_1E4286C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E4293C;
            L_1E42874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E4293C;
            L_1E4287C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E4293C;
            L_1E42884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E4293C;
            L_1E4288C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E4293C;
            L_1E428F4:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, "loading hangars. Unknown hangar unit." /* string literal */);
            L_1E4290C:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1E42660;
            }
            L_1E4291C:
            return;
            L_1E4293C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x24 = 0;
            goto L_1E42954;
            L_1E42954:
            System.Collections.Generic.List.Enumerator<ValueTuple<int, int>>.Dispose((sp + 0x20));
            if (x24 != 0) goto L_1E42974;
            _Unwind_Resume(x23);
            L_1E42974:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E47C70 Offset: 0x1E47C70
        private IEnumerable<ValueTuple<int, int>> ReadHangerItems(BinaryReader reader)
        {
            if ((*(0x3B0A356) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadHangerItems>d__72));
                goto L_1E47CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadHangerItems>d__72));
            *(0x3B0A356) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadHangerItems>d__72));
            L_1E47CA4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E47CE0;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadHangerItems>d__72.ctor(x0, -2);
            MEM64(x0 + 0x28) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), reader);
            return x0;
            L_1E47CE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4245C Offset: 0x1E4245C
        private void ReadWormholes(BinaryReader reader)
        {
            if ((*(0x3B0A357) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E424A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data" /* string literal */);
            *(0x3B0A357) = 1;
            L_1E424A0:
            if (reader == 0) goto L_1E42554;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E42540;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot("loading wormhole data" /* string literal */);
            L_1E424D4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadWormholeData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E42528;
            }
            MEM64(t4 + 0xA0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xA0), t3);
            goto L_1E42538;
            L_1E42528:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, MEM64(x25));
            L_1E42538:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E424D4;
            }
            L_1E42540:
            return;
            L_1E42554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E47CE4 Offset: 0x1E47CE4
        private ModelUnitWormholeData ReadWormholeData(BinaryReader reader, int unitId)
        {
            if ((*(0x3B0A358) & 1) != 0) {
                x1 = reader;
                x19 = unitId;
                x2 = unitId;
                x21 = this;
                x22 = reader;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
                goto L_1E47D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */);
            *(0x3B0A358) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            L_1E47D68:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E47F14;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData.ctor(x0);
            if (reader == 0) goto L_1E47F14;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                x25 = &slot(typeof(int));
                x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
                goto L_1E47E20;
            }
            local_c = unitId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading wormhole data for unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(t1, t3);
            x20 = x0;
            x25 = &slot(typeof(int));
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            L_1E47E20:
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
            if (MEM8(x20 + 0x18) == 0) goto L_1E47EF8;
            if (MEM64((x20 + 0x40)) != 0) goto L_1E47EF8;
            local_8 = unitId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t8 = System.String.Format("loading wormhole data for unit {0}. Unstable wormhole must have target" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.MissingSectorMessage(t8);
            L_1E47EF8:
            return x20;
            L_1E47F14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4232C Offset: 0x1E4232C
        private void ReadPassengerGroups(BinaryReader reader)
        {
            if ((*(0x3B0A359) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E42370;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            *(0x3B0A359) = 1;
            L_1E42370:
            if (reader == 0) goto L_1E42458;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E42444;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            L_1E423A4:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadPassengerGroup(this, reader);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E42458;
            }
            if (MEM64(t2 + 0x18) == 0) goto L_1E4243C;
            if (MEM64(MEM64(t2 + 0x18) + 0x98) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1E42458;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) = (MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) == 0) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                goto L_1E42458;
            }
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) >= MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(t2 + 0x18) + 0x98);
                x22 = t2;
                x9 = MEM64(x23);
                goto L_1E42410;
            }
            MEM32(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) = (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18)) + 0x20), t2);
            x22 = t2;
            goto L_1E42424;
            L_1E42410:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E42424:
            if (this.passengerGroupsById == 0) {
                x0 = this.passengerGroupsById;
                goto L_1E42458;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.passengerGroupsById, MEM32(x22 + 0x10), x22);
            L_1E4243C:
            if (MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x18) != MEM32(MEM64(MEM64(MEM64(t2 + 0x18) + 0x98) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E423A4;
            }
            L_1E42444:
            return;
            L_1E42458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E47F18 Offset: 0x1E47F18
        private ModelPassengerGroup ReadPassengerGroup(BinaryReader reader)
        {
            if ((*(0x3B0A35A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
                goto L_1E47F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            *(0x3B0A35A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            L_1E47F64:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E480AC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup.ctor(x0);
            if (reader == 0) goto L_1E480AC;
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
            L_1E480AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E42230 Offset: 0x1E42230
        private void ReadAllFactionIntel(BinaryReader reader)
        {
            if ((*(0x3B0A35B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E42274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel" /* string literal */);
            *(0x3B0A35B) = 1;
            L_1E42274:
            if (reader == 0) goto L_1E42328;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E42314;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading intel" /* string literal */);
            L_1E422A8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionIntel(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E422FC;
            }
            MEM64(t4 + 0xB8) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB8), t3);
            goto L_1E4230C;
            L_1E422FC:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1E4230C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E422A8;
            }
            L_1E42314:
            return;
            L_1E42328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E480B0 Offset: 0x1E480B0
        private ModelFactionIntel ReadFactionIntel(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A35C) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
                goto L_1E48158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionShipIntel>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            IL2CPP_RUNTIME_CLASS_INIT("loading intel for faction {0}" /* string literal */);
            *(0x3B0A35C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel));
            L_1E48158:
            local_20 = f0;
            local_28 = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E48660;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionIntel.ctor(x0);
            if (reader == 0) goto L_1E48660;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                x23 = t2;
                x27 = &slot(typeof(int));
                goto L_1E482A0;
            }
            x22 = x0;
            x23 = t2;
            x24 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            x27 = &slot(typeof(int));
            L_1E481D4:
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, x23);
            if (t3 == 0) goto L_1E48238;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1E48660;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                goto L_1E48660;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t3;
                x9 = MEM64(x26);
                goto L_1E48270;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t3);
            goto L_1E48280;
            L_1E48238:
            local_60 = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t4 = System.String.Format(local_b0, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(x23, t4);
            goto L_1E48280;
            L_1E48270:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E48280:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = t5;
                x24 = (x24 - 1);
                goto L_1E481D4;
            }
            x23 = t5;
            L_1E482A0:
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x23 < 1) {
                x24 = t6;
                x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
                x28 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
                goto L_1E4839C;
            }
            x24 = t6;
            x25 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E482D0:
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x24);
            if (t7 == 0) goto L_1E48334;
            if (MEM64(x22 + 0x18) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1E48660;
            }
            MEM32(MEM64(x22 + 0x18) + 0x1C) = (MEM32(MEM64(x22 + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x18) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                goto L_1E48660;
            }
            if (MEM64(MEM64(x22 + 0x18) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x18);
                x1 = t7;
                x9 = MEM64(x25);
                goto L_1E4836C;
            }
            MEM32(MEM64(x22 + 0x18) + 0x18) = (MEM64(MEM64(x22 + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x18) + 0x10) + MEM64(MEM64(x22 + 0x18) + 0x18)) + 0x20), t7);
            goto L_1E4837C;
            L_1E48334:
            local_60 = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t8 = System.String.Format(local_b0, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x24, t8);
            goto L_1E4837C;
            L_1E4836C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E4837C:
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x18) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x18) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                x24 = t9;
                goto L_1E482D0;
            }
            x24 = t9;
            L_1E4839C:
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 < 1) {
                x23 = t10;
                goto L_1E48488;
            }
            x23 = t10;
            L_1E483BC:
            t11 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, x23);
            if (t11 == 0) goto L_1E48420;
            if (MEM64(x22 + 0x20) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1E48660;
            }
            MEM32(MEM64(x22 + 0x20) + 0x1C) = (MEM32(MEM64(x22 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x20) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                goto L_1E48660;
            }
            if (MEM64(MEM64(x22 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x20);
                x1 = t11;
                x9 = MEM64(x25);
                goto L_1E48458;
            }
            MEM32(MEM64(x22 + 0x20) + 0x18) = (MEM64(MEM64(x22 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20) = t11;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x20) + 0x10) + MEM64(MEM64(x22 + 0x20) + 0x18)) + 0x20), t11);
            goto L_1E48468;
            L_1E48420:
            local_60 = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t12 = System.String.Format(local_b0, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x23, t12);
            goto L_1E48468;
            L_1E48458:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E48468:
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(x22 + 0x20) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x20) + 0x10) + 0x18)) {
                x23 = t13;
                x24 = (x24 - 1);
                goto L_1E483BC;
            }
            x23 = t13;
            x24 = (x24 - 1);
            L_1E48488:
            if (x23 < 1) goto L_1E48638;
            x24 = ((sp + 0x20) | 8);
            L_1E484A0:
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t15 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, this.sectorsById);
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t17 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t19 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t14);
            if (t19 == 0) {
                x25 = t14;
                goto L_1E485C8;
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
            if (MEM64(x22 + 0x28) == 0) goto L_1E48660;
            local_40 = t19;
            local_48 = t15;
            MEM32(MEM64(x22 + 0x28) + 0x1C) = (MEM32(MEM64(x22 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x28) + 0x10) == 0) goto L_1E48660;
            if (MEM64(MEM64(x22 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x28) + 0x10) + 0x18)) {
                x10 = local_b0;
                x25 = MEM64(x22 + 0x28);
                goto L_1E48610;
            }
            MEM32(MEM64(x22 + 0x28) + 0x18) = (MEM64(MEM64(x22 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x28) + 0x10) + MEM64(MEM64(x22 + 0x28) + 0x18)) + 0x20) = t19;
            MEM64((MEM64(MEM64(x22 + 0x28) + 0x10) + MEM64(MEM64(x22 + 0x28) + 0x18)) + 0x28) = t15;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x28) + 0x10) + MEM64(MEM64(x22 + 0x28) + 0x18)) + 0x20), 0);
            goto L_1E48630;
            L_1E485C8:
            local_60 = factionId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t20 = System.String.Format("loading intel for faction {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x25, t20);
            goto L_1E48630;
            L_1E48610:
            local_60 = t19;
            local_68 = t15;
            System.Collections.Generic.List<ModelFactionShipIntel>.AddWithResize(x25, (sp + 0x60));
            L_1E48630:
            if (MEM64(MEM64(x22 + 0x28) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x28) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E484A0;
            }
            L_1E48638:
            return x22;
            L_1E48660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E420FC Offset: 0x1E420FC
        private void ReadAllUnitHealthDatas(BinaryReader reader)
        {
            if ((*(0x3B0A35D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E42150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading health data for unit {0}" /* string literal */);
            *(0x3B0A35D) = 1;
            L_1E42150:
            if (reader == 0) goto L_1E4222C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E42214;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading health data for unit {0}" /* string literal */);
            L_1E4218C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E421D8;
            }
            MEM64(t4 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0x88), t3);
            goto L_1E4220C;
            L_1E421D8:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E4220C:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E4218C;
            }
            L_1E42214:
            return;
            L_1E4222C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E48664 Offset: 0x1E48664
        private ModelUnitHealthData ReadUnitHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A35E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
                goto L_1E48698;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            *(0x3B0A35E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            L_1E48698:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E486F4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData.ctor(x0);
            if (reader == 0) goto L_1E486F4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x10) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            return x0;
            L_1E486F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E41FC8 Offset: 0x1E41FC8
        private void ReadActiveUnits(BinaryReader reader)
        {
            if ((*(0x3B0A35F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E4201C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading active data for unit {0}" /* string literal */);
            *(0x3B0A35F) = 1;
            L_1E4201C:
            if (reader == 0) goto L_1E420F8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E420E0;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading active data for unit {0}" /* string literal */);
            L_1E42058:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadActiveUnitData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E420A4;
            }
            MEM64(t4 + 0xB0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xB0), t3);
            goto L_1E420D8;
            L_1E420A4:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E420D8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E42058;
            }
            L_1E420E0:
            return;
            L_1E420F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E486F8 Offset: 0x1E486F8
        private ModelUnitActiveData ReadActiveUnitData(BinaryReader reader)
        {
            if ((*(0x3B0A360) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
                goto L_1E4872C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            *(0x3B0A360) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            L_1E4872C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E48784;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            if (reader == 0) {
                x0 = t1;
                goto L_1E48784;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = f0;
            return x0;
            L_1E48784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E41E8C Offset: 0x1E41E8C
        private void ReadAllUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A361) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E41EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading component heatlh data for unit {0}" /* string literal */);
            *(0x3B0A361) = 1;
            L_1E41EE0:
            if (reader == 0) goto L_1E41FC4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E41FAC;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x25 = &slot(typeof(int));
            x26 = &slot("loading component heatlh data for unit {0}" /* string literal */);
            L_1E41F1C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitComponentHealthData(t3, reader);
            if (t3 == 0) {
                x22 = t2;
                goto L_1E41F70;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x1 = t4;
                x22 = t2;
                goto L_1E41F70;
            }
            MEM64(MEM64(t3 + 0x80) + 0x98) = t4;
            IL2CPP_WRITE_BARRIER((MEM64(t3 + 0x80) + 0x98), t4);
            goto L_1E41FA4;
            L_1E41F70:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E41FA4:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E41F1C;
            }
            L_1E41FAC:
            return;
            L_1E41FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E48788 Offset: 0x1E48788
        private ModelComponentUnitComponentHealthData ReadUnitComponentHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A362) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
                goto L_1E487DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            *(0x3B0A362) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            L_1E487DC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E488F4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData.ctor(x0);
            if (reader == 0) goto L_1E488F4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E488DC;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            L_1E48828:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E488F4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E488F4;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E488F4;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1E488C0;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E488D4;
            L_1E488C0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E488D4:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E48828;
            }
            L_1E488DC:
            return x20;
            L_1E488F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E41D38 Offset: 0x1E41D38
        private void ReadAllShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A363) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E41D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading shield health data for unit {0}" /* string literal */);
            *(0x3B0A363) = 1;
            L_1E41D90:
            if (reader == 0) goto L_1E41E88;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E41E6C;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading shield health data for unit {0}" /* string literal */);
            L_1E41DD0:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadShieldHealthData(t2, reader);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1E41E30;
            }
            if ((t4 == 0 ? x24 : t4) == 0) {
                x0 = t4;
                goto L_1E41E88;
            }
            if (MEM64((t4 == 0 ? x24 : t4) + 0x80) == 0) {
                x22 = t2;
                x24 = (t4 == 0 ? x24 : t4);
                goto L_1E41E30;
            }
            MEM64(MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90) = t3;
            IL2CPP_WRITE_BARRIER((MEM64((t4 == 0 ? x24 : t4) + 0x80) + 0x90), t3);
            x24 = (t4 == 0 ? x24 : t4);
            goto L_1E41E64;
            L_1E41E30:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E41E64:
            if (t4 != 0) {
                x21 = (x21 - 1);
                goto L_1E41DD0;
            }
            L_1E41E6C:
            return;
            L_1E41E88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E488F8 Offset: 0x1E488F8
        private ModelComponentUnitShieldHealthData ReadShieldHealthData(BinaryReader reader)
        {
            if ((*(0x3B0A364) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E48944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            *(0x3B0A364) = 1;
            L_1E48944:
            if (reader == 0) goto L_1E48A64;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            if (x0 == 0) goto L_1E48A64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData.ctor(x0);
            if (cond_EQ) {
                x20 = x0;
                goto L_1E48A4C;
            }
            x20 = x0;
            x22 = (t1 & 0xff);
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            L_1E48998:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E48A64;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = (t2 & 0xff);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E48A64;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E48A64;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x21 = x0;
                x9 = MEM64(x24);
                goto L_1E48A30;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E48A44;
            L_1E48A30:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1E48A44:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E48998;
            }
            L_1E48A4C:
            return x20;
            L_1E48A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E41BDC Offset: 0x1E41BDC
        private void ReadComponentUnitCargo(BinaryReader reader)
        {
            if ((*(0x3B0A365) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E41C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cargo data for unit {0}" /* string literal */);
            *(0x3B0A365) = 1;
            L_1E41C34:
            if (reader == 0) goto L_1E41D34;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E41D18;
            x21 = t1;
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x26 = &slot(typeof(int));
            x27 = &slot("loading cargo data for unit {0}" /* string literal */);
            L_1E41C74:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x0 = t3;
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1E41CD4;
            }
            if ((t3 == 0 ? x24 : t3) == 0) {
                x0 = t3;
                goto L_1E41D34;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadComponentUnitCargoData(t3, reader);
            if (MEM64((t3 == 0 ? x24 : t3) + 0x80) == 0) {
                x22 = t2;
                x24 = (t3 == 0 ? x24 : t3);
                goto L_1E41CDC;
            }
            MEM64(MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88) = t4;
            IL2CPP_WRITE_BARRIER((MEM64((t3 == 0 ? x24 : t3) + 0x80) + 0x88), t4);
            x24 = (t3 == 0 ? x24 : t3);
            goto L_1E41D10;
            L_1E41CD4:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadComponentUnitCargoData(x0, reader);
            L_1E41CDC:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t5 = System.String.Format(MEM64(x27), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E41D10:
            if (t3 != 0) {
                x21 = (x21 - 1);
                goto L_1E41C74;
            }
            L_1E41D18:
            return;
            L_1E41D34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E48A68 Offset: 0x1E48A68
        private ModelComponentUnitCargoData ReadComponentUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B0A366) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
                goto L_1E48AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            *(0x3B0A366) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            L_1E48AAC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E48B78;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1E48B78;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E48B64;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            L_1E48AF0:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.ComponentUnitCargoDataItemReader.Read(reader);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t2;
                goto L_1E48B78;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1E48B78;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x22 = MEM64(x20 + 0x10);
                x9 = MEM64(x23);
                goto L_1E48B48;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E48B5C;
            L_1E48B48:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1E48B5C:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E48AF0;
            }
            L_1E48B64:
            return x20;
            L_1E48B78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E41A64 Offset: 0x1E41A64
        private void ReadUnitEngineThrottles(BinaryReader reader)
        {
            if ((*(0x3B0A367) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E41ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading engine throttle data for unit {0}" /* string literal */);
            *(0x3B0A367) = 1;
            L_1E41ACC:
            if (reader == 0) goto L_1E41BD8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E41BB8;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading engine throttle data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E41B10:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E41B7C;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1E41B7C;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x80) = 0;
            goto L_1E41BB0;
            L_1E41B7C:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E41BB0:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E41B10;
            }
            L_1E41BB8:
            return;
            L_1E41BD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4187C Offset: 0x1E4187C
        private void ReadPoweredDownComponents(BinaryReader reader)
        {
            if ((*(0x3B0A368) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E418E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading powered-down component data for unit {0}" /* string literal */);
            *(0x3B0A368) = 1;
            L_1E418E4:
            if (reader == 0) goto L_1E41A60;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E41A40;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading powered-down component data for unit {0}" /* string literal */);
            L_1E4192C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1E41A34;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1E4197C:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1E419E4;
            if (MEM64(x24 + 0x80) == 0) goto L_1E419E4;
            if (MEM64(MEM64(x24 + 0x80) + 0x70) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1E41A60;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                goto L_1E41A60;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x70);
                x1 = t5;
                x9 = local_b0;
                goto L_1E41A1C;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18)) + 0x20) = t5;
            goto L_1E41A2C;
            L_1E419E4:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1E41A2C;
            L_1E41A1C:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1E41A2C:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x70) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E4197C;
            }
            L_1E41A34:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1E4192C;
            }
            L_1E41A40:
            return;
            L_1E41A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4439C Offset: 0x1E4439C
        private void ReadAutoFireComponents(BinaryReader reader)
        {
            if ((*(0x3B0A369) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E44404;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("loading auto-fire component data for unit {0}" /* string literal */);
            *(0x3B0A369) = 1;
            L_1E44404:
            if (reader == 0) goto L_1E44580;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E44560;
            x21 = t1;
            x25 = 0;
            x26 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x27 = &slot(typeof(int));
            x28 = &slot("loading auto-fire component data for unit {0}" /* string literal */);
            L_1E4444C:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 < 1) goto L_1E44554;
            x22 = t2;
            x23 = t3;
            x24 = t4;
            L_1E4449C:
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (x24 == 0) goto L_1E44504;
            if (MEM64(x24 + 0x80) == 0) goto L_1E44504;
            if (MEM64(MEM64(x24 + 0x80) + 0x78) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1E44580;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) = (MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) == 0) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                goto L_1E44580;
            }
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x24 + 0x80) + 0x78);
                x1 = t5;
                x9 = local_b0;
                goto L_1E4453C;
            }
            MEM32(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) = (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) + 1);
            MEM32((MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18)) + 0x20) = t5;
            goto L_1E4454C;
            L_1E44504:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t6 = System.String.Format(MEM64(x28), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t6);
            goto L_1E4454C;
            L_1E4453C:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_1E4454C:
            if (MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x18) != MEM32(MEM64(MEM64(MEM64(x24 + 0x80) + 0x78) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E4449C;
            }
            L_1E44554:
            if ((x25 + 1) != x21) {
                x25 = (x25 + 1);
                goto L_1E4444C;
            }
            L_1E44560:
            return;
            L_1E44580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E41750 Offset: 0x1E41750
        private void ReadCloakedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A36A) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E417A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("loading cloak state data for unit {0}" /* string literal */);
            *(0x3B0A36A) = 1;
            L_1E417A4:
            if (reader == 0) goto L_1E41878;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E41860;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading cloak state data for unit {0}" /* string literal */);
            x26 = 1;
            L_1E417E4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t3 == 0) {
                x22 = t2;
                goto L_1E41824;
            }
            if (MEM64(t3 + 0x80) == 0) {
                x22 = t2;
                goto L_1E41824;
            }
            MEM8(MEM64(t3 + 0x80) + 0x68) = x26;
            goto L_1E41858;
            L_1E41824:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t4 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t4);
            L_1E41858:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E417E4;
            }
            L_1E41860:
            return;
            L_1E41878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E415D8 Offset: 0x1E415D8
        private void ReadUnitCapacitorCharges(BinaryReader reader)
        {
            if ((*(0x3B0A36B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E41640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("loading capacitor charge data for unit {0}" /* string literal */);
            *(0x3B0A36B) = 1;
            L_1E41640:
            if (reader == 0) goto L_1E4174C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E4172C;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x24 = &slot(typeof(int));
            x25 = &slot("loading capacitor charge data for unit {0}" /* string literal */);
            x26 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1E41684:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E416F0;
            }
            if (MEM64(t4 + 0x80) == 0) {
                x22 = t2;
                goto L_1E416F0;
            }
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x26));
            MEM64(MEM64(t4 + 0x80) + 0x60) = 0;
            goto L_1E41724;
            L_1E416F0:
            local_c = x22;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownUnitMessage(x22, t5);
            L_1E41724:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E41684;
            }
            L_1E4172C:
            return;
            L_1E4174C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E413D8 Offset: 0x1E413D8
        private void ReadModdedComponents(BinaryReader reader)
        {
            if ((*(0x3B0A36C) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E4143C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            *(0x3B0A36C) = 1;
            L_1E4143C:
            if (reader == 0) goto L_1E415D4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E415B8;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            L_1E41478:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1E415B0;
            if (MEM64(t5 + 0x80) == 0) {
                x0 = t5;
                goto L_1E415D4;
            }
            if (MEM64(MEM64(t5 + 0x80) + 0x58) != 0) {
                x0 = t5;
                x22 = t3;
                x23 = t4;
                x8 = MEM64(t5 + 0x80);
                goto L_1E41528;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            if (x0 == 0) goto L_1E415D4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData.ctor(x0);
            MEM64((MEM64(t5 + 0x80) + 0x58)) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0x58), x0);
            if (MEM64(t5 + 0x80) == 0) goto L_1E415D4;
            x22 = t3;
            x23 = t4;
            x8 = MEM64(t5 + 0x80);
            L_1E41528:
            if (MEM64(x8 + 0x58) == 0) goto L_1E415D4;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E415D4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem.ctor(x0);
            MEM32(x0 + 0x10) = x22;
            MEM32(x0 + 0x14) = x23;
            if (MEM64(MEM64(x8 + 0x58) + 0x10) == 0) goto L_1E415D4;
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) == 0) goto L_1E415D4;
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x24 = MEM64(MEM64(x8 + 0x58) + 0x10);
                x25 = x0;
                x9 = MEM64(x28);
                goto L_1E41598;
            }
            MEM32(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E415B0;
            L_1E41598:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1E415B0:
            if (MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x8 + 0x58) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E41478;
            }
            L_1E415B8:
            return;
            L_1E415D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E41194 Offset: 0x1E41194
        private void ReadAllComponentUnits(BinaryReader reader)
        {
            if ((*(0x3B0A36D) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E411C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A36D) = 1;
            L_1E411C8:
            if (reader == 0) goto L_1E41258;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E41248;
            x21 = t1;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E411F4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadComponentUnitData(this, reader);
            if (t3 == 0) {
                x0 = t4;
                goto L_1E41258;
            }
            MEM64(t3 + 0x80) = t4;
            IL2CPP_WRITE_BARRIER((t3 + 0x80), t4);
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E411F4;
            }
            L_1E41248:
            return;
            L_1E41258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E48B7C Offset: 0x1E48B7C
        private ModelComponentUnitData ReadComponentUnitData(BinaryReader reader)
        {
            if ((*(0x3B0A36E) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
                goto L_1E48BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            *(0x3B0A36E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            L_1E48BB0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E48C58;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData.ctor(x0);
            if (reader == 0) goto L_1E48C58;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0xB8) = t1;
            if (t1 != 1) {
                x20 = x0;
                goto L_1E48C10;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            x20 = x0;
            L_1E48C10:
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E48C3C;
            }
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadComponentUnitFactoryData(t3, reader);
            MEM64(x20 + 0x48) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t4);
            L_1E48C3C:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadComponentBayUpgradeData(x0, reader, x20);
            return x20;
            L_1E48C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E48DCC Offset: 0x1E48DCC
        private void ReadComponentBayUpgradeData(BinaryReader reader, ModelComponentUnitData componentUnitData)
        {
            if ((*(0x3B0A36F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = componentUnitData;
                x2 = componentUnitData;
                x20 = reader;
                goto L_1E48E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade));
            *(0x3B0A36F) = 1;
            L_1E48E34:
            if (reader == 0) goto L_1E48FDC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E48FBC;
            x21 = t1;
            x22 = (componentUnitData + 0xc8);
            L_1E48E64:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (componentUnitData == 0) {
                x0 = t6;
                goto L_1E48FDC;
            }
            if (MEM64(x22) != 0) {
                f8 = f0;
                x23 = t2;
                x24 = t3;
                x25 = t5;
                x26 = MEM64(x22);
                x27 = t6;
                goto L_1E48F28;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
            if (x0 == 0) goto L_1E48FDC;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            MEM64(x22) = x0;
            IL2CPP_WRITE_BARRIER(x22, x0);
            f8 = f0;
            x23 = t2;
            x24 = t3;
            x25 = t5;
            x26 = MEM64(x22);
            x27 = t6;
            L_1E48F28:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade));
            if (x0 == 0) goto L_1E48FDC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade.ctor(x0);
            MEM32(x0 + 0x10) = x23;
            MEM32(x0 + 0x14) = x24;
            MEM32(x0 + 0x18) = f8;
            MEM32(x0 + 0x1C) = x27;
            MEM32(x0 + 0x20) = x25;
            if (x26 == 0) goto L_1E48FDC;
            MEM32(x26 + 0x1C) = (MEM32(x26 + 0x1C) + 1);
            if (MEM64(x26 + 0x10) == 0) goto L_1E48FDC;
            if (MEM64(x26 + 0x18) >= MEM32(MEM64(x26 + 0x10) + 0x18)) {
                x28 = x0;
                x9 = local_b0;
                goto L_1E48F9C;
            }
            MEM32(x26 + 0x18) = (MEM64(x26 + 0x18) + 1);
            MEM64((MEM64(x26 + 0x10) + MEM64(x26 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x26 + 0x10) + MEM64(x26 + 0x18)) + 0x20), x0);
            goto L_1E48FB4;
            L_1E48F9C:
            System.Collections.Generic.List<object>.AddWithResize(x26, x28);
            L_1E48FB4:
            if (MEM64(x26 + 0x18) != MEM32(MEM64(x26 + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E48E64;
            }
            L_1E48FBC:
            return;
            L_1E48FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E48C5C Offset: 0x1E48C5C
        private ModelComponentUnitFactoryData ReadComponentUnitFactoryData(BinaryReader reader)
        {
            if ((*(0x3B0A370) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
                goto L_1E48CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            *(0x3B0A370) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            L_1E48CB0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E48DC8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData.ctor(x0);
            if (reader == 0) goto L_1E48DC8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E48DB0;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitFactoryItemData>.Add()));
            L_1E48CFC:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E48DC8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E48DC8;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E48DC8;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1E48D94;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E48DA8;
            L_1E48D94:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E48DA8:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E48CFC;
            }
            L_1E48DB0:
            return x20;
            L_1E48DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E41090 Offset: 0x1E41090
        private void ReadNamedUnits(BinaryReader reader)
        {
            if ((*(0x3B0A371) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E410C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            *(0x3B0A371) = 1;
            L_1E410C8:
            if (reader == 0) goto L_1E41190;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E4117C;
            x21 = t1;
            x25 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            L_1E410F4:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t2);
            if (t5 == 0) goto L_1E41174;
            MEM64(t5 + 0x70) = t3;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), t3);
            MEM64(t5 + 0x78) = t4;
            IL2CPP_WRITE_BARRIER((t5 + 0x78), t4);
            L_1E41174:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E410F4;
            }
            L_1E4117C:
            return;
            L_1E41190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E404A4 Offset: 0x1E404A4
        private void PrintStatus(string message, BinaryReader reader)
        {
            if ((*(0x3B0A372) & 1) != 0) {
                x0 = this;
                x1 = message;
                x19 = message;
                x2 = reader;
                x20 = reader;
                goto L_1E404F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Console));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(long));
            IL2CPP_RUNTIME_CLASS_INIT("{0} - {1} bytes read" /* string literal */);
            *(0x3B0A372) = 1;
            L_1E404F0:
            if (reader == 0) goto L_1E40590;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x188))(reader, MEM64(MEM64(reader) + 0x190), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E40590;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1F8))(t1, MEM64(MEM64(t1) + 0x200), x2, x3, x4, x5, x6, x7);
            local_8 = (t2 - 1);
            il2cpp_helper_0xB0EA88(typeof(long));
            t3 = System.String.Format("{0} - {1} bytes read" /* string literal */, message, x0);
            if (MEM32(typeof(System.Console) + 0xE0) != 0) {
                x19 = t3;
                goto L_1E40574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Console));
            x19 = t3;
            L_1E40574:
            System.Console.WriteLine(x19);
            return;
            L_1E40590:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E40E90 Offset: 0x1E40E90
        private void ReadUnits(BinaryReader reader, SavedGame savedGame)
        {
            if ((*(0x3B0A373) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = savedGame;
                x2 = savedGame;
                x20 = reader;
                x21 = this;
                goto L_1E40EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B0A373) = 1;
            L_1E40EC8:
            if (reader == 0) goto L_1E40F80;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E40F70;
            if (savedGame == 0) {
                x0 = t1;
                goto L_1E40F80;
            }
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            L_1E40EF8:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnit(this, reader, MEM64(savedGame + 0x28), MEM64(savedGame + 0x30), x4);
            if (MEM64(savedGame + 0x40) == 0) {
                x0 = t2;
                goto L_1E40F80;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x1C) = (MEM32(MEM64(savedGame + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(savedGame + 0x40) + 0x10) == 0) {
                x0 = t2;
                goto L_1E40F80;
            }
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) >= MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x23);
                x8 = MEM64(savedGame + 0x40);
                goto L_1E40F54;
            }
            MEM32(MEM64(savedGame + 0x40) + 0x18) = (MEM64(MEM64(savedGame + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(savedGame + 0x40) + 0x10) + MEM64(MEM64(savedGame + 0x40) + 0x18)) + 0x20), t2);
            goto L_1E40F68;
            L_1E40F54:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E40F68:
            if (MEM64(MEM64(savedGame + 0x40) + 0x18) != MEM32(MEM64(MEM64(savedGame + 0x40) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E40EF8;
            }
            L_1E40F70:
            return;
            L_1E40F80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E48FE0 Offset: 0x1E48FE0
        private ModelUnit ReadUnit(BinaryReader reader, IEnumerable<ModelSector> sectors, IEnumerable<ModelFaction> factions, IEnumerable<ModelUnit> units)
        {
            if ((*(0x3B0A374) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = sectors;
                x20 = this;
                x21 = 0x3b0a000;
                x22 = factions;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<>c__DisplayClass102_0));
                x24 = sectors;
                x3 = factions;
                x4 = units;
                goto L_1E490D0;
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
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<>c__DisplayClass102_0.<ReadUnit>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<>c__DisplayClass102_0.<ReadUnit>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<>c__DisplayClass102_0));
            IL2CPP_RUNTIME_CLASS_INIT("loading unit {0}" /* string literal */);
            *(0x3B0A374) = 1;
            x21 = 0x3b0a000;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<>c__DisplayClass102_0));
            L_1E490D0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E494A4;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<>c__DisplayClass102_0.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
            if (x0 == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
                goto L_1E494A4;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnit.ctor(x0);
            if (reader == 0) {
                x21 = x0;
                goto L_1E494A4;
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
                goto L_1E4918C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = x0;
            x23 = x0;
            x25 = t3;
            x26 = typevar(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass);
            x27 = &slot(typeof(System.Enum));
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            L_1E4918C:
            t4 = System.Type.GetTypeFromHandle(x26);
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0EA88(MEM64(x28));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = t4;
                x27 = x0;
                goto L_1E491C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = t4;
            x27 = x0;
            L_1E491C8:
            t5 = System.Enum.IsDefined(x26, x27);
            if ((t5 & 1) == 0) goto L_1E494A8;
            MEM32(x21 + 0x18) = x25;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x23 + 0x10) = t6;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelSector, bool>));
            if (x0 == 0) goto L_1E494A4;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<>c__DisplayClass102_0.<ReadUnit>b__0()));
            t7 = System.Linq.Enumerable.FirstOrDefault<object>(sectors, x0);
            MEM64(x21 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t7);
            if (((MEM32(x23 + 0x10) >> 31) & 1) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1E492B4;
            }
            if (MEM64((x21 + 0x20)) != 0) {
                x26 = &slot("loading unit {0}" /* string literal */);
                x27 = &slot(typeof(int));
                x28 = &slot(typeof(System.Func<ModelFaction, bool>));
                goto L_1E492B4;
            }
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("loading unit {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownSectorMessage(MEM32(x23 + 0x10), t8);
            x26 = &slot("loading unit {0}" /* string literal */);
            x27 = &slot(typeof(int));
            x28 = &slot(typeof(System.Func<ModelFaction, bool>));
            L_1E492B4:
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
            if (x0 == 0) goto L_1E494A4;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<>c__DisplayClass102_0.<ReadUnit>b__1()));
            t10 = System.Linq.Enumerable.FirstOrDefault<object>(factions, x0);
            MEM64(x21 + 0x40) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), t10);
            if (((MEM32(x23 + 0x14) >> 31) & 1) != 0) goto L_1E49390;
            if (MEM64((x21 + 0x40)) != 0) goto L_1E49390;
            local_c = MEM32(x21 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t11 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(MEM32(x23 + 0x14), t11);
            L_1E49390:
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t12 & 1) == 0) goto L_1E493BC;
            t13 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitCargoData(t12, reader);
            MEM64(x21 + 0x48) = t13;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), t13);
            L_1E493BC:
            t14 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t14 & 1) == 0) goto L_1E493E8;
            t15 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitDebrisData(t14, reader);
            MEM64(x21 + 0x50) = t15;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t15);
            L_1E493E8:
            t16 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t16 & 1) == 0) goto L_1E49414;
            t17 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitAsteroidData(t16, reader);
            MEM64(x21 + 0x68) = t17;
            IL2CPP_WRITE_BARRIER((x21 + 0x68), t17);
            L_1E49414:
            t18 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t18 & 1) == 0) goto L_1E49440;
            t19 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadShipTrader(t18, reader);
            MEM64(x21 + 0x58) = t19;
            IL2CPP_WRITE_BARRIER((x21 + 0x58), t19);
            L_1E49440:
            t20 = Pixelfactor.IP.SavedGames.V2.Model.Helpers.UnitHelper.IsProjectile(MEM32(x21 + 0x18));
            if ((t20 & 1) == 0) goto L_1E49480;
            t21 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t21 & 1) == 0) goto L_1E49480;
            t22 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnitProjectileData(this, reader);
            MEM64(x21 + 0x60) = t22;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t22);
            L_1E49480:
            return x21;
            L_1E494A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E494A8:
            local_c = MEM32(x21 + 0x18);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unrecognised unit class {0}" /* string literal */);
            t23 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t23);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadUnit()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E49898 Offset: 0x1E49898
        private ModelUnitProjectileData ReadUnitProjectileData(BinaryReader reader)
        {
            if ((*(0x3B0A375) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
                goto L_1E498D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            *(0x3B0A375) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            L_1E498D4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E49990;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, this.unitsById);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (reader == 0) goto L_1E49990;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = f0;
            t5 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadDamageType(reader);
            MEM64(x0 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t5);
            return x0;
            L_1E49990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E49728 Offset: 0x1E49728
        private ModelUnitShipTraderData ReadShipTrader(BinaryReader reader)
        {
            if ((*(0x3B0A376) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
                goto L_1E4977C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            *(0x3B0A376) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            L_1E4977C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E49894;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData.ctor(x0);
            if (reader == 0) goto L_1E49894;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x20 = x0;
                goto L_1E4987C;
            }
            x20 = x0;
            x21 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelUnitShipTraderItem>.Add()));
            L_1E497C8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E49894;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t3;
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E49894;
            }
            MEM32(MEM64(x20 + 0x10) + 0x1C) = (MEM32(MEM64(x20 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1E49894;
            }
            if (MEM64(MEM64(x20 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x10);
                x22 = x0;
                x9 = MEM64(x24);
                goto L_1E49860;
            }
            MEM32(MEM64(x20 + 0x10) + 0x18) = (MEM64(MEM64(x20 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x10) + 0x10) + MEM64(MEM64(x20 + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E49874;
            L_1E49860:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_1E49874:
            if (MEM64(MEM64(x20 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E497C8;
            }
            L_1E4987C:
            return x20;
            L_1E49894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E496AC Offset: 0x1E496AC
        private ModelUnitAsteroidData ReadUnitAsteroidData(BinaryReader reader)
        {
            if ((*(0x3B0A377) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
                goto L_1E496E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            *(0x3B0A377) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            L_1E496E0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E49724;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData.ctor(x0);
            if (reader == 0) goto L_1E49724;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            return x0;
            L_1E49724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E495E8 Offset: 0x1E495E8
        private ModelUnitDebrisData ReadUnitDebrisData(BinaryReader reader)
        {
            if ((*(0x3B0A378) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
                goto L_1E4961C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            *(0x3B0A378) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            L_1E4961C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E496A8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData.ctor(x0);
            if (reader == 0) goto L_1E496A8;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x14) = (t2 & 1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = f0;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t4;
            return x0;
            L_1E496A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E49524 Offset: 0x1E49524
        private ModelUnitCargoData ReadUnitCargoData(BinaryReader reader)
        {
            if ((*(0x3B0A379) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
                goto L_1E49558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            *(0x3B0A379) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            L_1E49558:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E495E4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData.ctor(x0);
            if (reader == 0) goto L_1E495E4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t3 & 1);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = f0;
            return x0;
            L_1E495E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E40624 Offset: 0x1E40624
        private IEnumerable<ModelFaction> ReadFactions(BinaryReader reader)
        {
            if ((*(0x3B0A37A) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadFactions>d__108));
                goto L_1E40660;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadFactions>d__108));
            *(0x3B0A37A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadFactions>d__108));
            L_1E40660:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E406B0;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadFactions>d__108.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E406B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E406B4 Offset: 0x1E406B4
        private void ReadAllFactionAvatarProfileIds(BinaryReader reader)
        {
            local_8 = this;
            if ((*(0x3B0A37B) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E40710;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<byte>));
            *(0x3B0A37B) = 1;
            L_1E40710:
            if (reader == 0) goto L_1E40858;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E40838;
            x21 = t1;
            x26 = 0;
            x27 = &slot(typeof(System.Collections.Generic.List<byte>));
            x28 = &slot(methodof(System.Collections.Generic.List<byte>..ctor()));
            L_1E40750:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (t1 == 1) goto L_1E4082C;
            x20 = (t3 & 0xff);
            x22 = t2;
            x23 = (t2 + 0x100);
            L_1E40784:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1D8))(reader, MEM64(MEM64(reader) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1E40824;
            if (MEM64(x23) != 0) {
                x0 = MEM64(x23);
                x24 = t4;
                goto L_1E407D4;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1E40858;
            System.Collections.Generic.List<byte>.ctor(x0);
            MEM64(x23) = x0;
            IL2CPP_WRITE_BARRIER(x23, x0);
            if (MEM64(x23) == 0) {
                x0 = MEM64(x23);
                goto L_1E40858;
            }
            x0 = MEM64(x23);
            x24 = t4;
            L_1E407D4:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1E40858;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = local_b0;
                goto L_1E40810;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM8((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x24;
            goto L_1E40824;
            L_1E40810:
            System.Collections.Generic.List<byte>.AddWithResize(x0, x24);
            L_1E40824:
            if (MEM64(x0 + 0x18) != MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x20 = (x20 - 1);
                goto L_1E40784;
            }
            L_1E4082C:
            if ((x26 + 1) != x21) {
                x26 = (x26 + 1);
                goto L_1E40750;
            }
            L_1E40838:
            return;
            L_1E40858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E40594 Offset: 0x1E40594
        private IEnumerable<ModelSector> ReadSectors(BinaryReader reader)
        {
            if ((*(0x3B0A37C) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadSectors>d__110));
                goto L_1E405D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadSectors>d__110));
            *(0x3B0A37C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadSectors>d__110));
            L_1E405D0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E40620;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadSectors>d__110.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E40620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4085C Offset: 0x1E4085C
        private IEnumerable<ModelSectorPatrolPath> ReadPatrolPaths(BinaryReader reader)
        {
            if ((*(0x3B0A37D) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadPatrolPaths>d__111));
                goto L_1E40898;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadPatrolPaths>d__111));
            *(0x3B0A37D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadPatrolPaths>d__111));
            L_1E40898:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E408E8;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadPatrolPaths>d__111.ctor(x0, -2);
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x30) = reader;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), reader);
            return x0;
            L_1E408E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E408EC Offset: 0x1E408EC
        private void ReadAllFactionRelations(BinaryReader reader)
        {
            if ((*(0x3B0A37E) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E40930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relations" /* string literal */);
            *(0x3B0A37E) = 1;
            L_1E40930:
            if (reader == 0) goto L_1E409E4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E409D0;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x25 = &slot("loading faction relations" /* string literal */);
            L_1E40964:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionRelationData(this, reader, t2);
            t4 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            if (t4 == 0) {
                x22 = t2;
                goto L_1E409B8;
            }
            MEM64(t4 + 0xC0) = t3;
            IL2CPP_WRITE_BARRIER((t4 + 0xC0), t3);
            goto L_1E409C8;
            L_1E409B8:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x22, MEM64(x25));
            L_1E409C8:
            if (t1 != 1) {
                x21 = (x21 - 1);
                goto L_1E40964;
            }
            L_1E409D0:
            return;
            L_1E409E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E409E8 Offset: 0x1E409E8
        private void ReadAllFactionRecentDamageReceived(BinaryReader reader)
        {
            if ((*(0x3B0A37F) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E40A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem));
            *(0x3B0A37F) = 1;
            L_1E40A38:
            if (reader == 0) goto L_1E40BA4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            local_c = t1;
            if (t1 < 1) goto L_1E40B84;
            x21 = &slot(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            x28 = 0;
            L_1E40A70:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) goto L_1E40B74;
            x22 = t2;
            x23 = t3;
            L_1E40AA4:
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, this.factionsById);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1E40B6C;
            if (t4 == 0) goto L_1E40B6C;
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1E40BA4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem.ctor(x0);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            MEM32((x0 + 0x10) + 0x8) = f0;
            if (MEM64(x22 + 0xC8) == 0) goto L_1E40BA4;
            MEM32(MEM64(x22 + 0xC8) + 0x1C) = (MEM32(MEM64(x22 + 0xC8) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0xC8) + 0x10) == 0) goto L_1E40BA4;
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x24 = MEM64(x22 + 0xC8);
                x25 = x0;
                x9 = MEM64(x21);
                goto L_1E40B54;
            }
            MEM32(MEM64(x22 + 0xC8) + 0x18) = (MEM64(MEM64(x22 + 0xC8) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0xC8) + 0x10) + MEM64(MEM64(x22 + 0xC8) + 0x18)) + 0x20), x0);
            goto L_1E40B6C;
            L_1E40B54:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1E40B6C:
            if (MEM64(MEM64(x22 + 0xC8) + 0x18) != MEM32(MEM64(MEM64(x22 + 0xC8) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E40AA4;
            }
            L_1E40B74:
            if ((x28 + 1) != t1) {
                x28 = (x28 + 1);
                goto L_1E40A70;
            }
            L_1E40B84:
            return;
            L_1E40BA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E49994 Offset: 0x1E49994
        private ModelFactionRelationData ReadFactionRelationData(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A380) & 1) != 0) {
                x1 = reader;
                x19 = factionId;
                x2 = factionId;
                x20 = reader;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
                goto L_1E499E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            *(0x3B0A380) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData));
            L_1E499E4:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E49AC4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationData.ctor(x0);
            if (reader == 0) goto L_1E49AC4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x22 = x0;
                goto L_1E49AAC;
            }
            x22 = x0;
            x23 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            L_1E49A28:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionRelationDataItem(this, reader, factionId);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E49AC4;
            }
            if (MEM64(t2 + 0x10) == 0) goto L_1E49AA4;
            if (MEM64(x22 + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1E49AC4;
            }
            MEM32(MEM64(x22 + 0x10) + 0x1C) = (MEM32(MEM64(x22 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x22 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                goto L_1E49AC4;
            }
            if (MEM64(MEM64(x22 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x22 + 0x10);
                x1 = t2;
                x9 = MEM64(x24);
                goto L_1E49A94;
            }
            MEM32(MEM64(x22 + 0x10) + 0x18) = (MEM64(MEM64(x22 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22 + 0x10) + 0x10) + MEM64(MEM64(x22 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E49AA4;
            L_1E49A94:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E49AA4:
            if (MEM64(MEM64(x22 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x22 + 0x10) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E49A28;
            }
            L_1E49AAC:
            return x22;
            L_1E49AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E49AC8 Offset: 0x1E49AC8
        private ModelFactionRelationDataItem ReadFactionRelationDataItem(BinaryReader reader, int factionId)
        {
            if ((*(0x3B0A381) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x2 = factionId;
                x21 = factionId;
                x22 = this;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
                goto L_1E49B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            IL2CPP_RUNTIME_CLASS_INIT("loading faction relation data for faction {0}" /* string literal */);
            *(0x3B0A381) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            L_1E49B30:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E49C58;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem.ctor(x0);
            if (reader == 0) goto L_1E49C58;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) != 0) {
                x20 = x0;
                goto L_1E49BE0;
            }
            local_c = factionId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("loading faction relation data for faction {0}" /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(t1, t3);
            x20 = x0;
            L_1E49BE0:
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x18) = (t4 & 1);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x19) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x1C) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x20) = f0;
            return x20;
            L_1E49C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E40BA8 Offset: 0x1E40BA8
        private void ReadAllFactionOpinions(BinaryReader reader)
        {
            if ((*(0x3B0A382) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                x20 = this;
                goto L_1E40C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            IL2CPP_RUNTIME_CLASS_INIT("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("loading faction opinions" /* string literal */);
            *(0x3B0A382) = 1;
            L_1E40C38:
            if (reader == 0) goto L_1E40E8C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_1E40E68;
            x21 = t1;
            x27 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            x28 = &slot("loading faction opinions" /* string literal */);
            L_1E40C74:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x238))(reader, MEM64(MEM64(reader) + 0x240), x2, x3, x4, x5, x6, x7);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t2);
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t3);
            if (t6 == 0) {
                x25 = t2;
                goto L_1E40DB0;
            }
            if (t7 == t6) {
                x25 = t2;
                goto L_1E40DBC;
            }
            if (MEM64(t6 + 0xD0) == 0) {
                f8 = f0;
                x22 = t3;
                x23 = t5;
                x24 = t7;
                x26 = (t6 + 0xD0);
                goto L_1E40DFC;
            }
            if (t7 == 0) {
                x22 = t3;
                goto L_1E40E30;
            }
            f8 = f0;
            x0 = t7;
            x23 = t5;
            x24 = t7;
            x26 = (t6 + 0xD0);
            L_1E40D1C:
            if (MEM64(x26) == 0) goto L_1E40E8C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            if (x0 == 0) goto L_1E40E8C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem.ctor(x0);
            MEM64(x0 + 0x10) = x24;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x24);
            MEM32((x0 + 0x10) + 0x8) = f8;
            MEM64((x0 + 0x10) + 0x10) = (float)(x23);
            if (MEM64(MEM64(x26) + 0x10) == 0) goto L_1E40E8C;
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x26) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) == 0) goto L_1E40E8C;
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x22 = MEM64(MEM64(x26) + 0x10);
                x25 = x0;
                x9 = local_b0;
                goto L_1E40E4C;
            }
            MEM32(MEM64(MEM64(x26) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x26) + 0x10) + 0x18)) + 0x20), x0);
            goto L_1E40E40;
            L_1E40DB0:
            x0 = x25;
            x1 = MEM64(x28);
            goto L_1E40E38;
            L_1E40DBC:
            local_c = x25;
            il2cpp_helper_0xB0EA88(typeof(int));
            t8 = System.String.Format("Faction opinion for faction {0} is referencing itself. Item will not be loaded." /* string literal */, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t8);
            goto L_1E40E40;
            L_1E40DFC:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData));
            if (x0 == 0) goto L_1E40E8C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionData.ctor(x0);
            MEM64(x26) = x0;
            IL2CPP_WRITE_BARRIER(x26, x0);
            if (x24 != 0) goto L_1E40D1C;
            L_1E40E30:
            x0 = x22;
            x1 = MEM64(x28);
            L_1E40E38:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.UnknownFactionMessage(x0, x1);
            L_1E40E40:
            if (MEM64(MEM64(MEM64(x26) + 0x10) + 0x18) != MEM32(MEM64(MEM64(MEM64(x26) + 0x10) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E40C74;
            }
            goto L_1E40E68;
            L_1E40E4C:
            System.Collections.Generic.List<object>.AddWithResize(x22, x25);
            goto L_1E40E40;
            L_1E40E68:
            return;
            L_1E40E8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E49C5C Offset: 0x1E49C5C
        private ModelSector ReadSector(BinaryReader reader)
        {
            if ((*(0x3B0A383) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
                goto L_1E49C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            *(0x3B0A383) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            L_1E49C90:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E49DF8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSector.ctor(x0);
            if (reader == 0) goto L_1E49DF8;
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
            L_1E49DF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E49DFC Offset: 0x1E49DFC
        private ModelFaction ReadFaction(BinaryReader reader)
        {
            if ((*(0x3B0A384) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
                goto L_1E49E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            *(0x3B0A384) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            L_1E49E54:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E4A284;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFaction.ctor(x0);
            if (reader == 0) goto L_1E4A284;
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
                goto L_1E4A17C;
            }
            t31 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionCustomSettings(t30, reader);
            MEM64(x0 + 0xA0) = t31;
            IL2CPP_WRITE_BARRIER((x0 + 0xA0), t31);
            x21 = x0;
            L_1E4A17C:
            t32 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t32 & 1) == 0) goto L_1E4A1AC;
            t33 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionStats(this, reader);
            MEM64(x21 + 0xA8) = t33;
            IL2CPP_WRITE_BARRIER((x21 + 0xA8), t33);
            L_1E4A1AC:
            t34 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t34 < 1) goto L_1E4A26C;
            x22 = t34;
            x23 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1E4A1DC:
            t35 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t36 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, t35);
            if (MEM64(x21 + 0xB0) == 0) {
                x0 = t36;
                goto L_1E4A284;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x1C) = (MEM32(MEM64(x21 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0xB0) + 0x10) == 0) {
                x0 = t36;
                goto L_1E4A284;
            }
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x1 = t36;
                x10 = MEM64(x24);
                x8 = MEM64(x21 + 0xB0);
                goto L_1E4A250;
            }
            MEM32(MEM64(x21 + 0xB0) + 0x18) = (MEM64(MEM64(x21 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20) = t36;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0xB0) + 0x10) + MEM64(MEM64(x21 + 0xB0) + 0x18)) + 0x20), t36);
            goto L_1E4A264;
            L_1E4A250:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E4A264:
            if (MEM64(MEM64(x21 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x21 + 0xB0) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_1E4A1DC;
            }
            L_1E4A26C:
            return x21;
            L_1E4A284:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4A288 Offset: 0x1E4A288
        private ModelFactionCustomSettings ReadFactionCustomSettings(BinaryReader reader)
        {
            if ((*(0x3B0A385) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
                goto L_1E4A2BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            *(0x3B0A385) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            L_1E4A2BC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E4A528;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings.ctor(x0);
            if (reader == 0) goto L_1E4A528;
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
            L_1E4A528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4A52C Offset: 0x1E4A52C
        private ModelFactionStats ReadFactionStats(BinaryReader reader)
        {
            if ((*(0x3B0A386) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
                goto L_1E4A560;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            *(0x3B0A386) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            L_1E4A560:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E4A604;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats.ctor(x0);
            if (reader == 0) goto L_1E4A604;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionStatsUnitCounts(t1, reader);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            t3 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadFactionStatsUnitCounts(x0, reader);
            MEM64(x0 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x28) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x2C) = t5;
            return x0;
            L_1E4A604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4A608 Offset: 0x1E4A608
        private Dictionary<ModelUnitClass, int> ReadFactionStatsUnitCounts(BinaryReader reader)
        {
            if ((*(0x3B0A387) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = reader;
                goto L_1E4A650;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            *(0x3B0A387) = 1;
            L_1E4A650:
            if (reader == 0) goto L_1E4A704;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, int>));
            if (x0 == 0) goto L_1E4A704;
            System.Collections.Generic.Dictionary<Int32Enum, int>.ctor(x0);
            if (t1 < 1) {
                x21 = x0;
                goto L_1E4A6F0;
            }
            x20 = t1;
            x21 = x0;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, int>.Add()));
            L_1E4A6A8:
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            System.Collections.Generic.Dictionary<Int32Enum, int>.Add(x21, t2, t3);
            if (t1 != 1) {
                x20 = (x20 - 1);
                goto L_1E4A6A8;
            }
            L_1E4A6F0:
            return x21;
            L_1E4A704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4A708 Offset: 0x1E4A708
        private ModelSectorPatrolPath ReadPatrolPath(BinaryReader reader)
        {
            if ((*(0x3B0A388) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
                goto L_1E4A760;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            *(0x3B0A388) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            L_1E4A760:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E4A8C8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath.ctor(x0);
            if (reader == 0) goto L_1E4A8C8;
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
                goto L_1E4A8B0;
            }
            x20 = x0;
            x21 = t4;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelSectorPatrolPathNode>.Add()));
            L_1E4A800:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E4A8C8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode.ctor(x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x1C) = t5;
            if (MEM64(x20 + 0x28) == 0) {
                x0 = t5;
                goto L_1E4A8C8;
            }
            MEM32(MEM64(x20 + 0x28) + 0x1C) = (MEM32(MEM64(x20 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x28) + 0x10) == 0) {
                x0 = t5;
                goto L_1E4A8C8;
            }
            if (MEM64(MEM64(x20 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x22 = MEM64(x20 + 0x28);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_1E4A890;
            }
            MEM32(MEM64(x20 + 0x28) + 0x18) = (MEM64(MEM64(x20 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20), x0);
            goto L_1E4A8A8;
            L_1E4A890:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            L_1E4A8A8:
            if (MEM64(MEM64(x20 + 0x28) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E4A800;
            }
            L_1E4A8B0:
            return x20;
            L_1E4A8C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4A8CC Offset: 0x1E4A8CC
        public ModelMission ReadMission(BinaryReader reader, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets)
        {
            if ((*(0x3B0A389) & 1) != 0) {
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
                goto L_1E4A97C;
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
            *(0x3B0A389) = 1;
            x20 = 0x3b0a000;
            L_1E4A97C:
            if (reader == 0) goto L_1E4B004;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.CreateMissionFromMissionType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x20 = t2;
                goto L_1E4B004;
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
                goto L_1E4ABE4;
            }
            x20 = t2;
            x26 = t18;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionStage>.Add()));
            L_1E4AB54:
            t19 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadMissionStage(reader);
            if (MEM64(x20 + 0x60) == 0) {
                x0 = t19;
                goto L_1E4B004;
            }
            MEM32(MEM64(x20 + 0x60) + 0x1C) = (MEM32(MEM64(x20 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x60) + 0x10) == 0) {
                x0 = t19;
                goto L_1E4B004;
            }
            if (MEM64(MEM64(x20 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t19;
                x8 = MEM64(x20 + 0x60);
                goto L_1E4ABB0;
            }
            MEM32(MEM64(x20 + 0x60) + 0x18) = (MEM64(MEM64(x20 + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20) = t19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20), t19);
            if (t19 != 0) {
                x27 = t19;
                goto L_1E4ABCC;
            }
            goto L_1E4B004;
            L_1E4ABB0:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1E4B004;
            L_1E4ABCC:
            MEM64(x27 + 0x10) = x20;
            IL2CPP_WRITE_BARRIER((x27 + 0x10), x20);
            if (MEM64(MEM64(x20 + 0x60) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1E4AB54;
            }
            L_1E4ABE4:
            t20 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t20 < 1) goto L_1E4ACAC;
            x26 = t20;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            L_1E4AC14:
            t21 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadMissionObjective(reader);
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t21;
                goto L_1E4B004;
            }
            MEM32(MEM64(x20 + 0x58) + 0x1C) = (MEM32(MEM64(x20 + 0x58) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x58) + 0x10) == 0) {
                x0 = t21;
                goto L_1E4B004;
            }
            if (MEM64(MEM64(x20 + 0x58) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x27 = t21;
                x8 = MEM64(x20 + 0x58);
                goto L_1E4AC70;
            }
            MEM32(MEM64(x20 + 0x58) + 0x18) = (MEM64(MEM64(x20 + 0x58) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20) = t21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x58) + 0x10) + MEM64(MEM64(x20 + 0x58) + 0x18)) + 0x20), t21);
            if (t21 != 0) {
                x27 = t21;
                goto L_1E4AC8C;
            }
            goto L_1E4B004;
            L_1E4AC70:
            System.Collections.Generic.List<object>.AddWithResize(x8, x27);
            if (x27 == 0) goto L_1E4B004;
            L_1E4AC8C:
            if (this.missionObjectivesById == 0) {
                x0 = this.missionObjectivesById;
                goto L_1E4B004;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionObjectivesById, MEM32(x27 + 0x10), x27);
            if (MEM64(MEM64(x20 + 0x58) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x58) + 0x10) + 0x18)) {
                x26 = (x26 - 1);
                goto L_1E4AC14;
            }
            L_1E4ACAC:
            t22 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x178))(x20, MEM64(MEM64(x20) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t22 - 1) > 3) goto L_1E4AFE4;
            goto (0x1e4ace0 + MEM8(0x2b41cce[(t22 - 1)])); // indirect jump / switch
            L_1E4AFE4:
            return x20;
            L_1E4B004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1E4B0C8 Offset: 0x1E4B0C8
        private static ModelMissionObjective ReadMissionObjective(BinaryReader reader)
        {
            if ((*(0x3B0A38A) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
                goto L_1E4B0FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            *(0x3B0A38A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            L_1E4B0FC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E4B218;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective.ctor(x0);
            if (reader == 0) goto L_1E4B218;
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
            L_1E4B218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4B010 Offset: 0x1E4B010
        private static ModelMissionStage ReadMissionStage(BinaryReader reader)
        {
            if ((*(0x3B0A38B) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
                goto L_1E4B044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            *(0x3B0A38B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            L_1E4B044:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E4B0C4;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage.ctor(x0);
            if (reader == 0) goto L_1E4B0C4;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x18) = (t1 & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x28) = (t3 & 1);
            return x0;
            L_1E4B0C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4B21C Offset: 0x1E4B21C
        private static JobType GetJobTypeFromJobDataId(JobDataIds jobDataId)
        {
            if (jobDataId > 0x64) {
                x0 = jobDataId;
                goto L_1E4B238;
            }
            if (jobDataId == 0) goto L_1E4B250;
            if (jobDataId != 0x64) goto L_1E4B260;
            return 1;
            L_1E4B238:
            if (x0 == 0x96) goto L_1E4B258;
            if (x0 != 0xc8) goto L_1E4B260;
            return 3;
            L_1E4B250:
            return 2;
            L_1E4B258:
            return 4;
            L_1E4B260:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.GetJobTypeFromJobDataId()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E4787C Offset: 0x1E4787C
        public static ModelFleetOrderCollection ReadOrders(BinaryReader reader, int fleetId, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths, Dictionary<int, ModelPerson> people, Dictionary<int, ModelPassengerGroup> passengerGroups)
        {
            local_34 = fleetId;
            if ((*(0x3B0A38C) & 1) != 0) {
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
                goto L_1E4791C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} contains an invalid order index {1}" /* string literal */);
            *(0x3B0A38C) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection));
            L_1E4791C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E47BD0;
            local_20 = factions;
            Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ModelFleetOrderCollection.ctor(x0);
            if (reader == 0) goto L_1E47BD0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) {
                x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
                x27 = x0;
                goto L_1E479E4;
            }
            x24 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            x27 = x0;
            x28 = t1;
            L_1E47964:
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x27 + 0x10) == 0) {
                x0 = t2;
                goto L_1E47BD0;
            }
            MEM32(MEM64(x27 + 0x10) + 0x1C) = (MEM32(MEM64(x27 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x27 + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_1E47BD0;
            }
            if (MEM64(MEM64(x27 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x1 = t2;
                x10 = MEM64(x24);
                x8 = MEM64(x27 + 0x10);
                goto L_1E479C8;
            }
            MEM32(MEM64(x27 + 0x10) + 0x18) = (MEM64(MEM64(x27 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x27 + 0x10) + 0x10) + MEM64(MEM64(x27 + 0x10) + 0x18)) + 0x20), t2);
            goto L_1E479DC;
            L_1E479C8:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E479DC:
            if (MEM64(MEM64(x27 + 0x10) + 0x18) != MEM32(MEM64(MEM64(x27 + 0x10) + 0x10) + 0x18)) {
                x28 = (x28 - 1);
                goto L_1E47964;
            }
            L_1E479E4:
            local_28 = people;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t3 < 1) {
                x8 = MEM64(reader);
                goto L_1E47B18;
            }
            x25 = &slot(typeof(int));
            x28 = t3;
            x8 = MEM64(reader);
            L_1E47A14:
            t4 = INDIRECT_CALL(MEM64(x8 + 0x228))(reader, MEM64(x8 + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t4 >> 31) & 1) != 0) {
                x23 = t4;
                goto L_1E47AA0;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                goto L_1E47BD0;
            }
            if (t4 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x23 = t4;
                goto L_1E47AA0;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t4);
            if (x29 == 0) {
                x0 = t5;
                goto L_1E47BD0;
            }
            local_b1c = (local_b1c + 1);
            if (local_b10 == 0) {
                x0 = t5;
                goto L_1E47BD0;
            }
            if (local_b18 >= MEM32(local_b10 + 0x18)) {
                x1 = t5;
                x9 = MEM64(x24);
                goto L_1E47B00;
            }
            local_b18 = (local_b18 + 1);
            MEM64((local_b10 + local_b18) + 0x20) = t5;
            IL2CPP_WRITE_BARRIER(((local_b10 + local_b18) + 0x20), t5);
            goto L_1E47AF0;
            L_1E47AA0:
            local_3c = fleetId;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            local_38 = x23;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t6 = System.String.Format("Fleet {0} contains an invalid order index {1}" /* string literal */, x29, x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t6);
            L_1E47AF0:
            if (local_b18 != MEM32(local_b10 + 0x18)) {
                x28 = (x28 - 1);
                x8 = MEM64(reader);
                goto L_1E47A14;
            }
            x8 = MEM64(reader);
            goto L_1E47B18;
            L_1E47B00:
            System.Collections.Generic.List<object>.AddWithResize(x29, x1);
            goto L_1E47AF0;
            L_1E47B18:
            t7 = INDIRECT_CALL(MEM64(x8 + 0x1C8))(reader, MEM64(x8 + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_1E47BAC;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t8 >> 31) & 1) != 0) {
                x28 = t8;
                goto L_1E47BD4;
            }
            if (MEM64(x27 + 0x10) == 0) {
                x0 = MEM64(x27 + 0x10);
                x28 = t8;
                goto L_1E47BD0;
            }
            if (t8 >= MEM32(MEM64(x27 + 0x10) + 0x18)) {
                x28 = t8;
                goto L_1E47BD4;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(x27 + 0x10), t8);
            local_0 = x24;
            local_8 = x23;
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadActiveOrder(reader, t9, fleetId, factions, sectors, units, fleets, patrolPaths);
            MEM64(x27 + 0x20) = t10;
            IL2CPP_WRITE_BARRIER((x27 + 0x20), t10);
            L_1E47BAC:
            return x27;
            L_1E47BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E47BD4:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadOrders()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E4C3F0 Offset: 0x1E4C3F0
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
                goto L_1E4C4A8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(fleetOrder) + 0x178))(fleetOrder, MEM64(MEM64(fleetOrder) + 0x180), fleetId, factions, sectors, units, fleets, patrolPaths);
            local_8 = x27;
            local_10 = 0;
            local_0 = x28;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.ActiveFleetOrderReader.ReadActiveFleetOrder(reader, t1, fleetId, factions, sectors, units, fleets, patrolPaths);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E4C4A8;
            }
            MEM64(t2 + 0x20) = fleetOrder;
            IL2CPP_WRITE_BARRIER((t2 + 0x20), fleetOrder);
            return t2;
            L_1E4C4A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4B2E0 Offset: 0x1E4B2E0
        public static ModelFleetOrder ReadOrder(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B0A38D) & 1) != 0) {
                x0 = reader;
                x1 = factions;
                x19 = 0x3b0a000;
                x2 = sectors;
                x20 = reader;
                x3 = units;
                x4 = fleets;
                x5 = patrolPaths;
                goto L_1E4B4D0;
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
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitOrder));
            *(0x3B0A38D) = 1;
            x19 = 0x3b0a000;
            L_1E4B4D0:
            if (reader == 0) goto L_1E4C354;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.CreateFleetOrderFromType.Create(t1);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                x19 = t2;
                goto L_1E4C354;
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
            if ((t13 - 1) > 0x24) {
                x19 = t2;
                goto L_1E4C358;
            }
            goto (0x1e4b634 + MEM16(0x2b41cd2[(t13 - 1)])); // indirect jump / switch
            L_1E4C354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E4C358:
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
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadOrder()));
            il2cpp_helper_0xB0EA70(x0);
            il2cpp_helper_0xB0EE7C(t15);
        }

        // RVA: 0x1E4C4AC Offset: 0x1E4C4AC
        public static ModelFleetSpawner ReadFleetSpawner(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets, Dictionary<int, ModelPerson> people, Dictionary<int, ModelSectorPatrolPath> patrolPaths)
        {
            if ((*(0x3B0A38E) & 1) != 0) {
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
                goto L_1E4C524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            *(0x3B0A38E) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            L_1E4C524:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1E4C9EC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner.ctor(x0);
            if (reader == 0) goto L_1E4C9EC;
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
                goto L_1E4C860;
            }
            x24 = x0;
            x25 = t22;
            x27 = &slot(methodof(System.Collections.Generic.List<ModelUnitClass>.Add()));
            L_1E4C7E8:
            t23 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xA8) == 0) {
                x0 = t23;
                goto L_1E4C9EC;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x1C) = (MEM32(MEM64(x24 + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xA8) + 0x10) == 0) {
                x0 = t23;
                goto L_1E4C9EC;
            }
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x1 = t23;
                x26 = MEM64(x24 + 0xA8);
                x9 = MEM64(x27);
                goto L_1E4C844;
            }
            MEM32(MEM64(x24 + 0xA8) + 0x18) = (MEM64(MEM64(x24 + 0xA8) + 0x18) + 1);
            MEM32((MEM64(MEM64(x24 + 0xA8) + 0x10) + MEM64(MEM64(x24 + 0xA8) + 0x18)) + 0x20) = t23;
            goto L_1E4C858;
            L_1E4C844:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x26, x1);
            L_1E4C858:
            if (MEM64(MEM64(x24 + 0xA8) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xA8) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1E4C7E8;
            }
            L_1E4C860:
            t24 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t24 < 1) goto L_1E4C904;
            x25 = t24;
            x27 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            L_1E4C888:
            t25 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xB0) == 0) {
                x0 = t25;
                goto L_1E4C9EC;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x1C) = (MEM32(MEM64(x24 + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xB0) + 0x10) == 0) {
                x0 = t25;
                goto L_1E4C9EC;
            }
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x1 = t25;
                x26 = MEM64(x24 + 0xB0);
                x9 = MEM64(x27);
                goto L_1E4C8E8;
            }
            MEM32(MEM64(x24 + 0xB0) + 0x18) = (MEM64(MEM64(x24 + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20) = t25;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xB0) + 0x10) + MEM64(MEM64(x24 + 0xB0) + 0x18)) + 0x20), t25);
            goto L_1E4C8FC;
            L_1E4C8E8:
            System.Collections.Generic.List<object>.AddWithResize(x26, x1);
            L_1E4C8FC:
            if (MEM64(MEM64(x24 + 0xB0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xB0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1E4C888;
            }
            L_1E4C904:
            t26 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x24 + 0xB8) = t26;
            IL2CPP_WRITE_BARRIER((x24 + 0xB8), t26);
            t27 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t27 < 1) goto L_1E4C9D0;
            x25 = t27;
            x26 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            L_1E4C950:
            t28 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.ReadOrder(reader, x1, sectors, units, fleets, patrolPaths);
            if (MEM64(x24 + 0xC0) == 0) {
                x0 = t28;
                goto L_1E4C9EC;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x1C) = (MEM32(MEM64(x24 + 0xC0) + 0x1C) + 1);
            if (MEM64(MEM64(x24 + 0xC0) + 0x10) == 0) {
                x0 = t28;
                goto L_1E4C9EC;
            }
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) >= MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x1 = t28;
                x10 = MEM64(x26);
                x8 = MEM64(x24 + 0xC0);
                goto L_1E4C9B4;
            }
            MEM32(MEM64(x24 + 0xC0) + 0x18) = (MEM64(MEM64(x24 + 0xC0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20) = t28;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x24 + 0xC0) + 0x10) + MEM64(MEM64(x24 + 0xC0) + 0x18)) + 0x20), t28);
            goto L_1E4C9C8;
            L_1E4C9B4:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E4C9C8:
            if (MEM64(MEM64(x24 + 0xC0) + 0x18) != MEM32(MEM64(MEM64(x24 + 0xC0) + 0x10) + 0x18)) {
                x25 = (x25 - 1);
                goto L_1E4C950;
            }
            L_1E4C9D0:
            return x24;
            L_1E4C9EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4C9F0 Offset: 0x1E4C9F0
        public void .ctor()
        {
            if ((*(0x3B0A38F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader));
                goto L_1E4CB14;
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
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader));
            *(0x3B0A38F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader));
            L_1E4CB14:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E4CDA8;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.HeaderReader.ctor(x0);
            this.headerReader = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelUnit>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.unitsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSector>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x40);
            this.sectorsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFaction>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.factionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSectorPatrolPath>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.patrolPathsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPerson>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.peopleById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.passengerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFleet>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x200);
            this.fleetsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMission>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.missionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x14);
            this.missionObjectivesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>));
            if (x0 == 0) goto L_1E4CDA8;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.triggerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E4CDA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.SaveGameReader2051.<ReadMoons>d__44.ctor(x0, x1); // tail call
            return;
        }
    }
}
