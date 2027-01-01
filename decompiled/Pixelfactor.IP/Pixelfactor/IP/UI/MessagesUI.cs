// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 177
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MessagesUI : EngineScreen
    {
        // ---- Fields ----
        public Button MarkAllAsReadButton; // 0xB8
        public Button DeleteUnimportantButton; // 0xC0
        private Dictionary<MessagesUI.SortMode, TradeMenuColumnHeader> columnHeaders; // 0xC8
        public MessagesUI.MessageComparer ItemComparer; // 0xD0
        public MessageListUI ItemList; // 0xD8
        private GamePlayer localPlayer; // 0xE0

        // ---- Methods ----

        // RVA: 0x1F8BDF8 Offset: 0x1F8BDF8
        public GamePlayer get_LocalPlayer()
        {
            return this.localPlayer;
        }

        // RVA: 0x1F8BE00 Offset: 0x1F8BE00
        public void set_LocalPlayer(GamePlayer value)
        {
            if ((*(0x3B0B00A) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F8BE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessagesUI.LocalPlayer_MessagedAddRemoved()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B00A) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F8BE5C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (this + 0xE0);
                x22 = this.localPlayer;
                goto L_1F8BE74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (this + 0xE0);
            x22 = this.localPlayer;
            L_1F8BE74:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F8BF8C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_1F8BE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21);
            L_1F8BE9C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x25 = &slot(methodof(Pixelfactor.IP.UI.MessagesUI.LocalPlayer_MessagedAddRemoved()));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler));
                goto L_1F8BEF8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler));
            if (x0 == 0) goto L_1F8BFA4;
            Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessagesUI.LocalPlayer_MessagedAddRemoved()));
            if (MEM64(x21) == 0) goto L_1F8BFA4;
            Pixelfactor.IP.Engine.GamePlayer.remove_MessagedAddRemoved(MEM64(x21), x0);
            x25 = &slot(methodof(Pixelfactor.IP.UI.MessagesUI.LocalPlayer_MessagedAddRemoved()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler));
            L_1F8BEF8:
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_1F8BF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(x21);
            L_1F8BF1C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F8BF8C;
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F8BFA4;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1F8BFA4;
            Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler.ctor(x0, this, MEM64(x25));
            if (MEM64(t4 + 0x4B0) == 0) goto L_1F8BFA4;
            Pixelfactor.IP.Engine.GamePlayer.add_MessagedAddRemoved(MEM64(t4 + 0x4B0), x0); // tail call
            return;
            L_1F8BF8C:
            return;
            L_1F8BFA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8BFA8 Offset: 0x1F8BFA8
        public List<PlayerActiveMessage> get_ActiveItems()
        {
            if ((*(0x3B0B00B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F8BFD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>.get_ActiveItems()));
            *(0x3B0B00B) = 1;
            L_1F8BFD4:
            if (this.ItemList == 0) goto L_1F8BFEC;
            return MEM64(this.ItemList + 0x40);
            L_1F8BFEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8BFF0 Offset: 0x1F8BFF0
        public void RegisterColumnHeader(MessagesUI.SortMode sortMode, TradeMenuColumnHeader t)
        {
            if ((*(0x3B0B00C) & 1) != 0) {
                x1 = sortMode;
                x19 = t;
                x2 = t;
                x20 = sortMode;
                x21 = this;
                goto L_1F8C028;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<MessagesUI.SortMode, TradeMenuColumnHeader>.set_Item()));
            *(0x3B0B00C) = 1;
            L_1F8C028:
            if (this.columnHeaders == 0) {
                x0 = this.columnHeaders;
                goto L_1F8C054;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.set_Item(this.columnHeaders, sortMode, t); // tail call
            return;
            L_1F8C054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8C058 Offset: 0x1F8C058
        public void SortItems(MessagesUI.SortMode sortMode)
        {
            if (this.ItemComparer == 0) {
                x0 = this;
                x1 = sortMode;
                goto L_1F8C090;
            }
            if (MEM32(this.ItemComparer + 0x10) != sortMode) {
                x8 = this.ItemComparer;
                goto L_1F8C080;
            }
            MEM32(this.ItemComparer + 0x14) = (-MEM32(this.ItemComparer + 0x14));
            goto L_1F8C084;
            L_1F8C080:
            MEM32(x8 + 0x10) = sortMode;
            L_1F8C084:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1F8C090:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F8C094 Offset: 0x1F8C094
        public PlayerActiveMessage SwitchItem(PlayerActiveMessage curCargoClass, int movement)
        {
            if ((*(0x3B0B00D) & 1) != 0) {
                x1 = curCargoClass;
                x19 = this;
                x2 = movement;
                x20 = movement;
                x21 = curCargoClass;
                goto L_1F8C0E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Item()));
            *(0x3B0B00D) = 1;
            L_1F8C0E4:
            t1 = Pixelfactor.IP.UI.MessagesUI.get_ActiveItems(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8C188;
            }
            t2 = System.Collections.Generic.List<object>.IndexOf(t1, curCargoClass);
            t3 = Pixelfactor.IP.UI.MessagesUI.get_ActiveItems(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8C188;
            }
            t4 = Pixelfactor.Maths.WrapValue((t2 + movement), 0, MEM32(t3 + 0x18));
            if (((t4 >> 31) & 1) != 0) goto L_1F8C174;
            t5 = Pixelfactor.IP.UI.MessagesUI.get_ActiveItems(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F8C188;
            }
            if (t4 >= MEM32(t5 + 0x18)) goto L_1F8C174;
            t6 = Pixelfactor.IP.UI.MessagesUI.get_ActiveItems(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F8C188;
            }
            return System.Collections.Generic.List<object>.get_Item(t6, t4); // tail call
            L_1F8C174:
            return 0;
            L_1F8C188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8C18C Offset: 0x1F8C18C
        protected override void awake()
        {
            if ((*(0x3B0B00E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.MessagesUI.MessageComparer));
                goto L_1F8C1E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MessagesUI.MessageComparer));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessagesUI.DeleteUnimportantButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessagesUI.MarkAllAsReadButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0B00E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.MessagesUI.MessageComparer));
            L_1F8C1E8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F8C2C8;
            MEM64(x0 + 0x10) = f0;
            System.Object.ctor(x0);
            this.ItemComparer = x0;
            IL2CPP_WRITE_BARRIER((this + 0xD0), x0);
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.DeleteUnimportantButton == 0) goto L_1F8C2C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F8C2C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessagesUI.DeleteUnimportantButtonClick()));
            if (MEM64(this.DeleteUnimportantButton + 0xF8) == 0) goto L_1F8C2C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeleteUnimportantButton + 0xF8), x0);
            if (this.MarkAllAsReadButton == 0) goto L_1F8C2C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F8C2C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.MessagesUI.MarkAllAsReadButtonClick()));
            if (MEM64(this.MarkAllAsReadButton + 0xF8) == 0) goto L_1F8C2C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.MarkAllAsReadButton + 0xF8), x0); // tail call
            return;
            L_1F8C2C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8C2DC Offset: 0x1F8C2DC
        private void MarkAllAsReadButtonClick()
        {
            if ((*(0x3B0B00F) & 1) != 0) {
                x19 = this;
                goto L_1F8C314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<PlayerActiveMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B00F) = 1;
            L_1F8C314:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8C3DC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x4B0);
                goto L_1F8C344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x4B0);
            L_1F8C344:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8C3D0;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8C3DC;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = MEM64(t3 + 0x4B0);
                goto L_1F8C3DC;
            }
            t4 = Pixelfactor.IP.Engine.GamePlayer.get_Messages(MEM64(t3 + 0x4B0));
            t5 = System.Linq.Enumerable.ToArray<object>(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F8C3DC;
            }
            if (MEM32(t5 + 0x18) < 1) goto L_1F8C3BC;
            x0 = t5;
            x10 = (t5 + 0x20);
            x11 = 1;
            x8 = MEM32(t5 + 0x18);
            x9 = 0;
            L_1F8C3A4:
            if (MEM64(x10[x9]) == 0) goto L_1F8C3DC;
            MEM8(MEM64(x10[x9]) + 0x38) = x11;
            if ((x9 + 1) < x8) {
                x9 = (x9 + 1);
                goto L_1F8C3A4;
            }
            L_1F8C3BC:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1F8C3D0:
            return;
            L_1F8C3DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8C3E0 Offset: 0x1F8C3E0
        private void DeleteUnimportantButtonClick()
        {
            if ((*(0x3B0B010) & 1) != 0) {
                x19 = this;
                goto L_1F8C41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<PlayerActiveMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B010) = 1;
            L_1F8C41C:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8C51C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x4B0);
                goto L_1F8C44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x4B0);
            L_1F8C44C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8C50C;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8C51C;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = MEM64(t3 + 0x4B0);
                goto L_1F8C51C;
            }
            t4 = Pixelfactor.IP.Engine.GamePlayer.get_Messages(MEM64(t3 + 0x4B0));
            t5 = System.Linq.Enumerable.ToArray<object>(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F8C51C;
            }
            if (MEM32(t5 + 0x18) < 1) goto L_1F8C4F8;
            x0 = t5;
            x20 = t5;
            x22 = 0;
            x8 = MEM32(t5 + 0x18);
            L_1F8C4A8:
            if (x22 >= x8) goto L_1F8C520;
            if (MEM64((x20 + x22) + 0x20) == 0) goto L_1F8C51C;
            if (MEM8(MEM64((x20 + x22) + 0x20) + 0x10) == 0) goto L_1F8C4E8;
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F8C51C;
            }
            if (MEM64(t6 + 0x4B0) == 0) {
                x0 = MEM64(t6 + 0x4B0);
                goto L_1F8C51C;
            }
            Pixelfactor.IP.Engine.GamePlayer.RemoveMessage(MEM64(t6 + 0x4B0), MEM64((x20 + x22) + 0x20));
            L_1F8C4E8:
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F8C4A8;
            }
            L_1F8C4F8:
            Pixelfactor.IP.UI.MessagesUI.RefreshIfAnyMessagesElseNavigateBack(this); // tail call
            return;
            L_1F8C50C:
            return;
            L_1F8C51C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8C520:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F8C524 Offset: 0x1F8C524
        private void RefreshIfAnyMessagesElseNavigateBack()
        {
            t1 = Pixelfactor.IP.UI.Screens.PlayerMessagesHelper.HasAnyMessages();
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_1F8C548;
            }
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
            L_1F8C548:
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(this); // tail call
            return;
        }

        // RVA: 0x1F8C558 Offset: 0x1F8C558
        protected override void update()
        {
            if ((*(0x3B0B011) & 1) != 0) {
                x19 = this;
                goto L_1F8C5C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<PlayerActiveMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<PlayerActiveMessage, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessagesUI.<>c.<update>b__20_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MessagesUI.<>c.<update>b__20_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MessagesUI.<>c));
            *(0x3B0B011) = 1;
            L_1F8C5C8:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8C7EC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x4B0);
                goto L_1F8C604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x4B0);
            L_1F8C604:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8C7D8;
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8C7EC;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = MEM64(t3 + 0x4B0);
                goto L_1F8C7EC;
            }
            t4 = Pixelfactor.IP.Engine.GamePlayer.get_Messages(MEM64(t3 + 0x4B0));
            if (MEM32(typeof(Pixelfactor.IP.UI.MessagesUI.<>c) + 0xE0) != 0) {
                x20 = this.MarkAllAsReadButton;
                x21 = t4;
                x24 = &slot(typeof(Pixelfactor.IP.UI.MessagesUI.<>c));
                x8 = typeof(Pixelfactor.IP.UI.MessagesUI.<>c);
                goto L_1F8C660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.MessagesUI.<>c));
            x20 = this.MarkAllAsReadButton;
            x21 = t4;
            x24 = &slot(typeof(Pixelfactor.IP.UI.MessagesUI.<>c));
            x8 = typeof(Pixelfactor.IP.UI.MessagesUI.<>c);
            L_1F8C660:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                x25 = &slot(typeof(System.Func<PlayerActiveMessage, bool>));
                goto L_1F8C6CC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x25 = &slot(typeof(System.Func<PlayerActiveMessage, bool>));
                goto L_1F8C688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x25 = &slot(typeof(System.Func<PlayerActiveMessage, bool>));
            x8 = MEM64(x24);
            L_1F8C688:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F8C7EC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.MessagesUI.<>c.<update>b__20_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1F8C6CC:
            t5 = System.Linq.Enumerable.Count<object>(x21, x22);
            if (x20 == 0) {
                x0 = t5;
                goto L_1F8C7EC;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t5 > 0 ? 1 : 0));
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F8C7EC;
            }
            if (MEM64(t6 + 0x4B0) == 0) {
                x0 = MEM64(t6 + 0x4B0);
                goto L_1F8C7EC;
            }
            t7 = Pixelfactor.IP.Engine.GamePlayer.get_Messages(MEM64(t6 + 0x4B0));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = t7;
                x20 = this.DeleteUnimportantButton;
                x23 = &slot(methodof(System.Linq.Enumerable.Count<PlayerActiveMessage>()));
                x8 = MEM64(x24);
                goto L_1F8C73C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = t7;
            x20 = this.DeleteUnimportantButton;
            x23 = &slot(methodof(System.Linq.Enumerable.Count<PlayerActiveMessage>()));
            x8 = MEM64(x24);
            L_1F8C73C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1F8C7A0;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1F8C75C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x24);
            L_1F8C75C:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F8C7EC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.MessagesUI.<>c.<update>b__20_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1F8C7A0:
            t8 = System.Linq.Enumerable.Count<object>(x19, x21);
            if (x20 == 0) {
                x0 = t8;
                goto L_1F8C7EC;
            }
            UnityEngine.UI.Selectable.set_interactable(x20, (t8 > 0 ? 1 : 0)); // tail call
            return;
            L_1F8C7D8:
            return;
            L_1F8C7EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8C7F0 Offset: 0x1F8C7F0
        protected override void start()
        {
            if ((*(0x3B0B012) & 1) != 0) {
                x19 = this;
                goto L_1F8C828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<MessagesUI.SortMode, TradeMenuColumnHeader>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<MessagesUI.SortMode, TradeMenuColumnHeader>.get_Item()));
            *(0x3B0B012) = 1;
            L_1F8C828:
            Pixelfactor.IP.UI.Screens.ScreenBase.start(this);
            if (this.ItemComparer == 0) goto L_1F8C8B0;
            if (this.columnHeaders == 0) {
                x0 = this.columnHeaders;
                goto L_1F8C8B0;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.ContainsKey(this.columnHeaders, MEM32(this.ItemComparer + 0x10));
            if ((t1 & 1) == 0) goto L_1F8C88C;
            if (this.ItemComparer == 0) {
                x0 = t1;
                goto L_1F8C8B0;
            }
            if (this.columnHeaders == 0) {
                x0 = this.columnHeaders;
                goto L_1F8C8B0;
            }
            t2 = System.Collections.Generic.Dictionary<Int32Enum, object>.get_Item(this.columnHeaders, MEM32(this.ItemComparer + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F8C8B0;
            }
            Pixelfactor.IP.UI.Screens.CargoTrade.TradeMenuColumnHeader.PositionFilterGraphic(t2);
            L_1F8C88C:
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8C8B0;
            }
            Pixelfactor.IP.UI.MessagesUI.set_LocalPlayer(this, MEM64(t3 + 0x4B0)); // tail call
            return;
            L_1F8C8B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8C8B4 Offset: 0x1F8C8B4
        protected override void onEnable()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onEnable(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8C8E4;
            }
            Pixelfactor.IP.UI.MessagesUI.set_LocalPlayer(this, MEM64(t1 + 0x4B0)); // tail call
            return;
            L_1F8C8E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8C8E8 Offset: 0x1F8C8E8
        protected override void onDisable()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onDisable(this);
            Pixelfactor.IP.UI.MessagesUI.set_LocalPlayer(this, 0); // tail call
            return;
        }

        // RVA: 0x1F8C908 Offset: 0x1F8C908
        protected override void onDestroy()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onDestroy(this);
            Pixelfactor.IP.UI.MessagesUI.set_LocalPlayer(this, 0); // tail call
            return;
        }

        // RVA: 0x1F8C928 Offset: 0x1F8C928
        protected override void refresh()
        {
            if ((*(0x3B0B013) & 1) != 0) {
                x19 = this;
                goto L_1F8C954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>.Refresh()));
            *(0x3B0B013) = 1;
            L_1F8C954:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t1 == 0) goto L_1F8C990;
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1F8C99C;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList); // tail call
            return;
            L_1F8C990:
            return;
            L_1F8C99C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8C9A0 Offset: 0x1F8C9A0
        private void LocalPlayer_MessagedAddRemoved(GamePlayer sender, PlayerActiveMessage m, bool added)
        {
            if ((*(0x3B0B014) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = m;
                x3 = added;
                goto L_1F8C9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>.Refresh()));
            *(0x3B0B014) = 1;
            L_1F8C9CC:
            if (this.ItemList == 0) {
                x0 = this.ItemList;
                goto L_1F8C9EC;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.ItemList); // tail call
            return;
            L_1F8C9EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8C9F0 Offset: 0x1F8C9F0
        public void .ctor()
        {
            if ((*(0x3B0B015) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<MessagesUI.SortMode, TradeMenuColumnHeader>));
                goto L_1F8CA30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<MessagesUI.SortMode, TradeMenuColumnHeader>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<MessagesUI.SortMode, TradeMenuColumnHeader>));
            *(0x3B0B015) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<MessagesUI.SortMode, TradeMenuColumnHeader>));
            L_1F8CA30:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F8CA74;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.columnHeaders = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), x0);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_1F8CA74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
