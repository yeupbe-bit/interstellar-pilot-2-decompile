// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 113
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DockedShipItemUI : ScrollListItem<UnitComponentHolder>
    {
        // ---- Fields ----
        public UnitConditionControllerUI UnitConditionController; // 0x38
        public Text FactionLabel; // 0x40
        public TextMeshProUGUI NameLabel; // 0x48
        public Text OwnedShipLabel; // 0x50
        public Text CurrentShipLabel; // 0x58
        public Faction LocalFaction; // 0x60

        // ---- Methods ----

        // RVA: 0x1E686C4 Offset: 0x1E686C4
        public override void Refresh()
        {
            if ((*(0x3B0A418) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>.Refresh()));
                goto L_1E68728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0A418) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>.Refresh()));
            L_1E68728:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1E68748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_1E68748:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.UnitConditionController;
                goto L_1E68904;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_1E68954;
            }
            if (this.UnitConditionController == 0) {
                x0 = t1;
                goto L_1E68954;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.UnitConditionController, MEM64(MEM64(this + 0x18) + 0x188));
            Pixelfactor.IP.UI.DockedShipItemUI.RefreshNameLabel(this);
            if (MEM64(this + 0x18) == 0) goto L_1E68954;
            if (MEM64(MEM64(this + 0x18) + 0x188) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x188);
                goto L_1E68954;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(MEM64(this + 0x18) + 0x188));
            if (this.OwnedShipLabel == 0) {
                x0 = t2;
                goto L_1E68954;
            }
            t3 = UnityEngine.Component.get_gameObject(this.OwnedShipLabel);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E68954;
            }
            UnityEngine.GameObject.SetActive(t3, (t2 & 1));
            if (this.CurrentShipLabel == 0) {
                x0 = this.CurrentShipLabel;
                goto L_1E68954;
            }
            t4 = UnityEngine.Component.get_gameObject(this.CurrentShipLabel);
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_1E68954;
            }
            if (MEM64(MEM64(this + 0x18) + 0x188) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x188);
                goto L_1E68954;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(MEM64(MEM64(this + 0x18) + 0x188));
            if (t4 == 0) {
                x0 = t5;
                goto L_1E68954;
            }
            UnityEngine.GameObject.SetActive(t4, (t5 & 1));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.FactionLabel;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E68820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.FactionLabel;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E68820:
            if (*(0x3B067FB) != 0) goto L_1E68840;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E68840:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E68854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E68854:
            if (MEM64(this + 0x18) == 0) goto L_1E68954;
            if (MEM64(MEM64(this + 0x18) + 0x188) == 0) goto L_1E68954;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E68954;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(MEM64(MEM64(this + 0x18) + 0x188) + 0xA8), this.LocalFaction);
            if (x20 == 0) {
                x0 = t6;
                goto L_1E68954;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t7;
                goto L_1E68954;
            }
            if (MEM64(MEM64(this + 0x18) + 0x188) == 0) {
                x0 = t7;
                goto L_1E68954;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this + 0x18) + 0x188) + 0xA8);
                goto L_1E688BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(this + 0x18) + 0x188) + 0xA8);
            L_1E688BC:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                x20 = this.FactionLabel;
                goto L_1E68924;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t8;
                goto L_1E68954;
            }
            if (MEM64(MEM64(this + 0x18) + 0x188) == 0) {
                x0 = t8;
                goto L_1E68954;
            }
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x188) + 0xA8) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x18) + 0x188) + 0xA8);
                goto L_1E68954;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(MEM64(MEM64(this + 0x18) + 0x188) + 0xA8));
            if (this.FactionLabel == 0) {
                x0 = t9;
                goto L_1E68954;
            }
            x20 = this.FactionLabel;
            x8 = MEM64(this.FactionLabel);
            goto L_1E68938;
            L_1E68904:
            if (x8 == 0) goto L_1E68954;
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(x8, 0); // tail call
            return;
            L_1E68924:
            if (x20 == 0) goto L_1E68954;
            x8 = MEM64(x20);
            L_1E68938:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_1E68954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E68958 Offset: 0x1E68958
        private void RefreshNameLabel()
        {
            if ((*(0x3B0A419) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1E68988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A419) = 1;
            x20 = 0x3b0a000;
            L_1E68988:
            if (MEM64(this + 0x18) == 0) goto L_1E68A28;
            if (MEM64(MEM64(this + 0x18) + 0x188) == 0) goto L_1E68A28;
            if (MEM64(MEM64(this + 0x18) + 0xF8) == 0) goto L_1E68A28;
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(this + 0x18) + 0xF8));
            t2 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(MEM64(MEM64(this + 0x18) + 0xF8), MEM64(MEM64(MEM64(this + 0x18) + 0x188) + 0xA8), t1);
            if (this.NameLabel == 0) {
                x0 = t2;
                x20 = this.NameLabel;
                goto L_1E68A28;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x2A8))(this.NameLabel, MEM64(MEM64(this.NameLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                x20 = this.NameLabel;
                goto L_1E68A28;
            }
            if (MEM64(MEM64(this + 0x18) + 0x188) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x188);
                x20 = this.NameLabel;
                goto L_1E68A28;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(MEM64(this + 0x18) + 0x188));
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                x20 = this.NameLabel;
                goto L_1E68A28;
            }
            if ((t4 & 1) == 0) {
                x19 = this.NameLabel;
                x20 = MEM64(MEM64(this + 0x18) + 0x188);
                goto L_1E68A2C;
            }
            t5 = Pixelfactor.IP.UI.Screens.ShipListHelper.GetShipNameClassAndFleetWithEmbeddedFleetSprite(MEM64(MEM64(this + 0x18) + 0x188), 0, 0, 1);
            if (this.NameLabel != 0) {
                x0 = t5;
                x19 = this.NameLabel;
                goto L_1E68A58;
            }
            x0 = t5;
            x19 = this.NameLabel;
            x20 = MEM64(MEM64(this + 0x18) + 0x188);
            L_1E68A28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E68A2C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1E68A44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E68A44:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 0);
            if (x19 == 0) {
                x0 = t6;
                goto L_1E68A28;
            }
            x0 = t6;
            L_1E68A58:
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
        }

        // RVA: 0x1E68A7C Offset: 0x1E68A7C
        public void .ctor()
        {
            if ((*(0x3B0A41A) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>..ctor()));
                goto L_1E68AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>..ctor()));
            *(0x3B0A41A) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitComponentHolder>..ctor()));
            L_1E68AB0:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
