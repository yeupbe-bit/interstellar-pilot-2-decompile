// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ActiveMission
// TypeDefIndex: 873
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ActiveMission
{
    public class MissionOptionsController : MonoBehaviour
    {
        // ---- Fields ----
        private float lastMissionStateChangeTime; // 0x18
        public GameObject MissionOptionButtonsContainer; // 0x20
        public Button MissionOptionsButtonPrefab; // 0x28
        private Mission mission; // 0x30
        private List<MissionOption> currentOptions; // 0x38
        public Button CompleteMissionButton; // 0x40

        // ---- Methods ----

        // RVA: 0x1EACBB4 Offset: 0x1EACBB4
        public void Update()
        {
            if ((*(0x3B0A73D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EACBF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionOption>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A73D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EACBF4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.mission;
                goto L_1EACC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.mission;
            L_1EACC08:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1EACC4C;
            }
            if (this.mission == 0) {
                x0 = t1;
                goto L_1EACC7C;
            }
            if (MEM32(this.mission + 0x80) <= this.lastMissionStateChangeTime) goto L_1EACC70;
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.Refresh(this);
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.RefreshMissionStateChangeTime(this); // tail call
            return;
            L_1EACC4C:
            if (this.currentOptions == 0) goto L_1EACC7C;
            if (MEM32(this.currentOptions + 0x18) < 1) goto L_1EACC70;
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.Refresh(this); // tail call
            return;
            L_1EACC70:
            return;
            L_1EACC7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EACE9C Offset: 0x1EACE9C
        public void RefreshMissionStateChangeTime()
        {
            if ((*(0x3B0A73E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EACED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A73E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EACED0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.mission;
                goto L_1EACEE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.mission;
            L_1EACEE4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EACF08;
            if (this.mission == 0) {
                x0 = t1;
                goto L_1EACF14;
            }
            this.lastMissionStateChangeTime = MEM32(this.mission + 0x80);
            L_1EACF08:
            return;
            L_1EACF14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EACC80 Offset: 0x1EACC80
        public void Refresh()
        {
            if ((*(0x3B0A73F) & 1) != 0) {
                x19 = this;
                goto L_1EACCF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionOption>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionOption>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissionOption>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A73F) = 1;
            L_1EACCF0:
            if (this.MissionOptionButtonsContainer == 0) {
                x0 = this.MissionOptionButtonsContainer;
                goto L_1EACE80;
            }
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(this.MissionOptionButtonsContainer, 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EACE80;
            }
            if (MEM64(t1 + 0x18) < 1) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1EACDAC;
            }
            x0 = t1;
            x20 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = 0;
            x25 = (t1 + 0x20);
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_1EACD34:
            if (x24 >= x8) goto L_1EACE98;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x25[x24]);
                x22 = this.CompleteMissionButton;
                goto L_1EACD54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x25[x24]);
            x22 = this.CompleteMissionButton;
            L_1EACD54:
            t2 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EACD9C;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_1EACE80;
            }
            t3 = UnityEngine.Component.get_gameObject(x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t3;
                goto L_1EACD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t3;
            L_1EACD90:
            UnityEngine.Object.DestroyImmediate(x21);
            L_1EACD9C:
            if ((x24 + 1) < MEM32(x20 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1EACD34;
            }
            L_1EACDAC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.mission;
                goto L_1EACDC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.mission;
            L_1EACDC0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EACE84;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<MissionOption>));
            if (x0 == 0) goto L_1EACE80;
            System.Collections.Generic.List<MissionOption>.ctor(x0, 8);
            this.currentOptions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            if (MEM64((this + 0x38) - 0x8) == 0) {
                x0 = MEM64((this + 0x38) - 0x8);
                goto L_1EACE80;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64((this + 0x38) - 0x8)) + 0x228))(MEM64((this + 0x38) - 0x8), MEM64((this + 0x38)), MEM64(MEM64(MEM64((this + 0x38) - 0x8)) + 0x230), x3, x4, x5, x6, x7);
            if (MEM64((this + 0x38)) == 0) {
                x0 = MEM64((this + 0x38));
                goto L_1EACE80;
            }
            x0 = MEM64((this + 0x38));
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<MissionOption>.get_Item()));
            L_1EACE44:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1EACE84;
            t6 = System.Collections.Generic.List<MissionOption>.get_Item(x0, x20);
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.AddMissionOptionButton(this, t6);
            if (this.currentOptions != 0) {
                x0 = this.currentOptions;
                x20 = (x20 + 1);
                goto L_1EACE44;
            }
            x0 = this.currentOptions;
            L_1EACE80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EACE84:
            return;
            L_1EACE98:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1EACF18 Offset: 0x1EACF18
        private void AddMissionOptionButton(MissionOption missionOption)
        {
            if ((*(0x3B0A740) & 1) != 0) {
                x1 = missionOption;
                x20 = x2;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.<>c__DisplayClass9_0));
                x23 = missionOption;
                goto L_1EACF8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.<>c__DisplayClass9_0.<AddMissionOptionButton>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.<>c__DisplayClass9_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Button>()));
            *(0x3B0A740) = 1;
            x20 = x2;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.<>c__DisplayClass9_0));
            L_1EACF8C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EAD0FC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            MEM64(x0 + 0x18) = missionOption;
            MEM64((x0 + 0x18) + 0x8) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), 0);
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.MissionOptionsButtonPrefab, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EAD0FC;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (this.MissionOptionButtonsContainer == 0) {
                x0 = t2;
                goto L_1EAD0FC;
            }
            t3 = UnityEngine.GameObject.get_transform(this.MissionOptionButtonsContainer);
            if (t2 == 0) {
                x0 = t3;
                goto L_1EAD0FC;
            }
            UnityEngine.Transform.SetParent(t2, t3);
            t4 = UnityEngine.Component.GetComponentInChildren<object>(t1);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EAD0FC;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(t4) + 0x5E8))(t4, MEM64((x0 + 0x18)), MEM64(MEM64(t4) + 0x5F0), x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EAD0FC;
            UnityEngine.Events.UnityAction.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.<>c__DisplayClass9_0.<AddMissionOptionButton>b__0()));
            if (MEM64(t1 + 0xF8) == 0) goto L_1EAD0FC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(t1 + 0xF8), x0);
            t6 = UnityEngine.Component.get_transform(t1);
            if (*(0x3B07B17) != 0) {
                x0 = t6;
                x19 = t6;
                goto L_1EAD0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x19 = t6;
            L_1EAD0C4:
            if (x19 == 0) goto L_1EAD0FC;
            UnityEngine.Transform.set_localScale(x19, 0); // tail call
            return;
            L_1EAD0FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAD108 Offset: 0x1EAD108
        private void MissionOptionButtonActivated(MissionOption missionOption)
        {
            if (this.mission == 0) {
                x0 = this.mission;
                x1 = missionOption;
                goto L_1EAD130;
            }
            UnityEngine.Component.SendMessage(this.mission, x2);
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.Refresh(this); // tail call
            return;
            L_1EAD130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAD134 Offset: 0x1EAD134
        public Mission get_Mission()
        {
            return this.mission;
        }

        // RVA: 0x1EAD13C Offset: 0x1EAD13C
        public void set_Mission(Mission value)
        {
            if ((*(0x3B0A741) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1EAD178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A741) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1EAD178:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x30);
                x22 = this.mission;
                goto L_1EAD190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x30);
            x22 = this.mission;
            L_1EAD190:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1EAD1C8;
            this.mission = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            Pixelfactor.IP.UI.Screens.ActiveMission.MissionOptionsController.Refresh(this); // tail call
            return;
            L_1EAD1C8:
            return;
        }

        // RVA: 0x1EAD1D8 Offset: 0x1EAD1D8
        public void .ctor()
        {
            if ((*(0x3B0A742) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<MissionOption>));
                goto L_1EAD218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissionOption>));
            *(0x3B0A742) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<MissionOption>));
            L_1EAD218:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EAD25C;
            System.Collections.Generic.List<MissionOption>.ctor(x0);
            this.currentOptions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1EAD25C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
