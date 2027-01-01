// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.HUDScannerDisplay
// TypeDefIndex: 896
// ============================================================================
namespace Pixelfactor.IP.UI.HUDScannerDisplay
{
    public class HUDScannerDisplayListItem : ScrollListItem<HUDScannerItem>
    {
        // ---- Fields ----
        public Graphic MissionPathIcon; // 0x38
        public Graphic CustomPathIcon; // 0x40
        public UnitConditionControllerUI UnitConditionController; // 0x48
        public TextMeshProUGUI NameText; // 0x50
        public TextMeshProUGUI DistanceText; // 0x58

        // ---- Methods ----

        // RVA: 0x1EB64F8 Offset: 0x1EB64F8
        public override void Refresh()
        {
            if ((*(0x3B0A7A0) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<HUDScannerItem>.Refresh()));
                goto L_1EB652C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<HUDScannerItem>.Refresh()));
            *(0x3B0A7A0) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<HUDScannerItem>.Refresh()));
            L_1EB652C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1EB65E4;
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_1EB65E4;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.UnitConditionController, MEM64(MEM64(this + 0x18) + 0x10));
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_1EB65E4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.UnitConditionController) + 0x178))(this.UnitConditionController, MEM64(MEM64(this.UnitConditionController) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.MissionPathIcon == 0) {
                x0 = this.MissionPathIcon;
                goto L_1EB65E4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.MissionPathIcon);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1EB65E4;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_1EB65E4;
            }
            UnityEngine.GameObject.SetActive(t2, MEM8(MEM64(this + 0x18) + 0x1D));
            if (this.CustomPathIcon == 0) {
                x0 = this.CustomPathIcon;
                goto L_1EB65E4;
            }
            t3 = UnityEngine.Component.get_gameObject(this.CustomPathIcon);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_1EB65E4;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1EB65E4;
            }
            UnityEngine.GameObject.SetActive(t3, MEM8(MEM64(this + 0x18) + 0x1C));
            if (MEM64(this + 0x18) == 0) goto L_1EB65D8;
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListItem.RefreshNameText(this);
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListItem.RefreshDistanceText(this); // tail call
            return;
            L_1EB65D8:
            return;
            L_1EB65E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB66E8 Offset: 0x1EB66E8
        private void RefreshDistanceText()
        {
            t1 = Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListItem.GetDistanceText(this, MEM64(this + 0x18));
            if (this.DistanceText == 0) {
                x0 = t1;
                goto L_1EB6718;
            }
            goto MEM64(MEM64(this.DistanceText) + 0x558); // indirect jump / switch
            L_1EB6718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB65E8 Offset: 0x1EB65E8
        private void RefreshNameText()
        {
            if ((*(0x3B0A7A1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB6614;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A7A1) = 1;
            L_1EB6614:
            if (MEM64(this + 0x18) == 0) goto L_1EB66E4;
            t1 = Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListItem.GetNameText(x0, MEM64(MEM64(this + 0x18) + 0x10));
            if (this.NameText == 0) {
                x0 = t1;
                goto L_1EB66E4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.NameText) + 0x558))(this.NameText, t1, MEM64(MEM64(this.NameText) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB665C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB665C:
            if (*(0x3B067FB) != 0) goto L_1EB667C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB667C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB6690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB6690:
            if (MEM64(this + 0x18) == 0) goto L_1EB66E4;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB66E4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t4 = Pixelfactor.IP.UI.UnitInfoHelper.GetUnitDisplayColor(MEM64(MEM64(this + 0x18) + 0x10), t3);
            if (this.NameText == 0) {
                x0 = t4;
                goto L_1EB66E4;
            }
            goto MEM64(MEM64(this.NameText) + 0x2A8); // indirect jump / switch
            L_1EB66E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB671C Offset: 0x1EB671C
        private string GetDistanceText(HUDScannerItem item)
        {
            if ((*(0x3B0A7A2) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = item;
                goto L_1EB674C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A7A2) = 1;
            L_1EB674C:
            if (item == 0) goto L_1EB6784;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f8 = MEM32(item + 0x18);
                goto L_1EB676C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f8 = MEM32(item + 0x18);
            L_1EB676C:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatDistance(0); // tail call
            L_1EB6784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6788 Offset: 0x1EB6788
        private string GetNameText(Unit item)
        {
            if ((*(0x3B0A7A3) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB67CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            *(0x3B0A7A3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB67CC:
            local_c = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EB67E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EB67E0:
            if (*(0x3B067FB) != 0) goto L_1EB6800;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB6800:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB6814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB6814:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EB6878;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = t1;
                goto L_1EB6848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = t1;
            L_1EB6848:
            t2 = Pixelfactor.IP.UnitNamer.GetNameWithFactionAndFleet(x20, item, 0, 1, 1, (sp + 12));
            return t2;
            L_1EB6878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB687C Offset: 0x1EB687C
        public override void Tick()
        {
            if ((*(0x3B0A7A4) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<HUDScannerItem>.Tick()));
                goto L_1EB68B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<HUDScannerItem>.Tick()));
            *(0x3B0A7A4) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<HUDScannerItem>.Tick()));
            L_1EB68B0:
            Pixelfactor.IP.UI.ScrollListItem<object>.Tick(this);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_1EB68D8;
            }
            goto MEM64(MEM64(this.UnitConditionController) + 0x178); // indirect jump / switch
            L_1EB68D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB68DC Offset: 0x1EB68DC
        public override void CleanupOnDisable()
        {
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_1EB68F4;
            }
            Pixelfactor.IP.UnitConditionControllerUI.CleanupOnDisable(this.UnitConditionController); // tail call
            return;
            L_1EB68F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB68F8 Offset: 0x1EB68F8
        public void .ctor()
        {
            if ((*(0x3B0A7A5) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<HUDScannerItem>..ctor()));
                goto L_1EB692C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<HUDScannerItem>..ctor()));
            *(0x3B0A7A5) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<HUDScannerItem>..ctor()));
            L_1EB692C:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
