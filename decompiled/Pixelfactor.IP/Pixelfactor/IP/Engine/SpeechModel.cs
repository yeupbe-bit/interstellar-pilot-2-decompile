// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1140
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class SpeechModel : MonoBehaviour
    {
        // ---- Fields ----
        private SpeechModel.SpeechRequest activeRequest; // 0x18
        public float ChangeRequestDist; // 0x20
        public float DefaultSpeechRangeLower; // 0x24
        public float DefaultSpeechRangeUpper; // 0x28
        public GameObject DialogRoot; // 0x30
        public Text DialogSourcePilotLabel; // 0x38
        public Text DialogSourceLabel; // 0x40
        public Text DialogTextLabel; // 0x48
        public Button DismissDialogButton; // 0x50
        public HudScreen Hud; // 0x58
        public float MaxDelay; // 0x60
        public float MaxMsgDuration; // 0x64
        public int MessagesShownCount; // 0x68
        public float MinDelay; // 0x6C
        public float MinMsgDuration; // 0x70
        public float MsgTimePerChar; // 0x74
        public float MinRequestShowDuration; // 0x78
        private Dictionary<int, SpeechModel.SpeechRequest> pilotToRequestMap; // 0x80
        private List<SpeechModel.SpeechRequest> requests; // 0x88
        public GameObject SpeechIndicator; // 0x90
        private float timeLastDialogRemoved; // 0x98
        public Image ShipIcon; // 0xA0
        public bool UseAttitudeColors; // 0xA8

        // ---- Methods ----

        // RVA: 0x1F2E708 Offset: 0x1F2E708
        public bool get_IsShowingSpeech()
        {
            return (this.activeRequest != 0 ? 1 : 0);
        }

        // RVA: 0x1F2E718 Offset: 0x1F2E718
        public SpeechModel.SpeechRequest get_ActiveRequest()
        {
            return this.activeRequest;
        }

        // RVA: 0x1F2E720 Offset: 0x1F2E720
        public void set_ActiveRequest(SpeechModel.SpeechRequest value)
        {
            if ((*(0x3B0AC33) & 1) != 0) {
                x19 = this;
                x21 = value;
                goto L_1F2E750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC33) = 1;
            L_1F2E750:
            if (this.activeRequest == value) goto L_1F2E830;
            MEM64((this + 0x18)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value);
            if (MEM64((this + 0x18)) == 0) {
                x20 = (this + 0x18);
                goto L_1F2E7DC;
            }
            this.MessagesShownCount = (this.MessagesShownCount + 1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = MEM64(MEM64((this + 0x18)) + 0x18);
                goto L_1F2E7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x18);
            x21 = MEM64(MEM64((this + 0x18)) + 0x18);
            L_1F2E7A0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F2E7DC;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1F2E844;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.Hud);
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_1F2E844;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_1F2E844;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyDialogEventMsgShown(t2, MEM64(MEM64(x20) + 0x18));
            L_1F2E7DC:
            if (this.DismissDialogButton == 0) {
                x0 = this.DismissDialogButton;
                goto L_1F2E844;
            }
            t3 = UnityEngine.Component.get_gameObject(this.DismissDialogButton);
            if (MEM64(x20) == 0) {
                x0 = t3;
                goto L_1F2E83C;
            }
            if (t3 == 0) {
                x0 = t3;
                x1 = (MEM8(MEM64(x20) + 0x10) != 0 ? 1 : 0);
                goto L_1F2E844;
            }
            x0 = t3;
            x1 = (MEM8(MEM64(x20) + 0x10) != 0 ? 1 : 0);
            L_1F2E804:
            UnityEngine.GameObject.SetActive(x0, x1);
            Pixelfactor.IP.Engine.SpeechModel.UpdateDisplay(this);
            Pixelfactor.IP.Engine.SpeechModel.UpdateVisibility(this);
            if (this.activeRequest != 0) goto L_1F2E830;
            t4 = UnityEngine.Time.get_time();
            this.timeLastDialogRemoved = t4;
            L_1F2E830:
            return;
            L_1F2E83C:
            if (x0 != 0) {
                x1 = 0;
                goto L_1F2E804;
            }
            x1 = 0;
            L_1F2E844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2EA64 Offset: 0x1F2EA64
        public float get_TimeLastDialogRemoved()
        {
            return this;
        }

        // RVA: 0x1F2EA6C Offset: 0x1F2EA6C
        public List<SpeechModel.SpeechRequest> get_Requests()
        {
            return this.requests;
        }

        // RVA: 0x1F2EA74 Offset: 0x1F2EA74
        public void Start()
        {
            if ((*(0x3B0AC34) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F2EAC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.InGameMenuControllerUI.MenuChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SpeechModel.DismissDialogButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SpeechModel.InGameMenuController_MenuChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0AC34) = 1;
            L_1F2EAC4:
            if (this.DismissDialogButton == 0) goto L_1F2EB74;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F2EB74;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SpeechModel.DismissDialogButton_Activated()));
            if (MEM64(this.DismissDialogButton + 0xF8) == 0) goto L_1F2EB74;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DismissDialogButton + 0xF8), x0);
            if (this.Hud == 0) goto L_1F2EB74;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.InGameMenuControllerUI.MenuChangedHandler));
            if (x0 == 0) goto L_1F2EB74;
            Pixelfactor.IP.UI.InGameMenuControllerUI.MenuChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SpeechModel.InGameMenuController_MenuChanged()));
            if (MEM64(this.Hud + 0x1B0) == 0) goto L_1F2EB74;
            Pixelfactor.IP.UI.InGameMenuControllerUI.add_MenuChanged(MEM64(this.Hud + 0x1B0), x0);
            Pixelfactor.IP.Engine.SpeechModel.UpdateVisibility(this); // tail call
            return;
            L_1F2EB74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2EB78 Offset: 0x1F2EB78
        public void Update()
        {
            Pixelfactor.IP.Engine.SpeechModel.ExpireOldRequests(this);
            if (this.activeRequest == 0) {
                x19 = this;
                goto L_1F2EBB8;
            }
            if (MEM8(this.activeRequest + 0x21) != 0) goto L_1F2EBD0;
            t1 = UnityEngine.Time.get_time();
            if (this.activeRequest == 0) goto L_1F2EBD8;
            if ((t1 - MEM32(this.activeRequest + 0x28)) <= this.MinRequestShowDuration) goto L_1F2EBD0;
            L_1F2EBB8:
            t2 = Pixelfactor.IP.Engine.SpeechModel.SelectRequest(this);
            Pixelfactor.IP.Engine.SpeechModel.set_ActiveRequest(this, t2); // tail call
            return;
            L_1F2EBD0:
            return;
            L_1F2EBD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2ECB0 Offset: 0x1F2ECB0
        public void ClearRequests()
        {
            if ((*(0x3B0AC35) & 1) != 0) {
                x19 = this;
                goto L_1F2ECE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Item()));
            *(0x3B0AC35) = 1;
            L_1F2ECE8:
            if (this.requests == 0) {
                x0 = this.requests;
                goto L_1F2ED24;
            }
            x0 = this.requests;
            x20 = &slot(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Item()));
            L_1F2ECF8:
            if (MEM32(x0 + 0x18) <= 0) goto L_1F2ED28;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, 0);
            Pixelfactor.IP.Engine.SpeechModel.RemoveRequest(this, t1);
            if (this.requests != 0) {
                x0 = this.requests;
                goto L_1F2ECF8;
            }
            x0 = this.requests;
            L_1F2ED24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2ED28:
            return;
        }

        // RVA: 0x1F2EE30 Offset: 0x1F2EE30
        public string GetSourcePilotText(Person sourcePerson, Unit sourceUnit)
        {
            if ((*(0x3B0AC36) & 1) != 0) {
                x1 = sourcePerson;
                x2 = sourceUnit;
                x20 = sourceUnit;
                x21 = sourcePerson;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F2EE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Pilot" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B0AC36) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F2EE9C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F2EEAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F2EEAC:
            t1 = UnityEngine.Object.op_Inequality(sourcePerson, 0);
            if ((t1 & 1) == 0) {
                x22 = 0;
                goto L_1F2EFA4;
            }
            if (sourcePerson == 0) {
                x0 = t1;
                goto L_1F2EFF8;
            }
            t2 = System.String.IsNullOrWhiteSpace(MEM64(sourcePerson + 0xD0));
            t3 = System.String.IsNullOrWhiteSpace(MEM64(sourcePerson[((t2 & 1) != 0 ? 0xc8 : 0xd0)]));
            if ((t3 & 1) == 0) {
                x19 = MEM64(sourcePerson + 0x88);
                goto L_1F2EF48;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(sourcePerson + 0x88);
                goto L_1F2EF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(sourcePerson + 0x88);
            L_1F2EF08:
            t4 = UnityEngine.Object.op_Inequality(sourceUnit, 0);
            if ((t4 & 1) == 0) goto L_1F2EF60;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F2EF34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F2EF34:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(sourceUnit, 1);
            x0 = t5;
            goto L_1F2EF58;
            L_1F2EF48:
            t6 = Pixelfactor.IP.Engine.Person.GetNameAndRank(sourcePerson, 1, 1);
            x0 = t6;
            L_1F2EF58:
            x22 = x0;
            goto L_1F2EF6C;
            L_1F2EF60:
            x22 = "Pilot" /* string literal */;
            L_1F2EF6C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F2EF7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F2EF7C:
            t7 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t7 & 1) == 0) goto L_1F2EFA4;
            if (x19 == 0) {
                x0 = t7;
                goto L_1F2EFF8;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(x19);
            if ((t8 & 1) == 0) goto L_1F2EFB8;
            L_1F2EFA4:
            return x22;
            L_1F2EFB8:
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(x19);
            return System.String.Concat(x22, " (" /* string literal */, t9, ")" /* string literal */); // tail call
            L_1F2EFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2EFFC Offset: 0x1F2EFFC
        public SpeechModel.SpeechRequest AddRequest(Person sourcePerson, string message)
        {
            UnityEngine.Random.Range(0, sourcePerson);
            return Pixelfactor.IP.Engine.SpeechModel.AddRequest(this, sourcePerson, 0, message, x4); // tail call
        }

        // RVA: 0x1F2F088 Offset: 0x1F2F088
        public float GetRandomDelay()
        {
            return UnityEngine.Random.Range(0, x1); // tail call
        }

        // RVA: 0x1F2F03C Offset: 0x1F2F03C
        public SpeechModel.SpeechRequest AddRequest(Person source, string sourceStr, string message)
        {
            UnityEngine.Random.Range(0, source);
            return Pixelfactor.IP.Engine.SpeechModel.AddRequest(this, source, sourceStr, message, x4); // tail call
        }

        // RVA: 0x1F2F098 Offset: 0x1F2F098
        public SpeechModel.SpeechRequest AddRequest(Person sourcePerson, string sourceDescription, string message, float delay)
        {
            if ((*(0x3B0AC37) & 1) != 0) {
                f8 = f0;
                x1 = sourcePerson;
                x19 = this;
                x2 = sourceDescription;
                x20 = message;
                x22 = sourceDescription;
                x23 = sourcePerson;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = message;
                x4 = delay;
                goto L_1F2F124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SpeechModel.SpeechRequest));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AC37) = 1;
            f8 = f0;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F2F124:
            local_8 = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F2F138;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F2F138:
            t1 = UnityEngine.Object.op_Inequality(sourcePerson, 0);
            if ((t1 & 1) == 0) goto L_1F2F158;
            if (sourcePerson == 0) {
                x0 = t1;
                goto L_1F2F44C;
            }
            x21 = MEM32(sourcePerson + 0xBC);
            goto L_1F2F15C;
            L_1F2F158:
            x21 = -1;
            L_1F2F15C:
            local_8 = 0;
            if (this.pilotToRequestMap == 0) {
                x0 = this.pilotToRequestMap;
                goto L_1F2F44C;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.pilotToRequestMap, x21, (sp + 8));
            if ((t2 & 1) != 0) goto L_1F2F21C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SpeechModel.SpeechRequest));
            if (x0 == 0) goto L_1F2F44C;
            MEM16(x0 + 0x20) = 0x101;
            System.Object.ctor(x0);
            local_8 = x0;
            if (this.requests == 0) {
                x0 = this.requests;
                goto L_1F2F44C;
            }
            MEM32(this.requests + 0x1C) = (MEM32(this.requests + 0x1C) + 1);
            if (MEM64(this.requests + 0x10) == 0) {
                x0 = this.requests;
                goto L_1F2F44C;
            }
            if (MEM64(this.requests + 0x18) >= MEM32(MEM64(this.requests + 0x10) + 0x18)) {
                x0 = this.requests;
                x24 = x0;
                x9 = methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.Add());
                goto L_1F2F208;
            }
            MEM32(this.requests + 0x18) = (MEM64(this.requests + 0x18) + 1);
            MEM64((MEM64(this.requests + 0x10) + MEM64(this.requests + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.requests + 0x10) + MEM64(this.requests + 0x18)) + 0x20), x0);
            goto L_1F2F21C;
            L_1F2F208:
            System.Collections.Generic.List<object>.AddWithResize(x0, x24);
            L_1F2F21C:
            t3 = UnityEngine.Time.get_time();
            if (x24 == 0) goto L_1F2F44C;
            MEM32(x24 + 0x24) = t3;
            if (x0 == 0) goto L_1F2F44C;
            MEM64(x0 + 0x30) = sourcePerson;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), sourcePerson);
            if (x0 == 0) goto L_1F2F44C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(x0 + 0x30);
                goto L_1F2F260;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(x0 + 0x30);
            L_1F2F260:
            t4 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2F2D8;
            }
            if (sourcePerson == 0) {
                x0 = t4;
                goto L_1F2F44C;
            }
            if (x0 == 0) goto L_1F2F44C;
            MEM64(x0 + 0x38) = MEM64(sourcePerson + 0x68);
            IL2CPP_WRITE_BARRIER((x0 + 0x38), MEM64(sourcePerson + 0x68));
            if (x0 == 0) goto L_1F2F44C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(x0 + 0x38);
                goto L_1F2F2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(x0 + 0x38);
            L_1F2F2A8:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F2F2D8;
            }
            if (MEM64(sourcePerson + 0x68) == 0) {
                x0 = t5;
                goto L_1F2F44C;
            }
            if (x0 == 0) goto L_1F2F44C;
            MEM64(x0 + 0x40) = MEM64(MEM64(sourcePerson + 0x68) + 0xE0);
            IL2CPP_WRITE_BARRIER((x0 + 0x40), MEM64(MEM64(sourcePerson + 0x68) + 0xE0));
            L_1F2F2D8:
            if (x0 == 0) goto L_1F2F44C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x0 + 0x38);
                goto L_1F2F2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x0 + 0x38);
            L_1F2F2F4:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F2F350;
            }
            t7 = System.String.IsNullOrWhiteSpace(sourceDescription);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F2F350;
            }
            if (x0 == 0) {
                x0 = t7;
                goto L_1F2F44C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = MEM64(x0 + 0x38);
                goto L_1F2F33C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = MEM64(x0 + 0x38);
            L_1F2F33C:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x22, 0);
            x0 = t8;
            x22 = t8;
            L_1F2F350:
            if (x23 == 0) goto L_1F2F44C;
            t9 = Pixelfactor.IP.Engine.SpeechModel.GetSourcePilotText(x0, MEM64(x23 + 0x30), MEM64(x23 + 0x38));
            MEM64(x23 + 0x58) = t9;
            IL2CPP_WRITE_BARRIER((x23 + 0x58), t9);
            if (x0 == 0) goto L_1F2F44C;
            MEM64(x0 + 0x60) = x22;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), x22);
            if (x0 == 0) goto L_1F2F44C;
            MEM64(x0 + 0x68) = message;
            IL2CPP_WRITE_BARRIER((x0 + 0x68), message);
            t10 = UnityEngine.Time.get_time();
            if (message == 0) goto L_1F2F44C;
            if (MEM64(message + 0x60) == 0) {
                f0 = t10;
                f1 = this.MsgTimePerChar;
                goto L_1F2F3C8;
            }
            if (x22 != 0) {
                f0 = t10;
                f1 = this.MsgTimePerChar;
                f2 = (float)(MEM32(MEM64(message + 0x60) + 0x10));
                goto L_1F2F3D0;
            }
            goto L_1F2F44C;
            L_1F2F3C8:
            if (x22 == 0) goto L_1F2F44C;
            f2 = 0;
            L_1F2F3D0:
            MEM32(x22 + 0x70) = ((f0 + f8) + ((f1 * f2) >= 0 ? ((f1 * f2) > this.MaxMsgDuration ? this.MaxMsgDuration : (f1 * f2)) : this.MinMsgDuration));
            t11 = UnityEngine.Time.get_time();
            MEM32(message + 0x28) = (t11 + f8);
            if (this.pilotToRequestMap == 0) {
                x0 = this.pilotToRequestMap;
                goto L_1F2F44C;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.pilotToRequestMap, x21, x0);
            Pixelfactor.IP.Engine.SpeechModel.UpdateVisibility(this);
            return x0;
            L_1F2F44C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2F460 Offset: 0x1F2F460
        public SpeechModel.SpeechRequest GetRequestFromPilot(Person pilot)
        {
            if ((*(0x3B0AC38) & 1) != 0) {
                x0 = this;
                x1 = pilot;
                x19 = pilot;
                x20 = this;
                goto L_1F2F494;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>.TryGetValue()));
            *(0x3B0AC38) = 1;
            L_1F2F494:
            local_8 = 0;
            if (pilot == 0) goto L_1F2F4D8;
            if (this.pilotToRequestMap == 0) {
                x0 = this.pilotToRequestMap;
                goto L_1F2F4D8;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.pilotToRequestMap, MEM32(pilot + 0xBC), (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1F2F4D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2F4DC Offset: 0x1F2F4DC
        public void RemoveRequestsFromPilot(Person pilot)
        {
            if ((*(0x3B0AC39) & 1) != 0) {
                x0 = this;
                x1 = pilot;
                x19 = this;
                x20 = pilot;
                goto L_1F2F510;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>.TryGetValue()));
            *(0x3B0AC39) = 1;
            L_1F2F510:
            local_8 = 0;
            if (pilot == 0) goto L_1F2F558;
            if (this.pilotToRequestMap == 0) {
                x0 = this.pilotToRequestMap;
                goto L_1F2F558;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.pilotToRequestMap, MEM32(pilot + 0xBC), (sp + 8));
            if ((t1 & 1) == 0) goto L_1F2F548;
            Pixelfactor.IP.Engine.SpeechModel.RemoveRequest(this, 0);
            L_1F2F548:
            return;
            L_1F2F558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2F55C Offset: 0x1F2F55C
        public void RemoveRequestsFromPilotInPast(Person pilot)
        {
            if ((*(0x3B0AC3A) & 1) != 0) {
                x0 = this;
                x1 = pilot;
                x19 = this;
                x20 = pilot;
                goto L_1F2F590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>.TryGetValue()));
            *(0x3B0AC3A) = 1;
            L_1F2F590:
            local_8 = 0;
            if (pilot == 0) goto L_1F2F5F4;
            if (this.pilotToRequestMap == 0) {
                x0 = this.pilotToRequestMap;
                goto L_1F2F5F4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.pilotToRequestMap, MEM32(pilot + 0xBC), (sp + 8));
            if ((t1 & 1) == 0) goto L_1F2F5E4;
            if (0 == 0) {
                x0 = t1;
                goto L_1F2F5F4;
            }
            t2 = UnityEngine.Time.get_time();
            if (*(0x24) >= 0) goto L_1F2F5E4;
            Pixelfactor.IP.Engine.SpeechModel.RemoveRequest(this, 0);
            L_1F2F5E4:
            return;
            L_1F2F5F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21BB4 Offset: 0x1F21BB4
        public void RemoveRequestsFromPilotWhereNotDeathMessage(Person pilot)
        {
            if ((*(0x3B0AC3B) & 1) != 0) {
                x0 = this;
                x1 = pilot;
                x19 = this;
                x20 = pilot;
                goto L_1F21C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC3B) = 1;
            L_1F21C00:
            local_8 = 0;
            if (pilot == 0) goto L_1F21CE4;
            if (this.pilotToRequestMap == 0) {
                x0 = this.pilotToRequestMap;
                goto L_1F21CE4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.pilotToRequestMap, MEM32(pilot + 0xBC), (sp + 8));
            if ((t1 & 1) == 0) goto L_1F21CD4;
            if (0 == 0) {
                x0 = t1;
                goto L_1F21CE4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = *(0x18);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F21C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = *(0x18);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F21C50:
            if (*(0x3B067FB) != 0) goto L_1F21C70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F21C70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F21C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F21C84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F21CE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_1F21CE4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0x50);
                goto L_1F21CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0x50);
            L_1F21CB4:
            t2 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t2 & 1) == 0) goto L_1F21CD4;
            Pixelfactor.IP.Engine.SpeechModel.RemoveRequest(this, 0);
            L_1F21CD4:
            return;
            L_1F21CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2F5F8 Offset: 0x1F2F5F8
        private void DismissDialogButton_Activated()
        {
            if (this.activeRequest == 0) goto L_1F2F604;
            Pixelfactor.IP.Engine.SpeechModel.RemoveRequest(this, this.activeRequest); // tail call
            return;
            L_1F2F604:
            return;
        }

        // RVA: 0x1F2F608 Offset: 0x1F2F608
        private void InGameMenuController_MenuChanged(InGameMenuControllerUI sender, InGameMenuBase oldMenu)
        {
            Pixelfactor.IP.Engine.SpeechModel.UpdateVisibility(this); // tail call
            return;
        }

        // RVA: 0x1F2EA0C Offset: 0x1F2EA0C
        private void UpdateVisibility()
        {
            if (this.DialogRoot == 0) {
                x0 = this.DialogRoot;
                goto L_1F2EA60;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.DialogRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F2EA60;
            }
            UnityEngine.GameObject.SetActive(t1, (this.activeRequest != 0 ? 1 : 0));
            if (this.SpeechIndicator == 0) {
                x0 = this.SpeechIndicator;
                goto L_1F2EA60;
            }
            t2 = UnityEngine.GameObject.get_gameObject(this.SpeechIndicator);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F2EA60;
            }
            UnityEngine.GameObject.SetActive(t2, 0); // tail call
            return;
            L_1F2EA60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2EC94 Offset: 0x1F2EC94
        private void SelectBestRequest()
        {
            t1 = Pixelfactor.IP.Engine.SpeechModel.SelectRequest(this);
            Pixelfactor.IP.Engine.SpeechModel.set_ActiveRequest(this, t1); // tail call
            return;
        }

        // RVA: 0x1F2EBDC Offset: 0x1F2EBDC
        private void ExpireOldRequests()
        {
            if ((*(0x3B0AC3C) & 1) != 0) {
                x19 = this;
                goto L_1F2EC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Item()));
            *(0x3B0AC3C) = 1;
            L_1F2EC18:
            if (this.requests == 0) {
                x0 = this.requests;
                goto L_1F2EC80;
            }
            x0 = this.requests;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Item()));
            L_1F2EC2C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F2EC84;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F2EC80;
            }
            if (MEM8(t1 + 0x20) == 0) goto L_1F2EC74;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= MEM32(t1 + 0x70)) goto L_1F2EC74;
            Pixelfactor.IP.Engine.SpeechModel.RemoveRequest(this, t1);
            L_1F2EC74:
            if (this.requests != 0) {
                x0 = this.requests;
                x20 = (x20 + 1);
                goto L_1F2EC2C;
            }
            x0 = this.requests;
            L_1F2EC80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2EC84:
            return;
        }

        // RVA: 0x1F2F60C Offset: 0x1F2F60C
        private SpeechModel.SpeechRequest SelectRequest()
        {
            if ((*(0x3B0AC3D) & 1) != 0) {
                x19 = this;
                goto L_1F2F64C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Item()));
            *(0x3B0AC3D) = 1;
            L_1F2F64C:
            if (this.activeRequest == 0) goto L_1F2F680;
            t1 = Pixelfactor.IP.Engine.SpeechModel.SpeechRequest.IsValid(this.activeRequest);
            if ((t1 & 1) == 0) goto L_1F2F680;
            if (this.activeRequest == 0) {
                x0 = this.activeRequest;
                goto L_1F2F730;
            }
            t2 = Pixelfactor.IP.Engine.SpeechModel.SpeechRequest.GetDistanceFromSource(this.activeRequest, this.Hud);
            if (t2 >= 0) goto L_1F2F680;
            f0 = t2;
            x20 = this.activeRequest;
            goto L_1F2F68C;
            L_1F2F680:
            f0 = 0x7f7fffff;
            x20 = 0;
            L_1F2F68C:
            if (this.requests == 0) {
                x0 = this.requests;
                goto L_1F2F730;
            }
            f8 = (f0 * this.ChangeRequestDist);
            x0 = this.requests;
            x21 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.get_Item()));
            L_1F2F6A8:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F2F738;
            t3 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t3 == this.activeRequest) goto L_1F2F724;
            if (t3 == 0) {
                x0 = t3;
                x22 = t3;
                goto L_1F2F730;
            }
            t4 = UnityEngine.Time.get_time();
            if (t4 <= MEM32(t3 + 0x28)) {
                x22 = t3;
                goto L_1F2F724;
            }
            t5 = Pixelfactor.IP.Engine.SpeechModel.SpeechRequest.IsValid(t3);
            if ((t5 & 1) == 0) {
                x22 = t3;
                goto L_1F2F724;
            }
            if (MEM8(t3 + 0x21) != 0) {
                x22 = t3;
                goto L_1F2F734;
            }
            t6 = Pixelfactor.IP.Engine.SpeechModel.SpeechRequest.GetDistanceFromSource(t3, this.Hud);
            if (t6 >= 0) {
                x22 = t3;
                goto L_1F2F724;
            }
            f8 = t6;
            x20 = t3;
            x22 = t3;
            L_1F2F724:
            if (this.requests != 0) {
                x0 = this.requests;
                x21 = (x21 + 1);
                goto L_1F2F6A8;
            }
            x0 = this.requests;
            L_1F2F730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2F734:
            x20 = x22;
            L_1F2F738:
            return x20;
        }

        // RVA: 0x1F2ED34 Offset: 0x1F2ED34
        private void RemoveRequest(SpeechModel.SpeechRequest s)
        {
            if ((*(0x3B0AC3E) & 1) != 0) {
                x0 = this;
                x1 = s;
                x19 = this;
                x20 = s;
                goto L_1F2ED7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC3E) = 1;
            L_1F2ED7C:
            if (s == 0) goto L_1F2EE2C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(s + 0x30);
                goto L_1F2ED9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(s + 0x30);
            L_1F2ED9C:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.pilotToRequestMap;
                goto L_1F2EDC0;
            }
            if (this.pilotToRequestMap == 0) {
                x0 = t1;
                goto L_1F2EE2C;
            }
            x1 = -1;
            x8 = this.pilotToRequestMap;
            goto L_1F2EDD0;
            L_1F2EDC0:
            if (MEM64(s + 0x30) == 0) goto L_1F2EE2C;
            if (x8 == 0) goto L_1F2EE2C;
            x1 = MEM32(MEM64(s + 0x30) + 0xBC);
            L_1F2EDD0:
            System.Collections.Generic.Dictionary<int, object>.Remove(x8, x1);
            if (this.requests == 0) {
                x0 = this.requests;
                goto L_1F2EE2C;
            }
            System.Collections.Generic.List<object>.Remove(this.requests, s);
            if (s == this.activeRequest) goto L_1F2EE18;
            return;
            L_1F2EE18:
            Pixelfactor.IP.Engine.SpeechModel.set_ActiveRequest(this, 0); // tail call
            return;
            L_1F2EE2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E848 Offset: 0x1F2E848
        private void UpdateDisplay()
        {
            if (this.activeRequest == 0) {
                x19 = this;
                goto L_1F2E9AC;
            }
            if (this.DialogSourcePilotLabel == 0) {
                x0 = this.DialogSourcePilotLabel;
                goto L_1F2EA08;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.DialogSourcePilotLabel) + 0x5E8))(this.DialogSourcePilotLabel, MEM64(this.activeRequest + 0x58), MEM64(MEM64(this.DialogSourcePilotLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.activeRequest == 0) {
                x0 = t1;
                goto L_1F2EA08;
            }
            if (this.DialogSourceLabel == 0) {
                x0 = this.DialogSourceLabel;
                goto L_1F2EA08;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.DialogSourceLabel) + 0x5E8))(this.DialogSourceLabel, MEM64(this.activeRequest + 0x60), MEM64(MEM64(this.DialogSourceLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.activeRequest == 0) {
                x0 = t2;
                goto L_1F2EA08;
            }
            if (this.DialogTextLabel == 0) {
                x0 = this.DialogTextLabel;
                goto L_1F2EA08;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.DialogTextLabel) + 0x5E8))(this.DialogTextLabel, MEM64(this.activeRequest + 0x68), MEM64(MEM64(this.DialogTextLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.UseAttitudeColors == 0) {
                x0 = t3;
                goto L_1F2E974;
            }
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1F2EA08;
            }
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.Hud);
            if (this.activeRequest == 0) {
                x0 = t4;
                goto L_1F2EA08;
            }
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_1F2EA08;
            }
            t5 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.Hud);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F2EA08;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t5);
            if (t4 == 0) {
                x0 = t6;
                goto L_1F2EA08;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(t4, MEM64(this.activeRequest + 0x48), t6);
            if (this.DialogSourceLabel == 0) {
                x0 = this.DialogSourceLabel;
                goto L_1F2EA08;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.DialogSourceLabel) + 0x2A8))(this.DialogSourceLabel, MEM64(MEM64(this.DialogSourceLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.DialogSourcePilotLabel == 0) {
                x0 = this.DialogSourcePilotLabel;
                goto L_1F2EA08;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.DialogSourcePilotLabel) + 0x2A8))(this.DialogSourcePilotLabel, MEM64(MEM64(this.DialogSourcePilotLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            L_1F2E974:
            if (this.activeRequest == 0) goto L_1F2EA08;
            t9 = Pixelfactor.IP.Engine.SpeechModel.GetShipSprite(x0, MEM64(this.activeRequest + 0x40));
            if (this.ShipIcon == 0) {
                x0 = t9;
                goto L_1F2EA08;
            }
            UnityEngine.UI.Image.set_sprite(this.ShipIcon, t9); // tail call
            return;
            L_1F2E9AC:
            if (MEM64(x19 + 0xA0) == 0) {
                x0 = MEM64(x19 + 0xA0);
                goto L_1F2EA08;
            }
            UnityEngine.UI.Image.set_sprite(MEM64(x19 + 0xA0), 0);
            if (MEM64(x19 + 0x40) == 0) {
                x0 = MEM64(x19 + 0x40);
                goto L_1F2EA08;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x40)) + 0x5E8))(MEM64(x19 + 0x40), 0, MEM64(MEM64(MEM64(x19 + 0x40)) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x48) == 0) {
                x0 = MEM64(x19 + 0x48);
                goto L_1F2EA08;
            }
            goto MEM64(MEM64(MEM64(x19 + 0x48)) + 0x5E8); // indirect jump / switch
            L_1F2EA08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2F97C Offset: 0x1F2F97C
        private Sprite GetShipSprite(UnitClass sourceUnitClass)
        {
            if ((*(0x3B0AC3F) & 1) != 0) {
                x1 = sourceUnitClass;
                x19 = sourceUnitClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F2F9BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC3F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F2F9BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F2F9CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F2F9CC:
            t1 = UnityEngine.Object.op_Implicit(sourceUnitClass);
            if ((t1 & 1) == 0) goto L_1F2FA50;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F2F9F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2F9F4:
            if (*(0x3B067FB) != 0) goto L_1F2FA14;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F2FA14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2FA28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2FA28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F2FA60;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1F2FA60;
            }
            return Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), sourceUnitClass); // tail call
            L_1F2FA50:
            return 0;
            L_1F2FA60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2FA64 Offset: 0x1F2FA64
        public SpeechModel.SpeechRequest RequestSpeech(Person pilot, DialogEvent dialogEvent, CompiledDialogEventHandler eventHandler, float additionalDelay, Nullable<DialogRequestArguments> args)
        {
            if ((*(0x3B0AC40) & 1) != 0) {
                f8 = f0;
                x19 = dialogEvent;
                x2 = dialogEvent;
                x20 = pilot;
                x21 = this;
                x22 = args;
                x23 = additionalDelay;
                x24 = eventHandler;
                x3 = eventHandler;
                x4 = additionalDelay;
                x5 = args;
                goto L_1F2FAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AC40) = 1;
            f8 = f0;
            L_1F2FAC0:
            t1 = Pixelfactor.IP.Engine.SpeechModel.GetRequestFromPilot(this, pilot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F2FAD8;
            }
            x23 = 0;
            goto L_1F2FC28;
            L_1F2FAD8:
            t2 = Pixelfactor.IP.Engine.SpeechModel.GetMessage(x0, eventHandler, x23);
            if (this.Hud == 0) {
                x0 = t2;
                goto L_1F2FC44;
            }
            if (MEM64(this.Hud + 0x258) == 0) {
                x0 = t2;
                goto L_1F2FC44;
            }
            t3 = UnityEngine.Random.Range(0, x1);
            if (pilot == 0) goto L_1F2FC44;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f9 = t3;
                x22 = t2;
                x23 = MEM64(pilot + 0x68);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F2FB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f9 = t3;
            x22 = t2;
            x23 = MEM64(pilot + 0x68);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F2FB30:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) {
                x23 = 0;
                goto L_1F2FBC4;
            }
            if (MEM64(pilot + 0x68) == 0) {
                x0 = t4;
                goto L_1F2FC44;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(pilot + 0x68) + 0x88);
                goto L_1F2FB64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(pilot + 0x68) + 0x88);
            L_1F2FB64:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) {
                x23 = 0;
                goto L_1F2FBC4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x23 = MEM64(pilot + 0x68);
                goto L_1F2FB98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = MEM64(pilot + 0x68);
            L_1F2FB98:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x23, 0);
            t7 = Pixelfactor.IP.Engine.SpeechModel.AddRequest(this, pilot, t6, x22, x4);
            x23 = t7;
            L_1F2FBC4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F2FBD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F2FBD4:
            t8 = UnityEngine.Object.op_Inequality(pilot, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F2FC00;
            }
            if (x23 == 0) {
                x0 = t8;
                goto L_1F2FC44;
            }
            MEM64(x23 + 0x48) = MEM64(pilot + 0x88);
            IL2CPP_WRITE_BARRIER((x23 + 0x48), MEM64(pilot + 0x88));
            goto L_1F2FC04;
            L_1F2FC00:
            if (x23 == 0) goto L_1F2FC44;
            L_1F2FC04:
            MEM64(x23 + 0x18) = dialogEvent;
            IL2CPP_WRITE_BARRIER((x23 + 0x18), dialogEvent);
            if (MEM64((x23 + 0x18)) == 0) goto L_1F2FC44;
            MEM8(x23 + 0x50) = MEM8(MEM64((x23 + 0x18)) + 0x18);
            L_1F2FC28:
            return x23;
            L_1F2FC44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2FC48 Offset: 0x1F2FC48
        public string GetMessage(CompiledDialogEventHandler dialogEventHandler, Nullable<DialogRequestArguments> args)
        {
            local_28 = x3;
            local_30 = x24;
            local_20 = args;
            if ((*(0x3B0AC41) & 1) != 0) {
                x0 = this;
                x1 = dialogEventHandler;
                x19 = dialogEventHandler;
                x2 = args;
                x20 = args;
                goto L_1F2FCE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<string, string>>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<string, string>>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<string, string>>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<string, string>>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<DialogRequestArguments>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<DialogRequestArguments>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT("{" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("}" /* string literal */);
            *(0x3B0AC41) = 1;
            L_1F2FCE8:
            local_0 = f0;
            local_8 = f0;
            if (dialogEventHandler == 0) goto L_1F2FDE8;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(dialogEventHandler + 0x10));
            if (t1 == 0) {
                x19 = t1;
                goto L_1F2FDC8;
            }
            if ((args & 0xff) == 0) {
                x19 = t1;
                goto L_1F2FDC8;
            }
            t2 = System.Nullable<DialogRequestArguments>.get_Value((sp + 0x20));
            if (t2 == 0) {
                x19 = t1;
                goto L_1F2FDC8;
            }
            t3 = System.Nullable<DialogRequestArguments>.get_Value((sp + 0x20));
            if (t3 == 0) {
                x0 = t3;
                x19 = t1;
                goto L_1F2FDE8;
            }
            System.Collections.Generic.List<ValueTuple<object, object>>.GetEnumerator(t3);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<string, string>>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ValueTuple<string, string>>.MoveNext()));
            x23 = &slot("{" /* string literal */);
            x24 = &slot("}" /* string literal */);
            L_1F2FD78:
            t4 = System.Collections.Generic.List.Enumerator<ValueTuple<object, object>>.MoveNext(sp);
            if ((t4 & 1) == 0) {
                x19 = x0;
                goto L_1F2FDBC;
            }
            t5 = System.String.Concat(MEM64(x23), local_10, MEM64(x24));
            if (x0 == 0) {
                x0 = t5;
                x1 = t5;
                x19 = x0;
                goto L_1F2FDE4;
            }
            t6 = System.String.Replace(x0, t5, local_18);
            x0 = t6;
            goto L_1F2FD78;
            L_1F2FDBC:
            System.Collections.Generic.List.Enumerator<ValueTuple<object, object>>.Dispose(sp);
            L_1F2FDC8:
            return x19;
            L_1F2FDE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2FDE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2FDF8;
            L_1F2FDF8:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F2FE34;
            }
            t7 = __cxa_begin_catch(x0);
            __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<ValueTuple<object, object>>.Dispose(sp);
            if (MEM64(t7) == 0) goto L_1F2FDC8;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_1F2FE34:
            x21 = 0;
            goto L_1F2FE40;
            L_1F2FE40:
            System.Collections.Generic.List.Enumerator<ValueTuple<object, object>>.Dispose(sp);
            if (x21 != 0) goto L_1F2FE60;
            _Unwind_Resume(x20);
            L_1F2FE60:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2FE6C Offset: 0x1F2FE6C
        public void .ctor()
        {
            if ((*(0x3B0AC42) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>));
                goto L_1F2FEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpeechModel.SpeechRequest>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SpeechModel.SpeechRequest>));
            *(0x3B0AC42) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Dictionary<int, SpeechModel.SpeechRequest>));
            L_1F2FEC4:
            this.DefaultSpeechRangeUpper = 0x43fa0000;
            this.ChangeRequestDist = *(0x2B425B0);
            this.MaxDelay = *(0x2B425B8);
            this.MinDelay = *(0x2B425F0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F2FF74;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.pilotToRequestMap = x0;
            IL2CPP_WRITE_BARRIER((this + 0x80), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<SpeechModel.SpeechRequest>));
            if (x0 == 0) goto L_1F2FF74;
            System.Collections.Generic.List<object>.ctor(x0);
            this.requests = x0;
            IL2CPP_WRITE_BARRIER((this + 0x88), x0);
            this.UseAttitudeColors = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F2FF74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
