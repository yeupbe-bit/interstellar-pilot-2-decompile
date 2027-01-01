// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 159
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class JobBoardScreen : EngineScreen
    {
        // ---- Fields ----
        public Button AcceptMissionButton; // 0xB8
        public Text DescriptionLabel; // 0xC0
        public JobBoardList JobBoardList; // 0xC8
        public GameObject SelectedItemRoot; // 0xD0

        // ---- Methods ----

        // RVA: 0x1E76AF4 Offset: 0x1E76AF4
        protected override void awake()
        {
            if ((*(0x3B0A4C4) & 1) != 0) {
                x19 = this;
                goto L_1E76B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.JobBoardScreen.OnAcceptMissionButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.JobBoardScreen.OnJobBoardList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A4C4) = 1;
            L_1E76B54:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.AcceptMissionButton == 0) goto L_1E76C08;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E76C08;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.JobBoardScreen.OnAcceptMissionButton_Activated()));
            if (MEM64(this.AcceptMissionButton + 0xF8) == 0) goto L_1E76C08;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AcceptMissionButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<MissionSpec>));
            if (x0 == 0) goto L_1E76C08;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.JobBoardScreen.OnJobBoardList_SelectedItemChanged()));
            if (this.JobBoardList == 0) goto L_1E76C08;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.JobBoardList, x0); // tail call
            return;
            L_1E76C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E76C0C Offset: 0x1E76C0C
        protected override void update()
        {
            if ((*(0x3B0A4C5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E76C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A4C5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E76C40:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E76C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E76C60:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E76C8C;
            t1 = Pixelfactor.IP.UI.JobBoardScreen.AnyJobsInvalid(this);
            if ((t1 & 1) == 0) goto L_1E76C8C;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E76C8C:
            return;
        }

        // RVA: 0x1E76C98 Offset: 0x1E76C98
        private void RefreshWhenJobsInvalid()
        {
            t1 = Pixelfactor.IP.UI.JobBoardScreen.AnyJobsInvalid(this);
            if ((t1 & 1) == 0) goto L_1E76CB8;
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1E76CB8:
            return;
        }

        // RVA: 0x1E76CC0 Offset: 0x1E76CC0
        private bool AnyJobsInvalid()
        {
            if ((*(0x3B0A4C6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E76D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_ActiveItems()));
            *(0x3B0A4C6) = 1;
            L_1E76D30:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.JobBoardList == 0) goto L_1E76E40;
            if (MEM64(this.JobBoardList + 0x40) == 0) {
                x0 = MEM64(this.JobBoardList + 0x40);
                goto L_1E76E40;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.JobBoardList + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E76D84:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E76E08;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1E76DA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1E76DA8:
            t3 = UnityEngine.Object.op_Equality(this, 0);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1E76DFC;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1E76E3C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                goto L_1E76DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0x20);
            L_1E76DD4:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1E76DFC;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1E76D84;
            }
            x0 = t5;
            L_1E76DFC:
            x19 = 1;
            x20 = 5;
            goto L_1E76E10;
            L_1E76E08:
            x19 = 0;
            x20 = 6;
            L_1E76E10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1E76E1C:
            return ((x20 == 5 ? 1 : 0) & x19);
            L_1E76E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E76E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E76E5C;
            L_1E76E5C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1E76E90;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_1E76E98;
            }
            x19 = 0;
            x20 = MEM64(t6);
            goto L_1E76E1C;
            L_1E76E90:
            x20 = 0;
            goto L_1E76EA4;
            L_1E76E98:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1E76EA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1E76EBC;
            _Unwind_Resume(x19);
            L_1E76EBC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E76EC8 Offset: 0x1E76EC8
        protected override void refresh()
        {
            if ((*(0x3B0A4C7) & 1) != 0) {
                x19 = this;
                goto L_1E76F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
            *(0x3B0A4C7) = 1;
            L_1E76F0C:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.JobBoardList == 0) {
                x0 = this.JobBoardList;
                goto L_1E76FBC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.JobBoardList);
            Pixelfactor.IP.UI.JobBoardScreen.RefreshButtons(this);
            Pixelfactor.IP.UI.JobBoardScreen.RefreshDescription(this);
            if (this.SelectedItemRoot == 0) {
                x0 = this.SelectedItemRoot;
                goto L_1E76FBC;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.SelectedItemRoot);
            if (this.JobBoardList == 0) {
                x0 = t1;
                goto L_1E76FBC;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = t2;
                goto L_1E76F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = t2;
            L_1E76F90:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t3;
                goto L_1E76FBC;
            }
            UnityEngine.GameObject.SetActive(x19, (t3 & 1)); // tail call
            return;
            L_1E76FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E77208 Offset: 0x1E77208
        private void Engine_MissionSpecsChanged(EngineASX sender)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E77210 Offset: 0x1E77210
        private void OnJobBoardList_SelectedItemChanged(ScrollList<MissionSpec> sender, MissionSpec oldItem, MissionSpec newItem)
        {
            if ((*(0x3B0A4C8) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = oldItem;
                x20 = newItem;
                x21 = &slot(typeof(UnityEngine.Object));
                x3 = newItem;
                goto L_1E77258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
            *(0x3B0A4C8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E77258:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E77268;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E77268:
            t1 = UnityEngine.Object.op_Inequality(newItem, 0);
            if ((t1 & 1) == 0) goto L_1E77290;
            if (newItem == 0) {
                x0 = t1;
                goto L_1E77318;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(newItem) + 0x1F8))(newItem, MEM64(MEM64(newItem) + 0x200), x2, x3, x4, x5, x6, x7);
            L_1E77290:
            Pixelfactor.IP.UI.JobBoardScreen.RefreshButtons(this);
            Pixelfactor.IP.UI.JobBoardScreen.RefreshDescription(this);
            if (this.SelectedItemRoot == 0) {
                x0 = this.SelectedItemRoot;
                goto L_1E77318;
            }
            t3 = UnityEngine.GameObject.get_gameObject(this.SelectedItemRoot);
            if (this.JobBoardList == 0) {
                x0 = t3;
                goto L_1E77318;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                x20 = t4;
                goto L_1E772E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            x20 = t4;
            L_1E772E8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t5;
                goto L_1E77318;
            }
            UnityEngine.GameObject.SetActive(x19, (t5 & 1)); // tail call
            return;
            L_1E77318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E76FC0 Offset: 0x1E76FC0
        private void RefreshButtons()
        {
            if ((*(0x3B0A4C9) & 1) != 0) {
                x19 = this;
                goto L_1E76FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
            *(0x3B0A4C9) = 1;
            L_1E76FFC:
            if (this.AcceptMissionButton == 0) {
                x0 = this.AcceptMissionButton;
                goto L_1E770E0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.AcceptMissionButton);
            if (this.JobBoardList == 0) {
                x0 = t1;
                goto L_1E770E0;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
                goto L_1E7704C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = t2;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
            L_1E7704C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t3;
                goto L_1E770E0;
            }
            UnityEngine.GameObject.SetActive(x20, (t3 & 1));
            if (this.JobBoardList == 0) {
                x0 = this.JobBoardList;
                goto L_1E770E0;
            }
            t4 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            t5 = UnityEngine.Object.op_Inequality(t4, 0);
            if ((t5 & 1) == 0) {
                x20 = this.AcceptMissionButton;
                goto L_1E770BC;
            }
            if (this.JobBoardList == 0) {
                x0 = this.JobBoardList;
                goto L_1E770E0;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E770E0;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(t6) + 0x1A8))(t6, MEM64(MEM64(t6) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if (this.AcceptMissionButton != 0) {
                x0 = t7;
                x20 = this.AcceptMissionButton;
                goto L_1E770C4;
            }
            x0 = t7;
            goto L_1E770E0;
            L_1E770BC:
            if (x20 == 0) {
                x0 = 0;
                goto L_1E770E0;
            }
            x0 = 0;
            L_1E770C4:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1)); // tail call
            return;
            L_1E770E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E770E4 Offset: 0x1E770E4
        private void RefreshDescription()
        {
            if ((*(0x3B0A4CA) & 1) != 0) {
                x20 = this;
                goto L_1E7712C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0A4CA) = 1;
            L_1E7712C:
            if (this.JobBoardList == 0) {
                x0 = this.JobBoardList;
                goto L_1E77204;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.DescriptionLabel;
                x21 = t1;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
                goto L_1E77168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.DescriptionLabel;
            x21 = t1;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
            L_1E77168:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E771CC;
            }
            if (this.JobBoardList == 0) {
                x0 = this.JobBoardList;
                goto L_1E77204;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E77204;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x178))(t3, MEM64(MEM64(t3) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1E771CC;
            }
            if (this.JobBoardList == 0) {
                x0 = this.JobBoardList;
                goto L_1E77204;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E77204;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x1B8))(t5, MEM64(MEM64(t5) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (x19 != 0) goto L_1E771E4;
            x0 = t6;
            x1 = t6;
            goto L_1E77204;
            L_1E771CC:
            if (x19 == 0) {
                x1 = MEM64(MEM64(typeof(string) + 0xB8));
                goto L_1E77204;
            }
            L_1E771E4:
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1E77204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7731C Offset: 0x1E7731C
        private void OnAcceptMissionButton_Activated()
        {
            if ((*(0x3B0A4CB) & 1) != 0) {
                x19 = this;
                goto L_1E773B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Mission>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Mission, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.JobBoardScreen.<>c.<OnAcceptMissionButton_Activated>b__13_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Mission accepted - " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot accept anymore missions" /* string literal */);
            *(0x3B0A4CB) = 1;
            L_1E773B0:
            if (this.JobBoardList == 0) {
                x0 = this.JobBoardList;
                goto L_1E776F8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
                goto L_1E773E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionSpec>.get_FirstSelectedItem()));
            L_1E773E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E77674;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E776F8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_Missions(t3);
            if (MEM32(typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c) + 0xE0) != 0) {
                x20 = t4;
                x25 = &slot(typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c);
                goto L_1E77434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c));
            x20 = t4;
            x25 = &slot(typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.JobBoardScreen.<>c);
            L_1E77434:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1E774A0;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Mission, bool>));
                goto L_1E7745C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Mission, bool>));
            x8 = MEM64(x25);
            L_1E7745C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E776F8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.JobBoardScreen.<>c.<OnAcceptMissionButton_Activated>b__13_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1E774A0:
            t5 = System.Linq.Enumerable.Count<object>(x20, x21);
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E776F8;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E776F8;
            }
            if (t5 >= MEM32(t7 + 0x478)) goto L_1E77688;
            if (this.JobBoardList == 0) {
                x0 = this.JobBoardList;
                goto L_1E776F8;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.JobBoardList);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = t8;
                goto L_1E77510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = t8;
            L_1E77510:
            if (*(0x3B067FB) != 0) goto L_1E77530;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E77530:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E77544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E77544:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E776F8;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t9;
                goto L_1E776F8;
            }
            t10 = Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.CreateMission(x21, t9);
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SafeDestroy(x21);
            if (*(0x3B067FC) != 0) {
                x20 = t10;
                goto L_1E7759C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = t10;
            L_1E7759C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E776F8;
            if (x20 == 0) goto L_1E776F8;
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x208))(x20, MEM64(MEM64(x20) + 0x210), x2, x3, x4, x5, x6, x7);
            t12 = System.String.Concat("Mission accepted - " /* string literal */, t11);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = t12;
                goto L_1E776F8;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), t12, 0, x3);
            t13 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t13 == 0) {
                x0 = t13;
                goto L_1E776F8;
            }
            if (MEM64(t13 + 0x4B0) == 0) {
                x0 = t13;
                goto L_1E776F8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(t13 + 0x4B0) + 0x20);
                goto L_1E7762C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(t13 + 0x4B0) + 0x20);
            L_1E7762C:
            t14 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t14 & 1) == 0) goto L_1E7764C;
            Pixelfactor.IP.Engine.Mission.MakeActiveMission(x20);
            L_1E7764C:
            t15 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t15 == 0) {
                x0 = t15;
                goto L_1E776F8;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(t15, 0); // tail call
            return;
            L_1E77674:
            return;
            L_1E77688:
            if (*(0x3B067FC) != 0) goto L_1E776A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E776A8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1E776F8;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Cannot accept anymore missions" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_1E776F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E776FC Offset: 0x1E776FC
        public void .ctor()
        {
            MEM8(this + 0xB1) = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
