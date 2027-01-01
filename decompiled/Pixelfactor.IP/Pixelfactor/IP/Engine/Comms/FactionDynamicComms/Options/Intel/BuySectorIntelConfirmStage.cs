// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel
// TypeDefIndex: 2241
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel
{
    public class BuySectorIntelConfirmStage : DynamicCommsStage
    {
        // ---- Fields ----
        public Sector Sector; // 0x20
        private List<Unit> discoverableUnits; // 0x28
        private int costOfDiscoverableUnits; // 0x30

        // ---- Methods ----

        // RVA: 0x213AB3C Offset: 0x213AB3C
        public override void Show(ICommsController commsController)
        {
            if ((*(0x3B0BE8F) & 1) != 0) {
                x1 = commsController;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
                goto L_213AB7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Clear()));
            *(0x3B0BE8F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_213AB7C:
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.GetDiscoverableUnits(this);
            this.discoverableUnits = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1);
            t2 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.GetCostOfDiscoverableUnits(x0, MEM64((this + 0x28)));
            MEM32((this + 0x28) + 0x8) = t2;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213ABB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213ABB8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_213AC08;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_213ABE8;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_213ABE8:
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.SetMessageText(this);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage.AddNevermindOption(this);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.AddConfirmOption(this); // tail call
            return;
            L_213AC08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213AD6C Offset: 0x213AD6C
        private int GetCostOfDiscoverableUnits(List<Unit> discoverableUnits)
        {
            if ((*(0x3B0BE90) & 1) != 0) {
                x1 = discoverableUnits;
                x19 = discoverableUnits;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213ADA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE90) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213ADA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_213ADB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_213ADB0:
            if (*(0x3B067FB) != 0) goto L_213ADD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213ADD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_213ADE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_213ADE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213AE10;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            return Pixelfactor.IP.Engine.Intel.IntelHelper.GetCostToDiscoverUnits(discoverableUnits, t1); // tail call
            L_213AE10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213AC0C Offset: 0x213AC0C
        private List<Unit> GetDiscoverableUnits()
        {
            if ((*(0x3B0BE91) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_213AC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.<GetDiscoverableUnits>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            *(0x3B0BE91) = 1;
            L_213AC6C:
            if (MEM64(this + 0x10) == 0) goto L_213AD68;
            if (MEM64(MEM64(this + 0x10) + 0x20) == 0) goto L_213AD68;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this + 0x10) + 0x20) + 0xA0);
                x21 = this.Sector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213AC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(MEM64(MEM64(this + 0x10) + 0x20) + 0xA0);
            x21 = this.Sector;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213AC9C:
            if (*(0x3B067FB) != 0) goto L_213ACBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213ACBC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_213ACD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_213ACD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213AD68;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t1;
                goto L_213AD68;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveredUnitsInSceneWhichOtherFactionHasnt(x20, x21, t1);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_213AD68;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.<GetDiscoverableUnits>b__5_0()));
            System.Linq.Enumerable.Where<object>(t2, x0);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_213AD68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213AE14 Offset: 0x213AE14
        private void SetMessageText()
        {
            if ((*(0x3B0BE92) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
                goto L_213AE48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            *(0x3B0BE92) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            L_213AE48:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213AE90;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.GetConfirmMessage(this);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(this + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0); // tail call
            return;
            L_213AE90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213B048 Offset: 0x213B048
        private string GetConfirmMessage()
        {
            if ((*(0x3B0BE93) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_213B074;
            }
            IL2CPP_RUNTIME_CLASS_INIT("You want intel on the {0} sector?" /* string literal */);
            *(0x3B0BE93) = 1;
            L_213B074:
            if (this.Sector == 0) goto L_213B09C;
            return System.String.Format("You want intel on the {0} sector?" /* string literal */, MEM64(this.Sector + 0xB0)); // tail call
            L_213B09C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213AE94 Offset: 0x213AE94
        private void AddConfirmOption()
        {
            if ((*(0x3B0BE94) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
                goto L_213AF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.ConfirmOption_Selected()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Ok" /* string literal */);
            *(0x3B0BE94) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            L_213AF14:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213B044;
            System.Object.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x19 = x0;
                x21 = this.costOfDiscoverableUnits;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
                x23 = &slot("Ok" /* string literal */);
                goto L_213AF58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x19 = x0;
            x21 = this.costOfDiscoverableUnits;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            x23 = &slot("Ok" /* string literal */);
            L_213AF58:
            t1 = Pixelfactor.IP.Engine.Comms.CommsHelper.FormatMessageWithCreditsCost(MEM64(x23), x21);
            MEM64(x19 + 0x28) = t1;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), t1);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_213B044;
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.ConfirmOption_Selected()));
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.add_Selected(x19, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
                goto L_213AFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
            L_213AFC0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213B044;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213B044;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ICommsStageOption>.Add());
                goto L_213B024;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_213B024:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_213B044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213B0A0 Offset: 0x213B0A0
        private void ConfirmOption_Selected(CommsStageEventOption option, ICommsController commsController)
        {
            if ((*(0x3B0BE95) & 1) != 0) {
                x1 = option;
                x19 = this;
                x2 = commsController;
                x20 = commsController;
                goto L_213B12C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            *(0x3B0BE95) = 1;
            L_213B12C:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.CanPlayerAffordToPurchaseIntel(this);
            if ((t1 & 1) == 0) goto L_213B314;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213B158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213B158:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_213B178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_213B178:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213B18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213B18C:
            if (MEM64(this + 0x10) == 0) goto L_213B408;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213B408;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(MEM64(MEM64(x0 + 0xB8) + 0x10), (-this.costOfDiscoverableUnits), 9, MEM64(MEM64(this + 0x10) + 0x20), 0, 0);
            if (MEM64(this + 0x10) == 0) goto L_213B408;
            if (MEM8(x24 + 0x7FB) != 0) {
                x22 = MEM64(MEM64(this + 0x10) + 0x20);
                x23 = this.costOfDiscoverableUnits;
                goto L_213B1EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x22 = MEM64(MEM64(this + 0x10) + 0x20);
            x23 = this.costOfDiscoverableUnits;
            L_213B1EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213B200;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213B200:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213B408;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t2;
                goto L_213B408;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(x22, x23, 9, t2, 0, 0, 0, 0);
            if (this.discoverableUnits == 0) {
                x0 = this.discoverableUnits;
                goto L_213B408;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.discoverableUnits);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t3;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.ScreenNavigator));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x28 = 1;
            L_213B294:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_213B358;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_213B2B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_213B2B8:
            if (MEM8(x24 + 0x7FB) != 0) goto L_213B2CC;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = x28;
            L_213B2CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213B2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213B2E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213B400;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_213B404;
            }
            if (MEM64(t5 + 0xA0) == 0) {
                x0 = MEM64(t5 + 0xA0);
                goto L_213B3FC;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t5 + 0xA0), x22, 1);
            x0 = t6;
            goto L_213B294;
            L_213B314:
            if (*(0x3B067FC) != 0) {
                x19 = 0x3b06000;
                goto L_213B334;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = 0x3b06000;
            L_213B334:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_213B408;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)));
            goto L_213B3DC;
            L_213B358:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_213B364:
            if (commsController == 0) goto L_213B408;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_213B398;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213B380:
            if (MEM64(x10 - 0x8) == x1) goto L_213B3A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213B380;
            }
            L_213B398:
            il2cpp_helper_0xB00148(commsController);
            goto L_213B3B8;
            L_213B3A8:
            x0 = ((x8 + (MEM32(x10) + 8)) + 0x138);
            L_213B3B8:
            t7 = INDIRECT_CALL(MEM64(x0))(commsController, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowBuySectorIntelConfirmScreen(MEM64(MEM64(MEM64(x23) + 0xB8)), MEM64(x19 + 0x28));
            L_213B3DC:
            return;
            L_213B3FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213B400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213B404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213B408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_213B428;
            L_213B428:
            if (x1 != 1) {
                x21 = x0;
                goto L_213B45C;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t8) == 0) goto L_213B364;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x21 = x0;
            L_213B45C:
            x22 = 0;
            goto L_213B468;
            L_213B468:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x22 != 0) goto L_213B480;
            _Unwind_Resume(x21);
            L_213B480:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x213B48C Offset: 0x213B48C
        private bool CanPlayerAffordToPurchaseIntel()
        {
            if ((*(0x3B0BE96) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213B4C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE96) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213B4C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_213B4D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_213B4D0:
            if (*(0x3B067FB) != 0) goto L_213B4F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213B4F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_213B504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_213B504:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213B538;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_213B538;
            }
            return (MEM32(t1 + 0x160) >= this.costOfDiscoverableUnits ? 1 : 0);
            L_213B538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213B53C Offset: 0x213B53C
        public void .ctor()
        {
            if ((*(0x3B0BE97) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_213B588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0BE97) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_213B588:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213B5E4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.discoverableUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) goto L_213B5D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_213B5D0:
            System.Object.ctor(this); // tail call
            return;
            L_213B5E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213B5E8 Offset: 0x213B5E8
        private bool <GetDiscoverableUnits>b__5_0(Unit intelUnit)
        {
            if ((*(0x3B0BE98) & 1) != 0) {
                x19 = intelUnit;
                x20 = this;
                goto L_213B61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE98) = 1;
            L_213B61C:
            t1 = Pixelfactor.IP.UI.Screens.BuySectorIntel.BuySectorIntelScreen.CanPlayerBuySectorIntelOnUnit(intelUnit);
            if ((t1 & 1) == 0) goto L_213B6C8;
            if (MEM64(this + 0x10) == 0) {
                x0 = t1;
                goto L_213B6DC;
            }
            if (MEM64(MEM64(this + 0x10) + 0x20) == 0) {
                x0 = t1;
                goto L_213B6DC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this + 0x10) + 0x20) + 0x1A0);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213B658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(MEM64(MEM64(this + 0x10) + 0x20) + 0x1A0);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213B658:
            if (*(0x3B067FB) != 0) goto L_213B678;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213B678:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213B68C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213B68C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213B6DC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t2;
                goto L_213B6DC;
            }
            goto MEM64(MEM64(x20) + 0x1B8); // indirect jump / switch
            L_213B6C8:
            return 0;
            L_213B6DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
