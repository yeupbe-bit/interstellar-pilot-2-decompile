// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 211
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ScenarioItemListUI : ScrollList<ScenarioInfo>
    {
        // ---- Fields ----
        public List<ScenarioInfo> VisibleScenarios; // 0xF8
        public bool ShowTutorials; // 0x100
        public bool ShowMissions; // 0x101

        // ---- Methods ----

        // RVA: 0x1F9A9E4 Offset: 0x1F9A9E4
        protected override void OnRefreshing()
        {
            if ((*(0x3B0B0A2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ScenarioInfo>));
                x21 = 0x3b0b000;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.OnRefreshing()));
                goto L_1F9AB1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ScenarioInfo, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<ScenarioInfo, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<ScenarioInfo, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ScenarioInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ScenarioInfo, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ScenarioInfo, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<OnRefreshing>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.OnRefreshing()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_5()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c));
            *(0x3B0B0A2) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ScenarioInfo>));
            x21 = 0x3b0b000;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>.OnRefreshing()));
            L_1F9AB1C:
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F9B114;
            System.Collections.Generic.List<object>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ScenarioInfo, bool>));
            if (x0 == 0) {
                x20 = x0;
                x21 = this.VisibleScenarios;
                goto L_1F9B114;
            }
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<OnRefreshing>b__3_0()));
            t1 = System.Linq.Enumerable.Where<object>(this.VisibleScenarios, x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c) + 0xE0) != 0) {
                x20 = x0;
                x21 = t1;
                x24 = &slot(typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c));
                x25 = &slot(typeof(System.Func<ScenarioInfo, bool>));
                x8 = typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c);
                goto L_1F9ABB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c));
            x20 = x0;
            x21 = t1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c));
            x25 = &slot(typeof(System.Func<ScenarioInfo, bool>));
            x8 = typeof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c);
            L_1F9ABB8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1F9AC1C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1F9ABD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = MEM64(MEM64(x8 + 0xB8) + 0x8);
            x8 = MEM64(x24);
            L_1F9ABD8:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F9B114;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1F9AC1C:
            t2 = System.Linq.Enumerable.OrderBy<object, bool>(x21, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t2;
                x8 = MEM64(x24);
                goto L_1F9AC50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t2;
            x8 = MEM64(x24);
            L_1F9AC50:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1F9ACB4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1F9AC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
            x8 = MEM64(x24);
            L_1F9AC70:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F9B114;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_1F9ACB4:
            t3 = System.Linq.Enumerable.ThenBy<object, bool>(x21, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t3;
                x8 = MEM64(x24);
                goto L_1F9ACE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t3;
            x8 = MEM64(x24);
            L_1F9ACE8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                x25 = &slot(typeof(System.Func<ScenarioInfo, int>));
                goto L_1F9AD54;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                x25 = &slot(typeof(System.Func<ScenarioInfo, int>));
                goto L_1F9AD10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = MEM64(MEM64(x8 + 0xB8) + 0x18);
            x25 = &slot(typeof(System.Func<ScenarioInfo, int>));
            x8 = MEM64(x24);
            L_1F9AD10:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F9B114;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_3()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x18), x0);
            x22 = x0;
            L_1F9AD54:
            t4 = System.Linq.Enumerable.ThenBy<object, int>(x21, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t4;
                x26 = &slot(methodof(System.Linq.Enumerable.ThenBy<ScenarioInfo, int>()));
                x8 = MEM64(x24);
                goto L_1F9AD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t4;
            x26 = &slot(methodof(System.Linq.Enumerable.ThenBy<ScenarioInfo, int>()));
            x8 = MEM64(x24);
            L_1F9AD88:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_1F9ADEC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_1F9ADA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = MEM64(MEM64(x8 + 0xB8) + 0x20);
            x8 = MEM64(x24);
            L_1F9ADA8:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F9B114;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_4()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x20), x0);
            x22 = x0;
            L_1F9ADEC:
            t5 = System.Linq.Enumerable.ThenBy<object, int>(x21, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t5;
                x8 = MEM64(x24);
                goto L_1F9AE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t5;
            x8 = MEM64(x24);
            L_1F9AE18:
            if (MEM64(MEM64(x8 + 0xB8) + 0x28) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x28);
                goto L_1F9AE7C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x28);
                goto L_1F9AE38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = MEM64(MEM64(x8 + 0xB8) + 0x28);
            x8 = MEM64(x24);
            L_1F9AE38:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F9B114;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.ScenarioItemListUI.<>c.<OnRefreshing>b__3_5()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x28), x0);
            x22 = x0;
            L_1F9AE7C:
            t6 = System.Linq.Enumerable.ThenBy<object, int>(x21, x22);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F9B114;
            }
            if (MEM16(MEM64(t6) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ScenarioInfo>);
                x21 = t6;
                goto L_1F9AECC;
            }
            x0 = t6;
            x1 = typeof(System.Collections.Generic.IEnumerable<ScenarioInfo>);
            x10 = (MEM64(MEM64(t6) + 0xB0) + 8);
            x21 = t6;
            x8 = MEM64(t6);
            x9 = MEM16(MEM64(t6) + 0x12A);
            L_1F9AEB4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F9AEDC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F9AEB4;
            }
            L_1F9AECC:
            il2cpp_helper_0xB00148(x21);
            goto L_1F9AEE8;
            L_1F9AEDC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F9AEE8:
            t7 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                x21 = t7;
                x24 = &slot(typeof(System.IDisposable));
                goto L_1F9B118;
            }
            x0 = t7;
            x21 = t7;
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<ScenarioInfo>));
            x26 = &slot(methodof(System.Collections.Generic.List<ScenarioInfo>.Add()));
            L_1F9AF1C:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F9AF4C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1F9AF34:
            if (MEM64(x10 - 0x8) == x1) goto L_1F9AF5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F9AF34;
            }
            L_1F9AF4C:
            il2cpp_helper_0xB00148(x21);
            goto L_1F9AF68;
            L_1F9AF5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F9AF68:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F9B058;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1F9AFA8;
            }
            x0 = t8;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1F9AF90:
            if (MEM64(x10 - 0x8) == x1) goto L_1F9AFB8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F9AF90;
            }
            L_1F9AFA8:
            il2cpp_helper_0xB00148(x21);
            goto L_1F9AFC4;
            L_1F9AFB8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F9AFC4:
            t9 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t9 == 0) {
                x0 = t9;
                x22 = t9;
                goto L_1F9B10C;
            }
            if (MEM8(t9 + 0x7B) == 0) {
                x0 = t9;
                goto L_1F9AF1C;
            }
            if (MEM8(t9 + 0x7A) != 0) {
                x0 = t9;
                x22 = t9;
                goto L_1F9AFF8;
            }
            t10 = Pixelfactor.IP.Engine.ScenarioInfo.GetIsUnlocked(t9);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F9AF1C;
            }
            x0 = t10;
            x22 = t9;
            L_1F9AFF8:
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_1F9B110;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = MEM64(x26);
                goto L_1F9B03C;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x22);
            goto L_1F9AF1C;
            L_1F9B03C:
            System.Collections.Generic.List<object>.AddWithResize(x20, x22);
            goto L_1F9AF1C;
            L_1F9B058:
            if (x21 == 0) {
                x22 = 0;
                x23 = 10;
                goto L_1F9B0BC;
            }
            x22 = 0;
            x23 = 10;
            L_1F9B064:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1F9B094;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1F9B07C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F9B0A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F9B07C;
            }
            L_1F9B094:
            il2cpp_helper_0xB00148(x21);
            goto L_1F9B0B0;
            L_1F9B0A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F9B0B0:
            t11 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F9B0BC:
            if (x22 != 0) goto L_1F9B11C;
            if (x23 == 10) goto L_1F9B0CC;
            if (x23 != 0) goto L_1F9B0F4;
            L_1F9B0CC:
            goto MEM64(MEM64(this) + 0x1E8); // indirect jump / switch
            L_1F9B0F4:
            return;
            L_1F9B10C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F9B110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F9B114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F9B118:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F9B11C:
            il2cpp_helper_0xAF5570(x22);
            goto L_1F9B13C;
            L_1F9B13C:
            if (x1 != 1) {
                x23 = x0;
                goto L_1F9B164;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            if (x21 != 0) {
                x0 = t13;
                x22 = MEM64(t12);
                x23 = 0;
                goto L_1F9B064;
            }
            x22 = MEM64(t12);
            x23 = 0;
            goto L_1F9B0BC;
            L_1F9B164:
            if (x21 == 0) {
                x22 = 0;
                goto L_1F9B1C4;
            }
            x22 = 0;
            L_1F9B16C:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1F9B19C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1F9B184:
            if (MEM64(x10 - 0x8) == x1) goto L_1F9B1AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F9B184;
            }
            L_1F9B19C:
            il2cpp_helper_0xB00148(x21);
            goto L_1F9B1B8;
            L_1F9B1AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F9B1B8:
            t14 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F9B1C4:
            if (x22 != 0) goto L_1F9B1D0;
            _Unwind_Resume(x23);
            L_1F9B1D0:
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x23 = x0;
                goto L_1F9B16C;
            }
            x23 = x0;
            goto L_1F9B1C4;
        }

        // RVA: 0x1F9B1E8 Offset: 0x1F9B1E8
        public void .ctor()
        {
            if ((*(0x3B0B0A3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ScenarioInfo>));
                goto L_1F9B244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScenarioInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ScenarioInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>));
            *(0x3B0B0A3) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ScenarioInfo>));
            L_1F9B244:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F9B2B8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.VisibleScenarios = x0;
            IL2CPP_WRITE_BARRIER((this + 0xF8), x0);
            MEM8((this + 0xF8) + 0x9) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>) + 0xE0) != 0) {
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>..ctor()));
                goto L_1F9B2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ScenarioInfo>..ctor()));
            L_1F9B2A0:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
            L_1F9B2B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9B2BC Offset: 0x1F9B2BC
        private bool <OnRefreshing>b__3_0(ScenarioInfo e)
        {
            if ((*(0x3B0B0A4) & 1) != 0) {
                x1 = e;
                x19 = e;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F9B2F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B0A4) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F9B2F8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F9B308;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F9B308:
            t1 = UnityEngine.Object.op_Inequality(e, 0);
            if ((t1 & 1) == 0) goto L_1F9B354;
            if (this.ShowTutorials == 0) {
                x0 = t1;
                goto L_1F9B338;
            }
            if (e == 0) {
                x0 = t1;
                goto L_1F9B368;
            }
            if (MEM8(e + 0x40) == 0) {
                x0 = t1;
                goto L_1F9B338;
            }
            x0 = 1;
            goto L_1F9B358;
            L_1F9B338:
            if (this.ShowMissions == 0) goto L_1F9B354;
            if (e == 0) goto L_1F9B368;
            x0 = (MEM8(e + 0x40) == 0 ? 1 : 0);
            goto L_1F9B358;
            L_1F9B354:
            x0 = 0;
            L_1F9B358:
            return x0;
            L_1F9B368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
