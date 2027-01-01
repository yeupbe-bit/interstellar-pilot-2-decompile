// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.TraderHeatmapSeed
// TypeDefIndex: 1517
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.TraderHeatmapSeed
{
    public class TraderHeatmapSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x20063F4 Offset: 0x20063F4
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B42A) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2006434;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding trader heatmap..." /* string literal */);
            *(0x3B0B42A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2006434:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2006444;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2006444:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_200647C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Seeding trader heatmap..." /* string literal */);
                goto L_2006468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Seeding trader heatmap..." /* string literal */);
            L_2006468:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_200647C:
        }

        // RVA: 0x2006488 Offset: 0x2006488
        public static void SeedHeatmap()
        {
            if ((*(0x3B0B42B) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<Fleet>));
                x20 = 0x3b0b000;
                goto L_2006568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Fleet>));
            *(0x3B0B42B) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<Fleet>));
            x20 = 0x3b0b000;
            L_2006568:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_20067C4;
            System.Collections.Generic.List<object>.ctor(x0, 0x3e8);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = x0;
                goto L_20065B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            L_20065B4:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_20065D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_20065D4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20065E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20065E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20067C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_20067C4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<Fleet>.AddRange()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            x27 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<Fleet>()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_2006658:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20066A4;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_200667C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_200667C:
            t3 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(x21);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_2006658;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_20067C0;
            }
            System.Collections.Generic.List<object>.AddRange(x20, MEM64(x21 + 0x1A8));
            goto L_2006658;
            L_20066A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_20066B0:
            Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<object>(x20);
            t4 = System.Collections.Generic.List<object>.GetEnumerator(x20);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x21 = 1;
            x22 = 0x1;
            L_20066E8:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2006780;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_20067B4;
            }
            if (MEM32(x20 + 0x40) > 0x10) {
                x0 = t5;
                goto L_20066E8;
            }
            if (((x21 << MEM32(x20 + 0x40)) & x22) == 0) {
                x0 = t5;
                goto L_20066E8;
            }
            Pixelfactor.IP.Engine.Fleet.InvalidateCargoUsageStats(x20);
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2006734;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2006734:
            if (MEM8(x24 + 0x7FB) != 0) goto L_2006748;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x24 + 0x7FB) = x21;
            L_2006748:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_200675C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_200675C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20067BC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48);
                goto L_20067B8;
            }
            Pixelfactor.IP.Engine.TraderHeatmap.TraderHeatmapModule.ConsiderFleet(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48), x20);
            goto L_20066E8;
            L_2006780:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2006794:
            return;
            L_20067B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20067B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20067BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20067C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20067C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20067F0;
            L_20067F0:
            if (x1 != 1) {
                x21 = x0;
                goto L_2006824;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_20066B0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x21 = x0;
            L_2006824:
            x22 = 0;
            goto L_2006830;
            L_2006830:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 == 0) goto L_20068A8;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_2006884;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_2006794;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x21 = x0;
            L_2006884:
            x19 = 0;
            goto L_2006890;
            L_2006890:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_20068B0;
            L_20068A8:
            _Unwind_Resume(x21);
            L_20068B0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20068BC Offset: 0x20068BC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
