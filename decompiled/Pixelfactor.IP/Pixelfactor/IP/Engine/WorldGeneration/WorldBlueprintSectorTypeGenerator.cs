// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration
// TypeDefIndex: 1590
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration
{
    public class WorldBlueprintSectorTypeGenerator
    {
        // ---- Fields ----
        private readonly Random <Random>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x201B9EC Offset: 0x201B9EC
        public Random get_Random()
        {
            return this.<Random>k__BackingField;
        }

        // RVA: 0x2018DD8 Offset: 0x2018DD8
        public void .ctor(Random random)
        {
            System.Object.ctor(this);
            this.<Random>k__BackingField = random;
            IL2CPP_WRITE_BARRIER((this + 0x10), random); // tail call
            return;
        }

        // RVA: 0x2018E08 Offset: 0x2018E08
        public void GenerateSectorTypes(IEnumerable<SectorBlueprint> sectors, WorldGeneratorSettings settings)
        {
            if ((*(0x3B0B4C1) & 1) != 0) {
                x0 = this;
                x19 = sectors;
                x20 = settings;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator));
                goto L_2018E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator));
            *(0x3B0B4C1) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator));
            L_2018E48:
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.DeterminePlanetSectors(x0, sectors, settings);
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.DetermineAsteroidSectors(this, sectors, settings);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2018EB4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this.<Random>k__BackingField;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this.<Random>k__BackingField);
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.Generate(x0, sectors, settings);
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.SetUnspecifiedSectorsToDeepSpace(sectors); // tail call
            return;
            L_2018EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201BDD4 Offset: 0x201BDD4
        public void DetermineAsteroidSectors(IEnumerable<SectorBlueprint> sectorBlueprints, WorldGeneratorSettings settings)
        {
            if ((*(0x3B0B4C2) & 1) != 0) {
                x0 = this;
                x1 = sectorBlueprints;
                x19 = sectorBlueprints;
                x2 = settings;
                x20 = this;
                x21 = settings;
                goto L_201BEA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<WorldPopulatorSectorType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Sum<WorldPopulatorSectorType>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<WorldPopulatorSectorType, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<WorldPopulatorSectorType, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DetermineAsteroidSectors>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DetermineAsteroidSectors>b__5_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DetermineAsteroidSectors>b__5_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DetermineAsteroidSectors>b__5_3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            *(0x3B0B4C2) = 1;
            L_201BEA0:
            if (settings == 0) goto L_201C280;
            if (MEM64(settings + 0x20) == 0) goto L_201C280;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c);
                x22 = MEM64(MEM64(settings + 0x20) + 0x20);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
                goto L_201BECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c);
            x22 = MEM64(MEM64(settings + 0x20) + 0x20);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            L_201BECC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_201BF34;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<WorldPopulatorSectorType, float>));
                goto L_201BEF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<WorldPopulatorSectorType, float>));
            L_201BEF0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_201C280;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DetermineAsteroidSectors>b__5_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_201BF34:
            t1 = System.Linq.Enumerable.Sum<object>(x22, x23);
            if (MEM64(settings + 0x20) == 0) goto L_201C280;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = t1;
                x0 = MEM64(x25);
                x22 = MEM64(MEM64(settings + 0x20) + 0x20);
                goto L_201BF70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = t1;
            x0 = MEM64(x25);
            x22 = MEM64(MEM64(settings + 0x20) + 0x20);
            L_201BF70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_201BFD8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<WorldPopulatorSectorType, bool>));
                goto L_201BF94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<WorldPopulatorSectorType, bool>));
            L_201BF94:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_201C280;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DetermineAsteroidSectors>b__5_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x10), x0);
            x23 = x0;
            L_201BFD8:
            t2 = System.Linq.Enumerable.FirstOrDefault<object>(x22, x23);
            if (MEM64(settings + 0x20) == 0) {
                x0 = t2;
                goto L_201C280;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_201C280;
            }
            t3 = System.Linq.Enumerable.Count<object>(sectorBlueprints);
            if (*(0x3B06C10) != 0) {
                f8 = (MEM32(t2 + 0x1C) / f8);
                f9 = (float)(t3);
                x21 = MEM32(MEM64(settings + 0x20) + 0x1C);
                x24 = &slot(methodof(System.Linq.Enumerable.Count<SectorBlueprint>()));
                goto L_201C040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (MEM32(t2 + 0x1C) / f8);
            f9 = (float)(t3);
            x21 = MEM32(MEM64(settings + 0x20) + 0x1C);
            x24 = &slot(methodof(System.Linq.Enumerable.Count<SectorBlueprint>()));
            L_201C040:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_201C05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_201C05C:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_201C08C;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_201C0B4;
            }
            f0 = local_18;
            f1 = ?;
            goto L_201C0A0;
            L_201C08C:
            if (f0 != ?) {
                f1 = ?;
                goto L_201C0C0;
            }
            f0 = local_18;
            f1 = ?;
            L_201C0A0:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_201C0C8;
            L_201C0B4:
            f0 = ((int)((f8 + f1)));
            goto L_201C0C8;
            L_201C0C0:
            f0 = ((int)((f8 + f1)));
            L_201C0C8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x26 = (x21 > (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) ? x21 : (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))));
                goto L_201C0FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x26 = (x21 > (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) ? x21 : (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))));
            L_201C0FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                x27 = &slot(typeof(System.Func<SectorBlueprint, bool>));
                goto L_201C164;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x27 = &slot(typeof(System.Func<SectorBlueprint, bool>));
                goto L_201C120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x27 = &slot(typeof(System.Func<SectorBlueprint, bool>));
            L_201C120:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_201C280;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DetermineAsteroidSectors>b__5_2()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_201C164:
            t4 = System.Linq.Enumerable.Count<object>(sectorBlueprints, x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                x28 = &slot(methodof(System.Linq.Enumerable.Count<SectorBlueprint>()));
                x8 = MEM64(x25);
                goto L_201C198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            x28 = &slot(methodof(System.Linq.Enumerable.Count<SectorBlueprint>()));
            x8 = MEM64(x25);
            L_201C198:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_201C1FC;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_201C1B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x25);
            L_201C1B8:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_201C280;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DetermineAsteroidSectors>b__5_3()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x20), x0);
            x22 = x0;
            L_201C1FC:
            t5 = System.Linq.Enumerable.Count<object>(sectorBlueprints, x22);
            t6 = System.Linq.Enumerable.Count<object>(sectorBlueprints);
            if (((x26 < (t6 - t5) ? x26 : (t6 - t5)) - x21) < 1) goto L_201C260;
            x21 = ((x26 < (t6 - t5) ? x26 : (t6 - t5)) - x21);
            x22 = 0;
            L_201C238:
            t7 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.GetBestSectorForAsteroid(sectorBlueprints, x1, this.<Random>k__BackingField);
            if (t7 == 0) goto L_201C254;
            MEM32(t7 + 0x30) = (MEM32(t7 + 0x30) | 4);
            L_201C254:
            if ((x22 + 1) < x21) {
                x22 = (x22 + 1);
                goto L_201C238;
            }
            L_201C260:
            return;
            L_201C280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201B9F4 Offset: 0x201B9F4
        public void DeterminePlanetSectors(IEnumerable<SectorBlueprint> sectors, WorldGeneratorSettings settings)
        {
            if ((*(0x3B0B4C3) & 1) != 0) {
                x0 = this;
                x1 = sectors;
                x19 = sectors;
                x2 = settings;
                x20 = settings;
                goto L_201BAA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<WorldPopulatorSectorType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Sum<WorldPopulatorSectorType>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<WorldPopulatorSectorType, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<WorldPopulatorSectorType, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DeterminePlanetSectors>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DeterminePlanetSectors>b__6_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DeterminePlanetSectors>b__6_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            *(0x3B0B4C3) = 1;
            L_201BAA8:
            if (settings == 0) goto L_201BDD0;
            if (MEM64(settings + 0x20) == 0) goto L_201BDD0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c);
                x21 = MEM64(MEM64(settings + 0x20) + 0x20);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
                goto L_201BAD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c);
            x21 = MEM64(MEM64(settings + 0x20) + 0x20);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            L_201BAD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_201BB3C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<WorldPopulatorSectorType, float>));
                goto L_201BAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<WorldPopulatorSectorType, float>));
            L_201BAF8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_201BDD0;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DeterminePlanetSectors>b__6_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x28), x0);
            x22 = x0;
            L_201BB3C:
            t1 = System.Linq.Enumerable.Sum<object>(x21, x22);
            if (MEM64(settings + 0x20) == 0) goto L_201BDD0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = t1;
                x0 = MEM64(x24);
                x21 = MEM64(MEM64(settings + 0x20) + 0x20);
                goto L_201BB78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = t1;
            x0 = MEM64(x24);
            x21 = MEM64(MEM64(settings + 0x20) + 0x20);
            L_201BB78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_201BBE0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<WorldPopulatorSectorType, bool>));
                goto L_201BB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<WorldPopulatorSectorType, bool>));
            L_201BB9C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_201BDD0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DeterminePlanetSectors>b__6_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x30), x0);
            x22 = x0;
            L_201BBE0:
            t2 = System.Linq.Enumerable.FirstOrDefault<object>(x21, x22);
            if (MEM64(settings + 0x20) == 0) {
                x0 = t2;
                goto L_201BDD0;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_201BDD0;
            }
            t3 = System.Linq.Enumerable.Count<object>(sectors);
            if (*(0x3B06C10) != 0) {
                f8 = (MEM32(t2 + 0x1C) / f8);
                f9 = (float)(t3);
                x20 = MEM32(MEM64(settings + 0x20) + 0x18);
                goto L_201BC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (MEM32(t2 + 0x1C) / f8);
            f9 = (float)(t3);
            x20 = MEM32(MEM64(settings + 0x20) + 0x18);
            L_201BC48:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_201BC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_201BC64:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_201BC94;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_201BCBC;
            }
            f0 = local_18;
            f1 = ?;
            goto L_201BCA8;
            L_201BC94:
            if (f0 != ?) {
                f1 = ?;
                goto L_201BCC8;
            }
            f0 = local_18;
            f1 = ?;
            L_201BCA8:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_201BCD0;
            L_201BCBC:
            f0 = ((int)((f8 + f1)));
            goto L_201BCD0;
            L_201BCC8:
            f0 = ((int)((f8 + f1)));
            L_201BCD0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x22 = (x20 > (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) ? x20 : (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))));
                goto L_201BD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x22 = (x20 > (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) ? x20 : (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))));
            L_201BD04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x38) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x38);
                goto L_201BD6C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SectorBlueprint, bool>));
                goto L_201BD28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x20 = &slot(typeof(System.Func<SectorBlueprint, bool>));
            L_201BD28:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_201BDD0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<DeterminePlanetSectors>b__6_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x38), x0);
            x20 = x0;
            L_201BD6C:
            t4 = System.Linq.Enumerable.Count<object>(sectors, x20);
            if ((x22 - t4) < 1) goto L_201BDB8;
            x20 = (x22 - t4);
            x21 = 0;
            L_201BD94:
            t5 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.GetBestSectorForPlanet(sectors, x1);
            if (t5 == 0) goto L_201BDAC;
            MEM32(t5 + 0x30) = (MEM32(t5 + 0x30) | 2);
            L_201BDAC:
            if ((x21 + 1) < x20) {
                x21 = (x21 + 1);
                goto L_201BD94;
            }
            L_201BDB8:
            return;
            L_201BDD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201C284 Offset: 0x201C284
        private static void SetUnspecifiedSectorsToDeepSpace(IEnumerable<SectorBlueprint> sectors)
        {
            if ((*(0x3B0B4C4) & 1) != 0) {
                x19 = sectors;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
                goto L_201C310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<SetUnspecifiedSectorsToDeepSpace>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            *(0x3B0B4C4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            L_201C310:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_201C324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_201C324:
            if (MEM64(MEM64(x0 + 0xB8) + 0x40) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x40);
                goto L_201C38C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SectorBlueprint, bool>));
                goto L_201C348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<SectorBlueprint, bool>));
            L_201C348:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_201C568;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<SetUnspecifiedSectorsToDeepSpace>b__7_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x40), x0);
            x20 = x0;
            L_201C38C:
            t1 = System.Linq.Enumerable.Where<object>(sectors, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_201C568;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
                x19 = t1;
                goto L_201C3E4;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_201C3CC:
            if (MEM64(x10 - 0x8) == x1) goto L_201C3F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201C3CC;
            }
            L_201C3E4:
            il2cpp_helper_0xB00148(x19);
            goto L_201C400;
            L_201C3F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201C400:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_201C56C;
            }
            x0 = t2;
            x19 = t2;
            x20 = &slot(typeof(System.Collections.IEnumerator));
            x21 = &slot(typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>));
            x22 = &slot(typeof(System.IDisposable));
            x23 = 1;
            L_201C430:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_201C460;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201C448:
            if (MEM64(x10 - 0x8) == x1) goto L_201C470;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201C448;
            }
            L_201C460:
            il2cpp_helper_0xB00148(x19);
            goto L_201C47C;
            L_201C470:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201C47C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_201C4F0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_201C4BC;
            }
            x0 = t3;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201C4A4:
            if (MEM64(x10 - 0x8) == x1) goto L_201C4CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201C4A4;
            }
            L_201C4BC:
            il2cpp_helper_0xB00148(x19);
            goto L_201C4D8;
            L_201C4CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201C4D8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_201C564;
            }
            MEM32(t4 + 0x30) = x23;
            x0 = t4;
            goto L_201C430;
            L_201C4F0:
            x20 = 0;
            L_201C4F4:
            if (x19 == 0) goto L_201C550;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_201C528;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201C510:
            if (MEM64(x10 - 0x8) == x1) goto L_201C538;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201C510;
            }
            L_201C528:
            il2cpp_helper_0xB00148(x19);
            goto L_201C544;
            L_201C538:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201C544:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_201C550:
            if (x20 != 0) goto L_201C570;
            return;
            L_201C564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201C568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201C56C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201C570:
            il2cpp_helper_0xAF5570(x20);
            goto L_201C584;
            L_201C584:
            if (x1 != 1) {
                x21 = x0;
                goto L_201C5A4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_201C4F4;
            L_201C5A4:
            if (x19 == 0) {
                x20 = 0;
                goto L_201C604;
            }
            x20 = 0;
            L_201C5AC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_201C5DC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201C5C4:
            if (MEM64(x10 - 0x8) == x1) goto L_201C5EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201C5C4;
            }
            L_201C5DC:
            il2cpp_helper_0xB00148(x19);
            goto L_201C5F8;
            L_201C5EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201C5F8:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_201C604:
            if (x20 != 0) goto L_201C610;
            _Unwind_Resume(x21);
            L_201C610:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_201C5AC;
            }
            x21 = x0;
            goto L_201C604;
        }

        // RVA: 0x201C810 Offset: 0x201C810
        private static SectorBlueprint GetBestSectorForPlanet(IEnumerable<SectorBlueprint> sectors, WorldPopulatorSectorTypeSettings sectorTypeSettings)
        {
            if ((*(0x3B0B4C5) & 1) != 0) {
                x1 = sectorTypeSettings;
                x20 = sectors;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass8_0));
                goto L_201C8A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<SectorBlueprint, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<GetBestSectorForPlanet>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass8_0.<GetBestSectorForPlanet>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass8_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            *(0x3B0B4C5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass8_0));
            L_201C8A8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_201C9E0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = sectors;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), sectors);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c);
                x19 = x0;
                x20 = MEM64((x0 + 0x10));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
                goto L_201C8F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c);
            x19 = x0;
            x20 = MEM64((x0 + 0x10));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            L_201C8F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x48) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x48);
                goto L_201C95C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SectorBlueprint, bool>));
                goto L_201C918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SectorBlueprint, bool>));
            L_201C918:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_201C9E0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<GetBestSectorForPlanet>b__8_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x48) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x48), x0);
            x21 = x0;
            L_201C95C:
            t1 = System.Linq.Enumerable.Where<object>(x20, x21);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorBlueprint, float>));
            if (x0 == 0) goto L_201C9E0;
            System.Func<object, float>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass8_0.<GetBestSectorForPlanet>b__1()));
            System.Linq.Enumerable.OrderByDescending<object, float>(t1, x0);
            return System.Linq.Enumerable.FirstOrDefault<object>(x0); // tail call
            L_201C9E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201C9EC Offset: 0x201C9EC
        private static float ScoreSectorForPlanet(IEnumerable<SectorBlueprint> sectors, SectorBlueprint e)
        {
            if ((*(0x3B0B4C6) & 1) != 0) {
                x19 = e;
                x20 = sectors;
                goto L_201CA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B4C6) = 1;
            L_201CA44:
            t1 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.GetSectorMinDistanceFromPlanetSector(sectors, e);
            local_8 = t1;
            if ((t1 & 0xff) == 0) {
                f0 = 0;
                x0 = t1;
                goto L_201CAA4;
            }
            if ((t1 >> 32) > 3) {
                f0 = 0;
                x0 = t1;
                x8 = t1;
                goto L_201CAA8;
            }
            t2 = System.Nullable<int>.get_Value((sp + 8));
            f0 = (0 - (float)((4 - t2)));
            x0 = t1;
            x8 = t1;
            goto L_201CAA8;
            L_201CAA4:
            x8 = 0;
            L_201CAA8:
            if (e == 0) goto L_201CAEC;
            if (MEM64(e + 0x28) == 0) goto L_201CAEC;
            return x0;
            L_201CAEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201C628 Offset: 0x201C628
        private static SectorBlueprint GetBestSectorForAsteroid(IEnumerable<SectorBlueprint> sectors, WorldPopulatorSectorTypeSettings sectorTypeSettings, Random random)
        {
            if ((*(0x3B0B4C7) & 1) != 0) {
                x1 = sectorTypeSettings;
                x2 = random;
                x20 = random;
                x21 = sectors;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass10_0));
                goto L_201C6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<SectorBlueprint, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<GetBestSectorForAsteroid>b__10_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass10_0.<GetBestSectorForAsteroid>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass10_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            *(0x3B0B4C7) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass10_0));
            L_201C6C4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_201C80C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = sectors;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), sectors);
            MEM64(x0 + 0x18) = random;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), random);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c);
                x19 = x0;
                x20 = MEM64((x0 + 0x10));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
                goto L_201C720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c);
            x19 = x0;
            x20 = MEM64((x0 + 0x10));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            L_201C720:
            if (MEM64(MEM64(x0 + 0xB8) + 0x50) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x50);
                goto L_201C788;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SectorBlueprint, bool>));
                goto L_201C744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SectorBlueprint, bool>));
            L_201C744:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_201C80C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<GetBestSectorForAsteroid>b__10_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x50), x0);
            x21 = x0;
            L_201C788:
            t1 = System.Linq.Enumerable.Where<object>(x20, x21);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorBlueprint, float>));
            if (x0 == 0) goto L_201C80C;
            System.Func<object, float>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c__DisplayClass10_0.<GetBestSectorForAsteroid>b__1()));
            System.Linq.Enumerable.OrderByDescending<object, float>(t1, x0);
            return System.Linq.Enumerable.FirstOrDefault<object>(x0); // tail call
            L_201C80C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201CC70 Offset: 0x201CC70
        private static float ScoreSectorForAsteroid(IEnumerable<SectorBlueprint> sectors, SectorBlueprint e, Random random)
        {
            if ((*(0x3B0B4C8) & 1) != 0) {
                x19 = random;
                x2 = random;
                x20 = e;
                x21 = sectors;
                goto L_201CCC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B4C8) = 1;
            L_201CCC8:
            t1 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.GetSectorMinDistanceFromPlanetSector(sectors, e);
            local_8 = t1;
            if ((t1 & 0xff) == 0) {
                f8 = 0;
                goto L_201CD08;
            }
            if ((t1 >> 32) > 3) {
                f8 = 0;
                goto L_201CD08;
            }
            t2 = System.Nullable<int>.get_Value((sp + 8));
            f8 = (float)(t2);
            L_201CD08:
            t3 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(random);
            return x0;
        }

        // RVA: 0x201CAF0 Offset: 0x201CAF0
        private static Nullable<int> GetSectorMinDistanceFromPlanetSector(IEnumerable<SectorBlueprint> sectors, SectorBlueprint sector)
        {
            if ((*(0x3B0B4C9) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
                goto L_201CB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<ValueTuple<SectorBlueprint, Nullable<int>>>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<ValueTuple<SectorBlueprint, Nullable<int>>>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<GetSectorMinDistanceFromPlanetSector>b__12_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            *(0x3B0B4C9) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c));
            L_201CB68:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_201CB84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_201CB84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x58) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x58);
                goto L_201CBEC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SectorBlueprint, bool>));
                goto L_201CBA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<SectorBlueprint, bool>));
            L_201CBA8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_201CC64;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.<>c.<GetSectorMinDistanceFromPlanetSector>b__12_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x58) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x58), x0);
            x20 = x0;
            L_201CBEC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint) + 0xE0) != 0) {
                x8 = MEM32(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint) + 0xE0);
                goto L_201CC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint));
            L_201CC04:
            t1 = Pixelfactor.IP.Engine.WorldGeneration.FindNearestSectorBlueprint.Find(sector, x1, x20, 4);
            local_20 = local_8;
            local_30 = local_18;
            if (local_8 == 0) goto L_201CC4C;
            System.Nullable<ValueTuple<object, Nullable<int>>>.get_Value((sp + 0x20));
            x0 = x1;
            goto L_201CC50;
            L_201CC4C:
            x0 = 0;
            L_201CC50:
            return x0;
            L_201CC64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
