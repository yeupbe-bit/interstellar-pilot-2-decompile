// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ComponentTrade
// TypeDefIndex: 799
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ComponentTrade
{
    public class ComponentTradeBayItem : ScrollListItem<ComponentBay>
    {
        // ---- Fields ----
        public Image FiringArcImage; // 0x38
        public Image IconImage; // 0x40
        public Color NothingInstalledColor; // 0x48
        public TextMeshProUGUI NameText; // 0x58
        public TextMeshProUGUI InstalledText; // 0x60
        private Color defaultNameTextColor; // 0x68
        private StringBuilder installedTextStringBuilder; // 0x78

        // ---- Methods ----

        // RVA: 0x1E956E0 Offset: 0x1E956E0
        protected override void awake()
        {
            if ((*(0x3B0A61E) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.awake()));
                goto L_1E95714;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.awake()));
            *(0x3B0A61E) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.awake()));
            L_1E95714:
            Pixelfactor.IP.UI.ScrollListItem<object>.awake(this);
            if (this.NameText == 0) {
                x0 = this.NameText;
                goto L_1E9574C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.NameText) + 0x298))(this.NameText, MEM64(MEM64(this.NameText) + 0x2A0), x2, x3, x4, x5, x6, x7);
            this.defaultNameTextColor = f0;
            MEM64(this + 0x70) = f1;
            MEM64(this + 0x70) = f2;
            this.installedTextStringBuilder = f3;
            return;
            L_1E9574C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E95750 Offset: 0x1E95750
        public override void Refresh()
        {
            if ((*(0x3B0A61F) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
                goto L_1E95790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
            *(0x3B0A61F) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
            L_1E95790:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E95878;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFriendlyNameAndIfModded(MEM64(this + 0x18));
            if (this.NameText == 0) {
                x0 = t1;
                goto L_1E95878;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.NameText) + 0x558))(this.NameText, t1, MEM64(MEM64(this.NameText) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.RefreshInstalledText(this);
            if (MEM64(this + 0x18) == 0) goto L_1E95878;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.NameText;
                x21 = MEM64(MEM64(this + 0x18) + 0x38);
                goto L_1E957FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.NameText;
            x21 = MEM64(MEM64(this + 0x18) + 0x38);
            L_1E957FC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E95828;
            }
            if (x20 != 0) {
                x10 = (this + 0x70);
                x11 = (this + 0x74);
                x8 = (this + 0x68);
                x9 = (this + 0x6c);
                goto L_1E9583C;
            }
            x0 = t3;
            goto L_1E95878;
            L_1E95828:
            if (x20 == 0) goto L_1E95878;
            x10 = (this + 0x50);
            x11 = (this + 0x54);
            x8 = (this + 0x48);
            x9 = (this + 0x4c);
            L_1E9583C:
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.RefreshIconSprite(this);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.RefreshFiringArcSprite(this); // tail call
            return;
            L_1E95878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E958B0 Offset: 0x1E958B0
        private void RefreshIconSprite()
        {
            if ((*(0x3B0A620) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E958E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A620) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E958E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.IconImage;
                goto L_1E958FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.IconImage;
            L_1E958FC:
            if (*(0x3B067FB) != 0) goto L_1E9591C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9591C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E95930;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E95930:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E95970;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E95970;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetBayComponentOrAmmoSprite(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this + 0x18));
            if (x20 == 0) {
                x0 = t1;
                goto L_1E95970;
            }
            UnityEngine.UI.Image.set_sprite(x20, t1); // tail call
            return;
            L_1E95970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E95A78 Offset: 0x1E95A78
        public override void Tick()
        {
            if ((*(0x3B0A621) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Tick()));
                goto L_1E95AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Tick()));
            *(0x3B0A621) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Tick()));
            L_1E95AAC:
            Pixelfactor.IP.UI.ScrollListItem<object>.Tick(this);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.RefreshIconSprite(this);
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.RefreshInstalledText(this); // tail call
            return;
        }

        // RVA: 0x1E9587C Offset: 0x1E9587C
        private void RefreshInstalledText()
        {
            Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.RefreshInstalledText(MEM64(this + 0x18), this.installedTextStringBuilder, 0);
            if (this.InstalledText == 0) {
                x0 = this.InstalledText;
                goto L_1E958AC;
            }
            TMPro.TMP_Text.SetText(this.InstalledText, this.installedTextStringBuilder); // tail call
            return;
            L_1E958AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E95AD0 Offset: 0x1E95AD0
        public static void RefreshInstalledText(ComponentBay componentbay, StringBuilder installedTextStringBuilder, bool showCurrentAmmo)
        {
            if ((*(0x3B0A622) & 1) != 0) {
                x0 = componentbay;
                x1 = installedTextStringBuilder;
                x19 = installedTextStringBuilder;
                x2 = showCurrentAmmo;
                x20 = componentbay;
                x21 = showCurrentAmmo;
                goto L_1E95B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("%" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ComponentUpgrade" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" - " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Uninstalling " /* string literal */);
            *(0x3B0A622) = 1;
            L_1E95B44:
            if (installedTextStringBuilder == 0) goto L_1E95CF8;
            System.Text.StringBuilder.set_Length(installedTextStringBuilder, 0);
            t1 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.GetCurrentInstalledComponentText(componentbay, (showCurrentAmmo & 1));
            t2 = System.Text.StringBuilder.Append(installedTextStringBuilder, t1);
            if (componentbay == 0) {
                x0 = t2;
                goto L_1E95CF8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(componentbay + 0x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E95B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(componentbay + 0x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E95B94:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1E95C70;
            t4 = System.Text.StringBuilder.get_Length(installedTextStringBuilder);
            if (t4 < 1) {
                x21 = &slot(" " /* string literal */);
                x23 = &slot("ComponentUpgrade" /* string literal */);
                goto L_1E95BDC;
            }
            System.Text.StringBuilder.Append(installedTextStringBuilder, " " /* string literal */);
            x21 = &slot(" " /* string literal */);
            x23 = &slot("ComponentUpgrade" /* string literal */);
            L_1E95BDC:
            t5 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite(MEM64(x23));
            System.Text.StringBuilder.Append(installedTextStringBuilder, t5);
            t6 = System.Text.StringBuilder.Append(installedTextStringBuilder, MEM64(x21));
            if (MEM64(componentbay + 0x20) == 0) {
                x0 = t6;
                goto L_1E95CF8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(componentbay + 0x20) + 0x18);
                goto L_1E95C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(componentbay + 0x20) + 0x18);
            L_1E95C24:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1E95C80;
            if (MEM64(componentbay + 0x20) == 0) {
                x0 = t7;
                goto L_1E95CF8;
            }
            if (MEM64(MEM64(componentbay + 0x20) + 0x18) == 0) {
                x0 = MEM64(MEM64(componentbay + 0x20) + 0x18);
                goto L_1E95CF8;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(componentbay + 0x20) + 0x18)) + 0x178))(MEM64(MEM64(componentbay + 0x20) + 0x18), MEM64(MEM64(MEM64(MEM64(componentbay + 0x20) + 0x18)) + 0x180), x2, x3, x4, x5, x6, x7);
            System.Text.StringBuilder.Append(installedTextStringBuilder, t8);
            x8 = &slot(" - " /* string literal */);
            goto L_1E95C88;
            L_1E95C70:
            return;
            L_1E95C80:
            x8 = &slot("Uninstalling " /* string literal */);
            L_1E95C88:
            t9 = System.Text.StringBuilder.Append(installedTextStringBuilder, MEM64(x8));
            if (MEM64(componentbay + 0x20) == 0) {
                x0 = t9;
                goto L_1E95CF8;
            }
            System.Text.StringBuilder.Append(installedTextStringBuilder, ((MEM32(MEM64(componentbay + 0x20) + 0x20) * 0x42c80000) == 0x7f800000 ? -0x80000000 : ((int)((MEM32(MEM64(componentbay + 0x20) + 0x20) * 0x42c80000)))));
            return System.Text.StringBuilder.Append(installedTextStringBuilder, "%" /* string literal */); // tail call
            L_1E95CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E95DE4 Offset: 0x1E95DE4
        public static string GetInstalledComponentText(ComponentBay componentBay)
        {
            if (componentBay == 0) {
                x0 = componentBay;
                goto L_1E95E14;
            }
            if (MEM64(componentBay + 0x38) == 0) {
                x0 = MEM64(componentBay + 0x38);
                goto L_1E95E14;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(componentBay + 0x38)) + 0x178))(MEM64(componentBay + 0x38), MEM64(MEM64(MEM64(componentBay + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E95E14;
            }
            goto MEM64(MEM64(t1) + 0x178); // indirect jump / switch
            L_1E95E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E95E18 Offset: 0x1E95E18
        public static string GetInstalledComponentTextWithAmmo(ComponentBay componentBay)
        {
            if ((*(0x3B0A623) & 1) != 0) {
                x20 = componentBay;
                goto L_1E95E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1})" /* string literal */);
            *(0x3B0A623) = 1;
            L_1E95E5C:
            t1 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.GetInstalledComponentText(componentBay);
            if (componentBay == 0) {
                x0 = t1;
                goto L_1E95F3C;
            }
            if (MEM64(componentBay + 0x38) == 0) {
                x19 = t1;
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_1E95E9C;
            }
            if (MEM8(MEM64(MEM64(componentBay + 0x38)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x10 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                x11 = MEM64(MEM64(componentBay + 0x38));
                x12 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x19 = t1;
                x8 = &slot(typeof(UnityEngine.Object));
                x9 = MEM64(componentBay + 0x38);
                goto L_1E95EA4;
            }
            x19 = t1;
            x8 = &slot(typeof(UnityEngine.Object));
            L_1E95E9C:
            x20 = 0;
            goto L_1E95EB8;
            L_1E95EA4:
            x20 = (MEM64((MEM64(x11 + 0xC8) + x12) - 0x8) == x10 ? x9 : 0);
            L_1E95EB8:
            if (MEM32(MEM64(x8) + 0xE0) != 0) goto L_1E95EC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            L_1E95EC8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E95F2C;
            if (x20 == 0) {
                x0 = t2;
                goto L_1E95F3C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x288))(x20, MEM64(MEM64(x20) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1E95F2C;
            t4 = Pixelfactor.IP.UI.UnitComponentsScreen.GetTurretAmmoLabel(x20);
            return System.String.Format("{0} ({1})" /* string literal */, x19, t4); // tail call
            L_1E95F2C:
            return x19;
            L_1E95F3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E95CFC Offset: 0x1E95CFC
        public static string GetCurrentInstalledComponentText(ComponentBay componentBay, bool showCurrentAmmo = False)
        {
            if ((*(0x3B0A624) & 1) != 0) {
                x0 = componentBay;
                x1 = showCurrentAmmo;
                x19 = componentBay;
                x20 = showCurrentAmmo;
                goto L_1E95D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0A624) = 1;
            L_1E95D3C:
            if (componentBay == 0) goto L_1E95DE0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(componentBay + 0x38);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E95D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(componentBay + 0x38);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E95D5C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E95D88;
            if ((showCurrentAmmo & 1) == 0) goto L_1E95DD0;
            return Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.GetInstalledComponentTextWithAmmo(componentBay); // tail call
            L_1E95D88:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(componentBay + 0x20);
                x20 = &slot("[None]" /* string literal */);
                goto L_1E95DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(componentBay + 0x20);
            x20 = &slot("[None]" /* string literal */);
            L_1E95DA4:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            return ((t2 & 1) != 0 ? MEM64(x20) : 0);
            L_1E95DD0:
            return Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeBayItem.GetInstalledComponentText(((t2 & 1) != 0 ? MEM64(x20) : 0)); // tail call
            L_1E95DE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E95974 Offset: 0x1E95974
        private void RefreshFiringArcSprite()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E95A74;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.ShouldShowFiringArcSprite(MEM64(this + 0x18), 1);
            if (this.FiringArcImage == 0) {
                x0 = t1;
                goto L_1E95A74;
            }
            UnityEngine.Behaviour.set_enabled(this.FiringArcImage, (t1 & 1));
            if ((t1 & 1) == 0) goto L_1E95A68;
            if (this.FiringArcImage == 0) {
                x0 = this.FiringArcImage;
                goto L_1E95A74;
            }
            t2 = UnityEngine.Component.get_transform(this.FiringArcImage);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_1E95A74;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E95A74;
            }
            UnityEngine.Transform.get_localRotation(t3);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t4 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t2 == 0) {
                x0 = t4;
                goto L_1E95A74;
            }
            UnityEngine.Transform.set_localRotation(t2, 0);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E95A74;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFiringArcSprite(MEM64(this + 0x18));
            if (this.FiringArcImage == 0) {
                x0 = t5;
                goto L_1E95A74;
            }
            UnityEngine.UI.Image.set_sprite(this.FiringArcImage, t5); // tail call
            return;
            L_1E95A68:
            return;
            L_1E95A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E95F40 Offset: 0x1E95F40
        public void .ctor()
        {
            if ((*(0x3B0A625) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1E95F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0A625) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1E95F80:
            this.defaultNameTextColor = ?;
            this.NothingInstalledColor = *(0x2B42000);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E95FD8;
            System.Text.StringBuilder.ctor(x0);
            this.installedTextStringBuilder = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
            L_1E95FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
