// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.MultiCargoPicker
// TypeDefIndex: 671
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.MultiCargoPicker
{
    public class MultiCargoPickerScreen : EngineScreen
    {
        // ---- Fields ----
        private MultiCargoPickerScreen.CargoPickerFinishedHandler Finished; // 0xB8
        public List<MultiCargoPickerItem> Items; // 0xC0
        public MultiCargoPickerList CargoPickerList; // 0xC8
        public Button OkButton; // 0xD0
        public Button CancelButton; // 0xD8
        public Text TitleLabel; // 0xE0

        // ---- Methods ----

        // RVA: 0x21E48A0 Offset: 0x21E48A0
        public void add_Finished(MultiCargoPickerScreen.CargoPickerFinishedHandler value)
        {
            if ((*(0x3B0C583) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21E48D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler));
            *(0x3B0C583) = 1;
            L_21E48D4:
            x20 = (this + 0xB8);
            x21 = this.Finished;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler));
            L_21E48E0:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21E4908;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21E4934;
            }
            x8 = t1;
            L_21E4908:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21E48E0;
            }
            return;
            L_21E4934:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21E930C Offset: 0x21E930C
        public void remove_Finished(MultiCargoPickerScreen.CargoPickerFinishedHandler value)
        {
            if ((*(0x3B0C584) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21E9340;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler));
            *(0x3B0C584) = 1;
            L_21E9340:
            x20 = (this + 0xB8);
            x21 = this.Finished;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerFinishedHandler));
            L_21E934C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21E9374;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21E93A0;
            }
            x8 = t1;
            L_21E9374:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21E934C;
            }
            return;
            L_21E93A0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21E93A8 Offset: 0x21E93A8
        protected override void awake()
        {
            if ((*(0x3B0C585) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<MultiCargoPickerItem>));
                goto L_21E941C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CancelButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.OkButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<MultiCargoPickerItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C585) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<MultiCargoPickerItem>));
            L_21E941C:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E9514;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CargoPickerList_SelectedItemChanged()));
            if (this.CargoPickerList == 0) goto L_21E9514;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.CargoPickerList, x0);
            if (this.OkButton == 0) goto L_21E9514;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21E9514;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.OkButtonClick()));
            if (MEM64(this.OkButton + 0xF8) == 0) goto L_21E9514;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.OkButton + 0xF8), x0);
            if (this.CancelButton == 0) goto L_21E9514;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21E9514;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.CancelButtonClick()));
            if (MEM64(this.CancelButton + 0xF8) == 0) goto L_21E9514;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CancelButton + 0xF8), x0); // tail call
            return;
            L_21E9514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E9518 Offset: 0x21E9518
        private void CancelButtonClick()
        {
            if (this.Finished == 0) goto L_21E9538;
            goto MEM64(this.Finished + 0x18); // indirect jump / switch
            L_21E9538:
            return;
        }

        // RVA: 0x21E953C Offset: 0x21E953C
        private void OkButtonClick()
        {
            if ((*(0x3B0C586) & 1) != 0) {
                x19 = this;
                goto L_21E95C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<MultiCargoPickerItem, CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<MultiCargoPickerItem, CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerResult));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>.get_SelectedItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.<>c.<OkButtonClick>b__11_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.<>c));
            *(0x3B0C586) = 1;
            L_21E95C4:
            if (this.Finished == 0) goto L_21E96EC;
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_21E9730;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoPickerList);
            if (t1 == 0) {
                x0 = t1;
                goto L_21E9700;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerResult));
            if (x0 == 0) goto L_21E9730;
            Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerResult.ctor(x0);
            if (this.CargoPickerList == 0) goto L_21E9730;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.<>c);
                x20 = x0;
                x21 = MEM64(x0 + 0x10);
                x22 = MEM64(this.CargoPickerList + 0xB8);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.<>c));
                goto L_21E9630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.<>c);
            x20 = x0;
            x21 = MEM64(x0 + 0x10);
            x22 = MEM64(this.CargoPickerList + 0xB8);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.<>c));
            L_21E9630:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21E9698;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<MultiCargoPickerItem, CargoClass>));
                goto L_21E9654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<MultiCargoPickerItem, CargoClass>));
            L_21E9654:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21E9730;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerScreen.<>c.<OkButtonClick>b__11_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_21E9698:
            t2 = System.Linq.Enumerable.Select<object, object>(x22, x23);
            if (x21 == 0) {
                x0 = t2;
                goto L_21E9730;
            }
            System.Collections.Generic.List<object>.AddRange(x21, t2);
            if (this.Finished == 0) goto L_21E9730;
            goto L_21E971C;
            L_21E96EC:
            return;
            L_21E9700:
            if (this.Finished == 0) goto L_21E9730;
            L_21E971C:
            goto MEM64(this.Finished + 0x18); // indirect jump / switch
            L_21E9730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E9734 Offset: 0x21E9734
        private void CargoPickerList_SelectedItemChanged(ScrollList<MultiCargoPickerItem> sender, MultiCargoPickerItem oldItem, MultiCargoPickerItem newItem)
        {
            return;
        }

        // RVA: 0x21E9738 Offset: 0x21E9738
        protected override void update()
        {
            if ((*(0x3B0C587) & 1) != 0) {
                x19 = this;
                goto L_21E9764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MultiCargoPickerItem>.get_FirstSelectedItem()));
            *(0x3B0C587) = 1;
            L_21E9764:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_21E97AC;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.CargoPickerList);
            if (this.OkButton == 0) {
                x0 = t1;
                goto L_21E97AC;
            }
            UnityEngine.UI.Selectable.set_interactable(this.OkButton, (t1 != 0 ? 1 : 0)); // tail call
            return;
            L_21E97AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E97B0 Offset: 0x21E97B0
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.CargoPickerList == 0) {
                x0 = this.CargoPickerList;
                goto L_21E97DC;
            }
            goto MEM64(MEM64(this.CargoPickerList) + 0x1E8); // indirect jump / switch
            L_21E97DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E97E0 Offset: 0x21E97E0
        public void .ctor()
        {
            if ((*(0x3B0C588) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<MultiCargoPickerItem>));
                goto L_21E9820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MultiCargoPickerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MultiCargoPickerItem>));
            *(0x3B0C588) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<MultiCargoPickerItem>));
            L_21E9820:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E9864;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Items = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_21E9864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
