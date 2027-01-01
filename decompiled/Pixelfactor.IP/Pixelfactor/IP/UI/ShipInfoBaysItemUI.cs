// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 252
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ShipInfoBaysItemUI : ScrollListItem<ComponentBay>
    {
        // ---- Fields ----
        public Image FiringArcImage; // 0x38
        public Image IconImage; // 0x40
        public Text BayNameLabel; // 0x48
        public Text InstalledLabel; // 0x50

        // ---- Methods ----

        // RVA: 0x20AA62C Offset: 0x20AA62C
        public override void Refresh()
        {
            if ((*(0x3B0B957) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
                goto L_20AA684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0B957) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.Refresh()));
            L_20AA684:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20AA6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_20AA6A4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20AA744;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20AA794;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFriendlyName(MEM64(this + 0x18));
            if (this.BayNameLabel == 0) {
                x0 = t2;
                goto L_20AA794;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.BayNameLabel) + 0x5E8))(this.BayNameLabel, t2, MEM64(MEM64(this.BayNameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_20AA794;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.InstalledLabel;
                x21 = MEM64(MEM64(this + 0x18) + 0x30);
                goto L_20AA708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.InstalledLabel;
            x21 = MEM64(MEM64(this + 0x18) + 0x30);
            L_20AA708:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20AA754;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_20AA794;
            }
            if (MEM64(MEM64(this + 0x18) + 0x30) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x30);
                goto L_20AA794;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(this + 0x18) + 0x30)) + 0x178))(MEM64(MEM64(this + 0x18) + 0x30), MEM64(MEM64(MEM64(MEM64(this + 0x18) + 0x30)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) {
                x1 = t5;
                goto L_20AA764;
            }
            x0 = t5;
            x1 = t5;
            goto L_20AA794;
            L_20AA744:
            return;
            L_20AA754:
            if (x20 == 0) {
                x1 = "[None]" /* string literal */;
                goto L_20AA794;
            }
            x1 = "[None]" /* string literal */;
            L_20AA764:
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, x1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ShipInfoBaysItemUI.RefreshIconImageSprite(this);
            Pixelfactor.IP.UI.ShipInfoBaysItemUI.RefreshFiringArcSprite(this); // tail call
            return;
            L_20AA794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AA7C0 Offset: 0x20AA7C0
        private void RefreshFiringArcSprite()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20AA8C0;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.ShouldShowFiringArcSprite(MEM64(this + 0x18), 1);
            if (this.FiringArcImage == 0) {
                x0 = t1;
                goto L_20AA8C0;
            }
            UnityEngine.Behaviour.set_enabled(this.FiringArcImage, (t1 & 1));
            if ((t1 & 1) == 0) goto L_20AA8B4;
            if (this.FiringArcImage == 0) {
                x0 = this.FiringArcImage;
                goto L_20AA8C0;
            }
            t2 = UnityEngine.Component.get_transform(this.FiringArcImage);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_20AA8C0;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_20AA8C0;
            }
            UnityEngine.Transform.get_localRotation(t3);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t4 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t2 == 0) {
                x0 = t4;
                goto L_20AA8C0;
            }
            UnityEngine.Transform.set_localRotation(t2, 0);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_20AA8C0;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFiringArcSprite(MEM64(this + 0x18));
            if (this.FiringArcImage == 0) {
                x0 = t5;
                goto L_20AA8C0;
            }
            UnityEngine.UI.Image.set_sprite(this.FiringArcImage, t5); // tail call
            return;
            L_20AA8B4:
            return;
            L_20AA8C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AA798 Offset: 0x20AA798
        private void RefreshIconImageSprite()
        {
            t1 = Pixelfactor.IP.UI.ShipInfoBaysItemUI.GetIconImageSprite(this);
            if (this.IconImage == 0) {
                x0 = t1;
                goto L_20AA7BC;
            }
            UnityEngine.UI.Image.set_sprite(this.IconImage, t1); // tail call
            return;
            L_20AA7BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AA8C4 Offset: 0x20AA8C4
        private Sprite GetIconImageSprite()
        {
            if ((*(0x3B0B958) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20AA900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B958) = 1;
            L_20AA900:
            if (MEM64(this + 0x18) == 0) goto L_20AAA60;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x30);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20AA924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x30);
            x23 = &slot(typeof(UnityEngine.Object));
            L_20AA924:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_20AA9EC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_20AA954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            L_20AA954:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20AA970;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20AA970:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20AA984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20AA984:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20AAA60;
            if (MEM64(this + 0x18) == 0) goto L_20AAA60;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_20AAA60;
            }
            t2 = Pixelfactor.IP.Engine.EngineResources.GetComponentClassSprite(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x30));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                goto L_20AA9C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            L_20AA9C4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20AA9EC;
            return x20;
            L_20AA9EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20AA9FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20AA9FC:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20AAA18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20AAA18:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20AAA2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20AAA2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20AAA60;
            if (MEM64(this + 0x18) == 0) goto L_20AAA60;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_20AAA60;
            }
            return Pixelfactor.IP.Engine.EngineResources.GetComponentBayTypeSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x18)); // tail call
            L_20AAA60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AAA64 Offset: 0x20AAA64
        protected override void OnButtonClick()
        {
            if ((*(0x3B0B959) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.OnButtonClick()));
                goto L_20AAAA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.OnButtonClick()));
            *(0x3B0B959) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>.OnButtonClick()));
            L_20AAAA4:
            Pixelfactor.IP.UI.ScrollListItem<object>.OnButtonClick(this);
            if (MEM64(this + 0x18) == 0) goto L_20AAB04;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x30);
                goto L_20AAAD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x30);
            L_20AAAD4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20AAAF8;
            Pixelfactor.IP.UI.ShipInfoBaysItemUI.ShowInfo(this); // tail call
            return;
            L_20AAAF8:
            return;
            L_20AAB04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AAB08 Offset: 0x20AAB08
        private void ShowInfo()
        {
            if ((*(0x3B0B95A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20AAB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B95A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20AAB3C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_20AAB50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_20AAB50:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20AABEC;
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_20AABF8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x30);
                goto L_20AAB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this + 0x18) + 0x30);
            L_20AAB80:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20AABEC;
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                goto L_20AABB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_20AABB4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20AABF8;
            if (MEM64(this + 0x18) == 0) goto L_20AABF8;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowComponentInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(MEM64(this + 0x18) + 0x30)); // tail call
            return;
            L_20AABEC:
            return;
            L_20AABF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AABFC Offset: 0x20AABFC
        public void .ctor()
        {
            if ((*(0x3B0B95B) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
                goto L_20AAC30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
            *(0x3B0B95B) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ComponentBay>..ctor()));
            L_20AAC30:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
