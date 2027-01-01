// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration
// TypeDefIndex: 1581
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration
{
    public class WorldBlueprintSectorAsteroidTypeGenerator
    {
        // ---- Fields ----
        private readonly Random <Random>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x2019204 Offset: 0x2019204
        public Random get_Random()
        {
            return this.<Random>k__BackingField;
        }

        // RVA: 0x2018EB8 Offset: 0x2018EB8
        public void .ctor(Random random)
        {
            System.Object.ctor(this);
            this.<Random>k__BackingField = random;
            IL2CPP_WRITE_BARRIER((this + 0x10), random); // tail call
            return;
        }

        // RVA: 0x2018EE8 Offset: 0x2018EE8
        public void Generate(IEnumerable<SectorBlueprint> sectors, WorldGeneratorSettings settings)
        {
            if ((*(0x3B0B4A5) & 1) != 0) {
                x0 = this;
                x1 = sectors;
                x19 = 0x3b0b000;
                x2 = settings;
                x20 = settings;
                x21 = sectors;
                x22 = this;
                goto L_2018F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B4A5) = 1;
            x19 = 0x3b0b000;
            L_2018F4C:
            if (sectors == 0) goto L_2019138;
            if (MEM16(MEM64(sectors) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
                goto L_2018F88;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
            x10 = (MEM64(MEM64(sectors) + 0xB0) + 8);
            x8 = MEM64(sectors);
            x9 = MEM16(MEM64(sectors) + 0x12A);
            L_2018F70:
            if (MEM64(x10 - 0x8) == x1) goto L_2018F98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2018F70;
            }
            L_2018F88:
            il2cpp_helper_0xB00148(sectors);
            goto L_2018FA4;
            L_2018F98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2018FA4:
            t1 = INDIRECT_CALL(MEM64(x0))(sectors, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x24 = &slot(typeof(System.IDisposable));
                goto L_201913C;
            }
            x0 = t1;
            x19 = t1;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>));
            L_2018FD0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2019000;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2018FE8:
            if (MEM64(x10 - 0x8) == x1) goto L_2019010;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2018FE8;
            }
            L_2019000:
            il2cpp_helper_0xB00148(x19);
            goto L_201901C;
            L_2019010:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201901C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20190B8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_201905C;
            }
            x0 = t2;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2019044:
            if (MEM64(x10 - 0x8) == x1) goto L_201906C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2019044;
            }
            L_201905C:
            il2cpp_helper_0xB00148(x19);
            goto L_2019078;
            L_201906C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2019078:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_2019134;
            }
            if (((MEM8(t3 + 0x30) >> 2) & 1) == 0) {
                x0 = t3;
                goto L_2018FD0;
            }
            t4 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.GetAsteroidType(this, sectors, settings);
            MEM64(t3 + 0x38) = t4;
            IL2CPP_WRITE_BARRIER((t3 + 0x38), t4);
            goto L_2018FD0;
            L_20190B8:
            x20 = 0;
            L_20190BC:
            if (x19 == 0) goto L_2019118;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20190F0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20190D8:
            if (MEM64(x10 - 0x8) == x1) goto L_2019100;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20190D8;
            }
            L_20190F0:
            il2cpp_helper_0xB00148(x19);
            goto L_201910C;
            L_2019100:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201910C:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2019118:
            if (x20 != 0) goto L_2019140;
            return;
            L_2019134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2019138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201913C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2019140:
            il2cpp_helper_0xAF5570(x20);
            goto L_2019158;
            L_2019158:
            if (x1 != 1) {
                x21 = x0;
                goto L_2019178;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_20190BC;
            L_2019178:
            if (x19 == 0) {
                x20 = 0;
                goto L_20191D8;
            }
            x20 = 0;
            L_2019180:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20191B0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2019198:
            if (MEM64(x10 - 0x8) == x1) goto L_20191C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2019198;
            }
            L_20191B0:
            il2cpp_helper_0xB00148(x19);
            goto L_20191CC;
            L_20191C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20191CC:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20191D8:
            if (x20 != 0) goto L_20191E4;
            _Unwind_Resume(x21);
            L_20191E4:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2019180;
            }
            x21 = x0;
            goto L_20191D8;
        }

        // RVA: 0x201920C Offset: 0x201920C
        private AsteroidType GetAsteroidType(IEnumerable<SectorBlueprint> sectors, WorldGeneratorSettings settings)
        {
            if ((*(0x3B0B4A6) & 1) != 0) {
                x19 = settings;
                x20 = sectors;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetIEnumerableRandom<AsteroidType>()));
                goto L_2019264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetIEnumerableRandom<AsteroidType>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4A6) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetIEnumerableRandom<AsteroidType>()));
            L_2019264:
            t1 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.GetMissingAsteroidTypes(this, sectors, settings);
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetIEnumerableRandom<object>(t1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t2;
                goto L_2019294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t2;
            L_2019294:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) == 0) goto L_20192C8;
            return Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.GetRandomAsteroidTypeForSector(this, sectors, settings); // tail call
            L_20192C8:
            return x22;
        }

        // RVA: 0x2019394 Offset: 0x2019394
        private AsteroidType GetRandomAsteroidTypeForSector(IEnumerable<SectorBlueprint> sectors, WorldGeneratorSettings settings)
        {
            if ((*(0x3B0B4A7) & 1) != 0) {
                x0 = this;
                x19 = settings;
                x2 = settings;
                x20 = sectors;
                x21 = this;
                x22 = 0x3b0b000;
                goto L_2019444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Sum<AsteroidType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AsteroidType, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AsteroidType>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c.<GetRandomAsteroidTypeForSector>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
            *(0x3B0B4A7) = 1;
            x22 = 0x3b0b000;
            L_2019444:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.GetNumAsteroidSectors(x0, sectors);
            if (settings == 0) {
                x0 = t1;
                goto L_2019618;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c);
                x22 = MEM64(settings + 0x60);
                x23 = t1;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
                goto L_201947C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c);
            x22 = MEM64(settings + 0x60);
            x23 = t1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
            L_201947C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x24 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20194E4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<AsteroidType, float>));
                goto L_20194A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x24 = &slot(typeof(System.Func<AsteroidType, float>));
            L_20194A0:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) {
                x25 = MEM64(MEM64(x0 + 0xB8));
                goto L_2019618;
            }
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c.<GetRandomAsteroidTypeForSector>b__6_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x24 = x0;
            x25 = MEM64(MEM64(x0 + 0xB8));
            L_20194E4:
            t2 = System.Linq.Enumerable.Sum<object>(x22, x24);
            if (MEM64(settings + 0x60) == 0) {
                x0 = MEM64(settings + 0x60);
                goto L_2019618;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(settings + 0x60));
            f10 = (float)(x23);
            f11 = 0x7f7fffff;
            f8 = t2;
            x0 = t3;
            x22 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<AsteroidType>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_2019544:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20195DC;
            }
            t5 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.GetSectorCountOfAsteroidType(this, sectors, x23);
            t6 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(this.<Random>k__BackingField);
            if (x23 == 0) goto L_2019614;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f12 = MEM32(x23 + 0x40);
                f13 = MEM32(settings + 0x68);
                f9 = t6;
                x24 = t5;
                goto L_2019598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f12 = MEM32(x23 + 0x40);
            f13 = MEM32(settings + 0x68);
            f9 = t6;
            x24 = t5;
            L_2019598:
            t7 = UnityEngine.Object.op_Equality(x22, 0);
            f11 = ((((((((float)(x24) / f10) + (f9 * f13)) - (f12 / f8)) < 0 ? 1 : 0) | t7) & 1) != 0 ? ((((float)(x24) / f10) + (f9 * f13)) - (f12 / f8)) : f11);
            x0 = t7;
            x22 = ((((((((float)(x24) / f10) + (f9 * f13)) - (f12 / f8)) < 0 ? 1 : 0) | t7) & 1) != 0 ? x23 : x22);
            goto L_2019544;
            L_20195DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20195E8:
            return x22;
            L_2019614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2019618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2019630;
            L_2019630:
            if (x1 != 1) {
                x19 = x0;
                goto L_2019664;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_20195E8;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_2019664:
            x20 = 0;
            goto L_2019670;
            L_2019670:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2019688;
            _Unwind_Resume(x19);
            L_2019688:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2019694 Offset: 0x2019694
        private int GetNumAsteroidSectors(IEnumerable<SectorBlueprint> sectors)
        {
            if ((*(0x3B0B4A8) & 1) != 0) {
                x1 = sectors;
                x19 = sectors;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
                goto L_20196F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c.<GetNumAsteroidSectors>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
            *(0x3B0B4A8) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c));
            L_20196F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2019704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2019704:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_201976C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SectorBlueprint, bool>));
                goto L_2019728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<SectorBlueprint, bool>));
            L_2019728:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2019790;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<>c.<GetNumAsteroidSectors>b__7_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_201976C:
            return System.Linq.Enumerable.Count<object>(sectors, x20); // tail call
            L_2019790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20192E0 Offset: 0x20192E0
        private IEnumerable<AsteroidType> GetMissingAsteroidTypes(IEnumerable<SectorBlueprint> sectors, WorldGeneratorSettings settings)
        {
            if ((*(0x3B0B4A9) & 1) != 0) {
                x1 = sectors;
                x19 = settings;
                x2 = settings;
                x20 = sectors;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8));
                goto L_2019320;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8));
            *(0x3B0B4A9) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.<GetMissingAsteroidTypes>d__8));
            L_2019320:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2019390;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this);
            MEM64(x0 + 0x48) = sectors;
            IL2CPP_WRITE_BARRIER((x0 + 0x48), sectors);
            MEM64(x0 + 0x30) = settings;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), settings);
            return x0;
            L_2019390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2019794 Offset: 0x2019794
        private int GetSectorCountOfAsteroidType(IEnumerable<SectorBlueprint> sectors, AsteroidType asteroidType)
        {
            if ((*(0x3B0B4AA) & 1) != 0) {
                x0 = this;
                x1 = sectors;
                x19 = sectors;
                x2 = asteroidType;
                x21 = asteroidType;
                goto L_20197F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B4AA) = 1;
            L_20197F0:
            if (sectors == 0) goto L_20199C0;
            if (MEM16(MEM64(sectors) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
                goto L_201982C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorBlueprint>);
            x10 = (MEM64(MEM64(sectors) + 0xB0) + 8);
            x8 = MEM64(sectors);
            x9 = MEM16(MEM64(sectors) + 0x12A);
            L_2019814:
            if (MEM64(x10 - 0x8) == x1) goto L_201983C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2019814;
            }
            L_201982C:
            il2cpp_helper_0xB00148(sectors);
            goto L_2019848;
            L_201983C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2019848:
            t1 = INDIRECT_CALL(MEM64(x0))(sectors, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_20199C4;
            }
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<SectorBlueprint>));
            L_2019878:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20198A8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2019890:
            if (MEM64(x10 - 0x8) == x1) goto L_20198B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2019890;
            }
            L_20198A8:
            il2cpp_helper_0xB00148(x19);
            goto L_20198C4;
            L_20198B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20198C4:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2019944;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2019904;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20198EC:
            if (MEM64(x10 - 0x8) == x1) goto L_2019914;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20198EC;
            }
            L_2019904:
            il2cpp_helper_0xB00148(x19);
            goto L_2019920;
            L_2019914:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2019920:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.DoesSectorHaveAsteroidType(t3, t3, asteroidType);
            x0 = t4;
            x20 = (x20 + (t4 & 1));
            goto L_2019878;
            L_2019944:
            x21 = 0;
            L_2019948:
            if (x19 == 0) goto L_20199A4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_201997C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2019964:
            if (MEM64(x10 - 0x8) == x1) goto L_201998C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2019964;
            }
            L_201997C:
            il2cpp_helper_0xB00148(x19);
            goto L_2019998;
            L_201998C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2019998:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20199A4:
            if (x21 != 0) goto L_20199C8;
            return x20;
            L_20199C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20199C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20199C8:
            il2cpp_helper_0xAF5570(x21);
            x20 = 0;
            goto L_20199E0;
            L_20199E0:
            if (x1 != 1) goto L_20199F8;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_2019948;
            L_20199F8:
            if (x19 == 0) {
                x20 = x0;
                x21 = 0;
                goto L_2019A5C;
            }
            x20 = x0;
            x21 = 0;
            L_2019A04:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2019A34;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2019A1C:
            if (MEM64(x10 - 0x8) == x1) goto L_2019A44;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2019A1C;
            }
            L_2019A34:
            il2cpp_helper_0xB00148(x19);
            goto L_2019A50;
            L_2019A44:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2019A50:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2019A5C:
            if (x21 != 0) goto L_2019A68;
            _Unwind_Resume(x20);
            L_2019A68:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_2019A04;
            }
            x20 = x0;
            goto L_2019A5C;
        }

        // RVA: 0x2019AB4 Offset: 0x2019AB4
        private bool DoesSectorHaveAsteroidType(SectorBlueprint sector, AsteroidType asteroidType)
        {
            if ((*(0x3B0B4AB) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = asteroidType;
                x2 = asteroidType;
                x20 = sector;
                goto L_2019AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4AB) = 1;
            L_2019AE4:
            if (sector == 0) goto L_2019B1C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(sector + 0x38);
                goto L_2019B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(sector + 0x38);
            L_2019B04:
            return UnityEngine.Object.op_Equality(x20, asteroidType); // tail call
            L_2019B1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
