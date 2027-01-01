// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11557
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarResourceLoader : MonoBehaviour
    {
        // ---- Fields ----
        public string SpritesPath; // 0x18
        public List<AvatarLayerType> LayerTypes; // 0x20
        private List<AvatarAsset> avatarAssets; // 0x28
        private Dictionary<int, AvatarLayerType> layerTypesById; // 0x30
        private Dictionary<int, List<AvatarAsset>> assetsByLayerId; // 0x38
        public List<AvatarAssetColourChannel> ColourChannels; // 0x40

        // ---- Methods ----

        // RVA: 0x1D658E4 Offset: 0x1D658E4
        public void Load()
        {
            if ((*(0x3B09CA4) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.Avatars.AvatarResourceLoader.LoadAll<Sprite>()));
                goto L_1D659EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Avatars.AvatarResourceLoader.LoadAll<Sprite>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, AvatarLayerType>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, AvatarLayerType>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<AvatarAsset>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<AvatarAsset>>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarLayerType>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarLayerType>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarLayerType>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarAsset>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarAsset>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarLayerType>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarAsset>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AvatarAsset>));
            *(0x3B09CA4) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.Avatars.AvatarResourceLoader.LoadAll<Sprite>()));
            L_1D659EC:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Avatars.AvatarResourceLoader.LoadAll<object>(this.SpritesPath);
            if (this.layerTypesById == 0) {
                x0 = t1;
                goto L_1D65E9C;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.layerTypesById);
            if (this.LayerTypes == 0) {
                x0 = this.LayerTypes;
                x20 = t1;
                goto L_1D65E9C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.LayerTypes);
            local_20 = local_0;
            local_30 = local_10;
            x0 = t2;
            x20 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<AvatarLayerType>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.Dictionary<int, AvatarLayerType>.Add()));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerable<Sprite>));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<AvatarLayerType>.Dispose()));
            L_1D65A6C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D65A9C;
            }
            if (local_10 == 0) {
                x0 = t3;
                x2 = local_10;
                goto L_1D65E94;
            }
            if (this.layerTypesById == 0) {
                x0 = this.layerTypesById;
                x2 = local_10;
                goto L_1D65E98;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.layerTypesById, MEM32(local_10 + 0x18), local_10);
            goto L_1D65A6C;
            L_1D65A9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (this.avatarAssets == 0) goto L_1D65E9C;
            MEM32(this.avatarAssets + 0x18) = 0;
            MEM32(this.avatarAssets + 0x1C) = (MEM32(this.avatarAssets + 0x1C) + 1);
            if (MEM32(this.avatarAssets + 0x18) < 1) {
                x2 = MEM32(this.avatarAssets + 0x18);
                goto L_1D65AD4;
            }
            System.Array.Clear(MEM64(this.avatarAssets + 0x10), 0, MEM32(this.avatarAssets + 0x18));
            L_1D65AD4:
            if (x20 == 0) goto L_1D65E9C;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1D65B08;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D65AF0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D65B18;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D65AF0;
            }
            L_1D65B08:
            il2cpp_helper_0xB00148(x20);
            goto L_1D65B24;
            L_1D65B18:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D65B24:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x20 = t4;
                goto L_1D65EC4;
            }
            x0 = t4;
            x20 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List<AvatarAsset>.Add()));
            x22 = &slot(methodof(System.Collections.Generic.Dictionary<int, List<AvatarAsset>>.set_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List<AvatarAsset>..ctor()));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<int, List<AvatarAsset>>.TryGetValue()));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1D65B68:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1D65B98;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D65B80:
            if (MEM64(x10 - 0x8) == x1) goto L_1D65BA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D65B80;
            }
            L_1D65B98:
            il2cpp_helper_0xB00148(x20);
            goto L_1D65BB4;
            L_1D65BA8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D65BB4:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D65E08;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1D65BF4;
            }
            x0 = t5;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D65BDC:
            if (MEM64(x10 - 0x8) == x1) goto L_1D65C04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D65BDC;
            }
            L_1D65BF4:
            il2cpp_helper_0xB00148(x20);
            goto L_1D65C10;
            L_1D65C04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D65C10:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.Avatars.AvatarResourceLoader.LoadAvatarAssetFromSprite(this, t6);
            if (t7 == 0) {
                x0 = t7;
                x25 = t7;
                goto L_1D65D08;
            }
            if (MEM64(t7 + 0x18) == 0) {
                x0 = t7;
                x25 = t7;
                goto L_1D65D10;
            }
            if (this.assetsByLayerId == 0) {
                x0 = this.assetsByLayerId;
                x25 = t7;
                goto L_1D65D18;
            }
            t8 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.assetsByLayerId, MEM32(MEM64(t7 + 0x18) + 0x18), (sp + 0x18));
            if ((t8 & 1) != 0) {
                x25 = t7;
                goto L_1D65CA0;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<AvatarAsset>));
            if (x0 == 0) {
                x25 = t7;
                goto L_1D65D30;
            }
            System.Collections.Generic.List<object>.ctor(x0);
            local_18 = x0;
            if (MEM64(t7 + 0x18) == 0) {
                x25 = t7;
                goto L_1D65D38;
            }
            if (this.assetsByLayerId == 0) {
                x0 = this.assetsByLayerId;
                x25 = t7;
                goto L_1D65D40;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.assetsByLayerId, MEM32(MEM64(t7 + 0x18) + 0x18), x0);
            x25 = t7;
            L_1D65CA0:
            if (x0 == 0) goto L_1D65D20;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1D65D28;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = MEM64(x21);
                goto L_1D65CF0;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x25;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), x25);
            goto L_1D65B68;
            L_1D65CF0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x25);
            goto L_1D65B68;
            L_1D65D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D65E9C;
            L_1D65D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D65E9C;
            L_1D65D18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D65E9C;
            L_1D65D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D65E9C;
            L_1D65D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D65E9C;
            L_1D65D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D65E9C;
            L_1D65D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D65E9C;
            L_1D65D40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D65E9C;
            L_1D65E08:
            x19 = 0;
            L_1D65E0C:
            if (x20 == 0) goto L_1D65E70;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1D65E48;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D65E30:
            if (MEM64(x10 - 0x8) == x1) goto L_1D65E58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D65E30;
            }
            L_1D65E48:
            il2cpp_helper_0xB00148(x20);
            goto L_1D65E64;
            L_1D65E58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D65E64:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D65E70:
            if (x19 != 0) goto L_1D65EC8;
            return;
            L_1D65E94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D65E98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D65E9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t10 = __cxa_allocate_exception(8);
            MEM64(t10) = MEM64(x25);
            t11 = __cxa_throw(t10);
            IL2CPP_THROW_NULL_REFERENCE(t11);
            L_1D65EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D65EC8:
            il2cpp_helper_0xAF5570(x19);
            goto L_1D65F64;
            L_1D65F64:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D65F88;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            x0 = t13;
            x19 = MEM64(t12);
            goto L_1D65E0C;
            L_1D65F88:
            if (x20 == 0) {
                x19 = 0;
                goto L_1D65FF0;
            }
            x19 = 0;
            L_1D65F90:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1D65FC8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D65FB0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D65FD8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D65FB0;
            }
            L_1D65FC8:
            il2cpp_helper_0xB00148(x20);
            goto L_1D65FE4;
            L_1D65FD8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D65FE4:
            t14 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D65FF0:
            if (x19 != 0) goto L_1D65FFC;
            _Unwind_Resume(x21);
            L_1D65FFC:
            il2cpp_helper_0xAF5570(x19);
            if (x20 != 0) {
                x21 = x0;
                goto L_1D65F90;
            }
            x21 = x0;
            goto L_1D65FF0;
        }

        // RVA: 0x1D653C0 Offset: 0x1D653C0
        public List<AvatarAsset> GetAssetsByLayerId(int layerId)
        {
            if ((*(0x3B09CA5) & 1) != 0) {
                x1 = layerId;
                x19 = layerId;
                x20 = this;
                goto L_1D653F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<AvatarAsset>>.TryGetValue()));
            *(0x3B09CA5) = 1;
            L_1D653F4:
            local_8 = 0;
            if (this.assetsByLayerId == 0) {
                x0 = this.assetsByLayerId;
                goto L_1D65434;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.assetsByLayerId, layerId, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1D65434:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D66014 Offset: 0x1D66014
        private AvatarAsset LoadAvatarAssetFromSprite(Sprite sprite)
        {
            if ((*(0x3B09CA6) & 1) != 0) {
                x1 = sprite;
                x19 = 0x3b09000;
                x20 = sprite;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Avatars.AvatarAsset));
                goto L_1D660BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Avatars.AvatarAssetStyle));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarAssetStyle));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarAsset));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, AvatarLayerType>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            *(0x3B09CA6) = 1;
            x19 = 0x3b09000;
            x22 = &slot(typeof(Pixelfactor.IP.Avatars.AvatarAsset));
            L_1D660BC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1D6641C;
            MEM32(x0 + 0x10) = 3;
            System.Object.ctor(x0);
            if (sprite == 0) {
                x19 = x0;
                goto L_1D6641C;
            }
            t1 = UnityEngine.Object.get_name(sprite);
            if (t1 == 0) {
                x0 = t1;
                x19 = x0;
                goto L_1D6641C;
            }
            t2 = System.String.Split(t1, " " /* string literal */, 0);
            if (t2 == 0) {
                x0 = t2;
                x19 = x0;
                goto L_1D6641C;
            }
            if (MEM32(t2 + 0x18) == 0) {
                x0 = t2;
                x19 = x0;
                goto L_1D66420;
            }
            if (MEM64(t2 + 0x20) == 0) {
                x0 = MEM64(t2 + 0x20);
                x19 = x0;
                goto L_1D6641C;
            }
            t3 = System.String.Substring(MEM64(t2 + 0x20), 1);
            t4 = System.Int32.Parse(t3);
            if (this.layerTypesById == 0) {
                x0 = t4;
                x19 = x0;
                goto L_1D6641C;
            }
            t5 = System.Collections.Generic.Dictionary<int, object>.get_Item(this.layerTypesById, (t4 * 0x64));
            MEM64(x0 + 0x18) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t5);
            if (MEM32(t2 + 0x18) <= 1) {
                x19 = x0;
                goto L_1D66420;
            }
            t6 = Pixelfactor.IP.Avatars.AvatarResourceLoader.GetGenderFlags(x0, MEM64(t2 + 0x28));
            MEM64(x0 + 0x20) = sprite;
            MEM32((x0 + 0x20) - 0x10) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), sprite);
            if (MEM32(t2 + 0x18) <= 3) {
                x19 = x0;
                goto L_1D66420;
            }
            t7 = System.Int32.Parse(MEM64(t2 + 0x38));
            MEM32(x0 + 0x28) = t7;
            if (MEM32(t2 + 0x18) < 6) {
                x19 = x0;
                goto L_1D663E0;
            }
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x19 = x0;
                x20 = typevar(Pixelfactor.IP.Avatars.AvatarAssetStyle);
                x21 = MEM64(t2 + 0x48);
                x22 = &slot(typeof(System.Enum));
                goto L_1D661EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x19 = x0;
            x20 = typevar(Pixelfactor.IP.Avatars.AvatarAssetStyle);
            x21 = MEM64(t2 + 0x48);
            x22 = &slot(typeof(System.Enum));
            L_1D661EC:
            t8 = System.Type.GetTypeFromHandle(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t8;
                goto L_1D66210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t8;
            L_1D66210:
            t9 = System.Enum.GetValues(x20);
            if (t9 == 0) {
                x0 = t9;
                goto L_1D6641C;
            }
            t10 = System.Array.GetEnumerator(t9);
            if (t10 == 0) {
                x0 = t10;
                x20 = t10;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1D66424;
            }
            x0 = t10;
            x20 = t10;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(Pixelfactor.IP.Avatars.AvatarAssetStyle));
            x25 = -1;
            L_1D6624C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D6627C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D66264:
            if (MEM64(x10 - 0x8) == x1) goto L_1D6628C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D66264;
            }
            L_1D6627C:
            il2cpp_helper_0xB00148(x20);
            goto L_1D66298;
            L_1D6628C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D66298:
            t11 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t11 & 1) == 0) goto L_1D6636C;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1D662D8;
            }
            x0 = t11;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D662C0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D662E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D662C0;
            }
            L_1D662D8:
            il2cpp_helper_0xB00148(x20);
            goto L_1D662F8;
            L_1D662E8:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1D662F8:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t12 == 0) {
                x0 = t12;
                goto L_1D66414;
            }
            if (MEM64(MEM64(t12) + 0x40) != MEM64(MEM64(x24) + 0x40)) {
                x0 = t12;
                x1 = MEM64(x24);
                goto L_1D66410;
            }
            il2cpp_helper_0xB0EA8C(t12);
            local_8 = MEM64(x24);
            local_10 = x25;
            local_18 = MEM32(x0);
            t13 = System.Enum.ToString((sp + 8));
            if (x21 == 0) {
                x0 = t13;
                x1 = t13;
                goto L_1D66418;
            }
            t14 = System.String.Contains(x21, t13, 3);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1D6624C;
            }
            MEM32(x19 + 0x2C) = (MEM32(x19 + 0x2C) | MEM32(x0));
            x0 = t14;
            goto L_1D6624C;
            L_1D6636C:
            x21 = 0;
            L_1D66370:
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_1D663DC;
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x20 = x0;
                goto L_1D663B4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x20 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_1D6639C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D663C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D6639C;
            }
            L_1D663B4:
            il2cpp_helper_0xB00148(x20);
            goto L_1D663D0;
            L_1D663C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D663D0:
            t15 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D663DC:
            if (x21 != 0) goto L_1D66428;
            L_1D663E0:
            if (MEM32(x19 + 0x2C) != 0) goto L_1D663F0;
            MEM32(x19 + 0x2C) = 1;
            L_1D663F0:
            return x19;
            L_1D66410:
            il2cpp_helper_0xB0EE7C(x0);
            L_1D66414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D66418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D6641C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D66420:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D66424:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D66428:
            il2cpp_helper_0xAF5570(x21);
            goto L_1D66448;
            L_1D66448:
            if (x1 != 1) {
                x22 = x0;
                goto L_1D6646C;
            }
            t16 = __cxa_begin_catch(x0);
            __cxa_end_catch(t16);
            x21 = MEM64(t16);
            goto L_1D66370;
            L_1D6646C:
            x21 = 0;
            L_1D66470:
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_1D664DC;
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x19 = x0;
                goto L_1D664B4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_1D6649C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D664C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D6649C;
            }
            L_1D664B4:
            il2cpp_helper_0xB00148(x19);
            goto L_1D664D0;
            L_1D664C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D664D0:
            t17 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1D664DC:
            if (x21 != 0) goto L_1D664E8;
            _Unwind_Resume(x22);
            L_1D664E8:
            il2cpp_helper_0xAF5570(x21);
            x22 = x0;
            goto L_1D66470;
        }

        // RVA: 0x1D664FC Offset: 0x1D664FC
        private AvatarLayerGenderFlags GetGenderFlags(string v)
        {
            if ((*(0x3B09CA7) & 1) != 0) {
                x19 = v;
                x21 = &slot("M" /* string literal */);
                goto L_1D66548;
            }
            IL2CPP_RUNTIME_CLASS_INIT("B" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("M" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("F" /* string literal */);
            *(0x3B09CA7) = 1;
            x21 = &slot("M" /* string literal */);
            L_1D66548:
            t1 = System.String.op_Equality(v, MEM64(x21));
            if ((t1 & 1) == 0) goto L_1D66564;
            x0 = 1;
            goto L_1D665A8;
            L_1D66564:
            t2 = System.String.op_Equality(v, "F" /* string literal */);
            if ((t2 & 1) == 0) goto L_1D66588;
            x0 = 2;
            goto L_1D665A8;
            L_1D66588:
            t3 = System.String.op_Equality(v, "B" /* string literal */);
            if ((t3 & 1) == 0) goto L_1D665B4;
            x0 = 3;
            L_1D665A8:
            return x0;
            L_1D665B4:
            il2cpp_helper_0xB0E95C("Unknown avatar layer gender flag: \"" /* string literal */);
            il2cpp_helper_0xB0E95C("\"" /* string literal */);
            t4 = System.String.Concat(x0, v, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t4);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Avatars.AvatarResourceLoader.GetGenderFlags()));
            il2cpp_helper_0xB0EA70(x0);
        }

        public static IEnumerable<T> LoadAll<T>(string path) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: AvatarResourceLoader.LoadAll<object>
        // RVA: 0xCFC544 Offset: 0xCFC544
        public static IEnumerable<T> LoadAll<T>(string path)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = path;
                x8 = MEM64(x1 + 0x38);
                goto L_CFC57C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x8 = MEM64(x1 + 0x38);
                goto L_CFC57C;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_CFC57C:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x21 = MEM64(x8);
                goto L_CFC598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = MEM64(x8);
            L_CFC598:
            t1 = System.Type.GetTypeFromHandle(x21);
            UnityEngine.Resources.LoadAll(path, t1);
            return System.Linq.Enumerable.Cast<object>(x0); // tail call
        }

        // GenericInstMethod: AvatarResourceLoader.LoadAll<__Il2CppFullySharedGenericType>
        // RVA: 0xCFC5C8 Offset: 0xCFC5C8
        public static IEnumerable<T> LoadAll<T>(string path)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = path;
                x8 = MEM64(x1 + 0x38);
                goto L_CFC604;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x8 = MEM64(x1 + 0x38);
                goto L_CFC604;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_CFC604:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x21 = MEM64(x8);
                goto L_CFC620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = MEM64(x8);
            L_CFC620:
            t1 = System.Type.GetTypeFromHandle(x21);
            t2 = UnityEngine.Resources.LoadAll(path, t1);
            local_0 = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8)), MEM64(MEM64(x19 + 0x38) + 0x8), 0, sp, (sp + 8), x5, x6, x7);
            return local_8;
        }

        // RVA: 0x1D66628 Offset: 0x1D66628
        public void .ctor()
        {
            if ((*(0x3B09CA8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<AvatarLayerType>));
                x22 = &slot("Avatars/Textures" /* string literal */);
                goto L_1D666E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, AvatarLayerType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<AvatarAsset>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, List<AvatarAsset>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, AvatarLayerType>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarLayerType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarAsset>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarAssetColourChannel>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AvatarAsset>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AvatarLayerType>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AvatarAssetColourChannel>));
            IL2CPP_RUNTIME_CLASS_INIT("Avatars/Textures" /* string literal */);
            *(0x3B09CA8) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<AvatarLayerType>));
            x22 = &slot("Avatars/Textures" /* string literal */);
            L_1D666E0:
            this.SpritesPath = MEM64(x22);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x22));
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D66824;
            System.Collections.Generic.List<object>.ctor(x0);
            this.LayerTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<AvatarAsset>));
            if (x0 == 0) goto L_1D66824;
            System.Collections.Generic.List<object>.ctor(x0, 0x40);
            this.avatarAssets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, AvatarLayerType>));
            if (x0 == 0) goto L_1D66824;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x18);
            this.layerTypesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, List<AvatarAsset>>));
            if (x0 == 0) goto L_1D66824;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.assetsByLayerId = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<AvatarAssetColourChannel>));
            if (x0 == 0) goto L_1D66824;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            this.ColourChannels = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1D66824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
