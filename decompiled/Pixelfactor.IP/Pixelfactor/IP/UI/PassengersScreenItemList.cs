// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 235
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class PassengersScreenItemList : ScrollList<PassengerGroup>
    {
        // ---- Fields ----
        public PassengersScreen PassengerInfoScreen; // 0xF8

        // ---- Methods ----

        // RVA: 0x20A56DC Offset: 0x20A56DC
        protected override void OnRefreshing()
        {
            if ((*(0x3B0B923) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<PassengerGroup>));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.OnRefreshing()));
                goto L_20A574C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PassengerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.OnRefreshing()));
            *(0x3B0B923) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<PassengerGroup>));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>.OnRefreshing()));
            L_20A574C:
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20A5880;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.PassengerInfoScreen == 0) goto L_20A5880;
            Pixelfactor.IP.UI.PassengersScreenItemList.AddPassengersOnUnit(x0, MEM64(this.PassengerInfoScreen + 0xC8), x0);
            if (this.PassengerInfoScreen == 0) goto L_20A5880;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(this.PassengerInfoScreen + 0xC8);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A57B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = MEM64(this.PassengerInfoScreen + 0xC8);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A57B0:
            if (*(0x3B067FB) != 0) goto L_20A57D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20A57D0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20A57E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20A57E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A5880;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                goto L_20A5818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            L_20A5818:
            t2 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t2 & 1) == 0) goto L_20A5860;
            if (this.PassengerInfoScreen == 0) {
                x0 = this.PassengerInfoScreen;
                goto L_20A5880;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this.PassengerInfoScreen);
            if (t3 == 0) {
                x0 = t3;
                goto L_20A5880;
            }
            t4 = Pixelfactor.IP.UI.DockUI.get_CanDockedShipTrade(t3);
            if ((t4 & 1) == 0) goto L_20A5860;
            if (this.PassengerInfoScreen == 0) {
                x0 = t4;
                goto L_20A5880;
            }
            Pixelfactor.IP.UI.PassengersScreenItemList.AddPassengersOnUnitWaitingForPickup(t4, MEM64(this.PassengerInfoScreen + 0xC0), x20);
            L_20A5860:
            goto MEM64(MEM64(this) + 0x1E8); // indirect jump / switch
            L_20A5880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A5A48 Offset: 0x20A5A48
        private void AddPassengersOnUnitWaitingForPickup(Unit unit, List<PassengerGroup> cache)
        {
            if ((*(0x3B0B924) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = cache;
                x2 = cache;
                x20 = unit;
                x21 = 0x3b0b000;
                goto L_20A5AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.GetEnumerator()));
            *(0x3B0B924) = 1;
            x21 = 0x3b0b000;
            L_20A5AB0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_20A5BC0;
            if (MEM64(unit + 0x88) == 0) goto L_20A5BC0;
            if (MEM64(MEM64(unit + 0x88) + 0x130) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x130);
                goto L_20A5BC0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x130));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<PassengerGroup>.Add()));
            L_20A5B08:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A5B94;
            }
            if (unit == 0) {
                x0 = t2;
                goto L_20A5BB4;
            }
            t3 = Pixelfactor.IP.Engine.PassengerGroup.get_IsWaitingForPickup(unit);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20A5B08;
            }
            if (cache == 0) {
                x0 = t3;
                goto L_20A5BB8;
            }
            MEM32(cache + 0x1C) = (MEM32(cache + 0x1C) + 1);
            if (MEM64(cache + 0x10) == 0) {
                x0 = t3;
                goto L_20A5BBC;
            }
            if (MEM64(cache + 0x18) >= MEM32(MEM64(cache + 0x10) + 0x18)) {
                x9 = MEM64(x23);
                goto L_20A5B78;
            }
            MEM32(cache + 0x18) = (MEM64(cache + 0x18) + 1);
            MEM64((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20) = unit;
            IL2CPP_WRITE_BARRIER(((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20), unit);
            goto L_20A5B08;
            L_20A5B78:
            System.Collections.Generic.List<object>.AddWithResize(cache, unit);
            goto L_20A5B08;
            L_20A5B94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20A5BA0:
            return;
            L_20A5BB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A5BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A5BBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A5BC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A5BD4;
            L_20A5BD4:
            if (x1 != 1) {
                x19 = x0;
                goto L_20A5C08;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_20A5BA0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_20A5C08:
            x20 = 0;
            goto L_20A5C14;
            L_20A5C14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20A5C2C;
            _Unwind_Resume(x19);
            L_20A5C2C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A5884 Offset: 0x20A5884
        private void AddPassengersOnUnit(Unit unit, List<PassengerGroup> cache)
        {
            if ((*(0x3B0B925) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = cache;
                x2 = cache;
                x20 = unit;
                x21 = 0x3b0b000;
                goto L_20A58EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.GetEnumerator()));
            *(0x3B0B925) = 1;
            x21 = 0x3b0b000;
            L_20A58EC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_20A59D4;
            if (MEM64(unit + 0x88) == 0) goto L_20A59D4;
            if (MEM64(MEM64(unit + 0x88) + 0x130) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x130);
                goto L_20A59D4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x130));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List<PassengerGroup>.Add()));
            L_20A5934:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A59A4;
            }
            if (cache == 0) {
                x0 = t2;
                goto L_20A59C4;
            }
            MEM32(cache + 0x1C) = (MEM32(cache + 0x1C) + 1);
            if (MEM64(cache + 0x10) == 0) {
                x0 = t2;
                x1 = 0;
                goto L_20A59CC;
            }
            if (MEM64(cache + 0x18) >= MEM32(MEM64(cache + 0x10) + 0x18)) {
                x1 = 0;
                x9 = MEM64(x22);
                goto L_20A598C;
            }
            MEM32(cache + 0x18) = (MEM64(cache + 0x18) + 1);
            MEM64((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(cache + 0x10) + MEM64(cache + 0x18)) + 0x20), 0);
            goto L_20A5934;
            L_20A598C:
            System.Collections.Generic.List<object>.AddWithResize(cache, x1);
            goto L_20A5934;
            L_20A59A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20A59B0:
            return;
            L_20A59C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A59CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_20A59D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A59E4;
            L_20A59E4:
            if (x1 != 1) {
                x19 = x0;
                goto L_20A5A18;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_20A59B0;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_20A5A18:
            x20 = 0;
            goto L_20A5A24;
            L_20A5A24:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20A5A3C;
            _Unwind_Resume(x19);
            L_20A5A3C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A5C38 Offset: 0x20A5C38
        public void .ctor()
        {
            if ((*(0x3B0B926) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>));
                goto L_20A5C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>));
            *(0x3B0B926) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>));
            L_20A5C78:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>..ctor()));
                goto L_20A5C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PassengerGroup>..ctor()));
            L_20A5C90:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
