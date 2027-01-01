// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking
// TypeDefIndex: 1532
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking
{
    public class PromotePilotsFromShipSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public bool IncludePlayerFaction; // 0x18
        public bool AutoCreateLeaderIfNone; // 0x19

        // ---- Methods ----

        // RVA: 0x20092D8 Offset: 0x20092D8
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B43B) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2009318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Promoting pilots..." /* string literal */);
            *(0x3B0B43B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2009318:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2009328;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2009328:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_2009360;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Promoting pilots..." /* string literal */);
                goto L_200934C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Promoting pilots..." /* string literal */);
            L_200934C:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_2009360:
        }

        // RVA: 0x2009378 Offset: 0x2009378
        public static void Seed(bool includePlayerFaction, bool autoCreateLeaderIfNone, bool updateDebugInfo)
        {
            if ((*(0x3B0B43C) & 1) != 0) {
                x1 = autoCreateLeaderIfNone;
                x19 = autoCreateLeaderIfNone;
                x2 = updateDebugInfo;
                x20 = includePlayerFaction;
                x21 = &slot(typeof(Pixelfactor.IP.PriorityQueue<Person, float>));
                x22 = updateDebugInfo;
                goto L_2009424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PilotRankingSystemRank>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Person, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<Person, float>));
            *(0x3B0B43C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.PriorityQueue<Person, float>));
            L_2009424:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2009610;
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(x0, 0x64);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2009468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2009468:
            if (*(0x3B067FB) != 0) goto L_2009488;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2009488:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_200949C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_200949C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2009610;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_2009610;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = (updateDebugInfo & 1);
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_20094F0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20095DC;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_2009604;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(x23);
            if ((t3 & 1) == 0) goto L_200951C;
            if ((includePlayerFaction & 1) == 0) {
                x0 = t3;
                goto L_20094F0;
            }
            L_200951C:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x1D0);
                goto L_2009530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = MEM64(x23 + 0x1D0);
            L_2009530:
            t4 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20094F0;
            }
            if (MEM64(x23 + 0x1D0) == 0) {
                x0 = t4;
                goto L_2009608;
            }
            if (MEM64(MEM64(x23 + 0x1D0) + 0x28) == 0) {
                x0 = t4;
                goto L_200960C;
            }
            if (MEM32(MEM64(MEM64(x23 + 0x1D0) + 0x28) + 0x18) < 1) {
                x0 = t4;
                goto L_20094F0;
            }
            if ((autoCreateLeaderIfNone & 1) == 0) goto L_20095C4;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x88);
                goto L_2009578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = MEM64(x23 + 0x88);
            L_2009578:
            t5 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t5 & 1) == 0) goto L_20095C4;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x1A0);
                goto L_20095A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = MEM64(x23 + 0x1A0);
            L_20095A0:
            t6 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t6 & 1) == 0) goto L_20095C4;
            if (MEM64(x23 + 0x1A0) == 0) {
                x0 = MEM64(x23 + 0x1A0);
                goto L_2009614;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TryCreateOrPickLeaderIfNone(MEM64(x23 + 0x1A0));
            L_20095C4:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.AssignRanksForFaction(x23, x21, x22, 0);
            goto L_20094F0;
            L_20095DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20095E8:
            return;
            L_2009604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2009608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200960C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2009610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2009614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200964C;
            L_200964C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2009680;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20095E8;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_2009680:
            x20 = 0;
            goto L_200968C;
            L_200968C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20096A4;
            _Unwind_Resume(x19);
            L_20096A4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2009F44 Offset: 0x2009F44
        public static void AssignRanksForFaction(Faction faction, bool updateDebugInfo)
        {
            if ((*(0x3B0B43D) & 1) != 0) {
                x1 = updateDebugInfo;
                x19 = faction;
                x20 = updateDebugInfo;
                x22 = &slot(typeof(Pixelfactor.IP.PriorityQueue<Person, float>));
                goto L_2009F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Person, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<Person, float>));
            *(0x3B0B43D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.PriorityQueue<Person, float>));
            L_2009F8C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2009FD0;
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(x0, 0x64);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.AssignRanksForFaction(faction, x0, (updateDebugInfo & 1), 0); // tail call
            return;
            L_2009FD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20096B0 Offset: 0x20096B0
        private static void AssignRanksForFaction(Faction faction, PriorityQueue<Person, float> personCache, bool updateDebugInfo, bool allowDemotions = False)
        {
            local_4 = updateDebugInfo;
            if ((*(0x3B0B43E) & 1) != 0) {
                x0 = faction;
                x1 = personCache;
                x2 = updateDebugInfo;
                x21 = faction;
                x23 = allowDemotions;
                x27 = personCache;
                x3 = allowDemotions;
                goto L_20097F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Person, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PilotRankingSystemRank>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PilotRankingSystemRank>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<Person, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Person, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Person, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Person, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Person, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c.<AssignRanksForFaction>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c));
            *(0x3B0B43E) = 1;
            L_20097F8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (faction == 0) goto L_2009DEC;
            if (MEM64(faction + 0x1D0) == 0) goto L_2009DEC;
            if (MEM64(MEM64(faction + 0x1D0) + 0x28) == 0) goto L_2009DEC;
            if (MEM32(MEM64(MEM64(faction + 0x1D0) + 0x28) + 0x18) != 1) goto L_200988C;
            if (MEM64(faction + 0x208) == 0) {
                x0 = MEM64(faction + 0x208);
                goto L_2009DEC;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(faction + 0x208));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            L_200984C:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20099A8;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_2009DF0;
            }
            if (*(0x3B0B0C0) != 0) {
                x0 = t2;
                goto L_200984C;
            }
            t3 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(0x3b0b000);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_200984C;
            }
            Pixelfactor.IP.Engine.Person.AssignFirstPilotRankIfNull(0x3b0b000);
            goto L_200984C;
            L_200988C:
            if (personCache == 0) goto L_2009DEC;
            Pixelfactor.IP.PriorityQueue<object, float>.Clear(personCache);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c);
                x19 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c));
                x22 = MEM64(x21 + 0x208);
                goto L_20098C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c);
            x19 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c));
            x22 = MEM64(x21 + 0x208);
            L_20098C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x24 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_200992C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Person, bool>));
                x24 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20098E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            x20 = &slot(typeof(System.Func<Person, bool>));
            x24 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_20098E8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2009DEC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.<>c.<AssignRanksForFaction>b__5_0()));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x8), x0);
            x24 = x0;
            x25 = MEM64(MEM64(x0 + 0xB8));
            L_200992C:
            t4 = System.Linq.Enumerable.Where<object>(x22, x24);
            t5 = System.Linq.Enumerable.Count<object>(t4);
            local_0 = t5;
            if (t4 == 0) {
                x0 = t5;
                x24 = t4;
                goto L_2009DEC;
            }
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Person>);
                x24 = t4;
                goto L_2009998;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<Person>);
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x24 = t4;
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_2009980:
            if (MEM64(x10 - 0x8) == x1) goto L_20099B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2009980;
            }
            L_2009998:
            il2cpp_helper_0xB00148(x24);
            goto L_20099C4;
            L_20099A8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            goto L_2009E44;
            L_20099B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20099C4:
            t6 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                x22 = &slot(typeof(System.IDisposable));
                x24 = t6;
                goto L_2009DF4;
            }
            x0 = t6;
            x19 = &slot(typeof(System.Collections.IEnumerator));
            x20 = &slot(typeof(System.Collections.Generic.IEnumerator<Person>));
            x22 = &slot(typeof(System.IDisposable));
            x24 = t6;
            x26 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Person, float>.Enqueue()));
            L_20099FC:
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = MEM64(x19);
                goto L_2009A2C;
            }
            x1 = MEM64(x19);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_2009A14:
            if (MEM64(x10 - 0x8) == x1) goto L_2009A3C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2009A14;
            }
            L_2009A2C:
            il2cpp_helper_0xB00148(x24);
            goto L_2009A48;
            L_2009A3C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2009A48:
            t7 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2009AD4;
            }
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_2009A88;
            }
            x0 = t7;
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_2009A70:
            if (MEM64(x10 - 0x8) == x1) goto L_2009A98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2009A70;
            }
            L_2009A88:
            il2cpp_helper_0xB00148(x24);
            goto L_2009AA4;
            L_2009A98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2009AA4:
            t8 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.GetPersonPriority(x21, t8);
            Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(personCache, t8, MEM64(x26));
            x25 = t8;
            goto L_20099FC;
            L_2009AD4:
            if (x24 == 0) {
                x19 = 9;
                x26 = 0;
                goto L_2009B38;
            }
            x19 = 9;
            x26 = 0;
            L_2009AE0:
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2009B10;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_2009AF8:
            if (MEM64(x10 - 0x8) == x1) goto L_2009B20;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2009AF8;
            }
            L_2009B10:
            il2cpp_helper_0xB00148(x24);
            goto L_2009B2C;
            L_2009B20:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2009B2C:
            t9 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            L_2009B38:
            if (x26 != 0) goto L_2009DF8;
            if (x19 == 9) goto L_2009B48;
            if (x19 != 0) goto L_2009E44;
            L_2009B48:
            if (MEM64(x21 + 0x1D0) == 0) goto L_2009DEC;
            if (MEM64(MEM64(x21 + 0x1D0) + 0x28) == 0) goto L_2009DEC;
            if (x19 < 0) goto L_2009E44;
            x22 = &slot(typeof(UnityEngine.Object));
            x24 = (MEM32(MEM64(MEM64(x21 + 0x1D0) + 0x28) + 0x18) - 1);
            x25 = (allowDemotions & 1);
            x28 = &slot(methodof(System.Collections.Generic.List<PilotRankingSystemRank>.get_Item()));
            x8 = MEM64(x21 + 0x1D0);
            L_2009B78:
            if (MEM64(x8 + 0x28) == 0) {
                x0 = MEM64(x8 + 0x28);
                goto L_2009DEC;
            }
            t10 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x28), x24);
            if (t10 == 0) {
                x0 = t10;
                goto L_2009DEC;
            }
            if (MEM32(t10 + 0x18) < 1) {
                x0 = t10;
                x8 = MEM32(personCache + 0x28);
                goto L_2009BAC;
            }
            x0 = t10;
            x8 = MEM32(personCache + 0x28);
            x9 = (t5 / MEM32(t10 + 0x18));
            goto L_2009BB0;
            L_2009BAC:
            x9 = x8;
            L_2009BB0:
            if ((x8 < ((x9 > MEM32(x0 + 0x1C) ? x9 : MEM32(x0 + 0x1C)) < MEM32(x0 + 0x20) ? (x9 > MEM32(x0 + 0x1C) ? x9 : MEM32(x0 + 0x1C)) : MEM32(x0 + 0x20)) ? x8 : ((x9 > MEM32(x0 + 0x1C) ? x9 : MEM32(x0 + 0x1C)) < MEM32(x0 + 0x20) ? (x9 > MEM32(x0 + 0x1C) ? x9 : MEM32(x0 + 0x1C)) : MEM32(x0 + 0x20))) < 1) goto L_2009DD8;
            x19 = (x8 < ((x9 > MEM32(x0 + 0x1C) ? x9 : MEM32(x0 + 0x1C)) < MEM32(x0 + 0x20) ? (x9 > MEM32(x0 + 0x1C) ? x9 : MEM32(x0 + 0x1C)) : MEM32(x0 + 0x20)) ? x8 : ((x9 > MEM32(x0 + 0x1C) ? x9 : MEM32(x0 + 0x1C)) < MEM32(x0 + 0x20) ? (x9 > MEM32(x0 + 0x1C) ? x9 : MEM32(x0 + 0x1C)) : MEM32(x0 + 0x20)));
            x20 = 0;
            L_2009BD8:
            t11 = Pixelfactor.IP.PriorityQueue<object, float>.Dequeue(personCache);
            if (t11 == 0) {
                x0 = t11;
                goto L_2009DEC;
            }
            if (local_b1d0 == 0) {
                x0 = t11;
                goto L_2009DEC;
            }
            if (MEM64(local_b1d0 + 0x28) == 0) {
                x0 = MEM64(local_b1d0 + 0x28);
                x27 = t11;
                goto L_2009DEC;
            }
            t12 = System.Collections.Generic.List<object>.get_Item(MEM64(local_b1d0 + 0x28), x24);
            if (t12 == 0) {
                x0 = t12;
                x23 = MEM64(t11 + 0x38);
                x27 = t11;
                goto L_2009DEC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = personCache;
                x23 = MEM64(t11 + 0x38);
                x26 = MEM64(t12 + 0x10);
                x27 = t11;
                goto L_2009C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = MEM64(t11 + 0x38);
            x26 = MEM64(t12 + 0x10);
            x27 = t11;
            L_2009C34:
            t13 = UnityEngine.Object.op_Inequality(x23, x26);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_2009DC8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2009C58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2009C58:
            t14 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_2009C74;
            }
            x0 = t14;
            x8 = 1;
            goto L_2009C8C;
            L_2009C74:
            if (x26 == 0) goto L_2009DEC;
            if (x23 == 0) goto L_2009DEC;
            x8 = (MEM32(x26 + 0x30) > MEM32(x23 + 0x30) ? 1 : 0);
            L_2009C8C:
            if ((x8 | x25) == 0) goto L_2009DC8;
            Pixelfactor.IP.Engine.Person.ChangeRank(x27, x26);
            if ((updateDebugInfo & 1) == 0) goto L_2009DC8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2009CBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2009CBC:
            t15 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_2009DC8;
            }
            if (x26 == 0) {
                x0 = t15;
                goto L_2009DEC;
            }
            if (x23 == 0) {
                x0 = t15;
                goto L_2009DEC;
            }
            if (MEM32(x26 + 0x30) <= MEM32(x23 + 0x30)) {
                x0 = t15;
                goto L_2009D58;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2009D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2009D00:
            if (*(0x3B067FB) != 0) goto L_2009D20;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            *(0x3B067FB) = 1;
            L_2009D20:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2009D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2009D34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2009DEC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_2009DEC;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x144) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x144) + 1);
            goto L_2009DC8;
            L_2009D58:
            if (MEM32(x26 + 0x30) >= MEM32(x23 + 0x30)) goto L_2009DC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2009D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2009D74:
            if (*(0x3B067FB) != 0) goto L_2009D94;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            *(0x3B067FB) = 1;
            L_2009D94:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2009DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2009DA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2009DEC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_2009DEC;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x148) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x148) + 1);
            L_2009DC8:
            if ((x20 + 1) < x19) {
                x20 = (x20 + 1);
                x27 = personCache;
                goto L_2009BD8;
            }
            L_2009DD8:
            if ((x20 + 1) < 0) goto L_2009E44;
            if (local_b1d0 != 0) {
                x24 = (x24 - 1);
                x8 = local_b1d0;
                goto L_2009B78;
            }
            x24 = (x24 - 1);
            L_2009DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2009DF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2009DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2009DF8:
            il2cpp_helper_0xAF5570(x26);
            goto L_2009E94;
            L_2009E44:
            return;
            L_2009E94:
            if (x1 != 1) {
                x25 = x0;
                goto L_2009EC0;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            if (x24 != 0) {
                x0 = t17;
                x19 = 0;
                x21 = x29;
                x25 = x0;
                x26 = MEM64(t16);
                goto L_2009AE0;
            }
            x0 = t17;
            x19 = 0;
            x21 = x29;
            x25 = x0;
            x26 = MEM64(t16);
            goto L_2009B38;
            L_2009EC0:
            if (x24 == 0) {
                x26 = 0;
                goto L_2009F20;
            }
            x26 = 0;
            L_2009EC8:
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2009EF8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_2009EE0:
            if (MEM64(x10 - 0x8) == x1) goto L_2009F08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2009EE0;
            }
            L_2009EF8:
            il2cpp_helper_0xB00148(x24);
            goto L_2009F14;
            L_2009F08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2009F14:
            t18 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2009F20:
            if (x26 != 0) goto L_2009F2C;
            _Unwind_Resume(x25);
            L_2009F2C:
            il2cpp_helper_0xAF5570(x26);
            if (x24 != 0) {
                x25 = x0;
                goto L_2009EC8;
            }
            x25 = x0;
            goto L_2009F20;
        }

        // RVA: 0x2009FD4 Offset: 0x2009FD4
        private static float GetPersonPriority(Faction faction, Person person)
        {
            if ((*(0x3B0B43F) & 1) != 0) {
                x0 = faction;
                x1 = person;
                x19 = person;
                x20 = faction;
                goto L_200A004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B43F) = 1;
            L_200A004:
            if (faction == 0) goto L_200A0D4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_200A024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_200A024:
            t1 = UnityEngine.Object.op_Equality(person, x20);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_200A044;
            }
            x0 = t1;
            x8 = 0x7f7fffff;
            L_200A03C:
            goto L_200A0C0;
            L_200A044:
            if (person == 0) goto L_200A0D4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(person + 0x38);
                goto L_200A05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(person + 0x38);
            L_200A05C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_200A084;
            if (MEM64(person + 0x38) == 0) {
                x0 = t2;
                goto L_200A0D4;
            }
            x0 = t2;
            goto L_200A0C0;
            L_200A084:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(person + 0x68);
                goto L_200A098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(person + 0x68);
            L_200A098:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200A0CC;
            }
            if (MEM64(person + 0x68) == 0) {
                x0 = t3;
                goto L_200A0D4;
            }
            if (MEM64(MEM64(person + 0x68) + 0xE0) == 0) {
                x0 = t3;
                goto L_200A0D4;
            }
            x0 = t3;
            L_200A0C0:
            return x0;
            L_200A0CC:
            x8 = 0x447a0000;
            goto L_200A03C;
            L_200A0D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200A0D8 Offset: 0x200A0D8
        public void .ctor()
        {
            this.AutoCreateLeaderIfNone = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
