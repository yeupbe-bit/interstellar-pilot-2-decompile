// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1486
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionRelationSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FF81AC Offset: 0x1FF81AC
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3D6) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF82D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<ulong>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<ulong>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<ulong>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<ulong>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction relations..." /* string literal */);
            *(0x3B0B3D6) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF82D0:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FF82F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FF82F0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FF8330;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Seeding faction relations..." /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FF831C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Seeding faction relations..." /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FF831C:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_1FF8330:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF8340;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF8340:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1FF8360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1FF8360:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FF8374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FF8374:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF8754;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) goto L_1FF8754;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<ulong>));
            if (x0 == 0) goto L_1FF8754;
            System.Collections.Generic.HashSet<ulong>.ctor(x0, (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) + 0x18) << 2));
            if (MEM8(x20 + 0x7FB) != 0) {
                x19 = x0;
                goto L_1FF83D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            x19 = x0;
            L_1FF83D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FF83E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FF83E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF8754;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FF8754;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x24 = &slot(methodof(System.Collections.Generic.HashSet<ulong>.Contains()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<ulong>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x27 = 0x42c80000;
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            L_1FF844C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF86E0;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1FF8744;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FF844C;
            }
            if (MEM64(x20 + 0x170) == 0) {
                x0 = MEM64(x20 + 0x170);
                goto L_1FF8750;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0x170));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_1FF84A0:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FF8608;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_1FF8640;
            }
            if (MEM64(x21 + 0x28) == 0) {
                x0 = MEM64(x21 + 0x28);
                goto L_1FF8648;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(MEM64(x21 + 0x28));
            if ((t7 & 1) == 0) goto L_1FF85D0;
            if (MEM64(x21 + 0x28) == 0) {
                x0 = t7;
                goto L_1FF8650;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM32(x20 + 0x1F4);
                x23 = MEM32(MEM64(x21 + 0x28) + 0x1F4);
                goto L_1FF84EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM32(x20 + 0x1F4);
            x23 = MEM32(MEM64(x21 + 0x28) + 0x1F4);
            L_1FF84EC:
            t8 = Pixelfactor.IP.Helper.PairId(x22, x23);
            t9 = System.Collections.Generic.HashSet<ulong>.Contains(x19, t8);
            if ((t9 & 1) != 0) goto L_1FF85D0;
            t10 = System.Collections.Generic.HashSet<ulong>.Add(x19, t8);
            if (MEM64(x21 + 0x28) == 0) {
                x0 = t10;
                x2 = MEM64(x21 + 0x28);
                goto L_1FF8658;
            }
            if (MEM32(MEM64(x21 + 0x28) + 0x1B4) == 4) {
                x2 = MEM64(x21 + 0x28);
                goto L_1FF85D0;
            }
            t11 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionRelationSeeder.SeedOpinionForFaction(t10, x20, MEM64(x21 + 0x28));
            t12 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionRelationSeeder.SeedOpinionForFaction(t11, MEM64(x21 + 0x28), x20);
            if (((t12 | t11) & 0xff) == 0) goto L_1FF85D0;
            if (MEM64(x21 + 0x28) == 0) {
                x0 = t12;
                goto L_1FF8660;
            }
            t13 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(MEM64(x21 + 0x28), x20);
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(x21, x20, 0);
            if (t13 == 0) goto L_1FF8668;
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(t13, MEM64(x21 + 0x28), 0);
            L_1FF85D0:
            if (MEM64(x20 + 0x1A0) == 0) {
                x0 = MEM64(x20 + 0x1A0);
                goto L_1FF8638;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20 + 0x1A0)) + 0x488))(MEM64(x20 + 0x1A0), MEM64(x21 + 0x28), MEM64(MEM64(MEM64(x20 + 0x1A0)) + 0x490), x3, x4, x5, x6, x7);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1FF84A0;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileToTwoWay(x20, MEM64(x21 + 0x28), 1);
            goto L_1FF84A0;
            L_1FF8608:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_1FF8748;
            }
            if (3 == 3) {
                x21 = 0;
                goto L_1FF844C;
            }
            if (3 == 0) {
                x21 = 0;
                goto L_1FF844C;
            }
            goto L_1FF86E0;
            L_1FF8638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8744;
            L_1FF8640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8744;
            L_1FF8648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8744;
            L_1FF8650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8744;
            L_1FF8658:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8744;
            L_1FF8660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8748;
            L_1FF8668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8748;
            L_1FF86E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FF86F4:
            return;
            L_1FF8744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF8748:
            il2cpp_helper_0xAF5570(x21);
            L_1FF8750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF8754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF877C;
            L_1FF877C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FF87B8;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t15) == 0) goto L_1FF86F4;
            il2cpp_helper_0xAF5570(MEM64(t15));
            x20 = x0;
            L_1FF87B8:
            x19 = 0;
            goto L_1FF87C4;
            L_1FF87C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FF87E4;
            _Unwind_Resume(x20);
            L_1FF87E4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFACB0 Offset: 0x1FFACB0
        public static void ValidateUnusualFactionRelations()
        {
            if ((*(0x3B0B3D7) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFAD6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding high opinion from trader to outlaw. Faction {0} TargetFaction {1}" /* string literal */);
            *(0x3B0B3D7) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFAD6C:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FFAD8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FFAD8C:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1FFADAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1FFADAC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FFADC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FFADC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFAFF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FFAFF8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            f8 = *(0x2B42588);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            x26 = &slot("Seeding high opinion from trader to outlaw. Faction {0} TargetFaction {1}" /* string literal */);
            x27 = &slot(typeof(UnityEngine.Debug));
            L_1FFAE38:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFAF9C;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_1FFAFE8;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(x19);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1FFAE38;
            }
            if (MEM64(x19 + 0x170) == 0) {
                x0 = MEM64(x19 + 0x170);
                goto L_1FFAFEC;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x19 + 0x170));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1FFAE84:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FFAF30;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_1FFAF48;
            }
            if (MEM64(x20 + 0x28) == 0) {
                x0 = MEM64(x20 + 0x28);
                goto L_1FFAF50;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(MEM64(x20 + 0x28));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FFAE84;
            }
            if (MEM32(x20 + 0x1C) <= f8) {
                x0 = t6;
                goto L_1FFAE84;
            }
            if (MEM32(x19 + 0x1B4) == 1) {
                x0 = t6;
                goto L_1FFAEE8;
            }
            if (MEM32(x19 + 0x1B4) != 0x800) {
                x0 = t6;
                goto L_1FFAE84;
            }
            if (MEM64(x20 + 0x28) == 0) {
                x0 = t6;
                x2 = MEM64(x20 + 0x28);
                goto L_1FFAF58;
            }
            if (MEM32(MEM64(x20 + 0x28) + 0x1B4) != 1) {
                x0 = t6;
                x2 = MEM64(x20 + 0x28);
                goto L_1FFAE84;
            }
            x2 = MEM64(x20 + 0x28);
            goto L_1FFAEFC;
            L_1FFAEE8:
            if (MEM64(x20 + 0x28) == 0) {
                x2 = MEM64(x20 + 0x28);
                goto L_1FFAF60;
            }
            if (MEM32(MEM64(x20 + 0x28) + 0x1B4) != 0x800) {
                x2 = MEM64(x20 + 0x28);
                goto L_1FFAE84;
            }
            x2 = MEM64(x20 + 0x28);
            L_1FFAEFC:
            t7 = System.String.Format(MEM64(x26), x19, x2);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = t7;
                goto L_1FFAF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = t7;
            L_1FFAF20:
            UnityEngine.Debug.LogWarning(x20);
            goto L_1FFAE84;
            L_1FFAF30:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_1FFAE38;
            }
            x20 = 0;
            goto L_1FFAFF0;
            L_1FFAF48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFAFE8;
            L_1FFAF50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFAFE8;
            L_1FFAF58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFAFE8;
            L_1FFAF60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFAFE8;
            L_1FFAF9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FFAFA8:
            return;
            L_1FFAFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFAFEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFAFF0:
            il2cpp_helper_0xAF5570(x20);
            L_1FFAFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFB020;
            L_1FFB020:
            local_68 = x0;
            if (x1 != 1) goto L_1FFB058;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_1FFAFA8;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_1FFB058:
            x19 = 0;
            goto L_1FFB064;
            L_1FFB064:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FFB07C;
            _Unwind_Resume(x0);
            L_1FFB07C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFAA44 Offset: 0x1FFAA44
        public Nullable<float> SeedOpinionForFaction(Faction faction, Faction otherFaction)
        {
            if ((*(0x3B0B3D8) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = otherFaction;
                x2 = otherFaction;
                x20 = faction;
                goto L_1FFAA98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3D8) = 1;
            L_1FFAA98:
            if (faction == 0) goto L_1FFACAC;
            if (otherFaction == 0) goto L_1FFACAC;
            if (MEM64(faction + 0x70) == 0) {
                x0 = MEM64(faction + 0x70);
                goto L_1FFACAC;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(faction + 0x70), MEM64(otherFaction + 0x70));
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionRelationSeeder.GetChanceOfSeedingOpinion(faction, otherFaction, t1);
            t3 = UnityEngine.Random.get_value();
            if (t3 <= t2) {
                x21 = t1;
                goto L_1FFAAE8;
            }
            local_8 = 0;
            x0 = 0;
            goto L_1FFAC94;
            L_1FFAAE8:
            t4 = Pixelfactor.IP.Engine.Factions.FactionOpinionSetter.GetOpinionBasedOnDifferences(faction, otherFaction);
            if (x21 < 3) {
                f8 = t4;
                goto L_1FFAB4C;
            }
            if (MEM32(faction + 0x1B4) != 0x20) {
                f8 = t4;
                x8 = MEM32(faction + 0x1B4);
                goto L_1FFAB1C;
            }
            if (MEM32(otherFaction + 0x1B4) == 0x20) {
                f8 = t4;
                goto L_1FFAB4C;
            }
            f8 = t4;
            x8 = MEM32(otherFaction + 0x1B4);
            L_1FFAB1C:
            f8 = ((? - max((((float)((x21 - 2)) / ?) >= 0 ? min(((float)((x21 - 2)) / ?), ?) : 0), 0)) * f8);
            L_1FFAB4C:
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(faction);
            if ((t5 & 1) == 0) goto L_1FFAC28;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) goto L_1FFAB74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_1FFAB74:
            t6 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(otherFaction);
            if ((t6 & 1) != 0) goto L_1FFAC28;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x70);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FFABA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(faction + 0x70);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FFABA0:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1FFAC28;
            if (MEM64(faction + 0x70) == 0) {
                x0 = t7;
                goto L_1FFACAC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(faction + 0x70) + 0x110);
                goto L_1FFABD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(faction + 0x70) + 0x110);
            L_1FFABD0:
            t8 = UnityEngine.Object.op_Equality(x21, otherFaction);
            if ((t8 & 1) == 0) goto L_1FFAC28;
            if (MEM64(faction + 0x70) == 0) {
                x0 = t8;
                goto L_1FFACAC;
            }
            if (MEM64(MEM64(faction + 0x70) + 0x110) == 0) {
                x0 = t8;
                goto L_1FFACAC;
            }
            if (MEM32(MEM64(MEM64(faction + 0x70) + 0x110) + 0x150) <= ?) goto L_1FFAC28;
            t9 = UnityEngine.Random.get_value();
            f8 = (f8 + ((t9 * *(0x2B421DC)) + *(0x2ADDD88)));
            L_1FFAC28:
            t10 = UnityEngine.Random.get_value();
            t11 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(faction, otherFaction);
            if ((t11 & 1) != 0) {
                f8 = (t10 < 0 ? (f8 + f8) : f8);
                x0 = t11;
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1FFAC74;
            }
            t12 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(otherFaction, faction);
            if ((t12 & 1) == 0) {
                f8 = (t10 < 0 ? (f8 + f8) : f8);
                x0 = t12;
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1FFAC7C;
            }
            f8 = (t10 < 0 ? (f8 + f8) : f8);
            x0 = t12;
            x21 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1FFAC74:
            f8 = (f8 + ?);
            L_1FFAC7C:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x21));
            x0 = 0;
            L_1FFAC94:
            return x0;
            L_1FFACAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFB088 Offset: 0x1FFB088
        public static float GetChanceOfSeedingOpinion(Faction faction, Faction targetFaction, int distFromHomeSector)
        {
            if (targetFaction == 0) {
                x0 = faction;
                x1 = targetFaction;
                x2 = distFromHomeSector;
                goto L_1FFB1A8;
            }
            if (MEM32(targetFaction + 0x1B4) <= 0x20) {
                f8 = ?;
                x19 = distFromHomeSector;
                x20 = targetFaction;
                x21 = faction;
                x8 = MEM32(targetFaction + 0x1B4);
                goto L_1FFB0F4;
            }
            if (MEM32(targetFaction + 0x1B4) == 0x800) {
                f8 = ?;
                goto L_1FFB0D0;
            }
            if (MEM32(targetFaction + 0x1B4) == 0x400) {
                f8 = ?;
                f9 = ?;
                goto L_1FFB10C;
            }
            if (MEM32(targetFaction + 0x1B4) != 0x40) {
                f8 = ?;
                goto L_1FFB108;
            }
            f8 = ?;
            L_1FFB0D0:
            if (faction == 0) goto L_1FFB1A8;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(faction);
            f9 = ((t1 & 1) != 0 ? ? : ?);
            goto L_1FFB10C;
            L_1FFB0F4:
            if (x8 == 8) {
                f9 = ?;
                goto L_1FFB10C;
            }
            if (x8 == 0x20) {
                f9 = ?;
                goto L_1FFB10C;
            }
            L_1FFB108:
            f9 = ?;
            L_1FFB10C:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(targetFaction);
            if ((t2 & 1) == 0) goto L_1FFB12C;
            if (faction != 0) {
                f0 = (f9 * ?);
                x0 = t2;
                goto L_1FFB148;
            }
            x0 = t2;
            goto L_1FFB1A8;
            L_1FFB12C:
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(targetFaction);
            if (faction == 0) {
                x0 = t3;
                goto L_1FFB1A8;
            }
            f0 = ((t3 & 1) != 0 ? (f9 * f8) : f9);
            x0 = t3;
            L_1FFB148:
            if (MEM32(faction + 0x1B4) == 0x20) goto L_1FFB198;
            if (distFromHomeSector < 3) goto L_1FFB198;
            if (MEM32(targetFaction + 0x1B4) == 0x20) goto L_1FFB198;
            L_1FFB198:
            return x0;
            L_1FFB1A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFB1AC Offset: 0x1FFB1AC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
