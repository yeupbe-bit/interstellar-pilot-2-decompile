// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 272
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class StatGeneratorUI<T> : MonoBehaviour
    {
        // ---- Fields ----
        public const int MaxStatsDisplayed = 20;
        private static int statCounter; // 0x0
        public GameObject HeadersContainer; // 0x0
        public T Item; // 0x0
        public Text LabelPrefab; // 0x0
        public Text LabelValuePrefab; // 0x0
        public bool ReverseOrder; // 0x0
        private StatGeneratorUI.ComponentStat<T>[] statsCache; // 0x0
        public GameObject ValuesContainer; // 0x0
        private bool isRefreshing; // 0x0
        private List<Text> labelHeaderCache; // 0x0
        private List<Text> labelValueCache; // 0x0

        // ---- Methods ----

        private void ReturnItemsToCache(GameObject root, List<Text> cache) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.ReturnItemsToCache
        // RVA: 0x18AF140 Offset: 0x18AF140
        private void ReturnItemsToCache(GameObject root, List<Text> cache)
        {
            if ((*(0x3B07B50) & 1) != 0) {
                x0 = this;
                x1 = root;
                x19 = cache;
                x2 = cache;
                x20 = root;
                goto L_18AF190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.Contains()));
            *(0x3B07B50) = 1;
            L_18AF190:
            if (root == 0) goto L_18AF280;
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(root, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_18AF280;
            }
            if (MEM64(t1 + 0x18) < 1) goto L_18AF26C;
            x0 = t1;
            x20 = t1;
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<Text>.Contains()));
            x24 = &slot(methodof(System.Collections.Generic.List<Text>.Add()));
            x25 = (t1 + 0x20);
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_18AF1DC:
            if (x22 >= x8) goto L_18AF284;
            if (cache == 0) goto L_18AF280;
            t2 = System.Collections.Generic.List<object>.Contains(cache, MEM64(x25[x22]));
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_18AF25C;
            }
            MEM32(cache + 0x1C) = (MEM32(cache + 0x1C) + 1);
            if (MEM64(cache + 0x10) == 0) {
                x0 = t2;
                goto L_18AF280;
            }
            if (MEM64(cache + 0x18) >= MEM32(MEM64(cache + 0x10) + 0x18)) {
                x21 = MEM64(x25[x22]);
                x9 = MEM64(x24);
                goto L_18AF244;
            }
            MEM32(cache + 0x18) = (MEM64(cache + 0x18) + 1);
            MEM64((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20) = MEM64(x25[x22]);
            IL2CPP_WRITE_BARRIER(((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20), MEM64(x25[x22]));
            goto L_18AF25C;
            L_18AF244:
            System.Collections.Generic.List<object>.AddWithResize(cache, x21);
            L_18AF25C:
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_18AF1DC;
            }
            L_18AF26C:
            return;
            L_18AF280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18AF284:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.ReturnItemsToCache
        // RVA: 0x18AFB88 Offset: 0x18AFB88
        private void ReturnItemsToCache(GameObject root, List<Text> cache)
        {
            if ((*(0x3B07B5B) & 1) != 0) {
                x0 = this;
                x1 = root;
                x19 = cache;
                x2 = cache;
                x20 = root;
                goto L_18AFBD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.Contains()));
            *(0x3B07B5B) = 1;
            L_18AFBD8:
            if (root == 0) goto L_18AFCC8;
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(root, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_18AFCC8;
            }
            if (MEM64(t1 + 0x18) < 1) goto L_18AFCB4;
            x0 = t1;
            x20 = t1;
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<Text>.Contains()));
            x24 = &slot(methodof(System.Collections.Generic.List<Text>.Add()));
            x25 = (t1 + 0x20);
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_18AFC24:
            if (x22 >= x8) goto L_18AFCCC;
            if (cache == 0) goto L_18AFCC8;
            t2 = System.Collections.Generic.List<object>.Contains(cache, MEM64(x25[x22]));
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_18AFCA4;
            }
            MEM32(cache + 0x1C) = (MEM32(cache + 0x1C) + 1);
            if (MEM64(cache + 0x10) == 0) {
                x0 = t2;
                goto L_18AFCC8;
            }
            if (MEM64(cache + 0x18) >= MEM32(MEM64(cache + 0x10) + 0x18)) {
                x21 = MEM64(x25[x22]);
                x9 = MEM64(x24);
                goto L_18AFC8C;
            }
            MEM32(cache + 0x18) = (MEM64(cache + 0x18) + 1);
            MEM64((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20) = MEM64(x25[x22]);
            IL2CPP_WRITE_BARRIER(((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20), MEM64(x25[x22]));
            goto L_18AFCA4;
            L_18AFC8C:
            System.Collections.Generic.List<object>.AddWithResize(cache, x21);
            L_18AFCA4:
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_18AFC24;
            }
            L_18AFCB4:
            return;
            L_18AFCC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18AFCCC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        public void Refresh() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.Refresh
        // RVA: 0x18AF288 Offset: 0x18AF288
        public void Refresh()
        {
            MEM8(this + 0x50) = 1;
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8);
                x19 = this;
                x20 = x1;
                goto L_18AF2BC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8));
            x20 = x1;
            L_18AF2BC:
            MEM32(MEM64(x0 + 0xB8)) = 0;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.ReturnItemsToCache(x0, MEM64(this + 0x18), MEM64(this + 0x58));
            Pixelfactor.IP.UI.StatGeneratorUI<object>.ReturnItemsToCache(x0, MEM64(this + 0x48), MEM64(this + 0x60));
            t1 = INDIRECT_CALL(MEM64(this.labelValueCache + 0x178))(this, MEM64(this.labelValueCache + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM8(this + 0x38) == 0) goto L_18AF364;
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x8);
                goto L_18AF30C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x8));
            L_18AF30C:
            if (cond_MI) goto L_18AF3D0;
            x21 = (int)((MEM32(MEM64(x0 + 0xB8)) - 1));
            x22 = (((MEM32(MEM64(x0 + 0xB8)) - 1) & 0xFFFFFFFF) << 4);
            L_18AF324:
            if (MEM64(this + 0x40) == 0) goto L_18AF3FC;
            if (x21 >= MEM32(MEM64(this + 0x40) + 0x18)) goto L_18AF400;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.CreateLabelsFromStat(this, MEM64((MEM64(this + 0x40) + x22) + 0x20), MEM64((MEM64(this + 0x40) + x22) + 0x28), x3);
            if ((((x21 - 1) >> 31) & 1) == 0) {
                x21 = (x21 - 1);
                x22 = (x22 - 0x10);
                goto L_18AF324;
            }
            goto L_18AF3D0;
            L_18AF364:
            x21 = 0;
            x22 = 0;
            L_18AF36C:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x8);
                goto L_18AF384;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x8));
            L_18AF384:
            if (x22 >= MEM64(MEM64(x0 + 0xB8))) goto L_18AF3D0;
            if (MEM64(this + 0x40) == 0) goto L_18AF3FC;
            if (x22 >= MEM32(MEM64(this + 0x40) + 0x18)) goto L_18AF400;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.CreateLabelsFromStat(this, MEM64((MEM64(this + 0x40) + x21) + 0x20), MEM64((MEM64(this + 0x40) + x21) + 0x28), x3);
            x21 = (x21 + 0x10);
            x22 = (x22 + 1);
            goto L_18AF36C;
            L_18AF3D0:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.DeactivateCachedLabels(x0, MEM64(this + 0x18), MEM64(this + 0x58));
            Pixelfactor.IP.UI.StatGeneratorUI<object>.DeactivateCachedLabels(x0, MEM64(this + 0x48), MEM64(this + 0x60));
            MEM8(this + 0x50) = 0;
            return;
            L_18AF3FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18AF400:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.Refresh
        // RVA: 0x18AFCD0 Offset: 0x18AFCD0
        public void Refresh()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = (x1 + 0x20);
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0));
                goto L_18AFD0C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)));
            x20 = (x1 + 0x20);
            x8 = x0;
            L_18AFD0C:
            il2cpp_helper_0x8B3ACC(this);
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0) + 0x8);
                x8 = MEM64(x20);
                goto L_18AFD3C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x8));
            x8 = MEM64(x20);
            L_18AFD3C:
            MEM32(MEM64(x0 + 0xB8)) = 0;
            if ((MEM8(MEM64(MEM64(x8 + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x8 + 0xC0));
                goto L_18AFD58;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x8 + 0xC0)));
            L_18AFD58:
            il2cpp_helper_0xB0E96C(this);
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                x21 = MEM64(x0);
                goto L_18AFD88;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            x21 = MEM64(x0);
            L_18AFD88:
            il2cpp_helper_0xB0E96C(this);
            local_8 = x21;
            local_10 = MEM64(x0);
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x10) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x10)), MEM64(MEM64(MEM64(x20) + 0xC0) + 0x10), this, (sp + 8), MEM64(x0), x5, x6, x7);
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                goto L_18AFDD8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            L_18AFDD8:
            il2cpp_helper_0xB0E96C(this);
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                x21 = MEM64(x0);
                goto L_18AFE08;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            x21 = MEM64(x0);
            L_18AFE08:
            il2cpp_helper_0xB0E96C(this);
            local_8 = x21;
            local_10 = MEM64(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x10) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x10)), MEM64(MEM64(MEM64(x20) + 0xC0) + 0x10), this, (sp + 8), MEM64(x0), x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(this.labelValueCache + 0x180) + 0x10))(MEM64(MEM64(this.labelValueCache + 0x180) + 0x8), MEM64(this.labelValueCache + 0x180), this, 0, 0, x5, x6, x7);
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                goto L_18AFE74;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            L_18AFE74:
            il2cpp_helper_0xB0E96C(this);
            if (MEM8(x0) == 0) goto L_18AFF88;
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0) + 0x8);
                goto L_18AFEA4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x8));
            L_18AFEA4:
            if (cond_MI) goto L_18B0080;
            x21 = (int)((MEM32(MEM64(x0 + 0xB8)) - 1));
            x22 = (((MEM32(MEM64(x0 + 0xB8)) - 1) & 0xFFFFFFFF) << 4);
            x23 = (sp + 0x2c);
            L_18AFEC0:
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                goto L_18AFED8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            L_18AFED8:
            il2cpp_helper_0xB0E96C(this);
            if (MEM64(x0) == 0) goto L_18B01C4;
            if (x21 >= MEM32(MEM64(x0) + 0x18)) goto L_18B01C8;
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                x24 = MEM64((MEM64(x0) + x22) + 0x20);
                goto L_18AFF1C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            x24 = MEM64((MEM64(x0) + x22) + 0x20);
            L_18AFF1C:
            il2cpp_helper_0xB0E96C(this);
            if (MEM64(x0) == 0) goto L_18B01C4;
            if (x21 >= MEM32(MEM64(x0) + 0x18)) goto L_18B01C8;
            local_2c = x21;
            local_8 = x24;
            local_10 = MEM64((MEM64(x0) + x22) + 0x28);
            local_18 = x23;
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x30) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x30)), MEM64(MEM64(MEM64(x20) + 0xC0) + 0x30), this, (sp + 8), (sp + 0x2c), x5, x6, x7);
            if ((((x21 - 1) >> 31) & 1) == 0) {
                x21 = (x21 - 1);
                x22 = (x22 - 0x10);
                goto L_18AFEC0;
            }
            goto L_18B0080;
            L_18AFF88:
            x21 = 0;
            x22 = 0;
            x23 = (sp + 0x2c);
            L_18AFF94:
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0) + 0x8);
                goto L_18AFFAC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x8));
            L_18AFFAC:
            if (x22 >= MEM64(MEM64(x0 + 0xB8))) goto L_18B0080;
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                goto L_18AFFD4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            L_18AFFD4:
            il2cpp_helper_0xB0E96C(this);
            if (MEM64(x0) == 0) goto L_18B01C4;
            if (x22 >= MEM32(MEM64(x0) + 0x18)) goto L_18B01C8;
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                x24 = MEM64((MEM64(x0) + x21) + 0x20);
                goto L_18B0018;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            x24 = MEM64((MEM64(x0) + x21) + 0x20);
            L_18B0018:
            il2cpp_helper_0xB0E96C(this);
            if (MEM64(x0) == 0) goto L_18B01C4;
            if (x22 >= MEM32(MEM64(x0) + 0x18)) goto L_18B01C8;
            local_2c = x22;
            local_8 = x24;
            local_10 = MEM64((MEM64(x0) + x21) + 0x28);
            local_18 = x23;
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x30) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x30)), MEM64(MEM64(MEM64(x20) + 0xC0) + 0x30), this, (sp + 8), (sp + 0x2c), x5, x6, x7);
            x21 = (x21 + 0x10);
            x22 = (x22 + 1);
            goto L_18AFF94;
            L_18B0080:
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                goto L_18B0098;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            L_18B0098:
            il2cpp_helper_0xB0E96C(this);
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                x21 = MEM64(x0);
                goto L_18B00C8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            x21 = MEM64(x0);
            L_18B00C8:
            il2cpp_helper_0xB0E96C(this);
            local_8 = x21;
            local_10 = MEM64(x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x38) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x38)), MEM64(MEM64(MEM64(x20) + 0xC0) + 0x38), this, (sp + 8), MEM64(x0), x5, x6, x7);
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                goto L_18B0118;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            L_18B0118:
            il2cpp_helper_0xB0E96C(this);
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                x21 = MEM64(x0);
                goto L_18B0148;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            x21 = MEM64(x0);
            L_18B0148:
            il2cpp_helper_0xB0E96C(this);
            local_8 = x21;
            local_10 = MEM64(x0);
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x38) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20) + 0xC0) + 0x38)), MEM64(MEM64(MEM64(x20) + 0xC0) + 0x38), this, (sp + 8), MEM64(x0), x5, x6, x7);
            if ((MEM8(MEM64(MEM64(MEM64(x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20) + 0xC0));
                goto L_18B0198;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20) + 0xC0)));
            L_18B0198:
            il2cpp_helper_0x8B3ACC(this);
            return;
            L_18B01C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18B01C8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        private void DeactivateCachedLabels(GameObject root, List<Text> cache) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.DeactivateCachedLabels
        // RVA: 0x18AF404 Offset: 0x18AF404
        private void DeactivateCachedLabels(GameObject root, List<Text> cache)
        {
            if ((*(0x3B07B51) & 1) != 0) {
                x0 = this;
                x1 = root;
                x19 = cache;
                x2 = cache;
                x20 = root;
                goto L_18AF448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.Contains()));
            *(0x3B07B51) = 1;
            L_18AF448:
            if (root == 0) goto L_18AF4F8;
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(root, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_18AF4F8;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_18AF4E4;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<Text>.Contains()));
            x8 = MEM32(t1 + 0x18);
            L_18AF484:
            if (x23 >= x8) goto L_18AF4FC;
            if (MEM64((x20 + x23) + 0x20) == 0) goto L_18AF4F8;
            t2 = UnityEngine.Component.get_gameObject(MEM64((x20 + x23) + 0x20));
            if (cache == 0) {
                x0 = t2;
                goto L_18AF4F8;
            }
            t3 = System.Collections.Generic.List<object>.Contains(cache, MEM64((x20 + x23) + 0x20));
            if (t2 == 0) {
                x0 = t3;
                goto L_18AF4F8;
            }
            UnityEngine.GameObject.SetActive(t2, ((-t3) & 1));
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_18AF484;
            }
            L_18AF4E4:
            return;
            L_18AF4F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18AF4FC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.DeactivateCachedLabels
        // RVA: 0x18B01CC Offset: 0x18B01CC
        private void DeactivateCachedLabels(GameObject root, List<Text> cache)
        {
            if ((*(0x3B07B5C) & 1) != 0) {
                x0 = this;
                x1 = root;
                x19 = cache;
                x2 = cache;
                x20 = root;
                goto L_18B0210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.Contains()));
            *(0x3B07B5C) = 1;
            L_18B0210:
            if (root == 0) goto L_18B02C0;
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(root, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_18B02C0;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_18B02AC;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<Text>.Contains()));
            x8 = MEM32(t1 + 0x18);
            L_18B024C:
            if (x23 >= x8) goto L_18B02C4;
            if (MEM64((x20 + x23) + 0x20) == 0) goto L_18B02C0;
            t2 = UnityEngine.Component.get_gameObject(MEM64((x20 + x23) + 0x20));
            if (cache == 0) {
                x0 = t2;
                goto L_18B02C0;
            }
            t3 = System.Collections.Generic.List<object>.Contains(cache, MEM64((x20 + x23) + 0x20));
            if (t2 == 0) {
                x0 = t3;
                goto L_18B02C0;
            }
            UnityEngine.GameObject.SetActive(t2, ((-t3) & 1));
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_18B024C;
            }
            L_18B02AC:
            return;
            L_18B02C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18B02C4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        public bool get_IsRefreshing() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.get_IsRefreshing
        // RVA: 0x18AF500 Offset: 0x18AF500
        public bool get_IsRefreshing()
        {
            return MEM8(this + 0x50);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.get_IsRefreshing
        // RVA: 0x18B02C8 Offset: 0x18B02C8
        public bool get_IsRefreshing()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x19 = this;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0));
                goto L_18B02F0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)));
            x8 = x0;
            L_18B02F0:
            il2cpp_helper_0xB0E96C(this);
            return MEM8(x0);
        }

        public void AddStat(string header, float val) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.AddStat
        // RVA: 0x18AF508 Offset: 0x18AF508
        public void AddStat(string header, float val)
        {
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.AddStat
        // RVA: 0x18B030C Offset: 0x18B030C
        public void AddStat(string header, float val)
        {
            local_8 = header;
            local_10 = (sp + 0x2c);
            local_2c = f0;
            local_28 = 0;
            local_18 = (sp + 0x28);
            local_20 = x30;
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(val + 0x20) + 0xC0) + 0x40) + 0x10))(MEM64(MEM64(MEM64(MEM64(val + 0x20) + 0xC0) + 0x40)), MEM64(MEM64(MEM64(val + 0x20) + 0xC0) + 0x40), this, (sp + 8), (sp + 0x28), x5, x6, x7);
            return;
        }

        public void AddStat(string header, float val, int decimalPlaces) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.AddStat
        // RVA: 0x18AF51C Offset: 0x18AF51C
        public void AddStat(string header, float val, int decimalPlaces)
        {
            if ((*(0x3B07B52) & 1) != 0) {
                f8 = f0;
                x1 = header;
                x19 = header;
                x2 = val;
                x20 = this;
                x21 = decimalPlaces;
                x22 = val;
                x23 = &slot("#,#0" /* string literal */);
                x3 = decimalPlaces;
                goto L_18AF598;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            IL2CPP_RUNTIME_CLASS_INIT("#,#0" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("0" /* string literal */);
            *(0x3B07B52) = 1;
            f8 = f0;
            x23 = &slot("#,#0" /* string literal */);
            L_18AF598:
            local_8 = 0;
            if (val < 1) {
                x23 = MEM64(x23);
                x24 = &slot(typeof(System.Math));
                goto L_18AF5F4;
            }
            t1 = System.String.Concat(MEM64(x23), "." /* string literal */);
            x23 = t1;
            x24 = &slot(typeof(System.Math));
            x25 = &slot("0" /* string literal */);
            x26 = val;
            L_18AF5D8:
            t2 = System.String.Concat(x23, MEM64(x25));
            if (val != 1) {
                x23 = t2;
                x26 = (val - 1);
                goto L_18AF5D8;
            }
            x23 = t2;
            L_18AF5F4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_18AF604;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_18AF604:
            if (*(0x3B07B5A) != 0) goto L_18AF624;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B07B5A) = 1;
            L_18AF624:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = ((int)(f8));
                goto L_18AF638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = ((int)(f8));
            L_18AF638:
            t3 = System.Math.Round(val, 0, 0);
            local_8 = t3;
            t4 = System.Double.ToString((sp + 8), x23);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, header, t4);
            return;
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.AddStat
        // RVA: 0x18B0360 Offset: 0x18B0360
        public void AddStat(string header, float val, int decimalPlaces)
        {
            if ((*(0x3B07B5D) & 1) != 0) {
                f8 = f0;
                x1 = header;
                x19 = this;
                x2 = val;
                x20 = header;
                x21 = decimalPlaces;
                x22 = val;
                x23 = &slot("#,#0" /* string literal */);
                x3 = decimalPlaces;
                goto L_18B03DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            IL2CPP_RUNTIME_CLASS_INIT("#,#0" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("0" /* string literal */);
            *(0x3B07B5D) = 1;
            f8 = f0;
            x23 = &slot("#,#0" /* string literal */);
            L_18B03DC:
            local_8 = 0;
            if (val < 1) {
                x23 = MEM64(x23);
                x24 = &slot(typeof(System.Math));
                goto L_18B0438;
            }
            t1 = System.String.Concat(MEM64(x23), "." /* string literal */);
            x23 = t1;
            x24 = &slot(typeof(System.Math));
            x25 = &slot("0" /* string literal */);
            x26 = val;
            L_18B041C:
            t2 = System.String.Concat(x23, MEM64(x25));
            if (val != 1) {
                x23 = t2;
                x26 = (val - 1);
                goto L_18B041C;
            }
            x23 = t2;
            L_18B0438:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_18B0448;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_18B0448:
            if (*(0x3B07B5A) != 0) goto L_18B0468;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B07B5A) = 1;
            L_18B0468:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = ((int)(f8));
                goto L_18B047C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = ((int)(f8));
            L_18B047C:
            t3 = System.Math.Round(val, 0, 0);
            local_8 = t3;
            t4 = System.Double.ToString((sp + 8), x23);
            local_10 = header;
            local_18 = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(decimalPlaces + 0x20) + 0xC0) + 0x48) + 0x10))(MEM64(MEM64(MEM64(MEM64(decimalPlaces + 0x20) + 0xC0) + 0x48)), MEM64(MEM64(MEM64(decimalPlaces + 0x20) + 0xC0) + 0x48), this, (sp + 0x10), t4, x5, x6, x7);
            return;
        }

        public void AddStat(string header, string val) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.AddStat
        // RVA: 0x18AF69C Offset: 0x18AF69C
        public void AddStat(string header, string val)
        {
            local_10 = 0;
            local_18 = 0;
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = this;
                x19 = x3;
                x2 = val;
                x20 = val;
                x21 = this;
                x22 = header;
                x8 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8);
                goto L_18AF6E0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8));
            x19 = x3;
            x8 = x0;
            L_18AF6E0:
            if (MEM32(MEM64(x8 + 0xB8)) > 0x13) goto L_18AF7A0;
            local_10 = header;
            local_18 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x10), header);
            local_18 = val;
            IL2CPP_WRITE_BARRIER(((sp + 0x10) | 8), val);
            local_0 = header;
            if ((MEM16(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x20 = MEM64(this + 0x40);
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
                x9 = MEM16(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132);
                goto L_18AF754;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
            x20 = MEM64(this + 0x40);
            x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            x9 = MEM16(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132);
            goto L_18AF758;
            L_18AF754:
            x0 = x8;
            L_18AF758:
            if ((x9 & 1) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8));
                x21 = (MEM64(MEM64(x0 + 0xB8)) + 1);
                goto L_18AF774;
            }
            il2cpp_helper_0xAFFF4C(x8);
            x19 = MEM64(MEM64(x0 + 0xB8));
            x21 = (MEM64(MEM64(x0 + 0xB8)) + 1);
            x8 = x0;
            L_18AF774:
            MEM32(MEM64(x8 + 0xB8)) = x21;
            if (x20 == 0) goto L_18AF7B4;
            if (x19 >= MEM32(x20 + 0x18)) goto L_18AF7B8;
            MEM64((x20 + x19) + 0x20) = header;
            IL2CPP_WRITE_BARRIER(((x20 + x19) + 0x20), 0);
            L_18AF7A0:
            return;
            L_18AF7B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18AF7B8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.AddStat
        // RVA: 0x18B04EC Offset: 0x18B04EC
        public void AddStat(string header, string val)
        {
            local_10 = 0;
            local_18 = 0;
            if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = this;
                x19 = x3;
                x2 = val;
                x20 = this;
                x21 = val;
                x22 = header;
                x8 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8);
                goto L_18B0530;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8));
            x19 = x3;
            x8 = x0;
            L_18B0530:
            if (MEM32(MEM64(x8 + 0xB8)) > 0x13) goto L_18B0618;
            local_10 = header;
            local_18 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x10), header);
            local_18 = val;
            IL2CPP_WRITE_BARRIER(((sp + 0x10) | 8), val);
            local_0 = header;
            if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
                goto L_18B0588;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
            L_18B0588:
            il2cpp_helper_0xB0E96C(this);
            if ((MEM16(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x20 = MEM64(x0);
                x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
                x9 = MEM16(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132);
                goto L_18B05CC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
            x20 = MEM64(x0);
            x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            x9 = MEM16(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132);
            goto L_18B05D0;
            L_18B05CC:
            x0 = x8;
            L_18B05D0:
            if ((x9 & 1) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8));
                x21 = (MEM64(MEM64(x0 + 0xB8)) + 1);
                goto L_18B05EC;
            }
            il2cpp_helper_0xAFFF4C(x8);
            x19 = MEM64(MEM64(x0 + 0xB8));
            x21 = (MEM64(MEM64(x0 + 0xB8)) + 1);
            x8 = x0;
            L_18B05EC:
            MEM32(MEM64(x8 + 0xB8)) = x21;
            if (x20 == 0) goto L_18B062C;
            if (x19 >= MEM32(x20 + 0x18)) goto L_18B0630;
            MEM64((x20 + x19) + 0x20) = header;
            IL2CPP_WRITE_BARRIER(((x20 + x19) + 0x20), 0);
            L_18B0618:
            return;
            L_18B062C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_18B0630:
            il2cpp_helper_0xB0EBC8(x0);
        }

        private Text GetOrCreateHeaderLabel() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.GetOrCreateHeaderLabel
        // RVA: 0x18AF7BC Offset: 0x18AF7BC
        private Text GetOrCreateHeaderLabel()
        {
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_18AF808;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(this + 0x28));
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_18AF808;
            }
            t2 = UnityEngine.GameObject.get_transform(MEM64(this + 0x18));
            return Pixelfactor.IP.UI.StatGeneratorUI<object>.GetOrCreateLabel(t2, t1, t2, MEM64(this + 0x58)); // tail call
            L_18AF808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.GetOrCreateHeaderLabel
        // RVA: 0x18B0634 Offset: 0x18B0634
        private Text GetOrCreateHeaderLabel()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0));
                goto L_18B066C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)));
            x20 = x1;
            x8 = x0;
            L_18B066C:
            il2cpp_helper_0xB0E96C(this);
            if (MEM64(x0) == 0) {
                x0 = MEM64(x0);
                goto L_18B0748;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(x0));
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x21 = t1;
                x8 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
                goto L_18B06B0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
            x21 = t1;
            x8 = x0;
            L_18B06B0:
            il2cpp_helper_0xB0E96C(this);
            if (MEM64(x0) == 0) {
                x0 = MEM64(x0);
                goto L_18B0748;
            }
            t2 = UnityEngine.GameObject.get_transform(MEM64(x0));
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x22 = t2;
                x8 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
                goto L_18B06F4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
            x22 = t2;
            x8 = x0;
            L_18B06F4:
            il2cpp_helper_0xB0E96C(this);
            local_8 = x21;
            local_10 = x22;
            local_18 = MEM64(x0);
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x50) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x50)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x50), this, (sp + 8), (sp + 0x28), x5, x6, x7);
            return local_28;
            L_18B0748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private Text GetOrCreateValueLabel() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.GetOrCreateValueLabel
        // RVA: 0x18AF80C Offset: 0x18AF80C
        private Text GetOrCreateValueLabel()
        {
            if (MEM64(this + 0x30) == 0) {
                x0 = MEM64(this + 0x30);
                goto L_18AF858;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(this + 0x30));
            if (MEM64(this + 0x48) == 0) {
                x0 = t1;
                goto L_18AF858;
            }
            t2 = UnityEngine.GameObject.get_transform(MEM64(this + 0x48));
            return Pixelfactor.IP.UI.StatGeneratorUI<object>.GetOrCreateLabel(t2, t1, t2, MEM64(this + 0x60)); // tail call
            L_18AF858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.GetOrCreateValueLabel
        // RVA: 0x18B074C Offset: 0x18B074C
        private Text GetOrCreateValueLabel()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0));
                goto L_18B0784;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0)));
            x20 = x1;
            x8 = x0;
            L_18B0784:
            il2cpp_helper_0xB0E96C(this);
            if (MEM64(x0) == 0) {
                x0 = MEM64(x0);
                goto L_18B0860;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(x0));
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x21 = t1;
                x8 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
                goto L_18B07C8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
            x21 = t1;
            x8 = x0;
            L_18B07C8:
            il2cpp_helper_0xB0E96C(this);
            if (MEM64(x0) == 0) {
                x0 = MEM64(x0);
                goto L_18B0860;
            }
            t2 = UnityEngine.GameObject.get_transform(MEM64(x0));
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x22 = t2;
                x8 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
                goto L_18B080C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
            x22 = t2;
            x8 = x0;
            L_18B080C:
            il2cpp_helper_0xB0E96C(this);
            local_8 = x21;
            local_10 = x22;
            local_18 = MEM64(x0);
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x50) + 0x10))(MEM64(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x50)), MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x50), this, (sp + 8), (sp + 0x28), x5, x6, x7);
            return local_28;
            L_18B0860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private Text GetOrCreateLabel(GameObject prefab, Transform root, List<Text> cache) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.GetOrCreateLabel
        // RVA: 0x18AF85C Offset: 0x18AF85C
        private Text GetOrCreateLabel(GameObject prefab, Transform root, List<Text> cache)
        {
            if ((*(0x3B07B53) & 1) != 0) {
                x0 = this;
                x1 = prefab;
                x19 = prefab;
                x2 = root;
                x20 = root;
                x22 = cache;
                x3 = cache;
                goto L_18AF8D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07B53) = 1;
            L_18AF8D0:
            if (cache == 0) goto L_18AFA04;
            if (MEM32(cache + 0x18) < 1) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_18AF920;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(cache, 0);
            System.Collections.Generic.List<object>.RemoveAt(cache, 0);
            x21 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            goto L_18AF924;
            L_18AF920:
            x21 = 0;
            L_18AF924:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_18AF934;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_18AF934:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_18AF9F0;
            if (prefab == 0) {
                x0 = t2;
                goto L_18AFA04;
            }
            t3 = UnityEngine.GameObject.get_gameObject(prefab);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t3;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_18AF978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t3;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_18AF978:
            t4 = UnityEngine.Object.Instantiate<object>(x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_18AFA04;
            }
            t5 = UnityEngine.GameObject.GetComponent<object>(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_18AFA04;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_18AFA04;
            }
            UnityEngine.Transform.SetParent(t6, root);
            t7 = UnityEngine.Component.get_transform(t5);
            t8 = UnityEngine.GameObject.get_transform(prefab);
            if (t8 == 0) {
                x0 = t8;
                goto L_18AFA04;
            }
            t9 = UnityEngine.Transform.get_localScale(t8);
            if (t7 == 0) {
                x0 = t9;
                goto L_18AFA04;
            }
            UnityEngine.Transform.set_localScale(t7, 0);
            x21 = t5;
            L_18AF9F0:
            return x21;
            L_18AFA04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.GetOrCreateLabel
        // RVA: 0x18B0864 Offset: 0x18B0864
        private Text GetOrCreateLabel(GameObject prefab, Transform root, List<Text> cache)
        {
            if ((*(0x3B07B5E) & 1) != 0) {
                x0 = this;
                x1 = prefab;
                x19 = prefab;
                x2 = root;
                x20 = root;
                x22 = cache;
                x3 = cache;
                goto L_18B08D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07B5E) = 1;
            L_18B08D8:
            if (cache == 0) goto L_18B0A0C;
            if (MEM32(cache + 0x18) < 1) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_18B0928;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(cache, 0);
            System.Collections.Generic.List<object>.RemoveAt(cache, 0);
            x21 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            goto L_18B092C;
            L_18B0928:
            x21 = 0;
            L_18B092C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_18B093C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_18B093C:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_18B09F8;
            if (prefab == 0) {
                x0 = t2;
                goto L_18B0A0C;
            }
            t3 = UnityEngine.GameObject.get_gameObject(prefab);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t3;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_18B0980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t3;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_18B0980:
            t4 = UnityEngine.Object.Instantiate<object>(x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_18B0A0C;
            }
            t5 = UnityEngine.GameObject.GetComponent<object>(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_18B0A0C;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_18B0A0C;
            }
            UnityEngine.Transform.SetParent(t6, root);
            t7 = UnityEngine.Component.get_transform(t5);
            t8 = UnityEngine.GameObject.get_transform(prefab);
            if (t8 == 0) {
                x0 = t8;
                goto L_18B0A0C;
            }
            t9 = UnityEngine.Transform.get_localScale(t8);
            if (t7 == 0) {
                x0 = t9;
                goto L_18B0A0C;
            }
            UnityEngine.Transform.set_localScale(t7, 0);
            x21 = t5;
            L_18B09F8:
            return x21;
            L_18B0A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void CreateLabelsFromStat(string header, string value, int index) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.CreateLabelsFromStat
        // RVA: 0x18AFA08 Offset: 0x18AFA08
        public void CreateLabelsFromStat(string header, string value, int index)
        {
            t1 = Pixelfactor.IP.UI.StatGeneratorUI<object>.GetOrCreateHeaderLabel(this);
            t2 = Pixelfactor.IP.UI.StatGeneratorUI<object>.GetOrCreateValueLabel(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_18AFA94;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x5E8))(t1, header, MEM64(MEM64(t1) + 0x5F0), x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t3;
                goto L_18AFA94;
            }
            goto MEM64(MEM64(t2) + 0x5E8); // indirect jump / switch
            L_18AFA94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.CreateLabelsFromStat
        // RVA: 0x18B0A10 Offset: 0x18B0A10
        public void CreateLabelsFromStat(string header, string value, int index)
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x4 + 0x20) + 0xC0) + 0x58) + 0x10))(MEM64(MEM64(MEM64(MEM64(x4 + 0x20) + 0xC0) + 0x58)), MEM64(MEM64(MEM64(x4 + 0x20) + 0xC0) + 0x58), this, 0, (sp + 8), x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x4 + 0x20) + 0xC0) + 0x60) + 0x10))(MEM64(MEM64(MEM64(MEM64(x4 + 0x20) + 0xC0) + 0x60)), MEM64(MEM64(MEM64(x4 + 0x20) + 0xC0) + 0x60), this, 0, (sp + 8), x5, x6, x7);
            if (x4 == 0) {
                x0 = t2;
                goto L_18B0AC8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x4) + 0x5E8))(x4, header, MEM64(MEM64(x4) + 0x5F0), x3, x4, x5, x6, x7);
            if (this == 0) {
                x0 = t3;
                goto L_18B0AC8;
            }
            t4 = INDIRECT_CALL(MEM64(this.labelValueCache + 0x5E8))(this, value, MEM64(this.labelValueCache + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_18B0AC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        protected virtual void refresh() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>.refresh
        // RVA: 0x18AFA98 Offset: 0x18AFA98
        protected virtual void refresh()
        {
            return;
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>.refresh
        // RVA: 0x18B0ACC Offset: 0x18B0ACC
        protected virtual void refresh()
        {
            return;
        }

        public void .ctor() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: StatGeneratorUI<object>..ctor
        // RVA: 0x18AFA9C Offset: 0x18AFA9C
        public void .ctor()
        {
            if ((*(0x3B07B54) & 1) != 0) {
                x19 = this;
                x20 = x1;
                goto L_18AFADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Text>));
            *(0x3B07B54) = 1;
            x20 = x1;
            L_18AFADC:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x68) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x68);
                x21 = &slot(typeof(System.Collections.Generic.List<Text>));
                goto L_18AFAFC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x68));
            x21 = &slot(typeof(System.Collections.Generic.List<Text>));
            L_18AFAFC:
            il2cpp_helper_0xB0E9F0(x0);
            MEM64(this + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_18AFB84;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(this + 0x58) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_18AFB84;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(this + 0x60) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_18AFB84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // GenericInstMethod: StatGeneratorUI<__Il2CppFullySharedGenericType>..ctor
        // RVA: 0x18B0AD0 Offset: 0x18B0AD0
        public void .ctor()
        {
            if ((*(0x3B07B5F) & 1) != 0) {
                x19 = this;
                x20 = x1;
                goto L_18B0B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Text>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Text>));
            *(0x3B07B5F) = 1;
            x20 = x1;
            L_18B0B10:
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x68) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x68);
                goto L_18B0B28;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x68));
            L_18B0B28:
            il2cpp_helper_0xB0E9F0(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x21 = x0;
                x22 = &slot(typeof(System.Collections.Generic.List<Text>));
                x8 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
                goto L_18B0B5C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
            x21 = x0;
            x22 = &slot(typeof(System.Collections.Generic.List<Text>));
            x8 = x0;
            L_18B0B5C:
            il2cpp_helper_0x92C7E4(this);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_18B0C18;
            System.Collections.Generic.List<object>.ctor(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
                x21 = x0;
                x23 = &slot(methodof(System.Collections.Generic.List<Text>..ctor()));
                goto L_18B0BA8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
            x21 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List<Text>..ctor()));
            L_18B0BA8:
            il2cpp_helper_0x92C82C(this);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_18B0C18;
            System.Collections.Generic.List<object>.ctor(x0);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
                x21 = x0;
                goto L_18B0BEC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
            x21 = x0;
            L_18B0BEC:
            il2cpp_helper_0x92C82C(this);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_18B0C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
