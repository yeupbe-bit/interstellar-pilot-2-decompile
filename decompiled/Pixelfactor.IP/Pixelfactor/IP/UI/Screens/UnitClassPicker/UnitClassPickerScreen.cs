// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitClassPicker
// TypeDefIndex: 409
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitClassPicker
{
    public class UnitClassPickerScreen : ScreenBase
    {
        // ---- Fields ----
        public Button ConfirmButton; // 0xA8
        public TextMeshProUGUI TitleText; // 0xB0
        private UnitClassPickerScreen.UnitClassPickedHandler UnitClassPicked; // 0xB8
        public List<UnitClass> UnitClassFilter; // 0xC0
        public UnitClassPickerList UnitClassPickerList; // 0xC8
        private UnitType <UnitType>k__BackingField; // 0xD0

        // ---- Methods ----

        // RVA: 0x218D47C Offset: 0x218D47C
        public void add_UnitClassPicked(UnitClassPickerScreen.UnitClassPickedHandler value)
        {
            if ((*(0x3B0C1D5) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_218D4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.UnitClassPickedHandler));
            *(0x3B0C1D5) = 1;
            L_218D4B0:
            x20 = (this + 0xB8);
            x21 = this.UnitClassPicked;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.UnitClassPickedHandler));
            L_218D4BC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_218D4E4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_218D510;
            }
            x8 = t1;
            L_218D4E4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_218D4BC;
            }
            return;
            L_218D510:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x218D518 Offset: 0x218D518
        public void remove_UnitClassPicked(UnitClassPickerScreen.UnitClassPickedHandler value)
        {
            if ((*(0x3B0C1D6) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_218D54C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.UnitClassPickedHandler));
            *(0x3B0C1D6) = 1;
            L_218D54C:
            x20 = (this + 0xB8);
            x21 = this.UnitClassPicked;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.UnitClassPickedHandler));
            L_218D558:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_218D580;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_218D5AC;
            }
            x8 = t1;
            L_218D580:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_218D558;
            }
            return;
            L_218D5AC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x218D5B4 Offset: 0x218D5B4
        public UnitType get_UnitType()
        {
            return this.<UnitType>k__BackingField;
        }

        // RVA: 0x218D5BC Offset: 0x218D5BC
        public void set_UnitType(UnitType value)
        {
            this.<UnitType>k__BackingField = value;
            return;
        }

        // RVA: 0x218D5C4 Offset: 0x218D5C4
        protected override void awake()
        {
            if ((*(0x3B0C1D7) & 1) != 0) {
                x19 = this;
                goto L_218D5FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.ConfirmButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C1D7) = 1;
            L_218D5FC:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.ConfirmButton == 0) goto L_218D660;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_218D660;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.ConfirmButtonClick()));
            if (MEM64(this.ConfirmButton + 0xF8) == 0) goto L_218D660;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ConfirmButton + 0xF8), x0); // tail call
            return;
            L_218D660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218D664 Offset: 0x218D664
        protected override void refresh()
        {
            if ((*(0x3B0C1D8) & 1) != 0) {
                x19 = this;
                goto L_218D73C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Distinct<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<UnitClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<UnitClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_5()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c));
            *(0x3B0C1D8) = 1;
            L_218D73C:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.UnitClassFilter == 0) goto L_218D76C;
            t1 = System.Linq.Enumerable.Distinct<object>(this.UnitClassFilter);
            if (this.UnitClassPickerList != 0) {
                x0 = t1;
                x19 = this.UnitClassPickerList;
                goto L_218DB9C;
            }
            x0 = t1;
            goto L_218DBE4;
            L_218D76C:
            if (MEM32(x19 + 0xD0) == 2) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = 0x3b06000;
                x23 = &slot(methodof(System.Linq.Enumerable.ThenBy<UnitClass, int>()));
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c));
                x25 = &slot(typeof(System.Func<UnitClass, int>));
                x26 = &slot(methodof(System.Linq.Enumerable.OrderBy<UnitClass, int>()));
                x27 = &slot(methodof(System.Linq.Enumerable.Where<UnitClass>()));
                x28 = &slot(typeof(System.Func<UnitClass, bool>));
                goto L_218D9A0;
            }
            if (MEM32(x19 + 0xD0) != 1) goto L_218DBC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0xC8);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = 0x3b06000;
                x23 = &slot(methodof(System.Linq.Enumerable.ThenBy<UnitClass, int>()));
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c));
                x25 = &slot(typeof(System.Func<UnitClass, int>));
                x26 = &slot(methodof(System.Linq.Enumerable.OrderBy<UnitClass, int>()));
                x27 = &slot(methodof(System.Linq.Enumerable.Where<UnitClass>()));
                x28 = &slot(typeof(System.Func<UnitClass, bool>));
                goto L_218D7D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(x19 + 0xC8);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = 0x3b06000;
            x23 = &slot(methodof(System.Linq.Enumerable.ThenBy<UnitClass, int>()));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c));
            x25 = &slot(typeof(System.Func<UnitClass, int>));
            x26 = &slot(methodof(System.Linq.Enumerable.OrderBy<UnitClass, int>()));
            x27 = &slot(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            x28 = &slot(typeof(System.Func<UnitClass, bool>));
            L_218D7D0:
            if (MEM8(x21 + 0x7FB) != 0) goto L_218D7EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_218D7EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_218D800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_218D800:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_218DBE4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
                goto L_218D824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
            L_218D824:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_218D884;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_218D840;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_218D840:
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_218DBE4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_218D884:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x24);
                goto L_218D8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t2;
            x8 = MEM64(x24);
            L_218D8B0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_218D914;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_218D8D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_218D8D0:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_218DBE4;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_218D914:
            t3 = System.Linq.Enumerable.OrderBy<object, int>(x20, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                x8 = MEM64(x24);
                goto L_218D940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            x8 = MEM64(x24);
            L_218D940:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_218DB88;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_218D960;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_218D960:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_218DBE4;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_2()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            x0 = (MEM64(MEM64(x24) + 0xB8) + 0x18);
            x21 = x0;
            goto L_218DB80;
            L_218D9A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0xC8);
                goto L_218D9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(x19 + 0xC8);
            L_218D9B4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_218D9D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_218D9D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_218D9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_218D9E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_218DBE4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
                goto L_218DA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
            L_218DA08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_218DA68;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_218DA24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_218DA24:
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_218DBE4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_3()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x20), x0);
            x21 = x0;
            L_218DA68:
            t4 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t4;
                x8 = MEM64(x24);
                goto L_218DA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t4;
            x8 = MEM64(x24);
            L_218DA94:
            if (MEM64(MEM64(x8 + 0xB8) + 0x28) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x28);
                goto L_218DAF8;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_218DAB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_218DAB4:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_218DBE4;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_4()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x28), x0);
            x21 = x0;
            L_218DAF8:
            t5 = System.Linq.Enumerable.OrderBy<object, int>(x20, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t5;
                x8 = MEM64(x24);
                goto L_218DB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t5;
            x8 = MEM64(x24);
            L_218DB24:
            if (MEM64(MEM64(x8 + 0xB8) + 0x30) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x30);
                goto L_218DB88;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_218DB44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_218DB44:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_218DBE4;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UnitClassPicker.UnitClassPickerScreen.<>c.<refresh>b__13_5()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x30) = x0;
            x0 = (MEM64(MEM64(x24) + 0xB8) + 0x30);
            x21 = x0;
            L_218DB80:
            IL2CPP_WRITE_BARRIER(x0, x21);
            L_218DB88:
            t6 = System.Linq.Enumerable.ThenBy<object, int>(x20, x21);
            if (x19 == 0) {
                x0 = t6;
                goto L_218DBE4;
            }
            x0 = t6;
            L_218DB9C:
            goto MEM64(MEM64(x19) + 0x1E8); // indirect jump / switch
            L_218DBC8:
            return;
            L_218DBE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218DBE8 Offset: 0x218DBE8
        public string get_Title()
        {
            if (this.TitleText == 0) {
                x0 = this.TitleText;
                goto L_218DC08;
            }
            goto MEM64(MEM64(this.TitleText) + 0x548); // indirect jump / switch
            L_218DC08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218DC0C Offset: 0x218DC0C
        public void set_Title(string value)
        {
            if (this.TitleText == 0) {
                x0 = this.TitleText;
                x1 = value;
                goto L_218DC2C;
            }
            goto MEM64(MEM64(this.TitleText) + 0x558); // indirect jump / switch
            L_218DC2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218DC30 Offset: 0x218DC30
        private void ConfirmButtonClick()
        {
            if ((*(0x3B0C1D9) & 1) != 0) {
                x19 = this;
                goto L_218DC68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UnitClass>.get_FirstSelectedItem()));
            *(0x3B0C1D9) = 1;
            L_218DC68:
            if (this.UnitClassPickerList == 0) {
                x0 = this.UnitClassPickerList;
                goto L_218DCF8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.UnitClassPickerList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitClass>.get_FirstSelectedItem()));
                goto L_218DCA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UnitClass>.get_FirstSelectedItem()));
            L_218DCA0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_218DCEC;
            if (this.UnitClassPicked == 0) goto L_218DCEC;
            if (this.UnitClassPickerList == 0) {
                x0 = this.UnitClassPickerList;
                goto L_218DCF8;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.UnitClassPickerList);
            goto MEM64(this.UnitClassPicked + 0x18); // indirect jump / switch
            L_218DCEC:
            return;
            L_218DCF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218DCFC Offset: 0x218DCFC
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
