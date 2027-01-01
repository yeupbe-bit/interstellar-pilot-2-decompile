// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoTransfer
// TypeDefIndex: 812
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoTransfer
{
    public class CargoTransferUnitController : MonoBehaviour
    {
        // ---- Fields ----
        private Unit unit; // 0x18
        public Text ShipNameText; // 0x20
        public ShipCargoItemList ItemList; // 0x28
        public int TransferMultiplier; // 0x30
        public AdvancedCargoUsageSlider AdvancedCargoUsageSlider; // 0x38
        public Text TransferText; // 0x40

        // ---- Methods ----

        // RVA: 0x1E9A2C8 Offset: 0x1E9A2C8
        public bool CanDoTransfer(CargoTransferData transferData)
        {
            if ((*(0x3B0A660) & 1) != 0) {
                x0 = this;
                x1 = transferData;
                x19 = transferData;
                x20 = this;
                goto L_1E9A2F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A660) = 1;
            L_1E9A2F8:
            if (transferData == 0) goto L_1E9A398;
            if (MEM64(transferData + 0x18) == 0) goto L_1E9A388;
            if (MEM32(transferData + 0x10) == 0) goto L_1E9A388;
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.GetTransferLoad(this, transferData);
            t1 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_1E9A340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_1E9A340:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E9A388;
            t3 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this);
            if (MEM64(transferData + 0x18) == 0) {
                x0 = t3;
                goto L_1E9A398;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1E9A398;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CanChangeCargo(t3, MEM64(MEM64(transferData + 0x18) + 0x10), (MEM32(transferData + 0x10) * this.TransferMultiplier)); // tail call
            L_1E9A388:
            return 0;
            L_1E9A398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A8F8 Offset: 0x1E9A8F8
        private int GetTransferUnits(CargoTransferData transferData)
        {
            if (transferData == 0) {
                x0 = this;
                x1 = transferData;
                goto L_1E9A914;
            }
            return (this.TransferMultiplier * MEM32(transferData + 0x10));
            L_1E9A914:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A8BC Offset: 0x1E9A8BC
        private float GetTransferLoad(CargoTransferData transferData)
        {
            if (transferData == 0) {
                x0 = this;
                x1 = transferData;
                goto L_1E9A8F4;
            }
            if (MEM64(transferData + 0x18) == 0) goto L_1E9A8F4;
            if (MEM64(MEM64(transferData + 0x18) + 0x10) == 0) goto L_1E9A8F4;
            return this;
            L_1E9A8F4:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1E9A440 Offset: 0x1E9A440
        public void DoTransfer(CargoTransferData transferData)
        {
            if ((*(0x3B0A661) & 1) != 0) {
                x1 = transferData;
                x19 = transferData;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E9A47C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A661) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E9A47C:
            t1 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_1E9A49C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_1E9A49C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E9A4EC;
            t3 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this);
            if (transferData == 0) {
                x0 = t3;
                goto L_1E9A4FC;
            }
            if (MEM64(transferData + 0x18) == 0) {
                x0 = t3;
                goto L_1E9A4FC;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1E9A4FC;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(t3, MEM64(MEM64(transferData + 0x18) + 0x10), (MEM32(transferData + 0x10) * this.TransferMultiplier)); // tail call
            L_1E9A4EC:
            return;
            L_1E9A4FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9978C Offset: 0x1E9978C
        public CargoBayComponent get_CargoBayComponent()
        {
            if ((*(0x3B0A662) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E997C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A662) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E997C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1E997D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1E997D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E99800;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1E99810;
            }
            return Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.unit); // tail call
            L_1E99800:
            return 0;
            L_1E99810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A918 Offset: 0x1E9A918
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1E9A920 Offset: 0x1E9A920
        public void set_Unit(Unit value)
        {
            if ((*(0x3B0A663) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E9A95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A663) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E9A95C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x18);
                x22 = this.unit;
                goto L_1E9A974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x18);
            x22 = this.unit;
            L_1E9A974:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1E9A9B8;
            this.unit = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (this.AdvancedCargoUsageSlider == 0) {
                x0 = this.AdvancedCargoUsageSlider;
                goto L_1E9A9C8;
            }
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.SetUnit(this.AdvancedCargoUsageSlider, MEM64(x21)); // tail call
            return;
            L_1E9A9B8:
            return;
            L_1E9A9C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A9CC Offset: 0x1E9A9CC
        private float GetCargoUsage()
        {
            if ((*(0x3B0A664) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9AA00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A664) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E9AA00:
            t1 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E9AA20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E9AA20:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E9AA48;
            }
            t3 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E9AA54;
            }
            x0 = t3;
            L_1E9AA48:
            return x0;
            L_1E9AA54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9AA58 Offset: 0x1E9AA58
        private string GetTransferText(int transferAmount)
        {
            local_c = transferAmount;
            if ((*(0x3B0A665) & 1) != 0) {
                x0 = this;
                x1 = transferAmount;
                x19 = transferAmount;
                goto L_1E9AAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("+{0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A665) = 1;
            L_1E9AAA0:
            if (transferAmount < 1) goto L_1E9AAE0;
            local_8 = transferAmount;
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("+{0}" /* string literal */, x0);
            x0 = t1;
            goto L_1E9AB00;
            L_1E9AAE0:
            if (transferAmount == 0) goto L_1E9AAF4;
            t2 = System.Int32.ToString((sp + 12));
            x0 = t2;
            goto L_1E9AB00;
            L_1E9AAF4:
            x0 = "-" /* string literal */;
            L_1E9AB00:
            return x0;
        }

        // RVA: 0x1E99AF0 Offset: 0x1E99AF0
        public void Refresh(CargoTransferData transferData)
        {
            if ((*(0x3B0A666) & 1) != 0) {
                x1 = transferData;
                x19 = this;
                x20 = transferData;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E99B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>.ClearActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A666) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E99B44:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.unit;
                goto L_1E99B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.unit;
            L_1E99B58:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E99C2C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = this.ShipNameText;
                x22 = this.unit;
                goto L_1E99B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = this.ShipNameText;
            x22 = this.unit;
            L_1E99B88:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x22, 0);
            if (x21 == 0) {
                x0 = t2;
                goto L_1E99C60;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, t2, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t4;
                goto L_1E99BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t4;
            L_1E99BD4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1E99C3C;
            Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.RefreshTransferDisplay(this, transferData);
            t6 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.get_CargoBayComponent(this);
            t7 = Pixelfactor.IP.UI.Screens.UIHelper.GetCargoItems(t6);
            if (this.ItemList == 0) {
                x0 = t7;
                goto L_1E99C60;
            }
            goto MEM64(MEM64(this.ItemList) + 0x1E8); // indirect jump / switch
            L_1E99C2C:
            return;
            L_1E99C3C:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1E99C60;
            }
            Pixelfactor.IP.UI.ScrollList<object>.ClearActiveItems(this.ItemList); // tail call
            return;
            L_1E99C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9A798 Offset: 0x1E9A798
        public void RefreshTransferDisplay(CargoTransferData transferData)
        {
            if ((*(0x3B0A667) & 1) != 0) {
                x1 = transferData;
                x19 = this;
                x20 = transferData;
                goto L_1E9A7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A667) = 1;
            L_1E9A7D8:
            t1 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.GetCargoUsage(this);
            if (transferData == 0) {
                f8 = t1;
                goto L_1E9A864;
            }
            if (MEM64(transferData + 0x18) == 0) {
                f8 = t1;
                goto L_1E9A864;
            }
            t2 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.GetTransferLoad(this, transferData);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = t1;
                f9 = t2;
                x21 = this.TransferText;
                goto L_1E9A81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = t1;
            f9 = t2;
            x21 = this.TransferText;
            L_1E9A81C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                f8 = (f8 + f9);
                goto L_1E9A888;
            }
            t4 = Pixelfactor.IP.UI.Screens.CargoTransfer.CargoTransferUnitController.GetTransferText(t3, (this.TransferMultiplier * MEM32(transferData + 0x10)));
            if (this.TransferText == 0) {
                x0 = t4;
                goto L_1E9A8A8;
            }
            f8 = (f8 + f9);
            x0 = this.TransferText;
            x1 = t4;
            x2 = MEM64(MEM64(this.TransferText) + 0x5F0);
            x9 = MEM64(MEM64(this.TransferText) + 0x5E8);
            goto L_1E9A884;
            L_1E9A864:
            if (this.TransferText == 0) {
                x0 = this.TransferText;
                goto L_1E9A8A8;
            }
            x0 = this.TransferText;
            x1 = "-" /* string literal */;
            x2 = MEM64(MEM64(this.TransferText) + 0x5F0);
            x9 = MEM64(MEM64(this.TransferText) + 0x5E8);
            L_1E9A884:
            t5 = INDIRECT_CALL(x9)(x0, x1, x2, x3, x4, x5, x6, x7);
            L_1E9A888:
            if (this.AdvancedCargoUsageSlider == 0) {
                x0 = this.AdvancedCargoUsageSlider;
                goto L_1E9A8A8;
            }
            MEM32(this.AdvancedCargoUsageSlider + 0x38) = f8;
            Pixelfactor.IP.UI.AdvancedCargoUsageSlider.Refresh(this.AdvancedCargoUsageSlider); // tail call
            return;
            L_1E9A8A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9AB0C Offset: 0x1E9AB0C
        public void .ctor()
        {
            this.TransferMultiplier = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
