// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 327
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class DynamicCargoTransferButtonController : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18
        public Unit TransferringUnit; // 0x20

        // ---- Methods ----

        // RVA: 0x2158F58 Offset: 0x2158F58
        private void Awake()
        {
            if ((*(0x3B0BFDD) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_2158FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0BFDD) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_2158FA4:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_215901C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_215901C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.ButtonClick()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_215901C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0); // tail call
            return;
            L_215901C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2159020 Offset: 0x2159020
        private void ButtonClick()
        {
            if ((*(0x3B0BFDE) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
                goto L_21590B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.OnTransferTargetUnitPicker()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.UnitPickedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Cargo Transfer With..." /* string literal */);
            *(0x3B0BFDE) = 1;
            x21 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
            L_21590B0:
            t1 = Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.GetCargoTransferTargetUnits(this.TransferringUnit);
            t2 = System.Linq.Enumerable.Count<object>(t1);
            if (t2 < 1) goto L_2159294;
            t3 = System.Linq.Enumerable.Count<object>(t1);
            if (t3 != 1) {
                x0 = t3;
                x20 = t1;
                goto L_21591C8;
            }
            t4 = System.Linq.Enumerable.First<object>(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t1;
                x21 = t4;
                x22 = this.TransferringUnit;
                x23 = &slot(methodof(System.Linq.Enumerable.First<Unit>()));
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2159120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t1;
            x21 = t4;
            x22 = this.TransferringUnit;
            x23 = &slot(methodof(System.Linq.Enumerable.First<Unit>()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_2159120:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t5;
                goto L_2159144;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t5;
            L_2159144:
            t6 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21591C8;
            }
            if (*(0x3B067FC) != 0) {
                x0 = t6;
                goto L_2159178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2159178:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21592A8;
            t7 = System.Linq.Enumerable.First<object>(x20);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoTransferScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.TransferringUnit, t7); // tail call
            return;
            L_21591C8:
            if (*(0x3B067FC) != 0) goto L_21591E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21591E8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21592A8;
            t8 = System.Linq.Enumerable.ToList<object>(x20);
            if (MEM64(x19 + 0x20) == 0) {
                x0 = t8;
                goto L_21592A8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.UnitPickedHandler));
            if (x0 == 0) goto L_21592A8;
            Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerScreen.UnitPickedHandler.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.OnTransferTargetUnitPicker()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitPickerScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t8, MEM64(MEM64(x19 + 0x20) + 0x20), 0, x0, "Cargo Transfer With..." /* string literal */, 0); // tail call
            return;
            L_2159294:
            return;
            L_21592A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2159340 Offset: 0x2159340
        private void OnTransferTargetUnitPicker(UnitPickerScreen sender, bool result, UnitPickerItem item)
        {
            if ((result & 1) == 0) goto L_21593AC;
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x1 = sender;
                x19 = item;
                x2 = result;
                x20 = this;
                x3 = item;
                goto L_2159374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2159374:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21593B8;
            if (item == 0) goto L_21593B8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoTransferScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.TransferringUnit, MEM64(item + 0x10)); // tail call
            return;
            L_21593AC:
            return;
            L_21593B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21593BC Offset: 0x21593BC
        public void Refresh()
        {
            t1 = Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.ShouldShowCargoTransferButton(this);
            if (this.button == 0) {
                x0 = t1;
                goto L_21593E0;
            }
            UnityEngine.UI.Selectable.set_interactable(this.button, (t1 & 1)); // tail call
            return;
            L_21593E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21593E4 Offset: 0x21593E4
        public bool ShouldShowCargoTransferButton()
        {
            if ((*(0x3B0BFDF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2159424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFDF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2159424:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TransferringUnit;
                goto L_2159438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TransferringUnit;
            L_2159438:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21594E8;
            if (this.TransferringUnit == 0) {
                x0 = this.TransferringUnit;
                goto L_21594F8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this.TransferringUnit);
            if ((t2 & 1) == 0) goto L_21594E8;
            t3 = Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.GetCargoTransferTargetUnits(this.TransferringUnit);
            t4 = System.Linq.Enumerable.Count<object>(t3);
            if (t4 < 1) goto L_21594E8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TransferringUnit;
                goto L_2159494;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TransferringUnit;
            L_2159494:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_21594E8;
            if (this.TransferringUnit == 0) {
                x0 = this.TransferringUnit;
                goto L_21594F8;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.TransferringUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t6;
                goto L_21594D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t6;
            L_21594D0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_21594E8:
            return 0;
            L_21594F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21592AC Offset: 0x21592AC
        private static IEnumerable<Unit> GetCargoTransferTargetUnits(Unit transferringUnit)
        {
            if ((*(0x3B0BFE0) & 1) != 0) {
                x19 = transferringUnit;
                x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_21592EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0BFE0) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_21592EC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_215933C;
            System.Collections.Generic.List<object>.ctor(x0);
            if (transferringUnit == 0) goto L_215933C;
            t1 = Pixelfactor.IP.Engine.Unit.GetRootUnit(transferringUnit);
            Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.FindTransferTargetUnits(transferringUnit, t1, x0);
            return x0;
            L_215933C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21594FC Offset: 0x21594FC
        private static void FindTransferTargetUnits(Unit transferringUnit, Unit unitToSearch, List<Unit> targetList)
        {
            L_21594FC:
            if ((*(0x3B0BFE1) & 1) != 0) {
                x19 = x2;
                x20 = x0;
                x21 = x1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2159588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BFE1) = 1;
            x19 = x2;
            x20 = x0;
            x21 = x1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2159588:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2159598;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2159598:
            t1 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t1 & 1) == 0) goto L_2159648;
            if (x21 == 0) {
                x0 = t1;
                goto L_215985C;
            }
            if (x20 == 0) {
                x0 = t1;
                goto L_215985C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xA8);
                x23 = MEM64(x20 + 0xA8);
                goto L_21595CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(x21 + 0xA8);
            x23 = MEM64(x20 + 0xA8);
            L_21595CC:
            t2 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t2 & 1) == 0) goto L_2159648;
            if (x19 == 0) {
                x0 = t2;
                goto L_215985C;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t2;
                goto L_215985C;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<Unit>.Add());
                goto L_2159630;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x21);
            goto L_2159648;
            L_2159630:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            L_2159648:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2159660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2159660:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.HasDockedUnits(x21);
            if ((t3 & 1) == 0) goto L_2159844;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2159680;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2159680:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetDockedUnits(x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_215985C;
            }
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitComponentHolder>);
                x21 = t4;
                goto L_21596CC;
            }
            x0 = t4;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitComponentHolder>);
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x21 = t4;
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_21596B4:
            if (MEM64(x10 - 0x8) == x1) goto L_21596DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21596B4;
            }
            L_21596CC:
            il2cpp_helper_0xB00148(x21);
            goto L_21596E8;
            L_21596DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21596E8:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x21 = t5;
                x22 = &slot(typeof(System.IDisposable));
                goto L_2159860;
            }
            x0 = t5;
            x21 = t5;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<UnitComponentHolder>));
            L_2159714:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2159744;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_215972C:
            if (MEM64(x10 - 0x8) == x1) goto L_2159754;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215972C;
            }
            L_2159744:
            il2cpp_helper_0xB00148(x21);
            goto L_2159760;
            L_2159754:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2159760:
            t6 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21597E0;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21597A0;
            }
            x0 = t6;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2159788:
            if (MEM64(x10 - 0x8) == x1) goto L_21597B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2159788;
            }
            L_21597A0:
            il2cpp_helper_0xB00148(x21);
            goto L_21597BC;
            L_21597B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21597BC:
            t7 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_2159858;
            }
            Pixelfactor.IP.UI.Screens.DynamicCargoTransferButtonController.FindTransferTargetUnits(x20, MEM64(t7 + 0x188), x19);
            goto L_2159714;
            L_21597E0:
            x19 = 0;
            L_21597E4:
            if (x21 == 0) goto L_2159840;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2159818;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2159800:
            if (MEM64(x10 - 0x8) == x1) goto L_2159828;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2159800;
            }
            L_2159818:
            il2cpp_helper_0xB00148(x21);
            goto L_2159834;
            L_2159828:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2159834:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2159840:
            if (x19 != 0) goto L_2159864;
            L_2159844:
            return;
            L_2159858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215985C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2159860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2159864:
            il2cpp_helper_0xAF5570(x19);
            goto L_215987C;
            L_215987C:
            if (x1 != 1) {
                x20 = x0;
                goto L_215989C;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x19 = MEM64(t9);
            goto L_21597E4;
            L_215989C:
            if (x21 == 0) {
                x19 = 0;
                goto L_21598FC;
            }
            x19 = 0;
            L_21598A4:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21598D4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21598BC:
            if (MEM64(x10 - 0x8) == x1) goto L_21598E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21598BC;
            }
            L_21598D4:
            il2cpp_helper_0xB00148(x21);
            goto L_21598F0;
            L_21598E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21598F0:
            t11 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21598FC:
            if (x19 != 0) goto L_2159908;
            _Unwind_Resume(x20);
            L_2159908:
            il2cpp_helper_0xAF5570(x19);
            if (x21 != 0) {
                x20 = x0;
                goto L_21598A4;
            }
            x20 = x0;
            goto L_21598FC;
        }

        // RVA: 0x2159920 Offset: 0x2159920
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
