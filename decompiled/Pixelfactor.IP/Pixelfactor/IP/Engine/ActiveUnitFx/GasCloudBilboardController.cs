// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.ActiveUnitFx
// TypeDefIndex: 2301
// ============================================================================
namespace Pixelfactor.IP.Engine.ActiveUnitFx
{
    public class GasCloudBilboardController : MonoBehaviour
    {
        // ---- Fields ----
        public float Distance; // 0x18
        public float MinDistanceFromCamera; // 0x1C

        // ---- Methods ----

        // RVA: 0x214F97C Offset: 0x214F97C
        private void Awake()
        {
            if ((*(0x3B0BF68) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214F9C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.ActiveUnitFx.GasCloudBilboardController.Instance_CameraMoved()));
            *(0x3B0BF68) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214F9C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_214F9D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_214F9D8:
            if (*(0x3B067FB) != 0) goto L_214F9F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214F9F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
                goto L_214FA14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            L_214FA14:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_214FA60;
            Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.ActiveUnitFx.GasCloudBilboardController.Instance_CameraMoved()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214FA60;
            Pixelfactor.IP.Engine.EngineASX.add_CameraMoved(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_214FA60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214FA64 Offset: 0x214FA64
        private void Instance_CameraMoved(EngineASX sender)
        {
        }

        // RVA: 0x214FE40 Offset: 0x214FE40
        private void OnDestroy()
        {
            if ((*(0x3B0BF69) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214FE8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.ActiveUnitFx.GasCloudBilboardController.Instance_CameraMoved()));
            *(0x3B0BF69) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214FE8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_214FE9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_214FE9C:
            if (*(0x3B067FB) != 0) goto L_214FEBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214FEBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
                goto L_214FED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler));
            L_214FED8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_214FF24;
            Pixelfactor.IP.Engine.EngineASX.CameraMovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.ActiveUnitFx.GasCloudBilboardController.Instance_CameraMoved()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214FF24;
            Pixelfactor.IP.Engine.EngineASX.remove_CameraMoved(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_214FF24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214FF28 Offset: 0x214FF28
        private void FixedUpdate()
        {
            Pixelfactor.IP.Engine.ActiveUnitFx.GasCloudBilboardController.Reposition(this); // tail call
            return;
        }

        // RVA: 0x214FF2C Offset: 0x214FF2C
        private void Update()
        {
            if ((*(0x3B0BF6A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_214FF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF6A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_214FF7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_214FF8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_214FF8C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_214FFAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_214FFAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_214FFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x23 = &slot(typeof(UnityEngine.Object));
            L_214FFC8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_214FFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_214FFE4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_215018C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2150008;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2150008:
            if (MEM8(x22 + 0xB16) != 0) goto L_2150024;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_2150024:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2150038;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2150038:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_215022C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_2150058;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            L_2150058:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_215018C;
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_215022C;
            }
            t4 = UnityEngine.Transform.get_parent(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_215022C;
            }
            UnityEngine.Transform.get_position(t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21500AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_21500AC:
            if (MEM8(x22 + 0xB16) != 0) goto L_21500C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_21500C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21500DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21500DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_215022C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_215022C;
            }
            t5 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t5 == 0) {
                x0 = t5;
                goto L_215022C;
            }
            UnityEngine.Transform.get_position(t5);
            if (*(0x3B0670F) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_2150130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_2150130:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f13);
                f8 = (f8 - f11);
                f9 = (f9 - f12);
                goto L_2150154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f13);
            f8 = (f8 - f11);
            f9 = (f9 - f12);
            L_2150154:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= *(0x2ADDC54)) goto L_21501A8;
            f10 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f8 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f9 = (f9 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            goto L_21501E0;
            L_215018C:
            return;
            L_21501A8:
            if (*(0x3B0666F) != 0) goto L_21501C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_21501C8:
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            L_21501E0:
            t6 = UnityEngine.Component.get_transform(this);
            t7 = UnityEngine.Quaternion.LookRotation(0);
            if (t6 == 0) {
                x0 = t7;
                goto L_215022C;
            }
            UnityEngine.Transform.set_rotation(t6, 0); // tail call
            return;
            L_215022C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214FA68 Offset: 0x214FA68
        private void Reposition()
        {
            if ((*(0x3B0BF6B) & 1) != 0) {
                x19 = this;
                goto L_214FAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF6B) = 1;
            L_214FAB0:
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_214FE3C;
            }
            t2 = UnityEngine.Transform.get_parent(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_214FAE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x22 = &slot(typeof(UnityEngine.Object));
            L_214FAE8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_214FDC0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_214FB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_214FB14:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_214FB34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_214FB34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214FB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214FB48:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_214FB64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_214FB64:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_214FDC0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_214FB88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_214FB88:
            if (MEM8(x23 + 0xB16) != 0) goto L_214FBA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_214FBA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214FBB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214FBB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214FE3C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_214FBD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            L_214FBD8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_214FDC0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_214FBFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_214FBFC:
            if (MEM8(x23 + 0xB16) != 0) goto L_214FC18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_214FC18:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214FC2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214FC2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214FE3C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_214FE3C;
            }
            t6 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t6 == 0) {
                x0 = t6;
                goto L_214FE3C;
            }
            UnityEngine.Transform.get_position(t6);
            t7 = UnityEngine.Component.get_transform(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_214FE3C;
            }
            t8 = UnityEngine.Transform.get_parent(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_214FE3C;
            }
            UnityEngine.Transform.get_position(t8);
            if (*(0x3B0666F) != 0) {
                f11 = (f0 - f0);
                f8 = (f2 - f2);
                f9 = (f1 - f1);
                x20 = 0x3b06000;
                goto L_214FCB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f11 = (f0 - f0);
            f8 = (f2 - f2);
            f9 = (f1 - f1);
            x20 = 0x3b06000;
            L_214FCB0:
            if ((((f8 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8)) * (f8 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8))) + (((f11 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8))) * (f11 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8)))) + ((f9 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4)) * (f9 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4))))) < 0) goto L_214FDC0;
            if (*(0x3B067B8) != 0) {
                f10 = this.Distance;
                x21 = &slot(typeof(UnityEngine.Vector3));
                goto L_214FD1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = this.Distance;
            x21 = &slot(typeof(UnityEngine.Vector3));
            L_214FD1C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x22 = &slot(typeof(System.Math));
                goto L_214FD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x22 = &slot(typeof(System.Math));
            L_214FD34:
            t9 = UnityEngine.Component.get_transform(this);
            if (*(0x3B0670F) != 0) {
                f10 = (f10 < 0 ? f10 : (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) - this.MinDistanceFromCamera));
                f12 = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
                x19 = t9;
                goto L_214FD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = (f10 < 0 ? f10 : (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) - this.MinDistanceFromCamera));
            f12 = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            x19 = t9;
            L_214FD8C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_214FD9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_214FD9C:
            if (f12 <= *(0x2ADDC54)) goto L_214FDDC;
            if (x19 != 0) {
                f0 = (f11 / f12);
                f1 = (f9 / f12);
                f2 = (f8 / f12);
                goto L_214FE0C;
            }
            goto L_214FE3C;
            L_214FDC0:
            return;
            L_214FDDC:
            if (MEM8(x20 + 0x66F) != 0) goto L_214FDF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x20 + 0x66F) = 1;
            L_214FDF8:
            if (x19 == 0) goto L_214FE3C;
            f0 = MEM32(MEM64(MEM64(x21) + 0xB8));
            f1 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8);
            L_214FE0C:
            UnityEngine.Transform.set_localPosition(x19, 0); // tail call
            return;
            L_214FE3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2150230 Offset: 0x2150230
        public void .ctor()
        {
            this.Distance = *(0x2B424A0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
