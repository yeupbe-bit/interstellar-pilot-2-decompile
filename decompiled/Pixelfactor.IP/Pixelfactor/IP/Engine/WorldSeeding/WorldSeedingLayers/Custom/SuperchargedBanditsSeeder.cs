// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom
// TypeDefIndex: 1542
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom
{
    public class SuperchargedBanditsSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x200C150 Offset: 0x200C150
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B44E) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = 0x3b0b000;
                goto L_200C1D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding super-charged bandits..." /* string literal */);
            *(0x3B0B44E) = 1;
            x21 = 0x3b0b000;
            L_200C1D0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (world == 0) goto L_200C338;
            if (MEM64(world + 0x70) == 0) goto L_200C338;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_200C338;
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) == 0) goto L_200C338;
            if (MEM8(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) + 0x24) == 0) goto L_200C320;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_200C214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_200C214:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200C254;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot("Seeding super-charged bandits..." /* string literal */);
                goto L_200C240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot("Seeding super-charged bandits..." /* string literal */);
            L_200C240:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_200C254:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200C264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200C264:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_200C284;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_200C284:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200C298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200C298:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200C338;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_200C338;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_200C2D0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200C314;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_200C334;
            }
            if (MEM32(x20 + 0x1B4) != 0x40) {
                x0 = t3;
                goto L_200C2D0;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_200C2D0;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.SuperchargeBanditFaction(this, x20);
            goto L_200C2D0;
            L_200C314:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_200C320:
            return;
            L_200C334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200C338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200C348;
            L_200C348:
            if (x1 != 1) {
                x19 = x0;
                goto L_200C37C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_200C320;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_200C37C:
            x20 = 0;
            goto L_200C388;
            L_200C388:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_200C3A0;
            _Unwind_Resume(x19);
            L_200C3A0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200CEA4 Offset: 0x200CEA4
        private bool TryGetRandomPositionOutsideSectorBounds(Sector sector, out Vector3 resultSectorPosition)
        {
            if ((*(0x3B0B44F) & 1) != 0) {
                x1 = sector;
                x19 = resultSectorPosition;
                x2 = resultSectorPosition;
                x20 = sector;
                goto L_200CF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B44F) = 1;
            L_200CF08:
            local_0 = 0;
            local_8 = 0;
            if (*(0x3B0666F) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_200CF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_200CF34:
            MEM64(resultSectorPosition) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(resultSectorPosition + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionOutsideGateDistance(sector, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_200CF84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_200CF84:
            if (*(0x3B07B16) != 0) goto L_200CFA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_200CFA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200CFB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200CFB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200D058;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_200CFE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_200CFE0:
            t1 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(sector, x21, 4, 0, x4);
            local_0 = t1;
            local_8 = x1;
            if ((t1 & 0xff) == 0) goto L_200D038;
            System.Nullable<Vector3>.get_Value(sp);
            MEM64(resultSectorPosition) = f0;
            MEM64(resultSectorPosition + 0x8) = f1;
            MEM32(resultSectorPosition + 0x8) = f2;
            x0 = 1;
            goto L_200D03C;
            L_200D038:
            x0 = 0;
            L_200D03C:
            return x0;
            L_200D058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200C3AC Offset: 0x200C3AC
        private void SuperchargeBanditFaction(Faction faction)
        {
            if ((*(0x3B0B450) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                goto L_200C4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            IL2CPP_RUNTIME_CLASS_INIT("Bandits" /* string literal */);
            *(0x3B0B450) = 1;
            L_200C4D4:
            local_b8 = 0;
            local_b0 = 0;
            local_a8 = 0;
            local_a0 = 0;
            local_98 = 0;
            local_90 = 0;
            local_88 = 0;
            local_80 = 0;
            local_78 = 0;
            local_70 = 0;
            local_58 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_200CD3C;
            if (MEM64(faction + 0x1C0) == 0) {
                x0 = MEM64(faction + 0x1C0);
                goto L_200CD3C;
            }
            t1 = System.String.Contains(MEM64(faction + 0x1C0), "Bandits" /* string literal */);
            if ((t1 & 1) == 0) goto L_200C53C;
            x21 = MEM32(faction + 0x160);
            goto L_200C550;
            L_200C53C:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancerOrGang(faction);
            if ((t2 & 1) == 0) {
                x21 = MEM32(faction + 0x160);
                goto L_200C564;
            }
            x21 = MEM32(faction + 0x160);
            L_200C550:
            x0 = 0x1;
            x1 = 0x16;
            goto L_200C574;
            L_200C564:
            x0 = 0x6a;
            x1 = 0x131;
            L_200C574:
            t3 = UnityEngine.Random.Range(x0, x1);
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(faction, (t3 + x21));
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancerOrGang(faction);
            if ((t4 & 1) == 0) {
                f11 = ?;
                x0 = t4;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = 0x3b07000;
                goto L_200C7B4;
            }
            f11 = ?;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = 0x3b07000;
            L_200C5AC:
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t5 == 0) goto L_200CAF4;
            if (MEM32(t5 + 0x18) < 1) goto L_200CAF4;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.CreateNewFleets(faction, t5);
            t6 = System.Linq.Enumerable.ToList<object>(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_200CD3C;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(t6);
            local_50 = local_8;
            local_60 = local_18;
            f8 = ?;
            f9 = ?;
            x0 = t7;
            x26 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x28 = 1;
            L_200C63C:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_200CAE0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t5;
                goto L_200C668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t5;
            L_200C668:
            t9 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(x21);
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_200C63C;
            }
            t10 = UnityEngine.Random.get_value();
            if (t10 >= 0) goto L_200C63C;
            t11 = Pixelfactor.Maths.RandomIntWithPower(0, 4, 0);
            if (t11 < 1) {
                x0 = t11;
                goto L_200C63C;
            }
            x22 = t11;
            L_200C6A8:
            if (MEM32(local_b0 + 0xE0) != 0) goto L_200C6B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_200C6B8:
            t12 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewDefensiveStationSectorPosition(x21, x1);
            local_40 = t12;
            local_48 = x1;
            if ((t12 & 0xff) == 0) {
                x0 = t12;
                goto L_200C7A8;
            }
            t13 = UnityEngine.Random.get_value();
            if (t13 >= 0) {
                x0 = MEM64(x20);
                x8 = MEM32(MEM64(x20) + 0xE0);
                goto L_200C738;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200C6F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200C6F0:
            if (MEM8(x25 + 0xB16) != 0) goto L_200C704;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0xB16) = x28;
            L_200C704:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200C718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200C718:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200CD34;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_200CD38;
            if (x21 != 0) {
                x8 = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x60);
                goto L_200C784;
            }
            goto L_200CCFC;
            L_200C738:
            if (x8 != 0) goto L_200C740;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_200C740:
            if (MEM8(x25 + 0xB16) != 0) goto L_200C754;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0xB16) = x28;
            L_200C754:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200C768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200C768:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200CD30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_200CD2C;
            if (x21 == 0) goto L_200CCFC;
            x8 = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x68);
            L_200C784:
            System.Nullable<Vector3>.get_Value((sp + 0x40));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.BuildStation(faction, MEM64(x8), MEM64(x21 + 0x20), x3);
            L_200C7A8:
            if (t13 != f11) {
                x22 = (x22 - 1);
                goto L_200C6A8;
            }
            goto L_200C63C;
            L_200C7B4:
            t14 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.GetFactionHomeSectorPosition(x0, faction, (sp + 0xb0));
            if ((t14 & 1) == 0) goto L_200CCCC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x70);
                goto L_200C7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(faction + 0x70);
            L_200C7E0:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) goto L_200C5AC;
            t16 = UnityEngine.Random.Range(1, 3);
            if (t16 < 1) goto L_200C8CC;
            x22 = t16;
            x23 = 1;
            L_200C81C:
            t17 = UnityEngine.Random.get_value();
            if (t17 >= 0) {
                f10 = f12;
                f8 = f13;
                f9 = f14;
                goto L_200C85C;
            }
            t18 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.TryGetRandomPositionOutsideSectorBounds(x0, x21, (sp + 0xa0));
            if ((t18 & 1) == 0) {
                f10 = f12;
                f8 = f13;
                f9 = f14;
                goto L_200C85C;
            }
            f10 = f12;
            f8 = f13;
            f9 = f14;
            L_200C85C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200C86C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200C86C:
            if (MEM8(x25 + 0xB16) != 0) goto L_200C880;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0xB16) = x23;
            L_200C880:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200C894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200C894:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200CD3C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_200CD3C;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.TryBuildStationAtSafePosition(faction, x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x20), x3);
            if (t17 != f11) {
                x22 = (x22 - 1);
                goto L_200C81C;
            }
            L_200C8CC:
            t19 = UnityEngine.Random.get_value();
            if (t19 >= 0) goto L_200C97C;
            t20 = UnityEngine.Random.get_value();
            if (t20 >= 0) goto L_200C90C;
            t21 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.TryGetRandomPositionOutsideSectorBounds(x0, x21, (sp + 0x90));
            if ((t21 & 1) == 0) goto L_200C90C;
            L_200C90C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200C91C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200C91C:
            if (MEM8(x25 + 0xB16) != 0) goto L_200C938;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_200C938:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200C94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200C94C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200CD3C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_200CD3C;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.TryBuildStationAtSafePosition(faction, x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x48), x3);
            L_200C97C:
            t22 = UnityEngine.Random.get_value();
            if (t22 >= 0) goto L_200CA2C;
            t23 = UnityEngine.Random.get_value();
            if (t23 >= 0) goto L_200C9BC;
            t24 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.TryGetRandomPositionOutsideSectorBounds(x0, x21, (sp + 0x80));
            if ((t24 & 1) == 0) goto L_200C9BC;
            L_200C9BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200C9CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200C9CC:
            if (MEM8(x25 + 0xB16) != 0) goto L_200C9E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_200C9E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200C9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200C9FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200CD3C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_200CD3C;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.TryBuildStationAtSafePosition(faction, x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x38), x3);
            L_200CA2C:
            t25 = UnityEngine.Random.get_value();
            if (t25 >= 0) goto L_200C5AC;
            t26 = UnityEngine.Random.get_value();
            if (t26 >= 0) goto L_200CA6C;
            t27 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.TryGetRandomPositionOutsideSectorBounds(x0, x21, (sp + 0x70));
            if ((t27 & 1) == 0) goto L_200CA6C;
            L_200CA6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200CA7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200CA7C:
            if (MEM8(x25 + 0xB16) != 0) goto L_200CA98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_200CA98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200CAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200CAAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200CD3C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_200CD3C;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.TryBuildStationAtSafePosition(faction, x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x40), x3);
            goto L_200C5AC;
            L_200CAE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_200CAF4:
            if (MEM64(faction + 0x1F8) == 0) {
                x0 = MEM64(faction + 0x1F8);
                goto L_200CD3C;
            }
            t28 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(faction + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            f9 = *(0x2B421D8);
            x0 = t28;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            x25 = 0x3b06000;
            x26 = 1;
            L_200CB50:
            t29 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t29 & 1) == 0) {
                x0 = t29;
                goto L_200CCC0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_200CB74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_200CB74:
            t30 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModUnit(x20);
            if ((t30 & 1) == 0) {
                x0 = t30;
                goto L_200CB50;
            }
            if (x20 == 0) {
                x0 = t30;
                goto L_200CD08;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t30;
                goto L_200CD0C;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0xC8);
                goto L_200CD10;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.RemoveAllEquipment(MEM64(MEM64(x20 + 0x88) + 0xC8));
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_200CBB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_200CBB0:
            if (MEM8(x25 + 0x7FB) != 0) goto L_200CBC4;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x25 + 0x7FB) = x26;
            L_200CBC4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_200CBD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_200CBD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200CD14;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_200CD00;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) == 0) goto L_200CD18;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) == 0) goto L_200CD1C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0x58);
                goto L_200CC10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0x58);
            L_200CC10:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnit(x20, x21);
            t31 = Pixelfactor.IP.Engine.Unit.get_UnitType(x20);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                f8 = (t31 == 1 ? f11 : f9);
                goto L_200CC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f8 = (t31 == 1 ? f11 : f9);
            L_200CC48:
            if (MEM8(x25 + 0x7FB) != 0) goto L_200CC5C;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x25 + 0x7FB) = x26;
            L_200CC5C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_200CC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_200CC70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200CD20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_200CD24;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) == 0) goto L_200CD04;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) == 0) goto L_200CD28;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0x58);
                goto L_200CCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0x58);
            L_200CCA8:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.AddUnitEquipment(x20, x21, 0);
            goto L_200CB50;
            L_200CCC0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_200CCCC:
            return;
            L_200CCFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200CD3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200CE30;
            L_200CE30:
            if (x1 != 1) {
                x20 = x0;
                goto L_200CE6C;
            }
            t32 = __cxa_begin_catch(x0);
            t33 = __cxa_end_catch(t32);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t32) == 0) goto L_200CAF4;
            il2cpp_helper_0xAF5570(MEM64(t32));
            x20 = x0;
            L_200CE6C:
            x21 = 0;
            goto L_200CE78;
            L_200CE78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x21 != 0) goto L_200CE98;
            _Unwind_Resume(x20);
            L_200CE98:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200D3C8 Offset: 0x200D3C8
        private static void CreateNewFleets(Faction faction, List<Unit> stations)
        {
            if ((*(0x3B0B451) & 1) != 0) {
                x19 = stations;
                x20 = faction;
                goto L_200D440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.ICollection<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Bandits" /* string literal */);
            *(0x3B0B451) = 1;
            L_200D440:
            t1 = Pixelfactor.Maths.RandomIntWithPower(1, 6, 0);
            if (faction == 0) {
                x0 = t1;
                goto L_200D6A0;
            }
            if (MEM64(faction + 0x1C0) == 0) {
                x0 = MEM64(faction + 0x1C0);
                goto L_200D6A0;
            }
            t2 = System.String.Contains(MEM64(faction + 0x1C0), "Bandits" /* string literal */);
            if (((t2 & 1) == 0 ? t1 : (0 + 1)) < 1) goto L_200D670;
            local_c = *(0x2B42328);
            x24 = ((t2 & 1) == 0 ? t1 : (0 + 1));
            x25 = 0;
            x26 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = 0x43c80000;
            L_200D4B0:
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(stations);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t3;
                goto L_200D4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t3;
            L_200D4D4:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_200D664;
            t5 = UnityEngine.Random.Range(0, 3);
            if (t5 > 2) {
                f10 = 0;
                f9 = ?;
                goto L_200D520;
            }
            f10 = MEM32(0x2b43a84[t5]);
            f9 = MEM32(0x2b43a78[t5]);
            L_200D520:
            t6 = Pixelfactor.Maths.RandomIntWithPower(3, 8, 0);
            if (x21 == 0) {
                x0 = t6;
                goto L_200D6A0;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t8 = UnityEngine.Random.Range(0, x1);
            t9 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnCombatShips(faction, MEM64(x21 + 0x20), t6, 0, x4, x5);
            if (t9 == 0) goto L_200D664;
            if (MEM16(MEM64(t9) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.ICollection<Unit>);
                x21 = t9;
                goto L_200D5F0;
            }
            x0 = t9;
            x1 = typeof(System.Collections.Generic.ICollection<Unit>);
            x10 = (MEM64(MEM64(t9) + 0xB0) + 8);
            x21 = t9;
            x8 = MEM64(t9);
            x9 = MEM16(MEM64(t9) + 0x12A);
            L_200D5D8:
            if (MEM64(x10 - 0x8) == x1) goto L_200D600;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_200D5D8;
            }
            L_200D5F0:
            il2cpp_helper_0xB00148(x21);
            goto L_200D60C;
            L_200D600:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_200D60C:
            t10 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t10 < 1) goto L_200D664;
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = t10;
                goto L_200D6A0;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetFleetPrefab(MEM64(faction + 0x1A0));
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = t11;
                goto L_200D6A0;
            }
            t12 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(MEM64(faction + 0x1A0));
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFleetAndNpcPilotsForUnits(MEM64(faction + 0x1A0), t11, t12, x21);
            L_200D664:
            if ((x25 + 1) != x24) {
                x25 = (x25 + 1);
                goto L_200D4B0;
            }
            L_200D670:
            return;
            L_200D6A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200D05C Offset: 0x200D05C
        private bool GetFactionHomeSectorPosition(Faction faction, out Vector3 sectorPosition)
        {
            if ((*(0x3B0B452) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = faction;
                goto L_200D0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B452) = 1;
            L_200D0CC:
            local_10 = 0;
            local_18 = 0;
            local_0 = 0;
            local_8 = 0;
            if (*(0x3B0666F) != 0) goto L_200D0F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_200D0F4:
            MEM64(sectorPosition) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(sectorPosition + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (faction == 0) goto L_200D260;
            local_10 = MEM64(faction + 0x78);
            local_18 = MEM64(faction + 0x80);
            if ((MEM64(faction + 0x78) & 0xff) == 0) goto L_200D134;
            local_10 = MEM64(faction + 0x78);
            local_18 = MEM64(faction + 0x80);
            x0 = (sp + 0x10);
            goto L_200D21C;
            L_200D134:
            f8 = *(0x2ADDF9C);
            f9 = *(0x2B4232C);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x25 = 6;
            x26 = 0x3b07000;
            x27 = 1;
            L_200D160:
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionOutsideGateDistance(MEM64(faction + 0x70), 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                x22 = MEM64(faction + 0x70);
                goto L_200D190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            x22 = MEM64(faction + 0x70);
            L_200D190:
            if (MEM8(x26 + 0xB16) != 0) goto L_200D1A4;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0xB16) = x27;
            L_200D1A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200D1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200D1B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200D260;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_200D1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_200D1D8:
            t1 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(x22, x23, 4, 0, x4);
            local_0 = t1;
            local_8 = x1;
            if ((t1 & 0xff) != 0) goto L_200D218;
            if ((t1 & 0xff) != 0) {
                x25 = (x25 - 1);
                goto L_200D160;
            }
            x0 = 0;
            goto L_200D238;
            L_200D218:
            x0 = sp;
            L_200D21C:
            System.Nullable<Vector3>.get_Value(x0);
            MEM64(sectorPosition) = f0;
            MEM64(sectorPosition + 0x8) = f1;
            MEM32(sectorPosition + 0x8) = f2;
            x0 = 1;
            L_200D238:
            return x0;
            L_200D260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200D264 Offset: 0x200D264
        private static void TryBuildStationAtSafePosition(Faction faction, Sector sector, Vector3 homeSectorPosition, UnitClass unitClass)
        {
            if ((*(0x3B0B453) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sector;
                x19 = homeSectorPosition;
                x2 = homeSectorPosition;
                x20 = sector;
                x21 = faction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = unitClass;
                goto L_200D2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B453) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_200D2E0:
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_200D2F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_200D2F4:
            if (*(0x3B07B16) != 0) goto L_200D314;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_200D314:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_200D328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_200D328:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200D3C4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_200D350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_200D350:
            t1 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(sector, x22, 4, 0, x4);
            local_0 = t1;
            local_8 = x1;
            if ((t1 & 0xff) == 0) goto L_200D3A8;
            System.Nullable<Vector3>.get_Value(sp);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Custom.SuperchargedBanditsSeeder.BuildStation(faction, homeSectorPosition, sector, x3);
            L_200D3A8:
            return;
            L_200D3C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200D894 Offset: 0x200D894
        private static void BuildStation(Faction faction, UnitClass unitClass, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0B454) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = faction;
                x1 = unitClass;
                x19 = faction;
                x2 = sector;
                x20 = sector;
                x21 = unitClass;
                x3 = sectorPosition;
                goto L_200D8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B454) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_200D8E0:
            if (unitClass == 0) goto L_200D964;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x21 = MEM64(unitClass + 0xC8);
                goto L_200D900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x21 = MEM64(unitClass + 0xC8);
            L_200D900:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x21, sector, 1, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_200D964;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(t1, faction);
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_200D964;
            }
            UnityEngine.Transform.set_localPosition(t2, 0); // tail call
            return;
            L_200D964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200D968 Offset: 0x200D968
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
