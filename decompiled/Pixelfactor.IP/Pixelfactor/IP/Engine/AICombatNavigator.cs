// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1324
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AICombatNavigator : MonoBehaviour
    {
        // ---- Fields ----
        private AICombatNavigationMode navigationMode; // 0x18
        private float lastTimeCachedWeapons; // 0x1C
        private bool hasRearFacingTurrets; // 0x20
        private Nullable<int> strongestShieldIndex; // 0x24
        private Vector3 maintainDistanceVector; // 0x2C
        private float combatVectorMaxSetTime; // 0x38
        private float combatVectorMinSetTime; // 0x3C
        private float nextMaintainDistanceVectorTime; // 0x40
        private NpcPilot npcPilot; // 0x48
        private float timeInLastCombatRun; // 0x50
        private float maxTimeSinceCombatRunLower; // 0x54
        private float maxTimeSinceCombatRunUpper; // 0x58
        private float attackRunRotationYFudgeDegrees; // 0x5C
        private Quaternion avoidRotationYFudge; // 0x60
        private const float strongestShieldConcentration = 0.75;
        private const float maxAvoidRandomAngle = 30;
        private const float minTimeInState = 2;
        private float minDistanceFromTarget; // 0x70
        private float avoidTargetTimeoutDistance; // 0x74
        private const float maxAttackRunRotationFudgeDegrees = 6;
        private const float maintainDistanceMaxDuration = 20;
        private const float closeDistanceMaxFudgeDistance = 145;
        private Vector3 closeDistanceFudgeOffset; // 0x78
        private const float maintainDistanceMinDuration = 4;
        private float maintainDistanceTimeout; // 0x84
        private float avoidTargetTimeoutTime; // 0x88
        private float strongestShieldTimeoutTime; // 0x8C
        private const float strongestShieldMaxDuration = 20;
        private const float strongestShieldMinDuration = 12;
        private float avoidTargetMaxDuration; // 0x90
        private float avoidCooldownTime; // 0x94
        private float attackRunTimeoutTime; // 0x98
        private const float minAttackRunDuration = 5;
        private const float maxAttackRunDuration = 20;
        private const float avoidCooldownDuration = 10;
        private float lastStateChangeTime; // 0x9C
        private float lastStrongestShieldCalculation; // 0xA0
        private float randomSpeedMultiplier; // 0xA4
        private float constantNeedForSpeed; // 0xA8
        private List<TurretComponent> attackRunTurrets; // 0xB0
        private float lastCalculatedAttackRunRotationFudge; // 0xB8
        private float nextRandomizeSpeedTime; // 0xBC

        // ---- Methods ----

        // RVA: 0x1FAC6C8 Offset: 0x1FAC6C8
        private bool get_CanChangeState()
        {
            t1 = UnityEngine.Time.get_time();
            return ((t1 - this.lastStateChangeTime) > ? ? 1 : 0);
        }

        // RVA: 0x1FAC6F4 Offset: 0x1FAC6F4
        public float get_ElapsedSinceLastStateChangeTime()
        {
            t1 = UnityEngine.Time.get_time();
            return x0;
        }

        // RVA: 0x1FAC714 Offset: 0x1FAC714
        public AICombatNavigationMode get_NavigationMode()
        {
            return this.navigationMode;
        }

        // RVA: 0x1FAC71C Offset: 0x1FAC71C
        public void set_NavigationMode(AICombatNavigationMode value)
        {
            if (this.navigationMode == value) goto L_1FAC844;
            this.navigationMode = value;
            if (value > 5) {
                x1 = value;
                x19 = this;
                goto L_1FAC838;
            }
            goto (0x1fac75c + MEM8(0x2b42e2c[value])); // indirect jump / switch
            L_1FAC838:
            t1 = UnityEngine.Time.get_time();
            this.lastStateChangeTime = t1;
            L_1FAC844:
            return;
        }

        // RVA: 0x1FAC918 Offset: 0x1FAC918
        private void CalculateAttackRunRotationFudge()
        {
            t1 = UnityEngine.Time.get_time();
            this.lastCalculatedAttackRunRotationFudge = t1;
            t2 = Pixelfactor.IP.Engine.AICombatNavigator.GetAttackRunRotationYFudge(this);
            this.attackRunRotationYFudgeDegrees = t2;
            return;
        }

        // RVA: 0x1FACA3C Offset: 0x1FACA3C
        public NpcPilot get_NpcPilot()
        {
            return this.npcPilot;
        }

        // RVA: 0x1FACA44 Offset: 0x1FACA44
        public void set_NpcPilot(NpcPilot value)
        {
            this.npcPilot = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1FACA4C Offset: 0x1FACA4C
        public void Init()
        {
            if (this.npcPilot == 0) {
                x0 = this;
                goto L_1FACAB8;
            }
            if (MEM64(this.npcPilot + 0x58) == 0) goto L_1FACAB8;
            this.constantNeedForSpeed = ((((float)((MEM64(MEM64(this.npcPilot + 0x58) + 0x20) - ((((MEM64(MEM64(this.npcPilot + 0x58) + 0x20) * 0x51eb) >> 63) + ((MEM64(MEM64(this.npcPilot + 0x58) + 0x20) * 0x51eb) >> 32)) * 0x64))) / 0x42c80000) * *(0x2B421DC)) + *(0x2ADDD78));
            return;
            L_1FACAB8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1FACABC Offset: 0x1FACABC
        public void Tick()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastTimeCachedWeapons + ?)) {
                x19 = this;
                goto L_1FACAF4;
            }
            t2 = UnityEngine.Time.get_time();
            this.lastTimeCachedWeapons = t2;
            Pixelfactor.IP.Engine.AICombatNavigator.CompileTurretStats(this);
            L_1FACAF4:
            if (this.navigationMode == 0) goto L_1FACB08;
            Pixelfactor.IP.Engine.AICombatNavigator.UpdateNavigationMode(this);
            goto L_1FACB1C;
            L_1FACB08:
            t3 = Pixelfactor.IP.Engine.AICombatNavigator.GetNewNavigationMode(this);
            Pixelfactor.IP.Engine.AICombatNavigator.set_NavigationMode(this, t3);
            L_1FACB1C:
            if (this.npcPilot == 0) goto L_1FACB64;
            if (MEM64(this.npcPilot + 0x18) == 0) goto L_1FACB64;
            if (MEM8(MEM64(this.npcPilot + 0x18) + 0x18) == 0) goto L_1FACB54;
            t4 = UnityEngine.Time.get_time();
            if (t4 <= this.nextRandomizeSpeedTime) goto L_1FACB5C;
            Pixelfactor.IP.Engine.AICombatNavigator.AssignRandomSpeed(this); // tail call
            return;
            L_1FACB54:
            this.randomSpeedMultiplier = 0x3f800000;
            L_1FACB5C:
            return;
            L_1FACB64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FACFBC Offset: 0x1FACFBC
        private void AssignRandomSpeed()
        {
            t1 = UnityEngine.Random.get_value();
            if (t1 <= *(0x2ADE7A0)) {
                f0 = t1;
                x19 = this;
                goto L_1FACFFC;
            }
            this.randomSpeedMultiplier = 0;
            t2 = UnityEngine.Time.get_time();
            f8 = t2;
            goto L_1FAD054;
            L_1FACFFC:
            if (f0 <= *(0x2B42588)) goto L_1FAD02C;
            this.randomSpeedMultiplier = 0x3f800000;
            t3 = UnityEngine.Time.get_time();
            f8 = t3;
            goto L_1FAD054;
            L_1FAD02C:
            t4 = UnityEngine.Random.Range(0, x1);
            this.randomSpeedMultiplier = t4;
            t5 = UnityEngine.Time.get_time();
            f8 = t5;
            L_1FAD054:
            t6 = UnityEngine.Random.Range(0, x1);
            this.nextRandomizeSpeedTime = (f8 + t6);
            return;
        }

        // RVA: 0x1FACE54 Offset: 0x1FACE54
        private AICombatNavigationMode GetNewNavigationMode()
        {
            if ((*(0x3B0B180) & 1) != 0) {
                x19 = this;
                goto L_1FACE94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            *(0x3B0B180) = 1;
            L_1FACE94:
            t1 = Pixelfactor.IP.Engine.AICombatNavigator.IsTooFarAwayFromTarget(this);
            if ((t1 & 1) == 0) goto L_1FACEA8;
            x0 = 2;
            goto L_1FACF38;
            L_1FACEA8:
            t2 = Pixelfactor.IP.Engine.AICombatNavigator.ShouldAvoidTarget(this);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FACEBC;
            }
            x0 = 4;
            goto L_1FACF38;
            L_1FACEBC:
            if (this.npcPilot == 0) goto L_1FACFB8;
            if (MEM8(this.npcPilot + 0x120) == 0) goto L_1FACF4C;
            L_1FACECC:
            if (this.npcPilot == 0) goto L_1FACFB8;
            if (MEM8(this.npcPilot + 0x120) != 0) goto L_1FACF0C;
            t3 = UnityEngine.Random.get_value();
            if (this.npcPilot == 0) goto L_1FACFB8;
            if (MEM64(this.npcPilot + 0x58) == 0) goto L_1FACFB8;
            if (t3 <= (MEM32(MEM64(this.npcPilot + 0x58) + 0x98) * *(0x2B42E10))) goto L_1FACF34;
            L_1FACF0C:
            t4 = Pixelfactor.IP.Engine.AICombatNavigator.TryGetStrongestShieldIndex(this);
            this.strongestShieldIndex = t4;
            t5 = UnityEngine.Time.get_time();
            this.lastStrongestShieldCalculation = t5;
            if (this.strongestShieldIndex == 0) goto L_1FACF34;
            x0 = 5;
            goto L_1FACF38;
            L_1FACF34:
            x0 = 1;
            L_1FACF38:
            return x0;
            L_1FACF4C:
            if (this.attackRunTurrets == 0) goto L_1FACFB8;
            if (MEM32(this.attackRunTurrets + 0x18) < 1) goto L_1FACECC;
            t6 = Pixelfactor.IP.Engine.AICombatNavigator.GetAttackRunNeed(this);
            t7 = UnityEngine.Time.get_time();
            if (t7 <= (this.timeInLastCombatRun + (this.maxTimeSinceCombatRunUpper + ((this.maxTimeSinceCombatRunLower - this.maxTimeSinceCombatRunUpper) * (t6 >= 0 ? min(t6, ?) : 0))))) goto L_1FACECC;
            t8 = Pixelfactor.IP.Engine.AICombatNavigator.AnyAttackRunTurretIsCharged(this);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FACECC;
            }
            x0 = 3;
            goto L_1FACF38;
            L_1FACFB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAC850 Offset: 0x1FAC850
        private void UpdateCloseDistanceFudge()
        {
            t1 = UnityEngine.Random.get_value();
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            this.closeDistanceFudgeOffset = (f0 * ((t1 * 0x43110000) + ?));
            MEM64(this + 0x80) = (f1 * ((t1 * 0x43110000) + ?));
            MEM32(this + 0x80) = (f2 * ((t1 * 0x43110000) + ?));
            return;
        }

        // RVA: 0x1FAD518 Offset: 0x1FAD518
        private bool IsHeadingTowardsTarget()
        {
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_1FAD6AC;
            }
            t1 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this.npcPilot);
            if (this.npcPilot == 0) {
                x0 = t1;
                goto L_1FAD6AC;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_1FAD6AC;
            }
            t2 = Pixelfactor.IP.Engine.Sector.ToWorldPosition(t1, 0);
            if (this.npcPilot == 0) {
                x0 = t2;
                goto L_1FAD6AC;
            }
            if (MEM64(this.npcPilot + 0x20) == 0) {
                x0 = MEM64(this.npcPilot + 0x20);
                goto L_1FAD6AC;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this.npcPilot + 0x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FAD6AC;
            }
            UnityEngine.Transform.InverseTransformPoint(t3, 0);
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FAD5C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1FAD5C0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1FAD5D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FAD5D8:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= *(0x2ADDC54)) {
                x19 = &slot(typeof(UnityEngine.Vector3));
                goto L_1FAD618;
            }
            f10 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f8 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f9 = (f9 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            x19 = &slot(typeof(UnityEngine.Vector3));
            goto L_1FAD648;
            L_1FAD618:
            if (*(0x3B0666F) != 0) goto L_1FAD638;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FAD638:
            f10 = MEM32(MEM64(MEM64(x19) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(MEM64(x19) + 0xB8));
            f9 = MEM32(MEM64(MEM64(x19) + 0xB8) + 0x4);
            L_1FAD648:
            if (*(0x3B0666E) != 0) goto L_1FAD668;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            L_1FAD668:
            return (((f10 * MEM32(MEM64(MEM64(x19) + 0xB8) + 0x50)) + ((f8 * MEM32(MEM64(MEM64(x19) + 0xB8) + 0x48)) + (f9 * MEM32(MEM64(MEM64(x19) + 0xB8) + 0x4C)))) > ? ? 1 : 0);
            L_1FAD6AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD300 Offset: 0x1FAD300
        private Nullable<int> TryGetStrongestShieldIndex()
        {
            if ((*(0x3B0B181) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FAD360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B181) = 1;
            L_1FAD360:
            if (this.npcPilot == 0) goto L_1FAD514;
            if (MEM64(this.npcPilot + 0x20) == 0) goto L_1FAD514;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.npcPilot + 0x20) + 0x158);
                goto L_1FAD38C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.npcPilot + 0x20) + 0x158);
            L_1FAD38C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FAD4E4;
            if (x20 == 0) {
                x0 = t1;
                goto L_1FAD514;
            }
            f10 = 0x7f7fffff;
            f11 = -0x800001;
            f12 = -0x800001;
            f13 = ?;
            f14 = ?;
            f15 = -0x800001;
            x19 = -1;
            x21 = 0;
            x22 = &slot(methodof(System.Nullable<int>..ctor()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FAD3DC:
            t2 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPointNormalized(x20, x21);
            t3 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPoints(x20, x21);
            local_c = t3;
            f8 = t2;
            f9 = 0;
            x24 = -1;
            L_1FAD40C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FAD41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FAD41C:
            t4 = Pixelfactor.IP.Engine.EngineASX.WrapShieldIndex((x21 + x24));
            t5 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPointNormalized(x20, t4);
            if ((x24 + 1) != 2) {
                f9 = (f9 + ((x24 == 0 ? f14 : f13) * t5));
                x24 = (x24 + 1);
                goto L_1FAD40C;
            }
            if ((x21 + 1) != 6) {
                f10 = (f8 < 0 ? f8 : f10);
                f11 = (f8 > f11 ? f8 : f11);
                f12 = (((f9 + ((x24 == 0 ? f14 : f13) * t5)) / ?) > f12 ? ((f9 + ((x24 == 0 ? f14 : f13) * t5)) / ?) : f12);
                f15 = (t3 > f15 ? t3 : f15);
                x19 = (((f9 + ((x24 == 0 ? f14 : f13) * t5)) / ?) > f12 ? x21 : x19);
                x21 = (x21 + 1);
                goto L_1FAD3DC;
            }
            if (((f8 > f11 ? f8 : f11) - (f8 < 0 ? f8 : f10)) <= *(0x2ADDD88)) goto L_1FAD4E4;
            if ((f8 > f11 ? f8 : f11) <= *(0x2ADDD88)) goto L_1FAD4E4;
            if ((t3 > f15 ? t3 : f15) <= ?) goto L_1FAD4E4;
            if ((f8 < 0 ? f8 : f10) >= 0) goto L_1FAD4E4;
            local_58 = 0;
            System.Nullable<int>.ctor((sp + 0x58), (((f9 + ((x24 == 0 ? f14 : f13) * t5)) / ?) > f12 ? x21 : x19));
            x0 = 0;
            goto L_1FAD4EC;
            L_1FAD4E4:
            local_58 = 0;
            x0 = 0;
            L_1FAD4EC:
            return x0;
            L_1FAD514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD764 Offset: 0x1FAD764
        private float get_MaxAttackDistanceThreshold()
        {
            if (this.npcPilot == 0) {
                x0 = this;
                goto L_1FAD7BC;
            }
            if (MEM64(this.npcPilot + 0x20) == 0) goto L_1FAD7BC;
            if (MEM32(MEM64(this.npcPilot + 0x20) + 0x88) < 1) {
                x8 = this.npcPilot;
                goto L_1FAD794;
            }
            f0 = *(0x2B42320);
            x8 = (MEM64(this.npcPilot + 0x20) + 0x80);
            goto L_1FAD7AC;
            L_1FAD794:
            if (MEM64(x8 + 0x18) == 0) goto L_1FAD7BC;
            if (MEM64(MEM64(x8 + 0x18) + 0xE0) == 0) goto L_1FAD7BC;
            f0 = ?;
            x8 = (MEM64(MEM64(x8 + 0x18) + 0xE0) + 0x60);
            L_1FAD7AC:
            return this;
            L_1FAD7BC:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1FAD7C0 Offset: 0x1FAD7C0
        private float get_MinAttackDistanceThreshold()
        {
            if (this.npcPilot == 0) {
                x0 = this;
                goto L_1FAD824;
            }
            if (MEM64(this.npcPilot + 0x20) == 0) goto L_1FAD824;
            if (MEM32(MEM64(this.npcPilot + 0x20) + 0x88) < 1) {
                x8 = this.npcPilot;
                goto L_1FAD800;
            }
            goto L_1FAD81C;
            L_1FAD800:
            if (MEM64(x8 + 0x18) == 0) goto L_1FAD824;
            if (MEM64(MEM64(x8 + 0x18) + 0xE0) == 0) goto L_1FAD824;
            L_1FAD81C:
            return this;
            L_1FAD824:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1FACB88 Offset: 0x1FACB88
        private void UpdateNavigationMode()
        {
            if ((*(0x3B0B182) & 1) != 0) {
                x19 = this;
                goto L_1FACBB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            *(0x3B0B182) = 1;
            L_1FACBB8:
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastStateChangeTime) <= ?) goto L_1FACC0C;
            if (this.navigationMode == 5) goto L_1FACC0C;
            t2 = Pixelfactor.IP.Engine.AICombatNavigator.IsTooFarAwayFromTarget(this);
            if ((t2 & 1) == 0) goto L_1FACBF4;
            x1 = 2;
            goto L_1FACC04;
            L_1FACBF4:
            t3 = Pixelfactor.IP.Engine.AICombatNavigator.ShouldAvoidTarget(this);
            if ((t3 & 1) == 0) goto L_1FACC0C;
            x1 = 4;
            L_1FACC04:
            Pixelfactor.IP.Engine.AICombatNavigator.set_NavigationMode(this, x1);
            L_1FACC0C:
            if ((this.navigationMode - 1) > 4) goto L_1FACE40;
            goto (0x1facc34 + MEM8(0x2b42e32[(this.navigationMode - 1)])); // indirect jump / switch
            L_1FACE40:
            return;
        }

        // RVA: 0x1FAD0A0 Offset: 0x1FAD0A0
        private bool ShouldAvoidTarget()
        {
            if (this.npcPilot == 0) {
                x0 = this;
                goto L_1FAD0F8;
            }
            if (MEM64(this.npcPilot + 0xE0) == 0) goto L_1FAD0F8;
            if (MEM32(MEM64(this.npcPilot + 0xE0) + 0x18) >= 0) goto L_1FAD0EC;
            t1 = Pixelfactor.IP.Engine.AICombatNavigator.get_CanAvoidTarget(this);
            if ((t1 & 1) == 0) goto L_1FAD0EC;
            t2 = Pixelfactor.IP.Engine.AICombatNavigator.IsHeadingTowardsTarget(this);
            if ((t2 & 1) == 0) goto L_1FAD0EC;
            return Pixelfactor.IP.Engine.AICombatNavigator.IsTooCloseToTarget(this); // tail call
            L_1FAD0EC:
            return 0;
            L_1FAD0F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD158 Offset: 0x1FAD158
        private bool AnyAttackRunTurretIsCharged()
        {
            if ((*(0x3B0B183) & 1) != 0) {
                x19 = this;
                goto L_1FAD1AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B183) = 1;
            L_1FAD1AC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.attackRunTurrets == 0) {
                x0 = this.attackRunTurrets;
                goto L_1FAD270;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.attackRunTurrets);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1FAD1E0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FAD23C;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1FAD26C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x288))(this, MEM64(MEM64(this) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FAD228;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this) + 0x2A8))(this, MEM64(MEM64(this) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FAD1E0;
            }
            x0 = t4;
            L_1FAD228:
            if (this.minDistanceFromTarget == 0) goto L_1FAD1E0;
            x19 = 1;
            x21 = 5;
            goto L_1FAD244;
            L_1FAD23C:
            x19 = 0;
            x21 = 6;
            L_1FAD244:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FAD250:
            return ((x21 == 5 ? 1 : 0) & x19);
            L_1FAD26C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAD270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAD280;
            L_1FAD280:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FAD2C0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1FAD2C8;
            }
            x19 = 0;
            x21 = 0;
            goto L_1FAD250;
            L_1FAD2C0:
            x20 = 0;
            goto L_1FAD2D4;
            L_1FAD2C8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1FAD2D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FAD2F4;
            _Unwind_Resume(x19);
            L_1FAD2F4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FAD828 Offset: 0x1FAD828
        private bool MinAttackRunDistanceReached()
        {
            if (this.npcPilot == 0) {
                x0 = this;
                goto L_1FAD870;
            }
            if (MEM64(this.npcPilot + 0x48) == 0) {
                x0 = MEM64(this.npcPilot + 0x48);
                goto L_1FAD870;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this.npcPilot + 0x48));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FAD870;
            }
            if (MEM64(t1 + 0x2B8) == 0) {
                x0 = t1;
                goto L_1FAD870;
            }
            return (MEM32(this.npcPilot + 0x108) < 0 ? 1 : 0);
            L_1FAD870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD874 Offset: 0x1FAD874
        private bool get_CanAvoidTarget()
        {
            if ((*(0x3B0B184) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FAD8A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B184) = 1;
            L_1FAD8A0:
            if (this.npcPilot == 0) goto L_1FAD900;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.npcPilot + 0xC0);
                goto L_1FAD8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.npcPilot + 0xC0);
            L_1FAD8C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FAD8F0;
            t2 = UnityEngine.Time.get_time();
            x0 = (t2 > this.avoidCooldownTime ? 1 : 0);
            goto L_1FAD8F4;
            L_1FAD8F0:
            x0 = 0;
            L_1FAD8F4:
            return x0;
            L_1FAD900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD904 Offset: 0x1FAD904
        private bool IsTooCloseToTarget()
        {
            if (this.npcPilot == 0) {
                x0 = this;
                goto L_1FAD978;
            }
            if (MEM64(this.npcPilot + 0x18) == 0) goto L_1FAD978;
            if (MEM64(MEM64(this.npcPilot + 0x18) + 0xE0) == 0) {
                x0 = MEM64(MEM64(this.npcPilot + 0x18) + 0xE0);
                goto L_1FAD978;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(MEM64(this.npcPilot + 0x18) + 0xE0));
            if (this.npcPilot == 0) goto L_1FAD978;
            if (MEM64(this.npcPilot + 0xC0) == 0) goto L_1FAD978;
            if (MEM64(MEM64(this.npcPilot + 0xC0) + 0xE0) == 0) {
                x0 = MEM64(MEM64(this.npcPilot + 0xC0) + 0xE0);
                goto L_1FAD978;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(MEM64(this.npcPilot + 0xC0) + 0xE0));
            return (((MEM32(this.npcPilot + 0x108) - t1) - t2) < 0 ? 1 : 0);
            L_1FAD978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD070 Offset: 0x1FAD070
        private bool IsTooFarAwayFromTarget()
        {
            if (this.npcPilot == 0) {
                x0 = this;
                goto L_1FAD09C;
            }
            t1 = Pixelfactor.IP.Engine.AICombatNavigator.get_MaxAttackDistanceThreshold(this);
            return (MEM32(this.npcPilot + 0x108) > t1 ? 1 : 0);
            L_1FAD09C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD97C Offset: 0x1FAD97C
        public void ArrivedAtNavpoint()
        {
            if (this.navigationMode != 1) goto L_1FAD98C;
            Pixelfactor.IP.Engine.AICombatNavigator.AssignNewMaintainDistanceVector(this); // tail call
            return;
            L_1FAD98C:
            return;
        }

        // RVA: 0x1FAD990 Offset: 0x1FAD990
        public Unit get_CombatTarget()
        {
            if (this.npcPilot == 0) {
                x0 = this;
                goto L_1FAD9A8;
            }
            return MEM64(this.npcPilot + 0xC0);
            L_1FAD9A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD9AC Offset: 0x1FAD9AC
        public EngineASX get_Engine()
        {
            if (this.npcPilot == 0) {
                x0 = this;
                goto L_1FAD9C4;
            }
            return MEM64(this.npcPilot + 0x48);
            L_1FAD9C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD9C8 Offset: 0x1FAD9C8
        public bool get_IsAvoidingCombatTarget()
        {
            return (this.navigationMode == 4 ? 1 : 0);
        }

        // RVA: 0x1FAC8A0 Offset: 0x1FAC8A0
        private void AssignNewMaintainDistanceVector()
        {
            t1 = Pixelfactor.IP.Engine.AICombatNavigator.get_MinAttackDistanceThreshold(this);
            t2 = Pixelfactor.IP.Engine.AICombatNavigator.get_MaxAttackDistanceThreshold(this);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            this.maintainDistanceVector = (f0 * (t1 + ((t2 - t1) * ?)));
            MEM64(this + 0x34) = (f1 * (t1 + ((t2 - t1) * ?)));
            MEM32(this + 0x34) = (f2 * (t1 + ((t2 - t1) * ?)));
            t3 = UnityEngine.Time.get_time();
            t4 = UnityEngine.Random.Range(0, x1);
            this.nextMaintainDistanceVectorTime = (t3 + t4);
            return;
        }

        // RVA: 0x1FAC940 Offset: 0x1FAC940
        private float GetAttackRunRotationYFudge()
        {
            if ((*(0x3B0B185) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FAC96C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B185) = 1;
            L_1FAC96C:
            local_8 = 0;
            if (this.npcPilot == 0) goto L_1FACA38;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(this.npcPilot + 0x18);
                goto L_1FAC994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(this.npcPilot + 0x18);
            L_1FAC994:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetStrongestOfForwardShields(x20, (sp + 12));
            if (this.npcPilot == 0) {
                x0 = t1;
                goto L_1FACA38;
            }
            Pixelfactor.IP.Engine.UnitExtensions.GetWeakestOfForwardShield(MEM64(this.npcPilot + 0x18), (sp + 8));
            t2 = UnityEngine.Random.Range(0, x1);
            if (t1 == 0) goto L_1FACA2C;
            if ((local_c < 0 ? local_c : 0) >= 0) goto L_1FACA2C;
            if (local_c <= *(0x2ADDD88)) goto L_1FACA2C;
            if (t1 != 1) {
                f0 = t2;
                x19 = t1;
                goto L_1FACA18;
            }
            goto L_1FACA2C;
            L_1FACA18:
            L_1FACA2C:
            return x0;
            L_1FACA38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD9D8 Offset: 0x1FAD9D8
        public void SetNavPointFromCombat(ref NpcPilotNavpoint navpoint)
        {
            if ((*(0x3B0B186) & 1) != 0) {
                x19 = navpoint;
                x20 = this;
                goto L_1FADA28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B186) = 1;
            L_1FADA28:
            MEM8(navpoint + 0xC) = 0;
            MEM64(navpoint + 0x10) = *(0x2B42DC8);
            if (this.navigationMode > 5) goto L_1FADE90;
            goto (0x1fada5c + MEM8(0x2b42e37[this.navigationMode])); // indirect jump / switch
            L_1FADE90:
            return;
        }

        // RVA: 0x1FAD0FC Offset: 0x1FAD0FC
        public float GetAttackRunNeed()
        {
            if (this.hasRearFacingTurrets == 0) {
                x0 = this;
                goto L_1FAD148;
            }
            t1 = UnityEngine.Random.get_value();
            if (this.npcPilot == 0) goto L_1FAD154;
            if (MEM64(this.npcPilot + 0x58) == 0) goto L_1FAD154;
            if (t1 <= (MEM32(MEM64(this.npcPilot + 0x58) + 0x98) * *(0x2B42320))) goto L_1FAD148;
            return Pixelfactor.IP.Engine.AICombatNavigator.GetMaxForwardShieldNormallized(this); // tail call
            L_1FAD148:
            return x0;
            L_1FAD154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FADF20 Offset: 0x1FADF20
        private float GetMaxForwardShieldNormallized()
        {
            if ((*(0x3B0B187) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FADF5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B187) = 1;
            L_1FADF5C:
            if (this.npcPilot == 0) goto L_1FAE014;
            if (MEM64(this.npcPilot + 0x20) == 0) goto L_1FAE014;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this.npcPilot + 0x20) + 0x158);
                goto L_1FADF88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(this.npcPilot + 0x20) + 0x158);
            L_1FADF88:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FADFF8;
            }
            f8 = -0x800001;
            x20 = -1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FADFB0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FADFC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FADFC0:
            t2 = Pixelfactor.IP.Engine.EngineASX.WrapShieldIndex(x20);
            if (x19 == 0) {
                x0 = t2;
                goto L_1FAE014;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPointNormalized(x19, t2);
            if ((x20 + 1) != 2) {
                f8 = (t3 > f8 ? t3 : f8);
                x20 = (x20 + 1);
                goto L_1FADFB0;
            }
            f8 = (t3 > f8 ? t3 : f8);
            goto L_1FAE000;
            L_1FADFF8:
            f8 = -0x800001;
            L_1FAE000:
            return x0;
            L_1FAE014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAE018 Offset: 0x1FAE018
        public float GetPreferredThrottle()
        {
            if ((*(0x3B0B188) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FAE044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B188) = 1;
            L_1FAE044:
            if (this.npcPilot == 0) goto L_1FAE19C;
            if (MEM8(this.npcPilot + 0x120) == 0) goto L_1FAE090;
            L_1FAE084:
            return x0;
            L_1FAE090:
            if ((this.navigationMode - 1) > 4) goto L_1FAE178;
            goto (0x1fae0b8 + MEM8(0x2b42e3d[(this.navigationMode - 1)])); // indirect jump / switch
            L_1FAE178:
            goto L_1FAE084;
            L_1FAE19C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FACB68 Offset: 0x1FACB68
        public void CacheWeaponStats()
        {
            t1 = UnityEngine.Time.get_time();
            this.lastTimeCachedWeapons = t1;
            Pixelfactor.IP.Engine.AICombatNavigator.CompileTurretStats(this); // tail call
            return;
        }

        // RVA: 0x1FAE1A0 Offset: 0x1FAE1A0
        private void CompileTurretStats()
        {
            if ((*(0x3B0B189) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FAE218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B189) = 1;
            L_1FAE218:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.attackRunTurrets == 0) goto L_1FAE424;
            MEM32(this.attackRunTurrets + 0x18) = 0;
            MEM32(this.attackRunTurrets + 0x1C) = (MEM32(this.attackRunTurrets + 0x1C) + 1);
            if (MEM32(this.attackRunTurrets + 0x18) < 1) {
                x2 = MEM32(this.attackRunTurrets + 0x18);
                goto L_1FAE24C;
            }
            System.Array.Clear(MEM64(this.attackRunTurrets + 0x10), 0, MEM32(this.attackRunTurrets + 0x18));
            L_1FAE24C:
            this.hasRearFacingTurrets = 0;
            if (this.npcPilot == 0) goto L_1FAE424;
            if (MEM64(this.npcPilot + 0x20) == 0) goto L_1FAE424;
            if (MEM64(MEM64(this.npcPilot + 0x20) + 0x178) == 0) {
                x0 = MEM64(MEM64(this.npcPilot + 0x20) + 0x178);
                goto L_1FAE424;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.npcPilot + 0x20) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(typeof(UnityEngine.Vector3));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<TurretComponent>.Add()));
            x25 = 0x3b06000;
            x26 = 1;
            x27 = 0x3b08000;
            L_1FAE2B8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FAE3EC;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_1FAE414;
            }
            if (MEM64(x21 + 0x78) == 0) {
                x0 = t2;
                goto L_1FAE418;
            }
            if (MEM8(MEM64(x21 + 0x78) + 0x9D) == 0) {
                x0 = t2;
                goto L_1FAE2B8;
            }
            if (MEM8(x25 + 0x66E) != 0) goto L_1FAE2F4;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x66E) = x26;
            L_1FAE2F4:
            t3 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsLocalDirectionInFiringArc(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FAE378;
            }
            if (this.attackRunTurrets == 0) {
                x0 = this.attackRunTurrets;
                goto L_1FAE41C;
            }
            MEM32(this.attackRunTurrets + 0x1C) = (MEM32(this.attackRunTurrets + 0x1C) + 1);
            if (MEM64(this.attackRunTurrets + 0x10) == 0) {
                x0 = this.attackRunTurrets;
                goto L_1FAE420;
            }
            if (MEM64(this.attackRunTurrets + 0x18) >= MEM32(MEM64(this.attackRunTurrets + 0x10) + 0x18)) {
                x0 = this.attackRunTurrets;
                x9 = MEM64(x24);
                goto L_1FAE364;
            }
            MEM32(this.attackRunTurrets + 0x18) = (MEM64(this.attackRunTurrets + 0x18) + 1);
            MEM64((MEM64(this.attackRunTurrets + 0x10) + MEM64(this.attackRunTurrets + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(this.attackRunTurrets + 0x10) + MEM64(this.attackRunTurrets + 0x18)) + 0x20), x21);
            goto L_1FAE378;
            L_1FAE364:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1FAE378:
            if (this.hasRearFacingTurrets != 0) goto L_1FAE2B8;
            t4 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x288))(x21, MEM64(MEM64(x21) + 0x290), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_1FAE3B0;
            t5 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2A8))(x21, MEM64(MEM64(x21) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FAE2B8;
            }
            L_1FAE3B0:
            if (MEM8(x27 + 0xF3) != 0) goto L_1FAE3C4;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x27 + 0xF3) = x26;
            L_1FAE3C4:
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsLocalDirectionInFiringArc(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FAE2B8;
            }
            this.hasRearFacingTurrets = x26;
            x0 = t6;
            goto L_1FAE2B8;
            L_1FAE3EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FAE3F8:
            return;
            L_1FAE414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAE418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAE41C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAE420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAE424:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAE450;
            L_1FAE450:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FAE484;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1FAE3F8;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1FAE484:
            x20 = 0;
            goto L_1FAE490;
            L_1FAE490:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FAE4A8;
            _Unwind_Resume(x19);
            L_1FAE4A8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FAE4B4 Offset: 0x1FAE4B4
        public void .ctor()
        {
            if ((*(0x3B0B18A) & 1) != 0) {
                x19 = this;
                goto L_1FAE4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<TurretComponent>));
            *(0x3B0B18A) = 1;
            L_1FAE4F0:
            this.lastTimeCachedWeapons = -0x800001;
            if (*(0x3B0666F) != 0) {
                x20 = 0x3b06000;
                goto L_1FAE518;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = 0x3b06000;
            L_1FAE518:
            this.combatVectorMaxSetTime = *(0x2B42DD0);
            this.maxTimeSinceCombatRunLower = *(0x2B42DD8);
            this.maintainDistanceVector = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x34) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (*(0x3B06670) == 0) {
                x21 = &slot(typeof(UnityEngine.Vector3));
                x22 = 0x3b06000;
                goto L_1FAE564;
            }
            x21 = &slot(typeof(UnityEngine.Vector3));
            x8 = 0;
            goto L_1FAE584;
            L_1FAE564:
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            MEM8(x22 + 0x670) = 1;
            x8 = (MEM8(x20 + 0x66F) == 0 ? 1 : 0);
            L_1FAE584:
            this.minDistanceFromTarget = *(0x2B42DE0);
            this.avoidRotationYFudge = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            if (x8 == 0) {
                x22 = &slot(typeof(System.Collections.Generic.List<TurretComponent>));
                goto L_1FAE5C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x20 + 0x66F) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<TurretComponent>));
            L_1FAE5C8:
            this.avoidTargetMaxDuration = 0x41200000;
            this.randomSpeedMultiplier = ?;
            this.closeDistanceFudgeOffset = MEM64(MEM64(MEM64(x21) + 0xB8));
            MEM32(this + 0x80) = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FAE63C;
            System.Collections.Generic.List<object>.ctor(x0, 6);
            this.attackRunTurrets = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB0), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FAE63C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
