// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Stages
// TypeDefIndex: 2235
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Stages
{
    public class DynamicCommsInitialStage : DynamicCommsStage
    {
        // ---- Methods ----

        // RVA: 0x21385B8 Offset: 0x21385B8
        public override void Show(ICommsController commsController)
        {
            if ((*(0x3B0BE7C) & 1) != 0) {
                x1 = commsController;
                x19 = commsController;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
                goto L_2138600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Clear()));
            *(0x3B0BE7C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_2138600:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2138614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2138614:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_21386B0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_2138644;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_2138644:
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Stages.DynamicCommsInitialStage.AddDismissOption();
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.MercenaryOptionsController.PopulateOptions(MEM64(this + 0x10), MEM64(MEM64(MEM64(x21) + 0xB8)));
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.DiplomacyOptionsController.PopulateOptions(MEM64(this + 0x10), MEM64(MEM64(MEM64(x21) + 0xB8)));
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoOptionsController.PopulateOptions(MEM64(this + 0x10), MEM64(MEM64(MEM64(x21) + 0xB8)));
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.IntelOptionsController.PopulateOptions(MEM64(this + 0x10), MEM64(MEM64(MEM64(x21) + 0xB8)));
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Stages.DynamicCommsInitialStage.PopulateIntroText(this, commsController); // tail call
            return;
            L_21386B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21386B4 Offset: 0x21386B4
        public static void AddDismissOption()
        {
            if ((*(0x3B0BE7D) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.DismissStageOption));
                goto L_2138708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.DismissStageOption));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("Nevermind" /* string literal */);
            *(0x3B0BE7D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.DismissStageOption));
            L_2138708:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21387D0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x20) = "Nevermind" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Nevermind" /* string literal */);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
                x19 = x0;
                goto L_2138754;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
            x19 = x0;
            L_2138754:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21387D0;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21387D0;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ICommsStageOption>.Add());
                goto L_21387B4;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_21387B4:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_21387D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21394F4 Offset: 0x21394F4
        private void PopulateIntroText(ICommsController commsController)
        {
            if ((*(0x3B0BE7E) & 1) != 0) {
                x1 = commsController;
                x19 = this;
                x20 = commsController;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
                goto L_2139530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            *(0x3B0BE7E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            L_2139530:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_213957C;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Stages.DynamicCommsInitialStage.GetIntroMessage(commsController);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(this + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0); // tail call
            return;
            L_213957C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2139588 Offset: 0x2139588
        private static string GetIntroMessage(ICommsController commsController)
        {
            if ((*(0x3B0BE7F) & 1) != 0) {
                x19 = commsController;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21395BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE7F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21395BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21395CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21395CC:
            if (*(0x3B067FB) != 0) goto L_21395EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21395EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2139600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2139600:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2139624;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1F0) == 0) goto L_2139624;
            return Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsWelcomeMessageCalculator.GetMessage(x0, commsController); // tail call
            L_2139624:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2137488 Offset: 0x2137488
        public void .ctor()
        {
            if ((*(0x3B0BE80) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
                goto L_21374BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            *(0x3B0BE80) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_21374BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21374CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21374CC:
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
