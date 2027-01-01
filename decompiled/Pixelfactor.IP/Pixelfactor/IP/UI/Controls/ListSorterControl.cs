// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 918
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class ListSorterControl : MonoBehaviour
    {
        // ---- Fields ----
        public SortOrderButton SortDirectionButton; // 0x18
        public TMP_Dropdown SortOptionsDropdown; // 0x20
        public ListSorter TargetListSorter; // 0x28

        // ---- Methods ----

        // RVA: 0x1EBA47C Offset: 0x1EBA47C
        private void Awake()
        {
            if ((*(0x3B0A7CE) & 1) != 0) {
                x19 = this;
                goto L_1EBA4E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ListSorterControl.SortDirectionToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ListSorterControl.SortDropdownValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<int>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A7CE) = 1;
            L_1EBA4E4:
            if (this.SortOptionsDropdown == 0) {
                x0 = this.SortOptionsDropdown;
                goto L_1EBA60C;
            }
            TMPro.TMP_Dropdown.ClearOptions(this.SortOptionsDropdown);
            if (this.TargetListSorter == 0) {
                x0 = this.TargetListSorter;
                goto L_1EBA60C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.TargetListSorter) + 0x198))(this.TargetListSorter, MEM64(MEM64(this.TargetListSorter) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (this.SortOptionsDropdown == 0) {
                x0 = t1;
                goto L_1EBA60C;
            }
            TMPro.TMP_Dropdown.AddOptions(this.SortOptionsDropdown, t1);
            if (this.SortDirectionButton == 0) {
                x0 = this.SortDirectionButton;
                goto L_1EBA60C;
            }
            t2 = Pixelfactor.IP.UI.Controls.SortOrderButton.get_Toggle(this.SortDirectionButton);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EBA60C;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EBA60C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ListSorterControl.SortDirectionToggleValueChanged()));
            if (MEM64(t2 + 0x110) == 0) goto L_1EBA60C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(t2 + 0x110), x0);
            if (this.TargetListSorter == 0) {
                x0 = this.TargetListSorter;
                goto L_1EBA60C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.TargetListSorter) + 0x178))(this.TargetListSorter, MEM64(MEM64(this.TargetListSorter) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.SortOptionsDropdown == 0) {
                x0 = t3;
                goto L_1EBA60C;
            }
            TMPro.TMP_Dropdown.set_value(this.SortOptionsDropdown, t3);
            if (this.SortOptionsDropdown == 0) goto L_1EBA60C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<int>));
            if (x0 == 0) goto L_1EBA60C;
            UnityEngine.Events.UnityAction<int>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ListSorterControl.SortDropdownValueChanged()));
            if (MEM64(this.SortOptionsDropdown + 0x138) == 0) goto L_1EBA60C;
            UnityEngine.Events.UnityEvent<int>.AddListener(MEM64(this.SortOptionsDropdown + 0x138), x0); // tail call
            return;
            L_1EBA60C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA684 Offset: 0x1EBA684
        private void SortDirectionToggleValueChanged(bool value)
        {
            if ((*(0x3B0A7CF) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EBA6B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7CF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EBA6B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetListSorter;
                goto L_1EBA6CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetListSorter;
            L_1EBA6CC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EBA714;
            if (this.SortDirectionButton == 0) {
                x0 = this.SortDirectionButton;
                goto L_1EBA720;
            }
            t2 = Pixelfactor.IP.UI.Controls.SortOrderButton.get_SortMode(this.SortDirectionButton);
            if (this.TargetListSorter == 0) {
                x0 = t2;
                goto L_1EBA720;
            }
            MEM32(this.TargetListSorter + 0x20) = t2;
            if (this.TargetListSorter == 0) {
                x0 = this.TargetListSorter;
                goto L_1EBA720;
            }
            goto MEM64(MEM64(this.TargetListSorter) + 0x1A8); // indirect jump / switch
            L_1EBA714:
            return;
            L_1EBA720:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA7B0 Offset: 0x1EBA7B0
        private void SortDropdownValueChanged(int value)
        {
            if ((*(0x3B0A7D0) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_1EBA80C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.ListSorterControl.SortDirectionToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.RemoveListener()));
            *(0x3B0A7D0) = 1;
            L_1EBA80C:
            if (((value >> 31) & 1) != 0) goto L_1EBA920;
            if (this.SortDirectionButton == 0) {
                x0 = this.SortDirectionButton;
                goto L_1EBA934;
            }
            t1 = Pixelfactor.IP.UI.Controls.SortOrderButton.get_Toggle(this.SortDirectionButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EBA934;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EBA934;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ListSorterControl.SortDirectionToggleValueChanged()));
            if (MEM64(t1 + 0x110) == 0) goto L_1EBA934;
            UnityEngine.Events.UnityEvent<bool>.RemoveListener(MEM64(t1 + 0x110), x0);
            if (this.SortDirectionButton == 0) goto L_1EBA934;
            if (MEM64(this.SortDirectionButton + 0x30) == 0) {
                x0 = MEM64(this.SortDirectionButton + 0x30);
                goto L_1EBA934;
            }
            UnityEngine.UI.Toggle.set_isOn(MEM64(this.SortDirectionButton + 0x30), 1);
            if (this.SortDirectionButton == 0) {
                x0 = this.SortDirectionButton;
                goto L_1EBA934;
            }
            t2 = Pixelfactor.IP.UI.Controls.SortOrderButton.get_Toggle(this.SortDirectionButton);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EBA934;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EBA934;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Controls.ListSorterControl.SortDirectionToggleValueChanged()));
            if (MEM64(t2 + 0x110) == 0) goto L_1EBA934;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(t2 + 0x110), x0);
            if (this.TargetListSorter == 0) {
                x0 = this.TargetListSorter;
                goto L_1EBA934;
            }
            MEM32(this.TargetListSorter + 0x20) = 1;
            t3 = INDIRECT_CALL(MEM64(MEM64(this.TargetListSorter) + 0x188))(this.TargetListSorter, value, MEM64(MEM64(this.TargetListSorter) + 0x190), x3, x4, x5, x6, x7);
            if (this.TargetListSorter == 0) {
                x0 = this.TargetListSorter;
                goto L_1EBA934;
            }
            goto MEM64(MEM64(this.TargetListSorter) + 0x1A8); // indirect jump / switch
            L_1EBA920:
            return;
            L_1EBA934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBA95C Offset: 0x1EBA95C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
