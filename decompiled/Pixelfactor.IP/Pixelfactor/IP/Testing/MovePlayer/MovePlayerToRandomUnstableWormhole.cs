// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing.MovePlayer
// TypeDefIndex: 965
// ============================================================================
namespace Pixelfactor.IP.Testing.MovePlayer
{
    public static class MovePlayerToRandomUnstableWormhole
    {
        // ---- Methods ----

        // RVA: 0x1ECE2E4 Offset: 0x1ECE2E4
        public static void Move()
        {
            if ((*(0x3B0A88B) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECE338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Could not find unstable wormhole" /* string literal */);
            *(0x3B0A88B) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECE338:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ECE34C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ECE34C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ECE420;
            if (MEM32(x0 + 0xE0) != 0) goto L_1ECE364;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1ECE364:
            if (*(0x3B067FB) != 0) goto L_1ECE384;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECE384:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ECE398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ECE398:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECE460;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1ECE3CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1ECE3CC:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1ECE420;
            t3 = Pixelfactor.IP.Testing.MovePlayer.MovePlayerToRandomUnstableWormhole.PickRandomWormhole();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t3;
                goto L_1ECE3FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t3;
            L_1ECE3FC:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_1ECE42C;
            return Pixelfactor.IP.Testing.MovePlayer.MovePlayerToRandomUnstableWormhole.TryMoveToRandomWormhole(x19); // tail call
            L_1ECE420:
            return;
            L_1ECE42C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Could not find unstable wormhole" /* string literal */);
                goto L_1ECE44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Could not find unstable wormhole" /* string literal */);
            L_1ECE44C:
            UnityEngine.Debug.Log(MEM64(x19)); // tail call
            return;
            L_1ECE460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECE834 Offset: 0x1ECE834
        private static bool TryMoveToRandomWormhole(Wormhole wormhole)
        {
            if ((*(0x3B0A88C) & 1) != 0) {
                x0 = wormhole;
                x20 = wormhole;
                goto L_1ECE870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Quaternion>..ctor()));
            *(0x3B0A88C) = 1;
            L_1ECE870:
            if (wormhole == 0) goto L_1ECE9B8;
            if (MEM64(wormhole + 0x68) == 0) {
                x0 = MEM64(wormhole + 0x68);
                goto L_1ECE9B8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(wormhole + 0x68)) + 0x1B8))(MEM64(wormhole + 0x68), MEM64(MEM64(MEM64(wormhole + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t2 = UnityEngine.Component.get_transform(wormhole);
            if (t2 == 0) {
                x0 = t2;
                goto L_1ECE9B8;
            }
            t3 = UnityEngine.Transform.get_forward(t2);
            if (MEM64(wormhole + 0x68) == 0) {
                x0 = t3;
                goto L_1ECE9B8;
            }
            t4 = UnityEngine.Component.get_transform(wormhole);
            if (t4 == 0) {
                x0 = t4;
                goto L_1ECE9B8;
            }
            UnityEngine.Transform.get_forward(t4);
            if (*(0x3B06671) != 0) {
                f10 = (f2 + (f2 * 0x43960000));
                f11 = (-f2);
                f12 = (-f1);
                f13 = (-f0);
                f8 = (f0 + (f0 * 0x43960000));
                f9 = (f1 + (f1 * 0x43960000));
                x19 = MEM64(MEM64(wormhole + 0x68) + 0x20);
                x20 = &slot(methodof(System.Nullable<Quaternion>..ctor()));
                goto L_1ECE930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            f10 = (f2 + (f2 * 0x43960000));
            f11 = (-f2);
            f12 = (-f1);
            f13 = (-f0);
            f8 = (f0 + (f0 * 0x43960000));
            f9 = (f1 + (f1 * 0x43960000));
            x19 = MEM64(MEM64(wormhole + 0x68) + 0x20);
            x20 = &slot(methodof(System.Nullable<Quaternion>..ctor()));
            L_1ECE930:
            t5 = UnityEngine.Quaternion.LookRotation(0, x1);
            local_18 = 0;
            local_20 = 0;
            local_28 = 0;
            System.Nullable<Quaternion>.ctor((sp + 0x18), MEM64(x20));
            local_0 = 0;
            local_10 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, sp, x2);
            return 1;
            L_1ECE9B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECE464 Offset: 0x1ECE464
        private static Wormhole PickRandomWormhole()
        {
            if ((*(0x3B0A88D) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<Wormhole>));
                goto L_1ECE534;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Wormhole>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Wormhole>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Wormhole>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Wormhole>));
            *(0x3B0A88D) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<Wormhole>));
            L_1ECE534:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECE7B0;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECE57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECE57C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1ECE59C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1ECE59C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ECE5B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ECE5B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECE7B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1ECE7B0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t1;
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Wormhole>()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<Wormhole>.Add()));
            L_1ECE620:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ECE74C;
            }
            if (local_28 == 0) {
                x0 = local_28;
                goto L_1ECE7A4;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_28, 8);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ECE620;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t4;
            L_1ECE664:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1ECE6F4;
            }
            if (local_28 == 0) {
                x0 = t5;
                goto L_1ECE70C;
            }
            if (MEM8(local_28 + 0x30) == 0) {
                x0 = t5;
                goto L_1ECE664;
            }
            if (MEM64(local_28 + 0xB8) == 0) {
                x0 = t5;
                goto L_1ECE714;
            }
            if (MEM8(MEM64(local_28 + 0xB8) + 0x30) == 0) {
                x0 = t5;
                goto L_1ECE664;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t5;
                goto L_1ECE71C;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x10 = MEM64(x27);
                x8 = MEM64(local_28 + 0xB8);
                goto L_1ECE6D8;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = MEM64(local_28 + 0xB8);
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), MEM64(local_28 + 0xB8));
            goto L_1ECE664;
            L_1ECE6D8:
            System.Collections.Generic.List<object>.AddWithResize(x19, x8);
            goto L_1ECE664;
            L_1ECE6F4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x20 = 0;
                goto L_1ECE620;
            }
            x20 = 0;
            goto L_1ECE7A8;
            L_1ECE70C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECE7A4;
            L_1ECE714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECE7A4;
            L_1ECE71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECE7A4;
            L_1ECE74C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_1ECE758:
            t6 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x19);
            return t6;
            L_1ECE7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECE7A8:
            il2cpp_helper_0xAF5570(x20);
            L_1ECE7B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECE7D0;
            L_1ECE7D0:
            local_10 = x0;
            if (x1 != 1) goto L_1ECE804;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t7) == 0) goto L_1ECE758;
            il2cpp_helper_0xAF5570(MEM64(t7));
            L_1ECE804:
            x20 = 0;
            goto L_1ECE810;
            L_1ECE810:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x20 != 0) goto L_1ECE828;
            _Unwind_Resume(x0);
            L_1ECE828:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
