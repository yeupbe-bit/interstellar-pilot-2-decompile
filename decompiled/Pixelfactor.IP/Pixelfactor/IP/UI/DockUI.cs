// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 115
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DockUI
    {
        // ---- Methods ----

        // RVA: 0x1E64630 Offset: 0x1E64630
        public bool get_IsPlayerUnitOwnedByPlayer()
        {
            if ((*(0x3B0A42E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E64664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A42E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E64664:
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E64684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E64684:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E646B4;
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E646C4;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(t3); // tail call
            L_1E646B4:
            return 0;
            L_1E646C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A7F0 Offset: 0x1E6A7F0
        public bool get_IsPlayerUnitDocked()
        {
            if ((*(0x3B0A42F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E6A824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A42F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E6A824:
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E6A844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E6A844:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E6A87C;
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6A88C;
            }
            if (MEM64(t3 + 0x88) == 0) {
                x0 = MEM64(t3 + 0x88);
                goto L_1E6A88C;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(MEM64(t3 + 0x88)); // tail call
            L_1E6A87C:
            return 0;
            L_1E6A88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A890 Offset: 0x1E6A890
        public bool get_IsPlayerUnitDockedAndOwnedByPlayer()
        {
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
        }

        // RVA: 0x1E6A8A4 Offset: 0x1E6A8A4
        public bool IsUnitDockedAndOwnedByPlayer(Unit unit)
        {
            if ((*(0x3B0A430) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E6A8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A430) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E6A8D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E6A8E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E6A8E8:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1E6A924;
            if (unit == 0) {
                x0 = t1;
                goto L_1E6A934;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            if ((t2 & 1) == 0) goto L_1E6A924;
            return Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit); // tail call
            L_1E6A924:
            return 0;
            L_1E6A934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E647D8 Offset: 0x1E647D8
        public bool get_CanDockedShipTrade()
        {
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            return Pixelfactor.IP.UI.DockUI.IsUnitDockedAndOwnedByPlayer(t1, t1); // tail call
        }

        // RVA: 0x1E6A938 Offset: 0x1E6A938
        public bool CanUnitTrade(Unit unit)
        {
            return Pixelfactor.IP.UI.DockUI.IsUnitDockedAndOwnedByPlayer(this, unit); // tail call
        }

        // RVA: 0x1E64998 Offset: 0x1E64998
        public bool get_CanDockedShipTradeCargo()
        {
            if ((*(0x3B0A431) & 1) != 0) {
                x20 = this;
                goto L_1E649C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A431) = 1;
            L_1E649C4:
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(this);
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            t3 = Pixelfactor.IP.UI.DockUI.IsUnitDockedAndOwnedByPlayer(t2, t2);
            if ((t3 & 1) == 0) goto L_1E64A48;
            if (t1 == 0) {
                x0 = t3;
                goto L_1E64A60;
            }
            if (MEM64(t1 + 0x88) == 0) {
                x0 = t3;
                goto L_1E64A60;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = MEM64(MEM64(t1 + 0x88) + 0x198);
                goto L_1E64A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = MEM64(MEM64(t1 + 0x88) + 0x198);
            L_1E64A0C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E64A48;
            t5 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x19);
            if ((t5 & 1) == 0) goto L_1E64A58;
            if (MEM64(x19 + 0xE0) == 0) {
                x0 = t5;
                goto L_1E64A60;
            }
            x0 = (MEM8(MEM64(x19 + 0xE0) + 0x48) != 0 ? 1 : 0);
            goto L_1E64A4C;
            L_1E64A48:
            x0 = 0;
            L_1E64A4C:
            return x0;
            L_1E64A58:
            x0 = 1;
            goto L_1E64A4C;
            L_1E64A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A93C Offset: 0x1E6A93C
        public EngineASX get_Engine()
        {
        }

        // RVA: 0x1E65BF4 Offset: 0x1E65BF4
        public Unit get_PlayerDockUnit()
        {
            if ((*(0x3B0A432) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E65C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A432) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E65C34:
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E65C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E65C54:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1E65CC0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1E65C80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E65C80:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x19);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t3;
                goto L_1E65CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t3;
            L_1E65CA4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            x0 = ((t4 & 1) != 0 ? x20 : x19);
            goto L_1E65CC4;
            L_1E65CC0:
            x0 = 0;
            L_1E65CC4:
            return x0;
        }

        // RVA: 0x1E6A9C8 Offset: 0x1E6A9C8
        public Unit get_PlayerRootUnit()
        {
            if ((*(0x3B0A433) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E6A9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A433) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E6A9FC:
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E6AA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E6AA1C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1E6AA48;
            if (x19 == 0) {
                x0 = t2;
                goto L_1E6AA58;
            }
            return Pixelfactor.IP.Engine.Unit.GetRootUnit(x19); // tail call
            L_1E6AA48:
            return 0;
            L_1E6AA58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6AA5C Offset: 0x1E6AA5C
        public void MovePlayerToRootUnit()
        {
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerRootUnit(this);
        }

        // RVA: 0x1E6AAA4 Offset: 0x1E6AAA4
        public void MovePlayerToDockUnit()
        {
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerDockUnit(this);
            Pixelfactor.IP.UI.DockUI.set_PlayerCurrentUnit(t1, t1); // tail call
            return;
        }

        // RVA: 0x1E647EC Offset: 0x1E647EC
        public Unit get_PlayerCurrentUnit()
        {
            if ((*(0x3B0A434) & 1) != 0) {
                x0 = this;
                goto L_1E64810;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A434) = 1;
            L_1E64810:
            t1 = Pixelfactor.IP.UI.DockUI.get_engine(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E64878;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(t1 + 0x4B0);
                goto L_1E64838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(t1 + 0x4B0);
            L_1E64838:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1E64870;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_engine(0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E64878;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = t3;
                goto L_1E64878;
            }
            if (MEM64(MEM64(t3 + 0x4B0) + 0x48) == 0) {
                x0 = t3;
                goto L_1E64878;
            }
            x0 = MEM64(MEM64(MEM64(t3 + 0x4B0) + 0x48) + 0x68);
            L_1E64870:
            return x0;
            L_1E64878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6AA70 Offset: 0x1E6AA70
        public void set_PlayerCurrentUnit(Unit value)
        {
            t1 = Pixelfactor.IP.UI.DockUI.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6AAA0;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = t1;
                goto L_1E6AAA0;
            }
            if (MEM64(MEM64(t1 + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(t1 + 0x4B0) + 0x48);
                goto L_1E6AAA0;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(MEM64(MEM64(t1 + 0x4B0) + 0x48), value); // tail call
            return;
            L_1E6AAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6A940 Offset: 0x1E6A940
        private EngineASX get_engine()
        {
            if ((*(0x3B0A435) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6A970;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A435) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6A970:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1E6A980;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1E6A980:
            if (*(0x3B067FB) != 0) goto L_1E6A9A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6A9A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E6A9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E6A9B4:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x1E69AB8 Offset: 0x1E69AB8
        public Sector get_PlayerSector()
        {
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerRootUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E69AD0;
            }
            return MEM64(t1 + 0x20);
            L_1E69AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6AAB8 Offset: 0x1E6AAB8
        public static bool AreRepairsNeeded(UnitComponentHolder componentHolder)
        {
            if ((*(0x3B0A436) & 1) != 0) {
                x0 = componentHolder;
                x19 = componentHolder;
                goto L_1E6AB00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A436) = 1;
            L_1E6AB00:
            if (componentHolder == 0) goto L_1E6ABB4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(componentHolder + 0x158);
                goto L_1E6AB20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(componentHolder + 0x158);
            L_1E6AB20:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E6AB48;
            }
            if (MEM64(componentHolder + 0x158) == 0) {
                x0 = MEM64(componentHolder + 0x158);
                goto L_1E6ABB4;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.get_IsFullyCharged(MEM64(componentHolder + 0x158));
            if ((t2 & 1) == 0) goto L_1E6ABB8;
            x0 = t2;
            L_1E6AB48:
            if (MEM64(componentHolder + 0x188) == 0) goto L_1E6ABB4;
            if (MEM64(MEM64(componentHolder + 0x188) + 0x90) == 0) goto L_1E6ABB4;
            if (MEM32(MEM64(MEM64(componentHolder + 0x188) + 0x90) + 0x38) < 0) goto L_1E6ABB8;
            if (MEM64(componentHolder + 0x190) == 0) {
                x0 = MEM64(componentHolder + 0x190);
                goto L_1E6ABB4;
            }
            f8 = ?;
            x0 = MEM64(componentHolder + 0x190);
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            L_1E6AB7C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1E6ABCC;
            t3 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6ABB4;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(t3);
            if (t4 < 0) goto L_1E6ABB8;
            if (MEM64(componentHolder + 0x190) != 0) {
                x0 = MEM64(componentHolder + 0x190);
                x20 = (x20 + 1);
                goto L_1E6AB7C;
            }
            x0 = MEM64(componentHolder + 0x190);
            L_1E6ABB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E6ABB8:
            x0 = 1;
            L_1E6ABBC:
            return x0;
            L_1E6ABCC:
            x0 = 0;
            goto L_1E6ABBC;
        }

        // RVA: 0x1E6671C Offset: 0x1E6671C
        public bool CanPilotCurrentShip()
        {
            if ((*(0x3B0A437) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E66750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A437) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E66750:
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E66770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E66770:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E667B4;
            t3 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E667E8;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(t3);
            if ((t4 & 1) == 0) goto L_1E667B4;
            t5 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E667E8;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsDocked(t5);
            if ((t6 & 1) == 0) goto L_1E667C4;
            L_1E667B4:
            x0 = 0;
            L_1E667B8:
            return x0;
            L_1E667C4:
            t7 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E667E8;
            }
            if (MEM64(t7 + 0xE0) == 0) {
                x0 = t7;
                goto L_1E667E8;
            }
            x0 = (MEM8(MEM64(t7 + 0xE0) + 0xA7) != 0 ? 1 : 0);
            goto L_1E667B8;
            L_1E667E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E667EC Offset: 0x1E667EC
        public bool CanUndockCurrentShip()
        {
            t1 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E66804;
            }
            return Pixelfactor.IP.UI.DockUI.CanUndockShip(t1, MEM64(t1 + 0x88)); // tail call
            L_1E66804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6ABD4 Offset: 0x1E6ABD4
        public bool CanUndockShip(UnitComponentHolder unitComponents)
        {
            if ((*(0x3B0A438) & 1) != 0) {
                x0 = this;
                x1 = unitComponents;
                x19 = unitComponents;
                goto L_1E6AC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A438) = 1;
            L_1E6AC00:
            if (unitComponents == 0) goto L_1E6AC7C;
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(unitComponents);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E6AC68;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.CanUndock(unitComponents);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E6AC68;
            }
            if (MEM64(unitComponents + 0x188) == 0) {
                x0 = MEM64(unitComponents + 0x188);
                goto L_1E6AC7C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(unitComponents + 0x188));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E6AC68;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = MEM64(unitComponents + 0x188);
                goto L_1E6AC54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = MEM64(unitComponents + 0x188);
            L_1E6AC54:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.IsPilottedByNpc(x19);
            x0 = t4;
            x8 = (t4 ^ 1);
            goto L_1E6AC6C;
            L_1E6AC68:
            x8 = 0;
            L_1E6AC6C:
            return (x8 & 1);
            L_1E6AC7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E66638 Offset: 0x1E66638
        public void PilotCurrentShip()
        {
            if ((*(0x3B0A439) & 1) != 0) {
                x19 = this;
                goto L_1E66670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Pilot button clicked but can't pilot ship" /* string literal */);
            *(0x3B0A439) = 1;
            L_1E66670:
            t1 = Pixelfactor.IP.UI.DockUI.CanPilotCurrentShip(this);
            if ((t1 & 1) == 0) goto L_1E666E4;
            t2 = Pixelfactor.IP.UI.DockUI.get_engine(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E66718;
            }
            Pixelfactor.IP.Engine.EngineASX.set_IsPaused(t2, 0);
            t3 = Pixelfactor.IP.UI.DockUI.get_engine(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E66718;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E66718;
            }
            t5 = Pixelfactor.IP.UI.DockUI.get_engine(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E66718;
            }
            if (MEM64(t5 + 0x4B0) == 0) {
                x0 = t5;
                goto L_1E66718;
            }
            if (MEM64(t4 + 0x88) == 0) {
                x0 = t5;
                goto L_1E66718;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(t4 + 0x88), MEM64(MEM64(t5 + 0x4B0) + 0x48));
            t6 = Pixelfactor.IP.UI.DockUI.get_engine(x0);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E66718;
            }
            Pixelfactor.IP.Engine.EngineASX.ShowHud(t6); // tail call
            return;
            L_1E666E4:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Pilot button clicked but can't pilot ship" /* string literal */);
                goto L_1E66704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Pilot button clicked but can't pilot ship" /* string literal */);
            L_1E66704:
            UnityEngine.Debug.LogWarning(MEM64(x19)); // tail call
            return;
            L_1E66718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E664B8 Offset: 0x1E664B8
        public void UndockCurrentShip()
        {
            if ((*(0x3B0A43A) & 1) != 0) {
                x19 = this;
                goto L_1E664FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Dock button clicked but can't undock" /* string literal */);
            *(0x3B0A43A) = 1;
            L_1E664FC:
            t1 = Pixelfactor.IP.UI.DockUI.CanUndockCurrentShip(this);
            if ((t1 & 1) == 0) goto L_1E665CC;
            t2 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E66600;
            }
            t3 = Pixelfactor.IP.UI.DockUI.get_engine(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E66600;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = t3;
                goto L_1E66600;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = t3;
                goto L_1E66600;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(t2 + 0x88), MEM64(MEM64(t3 + 0x4B0) + 0x48));
            t4 = Pixelfactor.IP.UI.DockUI.get_PlayerCurrentUnit(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E66600;
            }
            if (MEM64(t4 + 0x88) == 0) {
                x0 = MEM64(t4 + 0x88);
                goto L_1E66600;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.UndockIfDocked(MEM64(t4 + 0x88));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E66570;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E66570:
            if (*(0x3B067FB) != 0) goto L_1E66590;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E66590:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E665A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E665A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E66600;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E66600;
            }
            Pixelfactor.IP.Engine.HudCamera.ResetOrientation(t5); // tail call
            return;
            L_1E665CC:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Dock button clicked but can't undock" /* string literal */);
                goto L_1E665EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Dock button clicked but can't undock" /* string literal */);
            L_1E665EC:
            UnityEngine.Debug.LogWarning(MEM64(x19)); // tail call
            return;
            L_1E66600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6AC80 Offset: 0x1E6AC80
        public void UndockShip(UnitComponentHolder ship)
        {
            if ((*(0x3B0A43B) & 1) != 0) {
                x0 = this;
                x19 = ship;
                goto L_1E6ACC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Dock button clicked but can't undock" /* string literal */);
            *(0x3B0A43B) = 1;
            L_1E6ACC4:
            t1 = Pixelfactor.IP.UI.DockUI.CanUndockShip(x0, ship);
            if ((t1 & 1) == 0) goto L_1E6ADA4;
            if (ship == 0) {
                x0 = t1;
                goto L_1E6ADE4;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(ship);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E6ADE4;
            }
            if (MEM8(t2 + 0xA7) == 0) goto L_1E6AD0C;
            t3 = Pixelfactor.IP.UI.DockUI.get_engine(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6ADE4;
            }
            if (MEM64(t3 + 0x4B0) == 0) {
                x0 = t3;
                goto L_1E6ADE4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(ship, MEM64(MEM64(t3 + 0x4B0) + 0x48));
            L_1E6AD0C:
            Pixelfactor.IP.Engine.UnitComponentHolder.UndockIfDocked(ship);
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(ship);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E6ADE4;
            }
            if (MEM8(t4 + 0xA7) == 0) goto L_1E6ADD8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6AD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6AD48:
            if (*(0x3B067FB) != 0) goto L_1E6AD68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6AD68:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E6AD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E6AD7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E6ADE4;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E6ADE4;
            }
            Pixelfactor.IP.Engine.HudCamera.ResetOrientation(t5); // tail call
            return;
            L_1E6ADA4:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Dock button clicked but can't undock" /* string literal */);
                goto L_1E6ADC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Dock button clicked but can't undock" /* string literal */);
            L_1E6ADC4:
            UnityEngine.Debug.LogWarning(MEM64(x19)); // tail call
            return;
            L_1E6ADD8:
            return;
            L_1E6ADE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6ADE8 Offset: 0x1E6ADE8
        public void NavigateToInitialScreen()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                goto L_1E6AE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E6AE0C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E6AE34;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitMainScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58)); // tail call
            return;
            L_1E6AE34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6AE38 Offset: 0x1E6AE38
        public void PlayBuySellBeep()
        {
            if ((*(0x3B0A43C) & 1) != 0) {
                x0 = this;
                goto L_1E6AE60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A43C) = 1;
            L_1E6AE60:
            t1 = Pixelfactor.IP.UI.DockUI.get_engine(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6AF00;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(t1 + 0x348);
                goto L_1E6AE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(t1 + 0x348);
            L_1E6AE88:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1E6AEF4;
            t3 = Pixelfactor.IP.UI.DockUI.get_engine(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6AF00;
            }
            if (*(0x3B0666F) != 0) {
                x19 = MEM64(t3 + 0x348);
                goto L_1E6AEC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = MEM64(t3 + 0x348);
            L_1E6AEC8:
            UnityEngine.AudioSource.PlayClipAtPoint(x19, 0); // tail call
            return;
            L_1E6AEF4:
            return;
            L_1E6AF00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6AF04 Offset: 0x1E6AF04
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
