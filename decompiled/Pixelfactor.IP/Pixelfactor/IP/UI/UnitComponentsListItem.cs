// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 304
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UnitComponentsListItem : ScrollListItem<ComponentBay>
    {
        // ---- Fields ----
        public Image FiringArcImage; // 0x38
        public Graphic AutoFireEnabledGraphic; // 0x40
        public Image IconImage; // 0x48
        public Slider ConditionSlider; // 0x50
        public Image ConditionSliderColorTarget; // 0x58
        public TextMeshProUGUI NameLabel; // 0x60
        public TextMeshProUGUI InstalledLabel; // 0x68
        public Graphic PoweredUpGraphic; // 0x70

        // ---- Methods ----

        // RVA: 0x20B8EAC Offset: 0x20B8EAC
        public override void Refresh()
        {
            if ((*(0x3B0B9EF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
                goto L_20B8F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent));
            *(0x3B0B9EF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
            L_20B8F04:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20B8F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_20B8F24:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B8FFC;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B9018;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFriendlyNameAndIfModded(MEM64(this + 0x18));
            if (this.NameLabel == 0) {
                x0 = t2;
                goto L_20B9018;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x558))(this.NameLabel, t2, MEM64(MEM64(this.NameLabel) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.UnitComponentsListItem.RefreshInstalledText(this);
            Pixelfactor.IP.UI.UnitComponentsListItem.RefreshConditionSlider(this);
            Pixelfactor.IP.UI.UnitComponentsListItem.RefreshPoweredUpGraphic(this);
            Pixelfactor.IP.UI.UnitComponentsListItem.RefreshIconImage(this);
            if (MEM64(this + 0x18) == 0) goto L_20B9018;
            if (MEM64(MEM64(this + 0x18) + 0x38) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x38);
                x20 = this.AutoFireEnabledGraphic;
                goto L_20B8FD4;
            }
            if (MEM8(MEM64(MEM64(MEM64(this + 0x18) + 0x38)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) + 0x12C)) {
                x20 = this.AutoFireEnabledGraphic;
                goto L_20B8FD0;
            }
            if (MEM64((MEM64(MEM64(MEM64(MEM64(this + 0x18) + 0x38)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent)) {
                x0 = MEM64(MEM64(this + 0x18) + 0x38);
                x20 = this.AutoFireEnabledGraphic;
                goto L_20B900C;
            }
            x20 = this.AutoFireEnabledGraphic;
            L_20B8FD0:
            x0 = 0;
            L_20B8FD4:
            if (x20 == 0) goto L_20B9018;
            L_20B8FD8:
            UnityEngine.Behaviour.set_enabled(x20, (x0 & 1));
            Pixelfactor.IP.UI.UnitComponentsListItem.RefreshFiringArcSprite(this); // tail call
            return;
            L_20B8FFC:
            return;
            L_20B900C:
            t4 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_AutoFireActive(x0);
            if (x20 != 0) {
                x0 = t4;
                goto L_20B8FD8;
            }
            x0 = t4;
            L_20B9018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B94CC Offset: 0x20B94CC
        private void RefreshFiringArcSprite()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B95CC;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.ShouldShowFiringArcSprite(MEM64(this + 0x18), 0);
            if (this.FiringArcImage == 0) {
                x0 = t1;
                goto L_20B95CC;
            }
            UnityEngine.Behaviour.set_enabled(this.FiringArcImage, (t1 & 1));
            if ((t1 & 1) == 0) goto L_20B95C0;
            if (this.FiringArcImage == 0) {
                x0 = this.FiringArcImage;
                goto L_20B95CC;
            }
            t2 = UnityEngine.Component.get_transform(this.FiringArcImage);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_20B95CC;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_20B95CC;
            }
            UnityEngine.Transform.get_localRotation(t3);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t4 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t2 == 0) {
                x0 = t4;
                goto L_20B95CC;
            }
            UnityEngine.Transform.set_localRotation(t2, 0);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20B95CC;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFiringArcSprite(MEM64(this + 0x18));
            if (this.FiringArcImage == 0) {
                x0 = t5;
                goto L_20B95CC;
            }
            UnityEngine.UI.Image.set_sprite(this.FiringArcImage, t5); // tail call
            return;
            L_20B95C0:
            return;
            L_20B95CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B9408 Offset: 0x20B9408
        private void RefreshIconImage()
        {
            if ((*(0x3B0B9F0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B9440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B9F0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B9440:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.IconImage;
                goto L_20B9454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.IconImage;
            L_20B9454:
            if (*(0x3B067FB) != 0) goto L_20B9474;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20B9474:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B9488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B9488:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B94C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_20B94C8;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetBayComponentOrAmmoSprite(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this + 0x18));
            if (x20 == 0) {
                x0 = t1;
                goto L_20B94C8;
            }
            UnityEngine.UI.Image.set_sprite(x20, t1); // tail call
            return;
            L_20B94C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B901C Offset: 0x20B901C
        private void RefreshInstalledText()
        {
            if ((*(0x3B0B9F1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Text.StringBuilder));
                goto L_20B9050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0B9F1) = 1;
            x21 = &slot(typeof(System.Text.StringBuilder));
            L_20B9050:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20B90B4;
            System.Text.StringBuilder.ctor(x0);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.RefreshInstalledText(MEM64(this + 0x18), x0, 1);
            t1 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x168))(x0, MEM64(MEM64(x0) + 0x170), x2, x3, x4, x5, x6, x7);
            if (this.InstalledLabel == 0) {
                x0 = t1;
                goto L_20B90B4;
            }
            goto MEM64(MEM64(this.InstalledLabel) + 0x558); // indirect jump / switch
            L_20B90B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B95D0 Offset: 0x20B95D0
        public override void Tick()
        {
            if ((*(0x3B0B9F2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Tick()));
                goto L_20B961C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Tick()));
            *(0x3B0B9F2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Tick()));
            L_20B961C:
            Pixelfactor.IP.UI.ScrollListItem<object>.Tick(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20B963C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_20B963C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B9664;
            Pixelfactor.IP.UI.UnitComponentsListItem.RefreshInstalledText(this); // tail call
            return;
            L_20B9664:
            return;
        }

        // RVA: 0x20B9264 Offset: 0x20B9264
        private void RefreshPoweredUpGraphic()
        {
            if ((*(0x3B0B9F3) & 1) != 0) {
                x19 = this;
                goto L_20B92A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9F3) = 1;
            L_20B92A0:
            if (this.PoweredUpGraphic == 0) {
                x0 = this.PoweredUpGraphic;
                goto L_20B9404;
            }
            t1 = UnityEngine.Component.get_gameObject(this.PoweredUpGraphic);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_20B9404;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(MEM64(this + 0x18) + 0x38);
                goto L_20B92D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(MEM64(this + 0x18) + 0x38);
            L_20B92D8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t2;
                goto L_20B9404;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1));
            if (MEM64(this + 0x18) == 0) goto L_20B9404;
            t3 = UnityEngine.Object.op_Inequality(MEM64(MEM64(this + 0x18) + 0x38), 0);
            if ((t3 & 1) == 0) goto L_20B93E0;
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_20B9404;
            }
            if (MEM64(MEM64(this + 0x18) + 0x38) == 0) {
                x0 = t3;
                goto L_20B9404;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = this.PoweredUpGraphic;
                x20 = MEM8(MEM64(MEM64(this + 0x18) + 0x38) + 0x48);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x9 = MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0);
                goto L_20B9348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = this.PoweredUpGraphic;
            x20 = MEM8(MEM64(MEM64(this + 0x18) + 0x38) + 0x48);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B9348:
            if (*(0x3B07B16) != 0) goto L_20B9368;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B9368:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B937C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B937C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B9404;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20B9404;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_20B9404;
            if (x20 == 0) {
                x11 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8);
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_20B93F0;
            }
            if (x19 == 0) goto L_20B9404;
            x10 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0xa8);
            x11 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0xac);
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0xa0);
            x9 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0xa4);
            L_20B93B0:
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_20B93E0:
            return;
            L_20B93F0:
            if (x19 != 0) {
                x10 = (x11 + 0x98);
                x11 = (x11 + 0x9c);
                x8 = (x11 + 0x90);
                x9 = (x11 + 0x94);
                goto L_20B93B0;
            }
            L_20B9404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B90B8 Offset: 0x20B90B8
        private void RefreshConditionSlider()
        {
            if ((*(0x3B0B9F4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20B90F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9F4) = 1;
            L_20B90F4:
            if (MEM64(this + 0x18) == 0) goto L_20B9260;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x38);
                goto L_20B9118;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x38);
            L_20B9118:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20B914C;
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_20B9260;
            }
            if (MEM64(MEM64(this + 0x18) + 0x38) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x38);
                goto L_20B9260;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsDamaged(MEM64(MEM64(this + 0x18) + 0x38));
            x20 = t2;
            goto L_20B9150;
            L_20B914C:
            x20 = 0;
            L_20B9150:
            if (this.ConditionSlider == 0) {
                x0 = this.ConditionSlider;
                goto L_20B9260;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ConditionSlider);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B9260;
            }
            UnityEngine.GameObject.SetActive(t3, (x20 & 1));
            if ((x20 & 1) == 0) goto L_20B9250;
            if (MEM64(this + 0x18) == 0) goto L_20B9260;
            if (MEM64(MEM64(this + 0x18) + 0x38) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x38);
                goto L_20B9260;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(MEM64(MEM64(this + 0x18) + 0x38));
            if (this.ConditionSlider == 0) goto L_20B9260;
            t4 = INDIRECT_CALL(MEM64(MEM64(this.ConditionSlider) + 0x428))(this.ConditionSlider, MEM64(MEM64(this.ConditionSlider) + 0x430), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.ConditionSliderColorTarget;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B91C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.ConditionSliderColorTarget;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B91C4:
            if (*(0x3B067FB) != 0) goto L_20B91E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20B91E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B91F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B91F8:
            if (MEM64(this + 0x18) == 0) goto L_20B9260;
            if (MEM64(MEM64(this + 0x18) + 0x38) == 0) goto L_20B9260;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(MEM64(MEM64(this + 0x18) + 0x38));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B9260;
            t5 = Pixelfactor.IP.Engine.EngineASX.GetHullColor(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            if (x20 == 0) {
                x0 = t5;
                goto L_20B9260;
            }
            goto MEM64(MEM64(x20) + 0x2A8); // indirect jump / switch
            L_20B9250:
            return;
            L_20B9260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B9674 Offset: 0x20B9674
        public void .ctor()
        {
            if ((*(0x3B0B9F5) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
                goto L_20B96A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
            *(0x3B0B9F5) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
            L_20B96A8:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
