// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 526
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapLabelDrawer : MonoBehaviour
    {
        // ---- Fields ----
        public SectorMap SectorMap; // 0x18
        public TextMeshProUGUI LabelPrefab; // 0x20
        private List<TextMeshProUGUI> pool; // 0x28
        private List<TextMeshProUGUI> activeLabels; // 0x30
        public Transform LabelHolderTransform; // 0x38
        public Vector3 LabelOffsetFudge; // 0x40

        // ---- Methods ----

        // RVA: 0x21BF508 Offset: 0x21BF508
        public void Tick()
        {
            if ((*(0x3B0C3B2) & 1) != 0) {
                x19 = 0x3b0c000;
                x20 = this;
                goto L_21BF56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorMapItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorMapItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem));
            *(0x3B0C3B2) = 1;
            x19 = 0x3b0c000;
            L_21BF56C:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapLabelDrawer.ClearLabels(this);
            if (this.SectorMap == 0) goto L_21BF790;
            if (MEM64(this.SectorMap + 0x28) == 0) goto L_21BF790;
            if (MEM8(MEM64(this.SectorMap + 0x28) + 0x118) == 0) goto L_21BF77C;
            if (MEM64(this.SectorMap + 0x50) == 0) {
                x19 = MEM64(this.SectorMap + 0x50);
                goto L_21BF790;
            }
            if (MEM16(MEM64(MEM64(this.SectorMap + 0x50)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorMapItem>);
                x19 = MEM64(this.SectorMap + 0x50);
                goto L_21BF5CC;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorMapItem>);
            x10 = (MEM64(MEM64(MEM64(this.SectorMap + 0x50)) + 0xB0) + 8);
            x19 = MEM64(this.SectorMap + 0x50);
            x8 = MEM64(MEM64(this.SectorMap + 0x50));
            x9 = MEM16(MEM64(MEM64(this.SectorMap + 0x50)) + 0x12A);
            L_21BF5B4:
            if (MEM64(x10 - 0x8) == x1) goto L_21BF5DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BF5B4;
            }
            L_21BF5CC:
            il2cpp_helper_0xB00148(x19);
            goto L_21BF5E8;
            L_21BF5DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BF5E8:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21BF794;
            }
            x0 = t1;
            x19 = t1;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<SectorMapItem>));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem));
            L_21BF61C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21BF64C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21BF634:
            if (MEM64(x10 - 0x8) == x1) goto L_21BF65C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BF634;
            }
            L_21BF64C:
            il2cpp_helper_0xB00148(x19);
            goto L_21BF668;
            L_21BF65C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BF668:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21BF718;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21BF6A8;
            }
            x0 = t2;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21BF690:
            if (MEM64(x10 - 0x8) == x1) goto L_21BF6B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BF690;
            }
            L_21BF6A8:
            il2cpp_helper_0xB00148(x19);
            goto L_21BF6C4;
            L_21BF6B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BF6C4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_21BF61C;
            }
            if (MEM8(MEM64(t3) + 0x12C) < MEM8(MEM64(x24) + 0x12C)) {
                x0 = t3;
                goto L_21BF61C;
            }
            if (MEM64((MEM64(MEM64(t3) + 0xC8) + MEM8(MEM64(x24) + 0x12C)) - 0x8) != MEM64(x24)) {
                x0 = t3;
                goto L_21BF61C;
            }
            if (MEM8(t3 + 0x39) == 0) {
                x0 = t3;
                goto L_21BF61C;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapLabelDrawer.DrawLabel(this, t3);
            goto L_21BF61C;
            L_21BF718:
            x20 = 0;
            L_21BF71C:
            if (x19 == 0) goto L_21BF778;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21BF750;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21BF738:
            if (MEM64(x10 - 0x8) == x1) goto L_21BF760;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BF738;
            }
            L_21BF750:
            il2cpp_helper_0xB00148(x19);
            goto L_21BF76C;
            L_21BF760:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BF76C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21BF778:
            if (x20 != 0) goto L_21BF798;
            L_21BF77C:
            return;
            L_21BF790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BF794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BF798:
            il2cpp_helper_0xAF5570(x20);
            goto L_21BF7AC;
            L_21BF7AC:
            if (x1 != 1) {
                x21 = x0;
                goto L_21BF7CC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            x0 = t6;
            x20 = MEM64(t5);
            goto L_21BF71C;
            L_21BF7CC:
            if (x19 == 0) {
                x20 = 0;
                goto L_21BF82C;
            }
            x20 = 0;
            L_21BF7D4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21BF804;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21BF7EC:
            if (MEM64(x10 - 0x8) == x1) goto L_21BF814;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BF7EC;
            }
            L_21BF804:
            il2cpp_helper_0xB00148(x19);
            goto L_21BF820;
            L_21BF814:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BF820:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21BF82C:
            if (x20 != 0) goto L_21BF838;
            _Unwind_Resume(x21);
            L_21BF838:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21BF7D4;
            }
            x21 = x0;
            goto L_21BF82C;
        }

        // RVA: 0x21BFE60 Offset: 0x21BFE60
        private void ClearLabels()
        {
            if ((*(0x3B0C3B3) & 1) != 0) {
                x19 = this;
                goto L_21BFEC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TextMeshProUGUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TextMeshProUGUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TextMeshProUGUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TextMeshProUGUI>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TextMeshProUGUI>.GetEnumerator()));
            *(0x3B0C3B3) = 1;
            L_21BFEC0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.activeLabels == 0) {
                x0 = this.activeLabels;
                goto L_21BFF68;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.activeLabels);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TextMeshProUGUI>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TextMeshProUGUI>.MoveNext()));
            L_21BFEF4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21BFF1C;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_21BFF64;
            }
            UnityEngine.Behaviour.set_enabled(0, 0);
            goto L_21BFEF4;
            L_21BFF1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21BFF28:
            if (this.activeLabels == 0) goto L_21BFF68;
            MEM32(this.activeLabels + 0x18) = 0;
            MEM32(this.activeLabels + 0x1C) = (MEM32(this.activeLabels + 0x1C) + 1);
            if (MEM32(this.activeLabels + 0x18) < 1) goto L_21BFF54;
            System.Array.Clear(MEM64(this.activeLabels + 0x10), 0, MEM32(this.activeLabels + 0x18));
            L_21BFF54:
            return;
            L_21BFF64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BFF68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21BFF74;
            L_21BFF74:
            if (x1 != 1) {
                x20 = x0;
                goto L_21BFFB0;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_21BFF28;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_21BFFB0:
            x21 = 0;
            goto L_21BFFBC;
            L_21BFFBC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_21BFFDC;
            _Unwind_Resume(x20);
            L_21BFFDC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21BFFE8 Offset: 0x21BFFE8
        private void DrawLabel(SectorMapUnitItem unitItem)
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapLabelDrawer.GetLabel(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21C00BC;
            }
            UnityEngine.Behaviour.set_enabled(t1, 1);
            if (unitItem == 0) goto L_21C00BC;
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem.GetLabelText(unitItem);
            t3 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x558))(t1, t2, MEM64(MEM64(t1) + 0x560), x3, x4, x5, x6, x7);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21C00BC;
            }
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetUnitBracketsDrawSize(this.SectorMap, MEM64(unitItem + 0x30));
            t5 = TMPro.TMP_Text.get_transform(t1);
            t6 = UnityEngine.Component.get_transform(unitItem);
            if (t6 == 0) {
                x0 = t6;
                goto L_21C00BC;
            }
            t7 = UnityEngine.Transform.get_localPosition(t6);
            if (t5 == 0) {
                x0 = t7;
                goto L_21C00BC;
            }
            UnityEngine.Transform.set_localPosition(t5, 0); // tail call
            return;
            L_21C00BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C00C0 Offset: 0x21C00C0
        private TextMeshProUGUI GetLabel()
        {
            if ((*(0x3B0C3B4) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_21C0104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TextMeshProUGUI>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TextMeshProUGUI>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TextMeshProUGUI>.get_Item()));
            *(0x3B0C3B4) = 1;
            L_21C0104:
            if (this.activeLabels == 0) goto L_21C027C;
            if (this.pool == 0) {
                x0 = this.pool;
                goto L_21C027C;
            }
            if (MEM32(this.activeLabels + 0x18) >= MEM32(this.pool + 0x18)) {
                x1 = MEM32(this.activeLabels + 0x18);
                x21 = &slot(methodof(System.Collections.Generic.List<TextMeshProUGUI>.Add()));
                goto L_21C0184;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.pool, MEM32(this.activeLabels + 0x18));
            if (this.activeLabels == 0) {
                x0 = t1;
                goto L_21C027C;
            }
            MEM32(this.activeLabels + 0x1C) = (MEM32(this.activeLabels + 0x1C) + 1);
            if (MEM64(this.activeLabels + 0x10) == 0) {
                x0 = t1;
                goto L_21C027C;
            }
            if (MEM64(this.activeLabels + 0x18) >= MEM32(MEM64(this.activeLabels + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<TextMeshProUGUI>.Add());
                x19 = t1;
                x8 = this.activeLabels;
                goto L_21C01DC;
            }
            MEM32(this.activeLabels + 0x18) = (MEM64(this.activeLabels + 0x18) + 1);
            MEM64((MEM64(this.activeLabels + 0x10) + MEM64(this.activeLabels + 0x18)) + 0x20) = t1;
            x0 = ((MEM64(this.activeLabels + 0x10) + MEM64(this.activeLabels + 0x18)) + 0x20);
            x19 = t1;
            goto L_21C024C;
            L_21C0184:
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapLabelDrawer.InstantiateLabel(this);
            if (this.pool == 0) {
                x0 = t2;
                goto L_21C027C;
            }
            MEM32(this.pool + 0x1C) = (MEM32(this.pool + 0x1C) + 1);
            if (MEM64(this.pool + 0x10) == 0) {
                x0 = t2;
                goto L_21C027C;
            }
            if (MEM64(this.pool + 0x18) >= MEM32(MEM64(this.pool + 0x10) + 0x18)) {
                x10 = MEM64(x21);
                x19 = t2;
                x8 = this.pool;
                goto L_21C01F0;
            }
            MEM32(this.pool + 0x18) = (MEM64(this.pool + 0x18) + 1);
            MEM64((MEM64(this.pool + 0x10) + MEM64(this.pool + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(this.pool + 0x10) + MEM64(this.pool + 0x18)) + 0x20), t2);
            x19 = t2;
            goto L_21C0208;
            L_21C01DC:
            x0 = x8;
            x2 = MEM64(MEM64(MEM64(x10 + 0x20) + 0xC0) + 0x70);
            goto L_21C0264;
            L_21C01F0:
            System.Collections.Generic.List<object>.AddWithResize(x8, x19);
            L_21C0208:
            if (this.activeLabels == 0) {
                x0 = this.activeLabels;
                goto L_21C027C;
            }
            MEM32(this.activeLabels + 0x1C) = (MEM32(this.activeLabels + 0x1C) + 1);
            if (MEM64(this.activeLabels + 0x10) == 0) {
                x0 = this.activeLabels;
                goto L_21C027C;
            }
            if (MEM64(this.activeLabels + 0x18) >= MEM32(MEM64(this.activeLabels + 0x10) + 0x18)) {
                x0 = this.activeLabels;
                x9 = MEM64(x21);
                goto L_21C0258;
            }
            MEM32(this.activeLabels + 0x18) = (MEM64(this.activeLabels + 0x18) + 1);
            MEM64((MEM64(this.activeLabels + 0x10) + MEM64(this.activeLabels + 0x18)) + 0x20) = x19;
            x0 = ((MEM64(this.activeLabels + 0x10) + MEM64(this.activeLabels + 0x18)) + 0x20);
            L_21C024C:
            IL2CPP_WRITE_BARRIER(x0, x19);
            goto L_21C026C;
            L_21C0258:
            x2 = MEM64(MEM64(MEM64(x9 + 0x20) + 0xC0) + 0x70);
            L_21C0264:
            System.Collections.Generic.List<object>.AddWithResize(x0, x19);
            L_21C026C:
            return x19;
            L_21C027C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C097C Offset: 0x21C097C
        private TextMeshProUGUI InstantiateLabel()
        {
            if ((*(0x3B0C3B5) & 1) != 0) {
                x19 = this;
                goto L_21C09C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3B5) = 1;
            L_21C09C8:
            if (*(0x3B0666F) != 0) {
                x20 = this.LabelPrefab;
                goto L_21C09EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = this.LabelPrefab;
            L_21C09EC:
            if (*(0x3B06670) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                x21 = &slot(typeof(UnityEngine.Vector3));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21C0A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            x21 = &slot(typeof(UnityEngine.Vector3));
            x22 = &slot(typeof(UnityEngine.Object));
            L_21C0A2C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
                f12 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
                f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
                f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
                x19 = this.LabelHolderTransform;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<TextMeshProUGUI>()));
                goto L_21C0A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
            f12 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
            f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
            f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            x19 = this.LabelHolderTransform;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<TextMeshProUGUI>()));
            L_21C0A60:
            t1 = UnityEngine.Object.Instantiate<object>(x20, x19, MEM64(x22), x3);
            if (t1 == 0) {
                x0 = t1;
                goto L_21C0B04;
            }
            t2 = TMPro.TMP_Text.get_transform(t1);
            if (*(0x3B07B17) != 0) {
                x0 = t2;
                x19 = t1;
                x20 = t2;
                goto L_21C0AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x19 = t1;
            x20 = t2;
            L_21C0AC0:
            if (x20 == 0) goto L_21C0B04;
            UnityEngine.Transform.set_localScale(x20, 0);
            return x19;
            L_21C0B04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C0B08 Offset: 0x21C0B08
        public void .ctor()
        {
            if ((*(0x3B0C3B6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<TextMeshProUGUI>));
                goto L_21C0B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TextMeshProUGUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<TextMeshProUGUI>));
            *(0x3B0C3B6) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<TextMeshProUGUI>));
            L_21C0B4C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21C0BFC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.pool = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21C0BFC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.activeLabels = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            if (*(0x3B0666F) != 0) goto L_21C0BC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_21C0BC4:
            this.LabelOffsetFudge = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x48) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_21C0BFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
