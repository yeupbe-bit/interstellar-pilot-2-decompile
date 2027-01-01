// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm
// TypeDefIndex: 846
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm
{
    internal class BuySectorIntelConfirmScreen : EngineScreen
    {
        // ---- Fields ----
        public ToggleWaypointButtonController ToggleWaypointController; // 0xB8
        private List<Unit> units; // 0xC0
        public BuySectorIntelConfirmItemList BuySectorIntelConfirmItemList; // 0xC8

        // ---- Methods ----

        // RVA: 0x1EA1FE8 Offset: 0x1EA1FE8
        protected override void awake()
        {
            if ((*(0x3B0A6D0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Unit>));
                goto L_1EA2034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmScreen.BuySectorIntelConfirmItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Unit>));
            *(0x3B0A6D0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Unit>));
            L_1EA2034:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA2090;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmScreen.BuySectorIntelConfirmItemList_SelectedItemChanged()));
            if (this.BuySectorIntelConfirmItemList == 0) goto L_1EA2090;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.BuySectorIntelConfirmItemList, x0); // tail call
            return;
            L_1EA2090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA2094 Offset: 0x1EA2094
        private void BuySectorIntelConfirmItemList_SelectedItemChanged(ScrollList<Unit> sender, Unit oldItem, Unit newItem)
        {
        }

        // RVA: 0x1EA2098 Offset: 0x1EA2098
        private void RefreshWaypointToggleEnabled()
        {
            if ((*(0x3B0A6D1) & 1) != 0) {
                x19 = this;
                goto L_1EA20C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_FirstSelectedItem()));
            *(0x3B0A6D1) = 1;
            L_1EA20C4:
            if (this.BuySectorIntelConfirmItemList == 0) {
                x0 = this.BuySectorIntelConfirmItemList;
                goto L_1EA20FC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.BuySectorIntelConfirmItemList);
            if (this.ToggleWaypointController == 0) {
                x0 = t1;
                goto L_1EA20FC;
            }
            MEM64(this.ToggleWaypointController + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((this.ToggleWaypointController + 0x20), t1); // tail call
            return;
            L_1EA20FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA2100 Offset: 0x1EA2100
        public List<Unit> get_Units()
        {
            return this.units;
        }

        // RVA: 0x1EA2108 Offset: 0x1EA2108
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.BuySectorIntelConfirmItemList == 0) {
                x0 = this.BuySectorIntelConfirmItemList;
                goto L_1EA213C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.BuySectorIntelConfirmItemList) + 0x1E8))(this.BuySectorIntelConfirmItemList, this.units, MEM64(MEM64(this.BuySectorIntelConfirmItemList) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm.BuySectorIntelConfirmScreen.RefreshWaypointToggleEnabled(this); // tail call
            return;
            L_1EA213C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA2140 Offset: 0x1EA2140
        public void .ctor()
        {
            if ((*(0x3B0A6D2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_1EA2180;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0A6D2) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_1EA2180:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA21C4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.units = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_1EA21C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
