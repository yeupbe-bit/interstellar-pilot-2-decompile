// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1501
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class RenameSectorsSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FFE96C Offset: 0x1FFE96C
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3FC) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FFE9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Renaming sectors" /* string literal */);
            *(0x3B0B3FC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FFE9EC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FFEA04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FFEA04:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFEA44;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Renaming sectors" /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFEA30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Renaming sectors" /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFEA30:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_1FFEA44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FFEA54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FFEA54:
            if (*(0x3B067FB) != 0) goto L_1FFEA74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFEA74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FFEA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FFEA88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFEAF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FFEAF8;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            L_1FFEAC0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FFEADC;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.NameSectorForEngine(0);
            goto L_1FFEAC0;
            L_1FFEADC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FFEAE8:
            return;
            L_1FFEAF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFEB00:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FFEB34;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1FFEAE8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1FFEB34:
            x19 = 0;
            goto L_1FFEB40;
            L_1FFEB40:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1FFEB58;
            _Unwind_Resume(x20);
            L_1FFEB58:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFEB64 Offset: 0x1FFEB64
        private static void NameSectorForEngine(Sector sector)
        {
            if ((*(0x3B0B3FD) & 1) != 0) {
                x19 = sector;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFEBD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Sector, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c.<NameSectorForEngine>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c));
            *(0x3B0B3FD) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFEBD8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FFEBE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FFEBE8:
            if (*(0x3B067FB) != 0) goto L_1FFEC08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFEC08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FFEC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FFEC1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFECFC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c));
                goto L_1FFEC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c));
            L_1FFEC48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FFECB0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Sector, string>));
                goto L_1FFEC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Sector, string>));
            L_1FFEC6C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFECFC;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.<>c.<NameSectorForEngine>b__1_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1FFECB0:
            t1 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t2 = System.Linq.Enumerable.ToArray<object>(t1);
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RenameSectorsSeeder.NameSector(t2);
            if (sector == 0) {
                x0 = t3;
                goto L_1FFECFC;
            }
            MEM64(sector + 0xB0) = t3;
            IL2CPP_WRITE_BARRIER((sector + 0xB0), t3); // tail call
            return;
            L_1FFECFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFED00 Offset: 0x1FFED00
        private static string NameSector(IEnumerable<string> existingNames)
        {
            if ((*(0x3B0B3FE) & 1) != 0) {
                x19 = existingNames;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = &slot("" /* string literal */);
                goto L_1FFED84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Could not generate name for new sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0B3FE) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot("" /* string literal */);
            L_1FFED84:
            local_c = 0;
            local_28 = MEM64(x21);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FFEDA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FFEDA0:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1FFEDC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1FFEDC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FFEDD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FFEDD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FFEF84;
            if (MEM8(x22 + 0xB16) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130);
                goto L_1FFEE00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130);
            L_1FFEE00:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FFEE10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1FFEE10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FFEF84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) == 0) goto L_1FFEF84;
            if (MEM8(x22 + 0xB16) != 0) {
                f8 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) + 0x18);
                goto L_1FFEE44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            f8 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) + 0x18);
            x0 = MEM64(x20);
            L_1FFEE44:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FFEE54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1FFEE54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FFEF84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) == 0) goto L_1FFEF84;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f9 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) + 0x20);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFEE84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f9 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) + 0x20);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFEE84:
            if (*(0x3B067FB) != 0) goto L_1FFEEA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFEEA4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FFEEB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FFEEB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFEF84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1FFEF84;
            if (x21 == 0) goto L_1FFEF84;
            t1 = Pixelfactor.IP.Engine.SectorNaming.SectorNamer.TryGenerateName(x21, existingNames, 0x14, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x170), (sp + 0x28), 0, x6);
            if ((t1 & 1) == 0) goto L_1FFEF00;
            x0 = MEM64(x21);
            goto L_1FFEF6C;
            L_1FFEF00:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Unknown " /* string literal */);
                x20 = &slot("Could not generate name for new sector" /* string literal */);
                goto L_1FFEF28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Unknown " /* string literal */);
            x20 = &slot("Could not generate name for new sector" /* string literal */);
            L_1FFEF28:
            UnityEngine.Debug.LogError(MEM64(x20));
            t2 = UnityEngine.Random.Range(0x65, 0x369);
            local_c = t2;
            t3 = System.Int32.ToString((sp + 12));
            t4 = System.String.Concat(MEM64(x19), t3);
            local_28 = t4;
            x0 = t4;
            L_1FFEF6C:
            return x0;
            L_1FFEF84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFEF88 Offset: 0x1FFEF88
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
