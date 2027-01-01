// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1262
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DialogController : EngineScreen, ICommsController
    {
        // ---- Fields ----
        public Image ShipIconImage; // 0xB8
        public bool PositionCameraNearCommsHandler; // 0xC0
        private List<ICommsStage> stageHistoryFromCommsHandler; // 0xC8
        private ICommsStageOptionGroup optionGroupFilter; // 0xD0
        public float MaxDistanceForCameraMove; // 0xD8
        public bool AutoShowStageOptions; // 0xDC
        public float CameraMoveLerpRate; // 0xE0
        public float CameraRotateLerpRate; // 0xE4
        public float CameraSnapThreshold; // 0xE8
        public Button ConfirmButton; // 0xF0
        public GameObject ConfirmButtonRoot; // 0xF8
        public Text CurrentMessageLabel; // 0x100
        public DialogItemList DialogItemList; // 0x108
        public GameObject DialogOptionsRoot; // 0x110
        private ICommsStage commsStage; // 0x118
        private List<ICommsStageOption> stageOptions; // 0x120
        public Text FromMessageLabel; // 0x128
        public Text FromFactionLabel; // 0x130
        private bool hasMovedCameraIntoPosition; // 0x138
        private bool hasAttemptedToShowStageOptions; // 0x139
        private float lastRealTime; // 0x13C
        public GameObject MessagesRoot; // 0x140
        private DialogController.CommsStageShownHandler CommsStageShown; // 0x148
        private DialogController.CommsStageFinishedHandler CommsStageFinished; // 0x150

        // ---- Methods ----

        // RVA: 0x1F6D1E8 Offset: 0x1F6D1E8
        public void add_CommsStageShown(DialogController.CommsStageShownHandler value)
        {
            if ((*(0x3B0AED2) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F6D21C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageShownHandler));
            *(0x3B0AED2) = 1;
            L_1F6D21C:
            x20 = (this + 0x148);
            x21 = this.CommsStageShown;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageShownHandler));
            L_1F6D22C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F6D254;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F6D280;
            }
            x8 = t1;
            L_1F6D254:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F6D22C;
            }
            return;
            L_1F6D280:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F6D288 Offset: 0x1F6D288
        public void remove_CommsStageShown(DialogController.CommsStageShownHandler value)
        {
            if ((*(0x3B0AED3) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F6D2BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageShownHandler));
            *(0x3B0AED3) = 1;
            L_1F6D2BC:
            x20 = (this + 0x148);
            x21 = this.CommsStageShown;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageShownHandler));
            L_1F6D2CC:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F6D2F4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F6D320;
            }
            x8 = t1;
            L_1F6D2F4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F6D2CC;
            }
            return;
            L_1F6D320:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F6D328 Offset: 0x1F6D328
        public void add_CommsStageFinished(DialogController.CommsStageFinishedHandler value)
        {
            if ((*(0x3B0AED4) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F6D35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageFinishedHandler));
            *(0x3B0AED4) = 1;
            L_1F6D35C:
            x20 = (this + 0x150);
            x21 = this.CommsStageFinished;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageFinishedHandler));
            L_1F6D36C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F6D394;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F6D3C0;
            }
            x8 = t1;
            L_1F6D394:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F6D36C;
            }
            return;
            L_1F6D3C0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F6D3C8 Offset: 0x1F6D3C8
        public void remove_CommsStageFinished(DialogController.CommsStageFinishedHandler value)
        {
            if ((*(0x3B0AED5) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F6D3FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageFinishedHandler));
            *(0x3B0AED5) = 1;
            L_1F6D3FC:
            x20 = (this + 0x150);
            x21 = this.CommsStageFinished;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.DialogController.CommsStageFinishedHandler));
            L_1F6D40C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F6D434;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F6D460;
            }
            x8 = t1;
            L_1F6D434:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F6D40C;
            }
            return;
            L_1F6D460:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F6D468 Offset: 0x1F6D468
        public ICommsStage get_CommsStage()
        {
            return this.commsStage;
        }

        // RVA: 0x1F6D470 Offset: 0x1F6D470
        public void set_CommsStage(ICommsStage value)
        {
            if ((*(0x3B0AED6) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = 0x3b0a000;
                x20 = this;
                x22 = value;
                goto L_1F6D4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStage>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT("DialogController given stage without Handler" /* string literal */);
            *(0x3B0AED6) = 1;
            x19 = 0x3b0a000;
            L_1F6D4F0:
            if (this.commsStage == value) goto L_1F6D7D4;
            if (this.stageOptions == 0) goto L_1F6D938;
            MEM32(this.stageOptions + 0x18) = 0;
            MEM32(this.stageOptions + 0x1C) = (MEM32(this.stageOptions + 0x1C) + 1);
            if (MEM32(this.stageOptions + 0x18) < 1) {
                x19 = (this + 0x118);
                x2 = MEM32(this.stageOptions + 0x18);
                x21 = this.commsStage;
                goto L_1F6D52C;
            }
            System.Array.Clear(MEM64(this.stageOptions + 0x10), 0, MEM32(this.stageOptions + 0x18));
            x19 = (this + 0x118);
            x21 = this.commsStage;
            L_1F6D52C:
            this.optionGroupFilter = 0;
            MEM8((this + 0xD0) + 0x69) = 0;
            IL2CPP_WRITE_BARRIER((this + 0xD0), 0);
            MEM8((this + 0xD0) + 0x68) = 0;
            MEM64((this + 0xD0) + 0x48) = value;
            IL2CPP_WRITE_BARRIER(x19, value);
            if (MEM64((this + 0xD0) + 0x48) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
                goto L_1F6D5F8;
            }
            if (MEM16(MEM64(MEM64((this + 0xD0) + 0x48)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
                x22 = MEM64((this + 0xD0) + 0x48);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
                goto L_1F6D598;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
            x10 = (MEM64(MEM64(MEM64((this + 0xD0) + 0x48)) + 0xB0) + 8);
            x22 = MEM64((this + 0xD0) + 0x48);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            x8 = MEM64(MEM64((this + 0xD0) + 0x48));
            x9 = MEM16(MEM64(MEM64((this + 0xD0) + 0x48)) + 0x12A);
            L_1F6D580:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6D5A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6D580;
            }
            L_1F6D598:
            il2cpp_helper_0xB00148(x22);
            goto L_1F6D5B8;
            L_1F6D5A8:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1F6D5B8:
            t1 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 != 0) goto L_1F6D5F8;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("DialogController given stage without Handler" /* string literal */);
                goto L_1F6D5E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("DialogController given stage without Handler" /* string literal */);
            L_1F6D5E8:
            UnityEngine.Debug.LogError(MEM64(x22), this);
            L_1F6D5F8:
            Pixelfactor.IP.Engine.DialogController.RefreshFromMessageLabel(this);
            Pixelfactor.IP.Engine.DialogController.RefreshFromIconImage(this);
            if (x21 == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
                goto L_1F6D654;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
                goto L_1F6D644;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1F6D62C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6D65C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6D62C;
            }
            L_1F6D644:
            il2cpp_helper_0xB00148(x21);
            goto L_1F6D66C;
            L_1F6D654:
            x22 = 0;
            goto L_1F6D73C;
            L_1F6D65C:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1F6D66C:
            t2 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x22 = t2;
                goto L_1F6D6AC;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x22 = t2;
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1F6D694:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6D6BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6D694;
            }
            L_1F6D6AC:
            il2cpp_helper_0xB00148(x21);
            goto L_1F6D6CC;
            L_1F6D6BC:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_1F6D6CC:
            t3 = INDIRECT_CALL(MEM64(x0))(x21, 0, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (x22 == 0) goto L_1F6D73C;
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F6D710;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F6D6F8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6D720;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6D6F8;
            }
            L_1F6D710:
            il2cpp_helper_0xB00148(x22);
            goto L_1F6D730;
            L_1F6D720:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1F6D730:
            t4 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F6D73C:
            t5 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (x22 == t5) goto L_1F6D778;
            if (this.stageHistoryFromCommsHandler == 0) {
                x0 = t5;
                goto L_1F6D938;
            }
            MEM32(this.stageHistoryFromCommsHandler + 0x18) = 0;
            MEM32(this.stageHistoryFromCommsHandler + 0x1C) = (MEM32(this.stageHistoryFromCommsHandler + 0x1C) + 1);
            if (MEM32(this.stageHistoryFromCommsHandler + 0x18) < 1) {
                x2 = MEM32(this.stageHistoryFromCommsHandler + 0x18);
                goto L_1F6D778;
            }
            System.Array.Clear(MEM64(this.stageHistoryFromCommsHandler + 0x10), 0, MEM32(this.stageHistoryFromCommsHandler + 0x18));
            L_1F6D778:
            if (MEM64(x19) == 0) goto L_1F6D7D4;
            if (this.stageHistoryFromCommsHandler == 0) {
                x0 = this.stageHistoryFromCommsHandler;
                x1 = MEM64(x19);
                goto L_1F6D938;
            }
            MEM32(this.stageHistoryFromCommsHandler + 0x1C) = (MEM32(this.stageHistoryFromCommsHandler + 0x1C) + 1);
            if (MEM64(this.stageHistoryFromCommsHandler + 0x10) == 0) {
                x0 = this.stageHistoryFromCommsHandler;
                x1 = MEM64(x19);
                goto L_1F6D938;
            }
            if (MEM64(this.stageHistoryFromCommsHandler + 0x18) >= MEM32(MEM64(this.stageHistoryFromCommsHandler + 0x10) + 0x18)) {
                x0 = this.stageHistoryFromCommsHandler;
                x1 = MEM64(x19);
                x9 = methodof(System.Collections.Generic.List<ICommsStage>.Add());
                goto L_1F6D7E8;
            }
            MEM32(this.stageHistoryFromCommsHandler + 0x18) = (MEM64(this.stageHistoryFromCommsHandler + 0x18) + 1);
            MEM64((MEM64(this.stageHistoryFromCommsHandler + 0x10) + MEM64(this.stageHistoryFromCommsHandler + 0x18)) + 0x20) = MEM64(x19);
            IL2CPP_WRITE_BARRIER(((MEM64(this.stageHistoryFromCommsHandler + 0x10) + MEM64(this.stageHistoryFromCommsHandler + 0x18)) + 0x20), MEM64(x19));
            goto L_1F6D7F8;
            L_1F6D7D4:
            return;
            L_1F6D7E8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1F6D7F8:
            if (MEM64(x19) == 0) goto L_1F6D938;
            if (MEM16(MEM64(MEM64(x19)) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x20 = MEM64(x19);
                goto L_1F6D830;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(MEM64(x19)) + 0xB0) + 8);
            x20 = MEM64(x19);
            x8 = MEM64(MEM64(x19));
            x9 = MEM16(MEM64(MEM64(x19)) + 0x12A);
            L_1F6D818:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6D840;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6D818;
            }
            L_1F6D830:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6D850;
            L_1F6D840:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_1F6D850:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, 1, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM64(x19) == 0) {
                x0 = t6;
                goto L_1F6D938;
            }
            if (MEM16(MEM64(MEM64(x19)) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x19 = MEM64(x19);
                goto L_1F6D898;
            }
            x0 = t6;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(MEM64(x19)) + 0xB0) + 8);
            x19 = MEM64(x19);
            x8 = MEM64(MEM64(x19));
            x9 = MEM16(MEM64(MEM64(x19)) + 0x12A);
            L_1F6D880:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6D8A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6D880;
            }
            L_1F6D898:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6D8B8;
            L_1F6D8A8:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1F6D8B8:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F6D938;
            }
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x19 = t7;
                goto L_1F6D8FC;
            }
            x0 = t7;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x19 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_1F6D8E4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6D90C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6D8E4;
            }
            L_1F6D8FC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6D91C;
            L_1F6D90C:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_1F6D91C:
            goto MEM64(x0); // indirect jump / switch
            L_1F6D938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6DE84 Offset: 0x1F6DE84
        public ICommsHandler get_CommsHandler()
        {
            if ((*(0x3B0AED7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F6DEB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            *(0x3B0AED7) = 1;
            L_1F6DEB0:
            if (this.commsStage == 0) goto L_1F6DF00;
            if (MEM16(MEM64(this.commsStage) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
                x19 = this.commsStage;
                goto L_1F6DEF0;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
            x10 = (MEM64(MEM64(this.commsStage) + 0xB0) + 8);
            x19 = this.commsStage;
            x8 = MEM64(this.commsStage);
            x9 = MEM16(MEM64(this.commsStage) + 0x12A);
            L_1F6DED8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6DF10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6DED8;
            }
            L_1F6DEF0:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6DF20;
            L_1F6DF00:
            return 0;
            L_1F6DF10:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1F6DF20:
            goto MEM64(x0); // indirect jump / switch
        }

        // RVA: 0x1F6DF34 Offset: 0x1F6DF34
        public bool get_HasAttemptedToShowStageOptions()
        {
            return this.hasAttemptedToShowStageOptions;
        }

        // RVA: 0x1F6DF3C Offset: 0x1F6DF3C
        private bool CanShowStageOptions()
        {
            if ((*(0x3B0AED8) & 1) != 0) {
                x19 = this;
                goto L_1F6DF68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ICommsStageOption>()));
            *(0x3B0AED8) = 1;
            L_1F6DF68:
            if (this.stageOptions == 0) {
                x0 = this.stageOptions;
                goto L_1F6DF88;
            }
            t1 = System.Linq.Enumerable.Count<object>(this.stageOptions);
            x0 = (t1 > 0 ? 1 : 0);
            L_1F6DF88:
            return x0;
        }

        // RVA: 0x1F6DF94 Offset: 0x1F6DF94
        public void ConfirmCommsStage()
        {
            if (this.hasAttemptedToShowStageOptions != 0) {
                x19 = this;
                goto L_1F6DFC4;
            }
            t1 = Pixelfactor.IP.Engine.DialogController.CanShowStageOptions(this);
            if ((t1 & 1) == 0) goto L_1F6DFC4;
            this.hasAttemptedToShowStageOptions = 1;
            Pixelfactor.IP.Engine.DialogController.RefreshStageOptions(this); // tail call
            return;
            L_1F6DFC4:
            Pixelfactor.IP.Engine.DialogController.OnCommsStageConfirmed(this); // tail call
            return;
        }

        // RVA: 0x1F6DFD0 Offset: 0x1F6DFD0
        private void ShowStageOptions()
        {
            this.hasAttemptedToShowStageOptions = 1;
            Pixelfactor.IP.Engine.DialogController.RefreshStageOptions(this); // tail call
            return;
        }

        // RVA: 0x1F6E1E8 Offset: 0x1F6E1E8
        public void RefreshStageOptions()
        {
            t1 = Pixelfactor.IP.Engine.DialogController.GetStageOptionsToDisplay(this);
            if (this.DialogItemList == 0) {
                x0 = t1;
                goto L_1F6E21C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.DialogItemList) + 0x1E8))(this.DialogItemList, t1, MEM64(MEM64(this.DialogItemList) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.DialogController.RefreshConfirmButton(this); // tail call
            return;
            L_1F6E21C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6E220 Offset: 0x1F6E220
        private IEnumerable<ICommsStageOption> GetStageOptionsToDisplay()
        {
            if ((*(0x3B0AED9) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(System.Func<ICommsStageOption, bool>));
                goto L_1F6E330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionTargetGroup));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.DialogController.<GetStageOptionsToDisplay>b__41_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Distinct<ICommsStageOptionGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ICommsStageOption, ICommsStageOptionGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ICommsStageOption>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ICommsStageOption>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ICommsStageOption, ICommsStageOptionGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ICommsStageOption, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOptionGroup));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ICommsStageOptionGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ICommsStageOptionGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.DialogController.<>c.<GetStageOptionsToDisplay>b__41_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DialogController.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Nevermind" /* string literal */);
            *(0x3B0AED9) = 1;
            x21 = &slot(typeof(System.Func<ICommsStageOption, bool>));
            L_1F6E330:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x19 = this.stageOptions;
                goto L_1F6E7B0;
            }
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.DialogController.<GetStageOptionsToDisplay>b__41_0()));
            t1 = System.Linq.Enumerable.Where<object>(this.stageOptions, x0);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (this.optionGroupFilter == 0) {
                x19 = t2;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionTargetGroup));
                goto L_1F6E40C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionTargetGroup));
            if (x0 == 0) {
                x19 = t2;
                x21 = x0;
                x24 = &slot(methodof(System.Linq.Enumerable.ToList<ICommsStageOption>()));
                goto L_1F6E7B0;
            }
            Pixelfactor.IP.Engine.Comms.CommsStageOptionTargetGroup.ctor(x0);
            MEM64(x0 + 0x20) = "Nevermind" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Nevermind" /* string literal */);
            MEM64(x0 + 0x18) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), 0);
            MEM64(x0 + 0x28) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), 0);
            if (t2 == 0) {
                x19 = t2;
                x20 = x0;
                x21 = &slot("Nevermind" /* string literal */);
                x24 = &slot(methodof(System.Linq.Enumerable.ToList<ICommsStageOption>()));
                goto L_1F6E7B0;
            }
            System.Collections.Generic.List<object>.Insert(t2, 0, x0);
            x19 = t2;
            goto L_1F6E784;
            L_1F6E40C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.DialogController.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.DialogController.<>c);
                x20 = MEM64(x20 + 0x120);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.DialogController.<>c));
                goto L_1F6E42C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.DialogController.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.DialogController.<>c);
            x20 = MEM64(x20 + 0x120);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.DialogController.<>c));
            L_1F6E42C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F6E494;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ICommsStageOption, ICommsStageOptionGroup>));
                goto L_1F6E450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Func<ICommsStageOption, ICommsStageOptionGroup>));
            L_1F6E450:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F6E7B0;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.DialogController.<>c.<GetStageOptionsToDisplay>b__41_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1F6E494:
            t3 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t4 = System.Linq.Enumerable.Distinct<object>(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F6E7B0;
            }
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ICommsStageOptionGroup>);
                x20 = t4;
                goto L_1F6E4FC;
            }
            x0 = t4;
            x1 = typeof(System.Collections.Generic.IEnumerable<ICommsStageOptionGroup>);
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x20 = t4;
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_1F6E4E4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E50C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E4E4;
            }
            L_1F6E4FC:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6E518;
            L_1F6E50C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6E518:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x20 = t5;
                x24 = &slot(typeof(System.IDisposable));
                goto L_1F6E7B4;
            }
            x0 = t5;
            x20 = t5;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<ICommsStageOptionGroup>));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOptionGroup));
            x28 = &slot(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            L_1F6E554:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1F6E584;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F6E56C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E594;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E56C;
            }
            L_1F6E584:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6E5A0;
            L_1F6E594:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6E5A0:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F6E718;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1F6E5E0;
            }
            x0 = t6;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F6E5C8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E5F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E5C8;
            }
            L_1F6E5E0:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6E5FC;
            L_1F6E5F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6E5FC:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F6E554;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) {
                x21 = x0;
                goto L_1F6E7A4;
            }
            Pixelfactor.IP.Engine.Comms.CommsStageOptionTargetGroup.ctor(x0);
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                x1 = MEM64(x27);
                x21 = x0;
                x22 = t7;
                goto L_1F6E65C;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x21 = x0;
            x22 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_1F6E644:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E66C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E644;
            }
            L_1F6E65C:
            il2cpp_helper_0xB00148(x22);
            goto L_1F6E678;
            L_1F6E66C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6E678:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x20) = t8;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t8);
            MEM64(x21 + 0x18) = 0;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), 0);
            MEM64(x21 + 0x28) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x22);
            if (x19 == 0) goto L_1F6E7A8;
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_1F6E7AC;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x9 = MEM64(x28);
                goto L_1F6E6FC;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x21);
            goto L_1F6E554;
            L_1F6E6FC:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            goto L_1F6E554;
            L_1F6E718:
            if (x20 == 0) {
                x21 = 0;
                x22 = 3;
                goto L_1F6E77C;
            }
            x21 = 0;
            x22 = 3;
            L_1F6E724:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1F6E754;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F6E73C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E764;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E73C;
            }
            L_1F6E754:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6E770;
            L_1F6E764:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6E770:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F6E77C:
            if (x21 != 0) goto L_1F6E7B8;
            L_1F6E784:
            return x19;
            L_1F6E7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6E7A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6E7AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6E7B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6E7B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6E7B8:
            il2cpp_helper_0xAF5570(x21);
            goto L_1F6E7E4;
            L_1F6E7E4:
            if (x1 != 1) {
                x22 = x0;
                goto L_1F6E80C;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            if (x20 != 0) {
                x0 = t11;
                x21 = MEM64(t10);
                x22 = 0;
                goto L_1F6E724;
            }
            x21 = MEM64(t10);
            x22 = 0;
            goto L_1F6E77C;
            L_1F6E80C:
            if (x20 == 0) {
                x21 = 0;
                goto L_1F6E86C;
            }
            x21 = 0;
            L_1F6E814:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1F6E844;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F6E82C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E854;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E82C;
            }
            L_1F6E844:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6E860;
            L_1F6E854:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6E860:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F6E86C:
            if (x21 != 0) goto L_1F6E878;
            _Unwind_Resume(x22);
            L_1F6E878:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_1F6E814;
            }
            x22 = x0;
            goto L_1F6E86C;
        }

        // RVA: 0x1F6DCD8 Offset: 0x1F6DCD8
        private void RefreshFromIconImage()
        {
            if ((*(0x3B0AEDA) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x20 = this;
                goto L_1F6DD28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEDA) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_1F6DD28:
            t1 = Pixelfactor.IP.Engine.DialogController.GetCommsHandlerCurrentUnit(this);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F6DD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            L_1F6DD48:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F6DE14;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = this.ShipIconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F6DD78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = this.ShipIconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F6DD78:
            if (*(0x3B067FB) != 0) goto L_1F6DD98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F6DD98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F6DDAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F6DDAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F6DE80;
            t3 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F6DE80;
            }
            if (MEM16(MEM64(t3) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = t3;
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1F6DE04;
            }
            x0 = t3;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t3) + 0xB0) + 8);
            x20 = t3;
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
            x8 = MEM64(t3);
            x9 = MEM16(MEM64(t3) + 0x12A);
            L_1F6DDEC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6DE24;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6DDEC;
            }
            L_1F6DE04:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6DE34;
            L_1F6DE14:
            return;
            L_1F6DE24:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_1F6DE34:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F6DE80;
            }
            if (MEM64(t4 + 0x68) == 0) {
                x0 = t4;
                goto L_1F6DE80;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_1F6DE80;
            }
            t5 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(x21, MEM64(MEM64(t4 + 0x68) + 0xE0));
            if (x19 == 0) {
                x0 = t5;
                goto L_1F6DE80;
            }
            UnityEngine.UI.Image.set_sprite(x19, t5); // tail call
            return;
            L_1F6DE80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6E910 Offset: 0x1F6E910
        private Unit GetCommsHandlerCurrentUnit()
        {
            if ((*(0x3B0AEDB) & 1) != 0) {
                x19 = this;
                goto L_1F6E94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEDB) = 1;
            L_1F6E94C:
            t1 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6EA7C;
            }
            t2 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F6EA8C;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F6E9A8;
            }
            x0 = t2;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            x22 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_1F6E990:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E9B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E990;
            }
            L_1F6E9A8:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6E9C8;
            L_1F6E9B8:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_1F6E9C8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F6E9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_1F6E9EC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = 0;
                goto L_1F6EA7C;
            }
            t5 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F6EA8C;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = MEM64(x21);
                x19 = t5;
                goto L_1F6EA48;
            }
            x0 = t5;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x19 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_1F6EA30:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6EA58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6EA30;
            }
            L_1F6EA48:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6EA68;
            L_1F6EA58:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_1F6EA68:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F6EA8C;
            }
            x0 = MEM64(t6 + 0x68);
            L_1F6EA7C:
            return x0;
            L_1F6EA8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6D93C Offset: 0x1F6D93C
        private void RefreshFromMessageLabel()
        {
            if ((*(0x3B0AEDC) & 1) != 0) {
                x19 = this;
                goto L_1F6D990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEDC) = 1;
            L_1F6D990:
            if (this.commsStage == 0) goto L_1F6DA44;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F6D9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F6D9B0:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1F6D9D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1F6D9D0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F6D9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F6D9E4:
            t1 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6DCD4;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x21 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
                goto L_1F6DA34;
            }
            x0 = t1;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x21 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F6DA1C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6DA60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6DA1C;
            }
            L_1F6DA34:
            il2cpp_helper_0xB00148(x21);
            goto L_1F6DA70;
            L_1F6DA44:
            return;
            L_1F6DA60:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_1F6DA70:
            t2 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM8(x24 + 0x7FB) != 0) {
                x21 = t2;
                goto L_1F6DA9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x21 = t2;
            L_1F6DA9C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F6DAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F6DAB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F6DCD4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t3;
                goto L_1F6DCD4;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x20, x21, t3);
            t4 = Pixelfactor.IP.Engine.DialogController.GetFormattedCommsHandlerOwner(this);
            if (this.FromMessageLabel == 0) {
                x0 = t4;
                goto L_1F6DCD4;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.FromMessageLabel) + 0x5E8))(this.FromMessageLabel, t4, MEM64(MEM64(this.FromMessageLabel) + 0x5F0), x3, x4, x5, x6, x7);
            t6 = Pixelfactor.IP.Engine.DialogController.ShouldShowFactionText(this);
            if (this.FromFactionLabel == 0) {
                x0 = t6;
                goto L_1F6DCD4;
            }
            UnityEngine.Behaviour.set_enabled(this.FromFactionLabel, (t6 & 1));
            t7 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F6DCD4;
            }
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                x1 = MEM64(x22);
                x20 = t7;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F6DB7C;
            }
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            x0 = t7;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x20 = t7;
            x21 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_1F6DB64:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6DB8C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6DB64;
            }
            L_1F6DB7C:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6DB9C;
            L_1F6DB8C:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_1F6DB9C:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t8;
                goto L_1F6DBC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t8;
            L_1F6DBC0:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1F6DC94;
            if (this.FromFactionLabel == 0) {
                x0 = this.FromFactionLabel;
                goto L_1F6DCD4;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.FromFactionLabel) + 0x2A8))(this.FromFactionLabel, MEM64(MEM64(this.FromFactionLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            t11 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1F6DCD4;
            }
            if (MEM16(MEM64(t11) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x20 = this.FromFactionLabel;
                x21 = t11;
                goto L_1F6DC40;
            }
            x0 = t11;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(t11) + 0xB0) + 8);
            x20 = this.FromFactionLabel;
            x21 = t11;
            x8 = MEM64(t11);
            x9 = MEM16(MEM64(t11) + 0x12A);
            L_1F6DC28:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6DC50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6DC28;
            }
            L_1F6DC40:
            il2cpp_helper_0xB00148(x21);
            goto L_1F6DC60;
            L_1F6DC50:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_1F6DC60:
            t12 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t12 == 0) {
                x0 = t12;
                goto L_1F6DCD4;
            }
            t13 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(t12);
            if (x20 == 0) {
                x0 = t13;
                goto L_1F6DCD4;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t13, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            L_1F6DC94:
            if (this.FromMessageLabel == 0) {
                x0 = this.FromMessageLabel;
                goto L_1F6DCD4;
            }
            goto MEM64(MEM64(this.FromMessageLabel) + 0x2A8); // indirect jump / switch
            L_1F6DCD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6ECC4 Offset: 0x1F6ECC4
        private bool ShouldShowFactionText()
        {
            if ((*(0x3B0AEDD) & 1) != 0) {
                x19 = this;
                goto L_1F6ED00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEDD) = 1;
            L_1F6ED00:
            t1 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6EE40;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F6ED50;
            }
            x0 = t1;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            x22 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F6ED38:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6ED60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6ED38;
            }
            L_1F6ED50:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6ED70;
            L_1F6ED60:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_1F6ED70:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F6ED94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_1F6ED94:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F6EDF8;
            }
            t4 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F6EE40;
            }
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = MEM64(x21);
                x19 = t4;
                goto L_1F6EDE8;
            }
            x0 = t4;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x19 = t4;
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_1F6EDD0:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6EE00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6EDD0;
            }
            L_1F6EDE8:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6EE10;
            L_1F6EDF8:
            x8 = 0;
            goto L_1F6EE2C;
            L_1F6EE00:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_1F6EE10:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F6EE40;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(t5);
            x0 = t6;
            x8 = (t6 ^ 1);
            L_1F6EE2C:
            return (x8 & 1);
            L_1F6EE40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6EE44 Offset: 0x1F6EE44
        private void RefreshStageMessage()
        {
            if ((*(0x3B0AEDE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F6EE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            *(0x3B0AEDE) = 1;
            L_1F6EE7C:
            if (this.commsStage == 0) goto L_1F6EF80;
            if (MEM16(MEM64(this.commsStage) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
                x20 = this.commsStage;
                goto L_1F6EEBC;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
            x10 = (MEM64(MEM64(this.commsStage) + 0xB0) + 8);
            x20 = this.commsStage;
            x8 = MEM64(this.commsStage);
            x9 = MEM16(MEM64(this.commsStage) + 0x12A);
            L_1F6EEA4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6EECC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6EEA4;
            }
            L_1F6EEBC:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6EED8;
            L_1F6EECC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6EED8:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) goto L_1F6EF38;
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsMessage);
                x19 = this.CurrentMessageLabel;
                x20 = t1;
                goto L_1F6EF28;
            }
            x0 = t1;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsMessage);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = this.CurrentMessageLabel;
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F6EF10:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6EF44;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6EF10;
            }
            L_1F6EF28:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6EF50;
            L_1F6EF38:
            return;
            L_1F6EF44:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6EF50:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x19 == 0) {
                x0 = t2;
                goto L_1F6EF80;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1F6EF80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6EF84 Offset: 0x1F6EF84
        public void ShowStageMessagesAndOptions()
        {
            if ((*(0x3B0AEDF) & 1) != 0) {
                x19 = this;
                goto L_1F6EFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            *(0x3B0AEDF) = 1;
            L_1F6EFB0:
            if (this.commsStage == 0) goto L_1F6F010;
            Pixelfactor.IP.Engine.DialogController.RefreshStageMessage(this);
            if (this.commsStage == 0) goto L_1F6F0C0;
            if (MEM16(MEM64(this.commsStage) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
                x20 = this.commsStage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
                goto L_1F6F000;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
            x10 = (MEM64(MEM64(this.commsStage) + 0xB0) + 8);
            x20 = this.commsStage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            x8 = MEM64(this.commsStage);
            x9 = MEM16(MEM64(this.commsStage) + 0x12A);
            L_1F6EFE8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6F01C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6EFE8;
            }
            L_1F6F000:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6F028;
            L_1F6F010:
            return;
            L_1F6F01C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6F028:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (this.commsStage == 0) {
                x0 = t1;
                goto L_1F6F0C0;
            }
            if (MEM16(MEM64(this.commsStage) + 0x12A) == 0) {
                x1 = MEM64(x21);
                x20 = this.commsStage;
                goto L_1F6F06C;
            }
            x0 = t1;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(this.commsStage) + 0xB0) + 8);
            x20 = this.commsStage;
            x8 = MEM64(this.commsStage);
            x9 = MEM16(MEM64(this.commsStage) + 0x12A);
            L_1F6F054:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6F07C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6F054;
            }
            L_1F6F06C:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6F088;
            L_1F6F07C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6F088:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_1F6F0A0;
            if (this.AutoShowStageOptions == 0) goto L_1F6F0B0;
            L_1F6F0A0:
            this.hasAttemptedToShowStageOptions = 1;
            Pixelfactor.IP.Engine.DialogController.RefreshStageOptions(this);
            L_1F6F0B0:
            Pixelfactor.IP.Engine.DialogController.RefreshConfirmButton(this); // tail call
            return;
            L_1F6F0C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6E890 Offset: 0x1F6E890
        private void RefreshConfirmButton()
        {
            if ((*(0x3B0AEE0) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_1F6E8BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ICommsStageOption>()));
            *(0x3B0AEE0) = 1;
            L_1F6E8BC:
            if (this.hasAttemptedToShowStageOptions == 0) {
                x19 = this.ConfirmButtonRoot;
                goto L_1F6E8F0;
            }
            if (this.stageOptions == 0) {
                x0 = this.stageOptions;
                x19 = this.ConfirmButtonRoot;
                goto L_1F6E8F0;
            }
            t1 = System.Linq.Enumerable.Count<object>(this.stageOptions);
            if (this.ConfirmButtonRoot != 0) {
                x19 = this.ConfirmButtonRoot;
                goto L_1F6E8F8;
            }
            x0 = t1;
            x1 = (t1 == 0 ? 1 : 0);
            goto L_1F6E90C;
            L_1F6E8F0:
            if (x19 == 0) {
                x1 = 1;
                goto L_1F6E90C;
            }
            L_1F6E8F8:
            UnityEngine.GameObject.SetActive(x19, 1); // tail call
            return;
            L_1F6E90C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6F0C4 Offset: 0x1F6F0C4
        public void InitialiseCommsStage(ICommsStage newDialogStage)
        {
            if ((*(0x3B0AEE1) & 1) != 0) {
                x0 = this;
                x1 = newDialogStage;
                x19 = this;
                goto L_1F6F124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot StartDialog. Null dialog ref" /* string literal */);
            *(0x3B0AEE1) = 1;
            L_1F6F124:
            if (*(0x3B067FC) != 0) {
                x20 = this.commsStage;
                goto L_1F6F148;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = this.commsStage;
            L_1F6F148:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F6F440;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1F6F440;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateToScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this, 1);
            if (this.commsStage == 0) goto L_1F6F1EC;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6F440;
            }
            Pixelfactor.IP.Engine.EngineASX.TrySetCameraSpectatorEnabled(t1, 0);
            if (this.commsStage == 0) goto L_1F6F440;
            if (MEM16(MEM64(this.commsStage) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
                x21 = this.commsStage;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
                goto L_1F6F1DC;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
            x10 = (MEM64(MEM64(this.commsStage) + 0xB0) + 8);
            x21 = this.commsStage;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            x8 = MEM64(this.commsStage);
            x9 = MEM16(MEM64(this.commsStage) + 0x12A);
            L_1F6F1C4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6F228;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6F1C4;
            }
            L_1F6F1DC:
            il2cpp_helper_0xB00148(x21);
            goto L_1F6F238;
            L_1F6F1EC:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cannot StartDialog. Null dialog ref" /* string literal */);
                goto L_1F6F20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cannot StartDialog. Null dialog ref" /* string literal */);
            L_1F6F20C:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F6F228:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_1F6F238:
            t2 = INDIRECT_CALL(MEM64(x0))(x21, this, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (this.stageOptions == 0) {
                x0 = t2;
                goto L_1F6F440;
            }
            MEM32(this.stageOptions + 0x18) = 0;
            MEM32(this.stageOptions + 0x1C) = (MEM32(this.stageOptions + 0x1C) + 1);
            if (MEM32(this.stageOptions + 0x18) < 1) {
                x0 = t2;
                x2 = MEM32(this.stageOptions + 0x18);
                x21 = this.stageOptions;
                goto L_1F6F278;
            }
            System.Array.Clear(MEM64(this.stageOptions + 0x10), 0, MEM32(this.stageOptions + 0x18));
            x21 = this.stageOptions;
            L_1F6F278:
            if (this.commsStage == 0) goto L_1F6F440;
            if (MEM16(MEM64(this.commsStage) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x22 = this.commsStage;
                goto L_1F6F2B0;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(this.commsStage) + 0xB0) + 8);
            x22 = this.commsStage;
            x8 = MEM64(this.commsStage);
            x9 = MEM16(MEM64(this.commsStage) + 0x12A);
            L_1F6F298:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6F2C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6F298;
            }
            L_1F6F2B0:
            il2cpp_helper_0xB00148(x22);
            goto L_1F6F2D0;
            L_1F6F2C0:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_1F6F2D0:
            t3 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t3;
                goto L_1F6F440;
            }
            System.Collections.Generic.List<object>.AddRange(x21, t3);
            if (this.CommsStageShown == 0) goto L_1F6F318;
            t4 = INDIRECT_CALL(MEM64(this.CommsStageShown + 0x18))(MEM64(this.CommsStageShown + 0x40), this, this.commsStage, MEM64(this.CommsStageShown + 0x28), x4, x5, x6, x7);
            L_1F6F318:
            this.hasAttemptedToShowStageOptions = 0;
            t5 = UnityEngine.Component.get_gameObject(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F6F440;
            }
            UnityEngine.GameObject.SetActive(t5, 1);
            t6 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastRealTime = t6;
            if (x20 == 0) goto L_1F6F414;
            if (this.commsStage == 0) goto L_1F6F440;
            if (MEM16(MEM64(this.commsStage) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x21 = this.commsStage;
                goto L_1F6F380;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(this.commsStage) + 0xB0) + 8);
            x21 = this.commsStage;
            x8 = MEM64(this.commsStage);
            x9 = MEM16(MEM64(this.commsStage) + 0x12A);
            L_1F6F368:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6F390;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6F368;
            }
            L_1F6F380:
            il2cpp_helper_0xB00148(x21);
            goto L_1F6F3A0;
            L_1F6F390:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1F6F3A0:
            t7 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x21 = t7;
                goto L_1F6F3E0;
            }
            x0 = t7;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x21 = t7;
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F6F3C8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6F3F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6F3C8;
            }
            L_1F6F3E0:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6F400;
            L_1F6F3F0:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1F6F400:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 == t8) goto L_1F6F42C;
            L_1F6F414:
            this.hasMovedCameraIntoPosition = 0;
            Pixelfactor.IP.Engine.DialogController.HideMessages(this); // tail call
            return;
            L_1F6F42C:
            Pixelfactor.IP.Engine.DialogController.ShowStageMessagesAndOptions(this); // tail call
            return;
            L_1F6F440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6F460 Offset: 0x1F6F460
        private void HideMessages()
        {
            if (this.MessagesRoot == 0) {
                x0 = this.MessagesRoot;
                goto L_1F6F488;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.MessagesRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6F488;
            }
            UnityEngine.GameObject.SetActive(t1, 0); // tail call
            return;
            L_1F6F488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6F48C Offset: 0x1F6F48C
        protected override void start()
        {
            if ((*(0x3B0AEE2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<ICommsStageOption>));
                goto L_1F6F4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.DialogController.ConfirmCommsStage()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.DialogController.DialogItemList_ItemActivated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ICommsStageOption>.add_ToggleValueOn()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<ICommsStageOption>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0AEE2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<ICommsStageOption>));
            L_1F6F4F0:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F6F59C;
            Pixelfactor.IP.UI.ScrollList.ToggleValueOnHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.DialogController.DialogItemList_ItemActivated()));
            if (this.DialogItemList == 0) goto L_1F6F59C;
            Pixelfactor.IP.UI.ScrollList<object>.add_ToggleValueOn(this.DialogItemList, x0);
            if (this.ConfirmButton == 0) goto L_1F6F59C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F6F59C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.Engine.DialogController.ConfirmCommsStage()));
            if (MEM64(this.ConfirmButton + 0xF8) == 0) goto L_1F6F59C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ConfirmButton + 0xF8), x0); // tail call
            return;
            L_1F6F59C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6F5A0 Offset: 0x1F6F5A0
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.Engine.DialogController.RefreshDialogOptionsVisibility(this);
            if (this.commsStage == 0) goto L_1F6F5C8;
            if (this.hasMovedCameraIntoPosition == 0) {
                x19 = this;
                goto L_1F6F5D0;
            }
            L_1F6F5C8:
            return;
            L_1F6F5D0:
            Pixelfactor.IP.Engine.DialogController.OnPositionedCamera(this); // tail call
            return;
        }

        // RVA: 0x1F6F664 Offset: 0x1F6F664
        private bool TryGetCameraPositionForUnit(Unit unit, out Vector3 targetPosition, out Quaternion targetRotation)
        {
            if ((*(0x3B0AEE3) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = targetRotation;
                x2 = targetPosition;
                x20 = targetPosition;
                x21 = unit;
                x22 = this;
                x3 = targetRotation;
                goto L_1F6F6BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEE3) = 1;
            L_1F6F6BC:
            if (*(0x3B0666F) != 0) goto L_1F6F6DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F6F6DC:
            MEM64(targetPosition) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(targetPosition + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (*(0x3B06670) != 0) {
                x25 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F6F71C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x25 = &slot(typeof(UnityEngine.Vector3));
            L_1F6F71C:
            MEM64(targetRotation) = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            if (unit == 0) goto L_1F6F9F0;
            t1 = Pixelfactor.IP.Engine.Unit.GetRootUnit(unit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = t1;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F6F764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = t1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F6F764:
            if (*(0x3B067FB) != 0) goto L_1F6F784;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F6F784:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F6F798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F6F798:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F6F9F0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = t2;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1F6F7CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = t2;
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F6F7CC:
            t3 = UnityEngine.Object.op_Inequality(x23, x24);
            if ((t3 & 1) == 0) goto L_1F6F8C0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1F6F7F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1F6F7F0:
            t4 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t4 & 1) == 0) goto L_1F6F8C0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(unit + 0x70);
                goto L_1F6F818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(unit + 0x70);
            L_1F6F818:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) goto L_1F6F8C0;
            t6 = Pixelfactor.IP.Engine.DialogController.MoveCameraToTargetUnit(this, unit);
            if ((t6 & 1) == 0) goto L_1F6F8C0;
            if (MEM64(unit + 0x70) == 0) {
                x0 = t6;
                goto L_1F6F9F0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(MEM64(unit + 0x70) + 0x40);
                goto L_1F6F858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(MEM64(unit + 0x70) + 0x40);
            L_1F6F858:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_1F6F8E4;
            if (MEM64(unit + 0x70) == 0) {
                x0 = t7;
                goto L_1F6F9F0;
            }
            if (MEM64(MEM64(unit + 0x70) + 0x40) == 0) {
                x0 = MEM64(MEM64(unit + 0x70) + 0x40);
                goto L_1F6F9F0;
            }
            t8 = UnityEngine.GameObject.get_transform(MEM64(MEM64(unit + 0x70) + 0x40));
            if (t8 == 0) {
                x0 = t8;
                goto L_1F6F9F0;
            }
            t9 = UnityEngine.Transform.get_position(t8);
            MEM64(targetPosition) = f0;
            MEM64(targetPosition + 0x8) = f1;
            MEM32(targetPosition + 0x8) = f2;
            if (MEM64(unit + 0x70) == 0) {
                x0 = t9;
                goto L_1F6F9F0;
            }
            if (MEM64(MEM64(unit + 0x70) + 0x40) == 0) {
                x0 = MEM64(MEM64(unit + 0x70) + 0x40);
                goto L_1F6F9F0;
            }
            t10 = UnityEngine.GameObject.get_transform(MEM64(MEM64(unit + 0x70) + 0x40));
            if (t10 == 0) {
                x0 = t10;
                goto L_1F6F9F0;
            }
            UnityEngine.Transform.get_rotation(t10);
            goto L_1F6F9E0;
            L_1F6F8C0:
            x0 = 0;
            L_1F6F8C4:
            return x0;
            L_1F6F8E4:
            if (*(0x3B0670F) != 0) goto L_1F6F904;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            L_1F6F904:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F6F91C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F6F91C:
            t11 = UnityEngine.Component.get_transform(unit);
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t11;
                goto L_1F6F9F0;
            }
            if (MEM64(MEM64(unit + 0xE0) + 0x40) == 0) {
                x0 = t11;
                goto L_1F6F9F0;
            }
            if (t11 == 0) {
                x0 = t11;
                goto L_1F6F9F0;
            }
            UnityEngine.Transform.TransformPoint(t11, 0);
            MEM64(targetPosition) = f0;
            MEM64(targetPosition + 0x8) = f1;
            MEM32(targetPosition + 0x8) = f2;
            t12 = UnityEngine.Component.get_transform(unit);
            if (t12 == 0) {
                x0 = t12;
                goto L_1F6F9F0;
            }
            UnityEngine.Transform.get_position(t12);
            if (*(0x3B06671) != 0) {
                f10 = (f0 - MEM32(targetPosition));
                f8 = (f2 - MEM32(targetPosition + 0x8));
                f9 = (f1 - MEM32(targetPosition + 0x4));
                goto L_1F6F9BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            f10 = (f0 - MEM32(targetPosition));
            f8 = (f2 - MEM32(targetPosition + 0x8));
            f9 = (f1 - MEM32(targetPosition + 0x4));
            L_1F6F9BC:
            UnityEngine.Quaternion.LookRotation(0, x1);
            L_1F6F9E0:
            MEM64(targetRotation) = f0;
            MEM64(targetRotation + 0x8) = f1;
            MEM64(targetRotation + 0x8) = f2;
            MEM64(targetRotation + 0x10) = f3;
            x0 = 1;
            goto L_1F6F8C4;
            L_1F6F9F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6F9F4 Offset: 0x1F6F9F4
        private bool MoveCameraToTargetUnit(Unit unit)
        {
            if ((*(0x3B0AEE4) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1F6FA30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AEE4) = 1;
            L_1F6FA30:
            if (unit == 0) goto L_1F6FB58;
            t1 = UnityEngine.Component.get_transform(unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6FB58;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F6FA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F6FA70:
            if (*(0x3B07B16) != 0) goto L_1F6FA90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F6FA90:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F6FAA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F6FAA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F6FB58;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F6FB58;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F6FB58;
            }
            UnityEngine.Transform.get_position(t2);
            if (*(0x3B06710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1F6FAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1F6FAF8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_1F6FB1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_1F6FB1C:
            return (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) < 0 ? 1 : 0);
            L_1F6FB58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6F5DC Offset: 0x1F6F5DC
        private void RefreshDialogOptionsVisibility()
        {
            if (this.commsStage == 0) goto L_1F6F610;
            if (this.DialogOptionsRoot == 0) {
                x0 = this.DialogOptionsRoot;
                goto L_1F6F618;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.DialogOptionsRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6F618;
            }
            UnityEngine.GameObject.SetActive(t1, this.hasAttemptedToShowStageOptions); // tail call
            return;
            L_1F6F610:
            return;
            L_1F6F618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6FB5C Offset: 0x1F6FB5C
        public override bool AllowNavigateBack()
        {
            return 0;
        }

        // RVA: 0x1F6FB64 Offset: 0x1F6FB64
        private void DialogItemList_ItemActivated(ScrollList<ICommsStageOption> sender, ScrollListItem<ICommsStageOption> optionUI)
        {
            if ((*(0x3B0AEE5) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = optionUI;
                x20 = optionUI;
                goto L_1F6FB94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption));
            *(0x3B0AEE5) = 1;
            L_1F6FB94:
            if (optionUI == 0) goto L_1F6FC10;
            if (MEM64(optionUI + 0x18) == 0) goto L_1F6FC10;
            if (MEM16(MEM64(MEM64(optionUI + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption);
                x20 = MEM64(optionUI + 0x18);
                goto L_1F6FBD8;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption);
            x10 = (MEM64(MEM64(MEM64(optionUI + 0x18)) + 0xB0) + 8);
            x20 = MEM64(optionUI + 0x18);
            x8 = MEM64(MEM64(optionUI + 0x18));
            x9 = MEM16(MEM64(MEM64(optionUI + 0x18)) + 0x12A);
            L_1F6FBC0:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6FBE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6FBC0;
            }
            L_1F6FBD8:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6FBF8;
            L_1F6FBE8:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_1F6FBF8:
            goto MEM64(x0); // indirect jump / switch
            L_1F6FC10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6F444 Offset: 0x1F6F444
        private void SetRealTime()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastRealTime = t1;
            return;
        }

        // RVA: 0x1F6F61C Offset: 0x1F6F61C
        private void OnPositionedCamera()
        {
            if (this.MessagesRoot == 0) {
                x0 = this.MessagesRoot;
                goto L_1F6F660;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.MessagesRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6F660;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            this.hasMovedCameraIntoPosition = 1;
            Pixelfactor.IP.Engine.DialogController.ShowStageMessagesAndOptions(this); // tail call
            return;
            L_1F6F660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6DFDC Offset: 0x1F6DFDC
        private void OnCommsStageConfirmed()
        {
            if ((*(0x3B0AEE6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F6E02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            IL2CPP_RUNTIME_CLASS_INIT("CommsStage: \"{0}\" is missing a message" /* string literal */);
            *(0x3B0AEE6) = 1;
            L_1F6E02C:
            if (this.commsStage == 0) goto L_1F6E1E4;
            if (MEM16(MEM64(this.commsStage) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
                x20 = this.commsStage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
                goto L_1F6E06C;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
            x10 = (MEM64(MEM64(this.commsStage) + 0xB0) + 8);
            x20 = this.commsStage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            x8 = MEM64(this.commsStage);
            x9 = MEM16(MEM64(this.commsStage) + 0x12A);
            L_1F6E054:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E07C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E054;
            }
            L_1F6E06C:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6E088;
            L_1F6E07C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6E088:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) goto L_1F6E0E4;
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsMessage);
                x20 = t1;
                goto L_1F6E0D4;
            }
            x0 = t1;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsMessage);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F6E0BC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E12C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E0BC;
            }
            L_1F6E0D4:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6E13C;
            L_1F6E0E4:
            t2 = System.String.Format("CommsStage: \"{0}\" is missing a message" /* string literal */, this.commsStage);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F6E11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t2;
            L_1F6E11C:
            UnityEngine.Debug.LogError(x20);
            goto L_1F6E148;
            L_1F6E12C:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1F6E13C:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t3;
            L_1F6E148:
            if (this.commsStage == 0) goto L_1F6E1E4;
            if (MEM16(MEM64(this.commsStage) + 0x12A) == 0) {
                x1 = MEM64(x21);
                x20 = this.commsStage;
                goto L_1F6E180;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(this.commsStage) + 0xB0) + 8);
            x20 = this.commsStage;
            x8 = MEM64(this.commsStage);
            x9 = MEM16(MEM64(this.commsStage) + 0x12A);
            L_1F6E168:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6E190;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6E168;
            }
            L_1F6E180:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6E1A0;
            L_1F6E190:
            x0 = ((x8 + (MEM32(x10) + 5)) + 0x138);
            L_1F6E1A0:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, this, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (this.CommsStageFinished == 0) goto L_1F6E1D8;
            goto MEM64(this.CommsStageFinished + 0x18); // indirect jump / switch
            L_1F6E1D8:
            return;
            L_1F6E1E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6FC14 Offset: 0x1F6FC14
        private bool SkipDialogInput()
        {
            return UnityEngine.Input.GetMouseButton(0); // tail call
        }

        // RVA: 0x1F6EA90 Offset: 0x1F6EA90
        private string GetFormattedCommsHandlerOwner()
        {
            if ((*(0x3B0AEE7) & 1) != 0) {
                x19 = this;
                goto L_1F6EAEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} (leader of {1})" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1})" /* string literal */);
            *(0x3B0AEE7) = 1;
            L_1F6EAEC:
            t1 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6ECC0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x19 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F6EB3C;
            }
            x0 = t1;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F6EB24:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6EB4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6EB24;
            }
            L_1F6EB3C:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6EB5C;
            L_1F6EB4C:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_1F6EB5C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_1F6EB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_1F6EB80:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1F6EC20;
            if (x19 == 0) {
                x0 = t3;
                goto L_1F6ECC0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x88);
                goto L_1F6EBAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x19 + 0x88);
            L_1F6EBAC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F6EC0C;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t4;
                goto L_1F6ECC0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x88) + 0x110);
                goto L_1F6EBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x19 + 0x88) + 0x110);
            L_1F6EBDC:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1F6EC38;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t5;
                goto L_1F6ECC0;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0x110) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x110);
                goto L_1F6ECC0;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(MEM64(x19 + 0x88) + 0x110));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F6EC38;
            }
            L_1F6EC0C:
            return Pixelfactor.IP.Engine.Person.get_FullNameWithFullRank(x19); // tail call
            L_1F6EC20:
            return "Unknown" /* string literal */;
            L_1F6EC38:
            if (MEM64(x19 + 0x88) == 0) goto L_1F6ECC0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x88) + 0x88);
                goto L_1F6EC54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x19 + 0x88) + 0x88);
            L_1F6EC54:
            t7 = UnityEngine.Object.op_Equality(x20, x19);
            t8 = Pixelfactor.IP.Engine.Person.get_FullNameWithFullRank(x19);
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t8;
                goto L_1F6ECC0;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(x19 + 0x88));
            if ((t7 & 1) == 0) {
                x19 = t8;
                goto L_1F6ECA0;
            }
            x19 = t8;
            x8 = &slot("{0} (leader of {1})" /* string literal */);
            goto L_1F6ECA8;
            L_1F6ECA0:
            x8 = &slot("{0} ({1})" /* string literal */);
            L_1F6ECA8:
            return System.String.Format(MEM64(x8), x19, t9); // tail call
            L_1F6ECC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6FC20 Offset: 0x1F6FC20
        public void ChangeStage(ICommsStage dialogStage)
        {
        }

        // RVA: 0x1F6FCA8 Offset: 0x1F6FCA8
        public void Dismiss()
        {
            Pixelfactor.IP.Engine.DialogController.ChangeStage(this, 0, 1); // tail call
            return;
        }

        // RVA: 0x1F6FC28 Offset: 0x1F6FC28
        public void ChangeStage(ICommsStage newStage, bool pausedGame)
        {
            Pixelfactor.IP.Engine.DialogController.set_CommsStage(this, newStage);
            if (newStage == 0) {
                x0 = this;
                x19 = newStage;
                x20 = this;
                x21 = pausedGame;
                goto L_1F6FC54;
            }
            Pixelfactor.IP.Engine.DialogController.InitialiseCommsStage(this, x1);
            if ((pausedGame & 1) != 0) goto L_1F6FC70;
            goto L_1F6FC98;
            L_1F6FC54:
            t1 = Pixelfactor.IP.UI.Screens.ScreenBase.get_IsCurrentScreen(x0);
            if ((t1 & 1) == 0) goto L_1F6FC6C;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this);
            L_1F6FC6C:
            if ((pausedGame & 1) == 0) goto L_1F6FC98;
            L_1F6FC70:
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F6FCA4;
            }
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(t2, (newStage != 0 ? 1 : 0)); // tail call
            return;
            L_1F6FC98:
            return;
            L_1F6FCA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6FCB4 Offset: 0x1F6FCB4
        public ICommsStageOptionGroup get_OptionGroupFilter()
        {
            return this.optionGroupFilter;
        }

        // RVA: 0x1F6FCBC Offset: 0x1F6FCBC
        public void set_OptionGroupFilter(ICommsStageOptionGroup value)
        {
            this.optionGroupFilter = value;
            IL2CPP_WRITE_BARRIER((this + 0xD0), value); // tail call
            return;
        }

        // RVA: 0x1F6FCC4 Offset: 0x1F6FCC4
        public int get_NumStagesShownFromCommsHandler()
        {
            if ((*(0x3B0AEE8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F6FCF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStage>.get_Count()));
            *(0x3B0AEE8) = 1;
            L_1F6FCF0:
            if (this.stageHistoryFromCommsHandler == 0) goto L_1F6FD08;
            return MEM32(this.stageHistoryFromCommsHandler + 0x18);
            L_1F6FD08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6FD0C Offset: 0x1F6FD0C
        public void GoToHandlerDefaultStage()
        {
            if ((*(0x3B0AEE9) & 1) != 0) {
                x19 = this;
                goto L_1F6FD50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT("CommsController: Cannot goto initial stage. No CommsHandler" /* string literal */);
            *(0x3B0AEE9) = 1;
            L_1F6FD50:
            t1 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t1 == 0) goto L_1F6FDB4;
            t2 = Pixelfactor.IP.Engine.DialogController.get_CommsHandler(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F6FE1C;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = t2;
                goto L_1F6FDA4;
            }
            x0 = t2;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x20 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_1F6FD8C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6FDEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6FD8C;
            }
            L_1F6FDA4:
            il2cpp_helper_0xB00148(x20);
            goto L_1F6FDF8;
            L_1F6FDB4:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("CommsController: Cannot goto initial stage. No CommsHandler" /* string literal */);
                goto L_1F6FDD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("CommsController: Cannot goto initial stage. No CommsHandler" /* string literal */);
            L_1F6FDD4:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F6FDEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6FDF8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.DialogController.ChangeStage(this, t3, 1); // tail call
            return;
            L_1F6FE1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6FE20 Offset: 0x1F6FE20
        public void .ctor()
        {
            if ((*(0x3B0AEEA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ICommsStage>));
                goto L_1F6FE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ICommsStage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ICommsStageOption>));
            *(0x3B0AEEA) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ICommsStage>));
            L_1F6FE7C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F6FF2C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.stageHistoryFromCommsHandler = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), x0);
            MEM32((this + 0xC8) + 0x10) = 0x44bb;
            MEM8((this + 0xC8) + 0x14) = 1;
            MEM64((this + 0xC8) + 0x18) = *(0x2B42B78);
            MEM32((this + 0xC8) + 0x20) = 0x3e4c;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ICommsStageOption>));
            if (x0 == 0) goto L_1F6FF2C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.stageOptions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x120), x0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_1F6FF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6FF30 Offset: 0x1F6FF30
        private bool <GetStageOptionsToDisplay>b__41_0(ICommsStageOption e)
        {
            if ((*(0x3B0AEEB) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = this;
                x20 = e;
                goto L_1F6FF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption));
            *(0x3B0AEEB) = 1;
            L_1F6FF60:
            if (e == 0) goto L_1F6FFE0;
            if (MEM16(MEM64(e) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption);
                goto L_1F6FF9C;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStageOption);
            x10 = (MEM64(MEM64(e) + 0xB0) + 8);
            x8 = MEM64(e);
            x9 = MEM16(MEM64(e) + 0x12A);
            L_1F6FF84:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6FFAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6FF84;
            }
            L_1F6FF9C:
            il2cpp_helper_0xB00148(e);
            goto L_1F6FFBC;
            L_1F6FFAC:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_1F6FFBC:
            t1 = INDIRECT_CALL(MEM64(x0))(e, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            return (t1 == this.optionGroupFilter ? 1 : 0);
            L_1F6FFE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
