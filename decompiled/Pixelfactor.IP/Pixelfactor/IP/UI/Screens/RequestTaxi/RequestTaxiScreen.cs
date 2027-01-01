// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.RequestTaxi
// TypeDefIndex: 538
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.RequestTaxi
{
    public class RequestTaxiScreen : EngineScreen
    {
        // ---- Fields ----
        public Button RequestTaxiButton; // 0xB8
        public RequestTaxiSceneList SceneList; // 0xC0
        public RequestTaxiStationList StationList; // 0xC8

        // ---- Methods ----

        // RVA: 0x21C3C24 Offset: 0x21C3C24
        protected override void awake()
        {
            if ((*(0x3B0C3DD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Sector>));
                goto L_21C3CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.RequestTaxiButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.SceneList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.StationList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Sector>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C3DD) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Sector>));
            L_21C3CB0:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21C3DB0;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.SceneList_SelectedItemChanged()));
            if (this.SceneList == 0) goto L_21C3DB0;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.SceneList, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Unit>));
            if (x0 == 0) goto L_21C3DB0;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.StationList_SelectedItemChanged()));
            if (this.StationList == 0) goto L_21C3DB0;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.StationList, x0);
            if (this.RequestTaxiButton == 0) goto L_21C3DB0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C3DB0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.RequestTaxiButton_Activated()));
            if (MEM64(this.RequestTaxiButton + 0xF8) == 0) goto L_21C3DB0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RequestTaxiButton + 0xF8), x0); // tail call
            return;
            L_21C3DB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C3DB4 Offset: 0x21C3DB4
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.PopulateSceneList(this);
            Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.RefreshTaxiButton(this); // tail call
            return;
        }

        // RVA: 0x21C3F80 Offset: 0x21C3F80
        private void RequestTaxiButton_Activated()
        {
            if ((*(0x3B0C3DE) & 1) != 0) {
                x19 = this;
                goto L_21C3FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT("Docking denied" /* string literal */);
            *(0x3B0C3DE) = 1;
            L_21C3FC8:
            if (this.StationList == 0) {
                x0 = this.StationList;
                goto L_21C41B4;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.StationList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_FirstSelectedItem()));
                goto L_21C4000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_FirstSelectedItem()));
            L_21C4000:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21C413C;
            if (this.StationList == 0) {
                x0 = this.StationList;
                goto L_21C41B4;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.StationList);
            t4 = Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.ShouldShowUnit(this, t3);
            if ((t4 & 1) == 0) goto L_21C413C;
            if (this.StationList == 0) {
                x0 = this.StationList;
                goto L_21C41B4;
            }
            t5 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.StationList);
            if (t5 == 0) {
                x0 = t5;
                goto L_21C41B4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t5 + 0xA8);
                goto L_21C4060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t5 + 0xA8);
            L_21C4060:
            t6 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t6 & 1) != 0) goto L_21C40E0;
            if (this.StationList == 0) {
                x0 = this.StationList;
                goto L_21C41B4;
            }
            t7 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.StationList);
            if (t7 == 0) {
                x0 = t7;
                goto L_21C41B4;
            }
            if (this.StationList == 0) {
                x0 = t7;
                goto L_21C41B4;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.StationList);
            t9 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_21C41B4;
            }
            if (MEM64(t9 + 0x4B0) == 0) {
                x0 = MEM64(t9 + 0x4B0);
                goto L_21C41B4;
            }
            t10 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t9 + 0x4B0));
            if (MEM64(t7 + 0xA8) == 0) {
                x0 = t10;
                goto L_21C41B4;
            }
            t11 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(MEM64(t7 + 0xA8), t8, t10);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_21C414C;
            }
            L_21C40E0:
            t12 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (this.StationList == 0) {
                x0 = t12;
                goto L_21C41B4;
            }
            t13 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.StationList);
            if (t12 == 0) {
                x0 = t13;
                goto L_21C41B4;
            }
            Pixelfactor.IP.Engine.EngineASX.ChangePlayerUnit(t12, t13);
            t14 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t14 == 0) {
                x0 = t14;
                goto L_21C41B4;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayChangeShipAudio(t14); // tail call
            return;
            L_21C413C:
            return;
            L_21C414C:
            if (*(0x3B067FC) != 0) goto L_21C416C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21C416C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21C41B4;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_21C41B4;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Docking denied" /* string literal */, 0, 0); // tail call
            return;
            L_21C41B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C42C8 Offset: 0x21C42C8
        private void StationList_SelectedItemChanged(ScrollList<Unit> sender, Unit oldItem, Unit newItem)
        {
            Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.RefreshTaxiButton(this); // tail call
            return;
        }

        // RVA: 0x21C3EC8 Offset: 0x21C3EC8
        private void RefreshTaxiButton()
        {
            if ((*(0x3B0C3DF) & 1) != 0) {
                x19 = this;
                goto L_21C3F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>.get_FirstSelectedItem()));
            *(0x3B0C3DF) = 1;
            L_21C3F00:
            if (this.RequestTaxiButton == 0) {
                x0 = this.RequestTaxiButton;
                goto L_21C3F7C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RequestTaxiButton);
            if (this.StationList == 0) {
                x0 = t1;
                goto L_21C3F7C;
            }
            t2 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.StationList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = t2;
                goto L_21C3F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = t2;
            L_21C3F50:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t3;
                goto L_21C3F7C;
            }
            UnityEngine.GameObject.SetActive(x19, (t3 & 1)); // tail call
            return;
            L_21C3F7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C42CC Offset: 0x21C42CC
        private void SceneList_SelectedItemChanged(ScrollList<Sector> sender, Sector oldItem, Sector newItem)
        {
        }

        // RVA: 0x21C3DD8 Offset: 0x21C3DD8
        private void PopulateSceneList()
        {
            if ((*(0x3B0C3E0) & 1) != 0) {
                x19 = this;
                goto L_21C3E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Sector, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.<PopulateSceneList>b__9_0()));
            *(0x3B0C3E0) = 1;
            L_21C3E20:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21C3EC4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21C3EC4;
            }
            if (MEM64(t2 + 0xA0) == 0) {
                x0 = MEM64(t2 + 0xA0);
                goto L_21C3EC4;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetCopyOfDiscoveredSectors(MEM64(t2 + 0xA0));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, int>));
            if (x0 == 0) goto L_21C3EC4;
            System.Func<object, int>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.<PopulateSceneList>b__9_0()));
            t4 = System.Linq.Enumerable.OrderBy<object, int>(t3, x0);
            if (this.SceneList == 0) {
                x0 = t4;
                goto L_21C3EC4;
            }
            goto MEM64(MEM64(this.SceneList) + 0x1E8); // indirect jump / switch
            L_21C3EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C42D0 Offset: 0x21C42D0
        private void PopulateStationList()
        {
            if ((*(0x3B0C3E1) & 1) != 0) {
                x19 = this;
                goto L_21C4330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.<PopulateStationList>b__10_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Sector>.get_FirstSelectedItem()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit[]));
            *(0x3B0C3E1) = 1;
            L_21C4330:
            if (this.SceneList == 0) {
                x0 = this.SceneList;
                goto L_21C43E8;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.SceneList);
            if (t1 == 0) {
                x0 = t1;
                goto L_21C43E8;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(t1, 2);
            if (t2 == 0) {
                x20 = this.StationList;
                goto L_21C43D0;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_21C43E8;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.<PopulateStationList>b__10_0()));
            t3 = System.Linq.Enumerable.Where<object>(t2, x0);
            if (this.StationList == 0) {
                x0 = t3;
                goto L_21C43E8;
            }
            x0 = t3;
            x20 = this.StationList;
            L_21C43B0:
            goto MEM64(MEM64(x20) + 0x1E8); // indirect jump / switch
            L_21C43D0:
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.Unit[]));
            if (x20 != 0) goto L_21C43B0;
            L_21C43E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C41B8 Offset: 0x21C41B8
        private bool ShouldShowUnit(Unit unit)
        {
            if ((*(0x3B0C3E2) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_21C41EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3E2) = 1;
            L_21C41EC:
            if (unit == 0) goto L_21C42C4;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_21C42C4;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_IsTurret(MEM64(unit + 0xE0));
            if ((t1 & 1) != 0) goto L_21C42B0;
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(unit);
            if ((t2 & 1) == 0) goto L_21C42B0;
            t3 = Pixelfactor.IP.Engine.Unit.GetRootUnit(unit);
            t4 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_21C42C4;
            }
            t5 = Pixelfactor.IP.UI.DockUI.get_PlayerRootUnit(t4);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t3;
                x22 = t5;
                goto L_21C425C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t3;
            x22 = t5;
            L_21C425C:
            t6 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t6 & 1) == 0) goto L_21C42B0;
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_21C42C4;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_21C42C4;
            }
            if (MEM64(t8 + 0xA0) == 0) {
                x0 = MEM64(t8 + 0xA0);
                goto L_21C42C4;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(t8 + 0xA0), unit, 0); // tail call
            L_21C42B0:
            return 0;
            L_21C42C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C43EC Offset: 0x21C43EC
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x21C43F4 Offset: 0x21C43F4
        private int <PopulateSceneList>b__9_0(Sector e)
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21C4438;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_21C4438;
            }
            if (MEM64(MEM64(t1 + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(t1 + 0x4B0) + 0x48);
                goto L_21C4438;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_Sector(MEM64(MEM64(t1 + 0x4B0) + 0x48));
            if (e == 0) {
                x0 = t2;
                goto L_21C4438;
            }
            return Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(e, t2); // tail call
            L_21C4438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C443C Offset: 0x21C443C
        private bool <PopulateStationList>b__10_0(Unit e)
        {
            return Pixelfactor.IP.UI.Screens.RequestTaxi.RequestTaxiScreen.ShouldShowUnit(this, e); // tail call
        }
    }
}
