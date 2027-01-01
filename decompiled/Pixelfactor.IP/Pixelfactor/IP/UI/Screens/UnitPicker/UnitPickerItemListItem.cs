// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitPicker
// TypeDefIndex: 395
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitPicker
{
    public class UnitPickerItemListItem : ScrollListItem<UnitPickerItem>
    {
        // ---- Fields ----
        public TextMeshProUGUI NameLabel; // 0x38
        public TextMeshProUGUI SectorLabel; // 0x40
        public UnitConditionControllerUI UnitConditionController; // 0x48
        public CargoUsageSlider CargoUsageSlider; // 0x50

        // ---- Methods ----

        // RVA: 0x2186D88 Offset: 0x2186D88
        public override void Refresh()
        {
            if ((*(0x3B0C18C) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitPickerItem>.Refresh()));
                goto L_2186DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitPickerItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            *(0x3B0C18C) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitPickerItem>.Refresh()));
            L_2186DE0:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_2186F80;
            }
            t1 = UnityEngine.Component.get_gameObject(this.UnitConditionController);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_2186F80;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(MEM64(this + 0x18) + 0x10);
                goto L_2186E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(MEM64(this + 0x18) + 0x10);
            L_2186E24:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t2;
                goto L_2186F80;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1));
            if (this.CargoUsageSlider == 0) {
                x0 = this.CargoUsageSlider;
                goto L_2186F80;
            }
            t3 = UnityEngine.Component.get_gameObject(this.CargoUsageSlider);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_2186F80;
            }
            t4 = UnityEngine.Object.op_Inequality(MEM64(MEM64(this + 0x18) + 0x10), 0);
            if (t3 == 0) {
                x0 = t4;
                goto L_2186F80;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 & 1));
            if (MEM64(this + 0x18) == 0) goto L_2186F80;
            t5 = UnityEngine.Object.op_Inequality(MEM64(MEM64(this + 0x18) + 0x10), 0);
            if ((t5 & 1) == 0) goto L_2186F28;
            if (MEM64(this + 0x18) == 0) {
                x0 = t5;
                goto L_2186F80;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x10);
                goto L_2186F80;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(MEM64(this + 0x18) + 0x10));
            if (this.CargoUsageSlider == 0) {
                x0 = t6;
                goto L_2186F80;
            }
            Pixelfactor.IP.UI.CargoUsageSlider.RefreshFromCargoBayComponent(this.CargoUsageSlider, t6);
            if (MEM64(this + 0x18) == 0) goto L_2186F80;
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_2186F80;
            Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerItemListItem.RefreshNameLabelText(this);
            Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerItemListItem.RefreshNameLabelColor(this, MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0xA8));
            Pixelfactor.IP.UI.Screens.UnitPicker.UnitPickerItemListItem.RefreshSectorLabelText(this);
            if (MEM64(this + 0x18) == 0) goto L_2186F80;
            if (this.UnitConditionController == 0) {
                x0 = this.UnitConditionController;
                goto L_2186F80;
            }
            Pixelfactor.IP.UnitConditionControllerUI.set_LocalUnit(this.UnitConditionController, MEM64(MEM64(this + 0x18) + 0x10)); // tail call
            return;
            L_2186F28:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_2186F80;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x558))(this.NameLabel, "None" /* string literal */, MEM64(MEM64(this.NameLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.SectorLabel == 0) {
                x0 = this.SectorLabel;
                goto L_2186F80;
            }
            goto MEM64(MEM64(this.SectorLabel) + 0x558); // indirect jump / switch
            L_2186F80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2186F84 Offset: 0x2186F84
        private void RefreshNameLabelText()
        {
            if ((*(0x3B0C18D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2186FB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C18D) = 1;
            L_2186FB0:
            if (MEM64(this + 0x18) == 0) goto L_218700C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.NameLabel;
                x20 = MEM64(MEM64(this + 0x18) + 0x10);
                goto L_2186FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.NameLabel;
            x20 = MEM64(MEM64(this + 0x18) + 0x10);
            L_2186FD8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 0);
            if (x19 == 0) {
                x0 = t1;
                goto L_218700C;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_218700C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2187010 Offset: 0x2187010
        private void RefreshNameLabelColor(Faction unitFaction)
        {
            if ((*(0x3B0C18E) & 1) != 0) {
                x1 = unitFaction;
                x19 = unitFaction;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2187058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C18E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2187058:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2187068;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2187068:
            t1 = UnityEngine.Object.op_Inequality(unitFaction, 0);
            if ((t1 & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = 0x3b06000;
                goto L_2187150;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = 0x3b06000;
                goto L_2187098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = 0x3b06000;
            L_2187098:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21870B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21870B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21870C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21870C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2187244;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t2;
                goto L_21870F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t2;
            L_21870F4:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_2187150;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = this.NameLabel;
                goto L_218711C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = this.NameLabel;
            L_218711C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2187138;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2187138:
            if (MEM32(MEM64(x20) + 0xE0) == 0) {
                x0 = MEM64(x20);
                goto L_21871B8;
            }
            x0 = MEM64(x20);
            x22 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
            goto L_21871E4;
            L_2187150:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(x21 + 0x38);
                goto L_2187164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(x21 + 0x38);
            L_2187164:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2187180;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2187180:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2187194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2187194:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2187244;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_AttitudeNeutralColor(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x19 == 0) {
                x0 = t4;
                goto L_2187244;
            }
            x8 = MEM64(x19);
            goto L_218722C;
            L_21871B8:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x23 + 0x7FB) != 0) {
                x0 = MEM64(x20);
                x22 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
                goto L_21871E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x22 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
            L_21871E4:
            if (MEM32(x0 + 0xE0) != 0) goto L_21871F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_21871F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2187244;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t5;
                goto L_2187244;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x22, x19, t5);
            if (x21 == 0) {
                x0 = t6;
                goto L_2187244;
            }
            x8 = MEM64(x21);
            L_218722C:
            goto MEM64(x8 + 0x2A8); // indirect jump / switch
            L_2187244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2187248 Offset: 0x2187248
        private void RefreshSectorLabelText()
        {
            if ((*(0x3B0C18F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2187290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0C18F) = 1;
            L_2187290:
            if (MEM64(this + 0x18) == 0) goto L_218737C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x18);
                goto L_21872B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x18);
            L_21872B4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21872F4;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_218737C;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = t1;
                goto L_218737C;
            }
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20);
                goto L_218737C;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20), MEM64(MEM64(this + 0x18) + 0x18));
            x0 = t2;
            x1 = t2;
            goto L_21872F8;
            L_21872F4:
            x1 = 0;
            L_21872F8:
            if (MEM64(this + 0x18) == 0) goto L_218737C;
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_218737C;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), x1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.SectorLabel;
                x20 = MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20);
                goto L_2187340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.SectorLabel;
            x20 = MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x20);
            L_2187340:
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.GetSectorNameAndDistance(x20, 0);
            if (x19 == 0) {
                x0 = t3;
                goto L_218737C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x558))(x19, t3, MEM64(MEM64(x19) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_218737C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2187380 Offset: 0x2187380
        public void .ctor()
        {
            if ((*(0x3B0C190) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitPickerItem>..ctor()));
                goto L_21873B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitPickerItem>..ctor()));
            *(0x3B0C190) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitPickerItem>..ctor()));
            L_21873B4:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
