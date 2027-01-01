// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1494
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class OrderFleetsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        private List<SeederFactionContextBase> seederFactionContexts; // 0x18

        // ---- Methods ----

        // RVA: 0x1FF8E54 Offset: 0x1FF8E54
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3F0) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF8F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.<>c.<SeedLayer>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.<>c.<SeedLayer>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Ordering fleets..." /* string literal */);
            *(0x3B0B3F0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF8F3C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF8F54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF8F54:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
                x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
                goto L_1FF8F9C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Ordering fleets..." /* string literal */);
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
                x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
                goto L_1FF8F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Ordering fleets..." /* string literal */);
            x22 = &slot(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
            x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
            L_1FF8F88:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF8F9C:
            t2 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            this.seederFactionContexts = t3;
            IL2CPP_WRITE_BARRIER((this + 0x18), t3);
            if (world == 0) goto L_1FF9204;
            if (MEM64(world + 0xE0) == 0) goto L_1FF9204;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FF9204;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x25 = &slot(methodof(System.Linq.Enumerable.Where<Fleet>()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.<>c));
            L_1FF9020:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FF91CC;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_1FF9200;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x1A0);
                goto L_1FF904C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x21 + 0x1A0);
            L_1FF904C:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FF9020;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(x21);
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_1FF9020;
            }
            t8 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.IncludeFaction(this, x21);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FF9020;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x1A8);
                x8 = MEM64(x28);
                goto L_1FF909C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = MEM64(x21 + 0x1A8);
            x8 = MEM64(x28);
            L_1FF909C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1FF9104;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1FF90BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x28);
            L_1FF90BC:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1FF9208;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.<>c.<SeedLayer>b__1_0()));
            MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x28) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_1FF9104:
            t9 = System.Linq.Enumerable.Where<object>(x22, x23);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.OrderFleets(world, x21, t9);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x1A8);
                x8 = MEM64(x28);
                goto L_1FF9140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = MEM64(x21 + 0x1A8);
            x8 = MEM64(x28);
            L_1FF9140:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1FF91A8;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1FF9160;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x28);
            L_1FF9160:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_1FF920C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.<>c.<SeedLayer>b__1_1()));
            MEM64(MEM64(MEM64(x28) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x28) + 0xB8) + 0x10), x0);
            x23 = x0;
            L_1FF91A8:
            t10 = System.Linq.Enumerable.Where<object>(x22, x23);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.OrderFleetsSeeder.OrderFleets(world, x21, t10);
            goto L_1FF9020;
            L_1FF91CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FF91E0:
            return;
            L_1FF9200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF920C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF9250;
            L_1FF9250:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF928C;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_1FF91E0;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_1FF928C:
            x20 = 0;
            goto L_1FF9298;
            L_1FF9298:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FF92B8;
            _Unwind_Resume(x19);
            L_1FF92B8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFD2D8 Offset: 0x1FFD2D8
        private bool IncludeFaction(Faction faction)
        {
            if ((*(0x3B0B3F1) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_1FFD33C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SeederFactionContextBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SeederFactionContextBase>.get_Count()));
            *(0x3B0B3F1) = 1;
            L_1FFD33C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.seederFactionContexts == 0) {
                x0 = this.seederFactionContexts;
                goto L_1FFD3E0;
            }
            if (MEM32(this.seederFactionContexts + 0x18) == 0) goto L_1FFD3AC;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.seederFactionContexts);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.MoveNext()));
            L_1FFD378:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFD3B4;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FFD3DC;
            }
            t3 = INDIRECT_CALL(MEM64(*(0x0) + 0x178))(0, faction, MEM64(*(0x0) + 0x180), x3, x4, x5, x6, x7);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1FFD378;
            }
            x0 = t3;
            x19 = 5;
            goto L_1FFD3B8;
            L_1FFD3AC:
            x0 = 1;
            goto L_1FFD3CC;
            L_1FFD3B4:
            x19 = 6;
            L_1FFD3B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FFD3C4:
            x0 = (x19 != 5 ? 1 : 0);
            L_1FFD3CC:
            return x0;
            L_1FFD3DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD3E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFD3EC;
            L_1FFD3EC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FFD428;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1FFD430;
            }
            x19 = 0;
            goto L_1FFD3C4;
            L_1FFD428:
            x20 = 0;
            goto L_1FFD43C;
            L_1FFD430:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1FFD43C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FFD45C;
            _Unwind_Resume(x19);
            L_1FFD45C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFD468 Offset: 0x1FFD468
        private static void OrderFleets(WorldBase world, Faction faction, IEnumerable<Fleet> fleets)
        {
            if ((*(0x3B0B3F2) & 1) != 0) {
                x0 = world;
                x1 = faction;
                x19 = fleets;
                x2 = fleets;
                x20 = faction;
                x21 = world;
                goto L_1FFD4E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B3F2) = 1;
            L_1FFD4E4:
            if (fleets == 0) goto L_1FFD764;
            if (MEM16(MEM64(fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                goto L_1FFD520;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(fleets) + 0xB0) + 8);
            x8 = MEM64(fleets);
            x9 = MEM16(MEM64(fleets) + 0x12A);
            L_1FFD508:
            if (MEM64(x10 - 0x8) == x1) goto L_1FFD530;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FFD508;
            }
            L_1FFD520:
            il2cpp_helper_0xB00148(fleets);
            goto L_1FFD53C;
            L_1FFD530:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FFD53C:
            t1 = INDIRECT_CALL(MEM64(x0))(fleets, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1FFD768;
            }
            x0 = t1;
            x19 = t1;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_1FFD578:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1FFD5A8;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FFD590:
            if (MEM64(x10 - 0x8) == x1) goto L_1FFD5B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FFD590;
            }
            L_1FFD5A8:
            il2cpp_helper_0xB00148(x19);
            goto L_1FFD5C4;
            L_1FFD5B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FFD5C4:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFD6C8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1FFD604;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FFD5EC:
            if (MEM64(x10 - 0x8) == x1) goto L_1FFD614;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FFD5EC;
            }
            L_1FFD604:
            il2cpp_helper_0xB00148(x19);
            goto L_1FFD620;
            L_1FFD614:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FFD620:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (world == 0) {
                x0 = t3;
                goto L_1FFD744;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1FFD748;
            }
            if (MEM64(world + 0x150) == 0) {
                x0 = MEM64(world + 0x150);
                goto L_1FFD74C;
            }
            t4 = System.Collections.Generic.HashSet<int>.Contains(MEM64(world + 0x150), MEM32(t3 + 0x198));
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1FFD578;
            }
            t5 = UnityEngine.Random.get_value();
            if (MEM64(world + 0x70) == 0) goto L_1FFD750;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FFD754;
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x30) == 0) goto L_1FFD758;
            if (t5 >= 0) goto L_1FFD578;
            t6 = Pixelfactor.IP.Engine.Fleet.get_IdleAndNoObjectives(t3);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FFD578;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t3;
                goto L_1FFD69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t3;
            L_1FFD69C:
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x22);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FFD578;
            }
            if (faction == 0) {
                x0 = t7;
                goto L_1FFD75C;
            }
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_1FFD760;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignOrdersToIdleFleet(MEM64(faction + 0x1A0), x22);
            goto L_1FFD578;
            L_1FFD6C8:
            x21 = 0;
            L_1FFD6CC:
            if (x19 == 0) goto L_1FFD728;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FFD700;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FFD6E8:
            if (MEM64(x10 - 0x8) == x1) goto L_1FFD710;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FFD6E8;
            }
            L_1FFD700:
            il2cpp_helper_0xB00148(x19);
            goto L_1FFD71C;
            L_1FFD710:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FFD71C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FFD728:
            if (x21 != 0) goto L_1FFD76C;
            return;
            L_1FFD744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD74C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD75C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFD76C:
            il2cpp_helper_0xAF5570(x21);
            goto L_1FFD7B4;
            L_1FFD7B4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FFD7D4;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x21 = MEM64(t9);
            goto L_1FFD6CC;
            L_1FFD7D4:
            if (x19 == 0) {
                x21 = 0;
                goto L_1FFD834;
            }
            x21 = 0;
            L_1FFD7DC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FFD80C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FFD7F4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FFD81C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FFD7F4;
            }
            L_1FFD80C:
            il2cpp_helper_0xB00148(x19);
            goto L_1FFD828;
            L_1FFD81C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FFD828:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FFD834:
            if (x21 != 0) goto L_1FFD840;
            _Unwind_Resume(x20);
            L_1FFD840:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_1FFD7DC;
            }
            x20 = x0;
            goto L_1FFD834;
        }

        // RVA: 0x1FFD858 Offset: 0x1FFD858
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
