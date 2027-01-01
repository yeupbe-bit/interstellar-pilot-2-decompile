// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo
// TypeDefIndex: 2254
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo
{
    public class ConfirmCargoTradeStage : DynamicCommsStage
    {
        // ---- Fields ----
        public TradeType AITradeType; // 0x20
        public CommsTradeCargoItem Item; // 0x28

        // ---- Methods ----

        // RVA: 0x213F414 Offset: 0x213F414
        public override void Show(ICommsController commsController)
        {
            if ((*(0x3B0BEC0) & 1) != 0) {
                x1 = commsController;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
                goto L_213F454;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Clear()));
            *(0x3B0BEC0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_213F454:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_213F468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_213F468:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_213F4B8;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_213F498;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_213F498:
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.SetMessageText(this);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage.AddNevermindOption(this);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.AddConfirmOption(this); // tail call
            return;
            L_213F4B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213F4BC Offset: 0x213F4BC
        private void SetMessageText()
        {
            if ((*(0x3B0BEC1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
                goto L_213F4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            *(0x3B0BEC1) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            L_213F4F0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213F538;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.GetConfirmMessage(this);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(this + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0); // tail call
            return;
            L_213F538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213F53C Offset: 0x213F53C
        private void AddConfirmOption()
        {
            if ((*(0x3B0BEC2) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
                goto L_213F5A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.ConfirmOption_Selected()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            *(0x3B0BEC2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            L_213F5A4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213F6AC;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.GetConfirmCargoTradeMessage(this);
            MEM64(x0 + 0x28) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            if (x0 == 0) goto L_213F6AC;
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.ConfirmOption_Selected()));
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.add_Selected(x0, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
                x19 = x0;
                goto L_213F628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
            x19 = x0;
            L_213F628:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213F6AC;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213F6AC;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ICommsStageOption>.Add());
                goto L_213F68C;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_213F68C:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_213F6AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213F718 Offset: 0x213F718
        private string GetConfirmCargoTradeMessage()
        {
            if ((*(0x3B0BEC3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_213F750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Ok" /* string literal */);
            *(0x3B0BEC3) = 1;
            L_213F750:
            if (this.AITradeType == 1) {
                x20 = &slot("Ok" /* string literal */);
                goto L_213F774;
            }
            return "Ok" /* string literal */;
            L_213F774:
            if (this.Item == 0) goto L_213F7B0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x19 = (MEM32(this.Item + 0x1C) * MEM32(this.Item + 0x18));
                goto L_213F79C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x19 = (MEM32(this.Item + 0x1C) * MEM32(this.Item + 0x18));
            L_213F79C:
            return Pixelfactor.IP.Engine.Comms.CommsHelper.FormatMessageWithCreditsCost(MEM64(x20), x19); // tail call
            L_213F7B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213F7B4 Offset: 0x213F7B4
        private int CostOfTrade()
        {
            if (this.Item == 0) {
                x0 = this;
                goto L_213F7D0;
            }
            return (MEM32(this.Item + 0x1C) * MEM32(this.Item + 0x18));
            L_213F7D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213F6B0 Offset: 0x213F6B0
        private string GetConfirmMessage()
        {
            if ((*(0x3B0BEC4) & 1) != 0) {
                x19 = this;
                x21 = &slot("{0} {1}" /* string literal */);
                goto L_213F6E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("{0} {1}" /* string literal */);
            *(0x3B0BEC4) = 1;
            x21 = &slot("{0} {1}" /* string literal */);
            L_213F6E4:
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.GetBuySellMessage(this);
            t2 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.GetQuantityAndPriceMessage(this);
            return System.String.Format(MEM64(x21), t1, t2); // tail call
        }

        // RVA: 0x213F840 Offset: 0x213F840
        private string GetQuantityAndPriceMessage()
        {
            if ((*(0x3B0BEC5) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(object[]));
                goto L_213F88C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}x {1} for {2} credits each (Total {3})" /* string literal */);
            *(0x3B0BEC5) = 1;
            x21 = &slot(typeof(object[]));
            L_213F88C:
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            if (this.Item == 0) goto L_213FA10;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = x0;
                x21 = MEM32(this.Item + 0x1C);
                goto L_213F8C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = x0;
            x21 = MEM32(this.Item + 0x1C);
            L_213F8C0:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoAmount(x21);
            if (x19 == 0) {
                x0 = t1;
                goto L_213FA10;
            }
            if (t1 == 0) {
                x0 = t1;
                x21 = t1;
                goto L_213F8EC;
            }
            il2cpp_helper_0xB0EA84(t1);
            if (x0 == 0) goto L_213FA18;
            x21 = t1;
            L_213F8EC:
            if (MEM32(x19 + 0x18) == 0) goto L_213FA14;
            MEM64(x19 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x21);
            if (this.Item == 0) goto L_213FA10;
            if (MEM64(this.Item + 0x10) == 0) goto L_213FA10;
            if (MEM64(MEM64(this.Item + 0x10) + 0x30) == 0) {
                x21 = MEM64(MEM64(this.Item + 0x10) + 0x30);
                goto L_213F930;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(this.Item + 0x10) + 0x30));
            if (x0 == 0) goto L_213FA18;
            x21 = MEM64(MEM64(this.Item + 0x10) + 0x30);
            L_213F930:
            if (MEM32(x19 + 0x18) <= 1) goto L_213FA14;
            MEM64(x19 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x21);
            if (this.Item == 0) goto L_213FA10;
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(MEM32(this.Item + 0x18), 0);
            if (t2 == 0) {
                x0 = t2;
                x21 = t2;
                goto L_213F980;
            }
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_213FA18;
            x21 = t2;
            L_213F980:
            if (MEM32(x19 + 0x18) <= 2) goto L_213FA14;
            MEM64(x19 + 0x30) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x21);
            if (this.Item == 0) goto L_213FA10;
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits((MEM32(this.Item + 0x1C) * MEM32(this.Item + 0x18)), 0);
            if (t3 == 0) {
                x0 = t3;
                x20 = t3;
                goto L_213F9D4;
            }
            il2cpp_helper_0xB0EA84(t3);
            if (x0 == 0) goto L_213FA18;
            x20 = t3;
            L_213F9D4:
            if (MEM32(x19 + 0x18) <= 3) goto L_213FA14;
            MEM64(x19 + 0x38) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x38), x20);
            return System.String.Format("{0}x {1} for {2} credits each (Total {3})" /* string literal */, x19); // tail call
            L_213FA10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213FA14:
            il2cpp_helper_0xB0EBC8(x0);
            L_213FA18:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x213F7D4 Offset: 0x213F7D4
        private string GetBuySellMessage()
        {
            if ((*(0x3B0BEC6) & 1) != 0) {
                x19 = this;
                x20 = &slot("I'll buy from you" /* string literal */);
                x21 = &slot("I'll sell to you" /* string literal */);
                goto L_213F820;
            }
            IL2CPP_RUNTIME_CLASS_INIT("I'll sell to you" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("I'll buy from you" /* string literal */);
            *(0x3B0BEC6) = 1;
            x20 = &slot("I'll buy from you" /* string literal */);
            x21 = &slot("I'll sell to you" /* string literal */);
            L_213F820:
            return MEM64((this.AITradeType == 1 ? x20 : x21));
        }

        // RVA: 0x213FA24 Offset: 0x213FA24
        private void ConfirmOption_Selected(CommsStageEventOption option, ICommsController commsController)
        {
            if ((*(0x3B0BEC7) & 1) != 0) {
                x1 = option;
                x19 = commsController;
                x2 = commsController;
                x20 = this;
                goto L_213FA54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            *(0x3B0BEC7) = 1;
            L_213FA54:
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.ConfirmCargoTradeStage.DoTransfer(this);
            if (commsController == 0) goto L_213FACC;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                goto L_213FA98;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213FA80:
            if (MEM64(x10 - 0x8) == x1) goto L_213FAA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213FA80;
            }
            L_213FA98:
            il2cpp_helper_0xB00148(commsController);
            goto L_213FAB8;
            L_213FAA8:
            x0 = ((x8 + (MEM32(x10) + 8)) + 0x138);
            L_213FAB8:
            goto MEM64(x0); // indirect jump / switch
            L_213FACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213FAD0 Offset: 0x213FAD0
        private void DoTransfer()
        {
            if ((*(0x3B0BEC8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_213FB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BEC8) = 1;
            L_213FB04:
            if (this.Item == 0) goto L_213FCD8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = (this.AITradeType != 1 ? -MEM32(this.Item + 0x1C) : MEM32(this.Item + 0x1C));
                x21 = MEM32(this.Item + 0x18);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213FB34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = (this.AITradeType != 1 ? -MEM32(this.Item + 0x1C) : MEM32(this.Item + 0x1C));
            x21 = MEM32(this.Item + 0x18);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213FB34:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_213FB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_213FB54:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_213FB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_213FB68:
            if (this.Item == 0) goto L_213FCD8;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213FCD8;
            }
            Pixelfactor.IP.Engine.EngineASX.TransferToPlayerCargoWithMsg(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(this.Item + 0x10), x20, 0);
            if (MEM8(x23 + 0x7FB) != 0) goto L_213FBAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_213FBAC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_213FBC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_213FBC0:
            if (MEM64(this + 0x10) == 0) goto L_213FCD8;
            if (this.Item == 0) goto L_213FCD8;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213FCD8;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(MEM64(MEM64(x0 + 0xB8) + 0x10), -(x20 * x21), 4, MEM64(MEM64(this + 0x10) + 0x20), 0, MEM64(this.Item + 0x10));
            if (MEM64(this + 0x10) == 0) goto L_213FCD8;
            if (MEM64(MEM64(this + 0x10) + 0x28) == 0) goto L_213FCD8;
            if (MEM64(MEM64(MEM64(this + 0x10) + 0x28) + 0x68) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x10) + 0x28) + 0x68);
                goto L_213FCD8;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(MEM64(MEM64(this + 0x10) + 0x28) + 0x68));
            if (this.Item == 0) {
                x0 = t1;
                goto L_213FCD8;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_213FCD8;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t1, MEM64(this.Item + 0x10), (-x20), 0);
            if (MEM64(this + 0x10) == 0) {
                x0 = t2;
                goto L_213FCD8;
            }
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = MEM64(MEM64(this + 0x10) + 0x20);
                x21 = -(x20 * x21);
                goto L_213FC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = MEM64(MEM64(this + 0x10) + 0x20);
            x21 = -(x20 * x21);
            L_213FC64:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_213FC78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_213FC78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213FCD8;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.Item == 0) {
                x0 = t3;
                goto L_213FCD8;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_213FCD8;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(x20, (-x21), 4, t3, 0, MEM64(this.Item + 0x10), 0, 0);
            return;
            L_213FCD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213F228 Offset: 0x213F228
        public void .ctor()
        {
            if ((*(0x3B0BEC9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
                goto L_213F25C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            *(0x3B0BEC9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_213F25C:
            this.AITradeType = 1;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_213F274;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_213F274:
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
