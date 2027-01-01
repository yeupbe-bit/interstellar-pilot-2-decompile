// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
// TypeDefIndex: 2248
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
{
    public class TruceConfirmStage : DynamicCommsStage
    {
        // ---- Fields ----
        private int truceCost; // 0x20
        private bool truceResult; // 0x24

        // ---- Methods ----

        // RVA: 0x213CFFC Offset: 0x213CFFC
        public override void Show(ICommsController commsController)
        {
            if ((*(0x3B0BEAA) & 1) != 0) {
                x0 = this;
                x1 = commsController;
                x19 = this;
                goto L_213D044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Clear()));
            *(0x3B0BEAA) = 1;
            L_213D044:
            if (MEM64(this + 0x10) == 0) goto L_213D160;
            if (MEM64(MEM64(this + 0x10) + 0x20) == 0) goto L_213D160;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this + 0x10) + 0x20) + 0x1A0);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213D070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(MEM64(MEM64(this + 0x10) + 0x20) + 0x1A0);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213D070:
            if (*(0x3B067FB) != 0) goto L_213D090;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213D090:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213D0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213D0A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213D160;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t1;
                goto L_213D160;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.RequestTruce(x20, t1, (this + 0x20));
            this.truceResult = (t2 & 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
                goto L_213D0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
            L_213D0F4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_213D160;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_213D124;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_213D124:
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.SetMessageText(this);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage.AddNevermindOption(this);
            if (this.truceResult == 0) goto L_213D150;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.AddConfirmOption(this); // tail call
            return;
            L_213D150:
            return;
            L_213D160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213D164 Offset: 0x213D164
        private void SetMessageText()
        {
            if ((*(0x3B0BEAB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
                goto L_213D198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            *(0x3B0BEAB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            L_213D198:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213D1E0;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.GetConfirmMessage(this);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(this + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0); // tail call
            return;
            L_213D1E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213D398 Offset: 0x213D398
        private string GetConfirmMessage()
        {
            if (this.truceResult == 0) goto L_213D3A4;
            return Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.GetAvailableTruceMessage(this); // tail call
            L_213D3A4:
            return Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.GetNoTruceMessage(this); // tail call
        }

        // RVA: 0x213D4C8 Offset: 0x213D4C8
        private string GetNoTruceMessage()
        {
            if ((*(0x3B0BEAC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_213D500;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT("{0} not willing to discuss peace at this time" /* string literal */);
            *(0x3B0BEAC) = 1;
            L_213D500:
            if (MEM64(this + 0x10) == 0) goto L_213D598;
            if (MEM16(MEM64(MEM64(this + 0x10)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x19 = MEM64(this + 0x10);
                x20 = &slot("{0} not willing to discuss peace at this time" /* string literal */);
                goto L_213D548;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(MEM64(this + 0x10)) + 0xB0) + 8);
            x19 = MEM64(this + 0x10);
            x20 = &slot("{0} not willing to discuss peace at this time" /* string literal */);
            x8 = MEM64(MEM64(this + 0x10));
            x9 = MEM16(MEM64(MEM64(this + 0x10)) + 0x12A);
            L_213D530:
            if (MEM64(x10 - 0x8) == x1) goto L_213D558;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213D530;
            }
            L_213D548:
            il2cpp_helper_0xB00148(x19);
            goto L_213D568;
            L_213D558:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_213D568:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.GetFactionDescription(t1, t1);
            return System.String.Format(MEM64(x20), t2); // tail call
            L_213D598:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213D3A8 Offset: 0x213D3A8
        private string GetAvailableTruceMessage()
        {
            if ((*(0x3B0BEAD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_213D3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0} willing to forgive your past actions and cease hostilities for the sum of {1} credits." /* string literal */);
            *(0x3B0BEAD) = 1;
            L_213D3F0:
            if (MEM64(this + 0x10) == 0) goto L_213D4C4;
            if (MEM16(MEM64(MEM64(this + 0x10)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = MEM64(this + 0x10);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_213D438;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(MEM64(this + 0x10)) + 0xB0) + 8);
            x20 = MEM64(this + 0x10);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x8 = MEM64(MEM64(this + 0x10));
            x9 = MEM16(MEM64(MEM64(this + 0x10)) + 0x12A);
            L_213D420:
            if (MEM64(x10 - 0x8) == x1) goto L_213D448;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213D420;
            }
            L_213D438:
            il2cpp_helper_0xB00148(x20);
            goto L_213D458;
            L_213D448:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_213D458:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.GetFactionDescription(t1, t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                x20 = this.truceCost;
                x22 = &slot("{0} willing to forgive your past actions and cease hostilities for the sum of {1} credits." /* string literal */);
                goto L_213D490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            x20 = this.truceCost;
            x22 = &slot("{0} willing to forgive your past actions and cease hostilities for the sum of {1} credits." /* string literal */);
            L_213D490:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 0);
            return System.String.Format(MEM64(x22), x19, t3); // tail call
            L_213D4C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213D59C Offset: 0x213D59C
        private string GetFactionDescription(Faction faction)
        {
            if ((*(0x3B0BEAE) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                goto L_213D5E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("We are" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("I am" /* string literal */);
            *(0x3B0BEAE) = 1;
            L_213D5E0:
            if (faction == 0) goto L_213D670;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x110);
                goto L_213D600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x110);
            L_213D600:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_213D640;
            if (MEM64(faction + 0x110) == 0) {
                x0 = MEM64(faction + 0x110);
                goto L_213D670;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(faction + 0x110));
            if ((t2 & 1) == 0) goto L_213D640;
            return "I am" /* string literal */;
            L_213D640:
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(faction);
            return System.String.Format("We are" /* string literal */, t3); // tail call
            L_213D670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213D1E4 Offset: 0x213D1E4
        private void AddConfirmOption()
        {
            if ((*(0x3B0BEAF) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
                goto L_213D264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.ConfirmOption_Selected()));
            IL2CPP_RUNTIME_CLASS_INIT("Ok" /* string literal */);
            *(0x3B0BEAF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            L_213D264:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213D394;
            System.Object.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x19 = x0;
                x21 = this.truceCost;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
                x23 = &slot("Ok" /* string literal */);
                goto L_213D2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x19 = x0;
            x21 = this.truceCost;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            x23 = &slot("Ok" /* string literal */);
            L_213D2A8:
            t1 = Pixelfactor.IP.Engine.Comms.CommsHelper.FormatMessageWithCreditsCost(MEM64(x23), x21);
            MEM64(x19 + 0x28) = t1;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), t1);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_213D394;
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.ConfirmOption_Selected()));
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.add_Selected(x19, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
                goto L_213D310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
            L_213D310:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213D394;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213D394;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ICommsStageOption>.Add());
                goto L_213D374;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_213D374:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_213D394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213D674 Offset: 0x213D674
        private void ConfirmOption_Selected(CommsStageEventOption option, ICommsController commsController)
        {
            if ((*(0x3B0BEB0) & 1) != 0) {
                x1 = option;
                x19 = commsController;
                x2 = commsController;
                x20 = this;
                goto L_213D6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            *(0x3B0BEB0) = 1;
            L_213D6A4:
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.CanPlayerAffordTruceCost(this);
            if ((t1 & 1) == 0) goto L_213D704;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceConfirmStage.MakeTruce(this);
            if (commsController == 0) goto L_213D770;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                goto L_213D6F4;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213D6DC:
            if (MEM64(x10 - 0x8) == x1) goto L_213D74C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213D6DC;
            }
            L_213D6F4:
            il2cpp_helper_0xB00148(commsController);
            goto L_213D75C;
            L_213D704:
            if (*(0x3B067FC) != 0) goto L_213D724;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_213D724:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_213D770;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8))); // tail call
            return;
            L_213D74C:
            x0 = ((x8 + (MEM32(x10) + 8)) + 0x138);
            L_213D75C:
            goto MEM64(x0); // indirect jump / switch
            L_213D770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213D774 Offset: 0x213D774
        private bool CanPlayerAffordTruceCost()
        {
            if ((*(0x3B0BEB1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213D7A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BEB1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213D7A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_213D7B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_213D7B8:
            if (*(0x3B067FB) != 0) goto L_213D7D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213D7D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_213D7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_213D7EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213D820;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_213D820;
            }
            return (MEM32(t1 + 0x160) >= this.truceCost ? 1 : 0);
            L_213D820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213D824 Offset: 0x213D824
        private void MakeTruce()
        {
            if ((*(0x3B0BEB2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213D868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            *(0x3B0BEB2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213D868:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_213D878;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_213D878:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_213D898;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_213D898:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213D8AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213D8AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213D99C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t1;
                goto L_213D8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t1;
            L_213D8E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213D8F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213D8F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_213D99C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_213D99C;
            if (MEM64(this + 0x10) == 0) goto L_213D99C;
            if (MEM16(MEM64(MEM64(this + 0x10)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x21 = MEM64(this + 0x10);
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_213D94C;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(MEM64(this + 0x10)) + 0xB0) + 8);
            x21 = MEM64(this + 0x10);
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
            x8 = MEM64(MEM64(this + 0x10));
            x9 = MEM16(MEM64(MEM64(this + 0x10)) + 0x12A);
            L_213D934:
            if (MEM64(x10 - 0x8) == x1) goto L_213D95C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213D934;
            }
            L_213D94C:
            il2cpp_helper_0xB00148(x21);
            goto L_213D96C;
            L_213D95C:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_213D96C:
            t2 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.TruceHelper.PlayerMakeTruceWithCreditsExchange(x20, x22, t2, this.truceCost); // tail call
            return;
            L_213D99C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213D9A0 Offset: 0x213D9A0
        public void .ctor()
        {
            if ((*(0x3B0BEB3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
                goto L_213D9D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            *(0x3B0BEB3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_213D9D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_213D9E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_213D9E4:
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
