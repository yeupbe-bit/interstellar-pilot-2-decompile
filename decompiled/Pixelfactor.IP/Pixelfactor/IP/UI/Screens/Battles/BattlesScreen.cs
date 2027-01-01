// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Battles
// TypeDefIndex: 870
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Battles
{
    public class BattlesScreen : ScenarioUI
    {
        // ---- Fields ----
        private static StringBuilder stringBuilder; // 0x0
        public GameObject FriendlyShipsContainer; // 0x118
        public Text FriendlyShipsLabel; // 0x120
        public GameObject HostileShipsContainer; // 0x128
        public Text HostileShipsLabel; // 0x130
        public GameObject ShipIconPrefab; // 0x138

        // ---- Methods ----

        // RVA: 0x1EAA480 Offset: 0x1EAA480
        protected override void awake()
        {
            Pixelfactor.IP.UI.ScenarioUI.awake(this); // tail call
            return;
        }

        // RVA: 0x1EAA488 Offset: 0x1EAA488
        protected override ScenarioLoadData GetLoadData(ScenarioInfo scenario)
        {
            if ((*(0x3B0A730) & 1) != 0) {
                x0 = this;
                x1 = scenario;
                x19 = scenario;
                goto L_1EAA4CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<SkirmishScenarioParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SkirmishTeamParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData));
            *(0x3B0A730) = 1;
            L_1EAA4CC:
            if (scenario == 0) goto L_1EAA564;
            t1 = UnityEngine.Component.GetComponent<object>(scenario);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData));
            if (x0 == 0) goto L_1EAA564;
            Pixelfactor.IP.Engine.SkirmishScenarioData.ctor(x0);
            MEM64(x0 + 0x18) = scenario;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), scenario);
            MEM64(x0 + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            if (t1 == 0) goto L_1EAA564;
            t2 = System.Linq.Enumerable.ToList<object>(MEM64(t1 + 0x18));
            MEM64(x0 + 0x40) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t2);
            return x0;
            L_1EAA564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAA568 Offset: 0x1EAA568
        protected override void OnSelectedItemChanged(ScenarioInfo oldItem)
        {
            if ((*(0x3B0A731) & 1) != 0) {
                x19 = this;
                x20 = oldItem;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EAA5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<SkirmishScenarioParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Skip<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParams>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A731) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EAA5D4:
            Pixelfactor.IP.UI.ScenarioUI.OnSelectedItemChanged(this, oldItem);
            t1 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1EAA608;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1EAA608:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EAA738;
            t3 = Pixelfactor.IP.UI.ScenarioUI.get_SelectedScenario(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EAA748;
            }
            t4 = UnityEngine.Component.GetComponent<object>(t3);
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(this.FriendlyShipsContainer, 1);
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(this.HostileShipsContainer, 1);
            if (t4 == 0) goto L_1EAA748;
            if (MEM64(t4 + 0x18) == 0) {
                x0 = MEM64(t4 + 0x18);
                goto L_1EAA748;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(t4 + 0x18), 0);
            if (t5 == 0) {
                x0 = t5;
                goto L_1EAA748;
            }
            if (MEM64(t5 + 0x10) == 0) {
                x0 = MEM64(t5 + 0x10);
                goto L_1EAA748;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(t5 + 0x10), 0);
            Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.PopulateShip(this, t6, 1, this.FriendlyShipsContainer, 1);
            if (MEM64(t4 + 0x18) == 0) {
                x0 = MEM64(t4 + 0x18);
                goto L_1EAA748;
            }
            t7 = System.Collections.Generic.List<object>.get_Item(MEM64(t4 + 0x18), 0);
            if (t7 == 0) {
                x0 = t7;
                goto L_1EAA748;
            }
            t8 = System.Linq.Enumerable.Skip<object>(MEM64(t7 + 0x10), 1);
            Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.PopulateShips(this, this.FriendlyShipsContainer, t8);
            if (MEM64(t4 + 0x18) == 0) {
                x0 = MEM64(t4 + 0x18);
                goto L_1EAA748;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(t4 + 0x18), 1);
            if (t9 == 0) {
                x0 = t9;
                goto L_1EAA748;
            }
            Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.PopulateShips(this, this.HostileShipsContainer, MEM64(t9 + 0x10)); // tail call
            return;
            L_1EAA738:
            return;
            L_1EAA748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAA9D4 Offset: 0x1EAA9D4
        private void PopulateShips(GameObject container, IEnumerable<SkirmishTeamParamsItem> items)
        {
            if ((*(0x3B0A732) & 1) != 0) {
                x1 = container;
                x19 = container;
                x2 = items;
                x20 = this;
                x21 = items;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.<>c));
                goto L_1EAAAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.GroupBy<SkirmishTeamParamsItem, UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<IGrouping<UnitClass, SkirmishTeamParamsItem>, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<IGrouping<UnitClass, SkirmishTeamParamsItem>, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<IGrouping<UnitClass, SkirmishTeamParamsItem>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<IGrouping<UnitClass, SkirmishTeamParamsItem>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.<>c.<PopulateShips>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.<>c.<PopulateShips>b__9_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.<>c));
            *(0x3B0A732) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.<>c));
            L_1EAAAB0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EAAAC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EAAAC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EAAB2C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SkirmishTeamParamsItem, UnitClass>));
                goto L_1EAAAE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<SkirmishTeamParamsItem, UnitClass>));
            L_1EAAAE8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EAADE8;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.<>c.<PopulateShips>b__9_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1EAAB2C:
            t1 = System.Linq.Enumerable.GroupBy<object, object>(items, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                x8 = MEM64(x24);
                goto L_1EAAB60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            x8 = MEM64(x24);
            L_1EAAB60:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1EAABCC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<IGrouping<UnitClass, SkirmishTeamParamsItem>, float>));
                goto L_1EAAB88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<IGrouping<UnitClass, SkirmishTeamParamsItem>, float>));
            x8 = MEM64(x24);
            L_1EAAB88:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EAADE8;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.<>c.<PopulateShips>b__9_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_1EAABCC:
            t2 = System.Linq.Enumerable.OrderBy<object, float>(x21, x22);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EAADE8;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<IGrouping<UnitClass, SkirmishTeamParamsItem>>);
                x21 = t2;
                goto L_1EAAC24;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<IGrouping<UnitClass, SkirmishTeamParamsItem>>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x21 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_1EAAC0C:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAAC34;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAAC0C;
            }
            L_1EAAC24:
            il2cpp_helper_0xB00148(x21);
            goto L_1EAAC40;
            L_1EAAC34:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAAC40:
            t3 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x21 = t3;
                x24 = &slot(typeof(System.IDisposable));
                goto L_1EAADEC;
            }
            x0 = t3;
            x21 = t3;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<IGrouping<UnitClass, SkirmishTeamParamsItem>>));
            x27 = &slot(methodof(System.Linq.Enumerable.First<SkirmishTeamParamsItem>()));
            x28 = &slot(methodof(System.Linq.Enumerable.Count<SkirmishTeamParamsItem>()));
            L_1EAAC7C:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1EAACAC;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1EAAC94:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAACBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAAC94;
            }
            L_1EAACAC:
            il2cpp_helper_0xB00148(x21);
            goto L_1EAACC8;
            L_1EAACBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAACC8:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EAAD68;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1EAAD08;
            }
            x0 = t4;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1EAACF0:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAAD18;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAACF0;
            }
            L_1EAAD08:
            il2cpp_helper_0xB00148(x21);
            goto L_1EAAD24;
            L_1EAAD18:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAAD24:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t6 = System.Linq.Enumerable.First<object>(t5);
            t7 = System.Linq.Enumerable.Count<object>(t5);
            Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.PopulateShip(this, t6, t7, container, 0);
            goto L_1EAAC7C;
            L_1EAAD68:
            x19 = 0;
            L_1EAAD6C:
            if (x21 == 0) goto L_1EAADC8;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1EAADA0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1EAAD88:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAADB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAAD88;
            }
            L_1EAADA0:
            il2cpp_helper_0xB00148(x21);
            goto L_1EAADBC;
            L_1EAADB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAADBC:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EAADC8:
            if (x19 != 0) goto L_1EAADF0;
            return;
            L_1EAADE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EAADEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EAADF0:
            il2cpp_helper_0xAF5570(x19);
            goto L_1EAAE0C;
            L_1EAAE0C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EAAE2C;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x19 = MEM64(t9);
            goto L_1EAAD6C;
            L_1EAAE2C:
            if (x21 == 0) {
                x19 = 0;
                goto L_1EAAE8C;
            }
            x19 = 0;
            L_1EAAE34:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1EAAE64;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1EAAE4C:
            if (MEM64(x10 - 0x8) == x1) goto L_1EAAE74;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EAAE4C;
            }
            L_1EAAE64:
            il2cpp_helper_0xB00148(x21);
            goto L_1EAAE80;
            L_1EAAE74:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EAAE80:
            t11 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EAAE8C:
            if (x19 != 0) goto L_1EAAE98;
            _Unwind_Resume(x20);
            L_1EAAE98:
            il2cpp_helper_0xAF5570(x19);
            if (x21 != 0) {
                x20 = x0;
                goto L_1EAAE34;
            }
            x20 = x0;
            goto L_1EAAE8C;
        }

        // RVA: 0x1EAA74C Offset: 0x1EAA74C
        private void PopulateShip(SkirmishTeamParamsItem item, int count, GameObject container, bool isPlayer)
        {
            if ((*(0x3B0A733) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = isPlayer;
                x2 = count;
                x20 = item;
                x21 = container;
                x22 = count;
                x23 = this;
                x3 = container;
                x4 = isPlayer;
                goto L_1EAA7D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentInChildren<Image>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentInChildren<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0}x {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (P1)" /* string literal */);
            *(0x3B0A733) = 1;
            L_1EAA7D0:
            if (container == 0) goto L_1EAA9D0;
            t1 = UnityEngine.GameObject.get_transform(container);
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject(this.ShipIconPrefab, t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EAA9D0;
            }
            t3 = UnityEngine.GameObject.get_transform(t2);
            if (*(0x3B07B17) != 0) {
                x0 = t3;
                x21 = t3;
                x23 = t2;
                goto L_1EAA828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x21 = t3;
            x23 = t2;
            L_1EAA828:
            if (x21 == 0) goto L_1EAA9D0;
            UnityEngine.Transform.set_localScale(x21, 0);
            t4 = UnityEngine.GameObject.GetComponentInChildren<object>(x23);
            local_c = count;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (item == 0) goto L_1EAA9D0;
            if (MEM64(item + 0x10) == 0) {
                x0 = MEM64(item + 0x10);
                goto L_1EAA9D0;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(item + 0x10), 0);
            t6 = System.String.Format("{0}x {1}" /* string literal */, x0, t5);
            if (t4 == 0) {
                x0 = t6;
                goto L_1EAA9D0;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(t4) + 0x5E8))(t4, t6, MEM64(MEM64(t4) + 0x5F0), x3, x4, x5, x6, x7);
            t8 = UnityEngine.GameObject.GetComponentInChildren<object>(x23);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = t4;
                x22 = t8;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EAA90C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = t4;
            x22 = t8;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EAA90C:
            if (*(0x3B067FB) != 0) goto L_1EAA92C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EAA92C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EAA940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EAA940:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EAA9D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1EAA9D0;
            }
            t9 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(item + 0x10));
            if (x22 == 0) {
                x0 = t9;
                goto L_1EAA9D0;
            }
            UnityEngine.UI.Image.set_sprite(x22, t9);
            if ((isPlayer & 1) == 0) goto L_1EAA9B8;
            t10 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5D8))(x21, MEM64(MEM64(x21) + 0x5E0), x2, x3, x4, x5, x6, x7);
            t11 = System.String.Concat(t10, " (P1)" /* string literal */);
            t12 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, t11, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            L_1EAA9B8:
            return;
            L_1EAA9D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAAEB0 Offset: 0x1EAAEB0
        private string GetShipsStr(UnitClass[] ships, int startIndex)
        {
            if ((*(0x3B0A734) & 1) != 0) {
                x1 = ships;
                x19 = startIndex;
                x2 = startIndex;
                x20 = ships;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen));
                goto L_1EAAEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen));
            *(0x3B0A734) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen));
            L_1EAAEEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EAAF00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EAAF00:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1EAAF5C;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            Pixelfactor.IP.Engine.UnitClassListFormatter.FormatList(MEM64(MEM64(MEM64(x21) + 0xB8)), ships, startIndex);
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_1EAAF5C;
            }
            goto MEM64(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8))) + 0x168); // indirect jump / switch
            L_1EAAF5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAAF60 Offset: 0x1EAAF60
        public void .ctor()
        {
            Pixelfactor.IP.UI.ScenarioUI.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EAAF68 Offset: 0x1EAAF68
        private static void .cctor()
        {
            if ((*(0x3B0A735) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1EAAFA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0A735) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1EAAFA4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EAAFE8;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.Screens.Battles.BattlesScreen) + 0xB8), x0); // tail call
            return;
            L_1EAAFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            Pixelfactor.IP.UI.Screens.Battles.BattlesScreen.<>c..cctor(); // tail call
            return;
        }
    }
}
