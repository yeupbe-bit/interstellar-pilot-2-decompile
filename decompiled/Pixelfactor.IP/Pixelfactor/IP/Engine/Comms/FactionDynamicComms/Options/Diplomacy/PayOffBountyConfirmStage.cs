// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
// TypeDefIndex: 2246
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
{
    public class PayOffBountyConfirmStage : DynamicCommsStage
    {
        // ---- Fields ----
        private int bountyPlacedOnPlayerFaction; // 0x20

        // ---- Methods ----

        // RVA: 0x213C5A0 Offset: 0x213C5A0
        public override void Show(ICommsController commsController)
        {
            if ((*(0x3B0BEA1) & 1) != 0) {
                x1 = commsController;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213C5EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Clear()));
            *(0x3B0BEA1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213C5EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_213C5FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_213C5FC:
            if (*(0x3B067FB) != 0) goto L_213C61C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213C61C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_213C630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_213C630:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213C6C8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64(this + 0x10) == 0) {
                x0 = t1;
                goto L_213C6C8;
            }
            t2 = Pixelfactor.IP.Engine.BountyHelper.GetTotalBountyPlacedOnFactionByFaction(t1, MEM64(MEM64(this + 0x10) + 0x20));
            this.bountyPlacedOnPlayerFaction = t2;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
                goto L_213C678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
            L_213C678:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_213C6C8;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_213C6A8;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_213C6A8:
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage.SetMessageText(this);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage.AddNevermindOption(this);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage.AddConfirmOption(this); // tail call
            return;
            L_213C6C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213C6CC Offset: 0x213C6CC
        private void SetMessageText()
        {
            if ((*(0x3B0BEA2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
                goto L_213C700;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            *(0x3B0BEA2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            L_213C700:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213C748;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage.GetConfirmMessage(this);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(this + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0); // tail call
            return;
            L_213C748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213C900 Offset: 0x213C900
        private string GetConfirmMessage()
        {
            if ((*(0x3B0BEA3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_213C92C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("You want to pay {0} to remove your bounty?" /* string literal */);
            *(0x3B0BEA3) = 1;
            L_213C92C:
            if (MEM64(this + 0x10) == 0) goto L_213C960;
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage.GetUsOrMeText(x0, MEM64(MEM64(this + 0x10) + 0x20));
            return System.String.Format("You want to pay {0} to remove your bounty?" /* string literal */, t1); // tail call
            L_213C960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213C964 Offset: 0x213C964
        private string GetUsOrMeText(Faction ownerFaction)
        {
            if ((*(0x3B0BEA4) & 1) != 0) {
                x0 = this;
                x1 = ownerFaction;
                x19 = ownerFaction;
                goto L_213C99C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("me" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("us" /* string literal */);
            *(0x3B0BEA4) = 1;
            L_213C99C:
            if (ownerFaction == 0) goto L_213C9D8;
            if (MEM64(ownerFaction + 0x110) == 0) {
                x0 = MEM64(ownerFaction + 0x110);
                goto L_213C9D8;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(ownerFaction + 0x110));
            return MEM64(((t1 & 1) != 0 ? &slot("me" /* string literal */) : &slot("us" /* string literal */)));
            L_213C9D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213C74C Offset: 0x213C74C
        private void AddConfirmOption()
        {
            if ((*(0x3B0BEA5) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
                goto L_213C7CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage.ConfirmOption_Selected()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Ok" /* string literal */);
            *(0x3B0BEA5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            L_213C7CC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213C8FC;
            System.Object.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x19 = x0;
                x21 = this.bountyPlacedOnPlayerFaction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
                x23 = &slot("Ok" /* string literal */);
                goto L_213C810;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x19 = x0;
            x21 = this.bountyPlacedOnPlayerFaction;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            x23 = &slot("Ok" /* string literal */);
            L_213C810:
            t1 = Pixelfactor.IP.Engine.Comms.CommsHelper.FormatMessageWithCreditsCost(MEM64(x23), x21);
            MEM64(x19 + 0x28) = t1;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), t1);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_213C8FC;
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage.ConfirmOption_Selected()));
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.add_Selected(x19, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
                goto L_213C878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
            L_213C878:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213C8FC;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213C8FC;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ICommsStageOption>.Add());
                goto L_213C8DC;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_213C8DC:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_213C8FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213C9DC Offset: 0x213C9DC
        private void ConfirmOption_Selected(CommsStageEventOption option, ICommsController commsController)
        {
            if ((*(0x3B0BEA6) & 1) != 0) {
                x1 = option;
                x19 = commsController;
                x2 = commsController;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213CA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            *(0x3B0BEA6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213CA38:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_213CA48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_213CA48:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_213CA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_213CA68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213CA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213CA7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213CD6C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64(this + 0x10) == 0) {
                x0 = t1;
                goto L_213CD6C;
            }
            t2 = Pixelfactor.IP.Engine.BountyHelper.GetTotalBountyPlacedOnFactionByFaction(t1, MEM64(MEM64(this + 0x10) + 0x20));
            this.bountyPlacedOnPlayerFaction = t2;
            if (t2 < 1) {
                x0 = t2;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_213CB4C;
            }
            t3 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyConfirmStage.CanPlayerAffordPayOffBounty(this);
            if ((t3 & 1) == 0) goto L_213CB84;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_213CAD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            L_213CAD4:
            if (MEM8(x25 + 0x7FB) != 0) goto L_213CAF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_213CAF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213CB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213CB04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_213CD6C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) == 0) goto L_213CD6C;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) + 0x18) = 1;
            if (MEM8(x25 + 0x7FB) != 0) goto L_213CB38;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x7FB) = 1;
            x0 = MEM64(x21);
            L_213CB38:
            if (MEM32(x0 + 0xE0) == 0) goto L_213CBD8;
            x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_213CC04;
            L_213CB4C:
            if (commsController == 0) goto L_213CD6C;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_213CD2C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213CB68:
            if (MEM64(x10 - 0x8) == x1) goto L_213CD3C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213CB68;
            }
            goto L_213CD2C;
            L_213CB84:
            if (*(0x3B067FC) != 0) goto L_213CBA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_213CBA4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_213CD6C;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8))); // tail call
            return;
            L_213CBD8:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x25 + 0x7FB) != 0) {
                x0 = MEM64(x21);
                x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
                goto L_213CC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x7FB) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            L_213CC04:
            if (MEM32(x0 + 0xE0) != 0) goto L_213CC14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_213CC14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213CD6C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64(this + 0x10) == 0) {
                x0 = t4;
                goto L_213CD6C;
            }
            if (MEM16(MEM64(MEM64(this + 0x10)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x23 = t4;
                x24 = MEM64(this + 0x10);
                goto L_213CC6C;
            }
            x0 = t4;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(MEM64(this + 0x10)) + 0xB0) + 8);
            x23 = t4;
            x24 = MEM64(this + 0x10);
            x8 = MEM64(MEM64(this + 0x10));
            x9 = MEM16(MEM64(MEM64(this + 0x10)) + 0x12A);
            L_213CC54:
            if (MEM64(x10 - 0x8) == x1) goto L_213CC7C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213CC54;
            }
            L_213CC6C:
            il2cpp_helper_0xB00148(x24);
            goto L_213CC8C;
            L_213CC7C:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_213CC8C:
            t5 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.BountyHelper.PayOffBountyPlacedByFactionOnFaction(x22, x23, t5);
            if (MEM8(x25 + 0x7FB) != 0) goto L_213CCC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_213CCC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213CCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213CCDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213CD6C;
            }
            Pixelfactor.IP.Engine.EngineASX.RaiseExchangedCreditsMessage(MEM64(MEM64(x0 + 0xB8) + 0x10), (-this.bountyPlacedOnPlayerFaction));
            if (x19 == 0) goto L_213CD6C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_213CD2C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_213CD14:
            if (MEM64(x10 - 0x8) == x1) goto L_213CD3C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213CD14;
            }
            L_213CD2C:
            il2cpp_helper_0xB00148(x19);
            goto L_213CD4C;
            L_213CD3C:
            x0 = ((x8 + (MEM32(x10) + 8)) + 0x138);
            L_213CD4C:
            goto MEM64(x0); // indirect jump / switch
            L_213CD6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213CD70 Offset: 0x213CD70
        private bool CanPlayerAffordPayOffBounty()
        {
            if ((*(0x3B0BEA7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213CDA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BEA7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213CDA4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_213CDB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_213CDB4:
            if (*(0x3B067FB) != 0) goto L_213CDD4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213CDD4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_213CDE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_213CDE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213CE1C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_213CE1C;
            }
            return (MEM32(t1 + 0x160) >= this.bountyPlacedOnPlayerFaction ? 1 : 0);
            L_213CE1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213CE20 Offset: 0x213CE20
        public void .ctor()
        {
            if ((*(0x3B0BEA8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
                goto L_213CE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            *(0x3B0BEA8) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_213CE54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_213CE64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_213CE64:
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
