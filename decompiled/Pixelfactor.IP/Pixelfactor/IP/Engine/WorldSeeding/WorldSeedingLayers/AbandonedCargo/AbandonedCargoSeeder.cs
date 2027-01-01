// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo
// TypeDefIndex: 1561
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo
{
    public class AbandonedCargoSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public AbandonedCargoSeederSettings AbandonedCargoSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x20109E4 Offset: 0x20109E4
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B466) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2010A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Finished seeding {0} abandoned cargos..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Seeding abandoned cargo..." /* string literal */);
            *(0x3B0B466) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2010A54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2010A64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2010A64:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2010A9C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = &slot("Seeding abandoned cargo..." /* string literal */);
                goto L_2010A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = &slot("Seeding abandoned cargo..." /* string literal */);
            L_2010A88:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x22), this, 1);
            L_2010A9C:
            if (world == 0) goto L_2010B58;
            if (MEM64(world + 0x70) == 0) goto L_2010B58;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_2010B58;
            this.AbandonedCargoSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x18);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x18));
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.SeedCargos(this, MEM64((this + 0x18)));
            t3 = System.Linq.Enumerable.Count<object>(t2);
            local_c = t3;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("Finished seeding {0} abandoned cargos..." /* string literal */, x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_2010B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_2010B30:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            return;
            L_2010B58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2010B5C Offset: 0x2010B5C
        private IEnumerable<Unit> SeedCargos(AbandonedCargoSeederSettings settings)
        {
            if ((*(0x3B0B467) & 1) != 0) {
                x1 = settings;
                x19 = &slot(typeof(System.Collections.Generic.List<Unit>));
                x20 = settings;
                goto L_2010C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B467) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_2010C28:
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.GetSpawnableCargoClasses(0);
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2010EF8;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = t1;
                x23 = x0;
                goto L_2010C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = t1;
            x23 = x0;
            L_2010C80:
            if (*(0x3B067FB) != 0) goto L_2010CA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2010CA0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2010CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2010CB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2010EF8;
            local_68 = x23;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2010EF8;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            f11 = ?;
            x0 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = 0x42c80000;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x27 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            L_2010D1C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2010EA4;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_2010EEC;
            }
            if (settings == 0) {
                x0 = t3;
                goto L_2010EF0;
            }
            if (MEM32(x23 + 0xC0) >= 0) {
                x0 = t3;
                goto L_2010D1C;
            }
            t4 = Pixelfactor.IP.Engine.Sector.get_FringeSectorRating(x23);
            if (((MEM32(settings + 0x3C) + ((f11 - MEM32(x23 + 0xC0)) * MEM32(settings + 0x40))) + (t4 * MEM32(settings + 0x44))) <= 0) goto L_2010D1C;
            if (MEM32(settings + 0x48) < 1) goto L_2010D1C;
            f12 = ((MEM32(settings + 0x3C) + ((f11 - MEM32(x23 + 0xC0)) * MEM32(settings + 0x40))) + (t4 * MEM32(settings + 0x44)));
            x19 = 0;
            L_2010D88:
            t5 = UnityEngine.Random.get_value();
            if (t5 >= 0) goto L_2010E90;
            t6 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.GetSectorPosition(x0, x23, settings);
            local_30 = t6;
            local_38 = x1;
            if ((t6 & 0xff) == 0) {
                x0 = t6;
                goto L_2010E90;
            }
            t7 = System.Nullable<Vector3>.get_Value((sp + 0x30));
            t8 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.AnyShipsOrStationsNearPosition(t7, x23, x2, x3);
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_2010E90;
            }
            System.Nullable<Vector3>.get_Value((sp + 0x30));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_2010DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_2010DF4:
            if (local_bb16 != 0) goto L_2010E0C;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            local_bb16 = 1;
            L_2010E0C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2010E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2010E20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2010EF4;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_2010E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_2010E40:
            t9 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(x23, x24, 4, 0, x4);
            local_20 = t9;
            local_28 = x1;
            if ((t9 & 0xff) == 0) {
                x0 = t9;
                goto L_2010E90;
            }
            System.Nullable<Vector3>.get_Value((sp + 0x20));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.SpawnInSectorNonAlloc(x23, settings, x21, x23, x4);
            L_2010E90:
            if ((x19 + 1) < MEM32(settings + 0x48)) {
                x19 = (x19 + 1);
                goto L_2010D88;
            }
            goto L_2010D1C;
            L_2010EA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            x19 = (x19 + 1);
            L_2010EBC:
            return x19;
            L_2010EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2010EF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2010EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2010EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2010F38;
            L_2010F38:
            if (x1 != 1) {
                x20 = x0;
                goto L_2010F78;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t10) == 0) goto L_2010EBC;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x20 = x0;
            L_2010F78:
            x21 = 0;
            goto L_2010F84;
            L_2010F84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_2010FA4;
            _Unwind_Resume(x20);
            L_2010FA4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x201155C Offset: 0x201155C
        public static void SpawnInSectorNonAlloc(Sector sector, Vector3 sectorPosition, AbandonedCargoSeederSettings settings, IEnumerable<CargoClass> possibleCargoTypes, List<Unit> unitsOutput)
        {
            if ((*(0x3B0B468) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = sector;
                x1 = sectorPosition;
                x19 = possibleCargoTypes;
                x2 = settings;
                x20 = sectorPosition;
                x21 = settings;
                x22 = sector;
                x23 = 0x3b0b000;
                x3 = possibleCargoTypes;
                x4 = unitsOutput;
                goto L_20115E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            *(0x3B0B468) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = 0x3b0b000;
            L_20115E8:
            if (sectorPosition == 0) goto L_2011AAC;
            t1 = Pixelfactor.Maths.RandomIntWithPower(MEM32(sectorPosition + 0x18), MEM32(sectorPosition + 0x1C), 0);
            t2 = Pixelfactor.Maths.RandomIntWithPower(MEM32(sectorPosition + 0x24), MEM32(sectorPosition + 0x28), 0);
            t3 = UnityEngine.Random.get_value();
            if (t3 >= 0) {
                x23 = t1;
                x24 = t2;
                x28 = &slot(typeof(System.IDisposable));
                goto L_2011864;
            }
            t4 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.SpawnStorageLockerYield(sector, t1, t2, settings, x4, x5);
            if (t4 == 0) {
                x0 = t4;
                x23 = t1;
                x24 = t2;
                x28 = &slot(typeof(System.IDisposable));
                goto L_2011AAC;
            }
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = local_b0;
                x23 = t1;
                x24 = t2;
                x25 = t4;
                x28 = &slot(typeof(System.IDisposable));
                goto L_2011694;
            }
            x0 = t4;
            x1 = local_b0;
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x23 = t1;
            x24 = t2;
            x25 = t4;
            x28 = &slot(typeof(System.IDisposable));
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_201167C:
            if (MEM64(x10 - 0x8) == x1) goto L_20116A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201167C;
            }
            L_2011694:
            il2cpp_helper_0xB00148(x25);
            goto L_20116B0;
            L_20116A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20116B0:
            t5 = INDIRECT_CALL(MEM64(x0))(x25, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x25 = t5;
                goto L_2011ABC;
            }
            x0 = t5;
            x25 = t5;
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x28 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_20116DC:
            if (MEM16(MEM64(x25) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_201170C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x25) + 0xB0) + 8);
            x8 = MEM64(x25);
            x9 = MEM16(MEM64(x25) + 0x12A);
            L_20116F4:
            if (MEM64(x10 - 0x8) == x1) goto L_201171C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20116F4;
            }
            L_201170C:
            il2cpp_helper_0xB00148(x25);
            goto L_2011728;
            L_201171C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2011728:
            t6 = INDIRECT_CALL(MEM64(x0))(x25, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20117F0;
            }
            if (MEM16(MEM64(x25) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_2011768;
            }
            x0 = t6;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x25) + 0xB0) + 8);
            x8 = MEM64(x25);
            x9 = MEM16(MEM64(x25) + 0x12A);
            L_2011750:
            if (MEM64(x10 - 0x8) == x1) goto L_2011778;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2011750;
            }
            L_2011768:
            il2cpp_helper_0xB00148(x25);
            goto L_2011784;
            L_2011778:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2011784:
            t7 = INDIRECT_CALL(MEM64(x0))(x25, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (possibleCargoTypes == 0) {
                x0 = t7;
                goto L_20116DC;
            }
            MEM32(possibleCargoTypes + 0x1C) = (MEM32(possibleCargoTypes + 0x1C) + 1);
            if (MEM64(possibleCargoTypes + 0x10) == 0) {
                x0 = t7;
                x1 = t7;
                goto L_2011AA8;
            }
            if (MEM64(possibleCargoTypes + 0x18) >= MEM32(MEM64(possibleCargoTypes + 0x10) + 0x18)) {
                x1 = t7;
                x9 = MEM64(x28);
                goto L_20117D8;
            }
            MEM32(possibleCargoTypes + 0x18) = (MEM64(possibleCargoTypes + 0x18) + 1);
            MEM64((MEM64(possibleCargoTypes + 0x10) + MEM64(possibleCargoTypes + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(possibleCargoTypes + 0x10) + MEM64(possibleCargoTypes + 0x18)) + 0x20), t7);
            goto L_20116DC;
            L_20117D8:
            System.Collections.Generic.List<object>.AddWithResize(possibleCargoTypes, x1);
            goto L_20116DC;
            L_20117F0:
            x26 = 0;
            x27 = 5;
            L_20117F8:
            if (x25 == 0) {
                x28 = &slot(typeof(System.IDisposable));
                goto L_201185C;
            }
            if (MEM16(MEM64(x25) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x28 = &slot(typeof(System.IDisposable));
                goto L_2011834;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x25) + 0xB0) + 8);
            x28 = &slot(typeof(System.IDisposable));
            x8 = MEM64(x25);
            x9 = MEM16(MEM64(x25) + 0x12A);
            L_201181C:
            if (MEM64(x10 - 0x8) == x1) goto L_2011844;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201181C;
            }
            L_2011834:
            il2cpp_helper_0xB00148(x25);
            goto L_2011850;
            L_2011844:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2011850:
            t8 = INDIRECT_CALL(MEM64(x0))(x25, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_201185C:
            if (x26 != 0) goto L_2011AC0;
            if (x27 != 0) goto L_2011A80;
            L_2011864:
            t9 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.SpawnContainersYield(sector, x23, x24, settings, sectorPosition, x5);
            if (t9 == 0) {
                x0 = t9;
                goto L_2011AAC;
            }
            if (MEM16(MEM64(t9) + 0x12A) == 0) {
                x1 = local_b0;
                x20 = t9;
                goto L_20118C0;
            }
            x0 = t9;
            x1 = local_b0;
            x10 = (MEM64(MEM64(t9) + 0xB0) + 8);
            x20 = t9;
            x8 = MEM64(t9);
            x9 = MEM16(MEM64(t9) + 0x12A);
            L_20118A8:
            if (MEM64(x10 - 0x8) == x1) goto L_20118D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20118A8;
            }
            L_20118C0:
            il2cpp_helper_0xB00148(x20);
            goto L_20118DC;
            L_20118D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20118DC:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t10 == 0) {
                x0 = t10;
                x20 = t10;
                goto L_2011AB0;
            }
            x0 = t10;
            x20 = t10;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x23 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_2011908:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2011938;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2011920:
            if (MEM64(x10 - 0x8) == x1) goto L_2011948;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2011920;
            }
            L_2011938:
            il2cpp_helper_0xB00148(x20);
            goto L_2011954;
            L_2011948:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2011954:
            t11 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_2011A1C;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2011994;
            }
            x0 = t11;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_201197C:
            if (MEM64(x10 - 0x8) == x1) goto L_20119A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201197C;
            }
            L_2011994:
            il2cpp_helper_0xB00148(x20);
            goto L_20119B0;
            L_20119A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20119B0:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (possibleCargoTypes == 0) {
                x0 = t12;
                goto L_2011908;
            }
            MEM32(possibleCargoTypes + 0x1C) = (MEM32(possibleCargoTypes + 0x1C) + 1);
            if (MEM64(possibleCargoTypes + 0x10) == 0) {
                x0 = t12;
                x1 = t12;
                goto L_2011AA4;
            }
            if (MEM64(possibleCargoTypes + 0x18) >= MEM32(MEM64(possibleCargoTypes + 0x10) + 0x18)) {
                x1 = t12;
                x9 = MEM64(x23);
                goto L_2011A04;
            }
            MEM32(possibleCargoTypes + 0x18) = (MEM64(possibleCargoTypes + 0x18) + 1);
            MEM64((MEM64(possibleCargoTypes + 0x10) + MEM64(possibleCargoTypes + 0x18)) + 0x20) = t12;
            IL2CPP_WRITE_BARRIER(((MEM64(possibleCargoTypes + 0x10) + MEM64(possibleCargoTypes + 0x18)) + 0x20), t12);
            goto L_2011908;
            L_2011A04:
            System.Collections.Generic.List<object>.AddWithResize(possibleCargoTypes, x1);
            goto L_2011908;
            L_2011A1C:
            if (x20 == 0) {
                x19 = 0;
                goto L_2011A7C;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x28);
                x19 = 0;
                goto L_2011A54;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x19 = 0;
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2011A3C:
            if (MEM64(x10 - 0x8) == x1) goto L_2011A64;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2011A3C;
            }
            L_2011A54:
            il2cpp_helper_0xB00148(x20);
            goto L_2011A70;
            L_2011A64:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2011A70:
            t13 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2011A7C:
            if (x19 != 0) goto L_2011AB4;
            L_2011A80:
            return;
            L_2011AA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2011AA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2011AAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2011AB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2011AB4:
            il2cpp_helper_0xAF5570(x19);
            L_2011ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2011AC0:
            il2cpp_helper_0xAF5570(x26);
            goto L_2011AE4;
            L_2011AE4:
            if (x1 != 1) {
                x27 = x0;
                goto L_2011B08;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            x0 = t15;
            x26 = MEM64(t14);
            x27 = 0;
            goto L_20117F8;
            L_2011B08:
            if (x25 == 0) {
                x26 = 0;
                goto L_2011B70;
            }
            x26 = 0;
            L_2011B10:
            if (MEM16(MEM64(x25) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2011B48;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x25) + 0xB0) + 8);
            x8 = MEM64(x25);
            x9 = MEM16(MEM64(x25) + 0x12A);
            L_2011B30:
            if (MEM64(x10 - 0x8) == x1) goto L_2011B58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2011B30;
            }
            L_2011B48:
            il2cpp_helper_0xB00148(x25);
            goto L_2011B64;
            L_2011B58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2011B64:
            t16 = INDIRECT_CALL(MEM64(x0))(x25, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2011B70:
            if (x26 == 0) goto L_2011C10;
            il2cpp_helper_0xAF5570(x26);
            if (x25 != 0) {
                x27 = x0;
                goto L_2011B10;
            }
            x27 = x0;
            goto L_2011B70;
            L_2011BB4:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_2011BE4;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2011BCC:
            if (MEM64(x10 - 0x8) == x1) goto L_2011BF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2011BCC;
            }
            L_2011BE4:
            il2cpp_helper_0xB00148(x20);
            goto L_2011C00;
            L_2011BF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2011C00:
            t17 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2011C0C:
            if (x19 != 0) goto L_2011C18;
            L_2011C10:
            _Unwind_Resume(x27);
            L_2011C18:
            il2cpp_helper_0xAF5570(x19);
            if (x20 != 0) {
                x27 = x0;
                goto L_2011BB4;
            }
            x27 = x0;
            goto L_2011C0C;
        }

        // RVA: 0x2011D0C Offset: 0x2011D0C
        private static IEnumerable<Unit> SpawnContainersYield(Sector sector, Vector3 sectorPosition, int containerCount, int totalMoneyValue, IEnumerable<CargoClass> possibleCargoTypes, AbandonedCargoSeederSettings settings)
        {
            if ((*(0x3B0B469) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sectorPosition;
                x19 = possibleCargoTypes;
                x2 = containerCount;
                x20 = totalMoneyValue;
                x21 = containerCount;
                x22 = sectorPosition;
                x24 = sector;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnContainersYield>d__4));
                x3 = totalMoneyValue;
                x4 = possibleCargoTypes;
                x5 = settings;
                goto L_2011D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnContainersYield>d__4));
            *(0x3B0B469) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnContainersYield>d__4));
            L_2011D6C:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_2011DF8;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x78) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x78), sector);
            MEM64(x0 + 0x54) = f10;
            MEM64(x0 + 0x5C) = f9;
            MEM32(x0 + 0x5C) = f8;
            MEM32(x0 + 0x44) = sectorPosition;
            MEM32(x0 + 0x28) = containerCount;
            MEM64(x0 + 0x38) = totalMoneyValue;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), totalMoneyValue);
            MEM64(x0 + 0x68) = possibleCargoTypes;
            IL2CPP_WRITE_BARRIER((x0 + 0x68), possibleCargoTypes);
            return x0;
            L_2011DF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2011C30 Offset: 0x2011C30
        private static IEnumerable<Unit> SpawnStorageLockerYield(Sector sector, Vector3 sectorPosition, int containerCount, int totalMoneyValue, IEnumerable<CargoClass> possibleCargoTypes, AbandonedCargoSeederSettings settings)
        {
            if ((*(0x3B0B46A) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sectorPosition;
                x19 = totalMoneyValue;
                x2 = containerCount;
                x20 = containerCount;
                x21 = sectorPosition;
                x22 = sector;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnStorageLockerYield>d__5));
                x3 = totalMoneyValue;
                x4 = possibleCargoTypes;
                x5 = settings;
                goto L_2011C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnStorageLockerYield>d__5));
            *(0x3B0B46A) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnStorageLockerYield>d__5));
            L_2011C8C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2011D08;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x48) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x48), sector);
            MEM64(x0 + 0x30) = f10;
            MEM64(x0 + 0x38) = f9;
            MEM32(x0 + 0x38) = f8;
            MEM32(x0 + 0x54) = sectorPosition;
            MEM32(x0 + 0x6C) = containerCount;
            MEM64(x0 + 0x60) = totalMoneyValue;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), totalMoneyValue);
            return x0;
            L_2011D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2011E64 Offset: 0x2011E64
        public static void SpawnCargoBayComponentCargo(Unit unit, int containerCount, IEnumerable<CargoClass> possibleCargoTypes, int totalMoneyValue)
        {
            if ((*(0x3B0B46B) & 1) != 0) {
                x0 = unit;
                x1 = containerCount;
                x19 = unit;
                x2 = possibleCargoTypes;
                x21 = possibleCargoTypes;
                x22 = containerCount;
                x27 = totalMoneyValue;
                x3 = totalMoneyValue;
                goto L_2011ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting unit to have cargo bay component" /* string literal */);
            *(0x3B0B46B) = 1;
            L_2011ED8:
            if (unit == 0) goto L_2012074;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t1;
                goto L_2011F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t1;
            L_2011F08:
            t2 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t2 & 1) == 0) goto L_2011F6C;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Expecting unit to have cargo bay component" /* string literal */);
                goto L_2011F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Expecting unit to have cargo bay component" /* string literal */);
            L_2011F3C:
            UnityEngine.Debug.LogError(MEM64(x20), unit); // tail call
            return;
            L_2011F6C:
            if (containerCount < 1) goto L_2012050;
            f8 = *(0x2ADDD84);
            f9 = *(0x2B42320);
            x23 = &slot(typeof(System.Math));
            x25 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<CargoClass>()));
            x26 = 0x3b07000;
            x28 = 0x7f800000;
            L_2011F9C:
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(possibleCargoTypes);
            if (containerCount == 1) {
                x0 = t3;
                x20 = totalMoneyValue;
                x24 = t3;
                goto L_2012014;
            }
            t4 = UnityEngine.Random.Range(0, x1);
            if (MEM8(x26 + 0x29D) != 0) {
                f10 = t4;
                f11 = (float)(totalMoneyValue);
                x24 = t3;
                goto L_2011FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x26 + 0x29D) = 1;
            f10 = t4;
            f11 = (float)(totalMoneyValue);
            x24 = t3;
            L_2011FE8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = (f10 * f11);
                x0 = MEM64(x23);
                goto L_2011FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = (f10 * f11);
            L_2011FFC:
            x20 = (((int)(f10)) == x28 ? -0x80000000 : x8);
            L_2012014:
            if (x24 == 0) goto L_2012074;
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t5 == 0) {
                x0 = t5;
                goto L_2012074;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(t5, x24, ((x20 / x29) > 1 ? (x20 / x29) : (0 + 1)));
            if ((x20 / x29) != 1) {
                x22 = (containerCount - 1);
                x27 = (totalMoneyValue - x20);
                goto L_2011F9C;
            }
            L_2012050:
            return;
            L_2012074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2010FB0 Offset: 0x2010FB0
        public static IEnumerable<CargoClass> GetSpawnableCargoClasses(Func<CargoClass, bool> predicate)
        {
            if ((*(0x3B0B46C) & 1) != 0) {
                x20 = predicate;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass7_0));
                goto L_201104C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c.<GetSpawnableCargoClasses>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c.<GetSpawnableCargoClasses>b__7_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass7_0.<GetSpawnableCargoClasses>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass7_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c));
            *(0x3B0B46C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass7_0));
            L_201104C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_201125C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = predicate;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), predicate);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_201108C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_201108C:
            if (*(0x3B067FB) != 0) goto L_20110AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20110AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20110C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20110C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_201125C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c));
                goto L_20110EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c));
            L_20110EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x24 = &slot(typeof(System.Func<CargoClass, bool>));
                goto L_2011154;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<CargoClass, bool>));
                goto L_2011110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x24 = &slot(typeof(System.Func<CargoClass, bool>));
            L_2011110:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_201125C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c.<GetSpawnableCargoClasses>b__7_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_2011154:
            t1 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x25 = &slot(methodof(System.Linq.Enumerable.Where<CargoClass>()));
                x8 = MEM64(x23);
                goto L_2011188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x25 = &slot(methodof(System.Linq.Enumerable.Where<CargoClass>()));
            x8 = MEM64(x23);
            L_2011188:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20111EC;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_20111A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_20111A8:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_201125C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c.<GetSpawnableCargoClasses>b__7_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_20111EC:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_201125C;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass7_0.<GetSpawnableCargoClasses>b__2()));
            System.Linq.Enumerable.Where<object>(t2, x0);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_201125C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2012080 Offset: 0x2012080
        private static Unit CreateAndSetupContainerUnit(CargoClass cargoClass, int quantity, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0B46D) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = quantity;
                x19 = quantity;
                x2 = sector;
                x20 = cargoClass;
                x21 = sector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = sectorPosition;
                goto L_20120E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B46D) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20120E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20120F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20120F0:
            if (*(0x3B07B16) != 0) goto L_2012110;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2012110:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2012124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2012124:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20121F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_20121F4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x168) == 0) goto L_20121F4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x168) + 0xC8);
                goto L_201215C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x168) + 0xC8);
            L_201215C:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnit(x22, sector, 0, 1, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_20121F4;
            }
            if (MEM64(t1 + 0x80) == 0) {
                x0 = MEM64(t1 + 0x80);
                goto L_20121F4;
            }
            MEM64(MEM64(t1 + 0x80) + 0x18) = cargoClass;
            IL2CPP_WRITE_BARRIER((MEM64(t1 + 0x80) + 0x18), cargoClass);
            if (MEM64(t1 + 0x80) == 0) goto L_20121F4;
            MEM32(MEM64(t1 + 0x80) + 0x38) = quantity;
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20121F4;
            }
            UnityEngine.Transform.set_localPosition(t2, 0);
            t3 = UnityEngine.Component.get_transform(t1);
            Pixelfactor.IP.TransformExtensions.SetRandomLocalYRotation(t3);
            return t1;
            L_20121F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2011260 Offset: 0x2011260
        private Nullable<Vector3> GetSectorPosition(Sector sector, AbandonedCargoSeederSettings settings)
        {
            if ((*(0x3B0B46E) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x2 = settings;
                x20 = settings;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass9_0));
                goto L_20112F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass9_0.<GetSectorPosition>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass9_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B46E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass9_0));
            L_20112F8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2011458;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = settings;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), settings);
            if (sector == 0) goto L_2011458;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x400);
            if (t1 == 0) goto L_2011408;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_2011458;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<>c__DisplayClass9_0.<GetSectorPosition>b__0()));
            t2 = System.Linq.Enumerable.Where<object>(t1, x0);
            t3 = System.Linq.Enumerable.Any<object>(t2);
            if ((t3 & 1) == 0) goto L_2011408;
            t4 = UnityEngine.Random.get_value();
            if (MEM64((x0 + 0x10)) == 0) goto L_2011458;
            if (t4 >= 0) goto L_2011408;
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t5;
                goto L_20113F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t5;
            L_20113F0:
            Pixelfactor.IP.Engine.UnitExtensions.GetRandomSectorPositionWithinRadius(x19, 0);
            goto L_2011424;
            L_2011408:
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionAtBoundary(x19, 0, x2);
            L_2011424:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            return 0;
            L_2011458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201145C Offset: 0x201145C
        private bool AnyShipsOrStationsNearPosition(Sector sector, Vector3 sectorPosition, float checkRadius)
        {
            if ((*(0x3B0B46F) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = sectorPosition;
                x3 = checkRadius;
                goto L_20114A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B46F) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_20114A0:
            if (sector == 0) goto L_2011558;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20114E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20114E0:
            if (*(0x3B07B16) != 0) goto L_2011500;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2011500:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2011514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2011514:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2011558;
            UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2BC));
            return UnityEngine.Physics.CheckSphere(x0, 2, 0, x3); // tail call
            L_2011558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2012200 Offset: 0x2012200
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
