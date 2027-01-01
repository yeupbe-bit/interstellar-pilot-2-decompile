// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1460
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateGasCloudsSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FF0728 Offset: 0x1FF0728
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3A7) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x22 = 0x3b0b000;
                goto L_1FF07D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Creating gas clouds..." /* string literal */);
            *(0x3B0B3A7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x22 = 0x3b0b000;
            L_1FF07D8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF07F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF07F0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF0828;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Creating gas clouds..." /* string literal */);
                goto L_1FF0814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Creating gas clouds..." /* string literal */);
            L_1FF0814:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF0828:
            if (world == 0) goto L_1FF0A10;
            if (MEM64(world + 0x70) == 0) goto L_1FF0A10;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF0A10;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x48);
                goto L_1FF0858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x48);
            L_1FF0858:
            if (*(0x3B067FB) != 0) goto L_1FF0878;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FF0878:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FF088C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FF088C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF0A10;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FF0A10;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x25 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FF08E4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF09D0;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1FF0A00;
            }
            if (MEM8(x20 + 0x118) == 0) {
                x0 = t3;
                goto L_1FF0910;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_1FF0A04;
            }
            if (MEM8(x23 + 0x24) == 0) {
                x0 = t3;
                goto L_1FF08E4;
            }
            x0 = t3;
            L_1FF0910:
            if (MEM8(x20 + 0x11A) == 0) goto L_1FF0924;
            if (x23 == 0) goto L_1FF0A0C;
            if (MEM8(x23 + 0x25) == 0) goto L_1FF08E4;
            L_1FF0924:
            t4 = UnityEngine.Random.get_value();
            if (x23 == 0) goto L_1FF0A08;
            if (t4 >= 0) goto L_1FF08E4;
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(x23 + 0x18));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t5;
                goto L_1FF095C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t5;
            L_1FF095C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FF08E4;
            }
            t7 = UnityEngine.Random.Range(0, x1);
            t8 = UnityEngine.Random.Range(0, x1);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateAsteroidClustersSeeder.CreateGasCloud(x20, x21, x2, x3);
            goto L_1FF08E4;
            L_1FF09D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FF09DC:
            return;
            L_1FF0A00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF0A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF0A08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF0A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF0A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF0A44;
            L_1FF0A44:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF0A78;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1FF09DC;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x19 = x0;
            L_1FF0A78:
            x20 = 0;
            goto L_1FF0A84;
            L_1FF0A84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FF0A9C;
            _Unwind_Resume(x19);
            L_1FF0A9C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF0AA8 Offset: 0x1FF0AA8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
