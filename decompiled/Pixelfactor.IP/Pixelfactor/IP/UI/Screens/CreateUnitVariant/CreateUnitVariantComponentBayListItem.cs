// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 784
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class CreateUnitVariantComponentBayListItem : ScrollListItem<ComponentBay>
    {
        // ---- Fields ----
        public Image FiringArcImage; // 0x38
        public Image IconImage; // 0x40
        public Color NothingInstalledColor; // 0x48
        public Text NameText; // 0x58
        public Text InstalledText; // 0x60
        private Color defaultNameTextColor; // 0x68

        // ---- Methods ----

        // RVA: 0x1E8D7BC Offset: 0x1E8D7BC
        public CreateUnitVariantComponentsScreen get_ParentScreen()
        {
            if ((*(0x3B0A5CD) & 1) != 0) {
                x19 = this;
                goto L_1E8D7F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentBayList));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.get_ParentList()));
            *(0x3B0A5CD) = 1;
            L_1E8D7F4:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1E8D844;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentBayList) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentBayList);
                goto L_1E8D840;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentBayList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentBayList)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentBayList);
                goto L_1E8D840;
            }
            return MEM64(MEM64(this + 0x20) + 0xF8);
            L_1E8D840:
            il2cpp_helper_0xB0EE7C(x0);
            L_1E8D844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8D848 Offset: 0x1E8D848
        protected override void awake()
        {
            if ((*(0x3B0A5CE) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.awake()));
                goto L_1E8D87C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.awake()));
            *(0x3B0A5CE) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.awake()));
            L_1E8D87C:
            Pixelfactor.IP.UI.ScrollListItem<object>.awake(this);
            if (this.NameText == 0) {
                x0 = this.NameText;
                goto L_1E8D8B4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.NameText) + 0x298))(this.NameText, MEM64(MEM64(this.NameText) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.defaultNameTextColor = f0;
            MEM64(this + 0x70) = f1;
            MEM64(this + 0x70) = f2;
            MEM64(this + 0x78) = f3;
            return;
            L_1E8D8B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8D8B8 Offset: 0x1E8D8B8
        public override void Refresh()
        {
            if ((*(0x3B0A5CF) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
                goto L_1E8D914;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0A5CF) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
            L_1E8D914:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E8DAFC;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFriendlyName(MEM64(this + 0x18));
            if (this.NameText == 0) {
                x0 = t1;
                goto L_1E8DAFC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.NameText) + 0x5E8))(this.NameText, t1, MEM64(MEM64(this.NameText) + 0x5F0), x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentBayListItem.get_ParentScreen(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E8DAFC;
            }
            t4 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetBayComponentClass(MEM64(t3 + 0xC0), MEM64(this + 0x18));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t4;
                x21 = this.InstalledText;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E8D990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t4;
            x21 = this.InstalledText;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E8D990:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E8D9C4;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_1E8DAFC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x178))(x20, MEM64(MEM64(x20) + 0x180), x2, x3, x4, x5, x6, x7);
            if (x21 != 0) {
                x1 = t6;
                goto L_1E8D9D4;
            }
            x0 = t6;
            x1 = t6;
            goto L_1E8DAFC;
            L_1E8D9C4:
            if (x21 == 0) {
                x1 = "[None]" /* string literal */;
                goto L_1E8DAFC;
            }
            x1 = "[None]" /* string literal */;
            L_1E8D9D4:
            t7 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x5E8))(x21, x1, MEM64(MEM64(x21) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.NameText;
                goto L_1E8D9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.NameText;
            L_1E8D9FC:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1E8DA28;
            }
            if (x21 != 0) {
                x10 = (this + 0x70);
                x11 = (this + 0x74);
                x8 = (this + 0x68);
                x9 = (this + 0x6c);
                goto L_1E8DA3C;
            }
            x0 = t8;
            goto L_1E8DAFC;
            L_1E8DA28:
            if (x21 == 0) goto L_1E8DAFC;
            x10 = (this + 0x50);
            x11 = (this + 0x54);
            x8 = (this + 0x48);
            x9 = (this + 0x4c);
            L_1E8DA3C:
            t9 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2A8))(x21, MEM64(MEM64(x21) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = this.IconImage;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E8DA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = this.IconImage;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E8DA7C:
            if (*(0x3B067FB) != 0) goto L_1E8DA9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E8DA9C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E8DAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E8DAB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E8DAFC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E8DAFC;
            }
            t10 = Pixelfactor.IP.Engine.EngineResources.GetBayComponentOrAmmoSprite(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this + 0x18), x20);
            if (x21 == 0) {
                x0 = t10;
                goto L_1E8DAFC;
            }
            UnityEngine.UI.Image.set_sprite(x21, t10);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantComponentBayListItem.RefreshFiringArcSprite(this); // tail call
            return;
            L_1E8DAFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8DB00 Offset: 0x1E8DB00
        private void RefreshFiringArcSprite()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E8DC00;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.ShouldShowFiringArcSprite(MEM64(this + 0x18), 1);
            if (this.FiringArcImage == 0) {
                x0 = t1;
                goto L_1E8DC00;
            }
            UnityEngine.Behaviour.set_enabled(this.FiringArcImage, (t1 & 1));
            if ((t1 & 1) == 0) goto L_1E8DBF4;
            if (this.FiringArcImage == 0) {
                x0 = this.FiringArcImage;
                goto L_1E8DC00;
            }
            t2 = UnityEngine.Component.get_transform(this.FiringArcImage);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1E8DC00;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E8DC00;
            }
            UnityEngine.Transform.get_localRotation(t3);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t4 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t2 == 0) {
                x0 = t4;
                goto L_1E8DC00;
            }
            UnityEngine.Transform.set_localRotation(t2, 0);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E8DC00;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFiringArcSprite(MEM64(this + 0x18));
            if (this.FiringArcImage == 0) {
                x0 = t5;
                goto L_1E8DC00;
            }
            UnityEngine.UI.Image.set_sprite(this.FiringArcImage, t5); // tail call
            return;
            L_1E8DBF4:
            return;
            L_1E8DC00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E8DC04 Offset: 0x1E8DC04
        public void .ctor()
        {
            if ((*(0x3B0A5D0) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
                goto L_1E8DC38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
            *(0x3B0A5D0) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
            L_1E8DC38:
            this.defaultNameTextColor = ?;
            this.NothingInstalledColor = *(0x2B42000);
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
