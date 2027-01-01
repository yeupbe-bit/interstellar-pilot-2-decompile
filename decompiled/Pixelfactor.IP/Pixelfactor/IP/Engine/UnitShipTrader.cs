// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1230
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitShipTrader : MonoBehaviour
    {
        // ---- Fields ----
        public UnitShipTraderProfile Profile; // 0x18
        public List<UnitShipTraderItem> ShipTradeItems; // 0x20

        // ---- Methods ----

        // RVA: 0x1F65504 Offset: 0x1F65504
        public List<UnitShipTraderItem> GetShipItems()
        {
            if ((*(0x3B0AE7F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F65538;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE7F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F65538:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Profile;
                goto L_1F6554C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Profile;
            L_1F6554C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F65570;
            if (this.Profile == 0) {
                x0 = t1;
                goto L_1F65584;
            }
            x8 = (this.Profile + 0x18);
            goto L_1F65574;
            L_1F65570:
            x8 = (this + 0x20);
            L_1F65574:
            return MEM64(x8);
            L_1F65584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F65588 Offset: 0x1F65588
        public void TrimDuplicates()
        {
            if ((*(0x3B0AE80) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitClass>));
                goto L_1F6560C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitClass>));
            *(0x3B0AE80) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitClass>));
            L_1F6560C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F65720;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.ShipTradeItems == 0) {
                x0 = this.ShipTradeItems;
                goto L_1F65720;
            }
            x0 = this.ShipTradeItems;
            x20 = x0;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<UnitShipTraderItem>.get_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List<UnitClass>.Contains()));
            x24 = &slot(methodof(System.Collections.Generic.List<UnitShipTraderItem>.RemoveAt()));
            x25 = &slot(methodof(System.Collections.Generic.List<UnitClass>.Add()));
            L_1F65658:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F65724;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F65720;
            }
            t2 = System.Collections.Generic.List<object>.Contains(x20, MEM64(t1 + 0x18));
            if (this.ShipTradeItems == 0) {
                x0 = t2;
                goto L_1F65720;
            }
            if ((t2 & 1) == 0) {
                x8 = this.ShipTradeItems;
                goto L_1F656A8;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.ShipTradeItems, x21);
            x21 = (x21 - 1);
            goto L_1F65714;
            L_1F656A8:
            t3 = System.Collections.Generic.List<object>.get_Item(x8, x21);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F65720;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t3;
                x1 = MEM64(t3 + 0x18);
                goto L_1F65720;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x1 = MEM64(t3 + 0x18);
                x9 = MEM64(x25);
                goto L_1F65700;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = MEM64(t3 + 0x18);
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), MEM64(t3 + 0x18));
            goto L_1F65714;
            L_1F65700:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            L_1F65714:
            if (this.ShipTradeItems != 0) {
                x0 = this.ShipTradeItems;
                x21 = (x21 + 1);
                goto L_1F65658;
            }
            x0 = this.ShipTradeItems;
            L_1F65720:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F65724:
            return;
        }

        // RVA: 0x1F65738 Offset: 0x1F65738
        public bool Sells(UnitClass unitClass)
        {
            if ((*(0x3B0AE81) & 1) != 0) {
                x1 = unitClass;
                x19 = unitClass;
                x20 = this;
                x21 = 0x3b0a000;
                goto L_1F657A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE81) = 1;
            x21 = 0x3b0a000;
            L_1F657A0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.UnitShipTrader.GetShipItems(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F65864;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F657E0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F6582C;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_1F65860;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = *(0x18);
                goto L_1F6580C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = *(0x18);
            L_1F6580C:
            t4 = UnityEngine.Object.op_Equality(x20, unitClass);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F657E0;
            }
            x0 = t4;
            x19 = 1;
            x20 = 4;
            goto L_1F65834;
            L_1F6582C:
            x19 = 0;
            x20 = 5;
            L_1F65834:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F65840:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_1F65860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F65864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F65874;
            L_1F65874:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F658A8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F658B0;
            }
            x19 = 0;
            x20 = MEM64(t5);
            goto L_1F65840;
            L_1F658A8:
            x20 = 0;
            goto L_1F658BC;
            L_1F658B0:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F658BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F658D4;
            _Unwind_Resume(x19);
            L_1F658D4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F658E0 Offset: 0x1F658E0
        public void .ctor()
        {
            if ((*(0x3B0AE82) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitShipTraderItem>));
                goto L_1F65920;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitShipTraderItem>));
            *(0x3B0AE82) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitShipTraderItem>));
            L_1F65920:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F65964;
            System.Collections.Generic.List<object>.ctor(x0);
            this.ShipTradeItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F65964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
