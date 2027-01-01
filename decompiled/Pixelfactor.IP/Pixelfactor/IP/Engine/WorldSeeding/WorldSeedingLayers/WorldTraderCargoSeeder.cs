// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1446
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class WorldTraderCargoSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public WorldTraderCargoSeederSettings WorldTraderCargoSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FEAFD8 Offset: 0x1FEAFD8
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B385) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FEB020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding trader cargo..." /* string literal */);
            *(0x3B0B385) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FEB020:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FEB030;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FEB030:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FEB068;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding trader cargo..." /* string literal */);
                goto L_1FEB054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding trader cargo..." /* string literal */);
            L_1FEB054:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FEB068:
            if (world == 0) goto L_1FEB0A4;
            if (MEM64(world + 0x70) == 0) goto L_1FEB0A4;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FEB0A4;
            this.WorldTraderCargoSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x50);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x50));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.Seed(x0, world, MEM64((this + 0x18))); // tail call
            return;
            L_1FEB0A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEB0A8 Offset: 0x1FEB0A8
        public void Seed(WorldBase world, WorldTraderCargoSeederSettings settings)
        {
            if ((*(0x3B0B386) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = settings;
                x2 = settings;
                x20 = world;
                goto L_1FEB100;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.GetEnumerator()));
            *(0x3B0B386) = 1;
            L_1FEB100:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (world == 0) goto L_1FEB188;
            if (MEM64(world + 0xE0) == 0) goto L_1FEB188;
            if (MEM64(MEM64(world + 0xE0) + 0x608) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x608);
                goto L_1FEB188;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x608));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            L_1FEB140:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FEB168;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1FEB184;
            }
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.TrySpawnCargo(*(0x20), settings);
            x0 = t3;
            goto L_1FEB140;
            L_1FEB168:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FEB174:
            return;
            L_1FEB184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEB188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEB194;
            L_1FEB194:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FEB1D0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1FEB174;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FEB1D0:
            x20 = 0;
            goto L_1FEB1DC;
            L_1FEB1DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FEB1FC;
            _Unwind_Resume(x19);
            L_1FEB1FC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEB208 Offset: 0x1FEB208
        public static bool TrySpawnCargo(UnitComponentHolder unitComponents, WorldTraderCargoSeederSettings settings)
        {
            if ((*(0x3B0B387) & 1) != 0) {
                x1 = settings;
                x19 = unitComponents;
                x20 = settings;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FEB274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Array.Empty<object>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("could not spawn cargo for unit: {0} because the unit has no cargo bay component attached" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("could not spawn cargo. NullReference" /* string literal */);
            *(0x3B0B387) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FEB274:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FEB284;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FEB284:
            t1 = UnityEngine.Object.op_Inequality(unitComponents, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FEB2E8;
            }
            if (unitComponents == 0) {
                x0 = t1;
                goto L_1FEB3D0;
            }
            if (MEM32(unitComponents + 0xA8) != 0) goto L_1FEB378;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(unitComponents + 0xC8);
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FEB2C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(unitComponents + 0xC8);
            x22 = &slot(typeof(UnityEngine.Debug));
            L_1FEB2C0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FEB38C;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.AddCargoBasedOnUnitTrader(unitComponents, settings);
            x0 = 1;
            goto L_1FEB37C;
            L_1FEB2E8:
            if (MEM64(methodof(System.Array.Empty<object>()) + 0x38) != 0) {
                x19 = methodof(System.Array.Empty<object>());
                x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
                goto L_1FEB308;
            }
            il2cpp_helper_0xAFFFA8(methodof(System.Array.Empty<object>()));
            x19 = methodof(System.Array.Empty<object>());
            x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
            L_1FEB308:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_1FEB318;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_1FEB318:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FEB324;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FEB324:
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x19 + 0x38) + 0x10);
                x19 = &slot("could not spawn cargo. NullReference" /* string literal */);
                goto L_1FEB340;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x10));
            x19 = &slot("could not spawn cargo. NullReference" /* string literal */);
            L_1FEB340:
            t3 = System.String.Format(MEM64(x19), MEM64(MEM64(x0 + 0xB8)));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t3;
                goto L_1FEB36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t3;
            L_1FEB36C:
            UnityEngine.Debug.LogWarning(x19);
            L_1FEB378:
            x0 = 0;
            L_1FEB37C:
            return x0;
            L_1FEB38C:
            t4 = System.String.Format("could not spawn cargo for unit: {0} because the unit has no cargo bay component attached" /* string literal */, x19);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_1FEB3BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_1FEB3BC:
            UnityEngine.Debug.LogWarning(x20, x19);
            goto L_1FEB378;
            L_1FEB3D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEB97C Offset: 0x1FEB97C
        private static bool IsOreFoundInSector(CargoClass cargoClass, Sector sector)
        {
            if ((*(0x3B0B388) & 1) != 0) {
                x1 = sector;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.<>c__DisplayClass4_0));
                x21 = cargoClass;
                x22 = sector;
                goto L_1FEBA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<AsteroidYieldItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Asteroid>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Asteroid>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Asteroid>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AsteroidYieldItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Asteroid>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.<>c__DisplayClass4_0.<IsOreFoundInSector>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.<>c__DisplayClass4_0.<IsOreFoundInSector>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.<>c__DisplayClass4_0));
            *(0x3B0B388) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.<>c__DisplayClass4_0));
            L_1FEBA70:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1FEBE28;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.<>c__DisplayClass4_0.ctor(x0);
            MEM64(x0 + 0x10) = cargoClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), cargoClass);
            if (sector == 0) goto L_1FEBE28;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x200);
            if (t1 == 0) {
                x19 = x0;
                x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x26 = &slot(typeof(System.Func<AsteroidYieldItem, bool>));
                x27 = &slot(methodof(System.Linq.Enumerable.Any<AsteroidYieldItem>()));
                goto L_1FEBCAC;
            }
            if (MEM32(t1 + 0x20) < 1) {
                x19 = x0;
                x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x26 = &slot(typeof(System.Func<AsteroidYieldItem, bool>));
                x27 = &slot(methodof(System.Linq.Enumerable.Any<AsteroidYieldItem>()));
                goto L_1FEBCAC;
            }
            local_10 = sector;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_50 = local_18;
            local_60 = local_28;
            x0 = t2;
            x19 = x0;
            x20 = 0;
            x21 = (x0 + 0x18);
            x24 = &slot(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Asteroid>.MoveNext()));
            x26 = &slot(typeof(System.Func<AsteroidYieldItem, bool>));
            x27 = &slot(methodof(System.Linq.Enumerable.Any<AsteroidYieldItem>()));
            x28 = &slot(methodof(System.Collections.Generic.List<Asteroid>.GetEnumerator()));
            L_1FEBB34:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FEBC8C;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1FEBE0C;
            }
            t4 = UnityEngine.Component.GetComponent<object>(local_28);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FEBE10;
            }
            if (MEM64(t4 + 0x20) == 0) {
                x0 = t4;
                goto L_1FEBE14;
            }
            if (MEM64(MEM64(t4 + 0x20) + 0x30) == 0) {
                x0 = MEM64(MEM64(t4 + 0x20) + 0x30);
                goto L_1FEBE18;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(t4 + 0x20) + 0x30));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t5;
            L_1FEBB8C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FEBC10;
            }
            if (local_28 == 0) {
                x0 = t6;
                goto L_1FEBC40;
            }
            if (MEM64(local_28 + 0x20) == 0) {
                x0 = t6;
                goto L_1FEBC48;
            }
            if (MEM64(x21) != 0) {
                x22 = MEM64(MEM64(local_28 + 0x20) + 0x48);
                x23 = MEM64(x21);
                goto L_1FEBBEC;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) {
                x22 = MEM64(MEM64(local_28 + 0x20) + 0x48);
                goto L_1FEBC50;
            }
            System.Func<object, bool>.ctor(x0, x19, local_b0);
            MEM64(x21) = x0;
            IL2CPP_WRITE_BARRIER(x21, x0);
            x22 = MEM64(MEM64(local_28 + 0x20) + 0x48);
            x23 = x0;
            L_1FEBBEC:
            t7 = System.Linq.Enumerable.Any<object>(x22, x23);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FEBB8C;
            }
            x0 = t7;
            x20 = 1;
            x22 = 0;
            x23 = 8;
            goto L_1FEBC18;
            L_1FEBC10:
            x22 = 0;
            x23 = 3;
            L_1FEBC18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x22 != 0) goto L_1FEBE04;
            if (x23 == 3) goto L_1FEBB34;
            if (x23 == 0) goto L_1FEBB34;
            goto L_1FEBD8C;
            L_1FEBC40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEBE04;
            L_1FEBC48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEBE04;
            L_1FEBC50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEBE04;
            L_1FEBC8C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            L_1FEBCAC:
            t8 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x22, 0x10);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FEBDB8;
            }
            if (MEM32(t8 + 0x20) < 1) goto L_1FEBDB4;
            t9 = System.Collections.Generic.HashSet<object>.GetEnumerator(t8);
            local_50 = local_18;
            local_60 = local_28;
            x0 = t9;
            x20 = (x19 + 0x20);
            x23 = &slot(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.<>c__DisplayClass4_0.<IsOreFoundInSector>b__1()));
            L_1FEBCF4:
            t10 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FEBDA8;
            }
            if (local_28 == 0) {
                x0 = t10;
                goto L_1FEBE1C;
            }
            if (MEM64(local_28 + 0x78) == 0) {
                x0 = t10;
                goto L_1FEBE20;
            }
            if (MEM64(MEM64(local_28 + 0x78) + 0x20) == 0) {
                x0 = t10;
                goto L_1FEBE24;
            }
            if (MEM64(x20) != 0) {
                x21 = MEM64(MEM64(MEM64(local_28 + 0x78) + 0x20) + 0x48);
                x22 = MEM64(x20);
                goto L_1FEBD64;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) {
                x21 = MEM64(MEM64(MEM64(local_28 + 0x78) + 0x20) + 0x48);
                goto L_1FEBE2C;
            }
            System.Func<object, bool>.ctor(x0, x19, MEM64(x23));
            MEM64(x20) = x0;
            IL2CPP_WRITE_BARRIER(x20, x0);
            x21 = MEM64(MEM64(MEM64(local_28 + 0x78) + 0x20) + 0x48);
            x22 = x0;
            L_1FEBD64:
            t11 = System.Linq.Enumerable.Any<object>(x21, x22);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1FEBCF4;
            }
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            x0 = 1;
            goto L_1FEBDB8;
            L_1FEBD8C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            x0 = (x20 & 1);
            goto L_1FEBDB8;
            L_1FEBDA8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            L_1FEBDB4:
            x0 = 0;
            L_1FEBDB8:
            return x0;
            L_1FEBE04:
            il2cpp_helper_0xAF5570(x22);
            L_1FEBE0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEBE10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEBE14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEBE18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEBE1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEBE20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEBE24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEBE28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEBE2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEBE6C;
            L_1FEBE6C:
            local_8 = x0;
            if (x1 != 1) goto L_1FEBEA0;
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t12) == 0) goto L_1FEBDB4;
            il2cpp_helper_0xAF5570(MEM64(t12));
            L_1FEBEA0:
            x19 = 0;
            goto L_1FEBEAC;
            L_1FEBEAC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 == 0) goto L_1FEBF40;
            il2cpp_helper_0xAF5570(x19);
            goto L_1FEBED0;
            L_1FEBED0:
            local_8 = x0;
            if (x1 != 1) goto L_1FEBF1C;
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t14) == 0) {
                x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x21 = MEM64(t14);
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                goto L_1FEBCAC;
            }
            il2cpp_helper_0xAF5570(MEM64(t14));
            L_1FEBF1C:
            x21 = 0;
            goto L_1FEBF28;
            L_1FEBF28:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x50));
            if (x21 != 0) goto L_1FEBF48;
            L_1FEBF40:
            _Unwind_Resume(x0);
            L_1FEBF48:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEB3D4 Offset: 0x1FEB3D4
        private static void AddCargoBasedOnUnitTrader(UnitComponentHolder unitComponentHolder, WorldTraderCargoSeederSettings settings)
        {
            if ((*(0x3B0B389) & 1) != 0) {
                x0 = unitComponentHolder;
                x1 = settings;
                x19 = settings;
                x20 = unitComponentHolder;
                goto L_1FEB4C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, CargoTraderStockLevels>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, CargoTraderStockLevels>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B389) = 1;
            L_1FEB4C0:
            local_48 = 0;
            local_50 = 0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            local_40 = 0;
            if (unitComponentHolder == 0) goto L_1FEB8A8;
            if (MEM64(unitComponentHolder + 0x188) == 0) goto L_1FEB8A8;
            t1 = UnityEngine.Component.GetComponent<object>(MEM64(unitComponentHolder + 0x188));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unitComponentHolder + 0x188);
                x22 = t1;
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1FEB514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unitComponentHolder + 0x188);
            x22 = t1;
            x27 = &slot(typeof(UnityEngine.Object));
            L_1FEB514:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1FEB82C;
            if (x22 == 0) {
                x0 = t2;
                goto L_1FEB8A8;
            }
            if (MEM64(x22 + 0x58) == 0) {
                x0 = MEM64(x22 + 0x58);
                goto L_1FEB8A8;
            }
            t3 = System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.GetEnumerator(MEM64(x22 + 0x58));
            local_60 = local_10;
            local_68 = local_18;
            local_80 = local_30;
            f10 = *(0x2ADE7A0);
            f8 = ?;
            f9 = ?;
            x0 = t3;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = 0x3b06000;
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            L_1FEB57C:
            t4 = System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.MoveNext((sp + 0x60));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FEB818;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FEB5AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FEB5AC:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FEB5C4;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x26 + 0x7FB) = 1;
            L_1FEB5C4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FEB5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FEB5D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FEB888;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), x24);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FEB88C;
            }
            if (settings == 0) {
                x0 = t5;
                goto L_1FEB890;
            }
            t6 = Pixelfactor.IP.Engine.CargoTrader.get_IsConsumer(x22);
            if ((t6 & 1) == 0) {
                f11 = MEM32(t5 + 0x20);
                f12 = MEM32(settings + 0x38);
                x24 = t5;
                goto L_1FEB614;
            }
            f11 = MEM32(t5 + 0x20);
            f12 = MEM32(settings + 0x3C);
            x24 = t5;
            L_1FEB614:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(unitComponentHolder + 0x108);
                goto L_1FEB628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(unitComponentHolder + 0x108);
            L_1FEB628:
            t7 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t7 & 1) == 0) {
                f11 = (f11 * (float)(x29));
                goto L_1FEB680;
            }
            if (MEM64(unitComponentHolder + 0x108) == 0) {
                x0 = MEM64(unitComponentHolder + 0x108);
                goto L_1FEB898;
            }
            t8 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetOutputQuantity(MEM64(unitComponentHolder + 0x108), x24);
            if (t8 < 1) {
                f11 = (f11 * (float)(x29));
                goto L_1FEB680;
            }
            t9 = UnityEngine.Random.get_value();
            if (t9 >= 0) {
                f11 = (f11 * (float)(x29));
                goto L_1FEB67C;
            }
            f11 = ((f11 * (float)(x29)) * MEM32(settings + 0x1C));
            L_1FEB67C:
            f12 = MEM32(settings + 0x40);
            L_1FEB680:
            if (MEM8(x24 + 0x24) == 0) {
                f13 = (f12 * f8);
                goto L_1FEB710;
            }
            t10 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.IsOreFoundInSector(x24, MEM64(x21 + 0x20));
            f13 = ((t10 & 1) != 0 ? f12 : (f12 * f8));
            L_1FEB6A0:
            if (MEM64(unitComponentHolder + 0xC8) == 0) {
                x0 = MEM64(unitComponentHolder + 0xC8);
                goto L_1FEB894;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(MEM64(unitComponentHolder + 0xC8), x24);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.AddCargo(unitComponentHolder, x24, (((f11 * ((MEM32(x24 + 0x18) * MEM32(settings + 0x34)) >= 0 ? (f9 - min((MEM32(x24 + 0x18) * MEM32(settings + 0x34)), f10)) : f9)) == 0x7f800000 ? -0x80000000 : ((int)((f11 * ((MEM32(x24 + 0x18) * MEM32(settings + 0x34)) >= 0 ? (f9 - min((MEM32(x24 + 0x18) * MEM32(settings + 0x34)), f10)) : f9))))) < t11 ? ((f11 * ((MEM32(x24 + 0x18) * MEM32(settings + 0x34)) >= 0 ? (f9 - min((MEM32(x24 + 0x18) * MEM32(settings + 0x34)), f10)) : f9)) == 0x7f800000 ? -0x80000000 : ((int)((f11 * ((MEM32(x24 + 0x18) * MEM32(settings + 0x34)) >= 0 ? (f9 - min((MEM32(x24 + 0x18) * MEM32(settings + 0x34)), f10)) : f9))))) : t11), settings, x4);
            goto L_1FEB57C;
            L_1FEB710:
            if (MEM64(x24 + 0x70) == 0) {
                x0 = MEM64(x24 + 0x70);
                goto L_1FEB89C;
            }
            if (MEM32(MEM64(x24 + 0x70) + 0x18) < 1) goto L_1FEB7DC;
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x70));
            local_40 = local_10;
            local_50 = local_20;
            x0 = t12;
            L_1FEB748:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1FEB7A8;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FEB76C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FEB76C:
            t14 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1FEB748;
            }
            if (x25 == 0) {
                x0 = t14;
                goto L_1FEB7E4;
            }
            if (MEM8(x25 + 0x24) == 0) {
                x0 = t14;
                goto L_1FEB748;
            }
            t15 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldTraderCargoSeeder.IsOreFoundInSector(x25, MEM64(x21 + 0x20));
            if ((t15 & 1) != 0) {
                x0 = t15;
                goto L_1FEB748;
            }
            x0 = t15;
            x25 = 0;
            goto L_1FEB7B4;
            L_1FEB7A8:
            f13 = f12;
            x25 = 0;
            L_1FEB7B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x25 != 0) goto L_1FEB8A0;
            if (x29 == 9) goto L_1FEB6A0;
            if (x29 == 0) goto L_1FEB6A0;
            goto L_1FEB818;
            L_1FEB7DC:
            f13 = f12;
            goto L_1FEB6A0;
            L_1FEB7E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEB888;
            L_1FEB818:
            System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.Dispose((sp + 0x60));
            L_1FEB82C:
            return;
            L_1FEB888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEB88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEB890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEB894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEB898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEB89C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEB8A0:
            il2cpp_helper_0xAF5570(x25);
            L_1FEB8A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEB908;
            L_1FEB908:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FEB944;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.Dispose((sp + 0x60));
            if (MEM64(t16) == 0) goto L_1FEB82C;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x19 = x0;
            L_1FEB944:
            x20 = 0;
            goto L_1FEB950;
            L_1FEB950:
            System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.Dispose((sp + 0x60));
            if (x20 != 0) goto L_1FEB970;
            _Unwind_Resume(x19);
            L_1FEB970:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEBF54 Offset: 0x1FEBF54
        private static void AddCargo(UnitComponentHolder unitComponentHolder, CargoClass cargoClass, int preferredQuantity, WorldTraderCargoSeederSettings settings, float powerMultiplier = 1)
        {
            if (settings == 0) {
                x0 = unitComponentHolder;
                x1 = cargoClass;
                x2 = preferredQuantity;
                x3 = settings;
                x4 = powerMultiplier;
                goto L_1FEC090;
            }
            t1 = UnityEngine.Random.get_value();
            if (t1 >= 0) {
                f0 = t1;
                f10 = (MEM32(settings + 0x24) * (float)(preferredQuantity));
                f8 = f0;
                f9 = (MEM32(settings + 0x20) * (float)(preferredQuantity));
                x19 = cargoClass;
                x20 = unitComponentHolder;
                x21 = settings;
                x22 = ((int)((MEM32(settings + 0x20) * (float)(preferredQuantity))));
                x23 = ((int)((MEM32(settings + 0x24) * (float)(preferredQuantity))));
                goto L_1FEBFBC;
            }
            f0 = *(0x2B421D8);
            f10 = (MEM32(settings + 0x24) * (float)(preferredQuantity));
            f8 = f0;
            f9 = (MEM32(settings + 0x20) * (float)(preferredQuantity));
            x22 = ((int)((MEM32(settings + 0x20) * (float)(preferredQuantity))));
            x23 = ((int)((MEM32(settings + 0x24) * (float)(preferredQuantity))));
            goto L_1FEBFD0;
            L_1FEBFBC:
            if (f0 <= *(0x2ADE7A0)) goto L_1FEBFD4;
            f0 = ?;
            L_1FEBFD0:
            f8 = (f8 * f0);
            L_1FEBFD4:
            UnityEngine.Random.get_value();
            t2 = powf(f0, (f8 * (MEM32(settings + 0x2C) + ((MEM32(settings + 0x28) - MEM32(settings + 0x2C)) * max((MEM32(settings + 0x30) >= 0 ? min(MEM32(settings + 0x30), ?) : 0), 0)))));
            if (unitComponentHolder == 0) {
                x2 = (((f10 == 0x7f800000 ? -0x31000000 : (float)(x23)) + (((f9 == 0x7f800000 ? -0x31000000 : (float)(x22)) - (f10 == 0x7f800000 ? -0x31000000 : (float)(x23))) * (t2 >= 0 ? min(t2, ?) : 0))) == 0x7f800000 ? -0x80000000 : ((int)(((f10 == 0x7f800000 ? -0x31000000 : (float)(x23)) + (((f9 == 0x7f800000 ? -0x31000000 : (float)(x22)) - (f10 == 0x7f800000 ? -0x31000000 : (float)(x23))) * (t2 >= 0 ? min(t2, ?) : 0))))));
                goto L_1FEC090;
            }
            if (MEM64(unitComponentHolder + 0xC8) == 0) {
                x0 = MEM64(unitComponentHolder + 0xC8);
                x2 = (((f10 == 0x7f800000 ? -0x31000000 : (float)(x23)) + (((f9 == 0x7f800000 ? -0x31000000 : (float)(x22)) - (f10 == 0x7f800000 ? -0x31000000 : (float)(x23))) * (t2 >= 0 ? min(t2, ?) : 0))) == 0x7f800000 ? -0x80000000 : ((int)(((f10 == 0x7f800000 ? -0x31000000 : (float)(x23)) + (((f9 == 0x7f800000 ? -0x31000000 : (float)(x22)) - (f10 == 0x7f800000 ? -0x31000000 : (float)(x23))) * (t2 >= 0 ? min(t2, ?) : 0))))));
                goto L_1FEC090;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(MEM64(unitComponentHolder + 0xC8), cargoClass, (((f10 == 0x7f800000 ? -0x31000000 : (float)(x23)) + (((f9 == 0x7f800000 ? -0x31000000 : (float)(x22)) - (f10 == 0x7f800000 ? -0x31000000 : (float)(x23))) * (t2 >= 0 ? min(t2, ?) : 0))) == 0x7f800000 ? -0x80000000 : ((int)(((f10 == 0x7f800000 ? -0x31000000 : (float)(x23)) + (((f9 == 0x7f800000 ? -0x31000000 : (float)(x22)) - (f10 == 0x7f800000 ? -0x31000000 : (float)(x23))) * (t2 >= 0 ? min(t2, ?) : 0))))))); // tail call
            L_1FEC090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEC094 Offset: 0x1FEC094
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
