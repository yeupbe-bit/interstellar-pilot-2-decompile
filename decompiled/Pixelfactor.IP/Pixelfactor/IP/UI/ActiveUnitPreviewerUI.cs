// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 73
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ActiveUnitPreviewerUI : MonoBehaviour
    {
        // ---- Fields ----
        public Vector3 CamPositionOffset; // 0x18
        public Vector3 DefaultCamAngle; // 0x24
        public Vector3 DefaultShipRotation; // 0x30
        private float lastTime; // 0x3C
        public float MinUnitDist; // 0x40
        public ActiveUnit ShipPreviewActiveUnit; // 0x48
        public Camera ShipPreviewCamera; // 0x50
        public string ShipPreviewLayerName; // 0x58
        public Vector3 ShipPreviewRotationSpeed; // 0x60
        public Vector3 ShipRotation; // 0x6C
        private float unitRadius; // 0x78
        public float UnitRadiusMultiplier; // 0x7C

        // ---- Methods ----

        // RVA: 0x1D75E9C Offset: 0x1D75E9C
        public void ChangeUnitClass(UnitClass unitClass)
        {
            if ((*(0x3B09D49) & 1) != 0) {
                x1 = unitClass;
                x19 = this;
                x20 = unitClass;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D75EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<ActiveUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D49) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D75EFC:
            Pixelfactor.IP.UI.ActiveUnitPreviewerUI.DestroyPreviewUnit(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1D75F14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1D75F14:
            t1 = UnityEngine.Object.op_Inequality(unitClass, 0);
            if ((t1 & 1) == 0) goto L_1D760E4;
            if (unitClass == 0) {
                x0 = t1;
                goto L_1D760F4;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ActiveUnitClassName(unitClass);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = t2;
                goto L_1D75F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = t2;
            L_1D75F58:
            t3 = Pixelfactor.IP.Engine.EngineASX.LoadActiveUnit(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<ActiveUnit>()));
                goto L_1D75F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<ActiveUnit>()));
            L_1D75F84:
            t4 = UnityEngine.Object.Instantiate<object>(x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D760F4;
            }
            t5 = UnityEngine.Component.get_transform(t4);
            t6 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t6;
                goto L_1D760F4;
            }
            UnityEngine.Transform.SetParent(t5, t6);
            t7 = UnityEngine.Component.GetComponent<object>(t4);
            this.ShipPreviewActiveUnit = t7;
            IL2CPP_WRITE_BARRIER((this + 0x48), t7);
            if (MEM64((this + 0x48)) == 0) {
                x0 = MEM64((this + 0x48));
                goto L_1D760F4;
            }
            t8 = UnityEngine.Component.get_transform(MEM64((this + 0x48)));
            if (*(0x3B0666F) != 0) {
                x0 = t8;
                x21 = (this + 0x48);
                x22 = t8;
                goto L_1D76020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = (this + 0x48);
            x22 = t8;
            L_1D76020:
            if (x22 == 0) goto L_1D760F4;
            UnityEngine.Transform.set_position(x22, 0);
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1D760F4;
            }
            t9 = UnityEngine.Component.get_transform(MEM64(x21));
            t10 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t9 == 0) {
                x0 = t10;
                goto L_1D760F4;
            }
            UnityEngine.Transform.set_rotation(t9, 0);
            t11 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(unitClass);
            this.unitRadius = t11;
            Pixelfactor.IP.UI.ActiveUnitPreviewerUI.SetCamPosition(this);
            t12 = UnityEngine.LayerMask.NameToLayer(this.ShipPreviewLayerName);
            if (this.ShipPreviewActiveUnit == 0) {
                x0 = t12;
                goto L_1D760F4;
            }
            UnityEngine.Component.get_gameObject(this.ShipPreviewActiveUnit);
            Pixelfactor.IP.UnityObjectHelper.ChangeLayerAndChildren(x0, t12); // tail call
            return;
            L_1D760E4:
            return;
            L_1D760F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D762B0 Offset: 0x1D762B0
        public void Update()
        {
            if ((*(0x3B09D4A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D762E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D4A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D762E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ShipPreviewActiveUnit;
                goto L_1D762F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ShipPreviewActiveUnit;
            L_1D762F8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D763A0;
            t2 = UnityEngine.Time.get_realtimeSinceStartup();
            this.ShipRotation = (this.ShipRotation + (this.ShipPreviewRotationSpeed * (t2 - this.lastTime)));
            MEM32(this + 0x74) = (MEM32(this + 0x74) + ((t2 - this.lastTime) * MEM32(this + 0x68)));
            t3 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastTime = t3;
            if (this.ShipPreviewActiveUnit == 0) {
                x0 = this.ShipPreviewActiveUnit;
                goto L_1D763AC;
            }
            t4 = UnityEngine.Component.get_transform(this.ShipPreviewActiveUnit);
            t5 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t4 == 0) {
                x0 = t5;
                goto L_1D763AC;
            }
            UnityEngine.Transform.set_localRotation(t4, 0); // tail call
            return;
            L_1D763A0:
            return;
            L_1D763AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D763B0 Offset: 0x1D763B0
        private void OnEnable()
        {
            this.ShipRotation = this.DefaultShipRotation;
            MEM32(this + 0x74) = MEM32(this + 0x38);
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.lastTime = t1;
            return;
        }

        // RVA: 0x1D761B0 Offset: 0x1D761B0
        private void SetCamPosition()
        {
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (this.ShipPreviewCamera == 0) {
                x0 = this.ShipPreviewCamera;
                goto L_1D762AC;
            }
            t1 = UnityEngine.Component.get_transform(this.ShipPreviewCamera);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D762AC;
            }
            UnityEngine.Transform.set_rotation(t1, 0);
            if (this.ShipPreviewCamera == 0) {
                x0 = this.ShipPreviewCamera;
                goto L_1D762AC;
            }
            t2 = UnityEngine.Component.get_transform(this.ShipPreviewCamera);
            t3 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (t2 == 0) {
                x0 = t3;
                goto L_1D762AC;
            }
            UnityEngine.Transform.set_position(t2, 0); // tail call
            return;
            L_1D762AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D760F8 Offset: 0x1D760F8
        private void DestroyPreviewUnit()
        {
            if ((*(0x3B09D4B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7612C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D4B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7612C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (this + 0x48);
                x20 = this.ShipPreviewActiveUnit;
                goto L_1D76140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (this + 0x48);
            x20 = this.ShipPreviewActiveUnit;
            L_1D76140:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D761A0;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1D761AC;
            }
            t2 = UnityEngine.Component.get_gameObject(MEM64(x19));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1D7617C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1D7617C:
            UnityEngine.Object.Destroy(x20);
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0); // tail call
            return;
            L_1D761A0:
            return;
            L_1D761AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D763DC Offset: 0x1D763DC
        public void .ctor()
        {
            if ((*(0x3B09D4C) & 1) != 0) {
                x19 = this;
                goto L_1D7640C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B09D4C) = 1;
            L_1D7640C:
            if (*(0x3B0666F) != 0) {
                x20 = &slot("" /* string literal */);
                x21 = 0x3b06000;
                goto L_1D76434;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = &slot("" /* string literal */);
            x21 = 0x3b06000;
            L_1D76434:
            MEM64(this + 0x34) = 0x43070000;
            this.DefaultCamAngle = *(0x2B41830);
            this.CamPositionOffset = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x20) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.MinUnitDist = 0x41f00000;
            this.ShipPreviewLayerName = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x58), MEM64(x20));
            MEM32((this + 0x58) + 0x10) = 0;
            MEM64((this + 0x58) + 0x8) = *(0x2B41788);
            if (MEM8(x21 + 0x66F) != 0) {
                x22 = &slot(typeof(UnityEngine.Vector3));
                goto L_1D764B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x21 + 0x66F) = 1;
            x22 = &slot(typeof(UnityEngine.Vector3));
            L_1D764B0:
            this.UnitRadiusMultiplier = 0x4066;
            this.ShipRotation = MEM64(MEM64(MEM64(x22) + 0xB8));
            MEM32(this + 0x74) = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
