// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1113
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class GamePlayer : MonoBehaviour
    {
        // ---- Fields ----
        public GamePlayerStats Stats; // 0x18
        public const int MaxXpLevel = 30;
        public static int MsgIdCounter; // 0x0
        private Mission activeMission; // 0x20
        private List<GamePlayer.delayedMessage> delayedMessages; // 0x28
        private EngineASX engine; // 0x30
        private List<PlayerActiveMessage> messageList; // 0x38
        private Dictionary<int, PlayerActiveMessage> messagesById; // 0x40
        private Person person; // 0x48
        private HashSet<int> visitedUnits; // 0x50
        private int xp; // 0x58
        private int xpLevel; // 0x5C
        private GamePlayer.MessageAddRemovedHandler MessagedAddRemoved; // 0x60

        // ---- Methods ----

        // RVA: 0x1F1B558 Offset: 0x1F1B558
        public void add_MessagedAddRemoved(GamePlayer.MessageAddRemovedHandler value)
        {
            if ((*(0x3B0AB56) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F1B58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler));
            *(0x3B0AB56) = 1;
            L_1F1B58C:
            x20 = (this + 0x60);
            x21 = this.MessagedAddRemoved;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler));
            L_1F1B598:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F1B5C0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F1B5EC;
            }
            x8 = t1;
            L_1F1B5C0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F1B598;
            }
            return;
            L_1F1B5EC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F1B5F4 Offset: 0x1F1B5F4
        public void remove_MessagedAddRemoved(GamePlayer.MessageAddRemovedHandler value)
        {
            if ((*(0x3B0AB57) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F1B628;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler));
            *(0x3B0AB57) = 1;
            L_1F1B628:
            x20 = (this + 0x60);
            x21 = this.MessagedAddRemoved;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer.MessageAddRemovedHandler));
            L_1F1B634:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F1B65C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F1B688;
            }
            x8 = t1;
            L_1F1B65C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F1B634;
            }
            return;
            L_1F1B688:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F1B690 Offset: 0x1F1B690
        public int get_Level()
        {
            return this.xpLevel;
        }

        // RVA: 0x1F1B698 Offset: 0x1F1B698
        public void set_Level(int value)
        {
            this.xpLevel = value;
            return;
        }

        // RVA: 0x1F1B6A0 Offset: 0x1F1B6A0
        public int get_XP()
        {
            return this.xp;
        }

        // RVA: 0x1F1B6A8 Offset: 0x1F1B6A8
        public void set_XP(int value)
        {
            this.xp = (value & ~ value);
            return;
        }

        // RVA: 0x1F1B6B4 Offset: 0x1F1B6B4
        public PlayerWaypointController get_WaypointController()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1F1B6CC;
            }
            return MEM64(this.engine + 0x658);
            L_1F1B6CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1B6D0 Offset: 0x1F1B6D0
        public Person get_Person()
        {
            return this.person;
        }

        // RVA: 0x1F1B6D8 Offset: 0x1F1B6D8
        public Faction get_Faction()
        {
            if (this.person == 0) {
                x0 = this;
                goto L_1F1B6F0;
            }
            return MEM64(this.person + 0x88);
            L_1F1B6F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1B6F4 Offset: 0x1F1B6F4
        public IEnumerable<Unit> get_VisitedUnits()
        {
            if ((*(0x3B0AB58) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29));
                goto L_1F1B728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29));
            *(0x3B0AB58) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer.<get_VisitedUnits>d__29));
            L_1F1B728:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F1B774;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            return x0;
            L_1F1B774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1B7AC Offset: 0x1F1B7AC
        public IEnumerable<PlayerActiveMessage> get_Messages()
        {
            if ((*(0x3B0AB59) & 1) != 0) {
                x19 = this;
                goto L_1F1B7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>.get_Values()));
            *(0x3B0AB59) = 1;
            L_1F1B7D8:
            if (this.messagesById == 0) {
                x0 = this.messagesById;
                goto L_1F1B7F8;
            }
            return System.Collections.Generic.Dictionary<int, object>.get_Values(this.messagesById); // tail call
            L_1F1B7F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1B7FC Offset: 0x1F1B7FC
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1F1B804 Offset: 0x1F1B804
        public Sector get_Sector()
        {
            if (this.person == 0) {
                x0 = this.person;
                goto L_1F1B818;
            }
            return Pixelfactor.IP.Engine.Person.get_Sector(this.person); // tail call
            L_1F1B818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1B89C Offset: 0x1F1B89C
        public int get_UnreadMessageCount()
        {
            if ((*(0x3B0AB5A) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F1B8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Item()));
            *(0x3B0AB5A) = 1;
            x20 = 0x3b0a000;
            L_1F1B8D8:
            if (this.messageList == 0) {
                x0 = this.messageList;
                goto L_1F1B924;
            }
            x0 = this.messageList;
            x20 = 0;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Item()));
            L_1F1B8F0:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F1B928;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F1B924;
            }
            if (this.messageList != 0) {
                x0 = this.messageList;
                x20 = (x20 + (MEM8(t1 + 0x38) ^ 1));
                x21 = (x21 + 1);
                goto L_1F1B8F0;
            }
            x0 = this.messageList;
            x20 = (x20 + (MEM8(t1 + 0x38) ^ 1));
            L_1F1B924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1B928:
            return x20;
        }

        // RVA: 0x1F1B93C Offset: 0x1F1B93C
        public bool get_HasUnreadMessages()
        {
            if ((*(0x3B0AB5B) & 1) != 0) {
                x19 = this;
                goto L_1F1B974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Item()));
            *(0x3B0AB5B) = 1;
            L_1F1B974:
            if (this.messageList == 0) {
                x0 = this.messageList;
                goto L_1F1B9B8;
            }
            x0 = this.messageList;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Item()));
            L_1F1B988:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F1B9BC;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F1B9B8;
            }
            if (MEM8(t1 + 0x38) == 0) goto L_1F1B9C4;
            if (this.messageList != 0) {
                x0 = this.messageList;
                x20 = (x20 + 1);
                goto L_1F1B988;
            }
            x0 = this.messageList;
            L_1F1B9B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1B9BC:
            x0 = 0;
            goto L_1F1B9C8;
            L_1F1B9C4:
            x0 = 1;
            L_1F1B9C8:
            return x0;
        }

        // RVA: 0x1F1B9D4 Offset: 0x1F1B9D4
        public Mission get_ActiveMission()
        {
            return this.activeMission;
        }

        // RVA: 0x1F1B9DC Offset: 0x1F1B9DC
        public void set_ActiveMission(Mission value)
        {
            if ((*(0x3B0AB5C) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F1BA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB5C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F1BA4C:
            local_70 = 0;
            local_78 = 0;
            local_68 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x20);
                x22 = this.activeMission;
                goto L_1F1BA6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x20);
            x22 = this.activeMission;
            L_1F1BA6C:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F1BB4C;
            this.activeMission = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (this.engine == 0) goto L_1F1BB64;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x658);
                goto L_1F1BAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.engine + 0x658);
            L_1F1BAAC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F1BB4C;
            if (this.engine == 0) {
                x0 = t2;
                goto L_1F1BB64;
            }
            if (MEM64(this.engine + 0x658) == 0) {
                x0 = t2;
                goto L_1F1BB64;
            }
            if (MEM64(MEM64(this.engine + 0x658) + 0x30) == 0) {
                x0 = MEM64(MEM64(this.engine + 0x658) + 0x30);
                goto L_1F1BB64;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.engine + 0x658) + 0x30));
            x0 = t3;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            L_1F1BAFC:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x68));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F1BB40;
            }
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (0 == 0) {
                x0 = 0;
                goto L_1F1BB60;
            }
            local_0 = f0;
            local_8 = local_38;
            local_20 = local_50;
            Pixelfactor.IP.Engine.PlayerWaypointPath.set_Waypoint(0, sp);
            goto L_1F1BAFC;
            L_1F1BB40:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x68));
            L_1F1BB4C:
            return;
            L_1F1BB60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1BB64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1BB70;
            L_1F1BB70:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F1BBA8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x68));
            if (MEM64(t5) == 0) goto L_1F1BB4C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F1BBA8:
            x20 = 0;
            goto L_1F1BBB4;
            L_1F1BBB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x68));
            if (x20 != 0) goto L_1F1BBCC;
            _Unwind_Resume(x19);
            L_1F1BBCC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F1BBD8 Offset: 0x1F1BBD8
        public static int CalculateLevelUpXP(int level)
        {
            t1 = powf(((float)(level) * *(0x2B42584)), ?);
            return ((t1 / 0x42c80000) == 0x7f800000 ? 0 : (((int)((t1 / 0x42c80000))) * 0x64));
        }

        // RVA: 0x1F1BC24 Offset: 0x1F1BC24
        public static int CalculateRemainingLevelUpXP(int curLevel, int curXp)
        {
            if ((*(0x3B0AB5D) & 1) != 0) {
                x1 = curXp;
                x19 = curXp;
                x20 = curLevel;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
                goto L_1F1BC60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer));
            *(0x3B0AB5D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
            L_1F1BC60:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F1BC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F1BC70:
            t1 = powf(((float)(curLevel) * *(0x2B42584)), ?);
            return (((t1 / 0x42c80000) == 0x7f800000 ? 0 : (((int)((t1 / 0x42c80000))) * 0x64)) - curXp);
        }

        // RVA: 0x1F1BCC4 Offset: 0x1F1BCC4
        public void Awake()
        {
            if ((*(0x3B0AB5E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F1BD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AB5E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F1BD04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F1BD14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F1BD14:
            if (*(0x3B067FB) != 0) goto L_1F1BD34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F1BD34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Person>()));
                goto L_1F1BD50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Person>()));
            L_1F1BD50:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(MEM64(x0 + 0xB8) + 0x10));
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.person = t1;
            IL2CPP_WRITE_BARRIER((this + 0x48), t1);
        }

        // RVA: 0x1F1BD90 Offset: 0x1F1BD90
        public void CreateStatsIfNull()
        {
            if ((*(0x3B0AB5F) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F1BDE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<GamePlayerStats>()));
            IL2CPP_RUNTIME_CLASS_INIT("Stats" /* string literal */);
            *(0x3B0AB5F) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F1BDE0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.Stats;
                goto L_1F1BDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.Stats;
            L_1F1BDF8:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F1BE6C;
            t2 = UnityEngine.Component.get_transform(this);
            t3 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t2);
            this.Stats = t3;
            IL2CPP_WRITE_BARRIER(x20, t3);
            if (this.Stats == 0) {
                x0 = this.Stats;
                goto L_1F1BE7C;
            }
            t4 = UnityEngine.Component.get_gameObject(this.Stats);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F1BE7C;
            }
            UnityEngine.Object.set_name(t4, "Stats" /* string literal */); // tail call
            return;
            L_1F1BE6C:
            return;
            L_1F1BE7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1BE80 Offset: 0x1F1BE80
        public void AddXp(int xp)
        {
            if ((*(0x3B0AB60) & 1) != 0) {
                x0 = this;
                x1 = xp;
                x19 = this;
                x20 = xp;
                goto L_1F1BEC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("Added {0} XP" /* string literal */);
            *(0x3B0AB60) = 1;
            L_1F1BEC0:
            if (xp == 0) goto L_1F1BFB0;
            this.xp = ((this.xp + xp) & ~ (this.xp + xp));
            if (*(0x3B067FC) != 0) goto L_1F1BEF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F1BEF4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F1BFC0;
            local_c = xp;
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("Added {0} XP" /* string literal */, x0);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = t1;
                goto L_1F1BFC0;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), t1, 0, 0);
            if (this.xpLevel > 0x1d) goto L_1F1BFB0;
            t2 = Pixelfactor.IP.Engine.GamePlayer.CalculateLevelUpXP(this);
            if (this.xp < t2) goto L_1F1BFB0;
            L_1F1BF80:
            this.xpLevel = (this.xpLevel + 1);
            if ((this.xpLevel + 1) > 0x1d) goto L_1F1BFA8;
            t3 = Pixelfactor.IP.Engine.GamePlayer.CalculateLevelUpXP(this);
            if (this.xp >= t3) goto L_1F1BF80;
            L_1F1BFA8:
            Pixelfactor.IP.Engine.GamePlayer.ShowLevelUpMessage(this);
            L_1F1BFB0:
            return;
            L_1F1BFC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1BFC4 Offset: 0x1F1BFC4
        public void LevelUp()
        {
            this.xpLevel = (this.xpLevel + 1);
            return;
        }

        // RVA: 0x1F1BFD4 Offset: 0x1F1BFD4
        public bool CanLevelUp()
        {
            return (this.xpLevel < 0x1e ? 1 : 0);
        }

        // RVA: 0x1F1BFE4 Offset: 0x1F1BFE4
        public int CalculateLevelUpXP()
        {
            if ((*(0x3B0AB61) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
                goto L_1F1C018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer));
            *(0x3B0AB61) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
            L_1F1C018:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x19 = this.xpLevel;
                goto L_1F1C02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.xpLevel;
            L_1F1C02C:
            t1 = powf(((float)(x19) * *(0x2B42584)), ?);
            return ((t1 / 0x42c80000) == 0x7f800000 ? 0 : (((int)((t1 / 0x42c80000))) * 0x64));
        }

        // RVA: 0x1F1C150 Offset: 0x1F1C150
        public int CalculateRemainingLevelUpXP()
        {
            if ((*(0x3B0AB62) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
                goto L_1F1C184;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer));
            *(0x3B0AB62) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
            L_1F1C184:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.xpLevel;
                x20 = this.xp;
                goto L_1F1C198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.xpLevel;
            x20 = this.xp;
            L_1F1C198:
            return Pixelfactor.IP.Engine.GamePlayer.CalculateRemainingLevelUpXP(x19, x20); // tail call
        }

        // RVA: 0x1F1C1AC Offset: 0x1F1C1AC
        public int GetUniqueMessageId()
        {
            if ((*(0x3B0AB63) & 1) != 0) {
                x0 = this;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
                goto L_1F1C1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer));
            *(0x3B0AB63) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
            L_1F1C1F0:
            x22 = &slot(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>.ContainsKey()));
            x8 = MEM64(x21);
            L_1F1C1FC:
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = this.messagesById;
                goto L_1F1C210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = this.messagesById;
            L_1F1C210:
            if (x20 == 0) goto L_1F1C270;
            t1 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(x20, MEM32(MEM64(MEM64(x21) + 0xB8)));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x21);
                goto L_1F1C248;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            x8 = MEM64(x21);
            L_1F1C248:
            if ((x20 & 1) == 0) {
                x0 = MEM32(MEM64(x8 + 0xB8));
                goto L_1F1C260;
            }
            MEM32(MEM64(x8 + 0xB8)) = (MEM32(MEM64(x8 + 0xB8)) + 1);
            x0 = MEM32(MEM64(x8 + 0xB8));
            goto L_1F1C1FC;
            L_1F1C260:
            return x0;
            L_1F1C270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1C274 Offset: 0x1F1C274
        public bool RegisterUnitVisited(Unit unit)
        {
            if ((*(0x3B0AB64) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F1C2BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB64) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F1C2BC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F1C2CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F1C2CC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1F1C30C;
            if (unit == 0) {
                x0 = t1;
                goto L_1F1C320;
            }
            if (this.visitedUnits == 0) {
                x0 = this.visitedUnits;
                goto L_1F1C320;
            }
            return System.Collections.Generic.HashSet<int>.Add(this.visitedUnits, MEM32(unit + 0xD8)); // tail call
            L_1F1C30C:
            return 0;
            L_1F1C320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1C324 Offset: 0x1F1C324
        public bool IsUnitVisited(Unit unit)
        {
            if ((*(0x3B0AB65) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F1C354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0AB65) = 1;
            L_1F1C354:
            if (unit == 0) goto L_1F1C37C;
            if (this.visitedUnits == 0) {
                x0 = this.visitedUnits;
                goto L_1F1C37C;
            }
            return System.Collections.Generic.HashSet<int>.Contains(this.visitedUnits, MEM32(unit + 0xD8)); // tail call
            L_1F1C37C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1C380 Offset: 0x1F1C380
        public void TrimInvalidVisitedUnits()
        {
            if ((*(0x3B0AB66) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Linq.Enumerable.ToArray<int>()));
                goto L_1F1C3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB66) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.ToArray<int>()));
            L_1F1C3E0:
            t1 = System.Linq.Enumerable.ToArray<int>(this.visitedUnits);
            if (this.visitedUnits == 0) {
                x0 = t1;
                goto L_1F1C4BC;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.visitedUnits);
            if (t1 == 0) goto L_1F1C4BC;
            if (MEM64(t1 + 0x18) < 1) goto L_1F1C4A8;
            x20 = t1;
            x22 = 0;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x25 = (t1 + 0x20);
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_1F1C438:
            if (x22 >= x8) goto L_1F1C4C0;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F1C4BC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(this.engine, MEM32(x25[x22]));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t2;
                goto L_1F1C46C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t2;
            L_1F1C46C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F1C498;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1F1C4BC;
            }
            if (this.visitedUnits == 0) {
                x0 = this.visitedUnits;
                goto L_1F1C4BC;
            }
            t4 = System.Collections.Generic.HashSet<int>.Add(this.visitedUnits, MEM32(x21 + 0xD8));
            x0 = t4;
            L_1F1C498:
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F1C438;
            }
            L_1F1C4A8:
            return;
            L_1F1C4BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1C4C0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F1C4C4 Offset: 0x1F1C4C4
        public void VisitAllUnits()
        {
            if ((*(0x3B0AB67) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F1C510;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.GamePlayer.<VisitAllUnits>b__56_0()));
            *(0x3B0AB67) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F1C510:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F1C520;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F1C520:
            if (*(0x3B067FB) != 0) goto L_1F1C540;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F1C540:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_1F1C55C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_1F1C55C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F1C5A8;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.GamePlayer.<VisitAllUnits>b__56_0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F1C5A8;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_1F1C5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1C5AC Offset: 0x1F1C5AC
        public void AddMessage(MessageTemplate messageTemplate, bool notifications = True, bool important = False)
        {
            if ((*(0x3B0AB68) & 1) != 0) {
                x1 = messageTemplate;
                x19 = important;
                x2 = notifications;
                x20 = this;
                x21 = notifications;
                x22 = messageTemplate;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                x3 = important;
                goto L_1F1C5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            *(0x3B0AB68) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1F1C5F4:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1F1C64C;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM8(x0 + 0x10) = 1;
            MEM64(x0 + 0x28) = messageTemplate;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), messageTemplate);
            MEM8(x0 + 0x38) = 0;
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(this, x0, (notifications & 1), (important & 1)); // tail call
            return;
            L_1F1C64C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1C7E0 Offset: 0x1F1C7E0
        public void AddMessage(string messageText, bool notifications = True, bool important = False)
        {
            if ((*(0x3B0AB69) & 1) != 0) {
                x1 = messageText;
                x19 = important;
                x2 = notifications;
                x20 = this;
                x21 = notifications;
                x22 = messageText;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                x3 = important;
                goto L_1F1C828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            *(0x3B0AB69) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1F1C828:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1F1C874;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x30) = messageText;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), messageText);
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(this, x0, (notifications & 1), (important & 1)); // tail call
            return;
            L_1F1C874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1C878 Offset: 0x1F1C878
        public void AddMessage(string from, string to, string subject, string messageText, bool notifications = True, bool important = False)
        {
            if ((*(0x3B0AB6A) & 1) != 0) {
                x1 = from;
                x19 = important;
                x2 = to;
                x20 = notifications;
                x21 = this;
                x22 = subject;
                x23 = from;
                x24 = to;
                x26 = messageText;
                x27 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                x3 = subject;
                x4 = messageText;
                x5 = notifications;
                x6 = important;
                goto L_1F1C8D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            *(0x3B0AB6A) = 1;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1F1C8D0:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1F1C950;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x30) = messageText;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), messageText);
            MEM64(x0 + 0x90) = to;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), to);
            MEM64(x0 + 0x20) = from;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), from);
            MEM64(x0 + 0x60) = subject;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), subject);
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(this, x0, (notifications & 1), (important & 1)); // tail call
            return;
            L_1F1C950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1C650 Offset: 0x1F1C650
        public void AddMessage(PlayerActiveMessage message, bool notifications = True, bool important = False)
        {
            if ((*(0x3B0AB6B) & 1) != 0) {
                x1 = message;
                x19 = this;
                x2 = notifications;
                x20 = important;
                x21 = message;
                x22 = notifications;
                x3 = important;
                goto L_1F1C6B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Message received" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("New message: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Null message" /* string literal */);
            *(0x3B0AB6B) = 1;
            L_1F1C6B0:
            if (message == 0) goto L_1F1C6F0;
            Pixelfactor.IP.Engine.GamePlayer.AddMessageInternal(this, message);
            if ((notifications & 1) == 0) goto L_1F1C72C;
            t1 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetSubjectText(message);
            t2 = System.String.IsNullOrWhiteSpace(t1);
            if ((t2 & 1) == 0) {
                x21 = t1;
                goto L_1F1C73C;
            }
            x0 = t2;
            x21 = "Message received" /* string literal */;
            goto L_1F1C758;
            L_1F1C6F0:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Null message" /* string literal */);
                goto L_1F1C710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Null message" /* string literal */);
            L_1F1C710:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F1C72C:
            return;
            L_1F1C73C:
            t3 = System.String.Concat("New message: " /* string literal */, x21);
            x0 = t3;
            x21 = t3;
            L_1F1C758:
            if (*(0x3B067FC) != 0) goto L_1F1C778;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F1C778:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F1C7C0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1F1C7C0;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), x21, 0, 0);
            if (this.engine == 0) goto L_1F1C7C0;
            if ((x20 & 1) == 0) {
                x8 = this.engine;
                goto L_1F1C7C4;
            }
            if (MEM64(this.engine + 0x4C0) != 0) goto L_1F1C7CC;
            x0 = MEM64(this.engine + 0x4C0);
            L_1F1C7C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1C7C4:
            if (MEM64(x8 + 0x4C8) == 0) {
                x0 = MEM64(x8 + 0x4C8);
                goto L_1F1C7C0;
            }
            L_1F1C7CC:
            UnityEngine.AudioSource.Play(MEM64(x8 + 0x4C8)); // tail call
            return;
        }

        // RVA: 0x1F1CB8C Offset: 0x1F1CB8C
        public void AddMessageDelayed(PlayerActiveMessage message, float delay, bool notifications = True, bool important = False)
        {
            if ((*(0x3B0AB6C) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = message;
                x19 = this;
                x2 = delay;
                x20 = notifications;
                x21 = delay;
                x22 = message;
                x3 = notifications;
                x4 = important;
                goto L_1F1CBEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("Null message" /* string literal */);
            *(0x3B0AB6C) = 1;
            f8 = f0;
            L_1F1CBEC:
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            if (message == 0) goto L_1F1CCBC;
            local_20 = 0;
            local_28 = 0;
            local_18 = message;
            IL2CPP_WRITE_BARRIER((sp + 0x18), message);
            if (this.engine == 0) goto L_1F1CD2C;
            local_29 = (delay & 1);
            local_28 = (notifications & 1);
            local_20 = (MEM64(this.engine + 0x600) + ((int)(f8)));
            local_10 = (notifications & 1);
            local_0 = message;
            if (this.delayedMessages == 0) {
                x0 = this.delayedMessages;
                goto L_1F1CD2C;
            }
            local_30 = message;
            local_40 = (notifications & 1);
            MEM32(this.delayedMessages + 0x1C) = (MEM32(this.delayedMessages + 0x1C) + 1);
            if (MEM64(this.delayedMessages + 0x10) == 0) {
                x0 = this.delayedMessages;
                goto L_1F1CD2C;
            }
            if (MEM64(this.delayedMessages + 0x18) >= MEM32(MEM64(this.delayedMessages + 0x10) + 0x18)) {
                x0 = this.delayedMessages;
                x10 = methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>.Add());
                goto L_1F1CCF0;
            }
            MEM32(this.delayedMessages + 0x18) = (MEM64(this.delayedMessages + 0x18) + 1);
            MEM64((MEM64(this.delayedMessages + 0x10) + (MEM64(this.delayedMessages + 0x18) * 0x18)) + 0x30) = (notifications & 1);
            MEM64((MEM64(this.delayedMessages + 0x10) + (MEM64(this.delayedMessages + 0x18) * 0x18)) + 0x20) = message;
            IL2CPP_WRITE_BARRIER(((MEM64(this.delayedMessages + 0x10) + (MEM64(this.delayedMessages + 0x18) * 0x18)) + 0x20), 0);
            goto L_1F1CD14;
            L_1F1CCBC:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Null message" /* string literal */);
                goto L_1F1CCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Null message" /* string literal */);
            L_1F1CCDC:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            goto L_1F1CD14;
            L_1F1CCF0:
            local_50 = message;
            local_60 = (notifications & 1);
            System.Collections.Generic.List<GamePlayer.delayedMessage>.AddWithResize(x0, (sp + 0x50));
            L_1F1CD14:
            return;
            L_1F1CD2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1CD30 Offset: 0x1F1CD30
        public void RemoveMessage(PlayerActiveMessage message)
        {
            if ((*(0x3B0AB6D) & 1) != 0) {
                x1 = message;
                x19 = message;
                x20 = this;
                goto L_1F1CD6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.Remove()));
            *(0x3B0AB6D) = 1;
            L_1F1CD6C:
            if (message == 0) goto L_1F1CDD8;
            if (this.messagesById == 0) {
                x0 = this.messagesById;
                goto L_1F1CDE4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.Remove(this.messagesById, MEM32(message + 0x98));
            if ((t1 & 1) == 0) goto L_1F1CDD8;
            if (this.messageList == 0) {
                x0 = this.messageList;
                goto L_1F1CDE4;
            }
            System.Collections.Generic.List<object>.Remove(this.messageList, message);
            if (this.MessagedAddRemoved == 0) goto L_1F1CDD8;
            goto MEM64(this.MessagedAddRemoved + 0x18); // indirect jump / switch
            L_1F1CDD8:
            return;
            L_1F1CDE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1CDE8 Offset: 0x1F1CDE8
        public void TrimUnimportantMessages()
        {
            if ((*(0x3B0AB6E) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F1CE24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Item()));
            *(0x3B0AB6E) = 1;
            x20 = 0x3b0a000;
            L_1F1CE24:
            if (this.messageList == 0) {
                x0 = this.messageList;
                goto L_1F1CEB0;
            }
            if (cond_MI) goto L_1F1CEB4;
            x0 = this.messageList;
            x20 = (MEM32(this.messageList + 0x18) - 1);
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<PlayerActiveMessage>.get_Item()));
            L_1F1CE44:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F1CEB4;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F1CEB0;
            }
            if (MEM8(t1 + 0x10) == 0) goto L_1F1CEA0;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F1CEB0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F1CEB0;
            }
            if (x22 != MEM32(t2 + 0x230)) goto L_1F1CE9C;
            Pixelfactor.IP.Engine.GamePlayer.RemoveMessage(this, t1);
            goto L_1F1CEA0;
            L_1F1CE9C:
            x22 = (x22 + 1);
            L_1F1CEA0:
            if (x22 < 0) goto L_1F1CEB4;
            if (this.messageList != 0) {
                x0 = this.messageList;
                x20 = (x20 - 1);
                goto L_1F1CE44;
            }
            x0 = this.messageList;
            L_1F1CEB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1CEB4:
            return;
        }

        // RVA: 0x1F1CEC4 Offset: 0x1F1CEC4
        public PlayerActiveMessage GetMessageById(int id)
        {
            if ((*(0x3B0AB6F) & 1) != 0) {
                x1 = id;
                x19 = id;
                x20 = this;
                goto L_1F1CEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>.TryGetValue()));
            *(0x3B0AB6F) = 1;
            L_1F1CEF8:
            local_8 = 0;
            if (this.messagesById == 0) {
                x0 = this.messagesById;
                goto L_1F1CF38;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.messagesById, id, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1F1CF38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1CF3C Offset: 0x1F1CF3C
        public void SetCustomWaypointToUnit(Unit unit, bool autoRemove = True, bool showMsg = True)
        {
            if ((*(0x3B0AB70) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x2 = autoRemove;
                x20 = autoRemove;
                x21 = unit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                x3 = showMsg;
                goto L_1F1CF80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0AB70) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1F1CF80:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F1CF90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F1CF90:
            t1 = Pixelfactor.IP.Engine.WorldHelper.AllowSetWaypointToUnit(unit);
            if ((t1 & 1) == 0) goto L_1F1CFDC;
            Pixelfactor.IP.Engine.PlayerWaypoint.FromUnit(unit);
            local_0 = local_30;
            local_8 = local_38;
            local_20 = local_50;
            local_30 = local_30;
            local_38 = local_38;
            local_50 = local_50;
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypoint(this, (sp + 0x30), (autoRemove & 1), 1);
            L_1F1CFDC:
            return;
        }

        // RVA: 0x1F1D024 Offset: 0x1F1D024
        public void SetCustomWaypointToSectorPosition(Sector sector, Vector3 sectorPosition, bool autoRemove)
        {
            Pixelfactor.IP.Engine.PlayerWaypoint.FromSectorPosition(sector, 0);
            local_0 = local_30;
            local_8 = local_38;
            local_20 = local_50;
            local_30 = local_30;
            local_38 = local_38;
            local_50 = local_50;
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypoint(this, (sp + 0x30), (sectorPosition & 1), 1);
            return;
        }

        // RVA: 0x1F1D084 Offset: 0x1F1D084
        public void SetCustomWaypoint(PlayerWaypoint target)
        {
            local_20 = MEM64(target + 0x20);
            local_0 = MEM64(target);
            local_8 = MEM64(target + 0x8);
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypoint(this, sp, 0, 1);
            return;
        }

        // RVA: 0x1F1CFF0 Offset: 0x1F1CFF0
        public void SetCustomWaypoint(PlayerWaypoint target, bool autoRemove)
        {
            local_20 = MEM64(target + 0x20);
            local_0 = MEM64(target);
            local_8 = MEM64(target + 0x8);
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypoint(this, sp, (autoRemove & 1), 1);
            return;
        }

        // RVA: 0x1F1D33C Offset: 0x1F1D33C
        public bool IsCustomWaypoint(Unit unit)
        {
            if ((*(0x3B0AB71) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F1D388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB71) = 1;
            L_1F1D388:
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (this.engine == 0) goto L_1F1D444;
            if (MEM64(this.engine + 0x658) == 0) goto L_1F1D444;
            if (MEM64(MEM64(this.engine + 0x658) + 0x18) == 0) goto L_1F1D444;
            local_30 = MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x28);
            local_38 = MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x38);
            local_50 = MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x48);
            if (MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x28) == 0) goto L_1F1D42C;
            if (MEM64(MEM64(this.engine + 0x658) + 0x18) == 0) goto L_1F1D444;
            local_40 = MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x38);
            local_48 = MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x48);
            local_30 = MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x28);
            System.Nullable<PlayerWaypoint>.get_Value((sp + 0x30));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F1D418;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F1D418:
            t1 = UnityEngine.Object.op_Equality(x20, unit);
            x0 = t1;
            goto L_1F1D430;
            L_1F1D42C:
            x0 = 0;
            L_1F1D430:
            return (x0 & 1);
            L_1F1D444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1D448 Offset: 0x1F1D448
        public void ToggleCustomWaypoint(Unit unit)
        {
            if ((*(0x3B0AB72) & 1) != 0) {
                x19 = unit;
                x20 = this;
                goto L_1F1D478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AB72) = 1;
            L_1F1D478:
            t1 = Pixelfactor.IP.Engine.GamePlayer.IsCustomWaypoint(this, unit);
            if ((t1 & 1) != 0) goto L_1F1D4B0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F1D4A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F1D4A0:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathMarker(unit);
            if ((t2 & 1) == 0) goto L_1F1D4C0;
            L_1F1D4B0:
            Pixelfactor.IP.Engine.GamePlayer.ClearCustomWaypoint(this); // tail call
            return;
            L_1F1D4C0:
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToUnit(this, unit, 1, 0); // tail call
            return;
        }

        // RVA: 0x1F1D0B8 Offset: 0x1F1D0B8
        public void SetCustomWaypoint(PlayerWaypoint target, bool autoRemove, bool showMsg)
        {
            if ((*(0x3B0AB73) & 1) != 0) {
                x1 = target;
                x19 = target;
                x2 = autoRemove;
                x20 = showMsg;
                x21 = autoRemove;
                x22 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = showMsg;
                goto L_1F1D134;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Setting waypoint to unit that has no scene" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Waypoint set to {0}" /* string literal */);
            *(0x3B0AB73) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F1D134:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(target + 0x20);
                goto L_1F1D148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(target + 0x20);
            L_1F1D148:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_1F1D1BC;
            if (MEM64(target + 0x20) == 0) {
                x0 = t1;
                goto L_1F1D338;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(target + 0x20) + 0x20);
                goto L_1F1D178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(target + 0x20) + 0x20);
            L_1F1D178:
            t2 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t2 & 1) == 0) goto L_1F1D1BC;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x23 = &slot("Setting waypoint to unit that has no scene" /* string literal */);
                goto L_1F1D1AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x23 = &slot("Setting waypoint to unit that has no scene" /* string literal */);
            L_1F1D1AC:
            UnityEngine.Debug.LogError(MEM64(x23), this);
            L_1F1D1BC:
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_CustomUnitWaypoint(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(target + 0x20);
                x24 = t3;
                goto L_1F1D1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(target + 0x20);
            x24 = t3;
            L_1F1D1E0:
            t4 = UnityEngine.Object.op_Inequality(x23, x24);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F1D1FC;
            }
            Pixelfactor.IP.Engine.GamePlayer.ClearCustomWaypoint(this);
            L_1F1D1FC:
            if (this.engine == 0) goto L_1F1D338;
            if (MEM64(this.engine + 0x658) == 0) goto L_1F1D338;
            local_a0 = f2;
            local_a8 = f2;
            local_90 = f2;
            local_80 = MEM64(target + 0x20);
            local_60 = MEM64(target);
            local_68 = MEM64(target + 0x8);
            local_c0 = MEM64(target);
            local_c8 = MEM64(target + 0x8);
            local_e0 = MEM64(target + 0x20);
            System.Nullable<PlayerWaypoint>.ctor((sp + 0x90), (sp + 0xc0));
            if (MEM64(MEM64(this.engine + 0x658) + 0x18) == 0) goto L_1F1D338;
            local_30 = f2;
            local_38 = local_98;
            local_50 = local_b0;
            Pixelfactor.IP.Engine.PlayerWaypointPath.set_Waypoint(MEM64(MEM64(this.engine + 0x658) + 0x18), (sp + 0x30));
            if (this.engine == 0) goto L_1F1D338;
            if (MEM64(this.engine + 0x658) == 0) goto L_1F1D338;
            if (MEM64(MEM64(this.engine + 0x658) + 0x18) == 0) goto L_1F1D338;
            MEM8(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x14) = (autoRemove & 1);
            if ((showMsg & 1) == 0) goto L_1F1D320;
            if (*(0x3B067FC) != 0) goto L_1F1D2B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F1D2B4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F1D338;
            local_20 = MEM64(target + 0x20);
            local_0 = MEM64(target);
            local_8 = MEM64(target + 0x8);
            t5 = Pixelfactor.IP.Engine.GamePlayer.GetWaypointString(x0, sp);
            t6 = System.String.Format("Waypoint set to {0}" /* string literal */, t5);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = t6;
                goto L_1F1D338;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), t6, 0, 0);
            L_1F1D320:
            return;
            L_1F1D338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1D4DC Offset: 0x1F1D4DC
        public void ClearCustomWaypoint()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1F1D530;
            }
            if (MEM64(this.engine + 0x658) == 0) goto L_1F1D530;
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (MEM64(MEM64(this.engine + 0x658) + 0x18) == 0) {
                x0 = MEM64(MEM64(this.engine + 0x658) + 0x18);
                goto L_1F1D530;
            }
            local_0 = f0;
            local_8 = local_38;
            local_20 = local_50;
            Pixelfactor.IP.Engine.PlayerWaypointPath.set_Waypoint(MEM64(MEM64(this.engine + 0x658) + 0x18), sp);
            return;
            L_1F1D530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1D5E0 Offset: 0x1F1D5E0
        public string GetWaypointString(PlayerWaypoint target)
        {
            if ((*(0x3B0AB74) & 1) != 0) {
                x1 = target;
                x19 = target;
                x23 = &slot(typeof(UnityEngine.Object));
                x24 = &slot("Unknown" /* string literal */);
                goto L_1F1D648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            *(0x3B0AB74) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot("Unknown" /* string literal */);
            L_1F1D648:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x24);
                x21 = MEM64(target + 0x20);
                goto L_1F1D660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x24);
            x21 = MEM64(target + 0x20);
            L_1F1D660:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            t2 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSector(target);
            if ((t1 & 1) == 0) {
                x0 = t2;
                goto L_1F1D730;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(target + 0x20);
                goto L_1F1D6A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(target + 0x20);
            L_1F1D6A0:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForLocalFaction(x20, 0);
            t4 = System.String.IsNullOrEmpty(t3);
            t5 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSector(target);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t5;
                x20 = ((t4 & 1) != 0 ? MEM64(x24) : t3);
                goto L_1F1D6EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t5;
            x20 = ((t4 & 1) != 0 ? MEM64(x24) : t3);
            L_1F1D6EC:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_1F1D76C;
            if (x19 == 0) {
                x0 = t6;
                goto L_1F1D784;
            }
            return System.String.Concat(x20, " in " /* string literal */, MEM64(x19 + 0xB0)); // tail call
            L_1F1D730:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = x0;
                goto L_1F1D744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = x0;
            L_1F1D744:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1F1D76C;
            t8 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSector(x19);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F1D784;
            }
            x20 = MEM64(t8 + 0xB0);
            L_1F1D76C:
            return x20;
            L_1F1D784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1C078 Offset: 0x1F1C078
        private void ShowLevelUpMessage()
        {
            if ((*(0x3B0AB75) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F1C0B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("You have reached level {0}" /* string literal */);
            *(0x3B0AB75) = 1;
            L_1F1C0B0:
            if (*(0x3B067FC) != 0) goto L_1F1C0D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1F1C0D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F1C14C;
            local_c = this.xpLevel;
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("You have reached level {0}" /* string literal */, x0);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = t1;
                goto L_1F1C14C;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), t1, 0, 0);
            return;
            L_1F1C14C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1D788 Offset: 0x1F1D788
        private void Update()
        {
            if ((*(0x3B0AB76) & 1) != 0) {
                x19 = this;
                goto L_1F1D7DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>.get_Item()));
            *(0x3B0AB76) = 1;
            L_1F1D7DC:
            if (this.delayedMessages == 0) {
                x0 = this.delayedMessages;
                goto L_1F1D8B4;
            }
            x0 = this.delayedMessages;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>.get_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>.RemoveAt()));
            L_1F1D7F8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F1D8B8;
            if (this.engine == 0) goto L_1F1D8B4;
            System.Collections.Generic.List<GamePlayer.delayedMessage>.get_Item(x0, x20);
            if (MEM64(this.engine + 0x600) <= local_10) goto L_1F1D8A8;
            if (this.delayedMessages == 0) {
                x0 = this.delayedMessages;
                goto L_1F1D8B4;
            }
            System.Collections.Generic.List<GamePlayer.delayedMessage>.get_Item(this.delayedMessages, x20);
            if (this.delayedMessages == 0) {
                x0 = this.delayedMessages;
                goto L_1F1D8B4;
            }
            System.Collections.Generic.List<GamePlayer.delayedMessage>.get_Item(this.delayedMessages, x20);
            if (this.delayedMessages == 0) {
                x0 = this.delayedMessages;
                goto L_1F1D8B4;
            }
            System.Collections.Generic.List<GamePlayer.delayedMessage>.get_Item(this.delayedMessages, x20);
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(this, x21, (x24 & 1), (local_18 & 1));
            if (this.delayedMessages == 0) {
                x0 = this.delayedMessages;
                goto L_1F1D8B4;
            }
            System.Collections.Generic.List<GamePlayer.delayedMessage>.RemoveAt(this.delayedMessages, x20);
            L_1F1D8A8:
            if (this.delayedMessages != 0) {
                x0 = this.delayedMessages;
                x20 = (x20 + 1);
                goto L_1F1D7F8;
            }
            x0 = this.delayedMessages;
            L_1F1D8B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1D8B8:
            return;
        }

        // RVA: 0x1F1C954 Offset: 0x1F1C954
        private void AddMessageInternal(PlayerActiveMessage message)
        {
            if ((*(0x3B0AB77) & 1) != 0) {
                x0 = this;
                x1 = message;
                x19 = this;
                x20 = message;
                goto L_1F1C9D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot add message. Message with ID \"{0}\" has already been added" /* string literal */);
            *(0x3B0AB77) = 1;
            L_1F1C9D0:
            if (message == 0) goto L_1F1CB88;
            if (MEM32(message + 0x98) > 0) goto L_1F1CA18;
            t1 = Pixelfactor.IP.Engine.GamePlayer.GetUniqueMessageId(this);
            MEM32(message + 0x98) = t1;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GamePlayer) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.GamePlayer);
                goto L_1F1CA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GamePlayer));
            x0 = typeof(Pixelfactor.IP.Engine.GamePlayer);
            L_1F1CA08:
            MEM32(MEM64(x0 + 0xB8)) = (MEM32(MEM64(x0 + 0xB8)) + 1);
            L_1F1CA18:
            if (this.messagesById == 0) {
                x0 = this.messagesById;
                goto L_1F1CB88;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.messagesById, MEM32(message + 0x98));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F1CAA4;
            }
            local_c = MEM32(message + 0x98);
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("Cannot add message. Message with ID \"{0}\" has already been added" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F1CA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            L_1F1CA90:
            UnityEngine.Debug.LogError(x20, this);
            goto L_1F1CB70;
            L_1F1CAA4:
            if (MEM64(x20 + 0x18) != 0) goto L_1F1CAC0;
            if (this.engine == 0) goto L_1F1CB88;
            MEM64(x20 + 0x18) = MEM64(this.engine + 0x600);
            L_1F1CAC0:
            if (this.messagesById == 0) {
                x0 = this.messagesById;
                goto L_1F1CB88;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.messagesById, MEM32(x20 + 0x98), x20);
            if (this.messageList == 0) {
                x0 = this.messageList;
                goto L_1F1CB88;
            }
            MEM32(this.messageList + 0x1C) = (MEM32(this.messageList + 0x1C) + 1);
            if (MEM64(this.messageList + 0x10) == 0) {
                x0 = this.messageList;
                goto L_1F1CB88;
            }
            if (MEM64(this.messageList + 0x18) >= MEM32(MEM64(this.messageList + 0x10) + 0x18)) {
                x0 = this.messageList;
                x9 = methodof(System.Collections.Generic.List<PlayerActiveMessage>.Add());
                goto L_1F1CB38;
            }
            MEM32(this.messageList + 0x18) = (MEM64(this.messageList + 0x18) + 1);
            MEM64((MEM64(this.messageList + 0x10) + MEM64(this.messageList + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(this.messageList + 0x10) + MEM64(this.messageList + 0x18)) + 0x20), x20);
            goto L_1F1CB4C;
            L_1F1CB38:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            L_1F1CB4C:
            if (this.MessagedAddRemoved == 0) goto L_1F1CB70;
            t4 = INDIRECT_CALL(MEM64(this.MessagedAddRemoved + 0x18))(MEM64(this.MessagedAddRemoved + 0x40), this, x20, 1, MEM64(this.MessagedAddRemoved + 0x28), x5, x6, x7);
            L_1F1CB70:
            Pixelfactor.IP.Engine.GamePlayer.TrimUnimportantMessages(this);
            return;
            L_1F1CB88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1D8D4 Offset: 0x1F1D8D4
        public int get_Credits()
        {
            if ((*(0x3B0AB78) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F1D900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB78) = 1;
            L_1F1D900:
            if (this.person == 0) goto L_1F1D960;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.person + 0x88);
                goto L_1F1D924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.person + 0x88);
            L_1F1D924:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F1D950;
            if (this.person == 0) {
                x0 = t1;
                goto L_1F1D960;
            }
            if (MEM64(this.person + 0x88) == 0) {
                x0 = t1;
                goto L_1F1D960;
            }
            x0 = MEM32(MEM64(this.person + 0x88) + 0x160);
            goto L_1F1D954;
            L_1F1D950:
            x0 = 0;
            L_1F1D954:
            return x0;
            L_1F1D960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1D964 Offset: 0x1F1D964
        public void set_Credits(int value)
        {
            if ((*(0x3B0AB79) & 1) != 0) {
                x0 = this;
                x1 = value;
                x19 = value;
                x20 = this;
                goto L_1F1D994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB79) = 1;
            L_1F1D994:
            if (this.person == 0) goto L_1F1D9F0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.person + 0x88);
                goto L_1F1D9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.person + 0x88);
            L_1F1D9B8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F1D9F4;
            if (this.person == 0) {
                x0 = t1;
                goto L_1F1D9F0;
            }
            if (MEM64(this.person + 0x88) == 0) {
                x0 = MEM64(this.person + 0x88);
                goto L_1F1D9F0;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(MEM64(this.person + 0x88), value); // tail call
            return;
            L_1F1D9F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1D9F4:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Player does not have faction. Cannot assign credits" /* string literal */);
            System.ArgumentException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.GamePlayer.set_Credits()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F1DA40 Offset: 0x1F1DA40
        public bool get_HasCustomWaypoint()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1F1DA68;
            }
            if (MEM64(this.engine + 0x658) == 0) goto L_1F1DA68;
            if (MEM64(MEM64(this.engine + 0x658) + 0x18) == 0) {
                x0 = MEM64(MEM64(this.engine + 0x658) + 0x18);
                goto L_1F1DA68;
            }
            return Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasWaypoint(MEM64(MEM64(this.engine + 0x658) + 0x18)); // tail call
            L_1F1DA68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1DA6C Offset: 0x1F1DA6C
        public bool get_HasCustomUnitWaypoint()
        {
            if ((*(0x3B0AB7A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F1DAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB7A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F1DAA0:
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_CustomUnitWaypoint(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F1DAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F1DAC0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1F1D534 Offset: 0x1F1D534
        public Unit get_CustomUnitWaypoint()
        {
            if ((*(0x3B0AB7B) & 1) != 0) {
                x19 = this;
                goto L_1F1D564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            *(0x3B0AB7B) = 1;
            L_1F1D564:
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_HasCustomWaypoint(this);
            if ((t1 & 1) == 0) goto L_1F1D5C8;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F1D5DC;
            }
            if (MEM64(this.engine + 0x658) == 0) {
                x0 = t1;
                goto L_1F1D5DC;
            }
            if (MEM64(MEM64(this.engine + 0x658) + 0x18) == 0) {
                x0 = t1;
                goto L_1F1D5DC;
            }
            local_40 = MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x38);
            local_48 = MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x48);
            local_30 = MEM64(MEM64(MEM64(this.engine + 0x658) + 0x18) + 0x28);
            System.Nullable<PlayerWaypoint>.get_Value((sp + 0x30));
            x0 = local_28;
            goto L_1F1D5CC;
            L_1F1D5C8:
            x0 = 0;
            L_1F1D5CC:
            return x0;
            L_1F1D5DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1DAD8 Offset: 0x1F1DAD8
        public Dictionary<int, PlayerActiveMessage> get_MessagesById()
        {
            return this.messagesById;
        }

        // RVA: 0x1F1DAE0 Offset: 0x1F1DAE0
        public List<GamePlayer.delayedMessage> get_DelayedMessages()
        {
            return this.delayedMessages;
        }

        // RVA: 0x1F1DAE8 Offset: 0x1F1DAE8
        public List<PlayerActiveMessage> get_MessageList()
        {
            return this.messageList;
        }

        // RVA: 0x1F1DAF0 Offset: 0x1F1DAF0
        public void .ctor()
        {
            if ((*(0x3B0AB7C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<GamePlayer.delayedMessage>));
                goto L_1F1DB78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GamePlayer.delayedMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<GamePlayer.delayedMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PlayerActiveMessage>));
            *(0x3B0AB7C) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<GamePlayer.delayedMessage>));
            L_1F1DB78:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F1DC6C;
            System.Collections.Generic.List<GamePlayer.delayedMessage>.ctor(x0);
            this.delayedMessages = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<PlayerActiveMessage>));
            if (x0 == 0) goto L_1F1DC6C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.messageList = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, PlayerActiveMessage>));
            if (x0 == 0) goto L_1F1DC6C;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.messagesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_1F1DC6C;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.visitedUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            this.xpLevel = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F1DC6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1DC70 Offset: 0x1F1DC70
        private static void .cctor()
        {
            if ((*(0x3B0AB7D) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
                goto L_1F1DCA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GamePlayer));
            *(0x3B0AB7D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GamePlayer));
            L_1F1DCA0:
            MEM32(MEM64(MEM64(x20) + 0xB8)) = 0x1;
            return;
        }

        // RVA: 0x1F1DCC0 Offset: 0x1F1DCC0
        private void <VisitAllUnits>b__56_0(Unit unit)
        {
            return Pixelfactor.IP.Engine.GamePlayer.RegisterUnitVisited(this, unit); // tail call
        }
    }
}
