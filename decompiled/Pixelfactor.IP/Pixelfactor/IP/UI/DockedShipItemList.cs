// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 112
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DockedShipItemList : ScrollList<UnitComponentHolder>
    {
        // ---- Fields ----
        public UnitHangar Hangar; // 0xF8
        public Faction LocalFaction; // 0x100

        // ---- Methods ----

        // RVA: 0x1E67E58 Offset: 0x1E67E58
        protected override void OnRefreshing()
        {
            if ((*(0x3B0A415) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitComponentHolder>));
                goto L_1E67F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockedShipItemUI));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<UnitComponentHolder, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<UnitComponentHolder, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<UnitComponentHolder, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScrollListItem<UnitComponentHolder>>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.OnRefreshing()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.get_UIItemPool()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockedShipItemList.<>c.<OnRefreshing>b__2_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockedShipItemList.<>c.<OnRefreshing>b__2_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.DockedShipItemList.<>c.<OnRefreshing>b__2_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c));
            *(0x3B0A415) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            L_1E67F9C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E68488;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = this.Hangar;
                goto L_1E67FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = this.Hangar;
            L_1E67FD8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E683D0;
            if (this.Hangar == 0) {
                x0 = t1;
                goto L_1E68488;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c);
                x21 = MEM64(this.Hangar + 0x30);
                x24 = &slot(typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c));
                goto L_1E68014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c));
            x0 = typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c);
            x21 = MEM64(this.Hangar + 0x30);
            x24 = &slot(typeof(Pixelfactor.IP.UI.DockedShipItemList.<>c));
            L_1E68014:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x25 = &slot(typeof(System.Func<UnitComponentHolder, bool>));
                goto L_1E6807C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x25 = &slot(typeof(System.Func<UnitComponentHolder, bool>));
                goto L_1E68038;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            x25 = &slot(typeof(System.Func<UnitComponentHolder, bool>));
            L_1E68038:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1E68488;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.DockedShipItemList.<>c.<OnRefreshing>b__2_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1E6807C:
            t2 = System.Linq.Enumerable.OrderBy<object, bool>(x21, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t2;
                x8 = MEM64(x24);
                goto L_1E680B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t2;
            x8 = MEM64(x24);
            L_1E680B0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E68114;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E680D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
            x8 = MEM64(x24);
            L_1E680D0:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1E68488;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.DockedShipItemList.<>c.<OnRefreshing>b__2_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_1E68114:
            t3 = System.Linq.Enumerable.ThenBy<object, bool>(x21, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t3;
                x8 = MEM64(x24);
                goto L_1E68148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t3;
            x8 = MEM64(x24);
            L_1E68148:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1E681B4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<UnitComponentHolder, string>));
                goto L_1E68170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<UnitComponentHolder, string>));
            x8 = MEM64(x24);
            L_1E68170:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E68488;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.DockedShipItemList.<>c.<OnRefreshing>b__2_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x18), x0);
            x22 = x0;
            L_1E681B4:
            t4 = System.Linq.Enumerable.ThenBy<object, object>(x21, x22);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E68488;
            }
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitComponentHolder>);
                x21 = t4;
                goto L_1E6820C;
            }
            x0 = t4;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitComponentHolder>);
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x21 = t4;
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_1E681F4:
            if (MEM64(x10 - 0x8) == x1) goto L_1E6821C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E681F4;
            }
            L_1E6820C:
            il2cpp_helper_0xB00148(x21);
            goto L_1E68228;
            L_1E6821C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E68228:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x21 = t5;
                x24 = &slot(typeof(System.IDisposable));
                goto L_1E684B0;
            }
            x0 = t5;
            x21 = t5;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<UnitComponentHolder>));
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(methodof(System.Collections.Generic.List<UnitComponentHolder>.Add()));
            L_1E6825C:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1E6828C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1E68274:
            if (MEM64(x10 - 0x8) == x1) goto L_1E6829C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E68274;
            }
            L_1E6828C:
            il2cpp_helper_0xB00148(x21);
            goto L_1E682A8;
            L_1E6829C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E682A8:
            t6 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1E6836C;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1E682E8;
            }
            x0 = t6;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1E682D0:
            if (MEM64(x10 - 0x8) == x1) goto L_1E682F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E682D0;
            }
            L_1E682E8:
            il2cpp_helper_0xB00148(x21);
            goto L_1E68304;
            L_1E682F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E68304:
            t7 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t7;
                x1 = t7;
                goto L_1E684AC;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x1 = t7;
                x9 = MEM64(x25);
                goto L_1E68354;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), t7);
            goto L_1E6825C;
            L_1E68354:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            goto L_1E6825C;
            L_1E6836C:
            x22 = 0;
            L_1E68370:
            if (x21 == 0) goto L_1E683CC;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1E683A4;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1E6838C:
            if (MEM64(x10 - 0x8) == x1) goto L_1E683B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E6838C;
            }
            L_1E683A4:
            il2cpp_helper_0xB00148(x21);
            goto L_1E683C0;
            L_1E683B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E683C0:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E683CC:
            if (x22 != 0) goto L_1E684B4;
            L_1E683D0:
            t9 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, x20, MEM64(MEM64(this) + 0x1F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x40) == 0) {
                x0 = t9;
                goto L_1E68488;
            }
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<ScrollListItem<UnitComponentHolder>>.get_Item()));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>.OnRefreshing()));
            x23 = &slot(typeof(Pixelfactor.IP.UI.DockedShipItemUI));
            x8 = MEM64(this + 0x40);
            L_1E68408:
            if (x20 >= MEM32(x8 + 0x18)) goto L_1E6848C;
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1E68488;
            }
            t10 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x90), x20);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E68488;
            }
            if (MEM8(MEM64(t10) + 0x12C) < MEM8(MEM64(x23) + 0x12C)) {
                x0 = t10;
                x1 = MEM64(x23);
                goto L_1E684A8;
            }
            if (MEM64(MEM64(MEM64(t10) + 0xC8)[(MEM8(MEM64(x23) + 0x12C) - 1)]) != MEM64(x23)) {
                x0 = t10;
                x1 = MEM64(x23);
                goto L_1E684A8;
            }
            MEM64(t10 + 0x60) = this.LocalFaction;
            if (MEM64(MEM64(MEM64(t10) + 0xC8)[(MEM8(MEM64(x23) + 0x12C) - 1)]) != MEM64(x23)) {
                x0 = t10;
                x1 = MEM64(x23);
                goto L_1E684A8;
            }
            IL2CPP_WRITE_BARRIER((t10 + 0x60), this.LocalFaction);
            if (MEM64(this + 0x40) != 0) {
                x20 = (x20 + 1);
                x8 = MEM64(this + 0x40);
                goto L_1E68408;
            }
            L_1E68488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E6848C:
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this); // tail call
            return;
            L_1E684A8:
            il2cpp_helper_0xB0EE7C(x0);
            L_1E684AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E684B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E684B4:
            il2cpp_helper_0xAF5570(x22);
            goto L_1E684CC;
            L_1E684CC:
            if (x1 != 1) {
                x23 = x0;
                goto L_1E684EC;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x22 = MEM64(t11);
            goto L_1E68370;
            L_1E684EC:
            if (x21 == 0) {
                x22 = 0;
                goto L_1E6854C;
            }
            x22 = 0;
            L_1E684F4:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1E68524;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1E6850C:
            if (MEM64(x10 - 0x8) == x1) goto L_1E68534;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E6850C;
            }
            L_1E68524:
            il2cpp_helper_0xB00148(x21);
            goto L_1E68540;
            L_1E68534:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E68540:
            t13 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E6854C:
            if (x22 != 0) goto L_1E68558;
            _Unwind_Resume(x23);
            L_1E68558:
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x23 = x0;
                goto L_1E684F4;
            }
            x23 = x0;
            goto L_1E6854C;
        }

        // RVA: 0x1E68570 Offset: 0x1E68570
        public void .ctor()
        {
            if ((*(0x3B0A416) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>));
                goto L_1E685B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>));
            *(0x3B0A416) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>));
            L_1E685B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>..ctor()));
                goto L_1E685C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitComponentHolder>..ctor()));
            L_1E685C8:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
