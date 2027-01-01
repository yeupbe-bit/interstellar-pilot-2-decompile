// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 81
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CameraSpectator : MonoBehaviour
    {
        // ---- Fields ----
        public float OrbitDistanceMultiplier; // 0x18
        public float OrbitPanGestureMinRotationSpeed; // 0x1C
        public float OrbitPanGestureMaxRotationSpeed; // 0x20
        public float OrbitPanGestureMultiplier; // 0x24
        private ScaleGestureRecognizer <OrbitScaleGesture>k__BackingField; // 0x28
        private PanGestureRecognizer <OrbitPanGesture>k__BackingField; // 0x30
        public float OrbitScaleGestureRate; // 0x38
        public float OrbitScaleMouseWheelRate; // 0x3C
        public float OrbitScaleGestureZoomThresholdUnits; // 0x40
        public GameObject OrbitScaleGesturePlatformSpecificView; // 0x48
        public float MaxOrbitAngleX; // 0x50
        public float MaxManualOrbitAngleX; // 0x54
        public float OrbitRotationRateMultiplierX; // 0x58
        public float OrbitStationDistanceMultiplier; // 0x5C
        public bool AllowFlyby; // 0x60
        public bool AllowOrbit; // 0x61
        public bool AllowViewport; // 0x62
        private bool alternateState; // 0x63
        public bool UseRealTime; // 0x64
        private List<CameraSpectator.SpectateState> availableStates; // 0x68
        private Vector3 cameraAngle; // 0x70
        private Vector3 currentRotRate; // 0x7C
        private CameraSpectator.SpectateState currentState; // 0x88
        private int currentViewportIndex; // 0x8C
        public float FlyByMaxDist; // 0x90
        public float FlyByMinDist; // 0x94
        public float FlyByMinSpdAllowed; // 0x98
        public float FlyByRadiusMultiplier; // 0x9C
        public float FlyBySpdMultiplier; // 0xA0
        public float MaxFlyByAngle; // 0xA4
        private float minOrbitDistance; // 0xA8
        private double nextStateChangeTime; // 0xB0
        public float OrbitRadiusDistanceFudge; // 0xB8
        private float minOrbitRadiusMultiplier; // 0xBC
        private float maxOrbitRadiusMultiplier; // 0xC0
        private float minManualOrbitRadiusMultiplier; // 0xC4
        private float maxManualOrbitRadiusMultiplier; // 0xC8
        public float OrbitSpeed; // 0xCC
        public float StateDuration; // 0xD0
        private Transform targetTransform; // 0xD8
        private Unit targetUnit; // 0xE0
        private Unit lastTargetRootUnit; // 0xE8
        private double lastStateChangeTime; // 0xF0
        private Vector3 lastTargetPosition; // 0xF8
        public float CurrentOrbitDistance; // 0x104

        // ---- Methods ----

        // RVA: 0x1D770B0 Offset: 0x1D770B0
        public ScaleGestureRecognizer get_OrbitScaleGesture()
        {
            return this.<OrbitScaleGesture>k__BackingField;
        }

        // RVA: 0x1D770B8 Offset: 0x1D770B8
        private void set_OrbitScaleGesture(ScaleGestureRecognizer value)
        {
            this.<OrbitScaleGesture>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1D770C0 Offset: 0x1D770C0
        public PanGestureRecognizer get_OrbitPanGesture()
        {
            return this.<OrbitPanGesture>k__BackingField;
        }

        // RVA: 0x1D770C8 Offset: 0x1D770C8
        private void set_OrbitPanGesture(PanGestureRecognizer value)
        {
            this.<OrbitPanGesture>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1D770D0 Offset: 0x1D770D0
        public double get_LastStateChangeTime()
        {
            return this;
        }

        // RVA: 0x1D770D8 Offset: 0x1D770D8
        public CameraSpectator.SpectateState get_CurrentState()
        {
            return this.currentState;
        }

        // RVA: 0x1D770E0 Offset: 0x1D770E0
        private void set_CurrentState(CameraSpectator.SpectateState value)
        {
            if ((*(0x3B09D57) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                goto L_1D77128;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D57) = 1;
            L_1D77128:
            if (this.currentState == value) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7715C;
            }
            if (this.UseRealTime == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D77150;
            }
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            f0 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1D77158;
            L_1D77150:
            t2 = UnityEngine.Time.get_timeAsDouble();
            f0 = t2;
            L_1D77158:
            this.lastStateChangeTime = f0;
            L_1D7715C:
            this.currentState = value;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetTransform;
                goto L_1D77174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetTransform;
            L_1D77174:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D77410;
            if (this.currentState == 2) goto L_1D77398;
            if (this.currentState != 3) goto L_1D77410;
            local_8 = this.MaxFlyByAngle;
            t4 = UnityEngine.Random.get_value();
            local_4 = t4;
            t5 = UnityEngine.Random.get_value();
            t6 = Pixelfactor.IP.UI.CameraSpectator.get_TargetSpeed(this);
            local_c = ((t6 * this.FlyBySpdMultiplier) >= 0 ? ((t6 * this.FlyBySpdMultiplier) > this.FlyByMaxDist ? this.FlyByMaxDist : (t6 * this.FlyBySpdMultiplier)) : this.FlyByMinDist);
            Pixelfactor.IP.UI.CameraSpectator.GetOrbitCameraAngle(this);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (*(0x3B0666E) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                f13 = f3;
                f14 = this.MaxFlyByAngle;
                f15 = this.MaxFlyByAngle;
                f8 = *(0x2ADDBE8);
                f9 = t5;
                x22 = 0x3b06000;
                goto L_1D77240;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f0;
            f11 = f1;
            f12 = f2;
            f13 = f3;
            f14 = this.MaxFlyByAngle;
            f15 = this.MaxFlyByAngle;
            f8 = *(0x2ADDBE8);
            f9 = t5;
            x22 = 0x3b06000;
            L_1D77240:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            local_0 = f0;
            t7 = Pixelfactor.IP.UI.CameraSpectator.get_TargetRadius(this);
            t8 = UnityEngine.Component.get_transform(this);
            if (this.targetTransform == 0) {
                x0 = t8;
                goto L_1D77438;
            }
            t9 = UnityEngine.Component.get_transform(this.targetTransform);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (MEM8(x22 + 0x66E) != 0) {
                f10 = t7;
                f11 = this.FlyByRadiusMultiplier;
                f12 = f1;
                f13 = f2;
                f14 = f2;
                f15 = f3;
                f8 = f0;
                f9 = f1;
                x20 = t8;
                x21 = t9;
                x23 = &slot(typeof(UnityEngine.Vector3));
                goto L_1D77314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x22 + 0x66E) = 1;
            f10 = t7;
            f11 = this.FlyByRadiusMultiplier;
            f12 = f1;
            f13 = f2;
            f14 = f2;
            f15 = f3;
            f8 = f0;
            f9 = f1;
            x20 = t8;
            x21 = t9;
            x23 = &slot(typeof(UnityEngine.Vector3));
            L_1D77314:
            t10 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (x21 == 0) {
                x0 = t10;
                goto L_1D77438;
            }
            t11 = UnityEngine.Transform.TransformPoint(x21, 0);
            if (x20 == 0) {
                x0 = t11;
                goto L_1D77438;
            }
            UnityEngine.Transform.set_position(x20, 0);
            goto L_1D77410;
            L_1D77398:
            Pixelfactor.IP.UI.CameraSpectator.GetOrbitCameraAngle(this);
            this.cameraAngle = f0;
            MEM64(this + 0x78) = f1;
            MEM32(this + 0x78) = f2;
            t12 = UnityEngine.Random.get_value();
            t13 = UnityEngine.Random.get_value();
            this.currentRotRate = ((this.OrbitRotationRateMultiplierX * ((t12 * this.OrbitSpeed) + (t12 * this.OrbitSpeed))) - this.OrbitSpeed);
            MEM64(this + 0x84) = (((t13 * this.OrbitSpeed) + (t13 * this.OrbitSpeed)) - this.OrbitSpeed);
            MEM32(this + 0x84) = 0;
            t14 = UnityEngine.Random.Range(0, x1);
            this.OrbitDistanceMultiplier = t14;
            t15 = Pixelfactor.IP.UI.CameraSpectator.CalculateOrbitDistance(this);
            this.CurrentOrbitDistance = t15;
            L_1D77410:
            Pixelfactor.IP.UI.CameraSpectator.ApplyState(this); // tail call
            return;
            L_1D77438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D775F4 Offset: 0x1D775F4
        public void SetRandomOrbitDistance()
        {
            t1 = UnityEngine.Random.Range(0, x1);
            this.OrbitDistanceMultiplier = t1;
            t2 = Pixelfactor.IP.UI.CameraSpectator.CalculateOrbitDistance(this);
            this.CurrentOrbitDistance = t2;
            return;
        }

        // RVA: 0x1D777F8 Offset: 0x1D777F8
        private void SetOrbitDistance()
        {
            t1 = Pixelfactor.IP.UI.CameraSpectator.CalculateOrbitDistance(this);
            this.CurrentOrbitDistance = t1;
            return;
        }

        // RVA: 0x1D77454 Offset: 0x1D77454
        public float get_TargetSpeed()
        {
            if (this.targetTransform == 0) {
                x0 = this.targetTransform;
                goto L_1D774FC;
            }
            UnityEngine.Transform.get_position(this.targetTransform);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = this.lastTargetPosition;
                f12 = MEM32(this + 0xFC);
                f13 = MEM32(this + 0x100);
                f8 = f0;
                f9 = f1;
                goto L_1D774AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = this.lastTargetPosition;
            f12 = MEM32(this + 0xFC);
            f13 = MEM32(this + 0x100);
            f8 = f0;
            f9 = f1;
            L_1D774AC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f11 - f8);
                f8 = (f13 - f10);
                f9 = (f12 - f9);
                x0 = typeof(System.Math);
                goto L_1D774D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f11 - f8);
            f8 = (f13 - f10);
            f9 = (f12 - f9);
            L_1D774D0:
            return x0;
            L_1D774FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77558 Offset: 0x1D77558
        public float get_TargetRadius()
        {
            if ((*(0x3B09D58) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D7758C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D58) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D7758C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_1D775A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetUnit;
            L_1D775A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1D775E0;
            }
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_1D775F0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this.targetUnit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D775F0;
            }
            if (MEM64(t2 + 0xE0) == 0) {
                x0 = MEM64(t2 + 0xE0);
                goto L_1D775F0;
            }
            return Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t2 + 0xE0)); // tail call
            L_1D775E0:
            return x0;
            L_1D775F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77920 Offset: 0x1D77920
        public bool get_AlternateViewState()
        {
            return this.alternateState;
        }

        // RVA: 0x1D77928 Offset: 0x1D77928
        public void set_AlternateViewState(bool value)
        {
            this.alternateState = (value & 1);
            return;
        }

        // RVA: 0x1D77934 Offset: 0x1D77934
        public int get_CurrentViewportIndex()
        {
            return this.currentViewportIndex;
        }

        // RVA: 0x1D7793C Offset: 0x1D7793C
        public void set_CurrentViewportIndex(int value)
        {
            this.currentViewportIndex = value;
            return;
        }

        // RVA: 0x1D77944 Offset: 0x1D77944
        public float get_RotRate()
        {
            return this;
        }

        // RVA: 0x1D7794C Offset: 0x1D7794C
        public void set_RotRate(float value)
        {
            this.OrbitSpeed = f0;
            return;
        }

        // RVA: 0x1D77954 Offset: 0x1D77954
        public Unit get_TargetRootUnit()
        {
            if ((*(0x3B09D59) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D77988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D59) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D77988:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_1D7799C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetUnit;
            L_1D7799C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D779C8;
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_1D779D8;
            }
            return Pixelfactor.IP.Engine.Unit.GetRootUnit(this.targetUnit); // tail call
            L_1D779C8:
            return 0;
            L_1D779D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D779DC Offset: 0x1D779DC
        public Unit get_TargetUnit()
        {
            return this.targetUnit;
        }

        // RVA: 0x1D779E4 Offset: 0x1D779E4
        public void set_TargetUnit(Unit value)
        {
            if ((*(0x3B09D5A) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D77A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D5A) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D77A20:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1D77A30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1D77A30:
            t1 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x1 = 0;
                goto L_1D77A5C;
            }
            if (value == 0) {
                x0 = t1;
                x1 = 0;
                goto L_1D77A74;
            }
            t2 = UnityEngine.Component.get_transform(value);
            x0 = t2;
            x1 = t2;
            L_1D77A5C:
            if (this == 0) goto L_1D77A74;
            Pixelfactor.IP.UI.CameraSpectator.set_Target(this, x1); // tail call
            return;
            L_1D77A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77BB4 Offset: 0x1D77BB4
        public Transform get_Target()
        {
            return this.targetTransform;
        }

        // RVA: 0x1D77A78 Offset: 0x1D77A78
        public void set_Target(Transform value)
        {
            if ((*(0x3B09D5B) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D77AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D5B) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D77AC0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0xD8);
                x22 = this.targetTransform;
                goto L_1D77AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0xD8);
            x22 = this.targetTransform;
            L_1D77AD8:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1D77B78;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1D77B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1D77B10:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D77B88;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1D77BB0;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64(x20));
            this.targetUnit = t3;
            IL2CPP_WRITE_BARRIER((this + 0xE0), t3);
            Pixelfactor.IP.UI.CameraSpectator.ChooseState(this);
            Pixelfactor.IP.UI.CameraSpectator.ApplyState(this);
            Pixelfactor.IP.UI.CameraSpectator.CameraMoved(this);
            Pixelfactor.IP.UI.CameraSpectator.UpdateLastTargetPosition(this); // tail call
            return;
            L_1D77B78:
            return;
            L_1D77B88:
            this.targetUnit = 0;
            IL2CPP_WRITE_BARRIER((this + 0xE0), 0);
            Pixelfactor.IP.UI.CameraSpectator.set_CurrentState(this, 0); // tail call
            return;
            L_1D77BB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7743C Offset: 0x1D7743C
        private double CurrentGameTime()
        {
            if (this.UseRealTime == 0) goto L_1D7744C;
            return UnityEngine.Time.get_realtimeSinceStartupAsDouble(); // tail call
            L_1D7744C:
            return UnityEngine.Time.get_timeAsDouble(); // tail call
        }

        // RVA: 0x1D77C54 Offset: 0x1D77C54
        private void CameraMoved()
        {
            t1 = Pixelfactor.IP.UI.CameraSpectator.get_Engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D77C6C;
            }
            Pixelfactor.IP.Engine.EngineASX.OnCameraMoved(t1); // tail call
            return;
            L_1D77C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77D30 Offset: 0x1D77D30
        public float get_MinOrbitDistance()
        {
            return this;
        }

        // RVA: 0x1D77D38 Offset: 0x1D77D38
        public void set_MinOrbitDistance(float value)
        {
            this.minOrbitDistance = f0;
            return;
        }

        // RVA: 0x1D77D40 Offset: 0x1D77D40
        public float get_MaxOrbitRadiusMultiplier()
        {
            return this;
        }

        // RVA: 0x1D77D48 Offset: 0x1D77D48
        public void set_MaxOrbitRadiusMultiplier(float value)
        {
            this.maxOrbitRadiusMultiplier = f0;
            return;
        }

        // RVA: 0x1D77D50 Offset: 0x1D77D50
        public float get_MinOrbitRadiusMultiplier()
        {
            return this;
        }

        // RVA: 0x1D77D58 Offset: 0x1D77D58
        public void set_MinOrbitRadiusMultiplier(float value)
        {
            this.minOrbitRadiusMultiplier = f0;
            return;
        }

        // RVA: 0x1D77CA8 Offset: 0x1D77CA8
        public EngineASX get_Engine()
        {
            if ((*(0x3B09D5C) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D77CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B09D5C) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D77CD8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1D77CE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1D77CE8:
            if (*(0x3B067FB) != 0) goto L_1D77D08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D77D08:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1D77D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1D77D1C:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x1D68044 Offset: 0x1D68044
        public bool get_DisabledOrNotTargetUnit()
        {
            if ((*(0x3B09D5D) & 1) != 0) {
                x19 = this;
                goto L_1D68070;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D5D) = 1;
            L_1D68070:
            t1 = UnityEngine.Behaviour.get_enabled(this);
            if ((t1 & 1) == 0) goto L_1D680B4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.targetUnit;
                goto L_1D6809C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.targetUnit;
            L_1D6809C:
            return UnityEngine.Object.op_Equality(x19, 0); // tail call
            L_1D680B4:
            return 1;
        }

        // RVA: 0x1D77D60 Offset: 0x1D77D60
        private void OnEnable()
        {
            if ((*(0x3B09D5E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(DigitalRubyShared.ScaleGestureRecognizer));
                goto L_1D77DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CameraSpectator.PanGestureUpdated()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.CameraSpectator.ScaleGesture_Updated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.PanGestureRecognizer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.ScaleGestureRecognizer));
            *(0x3B09D5E) = 1;
            x21 = &slot(typeof(DigitalRubyShared.ScaleGestureRecognizer));
            L_1D77DD4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D77F40;
            DigitalRubyShared.ScaleGestureRecognizer.ctor(x0);
            this.<OrbitScaleGesture>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            if (x0 == 0) goto L_1D77F40;
            DigitalRubyShared.GestureRecognizerStateUpdatedDelegate.ctor(x0, this, methodof(Pixelfactor.IP.UI.CameraSpectator.ScaleGesture_Updated()));
            if (MEM64((this + 0x28)) == 0) goto L_1D77F40;
            DigitalRubyShared.GestureRecognizer.add_StateUpdated(MEM64((this + 0x28)), x0);
            if (MEM64((this + 0x28)) == 0) {
                x0 = MEM64((this + 0x28));
                goto L_1D77F40;
            }
            MEM32(MEM64((this + 0x28)) + 0x120) = this.OrbitScaleGestureZoomThresholdUnits;
            MEM64(MEM64((this + 0x28)) + 0xC0) = this.OrbitScaleGesturePlatformSpecificView;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x28)) + 0xC0), this.OrbitScaleGesturePlatformSpecificView);
            if (MEM32(typeof(DigitalRubyShared.FingersScript) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x23 = &slot(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
                goto L_1D77E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(DigitalRubyShared.FingersScript));
            x20 = (this + 0x28);
            x23 = &slot(typeof(DigitalRubyShared.GestureRecognizerStateUpdatedDelegate));
            L_1D77E7C:
            t1 = DigitalRubyShared.FingersScript.get_Instance();
            if (t1 == 0) {
                x0 = t1;
                goto L_1D77F40;
            }
            DigitalRubyShared.FingersScript.AddGesture(t1, MEM64(x20));
            il2cpp_helper_0xB0EBB0(typeof(DigitalRubyShared.PanGestureRecognizer));
            if (x0 == 0) goto L_1D77F40;
            DigitalRubyShared.PanGestureRecognizer.ctor(x0);
            this.<OrbitPanGesture>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1D77F40;
            DigitalRubyShared.GestureRecognizerStateUpdatedDelegate.ctor(x0, this, methodof(Pixelfactor.IP.UI.CameraSpectator.PanGestureUpdated()));
            if (MEM64((this + 0x30)) == 0) goto L_1D77F40;
            DigitalRubyShared.GestureRecognizer.add_StateUpdated(MEM64((this + 0x30)), x0);
            if (this.<OrbitPanGesture>k__BackingField == 0) {
                x0 = this.<OrbitPanGesture>k__BackingField;
                goto L_1D77F40;
            }
            MEM64(this.<OrbitPanGesture>k__BackingField + 0xC0) = this.OrbitScaleGesturePlatformSpecificView;
            IL2CPP_WRITE_BARRIER((this.<OrbitPanGesture>k__BackingField + 0xC0), this.OrbitScaleGesturePlatformSpecificView);
            t2 = DigitalRubyShared.FingersScript.get_Instance();
            if (t2 == 0) {
                x0 = t2;
                goto L_1D77F40;
            }
            return DigitalRubyShared.FingersScript.AddGesture(t2, MEM64((this + 0x30))); // tail call
            L_1D77F40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77F44 Offset: 0x1D77F44
        private void OnDisable()
        {
            if ((*(0x3B09D5F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(DigitalRubyShared.FingersScript));
                goto L_1D77F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.FingersScript));
            *(0x3B09D5F) = 1;
            x20 = &slot(typeof(DigitalRubyShared.FingersScript));
            L_1D77F78:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D77F88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D77F88:
            t1 = DigitalRubyShared.FingersScript.get_HasInstance();
            if ((t1 & 1) == 0) goto L_1D77FDC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D77FA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D77FA4:
            t2 = DigitalRubyShared.FingersScript.get_Instance();
            if (t2 == 0) {
                x0 = t2;
                goto L_1D77FE8;
            }
            DigitalRubyShared.FingersScript.RemoveGesture(t2, this.<OrbitPanGesture>k__BackingField);
            t3 = DigitalRubyShared.FingersScript.get_Instance();
            if (t3 == 0) {
                x0 = t3;
                goto L_1D77FE8;
            }
            return DigitalRubyShared.FingersScript.RemoveGesture(t3, this.<OrbitScaleGesture>k__BackingField); // tail call
            L_1D77FDC:
            return;
            L_1D77FE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77FEC Offset: 0x1D77FEC
        private void PanGestureUpdated(GestureRecognizer r)
        {
            if ((*(0x3B09D60) & 1) != 0) {
                x0 = this;
                x1 = r;
                x19 = this;
                x20 = r;
                goto L_1D78028;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B09D60) = 1;
            L_1D78028:
            if (r == 0) goto L_1D781B4;
            if (MEM32(r + 0x10) != 2) {
                x8 = MEM32(r + 0x10);
                goto L_1D78048;
            }
            Pixelfactor.IP.UI.CameraSpectator.set_CurrentState(this, 4);
            x8 = MEM32(r + 0x10);
            L_1D78048:
            if (x8 != 4) goto L_1D7819C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = this.OrbitPanGestureMinRotationSpeed;
                f9 = this.OrbitPanGestureMaxRotationSpeed;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D7806C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = this.OrbitPanGestureMinRotationSpeed;
            f9 = this.OrbitPanGestureMaxRotationSpeed;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1D7806C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1D7808C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1D7808C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D780A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D780A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D781B4;
            if (MEM8(x22 + 0xB16) != 0) {
                f10 = this.OrbitPanGestureMultiplier;
                f11 = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98) >= 0 ? min(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98), ?) : 0);
                goto L_1D780E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x22 + 0xB16) = 1;
            f10 = this.OrbitPanGestureMultiplier;
            f11 = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98) >= 0 ? min(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x98), ?) : 0);
            x0 = MEM64(x21);
            L_1D780E4:
            if (MEM32(x0 + 0xE0) != 0) goto L_1D780F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1D780F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1D781B4;
            }
            t1 = Pixelfactor.IP.Engine.GameController.GetCameraDragRotateSensitivityMultiplier(MEM64(MEM64(x0 + 0xB8) + 0x8));
            t2 = DigitalRubyShared.GestureRecognizer.get_VelocityX(r);
            t3 = DigitalRubyShared.GestureRecognizer.get_VelocityY(r);
            t4 = RealTime.get_deltaTime();
            t5 = RealTime.get_deltaTime();
            t6 = DigitalRubyShared.DeviceInfo.PixelsToUnits(0);
            MEM32(this + 0x74) = (MEM32(this + 0x74) + (((f10 * (f8 + ((f9 - f8) * f11))) * t1) * t6));
            t7 = DigitalRubyShared.DeviceInfo.PixelsToUnits(0);
            this.cameraAngle = ((this.cameraAngle + (((f10 * (f8 + ((f9 - f8) * f11))) * t1) * t7)) >= 0 ? ((this.cameraAngle + (((f10 * (f8 + ((f9 - f8) * f11))) * t1) * t7)) > this.MaxManualOrbitAngleX ? this.MaxManualOrbitAngleX : (this.cameraAngle + (((f10 * (f8 + ((f9 - f8) * f11))) * t1) * t7))) : (-this.MaxManualOrbitAngleX));
            L_1D7819C:
            return;
            L_1D781B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D781B8 Offset: 0x1D781B8
        private void ScaleGesture_Updated(GestureRecognizer gesture)
        {
            if (gesture == 0) {
                x0 = this;
                x1 = gesture;
                goto L_1D78248;
            }
            if (MEM32(gesture + 0x10) != 2) {
                x19 = this;
                x8 = MEM32(gesture + 0x10);
                goto L_1D781EC;
            }
            Pixelfactor.IP.UI.CameraSpectator.set_CurrentState(this, 4);
            x8 = MEM32(gesture + 0x10);
            L_1D781EC:
            if (x8 != 4) goto L_1D78238;
            if (this.<OrbitScaleGesture>k__BackingField == 0) {
                x0 = this.<OrbitScaleGesture>k__BackingField;
                goto L_1D78248;
            }
            t1 = DigitalRubyShared.ScaleGestureRecognizer.get_ScaleDistanceDeltaY(this.<OrbitScaleGesture>k__BackingField);
            this.OrbitDistanceMultiplier = ((this.OrbitDistanceMultiplier - (t1 * this.OrbitScaleGestureRate)) >= 0 ? ((this.OrbitDistanceMultiplier - (t1 * this.OrbitScaleGestureRate)) > this.maxManualOrbitRadiusMultiplier ? this.maxManualOrbitRadiusMultiplier : (this.OrbitDistanceMultiplier - (t1 * this.OrbitScaleGestureRate))) : this.minManualOrbitRadiusMultiplier);
            t2 = Pixelfactor.IP.UI.CameraSpectator.CalculateOrbitDistance(this);
            this.CurrentOrbitDistance = t2;
            L_1D78238:
            return;
            L_1D78248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7824C Offset: 0x1D7824C
        private void Update()
        {
            if ((*(0x3B09D61) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D78280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D61) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D78280:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetTransform;
                goto L_1D78294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetTransform;
            L_1D78294:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D78320;
            if (this.currentState != 4) goto L_1D7832C;
            Pixelfactor.IP.UI.CameraSpectator.MouseWheelScale(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_1D782D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetUnit;
            L_1D782D0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1D783DC;
            t3 = Pixelfactor.IP.UI.CameraSpectator.get_TargetRootUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.lastTargetRootUnit;
                x21 = t3;
                goto L_1D78308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.lastTargetRootUnit;
            x21 = t3;
            L_1D78308:
            t4 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t4 & 1) != 0) goto L_1D783D0;
            goto L_1D783DC;
            L_1D78320:
            return;
            L_1D7832C:
            if (this.UseRealTime == 0) goto L_1D78340;
            t5 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            f0 = t5;
            goto L_1D78348;
            L_1D78340:
            t6 = UnityEngine.Time.get_timeAsDouble();
            f0 = t6;
            L_1D78348:
            if (f0 <= this.nextStateChangeTime) goto L_1D78360;
            Pixelfactor.IP.UI.CameraSpectator.ChooseState(this);
            goto L_1D783DC;
            L_1D78360:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_1D78374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetUnit;
            L_1D78374:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1D783DC;
            t8 = Pixelfactor.IP.UI.CameraSpectator.get_TargetRootUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.lastTargetRootUnit;
                x21 = t8;
                goto L_1D783AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.lastTargetRootUnit;
            x21 = t8;
            L_1D783AC:
            t9 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t9 & 1) == 0) goto L_1D783DC;
            t10 = UnityEngine.Random.Range(0, x1);
            this.OrbitDistanceMultiplier = t10;
            L_1D783D0:
            t11 = Pixelfactor.IP.UI.CameraSpectator.CalculateOrbitDistance(this);
            this.CurrentOrbitDistance = t11;
            L_1D783DC:
            Pixelfactor.IP.UI.CameraSpectator.ApplyState(this);
            Pixelfactor.IP.UI.CameraSpectator.UpdateLastTargetPosition(this);
            t12 = Pixelfactor.IP.UI.CameraSpectator.get_TargetRootUnit(this);
            this.lastTargetRootUnit = t12;
            IL2CPP_WRITE_BARRIER((this + 0xE8), t12); // tail call
            return;
        }

        // RVA: 0x1D7840C Offset: 0x1D7840C
        private void MouseWheelScale()
        {
            if ((*(0x3B09D62) & 1) != 0) {
                x19 = this;
                goto L_1D78448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.EventSystems.EventSystem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D62) = 1;
            L_1D78448:
            UnityEngine.Input.get_mouseScrollDelta();
            if (f1 == 0) goto L_1D78510;
            if (MEM32(typeof(UnityEngine.EventSystems.EventSystem) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(typeof(UnityEngine.EventSystems.EventSystem));
                goto L_1D78478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.EventSystems.EventSystem));
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(typeof(UnityEngine.EventSystems.EventSystem));
            L_1D78478:
            t1 = UnityEngine.EventSystems.EventSystem.get_current();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1D78498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1D78498:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1D784D4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D784BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D784BC:
            t3 = UnityEngine.EventSystems.EventSystem.get_current();
            if (t3 == 0) {
                x0 = t3;
                goto L_1D78520;
            }
            t4 = UnityEngine.EventSystems.EventSystem.IsPointerOverGameObject(t3);
            if ((t4 & 1) != 0) goto L_1D78510;
            L_1D784D4:
            UnityEngine.Input.get_mouseScrollDelta();
            this.OrbitDistanceMultiplier = ((this.OrbitDistanceMultiplier - (f1 * this.OrbitScaleMouseWheelRate)) >= 0 ? ((this.OrbitDistanceMultiplier - (f1 * this.OrbitScaleMouseWheelRate)) > this.maxManualOrbitRadiusMultiplier ? this.maxManualOrbitRadiusMultiplier : (this.OrbitDistanceMultiplier - (f1 * this.OrbitScaleMouseWheelRate))) : this.minManualOrbitRadiusMultiplier);
            t5 = Pixelfactor.IP.UI.CameraSpectator.CalculateOrbitDistance(this);
            this.CurrentOrbitDistance = t5;
            L_1D78510:
            return;
            L_1D78520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77C70 Offset: 0x1D77C70
        private void UpdateLastTargetPosition()
        {
            if (this.targetTransform == 0) {
                x0 = this.targetTransform;
                goto L_1D77CA4;
            }
            t1 = UnityEngine.Component.get_transform(this.targetTransform);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D77CA4;
            }
            UnityEngine.Transform.get_position(t1);
            this.lastTargetPosition = f0;
            MEM64(this + 0x100) = f1;
            MEM32(this + 0x100) = f2;
            return;
            L_1D77CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77620 Offset: 0x1D77620
        private void ApplyState()
        {
            if ((*(0x3B09D63) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D77668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D63) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D77668:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetTransform;
                goto L_1D7767C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetTransform;
            L_1D7767C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D776A4;
            L_1D77690:
            return;
            L_1D776A4:
            if (this.currentState == 2) goto L_1D7770C;
            if (this.currentState == 3) goto L_1D776D8;
            if (this.currentState != 4) goto L_1D77690;
            Pixelfactor.IP.UI.CameraSpectator.ApplyOrbit(this); // tail call
            return;
            L_1D776D8:
            t2 = Pixelfactor.IP.UI.CameraSpectator.get_TargetSpeed(this);
            if (t2 != 0) goto L_1D777A0;
            Pixelfactor.IP.UI.CameraSpectator.set_CurrentState(this, 2);
            Pixelfactor.IP.UI.CameraSpectator.CameraMoved(this); // tail call
            return;
            L_1D7770C:
            Pixelfactor.IP.UI.CameraSpectator.ApplyOrbit(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = this.currentRotRate;
                f11 = MEM32(this + 0x84);
                f8 = MEM32(this + 0x78);
                f9 = this.cameraAngle;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D7773C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = this.currentRotRate;
            f11 = MEM32(this + 0x84);
            f8 = MEM32(this + 0x78);
            f9 = this.cameraAngle;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1D7773C:
            if (*(0x3B07B16) != 0) goto L_1D7775C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1D7775C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D77770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D77770:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D777F4;
            this.cameraAngle = (f9 + (f10 * ((int)(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xC0)))));
            MEM32(this + 0x78) = (f8 + (f11 * ((int)(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xC0)))));
            goto L_1D77690;
            L_1D777A0:
            t3 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D777F4;
            }
            t4 = UnityEngine.GameObject.get_transform(t3);
            if (this.targetTransform == 0) {
                x0 = t4;
                goto L_1D777F4;
            }
            t5 = UnityEngine.Component.get_transform(this.targetTransform);
            if (t4 == 0) {
                x0 = t5;
                goto L_1D777F4;
            }
            UnityEngine.Transform.LookAt(t4, t5); // tail call
            return;
            L_1D777F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D78524 Offset: 0x1D78524
        private void ApplyOrbit()
        {
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            local_48 = f1;
            local_50 = f0;
            if (*(0x3B0666E) != 0) {
                f10 = f2;
                f11 = f3;
                x19 = this;
                goto L_1D78590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f2;
            f11 = f3;
            L_1D78590:
            t1 = UnityEngine.Component.get_transform(this);
            Pixelfactor.IP.UI.CameraSpectator.GetTargetRootPosition(this);
            t2 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (t1 == 0) {
                x0 = t2;
                goto L_1D78664;
            }
            UnityEngine.Transform.set_position(t1, 0);
            t3 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D78664;
            }
            t4 = UnityEngine.GameObject.get_transform(t3);
            t5 = Pixelfactor.IP.UI.CameraSpectator.GetTargetRootPosition(this);
            if (t4 == 0) {
                x0 = t5;
                goto L_1D78664;
            }
            UnityEngine.Transform.LookAt(t4, 0); // tail call
            return;
            L_1D78664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D78668 Offset: 0x1D78668
        private Vector3 GetTargetRootPosition()
        {
            if ((*(0x3B09D64) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D7869C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D64) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D7869C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_1D786B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetUnit;
            L_1D786B0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D786D4;
            t2 = Pixelfactor.IP.UI.CameraSpectator.get_TargetRootUnit(this);
            if (t2 != 0) {
                x0 = t2;
                goto L_1D786DC;
            }
            x0 = t2;
            goto L_1D786F8;
            L_1D786D4:
            if (this.targetTransform == 0) {
                x0 = this.targetTransform;
                goto L_1D786F8;
            }
            x0 = this.targetTransform;
            L_1D786DC:
            t3 = UnityEngine.Component.get_transform(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D786F8;
            }
            return UnityEngine.Transform.get_position(t3); // tail call
            L_1D786F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77810 Offset: 0x1D77810
        private float CalculateOrbitDistance()
        {
            if ((*(0x3B09D65) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D77848;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D65) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D77848:
            t1 = Pixelfactor.IP.UI.CameraSpectator.get_TargetRadius(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = this.OrbitRadiusDistanceFudge;
                f9 = (t1 * this.OrbitDistanceMultiplier);
                x20 = this.targetUnit;
                goto L_1D77870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = this.OrbitRadiusDistanceFudge;
            f9 = (t1 * this.OrbitDistanceMultiplier);
            x20 = this.targetUnit;
            L_1D77870:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                f8 = (f8 + f9);
                x0 = t2;
                goto L_1D77900;
            }
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_1D7791C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this.targetUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D7791C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(t3);
            if (t4 != 2) {
                f8 = (f8 + f9);
                x0 = t4;
                x20 = t3;
                goto L_1D778B8;
            }
            f8 = ((f8 + f9) * this.OrbitStationDistanceMultiplier);
            x0 = t4;
            x20 = t3;
            L_1D778B8:
            if (MEM64(x20 + 0xE0) == 0) goto L_1D7791C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0xE0) + 0x40);
                goto L_1D778D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(MEM64(x20 + 0xE0) + 0x40);
            L_1D778D4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D77900;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t5;
                goto L_1D7791C;
            }
            if (MEM64(MEM64(x20 + 0xE0) + 0x40) == 0) {
                x0 = t5;
                goto L_1D7791C;
            }
            f8 = (f8 * MEM32(MEM64(MEM64(x20 + 0xE0) + 0x40) + 0x1C));
            x0 = t5;
            L_1D77900:
            return x0;
            L_1D7791C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D77BBC Offset: 0x1D77BBC
        public void ChooseState()
        {
            if ((*(0x3B09D66) & 1) != 0) {
                x19 = this;
                goto L_1D77BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>.get_Item()));
            *(0x3B09D66) = 1;
            L_1D77BF4:
            Pixelfactor.IP.UI.CameraSpectator.PopulateAvailableStates(this);
            if (this.availableStates == 0) goto L_1D77C50;
            if (MEM32(this.availableStates + 0x18) < 1) goto L_1D77C40;
            t1 = UnityEngine.Random.Range(0, MEM32(this.availableStates + 0x18));
            t2 = System.Collections.Generic.List<Int32Enum>.get_Item(this.availableStates, t1);
            Pixelfactor.IP.UI.CameraSpectator.set_CurrentState(this, t2);
            L_1D77C40:
            Pixelfactor.IP.UI.CameraSpectator.SetNextStateChangeTime(this); // tail call
            return;
            L_1D77C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D78914 Offset: 0x1D78914
        private void SetNextStateChangeTime()
        {
            if (this.UseRealTime == 0) {
                x19 = this;
                goto L_1D78930;
            }
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            f0 = t1;
            goto L_1D78938;
            L_1D78930:
            t2 = UnityEngine.Time.get_timeAsDouble();
            f0 = t2;
            L_1D78938:
            this.nextStateChangeTime = (f0 + ((int)(this.StateDuration)));
            return;
        }

        // RVA: 0x1D77500 Offset: 0x1D77500
        private Vector3 GetOrbitCameraAngle()
        {
            t1 = UnityEngine.Random.get_value();
            t2 = UnityEngine.Random.get_value();
            return x0;
        }

        // RVA: 0x1D786FC Offset: 0x1D786FC
        private void PopulateAvailableStates()
        {
            if ((*(0x3B09D67) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D78744;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D67) = 1;
            L_1D78744:
            if (this.availableStates == 0) goto L_1D78910;
            MEM32(this.availableStates + 0x18) = 0;
            MEM32(this.availableStates + 0x1C) = (MEM32(this.availableStates + 0x1C) + 1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.targetTransform;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D78774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.targetTransform;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D78774:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D788E0;
            if (this.AllowFlyby == 0) {
                x21 = &slot(methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>.Add()));
                goto L_1D78808;
            }
            t2 = Pixelfactor.IP.UI.CameraSpectator.get_TargetSpeed(this);
            if (t2 <= this.FlyByMinSpdAllowed) {
                x21 = &slot(methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>.Add()));
                goto L_1D78808;
            }
            if (this.availableStates == 0) {
                x0 = this.availableStates;
                goto L_1D78910;
            }
            MEM32(this.availableStates + 0x1C) = (MEM32(this.availableStates + 0x1C) + 1);
            if (MEM64(this.availableStates + 0x10) == 0) {
                x0 = this.availableStates;
                goto L_1D78910;
            }
            if (MEM64(this.availableStates + 0x18) >= MEM32(MEM64(this.availableStates + 0x10) + 0x18)) {
                x0 = this.availableStates;
                x21 = &slot(methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>.Add()));
                x9 = methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>.Add());
                goto L_1D787F4;
            }
            MEM32(this.availableStates + 0x18) = (MEM64(this.availableStates + 0x18) + 1);
            MEM32((MEM64(this.availableStates + 0x10) + MEM64(this.availableStates + 0x18)) + 0x20) = 3;
            x21 = &slot(methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>.Add()));
            goto L_1D78808;
            L_1D787F4:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 3);
            L_1D78808:
            if (this.AllowViewport == 0) goto L_1D78894;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_1D78824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.targetUnit;
            L_1D78824:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D78894;
            if (this.availableStates == 0) {
                x0 = this.availableStates;
                goto L_1D78910;
            }
            MEM32(this.availableStates + 0x1C) = (MEM32(this.availableStates + 0x1C) + 1);
            if (MEM64(this.availableStates + 0x10) == 0) {
                x0 = this.availableStates;
                goto L_1D78910;
            }
            if (MEM64(this.availableStates + 0x18) >= MEM32(MEM64(this.availableStates + 0x10) + 0x18)) {
                x0 = this.availableStates;
                x9 = MEM64(x21);
                goto L_1D78880;
            }
            MEM32(this.availableStates + 0x18) = (MEM64(this.availableStates + 0x18) + 1);
            MEM32((MEM64(this.availableStates + 0x10) + MEM64(this.availableStates + 0x18)) + 0x20) = 1;
            goto L_1D78894;
            L_1D78880:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x0, 1);
            L_1D78894:
            if (this.AllowOrbit == 0) goto L_1D788E0;
            if (this.availableStates == 0) {
                x0 = this.availableStates;
                goto L_1D78910;
            }
            MEM32(this.availableStates + 0x1C) = (MEM32(this.availableStates + 0x1C) + 1);
            if (MEM64(this.availableStates + 0x10) == 0) {
                x0 = this.availableStates;
                goto L_1D78910;
            }
            if (MEM64(this.availableStates + 0x18) >= MEM32(MEM64(this.availableStates + 0x10) + 0x18)) {
                x9 = MEM64(x21);
                goto L_1D788F0;
            }
            MEM32(this.availableStates + 0x18) = (MEM64(this.availableStates + 0x18) + 1);
            MEM32((MEM64(this.availableStates + 0x10) + MEM64(this.availableStates + 0x18)) + 0x20) = 2;
            L_1D788E0:
            return;
            L_1D788F0:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(this.availableStates, 2); // tail call
            return;
            L_1D78910:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D78950 Offset: 0x1D78950
        public void .ctor()
        {
            if ((*(0x3B09D68) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<CameraSpectator.SpectateState>));
                goto L_1D78990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CameraSpectator.SpectateState>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CameraSpectator.SpectateState>));
            *(0x3B09D68) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CameraSpectator.SpectateState>));
            L_1D78990:
            this.OrbitScaleGestureRate = ?;
            this.OrbitScaleGestureZoomThresholdUnits = 0x3e19;
            this.AllowFlyby = 0x1010101;
            this.OrbitDistanceMultiplier = *(0x2B41840);
            this.MaxOrbitAngleX = *(0x2B41850);
            this.UseRealTime = 0x1010101;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D78AB0;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.availableStates = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            if (*(0x3B0666F) != 0) goto L_1D78A18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1D78A18:
            this.cameraAngle = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x78) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.FlyByMinSpdAllowed = *(0x2B41860);
            this.FlyByMaxDist = 0x43960000;
            this.minOrbitDistance = 0x42200000;
            this.OrbitRadiusDistanceFudge = *(0x2B41870);
            this.StateDuration = 0x40a00000;
            this.maxManualOrbitRadiusMultiplier = *(0x2B41790);
            this.currentRotRate = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x84) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.lastTargetPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x100) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1D78AB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
