// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 182
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MissileLockItem : ScrollListItem<Missile>
    {
        // ---- Fields ----
        public Image MissileSprite; // 0x38

        // ---- Methods ----

        // RVA: 0x1F8F190 Offset: 0x1F8F190
        public override void Refresh()
        {
            if ((*(0x3B0B02E) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Missile>.Refresh()));
                goto L_1F8F1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Missile>.Refresh()));
            *(0x3B0B02E) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Missile>.Refresh()));
            L_1F8F1E0:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F8F2EC;
            }
            t1 = Pixelfactor.IP.Engine.Missile.get_ProjectileClass(MEM64(this + 0x18));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8F2EC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x38);
                goto L_1F8F220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x38);
            L_1F8F220:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8F2DC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.MissileSprite;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8F250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.MissileSprite;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8F250:
            if (*(0x3B067FB) != 0) goto L_1F8F270;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8F270:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F8F284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F8F284:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8F2EC;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F8F2EC;
            }
            t3 = Pixelfactor.IP.Engine.Missile.get_ProjectileClass(MEM64(this + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8F2EC;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = t3;
                goto L_1F8F2EC;
            }
            t4 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(t3 + 0x38));
            if (x20 == 0) {
                x0 = t4;
                goto L_1F8F2EC;
            }
            UnityEngine.UI.Image.set_sprite(x20, t4); // tail call
            return;
            L_1F8F2DC:
            return;
            L_1F8F2EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8F2F0 Offset: 0x1F8F2F0
        protected override void OnToggleValueOn()
        {
            if ((*(0x3B0B02F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Missile>.OnToggleValueOn()));
                goto L_1F8F348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Missile>.OnToggleValueOn()));
            *(0x3B0B02F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Missile>.OnToggleValueOn()));
            L_1F8F348:
            Pixelfactor.IP.UI.ScrollListItem<object>.OnToggleValueOn(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1F8F368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_1F8F368:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F8F3A0;
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_1F8F438;
            }
            if (MEM64(MEM64(this + 0x18) + 0x40) == 0) {
                x0 = t1;
                goto L_1F8F438;
            }
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x40) + 0x70) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x18) + 0x40) + 0x70);
                goto L_1F8F438;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(MEM64(MEM64(MEM64(this + 0x18) + 0x40) + 0x70));
            if ((t2 & 1) == 0) goto L_1F8F3B0;
            L_1F8F3A0:
            return;
            L_1F8F3B0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8F3C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8F3C8:
            if (*(0x3B067FB) != 0) goto L_1F8F3E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8F3E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8F3FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8F3FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8F438;
            if (MEM64(this + 0x18) == 0) goto L_1F8F438;
            if (MEM64(MEM64(this + 0x18) + 0x40) == 0) goto L_1F8F438;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_1F8F438;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480), MEM64(MEM64(MEM64(this + 0x18) + 0x40) + 0x70)); // tail call
            return;
            L_1F8F438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8F43C Offset: 0x1F8F43C
        public void .ctor()
        {
            if ((*(0x3B0B030) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Missile>..ctor()));
                goto L_1F8F470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Missile>..ctor()));
            *(0x3B0B030) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Missile>..ctor()));
            L_1F8F470:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
