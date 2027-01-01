// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 936
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class UnitNameAndIcon : MonoBehaviour
    {
        // ---- Fields ----
        public Image UnitIconImage; // 0x18
        public Image CargoIconImage; // 0x20
        public Unit Unit; // 0x28
        public TextMeshProUGUI Label; // 0x30
        public bool ShortName; // 0x38

        // ---- Methods ----

        // RVA: 0x1EBCB28 Offset: 0x1EBCB28
        private void Awake()
        {
            if ((*(0x3B0A7F4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EBCB5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7F4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EBCB5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CargoIconImage;
                goto L_1EBCB70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CargoIconImage;
            L_1EBCB70:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EBCBA0;
            if (this.CargoIconImage == 0) {
                x0 = this.CargoIconImage;
                goto L_1EBCBAC;
            }
            UnityEngine.Behaviour.set_enabled(this.CargoIconImage, 0); // tail call
            return;
            L_1EBCBA0:
            return;
            L_1EBCBAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBCBB0 Offset: 0x1EBCBB0
        private void Start()
        {
        }

        // RVA: 0x1EBCEE8 Offset: 0x1EBCEE8
        private void Update()
        {
            if ((*(0x3B0A7F5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EBCF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7F5) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EBCF1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1EBCF30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_1EBCF30:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EBCF54;
            Pixelfactor.IP.UI.Controls.UnitNameAndIcon.RefreshLabelColor(this); // tail call
            return;
            L_1EBCF54:
            return;
        }

        // RVA: 0x1EBCF60 Offset: 0x1EBCF60
        private void RefreshLabelColor()
        {
            if ((*(0x3B0A7F6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EBCFA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7F6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EBCFA4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Label;
                goto L_1EBCFB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Label;
            L_1EBCFB8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EBD060;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.Label;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBCFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.Label;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBCFE8:
            if (*(0x3B067FB) != 0) goto L_1EBD008;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBD008:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EBD01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EBD01C:
            if (this.Unit == 0) goto L_1EBD070;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBD070;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(this.Unit + 0xA8));
            if (x20 == 0) {
                x0 = t2;
                goto L_1EBD070;
            }
            goto MEM64(MEM64(x20) + 0x2A8); // indirect jump / switch
            L_1EBD060:
            return;
            L_1EBD070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBCBB4 Offset: 0x1EBCBB4
        public void Refresh()
        {
            if ((*(0x3B0A7F7) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1EBCC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A7F7) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1EBCC08:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.CargoIconImage;
                goto L_1EBCC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.CargoIconImage;
            L_1EBCC1C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EBCD50;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.CargoIconImage;
                x21 = this.Unit;
                goto L_1EBCC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.CargoIconImage;
            x21 = this.Unit;
            L_1EBCC44:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1EBCCEC;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_1EBCEE4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this.Unit + 0x80);
                goto L_1EBCC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this.Unit + 0x80);
            L_1EBCC74:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1EBCCEC;
            if (this.Unit == 0) {
                x0 = t3;
                goto L_1EBCEE4;
            }
            if (MEM64(this.Unit + 0x80) == 0) {
                x0 = t3;
                goto L_1EBCEE4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this.Unit + 0x80) + 0x18);
                goto L_1EBCCAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(this.Unit + 0x80) + 0x18);
            L_1EBCCAC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1EBCCEC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.UnitIconImage;
                goto L_1EBCCD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.UnitIconImage;
            L_1EBCCD4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 != 0) {
                x0 = t5;
                goto L_1EBCCF4;
            }
            x0 = t5;
            goto L_1EBCEE4;
            L_1EBCCEC:
            if (x20 == 0) {
                x0 = 0;
                goto L_1EBCEE4;
            }
            x0 = 0;
            L_1EBCCF4:
            UnityEngine.Behaviour.set_enabled(x20, (x0 & 1));
            if (this.CargoIconImage == 0) {
                x0 = this.CargoIconImage;
                goto L_1EBCEE4;
            }
            t6 = UnityEngine.Behaviour.get_enabled(this.CargoIconImage);
            if ((t6 & 1) == 0) goto L_1EBCD50;
            if (this.Unit == 0) {
                x0 = t6;
                goto L_1EBCEE4;
            }
            if (MEM64(this.Unit + 0x80) == 0) {
                x0 = t6;
                goto L_1EBCEE4;
            }
            if (MEM64(MEM64(this.Unit + 0x80) + 0x18) == 0) {
                x0 = MEM64(MEM64(this.Unit + 0x80) + 0x18);
                goto L_1EBCEE4;
            }
            t7 = Pixelfactor.IP.Engine.CargoClass.GetCargoSpriteOrDefault(MEM64(MEM64(this.Unit + 0x80) + 0x18));
            if (this.CargoIconImage == 0) {
                x0 = t7;
                goto L_1EBCEE4;
            }
            UnityEngine.UI.Image.set_sprite(this.CargoIconImage, t7);
            L_1EBCD50:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1EBCD64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Unit;
            L_1EBCD64:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1EBCED0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Label;
                goto L_1EBCD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Label;
            L_1EBCD8C:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1EBCE60;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.Label;
                x21 = this.Unit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBCDBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.Label;
            x21 = this.Unit;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBCDBC:
            if (*(0x3B067FB) != 0) goto L_1EBCDDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBCDDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EBCDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EBCDF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBCEE4;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = t10;
                x24 = this.ShortName;
                goto L_1EBCE28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = t10;
            x24 = this.ShortName;
            L_1EBCE28:
            t11 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForFaction(x21, x22, (x24 != 0 ? 1 : 0), 0);
            if (x20 == 0) {
                x0 = t11;
                goto L_1EBCEE4;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t11, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            L_1EBCE60:
            Pixelfactor.IP.UI.Controls.UnitNameAndIcon.RefreshLabelColor(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.UnitIconImage;
                goto L_1EBCE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.UnitIconImage;
            L_1EBCE7C:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) goto L_1EBCED0;
            if (this.Unit == 0) {
                x0 = t13;
                goto L_1EBCEE4;
            }
            if (MEM64(this.Unit + 0xE0) == 0) {
                x0 = MEM64(this.Unit + 0xE0);
                goto L_1EBCEE4;
            }
            t14 = Pixelfactor.IP.Engine.UnitClass.GetIconSprite(MEM64(this.Unit + 0xE0));
            if (this.UnitIconImage == 0) {
                x0 = t14;
                goto L_1EBCEE4;
            }
            UnityEngine.UI.Image.set_sprite(this.UnitIconImage, t14); // tail call
            return;
            L_1EBCED0:
            return;
            L_1EBCEE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBD074 Offset: 0x1EBD074
        public void SetUnit(Unit unit)
        {
            this.Unit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x28), unit);
            Pixelfactor.IP.UI.Controls.UnitNameAndIcon.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1EBD090 Offset: 0x1EBD090
        public void .ctor()
        {
            this.ShortName = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
