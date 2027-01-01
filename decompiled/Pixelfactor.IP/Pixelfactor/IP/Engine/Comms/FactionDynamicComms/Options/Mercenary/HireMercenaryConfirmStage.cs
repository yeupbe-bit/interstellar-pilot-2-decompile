// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary
// TypeDefIndex: 2238
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary
{
    public class HireMercenaryConfirmStage : DynamicCommsStage
    {
        // ---- Fields ----
        private Dictionary<ICommsStageOption, MercenaryHireDurationSetting> optionRateSettings; // 0x20

        // ---- Methods ----

        // RVA: 0x2139C3C Offset: 0x2139C3C
        public override void Show(ICommsController commsController)
        {
            if ((*(0x3B0BE83) & 1) != 0) {
                x1 = commsController;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
                goto L_2139C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Clear()));
            *(0x3B0BE83) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_2139C7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2139C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2139C90:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2139CE0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_2139CC0;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_2139CC0:
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.SetMessageText(this);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage.AddNevermindOption(this);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.AddRateOptions(this); // tail call
            return;
            L_2139CE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2139CE4 Offset: 0x2139CE4
        private void SetMessageText()
        {
            if ((*(0x3B0BE84) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
                goto L_2139D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            *(0x3B0BE84) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessage));
            L_2139D18:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2139D60;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.GetHireMessage(this);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM64(this + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0); // tail call
            return;
            L_2139D60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213A114 Offset: 0x213A114
        private string GetHireMessage()
        {
            if ((*(0x3B0BE85) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_213A154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("You need protection? I'll follow your current ship around and take out your enemies for as long as you need me. My rate is {0} credits per hour payable in advance. So, what do you say?" /* string literal */);
            *(0x3B0BE85) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_213A154:
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.GetHourlyRate(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot("You need protection? I'll follow your current ship around and take out your enemies for as long as you need me. My rate is {0} credits per hour payable in advance. So, what do you say?" /* string literal */);
                goto L_213A17C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            x20 = &slot("You need protection? I'll follow your current ship around and take out your enemies for as long as you need me. My rate is {0} credits per hour payable in advance. So, what do you say?" /* string literal */);
            L_213A17C:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x19, 0);
            return System.String.Format(MEM64(x20), t2); // tail call
        }

        // RVA: 0x213A1A8 Offset: 0x213A1A8
        public int GetHourlyRate()
        {
            if ((*(0x3B0BE86) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_213A1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE86) = 1;
            L_213A1F0:
            if (MEM64(this + 0x10) == 0) goto L_213A344;
            t1 = Pixelfactor.IP.Engine.PersonExtensions.GetFleet(MEM64(MEM64(this + 0x10) + 0x28));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_213A224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_213A224:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_213A330;
            if (x19 == 0) {
                x0 = t2;
                goto L_213A344;
            }
            if (MEM64(x19 + 0x148) == 0) {
                x0 = t2;
                goto L_213A344;
            }
            if (MEM64(MEM64(x19 + 0x148) + 0x1A0) == 0) goto L_213A26C;
            if (MEM8(MEM64(MEM64(MEM64(x19 + 0x148) + 0x1A0)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0x12C)) {
                x10 = MEM64(MEM64(MEM64(x19 + 0x148) + 0x1A0));
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0x12C);
                x8 = MEM64(MEM64(x19 + 0x148) + 0x1A0);
                x9 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary);
                goto L_213A274;
            }
            L_213A26C:
            x20 = 0;
            goto L_213A288;
            L_213A274:
            x20 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_213A288:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_213A298;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_213A298:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_213A330;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213A2C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213A2C4:
            if (*(0x3B067FB) != 0) goto L_213A2E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213A2E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213A2F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213A2F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213A344;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t4;
                goto L_213A344;
            }
            return Pixelfactor.IP.Engine.Factions.FactionAIMercenary.GetHourlyRate(x20, x19, t4); // tail call
            L_213A330:
            return 0x3e8;
            L_213A344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2139D64 Offset: 0x2139D64
        private void AddRateOptions()
        {
            if ((*(0x3B0BE87) & 1) != 0) {
                x19 = this;
                goto L_2139E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ICommsStageOption, MercenaryHireDurationSetting>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ICommsStageOption, MercenaryHireDurationSetting>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MercenaryHireDurationSetting>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MercenaryHireDurationSetting>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MercenaryHireDurationSetting>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.ConfirmOption_Selected()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MercenaryHireDurationSetting>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            *(0x3B0BE87) = 1;
            L_2139E28:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.optionRateSettings == 0) {
                x0 = this.optionRateSettings;
                goto L_213A078;
            }
            System.Collections.Generic.Dictionary<object, object>.Clear(this.optionRateSettings);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2139E60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2139E60:
            if (*(0x3B07B16) != 0) goto L_2139E80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2139E80:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2139E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2139E94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_213A078;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_213A078;
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.GetHourlyRate(this);
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x188) == 0) {
                x0 = t1;
                goto L_213A078;
            }
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x188) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x188) + 0x18);
                goto L_213A078;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x188) + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<MercenaryHireDurationSetting>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<ICommsStageOption, MercenaryHireDurationSetting>.Add()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            x28 = &slot(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.ConfirmOption_Selected()));
            L_2139F20:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_213A030;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_213A064;
            System.Object.ctor(x0);
            t4 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.GetDurationSettingDisplayText(x0, x22, x20);
            MEM64(x0 + 0x28) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t4);
            if (this.optionRateSettings == 0) {
                x0 = this.optionRateSettings;
                goto L_213A068;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(this.optionRateSettings, x0, x22);
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_213A06C;
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler.ctor(x0, this, MEM64(x28));
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.add_Selected(x0, x0);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x0 = local_b0;
                x21 = x0;
                goto L_2139FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x0 = local_b0;
            x21 = x0;
            L_2139FC4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213A070;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_213A074;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x9 = MEM64(x23);
                goto L_213A018;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x21);
            goto L_2139F20;
            L_213A018:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_2139F20;
            L_213A030:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_213A044:
            return;
            L_213A064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213A068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213A06C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213A070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213A074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213A078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_213A0A0;
            L_213A0A0:
            if (x1 != 1) {
                x19 = x0;
                goto L_213A0DC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_213A044;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_213A0DC:
            x20 = 0;
            goto L_213A0E8;
            L_213A0E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_213A108;
            _Unwind_Resume(x19);
            L_213A108:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x213A348 Offset: 0x213A348
        private string GetDurationSettingDisplayText(MercenaryHireDurationSetting setting, int hourlyRate)
        {
            if ((*(0x3B0BE88) & 1) != 0) {
                x19 = setting;
                x2 = hourlyRate;
                x20 = hourlyRate;
                goto L_213A378;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            *(0x3B0BE88) = 1;
            L_213A378:
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.GetDurationCost(setting, hourlyRate);
            if (setting == 0) {
                x0 = t1;
                goto L_213A3BC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x19 = MEM64(setting + 0x18);
                x20 = t1;
                goto L_213A3A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x19 = MEM64(setting + 0x18);
            x20 = t1;
            L_213A3A8:
            return Pixelfactor.IP.Engine.Comms.CommsHelper.FormatMessageWithCreditsCost(x19, x20); // tail call
            L_213A3BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213A3C0 Offset: 0x213A3C0
        private static int GetDurationCost(MercenaryHireDurationSetting setting, int hourlyRate)
        {
            if (setting == 0) {
                x0 = setting;
                x1 = hourlyRate;
                goto L_213A4A8;
            }
            if (*(0x3B06C10) != 0) {
                f8 = MEM32(setting + 0x20);
                f9 = (float)(hourlyRate);
                goto L_213A3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = MEM32(setting + 0x20);
            f9 = (float)(hourlyRate);
            L_213A3F8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_213A414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_213A414:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_213A444;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_213A46C;
            }
            f0 = local_8;
            f1 = ?;
            goto L_213A458;
            L_213A444:
            if (f0 != ?) {
                f1 = ?;
                goto L_213A478;
            }
            f0 = local_8;
            f1 = ?;
            L_213A458:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_213A480;
            L_213A46C:
            f0 = ((int)((f8 + f1)));
            goto L_213A480;
            L_213A478:
            f0 = ((int)((f8 + f1)));
            L_213A480:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_213A4A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213A4AC Offset: 0x213A4AC
        private int GetDurationCost(MercenaryHireDurationSetting durationSetting)
        {
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.GetHourlyRate(this);
            return Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.GetDurationCost(durationSetting, t1); // tail call
        }

        // RVA: 0x213A4C8 Offset: 0x213A4C8
        private void ConfirmOption_Selected(CommsStageEventOption option, ICommsController commsController)
        {
            if ((*(0x3B0BE89) & 1) != 0) {
                x1 = option;
                x19 = commsController;
                x2 = commsController;
                x20 = this;
                x21 = option;
                goto L_213A50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ICommsStageOption, MercenaryHireDurationSetting>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            *(0x3B0BE89) = 1;
            L_213A50C:
            if (this.optionRateSettings == 0) {
                x0 = this.optionRateSettings;
                goto L_213A608;
            }
            t1 = System.Collections.Generic.Dictionary<object, object>.get_Item(this.optionRateSettings, option);
            t2 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.CanPlayerAffordDuration(this, t1);
            if ((t2 & 1) == 0) goto L_213A594;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.HireMercenary(this, t1);
            if (commsController == 0) goto L_213A608;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                goto L_213A584;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213A56C:
            if (MEM64(x10 - 0x8) == x1) goto L_213A5E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213A56C;
            }
            L_213A584:
            il2cpp_helper_0xB00148(commsController);
            goto L_213A5F0;
            L_213A594:
            if (*(0x3B067FC) != 0) goto L_213A5B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_213A5B4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_213A608;
            }
            Pixelfactor.IP.UI.UIController.ShowInsufficientCreditsMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8))); // tail call
            return;
            L_213A5E0:
            x0 = ((x8 + (MEM32(x10) + 8)) + 0x138);
            L_213A5F0:
            goto MEM64(x0); // indirect jump / switch
            L_213A608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213A6E0 Offset: 0x213A6E0
        private void HireMercenary(MercenaryHireDurationSetting durationSetting)
        {
            if ((*(0x3B0BE8A) & 1) != 0) {
                x0 = this;
                x1 = durationSetting;
                x19 = this;
                x20 = durationSetting;
                goto L_213A730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE8A) = 1;
            L_213A730:
            if (MEM64(this + 0x10) == 0) goto L_213A900;
            t1 = Pixelfactor.IP.Engine.PersonExtensions.GetFleet(MEM64(MEM64(this + 0x10) + 0x28));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_213A764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_213A764:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_213A8EC;
            if (x19 == 0) {
                x0 = t2;
                goto L_213A900;
            }
            if (MEM64(x19 + 0x148) == 0) {
                x0 = t2;
                goto L_213A900;
            }
            if (MEM64(MEM64(x19 + 0x148) + 0x1A0) == 0) goto L_213A7AC;
            if (MEM8(MEM64(MEM64(MEM64(x19 + 0x148) + 0x1A0)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0x12C)) {
                x10 = MEM64(MEM64(MEM64(x19 + 0x148) + 0x1A0));
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0x12C);
                x8 = MEM64(MEM64(x19 + 0x148) + 0x1A0);
                x9 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary);
                goto L_213A7B4;
            }
            L_213A7AC:
            x21 = 0;
            goto L_213A7C8;
            L_213A7B4:
            x21 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_213A7C8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_213A7D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_213A7D8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_213A8EC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213A804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213A804:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_213A824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_213A824:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_213A838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_213A838:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_213A900;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_213A900;
            if (x21 == 0) goto L_213A900;
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.TryAssignFleetToProtectHiringPerson(x21, x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48));
            if ((t4 & 1) == 0) goto L_213A8EC;
            if (durationSetting == 0) {
                x0 = t4;
                goto L_213A900;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = MEM32(durationSetting + 0x20);
                goto L_213A880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = MEM32(durationSetting + 0x20);
            L_213A880:
            if (MEM8(x23 + 0x7FB) != 0) goto L_213A89C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_213A89C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_213A8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_213A8B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213A900;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.OnHired(x21, x19, t5, 0); // tail call
            return;
            L_213A8EC:
            return;
            L_213A900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213A60C Offset: 0x213A60C
        private bool CanPlayerAffordDuration(MercenaryHireDurationSetting durationSetting)
        {
            if ((*(0x3B0BE8B) & 1) != 0) {
                x1 = durationSetting;
                x19 = durationSetting;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213A648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE8B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213A648:
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.GetHourlyRate(this);
            t2 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryConfirmStage.GetDurationCost(durationSetting, t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_213A674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_213A674:
            if (*(0x3B067FB) != 0) goto L_213A694;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213A694:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213A6A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213A6A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213A6DC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_213A6DC;
            }
            return (MEM32(t3 + 0x160) >= x19 ? 1 : 0);
            L_213A6DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213A904 Offset: 0x213A904
        public void .ctor()
        {
            if ((*(0x3B0BE8C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<ICommsStageOption, MercenaryHireDurationSetting>));
                goto L_213A950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ICommsStageOption, MercenaryHireDurationSetting>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ICommsStageOption, MercenaryHireDurationSetting>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            *(0x3B0BE8C) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<ICommsStageOption, MercenaryHireDurationSetting>));
            L_213A950:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_213A9AC;
            System.Collections.Generic.Dictionary<object, object>.ctor(x0);
            this.optionRateSettings = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) goto L_213A998;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_213A998:
            System.Object.ctor(this); // tail call
            return;
            L_213A9AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
