// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuildModePlacement
// TypeDefIndex: 853
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuildModePlacement
{
    public class PlacementUnitTransformer : MonoBehaviour
    {
        // ---- Fields ----
        public float RotateRate; // 0x18
        public float TranslationRate; // 0x1C
        public Transform Target; // 0x20
        public RepeatableButton RotateLeftButton; // 0x28
        public RepeatableButton RotateRightButton; // 0x30
        public RepeatableButton TranslateUpButton; // 0x38
        public RepeatableButton TranslateDownButton; // 0x40
        public RepeatableButton TranslateLeftButton; // 0x48
        public RepeatableButton TranslateRightButton; // 0x50

        // ---- Methods ----

        // RVA: 0x1EA4D38 Offset: 0x1EA4D38
        private void Update()
        {
            if ((*(0x3B0A6ED) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EA4D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6ED) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EA4D6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Target;
                goto L_1EA4D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Target;
            L_1EA4D80:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EA4F9C;
            if (this.RotateLeftButton == 0) {
                x0 = t1;
                goto L_1EA4FA8;
            }
            if (MEM8(this.RotateLeftButton + 0x18) != 0) goto L_1EA4DB4;
            t2 = UnityEngine.Input.GetKey(0x71);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EA4DC0;
            }
            L_1EA4DB4:
            Pixelfactor.IP.UI.Screens.BuildModePlacement.PlacementUnitTransformer.Rotate(this, x1);
            L_1EA4DC0:
            if (this.RotateRightButton == 0) goto L_1EA4FA8;
            if (MEM8(this.RotateRightButton + 0x18) != 0) goto L_1EA4DE0;
            t3 = UnityEngine.Input.GetKey(0x65);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EA4DEC;
            }
            L_1EA4DE0:
            Pixelfactor.IP.UI.Screens.BuildModePlacement.PlacementUnitTransformer.Rotate(this, x1);
            L_1EA4DEC:
            if (this.TranslateUpButton == 0) goto L_1EA4FA8;
            if (MEM8(this.TranslateUpButton + 0x18) != 0) {
                x20 = &slot(typeof(UnityEngine.Vector3));
                goto L_1EA4E24;
            }
            t4 = UnityEngine.Input.GetKey(0x111);
            if ((t4 & 1) != 0) {
                x20 = &slot(typeof(UnityEngine.Vector3));
                goto L_1EA4E24;
            }
            t5 = UnityEngine.Input.GetKey(0x77);
            if ((t5 & 1) == 0) {
                x0 = t5;
                x20 = &slot(typeof(UnityEngine.Vector3));
                goto L_1EA4E5C;
            }
            x20 = &slot(typeof(UnityEngine.Vector3));
            L_1EA4E24:
            if (*(0x3B0666E) != 0) goto L_1EA4E44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            L_1EA4E44:
            Pixelfactor.IP.UI.Screens.BuildModePlacement.PlacementUnitTransformer.Translate(this, x1);
            L_1EA4E5C:
            if (this.TranslateDownButton == 0) goto L_1EA4FA8;
            if (MEM8(this.TranslateDownButton + 0x18) != 0) goto L_1EA4E8C;
            t6 = UnityEngine.Input.GetKey(0x112);
            if ((t6 & 1) != 0) goto L_1EA4E8C;
            t7 = UnityEngine.Input.GetKey(0x73);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1EA4EC4;
            }
            L_1EA4E8C:
            if (*(0x3B080F3) != 0) goto L_1EA4EAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            L_1EA4EAC:
            Pixelfactor.IP.UI.Screens.BuildModePlacement.PlacementUnitTransformer.Translate(this, x1);
            L_1EA4EC4:
            if (this.TranslateLeftButton == 0) goto L_1EA4FA8;
            if (MEM8(this.TranslateLeftButton + 0x18) != 0) goto L_1EA4EF4;
            t8 = UnityEngine.Input.GetKey(0x114);
            if ((t8 & 1) != 0) goto L_1EA4EF4;
            t9 = UnityEngine.Input.GetKey(0x61);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1EA4F2C;
            }
            L_1EA4EF4:
            if (*(0x3B06711) != 0) goto L_1EA4F14;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06711) = 1;
            L_1EA4F14:
            Pixelfactor.IP.UI.Screens.BuildModePlacement.PlacementUnitTransformer.Translate(this, x1);
            L_1EA4F2C:
            if (this.TranslateRightButton == 0) goto L_1EA4FA8;
            if (MEM8(this.TranslateRightButton + 0x18) != 0) goto L_1EA4F5C;
            t10 = UnityEngine.Input.GetKey(0x113);
            if ((t10 & 1) != 0) goto L_1EA4F5C;
            t11 = UnityEngine.Input.GetKey(0x64);
            if ((t11 & 1) == 0) goto L_1EA4F9C;
            L_1EA4F5C:
            if (*(0x3B0670D) != 0) goto L_1EA4F7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0670D) = 1;
            L_1EA4F7C:
            Pixelfactor.IP.UI.Screens.BuildModePlacement.PlacementUnitTransformer.Translate(this, x1); // tail call
            return;
            L_1EA4F9C:
            return;
            L_1EA4FA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA5050 Offset: 0x1EA5050
        private void Translate(Vector3 vector3)
        {
            if ((*(0x3B0A6EE) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = vector3;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EA5098;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A6EE) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EA5098:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EA50A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EA50A8:
            if (*(0x3B07B16) != 0) goto L_1EA50C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EA50C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA50DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA50DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EA51B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1EA51B4;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA51B4;
            }
            UnityEngine.Transform.get_rotation(t1);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            UnityEngine.Quaternion.op_Multiply(0, x1);
            t2 = RealTime.get_deltaTime();
            if (this.Target == 0) goto L_1EA51B4;
            UnityEngine.Transform.Translate(this.Target, 0, 0); // tail call
            return;
            L_1EA51B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA4FAC Offset: 0x1EA4FAC
        private void Rotate(float turn)
        {
            if (*(0x3B06671) != 0) {
                f8 = f0;
                x1 = turn;
                x19 = this.Target;
                x20 = this;
                goto L_1EA4FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            f8 = f0;
            x19 = this.Target;
            L_1EA4FEC:
            t1 = RealTime.get_deltaTime();
            if (x19 == 0) goto L_1EA504C;
            UnityEngine.Transform.Rotate(x19, 1, 0, x3); // tail call
            return;
            L_1EA504C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA51B8 Offset: 0x1EA51B8
        public void .ctor()
        {
            this.RotateRate = *(0x2ADDD08);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
