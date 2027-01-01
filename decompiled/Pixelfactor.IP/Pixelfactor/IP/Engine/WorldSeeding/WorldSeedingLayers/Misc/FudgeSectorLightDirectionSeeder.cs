// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Misc
// TypeDefIndex: 1534
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Misc
{
    public class FudgeSectorLightDirectionSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x200A198 Offset: 0x200A198
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B441) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_200A268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Misc.FudgeSectorLightDirectionSeeder.<>c.<SeedLayer>b__0_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Misc.FudgeSectorLightDirectionSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Setting up nicer sector light directions" /* string literal */);
            *(0x3B0B441) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_200A268:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200A280;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200A280:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200A2C0;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Setting up nicer sector light directions" /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200A2AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Setting up nicer sector light directions" /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_200A2AC:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_200A2C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_200A2D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_200A2D0:
            if (*(0x3B067FB) != 0) goto L_200A2F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_200A2F0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200A304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200A304:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200A714;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_200A714;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_14 = *(0x2ADDC54);
            local_10 = *(0x2ADDC48);
            local_c = *(0x2ADDBE8);
            local_8 = *(0x2ADE790);
            local_30 = local_18;
            local_40 = local_28;
            f13 = *(0x2B4290C);
            x0 = t2;
            x19 = &slot(typeof(UnityEngine.Quaternion));
            x20 = 0x3b06000;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x25 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            x26 = 0x3b06000;
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Misc.FudgeSectorLightDirectionSeeder.<>c));
            L_200A3A8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200A6C4;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_200A708;
            }
            if (MEM8(x26 + 0x670) != 0) {
                f8 = MEM64(x22 + 0x7C);
                f9 = MEM64(x22 + 0x74);
                x0 = t3;
                goto L_200A3DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x26 + 0x670) = x29;
            f8 = MEM64(x22 + 0x7C);
            f9 = MEM64(x22 + 0x74);
            L_200A3DC:
            if (((f8 * MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8)) + ((f8 * MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8)) + (f9 * MEM64(MEM64(MEM64(x19) + 0xB8))))) > f13) goto L_200A3A8;
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x22, 0x100);
            if (t4 == 0) {
                x0 = t4;
                goto L_200A3A8;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = t4;
                x8 = MEM64(x28);
                goto L_200A438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = t4;
            x8 = MEM64(x28);
            L_200A438:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x24 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_200A4B0;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_200A458;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x28);
            L_200A458:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_200A718;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Misc.FudgeSectorLightDirectionSeeder.<>c.<SeedLayer>b__0_0()));
            MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x28) + 0xB8) + 0x8), x0);
            x24 = x0;
            x25 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            L_200A4B0:
            t5 = System.Linq.Enumerable.FirstOrDefault<object>(x23, x24);
            if (t5 == 0) {
                x0 = t5;
                goto L_200A70C;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_200A710;
            }
            UnityEngine.Transform.get_localPosition(t6);
            if (*(0x3B0670F) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                goto L_200A504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = x29;
            f10 = f1;
            f11 = f2;
            f9 = f0;
            L_200A504:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_200A51C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_200A51C:
            if (sqrt(((f11 * f11) + ((f9 * f9) + (f10 * f10)))) <= *(0x2ADDC54)) goto L_200A550;
            f14 = (f9 / sqrt(((f11 * f11) + ((f9 * f9) + (f10 * f10)))));
            f15 = (f11 / sqrt(((f11 * f11) + ((f9 * f9) + (f10 * f10)))));
            f8 = (f10 / sqrt(((f11 * f11) + ((f9 * f9) + (f10 * f10)))));
            goto L_200A57C;
            L_200A550:
            if (*(0x3B0666F) != 0) goto L_200A56C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            *(0x3B0666F) = x29;
            L_200A56C:
            f14 = MEM32(MEM64(MEM64(x21) + 0xB8));
            f15 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x4);
            L_200A57C:
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (MEM8(x20 + 0x66E) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f3;
                f9 = f0;
                goto L_200A5E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x20 + 0x66E) = x29;
            f10 = f1;
            f11 = f2;
            f12 = f3;
            f9 = f0;
            L_200A5E0:
            t7 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (abs(((f15 * f2) + ((f14 * f0) + (f8 * f1)))) <= ?) {
                x0 = t7;
                goto L_200A3A8;
            }
            t8 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            MEM64(x22 + 0x74) = (((MEM32(x22 + 0x78) * f2) + ((MEM32(x22 + 0x80) * f0) + (MEM32(x22 + 0x74) * f3))) - (MEM32(x22 + 0x7C) * f1));
            MEM64(x22 + 0x7C) = ((f18 + (f16 + f17)) - f19);
            MEM64(x22 + 0x7C) = ((f20 + (f22 + (MEM32(x22 + 0x7C) * f3))) - (MEM32(x22 + 0x78) * f0));
            MEM64(x22 + 0x84) = ((f16 - (MEM32(x22 + 0x78) * f1)) - (MEM32(x22 + 0x7C) * f2));
            x0 = t8;
            goto L_200A3A8;
            L_200A6C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_200A6D8:
            return;
            L_200A708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200A70C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200A710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200A714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200A718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200A768;
            L_200A768:
            if (x1 != 1) {
                x19 = x0;
                goto L_200A7A4;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t9) == 0) goto L_200A6D8;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x19 = x0;
            L_200A7A4:
            x20 = 0;
            goto L_200A7B0;
            L_200A7B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_200A7D0;
            _Unwind_Resume(x19);
            L_200A7D0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200A7DC Offset: 0x200A7DC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
