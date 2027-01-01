// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11549
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarGenerator : MonoBehaviour
    {
        // ---- Fields ----
        public AvatarResourceLoader AvatarResourceLoader; // 0x18

        // ---- Methods ----

        // RVA: 0x1D64BC4 Offset: 0x1D64BC4
        public AvatarData GenerateRandom(AvatarProfile profile, bool isMale, Random random)
        {
            local_18 = this;
            if ((*(0x3B09C9E) & 1) != 0) {
                x1 = profile;
                x19 = &slot(typeof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_0));
                x2 = isMale;
                x20 = profile;
                x22 = random;
                x24 = isMale;
                x3 = random;
                goto L_1D64D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarDataAsset));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarData));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AvatarAsset>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<AvatarAsset>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<AvatarProfileLayer>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<AvatarAsset>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarAssetColourChannel>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarLayerType>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarAssetColourChannel>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarLayerType>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarLayerType>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarAssetColourChannel>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AvatarAsset, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AvatarProfileLayer, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarDataAsset>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarAssetColourChannel>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarLayerType>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_1.<GenerateRandom>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_1));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_2.<GenerateRandom>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_2));
            *(0x3B09C9E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_0));
            L_1D64D20:
            local_58 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1D651C0;
            System.Object.ctor(x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = x0;
                goto L_1D64D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = x0;
            L_1D64D5C:
            t1 = UnityEngine.Object.op_Equality(profile, 0);
            if ((t1 & 1) != 0) goto L_1D651E0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Avatars.AvatarData));
            if (x0 == 0) goto L_1D651C0;
            local_10 = random;
            Pixelfactor.IP.Avatars.AvatarData.ctor(x0);
            MEM32(x23 + 0x10) = ((isMale & 1) == 0 ? (1 + 1) : 1);
            if (this.AvatarResourceLoader == 0) goto L_1D651C0;
            local_8 = x0;
            if (MEM64(this.AvatarResourceLoader + 0x20) == 0) {
                x0 = MEM64(this.AvatarResourceLoader + 0x20);
                goto L_1D651C0;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.AvatarResourceLoader + 0x20));
            local_50 = local_20;
            local_60 = local_30;
            x0 = t2;
            x19 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<AvatarProfileLayer>()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<AvatarLayerType>.MoveNext()));
            x22 = &slot(typeof(System.Func<AvatarProfileLayer, bool>));
            L_1D64DFC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D650D4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_1));
            if (x0 == 0) goto L_1D651A0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x23);
            MEM64(x0 + 0x10) = local_30;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), local_30);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_2));
            if (x0 == 0) goto L_1D651A4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x0);
            if (profile == 0) goto L_1D6519C;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D651A8;
            System.Func<object, bool>.ctor(x0, MEM64((x0 + 0x18)), local_b0);
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(profile + 0x28), x0);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            if (MEM64((x0 + 0x10)) == 0) goto L_1D64DFC;
            if (MEM64((x0 + 0x18)) == 0) goto L_1D651AC;
            if (MEM64(MEM64((x0 + 0x18)) + 0x18) == 0) goto L_1D651B0;
            if (MEM32(MEM64(MEM64((x0 + 0x18)) + 0x18) + 0x10) == 1) {
                x24 = (x0 + 0x18);
                x25 = x0;
                x26 = (x0 + 0x10);
                x8 = MEM64((x0 + 0x10));
                goto L_1D64F34;
            }
            if (MEM32(MEM64(MEM64((x0 + 0x18)) + 0x18) + 0x10) != 2) {
                x24 = (x0 + 0x18);
                x25 = x0;
                goto L_1D64F68;
            }
            if (MEM8(MEM64((x0 + 0x10)) + 0x21) == 0) goto L_1D64DFC;
            if (MEM8(MEM64((x0 + 0x10)) + 0x23) == 0) {
                x24 = (x0 + 0x18);
                x25 = x0;
                goto L_1D64F68;
            }
            t5 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(x0);
            if (MEM64((x0 + 0x10)) != 0) {
                f0 = t5;
                x24 = (x0 + 0x18);
                x25 = x0;
                x8 = MEM64((x0 + 0x10));
                goto L_1D64F5C;
            }
            goto L_1D651C4;
            L_1D64F34:
            if (MEM8(x8 + 0x20) == 0) goto L_1D64DFC;
            if (MEM8(x8 + 0x22) == 0) goto L_1D64F68;
            t6 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(x0);
            if (MEM64(x26) == 0) goto L_1D651DC;
            f0 = t6;
            x8 = MEM64(x26);
            L_1D64F5C:
            if (f0 >= MEM32(x8 + 0x1C)) goto L_1D64DFC;
            L_1D64F68:
            if (MEM64(x24) == 0) goto L_1D651B4;
            if (MEM64(MEM64(x24) + 0x10) == 0) goto L_1D651B8;
            if (this.AvatarResourceLoader == 0) {
                x0 = this.AvatarResourceLoader;
                goto L_1D651BC;
            }
            t7 = Pixelfactor.IP.Avatars.AvatarResourceLoader.GetAssetsByLayerId(this.AvatarResourceLoader, MEM32(MEM64(MEM64(x24) + 0x10) + 0x18));
            if (t7 == 0) {
                x0 = t7;
                goto L_1D64DFC;
            }
            t8 = System.Linq.Enumerable.Any<object>(t7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1D64DFC;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<AvatarAsset, bool>));
            if (x0 == 0) goto L_1D651C8;
            System.Func<object, bool>.ctor(x0, x25, methodof(Pixelfactor.IP.Avatars.AvatarGenerator.<>c__DisplayClass1_2.<GenerateRandom>b__1()));
            System.Linq.Enumerable.Where<object>(t7, x0);
            il2cpp_helper_0x1D66858(x0); // tail call
            return x0;
            L_1D650D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<AvatarAssetColourChannel>.MoveNext()));
            x27 = x0;
            L_1D650F4:
            if (this.AvatarResourceLoader == 0) goto L_1D651C0;
            if (MEM64(this.AvatarResourceLoader + 0x40) == 0) {
                x0 = MEM64(this.AvatarResourceLoader + 0x40);
                goto L_1D651C0;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.AvatarResourceLoader + 0x40));
            x0 = t9;
            L_1D6511C:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x38));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1D6515C;
            }
            if (profile == 0) {
                x0 = t10;
                goto L_1D65194;
            }
            if (MEM64(profile + 0x30) == 0) {
                x0 = MEM64(profile + 0x30);
                goto L_1D65198;
            }
            Pixelfactor.IP.Avatars.AvatarColourSettings.GetRandomColourChannelColour(MEM64(profile + 0x30), x21, MEM32(x23 + 0x10), x27);
            Pixelfactor.IP.Avatars.AvatarData.SetColour(x19, x21, x2);
            goto L_1D6511C;
            L_1D6515C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x38));
            return x19;
            L_1D65194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D65198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D6519C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D651E0:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("profile is required" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Avatars.AvatarGenerator.GenerateRandom()));
            il2cpp_helper_0xB0EA70(x0);
            goto L_1D65328;
            L_1D65328:
            if (x1 != 1) goto L_1D6536C;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t11) == 0) {
                x19 = x0;
                x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<AvatarAssetColourChannel>.MoveNext()));
                goto L_1D650F4;
            }
            il2cpp_helper_0xAF5570(MEM64(t11));
            L_1D6536C:
            x19 = x0;
            x24 = 0;
            goto L_1D6537C;
            L_1D6537C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x24 != 0) goto L_1D6539C;
            _Unwind_Resume(x19);
            L_1D6539C:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D65438 Offset: 0x1D65438
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
