// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 236
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class PassengersScreenListItem : ScrollListItem<PassengerGroup>
    {
        // ---- Fields ----
        public UnitPathIconsDisplay UnitPathIconsDisplay; // 0x38
        public Transform CountItemHolder; // 0x40
        public TextMeshProUGUI DestinationLabel; // 0x48
        public TextMeshProUGUI DestinationSectorLabel; // 0x50
        public Text FareLabel; // 0x58
        public Text PassengersOnBoardLabel; // 0x60

        // ---- Methods ----

        // RVA: 0x20A5CA4 Offset: 0x20A5CA4
        public PassengersScreen get_PassengerInfoScreen()
        {
            if ((*(0x3B0B927) & 1) != 0) {
                x19 = this;
                goto L_20A5CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.PassengersScreenItemList));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<PassengerGroup>.get_ParentList()));
            *(0x3B0B927) = 1;
            L_20A5CDC:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_20A5D2C;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.PassengersScreenItemList) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.PassengersScreenItemList);
                goto L_20A5D28;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.PassengersScreenItemList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.PassengersScreenItemList)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.PassengersScreenItemList);
                goto L_20A5D28;
            }
            return MEM64(MEM64(this + 0x20) + 0xF8);
            L_20A5D28:
            il2cpp_helper_0xB0EE7C(x0);
            L_20A5D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A5D30 Offset: 0x20A5D30
        public override void Refresh()
        {
            if ((*(0x3B0B928) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PassengerGroup>.Refresh()));
                goto L_20A5D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<PassengerGroup>.Refresh()));
            *(0x3B0B928) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PassengerGroup>.Refresh()));
            L_20A5D80:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A5EC0;
            }
            if (MEM8(MEM64(this + 0x18) + 0x10) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A5DAC;
            }
            Pixelfactor.IP.Engine.PassengerGroup.CacheRevenue(MEM64(this + 0x18));
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A5DAC:
            Pixelfactor.IP.UI.PassengersScreenListItem.RefreshPassengerCount(this);
            Pixelfactor.IP.UI.PassengersScreenListItem.RefreshDestinationSceneLabel(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.DestinationLabel;
                goto L_20A5DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.DestinationLabel;
            L_20A5DD0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A5DEC;
            Pixelfactor.IP.UI.PassengersScreenListItem.RefreshDestinationText(this);
            L_20A5DEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.FareLabel;
                goto L_20A5E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.FareLabel;
            L_20A5E00:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20A5E1C;
            }
            Pixelfactor.IP.UI.PassengersScreenListItem.RefreshFareText(this);
            L_20A5E1C:
            if (MEM64(this + 0x18) == 0) goto L_20A5EC0;
            if (this.UnitPathIconsDisplay == 0) {
                x0 = this.UnitPathIconsDisplay;
                goto L_20A5EC0;
            }
            Pixelfactor.IP.UI.UnitPathIconsDisplay.set_Unit(this.UnitPathIconsDisplay, MEM64(MEM64(this + 0x18) + 0x20));
            if (this.PassengersOnBoardLabel == 0) {
                x0 = this.PassengersOnBoardLabel;
                goto L_20A5EC0;
            }
            t3 = UnityEngine.Component.get_gameObject(this.PassengersOnBoardLabel);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_20A5EC0;
            }
            t4 = Pixelfactor.IP.UI.PassengersScreenListItem.get_PassengerInfoScreen(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_20A5EC0;
            }
            t5 = Pixelfactor.IP.UI.EngineScreen.get_DockUI(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_20A5EC0;
            }
            t6 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(t5);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t6;
                x20 = t3;
                x21 = MEM64(MEM64(this + 0x18) + 0x18);
                goto L_20A5E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t6;
            x20 = t3;
            x21 = MEM64(MEM64(this + 0x18) + 0x18);
            L_20A5E90:
            t7 = UnityEngine.Object.op_Equality(x21, x19);
            if (x20 == 0) {
                x0 = t7;
                goto L_20A5EC0;
            }
            UnityEngine.GameObject.SetActive(x20, (t7 & 1)); // tail call
            return;
            L_20A5EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A5EC4 Offset: 0x20A5EC4
        private void RefreshPassengerCount()
        {
            if ((*(0x3B0B929) & 1) != 0) {
                x19 = this;
                goto L_20A5EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Image>()));
            *(0x3B0B929) = 1;
            L_20A5EF4:
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(this.CountItemHolder, 1);
            if (MEM64(this + 0x18) == 0) goto L_20A5F88;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Image>()));
            x22 = -1;
            x8 = MEM64(this + 0x18);
            L_20A5F18:
            if ((x22 + 1) >= MEM32(x8 + 0x3C)) goto L_20A5F8C;
            t1 = Pixelfactor.IP.UI.PassengersScreenListItem.get_PassengerInfoScreen(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20A5F88;
            }
            t2 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(t1 + 0xE8), 0);
            if (t2 == 0) {
                x0 = t2;
                goto L_20A5F88;
            }
            t3 = UnityEngine.Component.get_transform(t2);
            if (this.CountItemHolder == 0) {
                x0 = t3;
                goto L_20A5F88;
            }
            t4 = UnityEngine.Component.get_transform(this.CountItemHolder);
            if (t3 == 0) {
                x0 = t4;
                goto L_20A5F88;
            }
            UnityEngine.Transform.SetParent(t3, t4, 0);
            if (MEM64(this + 0x18) != 0) {
                x22 = (x22 + 1);
                x8 = MEM64(this + 0x18);
                goto L_20A5F18;
            }
            L_20A5F88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A5F8C:
            return;
        }

        // RVA: 0x20A61A8 Offset: 0x20A61A8
        private void RefreshDestinationText()
        {
            t1 = Pixelfactor.IP.UI.PassengersScreenListItem.GetDestinationText(this);
            if (this.DestinationLabel == 0) {
                x0 = t1;
                goto L_20A6270;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.DestinationLabel) + 0x558))(this.DestinationLabel, t1, MEM64(MEM64(this.DestinationLabel) + 0x560), x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.UI.PassengersScreenListItem.get_PassengerInfoScreen(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_20A6270;
            }
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t3);
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_20A6270;
            }
            if (MEM64(MEM64(this + 0x18) + 0x20) == 0) {
                x0 = t4;
                goto L_20A6270;
            }
            t5 = Pixelfactor.IP.UI.PassengersScreenListItem.get_PassengerInfoScreen(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_20A6270;
            }
            t6 = Pixelfactor.IP.UI.EngineScreen.get_Eng(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_20A6270;
            }
            if (MEM64(t6 + 0x4B0) == 0) {
                x0 = t6;
                goto L_20A6270;
            }
            if (MEM64(MEM64(t6 + 0x4B0) + 0x48) == 0) {
                x0 = t6;
                goto L_20A6270;
            }
            if (t4 == 0) {
                x0 = t6;
                goto L_20A6270;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(t4, MEM64(MEM64(MEM64(this + 0x18) + 0x20) + 0xA8), MEM64(MEM64(MEM64(t6 + 0x4B0) + 0x48) + 0x88));
            if (this.DestinationLabel == 0) {
                x0 = t7;
                goto L_20A6270;
            }
            goto MEM64(MEM64(this.DestinationLabel) + 0x2A8); // indirect jump / switch
            L_20A6270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A638C Offset: 0x20A638C
        private string GetDestinationText()
        {
            if ((*(0x3B0B92A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20A63DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" ({0})" /* string literal */);
            *(0x3B0B92A) = 1;
            L_20A63DC:
            if (MEM64(this + 0x18) == 0) goto L_20A64F4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20A6400;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_20A6400:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A64D8;
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_20A64F4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x20);
                goto L_20A6438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(MEM64(this + 0x18) + 0x20);
            L_20A6438:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetDesignationOrClassAndSeries(x20, 0);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_20A64F4;
            }
            if (MEM64(MEM64(this + 0x18) + 0x20) == 0) {
                x0 = t2;
                goto L_20A64F4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x20) + 0xA8);
                goto L_20A6470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x20) + 0xA8);
            L_20A6470:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20A64E4;
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_20A64F4;
            }
            if (MEM64(MEM64(this + 0x18) + 0x20) == 0) {
                x0 = t3;
                goto L_20A64F4;
            }
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x20) + 0xA8) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x18) + 0x20) + 0xA8);
                goto L_20A64F4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(MEM64(MEM64(this + 0x18) + 0x20) + 0xA8));
            t5 = System.String.Format(" ({0})" /* string literal */, t4);
            return System.String.Concat(x20, t5); // tail call
            L_20A64D8:
            x20 = "Unknown" /* string literal */;
            L_20A64E4:
            return x20;
            L_20A64F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A6274 Offset: 0x20A6274
        private void RefreshFareText()
        {
            if ((*(0x3B0B92B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20A62CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0B92B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20A62CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.FareLabel;
                goto L_20A62E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.FareLabel;
            L_20A62E0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A6350;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20A6388;
            }
            t2 = Pixelfactor.IP.Engine.PassengerGroup.get_IsValid(MEM64(this + 0x18));
            if ((t2 & 1) == 0) {
                x0 = t2;
                x20 = this.FareLabel;
                goto L_20A635C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_20A6388;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = MEM32(MEM64(this + 0x18) + 0x14);
                x20 = this.FareLabel;
                goto L_20A6330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = MEM32(MEM64(this + 0x18) + 0x14);
            x20 = this.FareLabel;
            L_20A6330:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCreditsWithDashForZero(x19, 0);
            if (x20 == 0) {
                x0 = t3;
                goto L_20A6388;
            }
            x8 = MEM64(x20);
            goto L_20A6370;
            L_20A6350:
            return;
            L_20A635C:
            if (x20 == 0) goto L_20A6388;
            x8 = MEM64(x20);
            L_20A6370:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_20A6388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A5F9C Offset: 0x20A5F9C
        private void RefreshDestinationSceneLabel()
        {
            if ((*(0x3B0B92C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20A5FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            *(0x3B0B92C) = 1;
            L_20A5FF0:
            if (MEM64(this + 0x18) == 0) goto L_20A61A4;
            il2cpp_helper_0x20BAD10(x0); // tail call
            return;
            L_20A61A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A64F8 Offset: 0x20A64F8
        public void .ctor()
        {
            if ((*(0x3B0B92D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PassengerGroup>..ctor()));
                goto L_20A652C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<PassengerGroup>..ctor()));
            *(0x3B0B92D) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<PassengerGroup>..ctor()));
            L_20A652C:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
