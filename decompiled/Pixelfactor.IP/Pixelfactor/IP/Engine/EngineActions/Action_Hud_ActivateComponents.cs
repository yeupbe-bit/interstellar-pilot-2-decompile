// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2060
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Hud_ActivateComponents : EngineAction
    {
        // ---- Fields ----
        public bool ShowComponents; // 0x18

        // ---- Methods ----

        // RVA: 0x21112F8 Offset: 0x21112F8
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x2111304 Offset: 0x2111304
        public override void Execute()
        {
            if ((*(0x3B0BCEE) & 1) != 0) {
                x19 = &slot(typevar(Pixelfactor.IP.UI.Screens.Hud.HudComponent));
                x20 = this;
                x21 = &slot(typeof(System.Type));
                goto L_2111384;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Hud.HudComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            *(0x3B0BCEE) = 1;
            x19 = &slot(typevar(Pixelfactor.IP.UI.Screens.Hud.HudComponent));
            x21 = &slot(typeof(System.Type));
            L_2111384:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x19);
                x22 = &slot(typeof(System.Enum));
                goto L_21113AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x19);
            x22 = &slot(typeof(System.Enum));
            L_21113AC:
            t1 = System.Type.GetTypeFromHandle(x19);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t1;
                goto L_21113D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t1;
            L_21113D0:
            t2 = System.Enum.GetValues(x19);
            if (t2 == 0) {
                x0 = t2;
                goto L_21115A8;
            }
            t3 = System.Array.GetEnumerator(t2);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21115AC;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudComponent));
            L_2111408:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2111438;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2111420:
            if (MEM64(x10 - 0x8) == x1) goto L_2111448;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2111420;
            }
            L_2111438:
            il2cpp_helper_0xB00148(x19);
            goto L_2111454;
            L_2111448:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2111454:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_2111510;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2111494;
            }
            x0 = t4;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211147C:
            if (MEM64(x10 - 0x8) == x1) goto L_21114A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211147C;
            }
            L_2111494:
            il2cpp_helper_0xB00148(x19);
            goto L_21114B4;
            L_21114A4:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_21114B4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_211159C;
            }
            if (MEM64(MEM64(t5) + 0x40) != MEM64(MEM64(x24) + 0x40)) {
                x0 = t5;
                x1 = MEM64(x24);
                goto L_2111598;
            }
            il2cpp_helper_0xB0EA8C(t5);
            t6 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_21115A0;
            }
            if (MEM64(t6 + 0x480) == 0) {
                x0 = MEM64(t6 + 0x480);
                goto L_21115A4;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.SetHudComponentVisible(MEM64(t6 + 0x480), MEM32(x0), this.ShowComponents);
            goto L_2111408;
            L_2111510:
            x20 = 0;
            L_2111514:
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) goto L_2111580;
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x19 = x0;
                goto L_2111558;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_2111540:
            if (MEM64(x10 - 0x8) == x1) goto L_2111568;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2111540;
            }
            L_2111558:
            il2cpp_helper_0xB00148(x19);
            goto L_2111574;
            L_2111568:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2111574:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2111580:
            if (x20 != 0) goto L_21115B0;
            return;
            L_2111598:
            il2cpp_helper_0xB0EE7C(x0);
            L_211159C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21115A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21115A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21115A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21115AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21115B0:
            il2cpp_helper_0xAF5570(x20);
            goto L_21115D4;
            L_21115D4:
            if (x1 != 1) goto L_21115EC;
            t8 = __cxa_begin_catch(x0);
            __cxa_end_catch(t8);
            x20 = MEM64(t8);
            goto L_2111514;
            L_21115EC:
            local_8 = x0;
            x20 = 0;
            L_21115F4:
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) {
                x19 = x0;
                goto L_2111660;
            }
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x19 = x0;
                goto L_2111638;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_2111620:
            if (MEM64(x10 - 0x8) == x1) goto L_2111648;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2111620;
            }
            L_2111638:
            il2cpp_helper_0xB00148(x19);
            goto L_2111654;
            L_2111648:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2111654:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2111660:
            if (x20 != 0) goto L_211166C;
            _Unwind_Resume(x0);
            L_211166C:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            goto L_21115F4;
        }

        // RVA: 0x2111680 Offset: 0x2111680
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
