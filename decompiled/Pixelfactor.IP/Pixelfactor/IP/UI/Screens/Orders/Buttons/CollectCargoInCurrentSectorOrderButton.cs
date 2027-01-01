// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.Buttons
// TypeDefIndex: 589
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.Buttons
{
    public class CollectCargoInCurrentSectorOrderButton : CollectCargoOrderButton
    {
        // ---- Methods ----

        // RVA: 0x21D715C Offset: 0x21D715C
        protected override bool ShouldBeInteractable()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_21D718C;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21D7198;
            }
            if (MEM8(MEM64(this + 0x28) + 0x48) == 0) goto L_21D718C;
            x0 = (MEM8(MEM64(this + 0x28) + 0x4D) != 0 ? 1 : 0);
            goto L_21D7190;
            L_21D718C:
            x0 = 0;
            L_21D7190:
            return x0;
            L_21D7198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D71DC Offset: 0x21D71DC
        protected override void OnButtonClick()
        {
            if ((*(0x3B0C4A0) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21D7248;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C4A0) = 1;
            x20 = 0x3b0c000;
            L_21D7248:
            Pixelfactor.IP.UI.Screens.Orders.Buttons.CollectCargoOrderButton.OnButtonClick(this);
            local_c = 1;
            if (MEM64(this + 0x38) == 0) goto L_21D7278;
            t1 = INDIRECT_CALL(MEM64(MEM64(this + 0x38) + 0x18))(MEM64(MEM64(this + 0x38) + 0x40), this, (sp + 12), MEM64(MEM64(this + 0x38) + 0x28), x4, x5, x6, x7);
            L_21D7278:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D74A8;
            }
            t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(MEM64(this + 0x28));
            if (t2 == 0) {
                x0 = t2;
                goto L_21D74A8;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = t2;
                goto L_21D72C8;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x20 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_21D72B0:
            if (MEM64(x10 - 0x8) == x1) goto L_21D72D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D72B0;
            }
            L_21D72C8:
            il2cpp_helper_0xB00148(x20);
            goto L_21D72E4;
            L_21D72D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D72E4:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x20 = t3;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21D74AC;
            }
            x0 = t3;
            x20 = t3;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21D7318:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21D7348;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D7330:
            if (MEM64(x10 - 0x8) == x1) goto L_21D7358;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D7330;
            }
            L_21D7348:
            il2cpp_helper_0xB00148(x20);
            goto L_21D7364;
            L_21D7358:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D7364:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21D7408;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21D73A4;
            }
            x0 = t4;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D738C:
            if (MEM64(x10 - 0x8) == x1) goto L_21D73B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D738C;
            }
            L_21D73A4:
            il2cpp_helper_0xB00148(x20);
            goto L_21D73C0;
            L_21D73B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D73C0:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x21 = t5;
                goto L_21D74A4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t5;
                x22 = MEM64(t5 + 0x20);
                goto L_21D73EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t5;
            x22 = MEM64(t5 + 0x20);
            L_21D73EC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderScavenge(x21, x22, (x27 != 0 ? 1 : 0));
            goto L_21D7318;
            L_21D7408:
            x21 = 0;
            L_21D740C:
            if (x20 == 0) goto L_21D7468;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21D7440;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D7428:
            if (MEM64(x10 - 0x8) == x1) goto L_21D7450;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D7428;
            }
            L_21D7440:
            il2cpp_helper_0xB00148(x20);
            goto L_21D745C;
            L_21D7450:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D745C:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D7468:
            if (x21 != 0) goto L_21D74B0;
            if (MEM64(this + 0x30) == 0) goto L_21D7488;
            t7 = INDIRECT_CALL(MEM64(MEM64(this + 0x30) + 0x18))(MEM64(MEM64(this + 0x30) + 0x40), this, MEM64(MEM64(this + 0x30) + 0x28), x3, x4, x5, x6, x7);
            L_21D7488:
            return;
            L_21D74A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D74A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D74AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D74B0:
            il2cpp_helper_0xAF5570(x21);
            goto L_21D74C8;
            L_21D74C8:
            if (x1 != 1) goto L_21D74E0;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x21 = MEM64(t8);
            goto L_21D740C;
            L_21D74E0:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21D7544;
            }
            x19 = x0;
            x21 = 0;
            L_21D74EC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21D751C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21D7504:
            if (MEM64(x10 - 0x8) == x1) goto L_21D752C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D7504;
            }
            L_21D751C:
            il2cpp_helper_0xB00148(x20);
            goto L_21D7538;
            L_21D752C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D7538:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D7544:
            if (x21 != 0) goto L_21D7550;
            _Unwind_Resume(x19);
            L_21D7550:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21D74EC;
            }
            x19 = x0;
            goto L_21D7544;
        }

        // RVA: 0x21D762C Offset: 0x21D762C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
