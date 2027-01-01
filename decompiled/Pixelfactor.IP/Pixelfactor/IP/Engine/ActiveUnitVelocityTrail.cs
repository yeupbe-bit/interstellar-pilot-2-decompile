// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1157
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveUnitVelocityTrail : UnitFX
    {
        // ---- Fields ----
        private TrailRenderer activeTrailRenderer; // 0x30
        public float MaxAlpha; // 0x38
        public float MaxSpeedAlpha; // 0x3C
        public float MinAlpha; // 0x40
        public GameObject TrailRendererPrefab; // 0x48
        private MaterialPropertyBlock materialPropertyBlock; // 0x50

        // ---- Methods ----

        // RVA: 0x1F34DA8 Offset: 0x1F34DA8
        protected override void OnFxActive()
        {
            if ((*(0x3B0AC84) & 1) != 0) {
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F34E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<TrailRenderer>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.MaterialPropertyBlock));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC84) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F34E04:
            Pixelfactor.IP.Engine.UnitFX.OnFxActive(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x30);
                x21 = this.activeTrailRenderer;
                goto L_1F34E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x30);
            x21 = this.activeTrailRenderer;
            L_1F34E28:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F34F2C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.MaterialPropertyBlock));
            if (x0 == 0) goto L_1F34F4C;
            UnityEngine.MaterialPropertyBlock.ctor(x0);
            this.materialPropertyBlock = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            t2 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.TrailRendererPrefab;
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1F34E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            x21 = this.TrailRendererPrefab;
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1F34E9C:
            t3 = UnityEngine.Object.Instantiate<object>(x21, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F34F4C;
            }
            t4 = UnityEngine.GameObject.get_transform(t3);
            if (*(0x3B0666F) != 0) {
                x0 = t4;
                x20 = t3;
                x21 = t4;
                goto L_1F34EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t3;
            x21 = t4;
            L_1F34EE0:
            if (x21 == 0) goto L_1F34F4C;
            UnityEngine.Transform.set_localPosition(x21, 0);
            t5 = UnityEngine.GameObject.GetComponent<object>(x20);
            MEM64(x19) = t5;
            IL2CPP_WRITE_BARRIER(x19, t5);
            L_1F34F2C:
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1F34F4C;
            }
            UnityEngine.Renderer.set_enabled(MEM64(x19), 1); // tail call
            return;
            L_1F34F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F34F50 Offset: 0x1F34F50
        protected override void OnFxInactive()
        {
            Pixelfactor.IP.Engine.UnitFX.OnFxInactive(this);
            if (this.activeTrailRenderer == 0) {
                x0 = this.activeTrailRenderer;
                goto L_1F34F78;
            }
            UnityEngine.Renderer.set_enabled(this.activeTrailRenderer, 0); // tail call
            return;
            L_1F34F78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F34F7C Offset: 0x1F34F7C
        protected override float get_DrawDistanceMultiplier()
        {
            return this;
        }

        // RVA: 0x1F34F88 Offset: 0x1F34F88
        protected override void update()
        {
            if ((*(0x3B0AC85) & 1) != 0) {
                x19 = this;
                goto L_1F34FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("_TintColor" /* string literal */);
            *(0x3B0AC85) = 1;
            L_1F34FDC:
            Pixelfactor.IP.Engine.UnitFX.update(this);
            if (MEM8(this + 0x28) == 0) goto L_1F352B4;
            if (this.activeTrailRenderer == 0) {
                x0 = this.activeTrailRenderer;
                goto L_1F352D0;
            }
            t1 = UnityEngine.Component.get_transform(this.activeTrailRenderer);
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F352D0;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            if (t1 == 0) {
                x0 = t3;
                goto L_1F352D0;
            }
            UnityEngine.Transform.set_position(t1, 0);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F352D0;
            }
            t4 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(MEM64(this + 0x18));
            if (*(0x3B0666F) != 0) {
                x20 = t4;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F35068;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t4;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F35068:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                goto L_1F35090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1F35090:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F350CC;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1F352D0;
            }
            t6 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(MEM64(this + 0x18));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F352D0;
            }
            UnityEngine.Rigidbody.get_velocity(t6);
            f10 = f1;
            f8 = f0;
            f9 = f2;
            L_1F350CC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F350E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F350E4:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1F35104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1F35104:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F35118;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F35118:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F352D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F352D0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F352D0;
            if (MEM8(x21 + 0xB16) != 0) {
                f11 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x4C);
                goto L_1F35154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            f11 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x4C);
            x0 = MEM64(x20);
            L_1F35154:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F35164;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F35164:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F352D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F352D0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F352D0;
            if (*(0x3B067B8) != 0) {
                f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x50);
                goto L_1F351A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x50);
            L_1F351A4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F351BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F351BC:
            if (MEM8(x21 + 0xB16) != 0) goto L_1F351D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_1F351D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F351EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F351EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F352D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F352D0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F352D0;
            if (this.activeTrailRenderer == 0) {
                x0 = this.activeTrailRenderer;
                goto L_1F352D0;
            }
            UnityEngine.Renderer.GetPropertyBlock(this.activeTrailRenderer, this.materialPropertyBlock);
            if (this.materialPropertyBlock == 0) {
                x0 = this.materialPropertyBlock;
                goto L_1F352D0;
            }
            UnityEngine.MaterialPropertyBlock.SetColor(this.materialPropertyBlock, "_TintColor" /* string literal */, 0);
            if (this.activeTrailRenderer == 0) {
                x0 = this.activeTrailRenderer;
                goto L_1F352D0;
            }
            UnityEngine.Renderer.SetPropertyBlock(this.activeTrailRenderer, this.materialPropertyBlock); // tail call
            return;
            L_1F352B4:
            return;
            L_1F352D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F352D4 Offset: 0x1F352D4
        public void .ctor()
        {
            this.MaxAlpha = *(0x2B428F0);
            Pixelfactor.IP.Engine.UnitFX.ctor(this); // tail call
            return;
        }
    }
}
