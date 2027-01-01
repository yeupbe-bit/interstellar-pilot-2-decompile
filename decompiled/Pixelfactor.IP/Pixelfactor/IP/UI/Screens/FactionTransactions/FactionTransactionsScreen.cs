// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FactionTransactions
// TypeDefIndex: 766
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FactionTransactions
{
    public class FactionTransactionsScreen : EngineScreen
    {
        // ---- Fields ----
        private float lastTransactionTime; // 0xB4
        private Faction <Faction>k__BackingField; // 0xB8
        public FactionTransactionsItemList TransactionsItemList; // 0xC0
        public UnitContextButton UnitContextButton; // 0xC8

        // ---- Methods ----

        // RVA: 0x1E87A08 Offset: 0x1E87A08
        public Faction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x1E87A10 Offset: 0x1E87A10
        public void set_Faction(Faction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB8), value); // tail call
            return;
        }

        // RVA: 0x1E87A18 Offset: 0x1E87A18
        protected override void awake()
        {
            if ((*(0x3B0A585) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<FactionTransaction>));
                goto L_1E87A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsScreen.TransactionsItemList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionTransaction>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<FactionTransaction>));
            *(0x3B0A585) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<FactionTransaction>));
            L_1E87A64:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E87AC0;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsScreen.TransactionsItemList_SelectedItemChanged()));
            if (this.TransactionsItemList == 0) goto L_1E87AC0;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.TransactionsItemList, x0); // tail call
            return;
            L_1E87AC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E87AC4 Offset: 0x1E87AC4
        private void TransactionsItemList_SelectedItemChanged(ScrollList<FactionTransaction> sender, FactionTransaction oldItem, FactionTransaction newItem)
        {
        }

        // RVA: 0x1E87B54 Offset: 0x1E87B54
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsScreen.RefreshTransactions(this);
            Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsScreen.RefreshUnitContextMenu(this); // tail call
            return;
        }

        // RVA: 0x1E87AC8 Offset: 0x1E87AC8
        private void RefreshUnitContextMenu()
        {
            if ((*(0x3B0A586) & 1) != 0) {
                x20 = this;
                goto L_1E87AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionTransaction>.get_FirstSelectedItem()));
            *(0x3B0A586) = 1;
            L_1E87AF4:
            if (this.TransactionsItemList == 0) {
                x0 = this.TransactionsItemList;
                goto L_1E87B50;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TransactionsItemList);
            if (t1 == 0) {
                x0 = t1;
                x19 = this.UnitContextButton;
                goto L_1E87B34;
            }
            if (this.TransactionsItemList == 0) {
                x0 = this.TransactionsItemList;
                goto L_1E87B50;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TransactionsItemList);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E87B50;
            }
            if (this.UnitContextButton == 0) {
                x0 = t2;
                goto L_1E87B50;
            }
            x19 = this.UnitContextButton;
            goto L_1E87B3C;
            L_1E87B34:
            if (x19 == 0) goto L_1E87B50;
            L_1E87B3C:
            Pixelfactor.IP.UI.UnitContextButton.SetUnit(x19, 0); // tail call
            return;
            L_1E87B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E87B78 Offset: 0x1E87B78
        private void RefreshTransactions()
        {
            if ((*(0x3B0A587) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E87BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A587) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E87BAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<Faction>k__BackingField;
                goto L_1E87BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<Faction>k__BackingField;
            L_1E87BC0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E87C24;
            if (this.lastTransactionTime == 0) {
                x0 = t1;
                x8 = this.<Faction>k__BackingField;
                goto L_1E87BF8;
            }
            if (this.<Faction>k__BackingField == 0) {
                x0 = t1;
                goto L_1E87C30;
            }
            if (MEM32(this.<Faction>k__BackingField + 0x118) > this.lastTransactionTime) {
                x8 = this.<Faction>k__BackingField;
                goto L_1E87BFC;
            }
            goto L_1E87C24;
            L_1E87BF8:
            if (x8 == 0) goto L_1E87C30;
            L_1E87BFC:
            if (this.TransactionsItemList == 0) {
                x0 = this.TransactionsItemList;
                goto L_1E87C30;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.TransactionsItemList) + 0x1E8))(this.TransactionsItemList, MEM64(x8 + 0x120), MEM64(MEM64(this.TransactionsItemList) + 0x1F0), x3, x4, x5, x6, x7);
            if (this.<Faction>k__BackingField == 0) {
                x0 = t2;
                goto L_1E87C30;
            }
            this.lastTransactionTime = MEM32(this.<Faction>k__BackingField + 0x118);
            L_1E87C24:
            return;
            L_1E87C30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E87C50 Offset: 0x1E87C50
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.UI.Screens.FactionTransactions.FactionTransactionsScreen.RefreshTransactions(this); // tail call
            return;
        }

        // RVA: 0x1E87C34 Offset: 0x1E87C34
        public IEnumerable<FactionTransaction> GetTransactions()
        {
            if (this.<Faction>k__BackingField == 0) {
                x0 = this;
                goto L_1E87C4C;
            }
            return MEM64(this.<Faction>k__BackingField + 0x120);
            L_1E87C4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E87C6C Offset: 0x1E87C6C
        private void SetWaypointButtonClick()
        {
            if ((*(0x3B0A588) & 1) != 0) {
                x19 = this;
                goto L_1E87CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionTransaction>.get_FirstSelectedItem()));
            *(0x3B0A588) = 1;
            L_1E87CA4:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E87D4C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x4B0);
                goto L_1E87CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x4B0);
            L_1E87CD4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E87D40;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E87D4C;
            }
            if (this.TransactionsItemList == 0) {
                x0 = t3;
                goto L_1E87D4C;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TransactionsItemList);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E87D4C;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = t4;
                goto L_1E87D4C;
            }
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToUnit(MEM64(t3 + 0x4B0), MEM64(t4 + 0x28), 1, 1); // tail call
            return;
            L_1E87D40:
            return;
            L_1E87D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E87D50 Offset: 0x1E87D50
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
