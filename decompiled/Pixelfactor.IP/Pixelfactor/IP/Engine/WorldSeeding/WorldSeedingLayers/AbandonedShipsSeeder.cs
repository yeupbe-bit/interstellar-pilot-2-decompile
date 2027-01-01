// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1440
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class AbandonedShipsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public AbandonedShipsSeederSettings AbandonedShipsSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FE878C Offset: 0x1FE878C
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B376) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FE87D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding abandoned ships..." /* string literal */);
            *(0x3B0B376) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FE87D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FE87E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FE87E4:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FE881C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding abandoned ships..." /* string literal */);
                goto L_1FE8808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding abandoned ships..." /* string literal */);
            L_1FE8808:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FE881C:
            if (world == 0) goto L_1FE885C;
            if (MEM64(world + 0x70) == 0) goto L_1FE885C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FE885C;
            this.AbandonedShipsSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xE8);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xE8));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.SeedShips(this, MEM64((this + 0x18))); // tail call
            return;
            L_1FE885C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE8860 Offset: 0x1FE8860
        private void SeedShips(AbandonedShipsSeederSettings settings)
        {
            if ((*(0x3B0B377) & 1) != 0) {
                x0 = this;
                x1 = settings;
                x19 = settings;
                x20 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>));
                goto L_1FE89AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<AbandonedShipsSeeder.NewDerilectShipItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c.<SeedShips>b__2_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c.<SeedShips>b__2_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c.<SeedShips>b__2_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
            *(0x3B0B377) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>));
            L_1FE89AC:
            local_58 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.GetUnitClasses(x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FE906C;
            System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>.ctor(x0, 0x28);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c);
                x21 = t1;
                x22 = x0;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
                goto L_1FE8A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c);
            x21 = t1;
            x22 = x0;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
            L_1FE8A08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x25 = &slot(typeof(System.Func<UnitClass, int>));
                goto L_1FE8A70;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x25 = &slot(typeof(System.Func<UnitClass, int>));
                goto L_1FE8A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x25 = &slot(typeof(System.Func<UnitClass, int>));
            L_1FE8A2C:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FE906C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c.<SeedShips>b__2_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_1FE8A70:
            t2 = System.Linq.Enumerable.Select<object, int>(x21, x23);
            System.Linq.Enumerable.Min(t2);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                x27 = &slot(methodof(System.Linq.Enumerable.Select<UnitClass, int>()));
                goto L_1FE8AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            x27 = &slot(methodof(System.Linq.Enumerable.Select<UnitClass, int>()));
            L_1FE8AA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FE8B04;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_1FE8AC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            L_1FE8AC0:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1FE906C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c.<SeedShips>b__2_1()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x10), x0);
            x23 = x0;
            L_1FE8B04:
            t3 = System.Linq.Enumerable.Select<object, int>(x21, x23);
            t4 = System.Linq.Enumerable.Max(t3);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x25 = t4;
                x8 = MEM64(x26);
                goto L_1FE8B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x25 = t4;
            x8 = MEM64(x26);
            L_1FE8B38:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1FE8BA4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<CargoClass, bool>));
                goto L_1FE8B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x23 = &slot(typeof(System.Func<CargoClass, bool>));
            x8 = MEM64(x26);
            L_1FE8B60:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FE906C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c.<SeedShips>b__2_2()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x18), x0);
            x23 = x0;
            L_1FE8BA4:
            t5 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.GetSpawnableCargoClasses(x23);
            local_8 = t5;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FE8BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FE8BD0:
            if (*(0x3B067FB) != 0) goto L_1FE8BF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FE8BF0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FE8C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FE8C04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FE906C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FE906C;
            }
            local_14 = (float)(x25);
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t6;
            x23 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x28 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<AbandonedShipsSeeder.NewDerilectShipItem>()));
            L_1FE8C5C:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FE9004;
            }
            if (x25 == 0) {
                x0 = t7;
                goto L_1FE9048;
            }
            if (settings == 0) {
                x0 = t7;
                goto L_1FE904C;
            }
            if (MEM32(x25 + 0xC0) >= 0) {
                x0 = t7;
                goto L_1FE8C5C;
            }
            t8 = Pixelfactor.IP.Engine.Sector.get_FringeSectorRating(x25);
            if (((MEM32(settings + 0x24) + ((? - MEM32(x25 + 0xC0)) * MEM32(settings + 0x28))) + (t8 * MEM32(settings + 0x2C))) <= 0) goto L_1FE8C5C;
            if (MEM32(settings + 0x30) < 1) goto L_1FE8C5C;
            f8 = ((MEM32(settings + 0x24) + ((? - MEM32(x25 + 0xC0)) * MEM32(settings + 0x28))) + (t8 * MEM32(settings + 0x2C)));
            L_1FE8CD4:
            t9 = UnityEngine.Random.get_value();
            if (t9 >= 0) goto L_1FE8FF0;
            MEM32(x22 + 0x18) = 0;
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM32(x22 + 0x18) < 1) goto L_1FE8D08;
            System.Array.Clear(MEM64(x22 + 0x10), 0, MEM32(x22 + 0x18));
            L_1FE8D08:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.GetWeightedClassesNonAlloc(this, x21, x25, settings, x22, x5, x6);
            if (MEM32(x22 + 0x18) < 1) goto L_1FE8FF0;
            t10 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<AbandonedShipsSeeder.NewDerilectShipItem>(x22, -1);
            t11 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.GetSectorPosition(t10, x25, settings, x3);
            local_40 = t11;
            local_48 = x1;
            if ((t11 & 0xff) == 0) {
                x0 = t11;
                goto L_1FE8FF0;
            }
            t12 = System.Nullable<Vector3>.get_Value((sp + 0x40));
            t13 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.AnyShipsOrStationsNearPosition(t12, x25, x2, x3);
            if ((t13 & 1) != 0) {
                x0 = t13;
                goto L_1FE8FF0;
            }
            System.Nullable<Vector3>.get_Value((sp + 0x40));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                x26 = t10;
                goto L_1FE8DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            x26 = t10;
            L_1FE8DA0:
            if (*(0x3B07B16) != 0) goto L_1FE8DC0;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            *(0x3B07B16) = 1;
            L_1FE8DC0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FE8DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FE8DD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE9050;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x27 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_1FE8DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x27 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_1FE8DFC:
            t14 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(x25, x27, 4, x3, x4);
            local_30 = t14;
            local_38 = x1;
            if ((t14 & 0xff) == 0) {
                x0 = t14;
                goto L_1FE8FF0;
            }
            t15 = System.Nullable<Vector3>.get_Value((sp + 0x30));
            t16 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.CreateAndSetupUnit(t15, x26, x25, settings, x4);
            t17 = Pixelfactor.IP.Engine.Sector.get_FringeSectorRating(x25);
            if (t16 == 0) goto L_1FE9054;
            Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (MEM64(t16 + 0x90) == 0) goto L_1FE9058;
            Pixelfactor.IP.Engine.DestructableUnit.set_HealthNormalized(MEM64(t16 + 0x90), 0);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.RandomizeComponentHealth(x0, t16, settings);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.RandomizeShieldHealth(x0, t16, settings);
            t18 = UnityEngine.Random.get_value();
            if (t18 >= 0) {
                x26 = t16;
                goto L_1FE8ED8;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.SpawnShipEquipment(x0, t16, settings);
            x26 = t16;
            L_1FE8ED8:
            t19 = UnityEngine.Random.get_value();
            if (t19 >= 0) goto L_1FE8EFC;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.SpawnShipCargo(x0, x26, settings, t5);
            L_1FE8EFC:
            t20 = UnityEngine.Random.get_value();
            if (t20 >= 0) goto L_1FE8FF0;
            t21 = UnityEngine.Component.get_transform(x26);
            if (t21 == 0) {
                x0 = t21;
                goto L_1FE905C;
            }
            UnityEngine.Transform.get_localPosition(t21);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t22 = UnityEngine.Random.Range(0, x1);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                f13 = f0;
                f14 = f1;
                f15 = f2;
                f9 = t22;
                goto L_1FE8F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            f13 = f0;
            f14 = f1;
            f15 = f2;
            f9 = t22;
            L_1FE8F70:
            if (*(0x3B07B16) != 0) goto L_1FE8F90;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            *(0x3B07B16) = 1;
            L_1FE8F90:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FE8FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FE8FA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE9060;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FE9064;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) == 0) goto L_1FE9068;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.SpawnInSectorNonAlloc(x25, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x18), t5, 0, 0);
            L_1FE8FF0:
            if (x29 < MEM32(settings + 0x30)) goto L_1FE8CD4;
            goto L_1FE8C5C;
            L_1FE9004:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_1FE9018:
            return;
            L_1FE9048:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE904C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE905C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE906C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE9110;
            L_1FE9110:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FE914C;
            }
            t23 = __cxa_begin_catch(x0);
            t24 = __cxa_end_catch(t23);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t23) == 0) goto L_1FE9018;
            il2cpp_helper_0xAF5570(MEM64(t23));
            x19 = x0;
            L_1FE914C:
            x20 = 0;
            goto L_1FE9158;
            L_1FE9158:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x20 != 0) goto L_1FE9178;
            _Unwind_Resume(x19);
            L_1FE9178:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEA12C Offset: 0x1FEA12C
        private void SpawnShipEquipment(Unit unit, AbandonedShipsSeederSettings settings)
        {
            if ((*(0x3B0B378) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = settings;
                x2 = settings;
                x20 = unit;
                goto L_1FEA1E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.TryGetComponent<CargoBayItems>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B378) = 1;
            L_1FEA1E4:
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_1FEA4BC;
            if (MEM64(unit + 0x88) == 0) goto L_1FEA4BC;
            if (MEM64(MEM64(unit + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x178);
                goto L_1FEA4BC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x178));
            local_40 = local_8;
            local_50 = local_18;
            f8 = ?;
            f9 = *(0x2B421D8);
            x0 = t1;
            x21 = &slot(typeof(System.Math));
            x23 = 0x3b07000;
            x24 = -0x80000000;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x27 = 0x7f800000;
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            L_1FEA264:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FEA438;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1FEA4A4;
            }
            if (MEM64(local_18 + 0x78) == 0) {
                x0 = t2;
                goto L_1FEA4A8;
            }
            if (MEM8(MEM64(local_18 + 0x78) + 0x9C) == 0) {
                x0 = t2;
                goto L_1FEA264;
            }
            t3 = UnityEngine.Component.TryGetComponent<object>(MEM64(local_18 + 0x78), (sp + 0x38));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FEA264;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_1FEA4AC;
            }
            if (*(0x18) == 0) {
                x0 = *(0x18);
                goto L_1FEA4B0;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(*(0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1FEA2DC:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FEA3C0;
            }
            if (x26 == 0) {
                x0 = t5;
                goto L_1FEA3E0;
            }
            if (MEM32(x26 + 0x18) < 1) {
                x0 = t5;
                goto L_1FEA2DC;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(x26 + 0x10);
                goto L_1FEA314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(x26 + 0x10);
            L_1FEA314:
            t6 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_1FEA2DC;
            }
            t7 = UnityEngine.Random.get_value();
            if (settings == 0) goto L_1FEA3E8;
            if (t7 > MEM32(settings + 0x78)) goto L_1FEA2DC;
            t8 = UnityEngine.Random.Range(0, x1);
            if (MEM8(x23 + 0x29D) != 0) {
                f10 = t8;
                f11 = MEM32(x26 + 0x18);
                goto L_1FEA370;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x23 + 0x29D) = 1;
            f10 = t8;
            f11 = MEM32(x26 + 0x18);
            L_1FEA370:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FEA380;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FEA380:
            t9 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t9 == 0) {
                x0 = t9;
                x22 = (((int)((f10 * (float)(f11)))) == x27 ? x24 : x8);
                goto L_1FEA3F0;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(t9, MEM64(x26 + 0x10), (((int)((f10 * (float)(f11)))) == x27 ? x24 : x8));
            x0 = t10;
            x22 = (((int)((f10 * (float)(f11)))) == x27 ? x24 : x8);
            goto L_1FEA2DC;
            L_1FEA3C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x22 = 0;
                goto L_1FEA264;
            }
            x22 = 0;
            goto L_1FEA4B4;
            L_1FEA3E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEA4A4;
            L_1FEA3E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEA4A4;
            L_1FEA3F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEA4A4;
            L_1FEA438:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FEA44C:
            return;
            L_1FEA4A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEA4A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEA4AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEA4B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEA4B4:
            il2cpp_helper_0xAF5570(x22);
            L_1FEA4BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEA4EC;
            L_1FEA4EC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FEA528;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_1FEA44C;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_1FEA528:
            x20 = 0;
            goto L_1FEA534;
            L_1FEA534:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1FEA554;
            _Unwind_Resume(x19);
            L_1FEA554:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEA560 Offset: 0x1FEA560
        private void SpawnShipCargo(Unit unit, AbandonedShipsSeederSettings settings, IEnumerable<CargoClass> possibleShipCargoTypes)
        {
            if (settings == 0) {
                x0 = this;
                x1 = unit;
                x2 = settings;
                x3 = possibleShipCargoTypes;
                goto L_1FEA5C0;
            }
            t1 = Pixelfactor.Maths.RandomIntWithPower(MEM32(settings + 0x7C), MEM32(settings + 0x80), 0);
            t2 = Pixelfactor.Maths.RandomIntWithPower(MEM32(settings + 0x88), MEM32(settings + 0x8C), 0);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.SpawnCargoBayComponentCargo(unit, t1, possibleShipCargoTypes, t2); // tail call
            return;
            L_1FEA5C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE9750 Offset: 0x1FE9750
        private Nullable<Vector3> GetSectorPosition(Sector sector, AbandonedShipsSeederSettings settings, UnitClass unitClass)
        {
            if ((*(0x3B0B379) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x2 = settings;
                x20 = settings;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c__DisplayClass5_0));
                x3 = unitClass;
                goto L_1FE97E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c__DisplayClass5_0.<GetSectorPosition>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c__DisplayClass5_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B379) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c__DisplayClass5_0));
            L_1FE97E8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FE9948;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = settings;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), settings);
            if (sector == 0) goto L_1FE9948;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x400);
            if (t1 == 0) goto L_1FE98F8;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_1FE9948;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c__DisplayClass5_0.<GetSectorPosition>b__0()));
            t2 = System.Linq.Enumerable.Where<object>(t1, x0);
            t3 = System.Linq.Enumerable.Any<object>(t2);
            if ((t3 & 1) == 0) goto L_1FE98F8;
            t4 = UnityEngine.Random.get_value();
            if (MEM64((x0 + 0x10)) == 0) goto L_1FE9948;
            if (t4 >= 0) goto L_1FE98F8;
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t5;
                goto L_1FE98E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t5;
            L_1FE98E0:
            Pixelfactor.IP.Engine.UnitExtensions.GetRandomSectorPositionWithinRadius(x19, 0);
            goto L_1FE9914;
            L_1FE98F8:
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionAtBoundary(x19, 0, x2);
            L_1FE9914:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            return 0;
            L_1FE9948:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE994C Offset: 0x1FE994C
        private bool AnyShipsOrStationsNearPosition(Sector sector, Vector3 sectorPosition, float checkRadius)
        {
            if ((*(0x3B0B37A) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = sectorPosition;
                x3 = checkRadius;
                goto L_1FE9990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B37A) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_1FE9990:
            if (sector == 0) goto L_1FE9A48;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FE99D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FE99D0:
            if (*(0x3B07B16) != 0) goto L_1FE99F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FE99F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE9A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE9A04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE9A48;
            UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2BC));
            return UnityEngine.Physics.CheckSphere(x0, 2, 0, x3); // tail call
            L_1FE9A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE9304 Offset: 0x1FE9304
        private void GetWeightedClassesNonAlloc(IEnumerable<UnitClass> possibleUnitClasses, Sector sector, AbandonedShipsSeederSettings abandonedShipsSeederSettings, List<AbandonedShipsSeeder.NewDerilectShipItem> outputList, float minShipMoneyValue, float maxShipMoneyValue)
        {
            if ((*(0x3B0B37B) & 1) != 0) {
                f8 = f1;
                x0 = this;
                x1 = possibleUnitClasses;
                x19 = possibleUnitClasses;
                x2 = sector;
                x20 = outputList;
                x21 = abandonedShipsSeederSettings;
                x22 = sector;
                x3 = abandonedShipsSeederSettings;
                x4 = outputList;
                x5 = minShipMoneyValue;
                x6 = maxShipMoneyValue;
                goto L_1FE9388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>.Add()));
            *(0x3B0B37B) = 1;
            f8 = f1;
            L_1FE9388:
            local_0 = 0;
            local_8 = 0;
            if (sector == 0) goto L_1FE9680;
            t1 = Pixelfactor.IP.Engine.Sector.get_FringeSectorRating(sector);
            if (possibleUnitClasses == 0) goto L_1FE9680;
            if (MEM16(MEM64(possibleUnitClasses) + 0x12A) == 0) {
                f10 = (t1 >= 0 ? min(t1, ?) : 0);
                f11 = (MEM32(sector + 0xC0) == -0x800000 ? 0x7f800000 : abs(sqrt(MEM32(sector + 0xC0))));
                f9 = ?;
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                goto L_1FE9410;
            }
            f10 = (t1 >= 0 ? min(t1, ?) : 0);
            f11 = (MEM32(sector + 0xC0) == -0x800000 ? 0x7f800000 : abs(sqrt(MEM32(sector + 0xC0))));
            f9 = ?;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(possibleUnitClasses) + 0xB0) + 8);
            x8 = MEM64(possibleUnitClasses);
            x9 = MEM16(MEM64(possibleUnitClasses) + 0x12A);
            L_1FE93F8:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE9420;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE93F8;
            }
            L_1FE9410:
            il2cpp_helper_0xB00148(possibleUnitClasses);
            goto L_1FE942C;
            L_1FE9420:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE942C:
            t2 = INDIRECT_CALL(MEM64(x0))(possibleUnitClasses, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x24 = &slot(typeof(System.IDisposable));
                goto L_1FE9684;
            }
            f8 = (((f8 * ?) + ((f8 - (f8 * ?)) * f10)) + ((*(0x2B433C8) - ((f8 * ?) + ((f8 - (f8 * ?)) * f10))) * min(f11, f9)));
            x0 = t2;
            x19 = t2;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            x27 = &slot(methodof(System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>.Add()));
            L_1FE948C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1FE94BC;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE94A4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE94CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE94A4;
            }
            L_1FE94BC:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE94D8;
            L_1FE94CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE94D8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FE95EC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1FE9518;
            }
            x0 = t3;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE9500:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE9528;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE9500;
            }
            L_1FE9518:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE9534;
            L_1FE9528:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE9534:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FE9674;
            }
            if (MEM32(t4 + 0xC0) < 1) {
                x0 = t4;
                goto L_1FE948C;
            }
            if (f8 <= (float)(MEM32(t4 + 0xC0))) {
                x0 = t4;
                goto L_1FE948C;
            }
            local_0 = t4;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, t4);
            t5 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.GetUnitClassWeight(x0, t4, abandonedShipsSeederSettings, sector);
            local_8 = t5;
            if (outputList == 0) goto L_1FE9678;
            MEM32(outputList + 0x1C) = (MEM32(outputList + 0x1C) + 1);
            if (MEM64(outputList + 0x10) == 0) {
                x1 = t4;
                x2 = t5;
                goto L_1FE967C;
            }
            if (MEM64(outputList + 0x18) >= MEM32(MEM64(outputList + 0x10) + 0x18)) {
                x1 = t4;
                x2 = t5;
                x9 = MEM64(x27);
                goto L_1FE95D4;
            }
            MEM32(outputList + 0x18) = (MEM64(outputList + 0x18) + 1);
            MEM64((MEM64(outputList + 0x10) + MEM64(outputList + 0x18)) + 0x20) = t4;
            MEM64(((MEM64(outputList + 0x10) + MEM64(outputList + 0x18)) + 0x20) + 0x8) = t5;
            IL2CPP_WRITE_BARRIER(((MEM64(outputList + 0x10) + MEM64(outputList + 0x18)) + 0x20), 0);
            goto L_1FE948C;
            L_1FE95D4:
            System.Collections.Generic.List<AbandonedShipsSeeder.NewDerilectShipItem>.AddWithResize(outputList, x1);
            goto L_1FE948C;
            L_1FE95EC:
            x20 = 0;
            L_1FE95F0:
            if (x19 == 0) goto L_1FE964C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1FE9624;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE960C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE9634;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE960C;
            }
            L_1FE9624:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE9640;
            L_1FE9634:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE9640:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FE964C:
            if (x20 != 0) goto L_1FE9688;
            return;
            L_1FE9674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE967C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9688:
            il2cpp_helper_0xAF5570(x20);
            goto L_1FE96AC;
            L_1FE96AC:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FE96CC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1FE95F0;
            L_1FE96CC:
            if (x19 == 0) {
                x20 = 0;
                goto L_1FE972C;
            }
            x20 = 0;
            L_1FE96D4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1FE9704;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE96EC:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE9714;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE96EC;
            }
            L_1FE9704:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE9720;
            L_1FE9714:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE9720:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FE972C:
            if (x20 != 0) goto L_1FE9738;
            _Unwind_Resume(x21);
            L_1FE9738:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1FE96D4;
            }
            x21 = x0;
            goto L_1FE972C;
        }

        // RVA: 0x1FEA5CC Offset: 0x1FEA5CC
        private float GetUnitClassWeight(UnitClass unitClass, AbandonedShipsSeederSettings abandonedShipsSeederSettings, Sector sector)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                x2 = abandonedShipsSeederSettings;
                x3 = sector;
                goto L_1FEA60C;
            }
            if (abandonedShipsSeederSettings == 0) goto L_1FEA60C;
            if (sector == 0) {
                x0 = sector;
                goto L_1FEA60C;
            }
            t1 = Pixelfactor.IP.Engine.Sector.get_AdjustedSecurityLevel01(sector);
            return powf((? - MEM32(unitClass + 0x18)), (MEM32(abandonedShipsSeederSettings + 0x60) * t1)); // tail call
            L_1FEA60C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE9A4C Offset: 0x1FE9A4C
        private Unit CreateAndSetupUnit(UnitClass unitClass, Sector sector, Vector3 sectorPosition, AbandonedShipsSeederSettings abandonedShipsSeederSettings)
        {
            if ((*(0x3B0B37C) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = unitClass;
                x19 = sectorPosition;
                x2 = sector;
                x20 = sector;
                x21 = unitClass;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = sectorPosition;
                x4 = abandonedShipsSeederSettings;
                goto L_1FE9AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B37C) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FE9AF0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FE9B08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FE9B08:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1FE9B28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1FE9B28:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FE9B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FE9B3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE9DF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FE9DF8;
            if (unitClass == 0) goto L_1FE9DF8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x21 = MEM64(unitClass + 0xC8);
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                goto L_1FE9B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x21 = MEM64(unitClass + 0xC8);
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FE9B7C:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x21, sector, 0, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FE9BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t1;
            L_1FE9BAC:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModUnitRandomly(x20, x22);
            if (x20 == 0) {
                x0 = t2;
                goto L_1FE9DF8;
            }
            t3 = UnityEngine.Component.get_transform(x20);
            if (t3 == 0) {
                x0 = t3;
                x21 = t2;
                goto L_1FE9DF8;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            t4 = UnityEngine.Component.get_transform(x20);
            Pixelfactor.IP.TransformExtensions.SetRandomLocalYRotation(t4);
            if ((t2 & 1) == 0) {
                x21 = t2;
                goto L_1FE9C78;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t2;
                goto L_1FE9C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t2;
            L_1FE9C10:
            if (MEM8(x24 + 0xB16) != 0) goto L_1FE9C2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_1FE9C2C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FE9C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FE9C40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE9DF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FE9DF8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
                goto L_1FE9C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
            L_1FE9C68:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnit(x20, x21);
            L_1FE9C78:
            t5 = UnityEngine.Random.get_value();
            if (sectorPosition == 0) goto L_1FE9DF8;
            if (t5 >= 0) {
                x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
                x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
                x25 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
                goto L_1FE9D4C;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
                goto L_1FE9DF8;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0x190);
                x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
                goto L_1FE9DF8;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x20 + 0x88) + 0x190));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            L_1FE9CD4:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FE9DC8;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_1FE9D10;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_CanChangeUserPowered(x21);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FE9CD4;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_UserPowered(x21, 0);
            goto L_1FE9CD4;
            L_1FE9D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE9D20;
            L_1FE9D20:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FE9E00;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) != 0) {
                x22 = MEM64(t9);
                goto L_1FE9E08;
            }
            x21 = x0;
            L_1FE9D4C:
            if (MEM64(x20 + 0x88) == 0) goto L_1FE9DF8;
            if (MEM64(MEM64(x20 + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0x190);
                goto L_1FE9DF8;
            }
            t11 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x20 + 0x88) + 0x190));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t11;
            L_1FE9D78:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1FE9DC8;
            }
            t13 = UnityEngine.Random.get_value();
            if (t13 >= 0) goto L_1FE9D78;
            if (x21 == 0) goto L_1FE9DFC;
            t14 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_CanChangeUserPowered(x21);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1FE9D78;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_UserPowered(x21, 0);
            goto L_1FE9D78;
            L_1FE9DC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FE9DD4:
            return x20;
            L_1FE9DF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9E00:
            x22 = 0;
            goto L_1FE9E18;
            L_1FE9E08:
            il2cpp_helper_0xAF5570(x22);
            goto L_1FE9E3C;
            L_1FE9E18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 == 0) goto L_1FE9E8C;
            il2cpp_helper_0xAF5570(x22);
            goto L_1FE9E3C;
            L_1FE9E3C:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FE9E70;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t15) == 0) goto L_1FE9DD4;
            il2cpp_helper_0xAF5570(MEM64(t15));
            x21 = x0;
            L_1FE9E70:
            x19 = 0;
            goto L_1FE9E7C;
            L_1FE9E7C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_1FE9E94;
            L_1FE9E8C:
            _Unwind_Resume(x21);
            L_1FE9E94:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE9184 Offset: 0x1FE9184
        public List<UnitClass> GetUnitClasses()
        {
            if ((*(0x3B0B37D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FE91F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c.<GetUnitClasses>b__11_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
            *(0x3B0B37D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FE91F4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FE9204;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FE9204:
            if (*(0x3B07B16) != 0) goto L_1FE9224;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FE9224:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FE9238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FE9238:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE9300;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c);
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
                goto L_1FE9264;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c);
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c));
            L_1FE9264:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_1FE92CC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<UnitClass, bool>));
                goto L_1FE9288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<UnitClass, bool>));
            L_1FE9288:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FE9300;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedShipsSeeder.<>c.<GetUnitClasses>b__11_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_1FE92CC:
            System.Linq.Enumerable.Where<object>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_1FE9300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE9EA0 Offset: 0x1FE9EA0
        private void RandomizeComponentHealth(Unit unit, AbandonedShipsSeederSettings abandonedShipsSeederSettings)
        {
            if ((*(0x3B0B37E) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = abandonedShipsSeederSettings;
                x2 = abandonedShipsSeederSettings;
                x20 = unit;
                x21 = 0x3b0b000;
                goto L_1FE9F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B37E) = 1;
            x21 = 0x3b0b000;
            L_1FE9F08:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1FE9FD8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                goto L_1FE9F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            L_1FE9F30:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FE9FBC;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1FE9FD8;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x190);
                goto L_1FE9FD8;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x190));
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1FE9F78:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FE9FB0;
            }
            if (abandonedShipsSeederSettings == 0) {
                x0 = t3;
                goto L_1FE9FD0;
            }
            UnityEngine.Random.Range(0, x1);
            if (unit == 0) goto L_1FE9FD4;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthNormalized(unit, 0);
            goto L_1FE9F78;
            L_1FE9FB0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FE9FBC:
            return;
            L_1FE9FD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE9FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE9FEC;
            L_1FE9FEC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FEA020;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1FE9FBC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FEA020:
            x20 = 0;
            goto L_1FEA02C;
            L_1FEA02C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FEA044;
            _Unwind_Resume(x19);
            L_1FEA044:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEA050 Offset: 0x1FEA050
        private void RandomizeShieldHealth(Unit unit, AbandonedShipsSeederSettings abandonedShipsSeederSettings)
        {
            if ((*(0x3B0B37F) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = abandonedShipsSeederSettings;
                x2 = abandonedShipsSeederSettings;
                x20 = unit;
                goto L_1FEA080;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B37F) = 1;
            L_1FEA080:
            if (unit == 0) goto L_1FEA128;
            if (MEM64(unit + 0x88) == 0) goto L_1FEA128;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1FEA0A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1FEA0A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FEA11C;
            x21 = 0;
            L_1FEA0C0:
            t2 = UnityEngine.Random.get_value();
            if (abandonedShipsSeederSettings == 0) goto L_1FEA128;
            if (t2 >= 0) goto L_1FEA0FC;
            UnityEngine.Random.Range(0, x1);
            if (x20 == 0) goto L_1FEA128;
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetNormalizedShieldPoints(x20, x21, 0);
            goto L_1FEA110;
            L_1FEA0FC:
            if (x20 == 0) goto L_1FEA128;
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.DepleteShield(x20, x21);
            L_1FEA110:
            if ((x21 + 1) != 6) {
                x21 = (x21 + 1);
                goto L_1FEA0C0;
            }
            L_1FEA11C:
            return;
            L_1FEA128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEA610 Offset: 0x1FEA610
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
