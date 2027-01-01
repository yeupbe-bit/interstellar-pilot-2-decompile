// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 146
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class HudQuickMsg : MonoBehaviour
    {
        // ---- Fields ----
        public Vector3 DefaultLabelPosition; // 0x18
        private List<HudQuickMsg.DelayedMsg> delayedMsgs; // 0x28
        public float FadeInTime; // 0x30
        public float FadeOutTime; // 0x34
        private List<QuickMsgUI> itemPool; // 0x38
        private float lastRealTime; // 0x40
        public int MaxQueuedMessages; // 0x44
        public QuickMsgUI[] MessageItems; // 0x48
        public float MessageMoveRate; // 0x50
        private List<HudQuickMsg.QuickMsg> messageQueue; // 0x58
        public float MessageSpacing; // 0x60
        private List<HudQuickMsg.MessageInfo> shownMessages; // 0x68
        public float ShowTime; // 0x70
        public float ShowTimePerCharacter; // 0x74

        // ---- Methods ----

        // RVA: 0x1E72458 Offset: 0x1E72458
        public int get_MaxShownMessages()
        {
            if (this.MessageItems == 0) {
                x0 = this;
                goto L_1E72470;
            }
            return MEM32(this.MessageItems + 0x18);
            L_1E72470:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C058 Offset: 0x1E6C058
        public int get_ShownMessageCount()
        {
            if ((*(0x3B0A48D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E6C084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.get_Count()));
            *(0x3B0A48D) = 1;
            L_1E6C084:
            if (this.shownMessages == 0) goto L_1E6C09C;
            return MEM32(this.shownMessages + 0x18);
            L_1E6C09C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6C0A0 Offset: 0x1E6C0A0
        public int get_QueuedMessageCount()
        {
            if ((*(0x3B0A48E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E6C0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>.get_Count()));
            *(0x3B0A48E) = 1;
            L_1E6C0CC:
            if (this.messageQueue == 0) goto L_1E6C0E4;
            return MEM32(this.messageQueue + 0x18);
            L_1E6C0E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E72474 Offset: 0x1E72474
        public void ClearMessages()
        {
            if ((*(0x3B0A48F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E724AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.Clear()));
            *(0x3B0A48F) = 1;
            L_1E724AC:
            if (this.shownMessages == 0) goto L_1E72520;
            MEM32(this.shownMessages + 0x18) = 0;
            MEM32(this.shownMessages + 0x1C) = (MEM32(this.shownMessages + 0x1C) + 1);
            if (MEM32(this.shownMessages + 0x18) < 1) {
                x2 = MEM32(this.shownMessages + 0x18);
                goto L_1E724D8;
            }
            System.Array.Clear(MEM64(this.shownMessages + 0x10), 0, MEM32(this.shownMessages + 0x18));
            L_1E724D8:
            Pixelfactor.IP.UI.HudQuickMsg.SetLabelsActive(this, 0);
            if (this.messageQueue == 0) goto L_1E72520;
            MEM32(this.messageQueue + 0x18) = 0;
            MEM32(this.messageQueue + 0x1C) = (MEM32(this.messageQueue + 0x1C) + 1);
            if (MEM32(this.messageQueue + 0x18) < 1) goto L_1E72510;
            System.Array.Clear(MEM64(this.messageQueue + 0x10), 0, MEM32(this.messageQueue + 0x18));
            L_1E72510:
            Pixelfactor.IP.UI.HudQuickMsg.FillPool(this); // tail call
            return;
            L_1E72520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E726B8 Offset: 0x1E726B8
        public void AddChangeInCreditsMessage(int changeInCredits)
        {
            if ((*(0x3B0A490) & 1) != 0) {
                x1 = changeInCredits;
                x19 = this;
                x20 = changeInCredits;
                goto L_1E7272C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Added" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} Credit{1} {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Removed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("s" /* string literal */);
            *(0x3B0A490) = 1;
            L_1E7272C:
            if (changeInCredits == 0) goto L_1E727D4;
            if (*(0x3B09D98) != 0) goto L_1E72750;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            L_1E72750:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1E72770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1E72770:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = (changeInCredits < 0 ? -changeInCredits : changeInCredits);
                x24 = &slot("{0} Credit{1} {2}" /* string literal */);
                goto L_1E72790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = (changeInCredits < 0 ? -changeInCredits : changeInCredits);
            x24 = &slot("{0} Credit{1} {2}" /* string literal */);
            L_1E72790:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x21, 0);
            if (changeInCredits != 1) {
                x1 = t1;
                x22 = &slot("Added" /* string literal */);
                x23 = &slot("Removed" /* string literal */);
                x8 = MEM64(x24);
                goto L_1E727E8;
            }
            x1 = t1;
            x22 = &slot("Added" /* string literal */);
            x23 = &slot("Removed" /* string literal */);
            x8 = MEM64(x24);
            x9 = MEM64(typeof(string) + 0xB8);
            goto L_1E727F0;
            L_1E727D4:
            return;
            L_1E727E8:
            x9 = &slot("s" /* string literal */);
            L_1E727F0:
            t2 = System.String.Format(x8, x1, MEM64(x9), MEM64((changeInCredits > 0 ? x22 : x23)));
            if (this == 0) {
                x0 = t2;
                goto L_1E72834;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(this, t2, 0, x3); // tail call
            return;
            L_1E72834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E72838 Offset: 0x1E72838
        public void AddInsufficientCreditsMessage()
        {
            if ((*(0x3B0A491) & 1) != 0) {
                x19 = this;
                x21 = &slot("Insufficient Credits" /* string literal */);
                goto L_1E7286C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient Credits" /* string literal */);
            *(0x3B0A491) = 1;
            x21 = &slot("Insufficient Credits" /* string literal */);
            L_1E7286C:
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(this, MEM64(x21), 0, x3); // tail call
            return;
        }

        // RVA: 0x1E661D0 Offset: 0x1E661D0
        public void AddMessage(string msg, float waitTime = 0, DocKMenuRequestData dockMenuRequestData)
        {
            if ((*(0x3B0A492) & 1) != 0) {
                f8 = f0;
                x1 = msg;
                x19 = this;
                x2 = waitTime;
                x20 = msg;
                x21 = waitTime;
                x22 = &slot(typeof(Pixelfactor.IP.UI.HudQuickMsg.QuickMsg));
                x3 = dockMenuRequestData;
                goto L_1E6624C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.HudQuickMsg.QuickMsg));
            IL2CPP_RUNTIME_CLASS_INIT("Ignoring message. Queue full: \"{0}\"" /* string literal */);
            *(0x3B0A492) = 1;
            f8 = f0;
            x22 = &slot(typeof(Pixelfactor.IP.UI.HudQuickMsg.QuickMsg));
            L_1E6624C:
            local_0 = 0;
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E663AC;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = msg;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), msg);
            MEM64(x0 + 0x10) = waitTime;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), waitTime);
            if (f8 <= 0) {
                x22 = x0;
                goto L_1E66310;
            }
            local_0 = x0;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, x0);
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            local_8 = (t1 + f8);
            if (this.delayedMsgs == 0) {
                x0 = this.delayedMsgs;
                goto L_1E663AC;
            }
            MEM32(this.delayedMsgs + 0x1C) = (MEM32(this.delayedMsgs + 0x1C) + 1);
            if (MEM64(this.delayedMsgs + 0x10) == 0) {
                x0 = this.delayedMsgs;
                x1 = x0;
                x2 = (t1 + f8);
                goto L_1E663AC;
            }
            if (MEM64(this.delayedMsgs + 0x18) >= MEM32(MEM64(this.delayedMsgs + 0x10) + 0x18)) {
                x0 = this.delayedMsgs;
                x1 = x0;
                x2 = (t1 + f8);
                x9 = methodof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.Add());
                goto L_1E66384;
            }
            MEM32(this.delayedMsgs + 0x18) = (MEM64(this.delayedMsgs + 0x18) + 1);
            MEM64((MEM64(this.delayedMsgs + 0x10) + MEM64(this.delayedMsgs + 0x18)) + 0x20) = x0;
            MEM64(((MEM64(this.delayedMsgs + 0x10) + MEM64(this.delayedMsgs + 0x18)) + 0x20) + 0x8) = (t1 + f8);
            IL2CPP_WRITE_BARRIER(((MEM64(this.delayedMsgs + 0x10) + MEM64(this.delayedMsgs + 0x18)) + 0x20), 0);
            goto L_1E66394;
            L_1E66310:
            if (this.messageQueue == 0) goto L_1E663AC;
            if (MEM32(this.messageQueue + 0x18) >= this.MaxQueuedMessages) goto L_1E66338;
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(this, x22);
            goto L_1E66394;
            L_1E66338:
            t2 = System.String.Format("Ignoring message. Queue full: \"{0}\"" /* string literal */, msg);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t2;
                goto L_1E66370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t2;
            L_1E66370:
            UnityEngine.Debug.LogWarning(x20, this);
            goto L_1E66394;
            L_1E66384:
            System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.AddWithResize(x0, x1);
            L_1E66394:
            return;
            L_1E663AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7293C Offset: 0x1E7293C
        private void Start()
        {
            Pixelfactor.IP.UI.HudQuickMsg.FillPool(this);
            Pixelfactor.IP.UI.HudQuickMsg.SetLabelsActive(this, 0); // tail call
            return;
        }

        // RVA: 0x1E72598 Offset: 0x1E72598
        private void FillPool()
        {
            if ((*(0x3B0A493) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E725D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<QuickMsgUI>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<QuickMsgUI>.Clear()));
            *(0x3B0A493) = 1;
            L_1E725D4:
            if (this.itemPool == 0) goto L_1E726B0;
            MEM32(this.itemPool + 0x18) = 0;
            MEM32(this.itemPool + 0x1C) = (MEM32(this.itemPool + 0x1C) + 1);
            if (MEM32(this.itemPool + 0x18) < 1) {
                x2 = MEM32(this.itemPool + 0x18);
                goto L_1E72600;
            }
            System.Array.Clear(MEM64(this.itemPool + 0x10), 0, MEM32(this.itemPool + 0x18));
            L_1E72600:
            if (this.MessageItems == 0) goto L_1E726B0;
            if (MEM64(this.MessageItems + 0x18) < 1) goto L_1E726A0;
            x20 = this.MessageItems;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<QuickMsgUI>.Add()));
            x23 = (this.MessageItems + 0x20);
            x8 = (MEM64(this.MessageItems + 0x18) & 0xffffffff);
            L_1E72628:
            if (x21 >= x8) goto L_1E726B4;
            if (this.itemPool == 0) {
                x0 = this.itemPool;
                goto L_1E726B0;
            }
            MEM32(this.itemPool + 0x1C) = (MEM32(this.itemPool + 0x1C) + 1);
            if (MEM64(this.itemPool + 0x10) == 0) {
                x0 = this.itemPool;
                x1 = MEM64(x23[x21]);
                goto L_1E726B0;
            }
            if (MEM64(this.itemPool + 0x18) >= MEM32(MEM64(this.itemPool + 0x10) + 0x18)) {
                x0 = this.itemPool;
                x1 = MEM64(x23[x21]);
                x9 = MEM64(x22);
                goto L_1E72680;
            }
            MEM32(this.itemPool + 0x18) = (MEM64(this.itemPool + 0x18) + 1);
            MEM64((MEM64(this.itemPool + 0x10) + MEM64(this.itemPool + 0x18)) + 0x20) = MEM64(x23[x21]);
            IL2CPP_WRITE_BARRIER(((MEM64(this.itemPool + 0x10) + MEM64(this.itemPool + 0x18)) + 0x20), MEM64(x23[x21]));
            goto L_1E72690;
            L_1E72680:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E72690:
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1E72628;
            }
            L_1E726A0:
            return;
            L_1E726B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E726B4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E72524 Offset: 0x1E72524
        private void SetLabelsActive(bool active)
        {
            if (this.MessageItems == 0) {
                x0 = this;
                x1 = active;
                goto L_1E72584;
            }
            x19 = this;
            x20 = (active & 1);
            x21 = 0;
            x8 = this.MessageItems;
            L_1E72540:
            if (x21 >= MEM32(x8 + 0x18)) goto L_1E72588;
            if (x21 >= MEM32(x8 + 0x18)) goto L_1E72594;
            if (MEM64((x8 + x21) + 0x20) == 0) {
                x0 = MEM64((x8 + x21) + 0x20);
                goto L_1E72584;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64((x8 + x21) + 0x20));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E72584;
            }
            UnityEngine.GameObject.SetActive(t1, x20);
            if (this.MessageItems != 0) {
                x21 = (x21 + 1);
                x8 = this.MessageItems;
                goto L_1E72540;
            }
            L_1E72584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E72588:
            return;
            L_1E72594:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E72958 Offset: 0x1E72958
        private Vector3 GetMessageDesiredPosition(int index)
        {
            return this;
        }

        // RVA: 0x1E72980 Offset: 0x1E72980
        private void Update()
        {
            if ((*(0x3B0A494) & 1) != 0) {
                x19 = this;
                goto L_1E72A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<QuickMsgUI>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.set_Item()));
            *(0x3B0A494) = 1;
            L_1E72A18:
            UnityEngine.Time.get_realtimeSinceStartup();
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastRealTime = t1;
            if (this.delayedMsgs == 0) goto L_1E72CFC;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.get_Item()));
            x22 = &slot(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.get_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.set_Item()));
            x26 = &slot(methodof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.RemoveAt()));
            x8 = this.delayedMsgs;
            L_1E72A68:
            if (x20 >= MEM32(x8 + 0x18)) goto L_1E72AE4;
            t2 = UnityEngine.Time.get_realtimeSinceStartup();
            if (this.delayedMsgs == 0) {
                x0 = this.delayedMsgs;
                goto L_1E72CFC;
            }
            t3 = System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.get_Item(this.delayedMsgs, x20);
            if (t2 <= x1) {
                x0 = t3;
                goto L_1E72AD4;
            }
            if (this.delayedMsgs == 0) {
                x0 = this.delayedMsgs;
                goto L_1E72CFC;
            }
            t4 = System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.get_Item(this.delayedMsgs, x20);
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(this, t4);
            if (this.delayedMsgs == 0) {
                x0 = this.delayedMsgs;
                goto L_1E72CFC;
            }
            System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.RemoveAt(this.delayedMsgs, x20);
            L_1E72AD4:
            if (this.delayedMsgs != 0) {
                x20 = (x20 + 1);
                x8 = this.delayedMsgs;
                goto L_1E72A68;
            }
            goto L_1E72CFC;
            L_1E72AE4:
            Pixelfactor.IP.UI.HudQuickMsg.CheckMessageQueue(this);
            if (this.shownMessages == 0) {
                x0 = this.shownMessages;
                goto L_1E72CFC;
            }
            x0 = this.shownMessages;
            x20 = 0;
            x26 = 0x2b42080;
            L_1E72B04:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1E72D00;
            System.Collections.Generic.List<HudQuickMsg.MessageInfo>.get_Item(x0, x20);
            if (x27 > 3) goto L_1E72CC0;
            goto (0x1e72b4c + MEM8(x26[(x27 & 0xffffffff)])); // indirect jump / switch
            L_1E72CC0:
            if (this.shownMessages == 0) {
                x0 = this.shownMessages;
                goto L_1E72CFC;
            }
            local_0 = x27;
            local_8 = x28;
            local_10 = f9;
            local_14 = x29;
            local_18 = x21;
            System.Collections.Generic.List<HudQuickMsg.MessageInfo>.set_Item(this.shownMessages, x20, sp);
            if (this.shownMessages != 0) {
                x0 = this.shownMessages;
                x20 = (x20 + 1);
                goto L_1E72B04;
            }
            x0 = this.shownMessages;
            L_1E72CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E72D00:
            return;
        }

        // RVA: 0x1E72D24 Offset: 0x1E72D24
        private void CheckMessageQueue()
        {
            if ((*(0x3B0A495) & 1) != 0) {
                x19 = this;
                goto L_1E72DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<QuickMsgUI>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<QuickMsgUI>.get_Item()));
            *(0x3B0A495) = 1;
            L_1E72DA0:
            local_20 = f0;
            local_28 = f0;
            if (this.messageQueue == 0) {
                x0 = this.messageQueue;
                goto L_1E72F84;
            }
            if (MEM32(this.messageQueue + 0x18) < 1) goto L_1E72F70;
            if (this.shownMessages == 0) {
                x0 = this.messageQueue;
                goto L_1E72F84;
            }
            if (this.MessageItems == 0) {
                x0 = this.messageQueue;
                goto L_1E72F84;
            }
            if (MEM32(this.shownMessages + 0x18) >= MEM32(this.MessageItems + 0x18)) goto L_1E72F70;
            t1 = System.Collections.Generic.List<object>.get_Item(this.messageQueue, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E72F84;
            }
            if (this.shownMessages == 0) {
                x0 = t1;
                goto L_1E72F84;
            }
            if (this.itemPool == 0) {
                x0 = this.itemPool;
                goto L_1E72F84;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(this.itemPool, 0);
            if (this.itemPool == 0) {
                x0 = t2;
                goto L_1E72F84;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.itemPool, 0);
            if (t2 == 0) goto L_1E72F84;
            t3 = UnityEngine.Component.get_gameObject(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E72F84;
            }
            UnityEngine.GameObject.SetActive(t3, 1);
            MEM64(t2 + 0x38) = t1;
            IL2CPP_WRITE_BARRIER((t2 + 0x38), t1);
            Pixelfactor.IP.UI.QuickMsgUI.Refresh(t2);
            local_20 = f0;
            local_28 = f0;
            local_20 = 1;
            local_28 = MEM64(t1 + 0x18);
            IL2CPP_WRITE_BARRIER(((sp + 0x20) | 8), MEM64(t1 + 0x18));
            t4 = UnityEngine.Time.get_realtimeSinceStartup();
            local_38 = t2;
            local_30 = (t4 + this.FadeInTime);
            IL2CPP_WRITE_BARRIER(((sp + 0x20) + 0x18), t2);
            local_0 = 1;
            local_8 = MEM64(t1 + 0x18);
            if (this.shownMessages == 0) goto L_1E72F84;
            local_40 = 1;
            local_48 = MEM64(t1 + 0x18);
            MEM32(this.shownMessages + 0x1C) = (MEM32(this.shownMessages + 0x1C) + 1);
            if (MEM64(this.shownMessages + 0x10) == 0) goto L_1E72F84;
            if (MEM64(this.shownMessages + 0x18) >= MEM32(MEM64(this.shownMessages + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>.Add());
                x21 = this.shownMessages;
                goto L_1E72F34;
            }
            MEM32(this.shownMessages + 0x18) = (MEM64(this.shownMessages + 0x18) + 1);
            MEM64((MEM64(this.shownMessages + 0x10) + MEM64(this.shownMessages + 0x18)) + 0x20) = 1;
            MEM64((MEM64(this.shownMessages + 0x10) + MEM64(this.shownMessages + 0x18)) + 0x28) = MEM64(t1 + 0x18);
            IL2CPP_WRITE_BARRIER(((MEM64(this.shownMessages + 0x10) + MEM64(this.shownMessages + 0x18)) + 0x28), 0);
            goto L_1E72F54;
            L_1E72F34:
            local_60 = 1;
            local_68 = MEM64(t1 + 0x18);
            System.Collections.Generic.List<HudQuickMsg.MessageInfo>.AddWithResize(x21, (sp + 0x60));
            L_1E72F54:
            if (this.messageQueue == 0) {
                x0 = this.messageQueue;
                goto L_1E72F84;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.messageQueue, 0);
            L_1E72F70:
            return;
            L_1E72F84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E72890 Offset: 0x1E72890
        private void AddMessage(HudQuickMsg.QuickMsg msg)
        {
            if ((*(0x3B0A496) & 1) != 0) {
                x1 = msg;
                x19 = msg;
                x20 = this;
                goto L_1E728C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>.Add()));
            *(0x3B0A496) = 1;
            L_1E728C0:
            if (this.messageQueue == 0) {
                x0 = this.messageQueue;
                goto L_1E72938;
            }
            MEM32(this.messageQueue + 0x1C) = (MEM32(this.messageQueue + 0x1C) + 1);
            if (MEM64(this.messageQueue + 0x10) == 0) {
                x0 = this.messageQueue;
                goto L_1E72938;
            }
            if (MEM64(this.messageQueue + 0x18) >= MEM32(MEM64(this.messageQueue + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>.Add());
                goto L_1E7291C;
            }
            MEM32(this.messageQueue + 0x18) = (MEM64(this.messageQueue + 0x18) + 1);
            MEM64((MEM64(this.messageQueue + 0x10) + MEM64(this.messageQueue + 0x18)) + 0x20) = msg;
            IL2CPP_WRITE_BARRIER(((MEM64(this.messageQueue + 0x10) + MEM64(this.messageQueue + 0x18)) + 0x20), msg); // tail call
            return;
            L_1E7291C:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.messageQueue + 0x10) + MEM64(this.messageQueue + 0x18)) + 0x20), msg); // tail call
            return;
            L_1E72938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E72F88 Offset: 0x1E72F88
        public void .ctor()
        {
            if ((*(0x3B0A497) & 1) != 0) {
                x19 = this;
                goto L_1E7300C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<QuickMsgUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<QuickMsgUI>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>));
            *(0x3B0A497) = 1;
            L_1E7300C:
            if (*(0x3B0666F) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>));
                goto L_1E73034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<HudQuickMsg.DelayedMsg>));
            L_1E73034:
            this.DefaultLabelPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x20) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E73170;
            System.Collections.Generic.List<HudQuickMsg.DelayedMsg>.ctor(x0);
            this.delayedMsgs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<QuickMsgUI>));
            if (x0 == 0) goto L_1E73170;
            System.Collections.Generic.List<object>.ctor(x0);
            this.itemPool = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            MEM32((this + 0x38) + 0xC) = 5;
            MEM32((this + 0x38) + 0x18) = 0x41200000;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<HudQuickMsg.QuickMsg>));
            if (x0 == 0) goto L_1E73170;
            System.Collections.Generic.List<object>.ctor(x0);
            this.messageQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            MEM32((this + 0x58) + 0x8) = 0x420c0000;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<HudQuickMsg.MessageInfo>));
            if (x0 == 0) goto L_1E73170;
            System.Collections.Generic.List<HudQuickMsg.MessageInfo>.ctor(x0);
            this.shownMessages = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            this.ShowTime = *(0x2B42068);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1E73170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
