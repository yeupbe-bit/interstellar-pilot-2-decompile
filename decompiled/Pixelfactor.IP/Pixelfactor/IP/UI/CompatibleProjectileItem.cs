// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 96
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CompatibleProjectileItem : ScrollListItem<ProjectileClass>
    {
        // ---- Fields ----
        public Image IconImage; // 0x38
        public Text NameLabel; // 0x40

        // ---- Methods ----

        // RVA: 0x1E62DC4 Offset: 0x1E62DC4
        public override void Refresh()
        {
            if ((*(0x3B0A3E9) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ProjectileClass>.Refresh()));
                goto L_1E62E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ProjectileClass>.Refresh()));
            *(0x3B0A3E9) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ProjectileClass>.Refresh()));
            L_1E62E14:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1E62F24;
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_1E62F24;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, MEM64(MEM64(this + 0x18) + 0x28), MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_1E62F24;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x38);
                goto L_1E62E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x38);
            L_1E62E68:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E62F14;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.IconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E62E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.IconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E62E98:
            if (*(0x3B067FB) != 0) goto L_1E62EB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E62EB8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E62ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E62ECC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E62F24;
            if (MEM64(this + 0x18) == 0) goto L_1E62F24;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E62F24;
            }
            t3 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x38));
            if (x20 == 0) {
                x0 = t3;
                goto L_1E62F24;
            }
            UnityEngine.UI.Image.set_sprite(x20, t3); // tail call
            return;
            L_1E62F14:
            return;
            L_1E62F24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E62F28 Offset: 0x1E62F28
        protected override void OnButtonClick()
        {
            if ((*(0x3B0A3EA) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ProjectileClass>.OnButtonClick()));
                goto L_1E62F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ProjectileClass>.OnButtonClick()));
            *(0x3B0A3EA) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ProjectileClass>.OnButtonClick()));
            L_1E62F68:
            Pixelfactor.IP.UI.ScrollListItem<object>.OnButtonClick(this);
            if (MEM64(this + 0x18) == 0) goto L_1E63010;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x38);
                goto L_1E62F98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x38);
            L_1E62F98:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E63004;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_1E62FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E62FCC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E63010;
            if (MEM64(this + 0x18) == 0) goto L_1E63010;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCargoInfoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(MEM64(this + 0x18) + 0x38)); // tail call
            return;
            L_1E63004:
            return;
            L_1E63010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E63014 Offset: 0x1E63014
        public void .ctor()
        {
            if ((*(0x3B0A3EB) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ProjectileClass>..ctor()));
                goto L_1E63048;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ProjectileClass>..ctor()));
            *(0x3B0A3EB) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ProjectileClass>..ctor()));
            L_1E63048:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
