// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1125
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ProjectileClass : MonoBehaviour
    {
        // ---- Fields ----
        public float EffectiveFiringRangeStationery; // 0x18
        public float EffectiveFiringRangeAgainstMobile; // 0x1C
        public bool IsWeapon; // 0x20
        public string Name; // 0x28
        public bool IsConventionalWeapon; // 0x30
        public CargoClass AmmoClass; // 0x38
        public int AmmoRequirement; // 0x40
        public int BurstRounds; // 0x44
        public float BurstTimeBetweenRounds; // 0x48
        public bool CollisionEnabled; // 0x4C
        public bool CreateExplosionWhenExpired; // 0x4D
        public float Damage; // 0x50
        public float DamageFuzziness; // 0x54
        public int DefaultAmmoComplement; // 0x58
        public bool DestroyOnCollide; // 0x5C
        public float DestroyOnCollideDelayTime; // 0x60
        public ExplosionClass ExplosionClass; // 0x68
        public float HomingAquiredTargetThreshold; // 0x70
        public bool HomingCanLoseTarget; // 0x74
        public float HomingLostTargetDotThreshold; // 0x78
        public bool IsHoming; // 0x7C
        public bool IsMine; // 0x7D
        public float MaxMoveRange; // 0x80
        public float MiningDamageMultiplier; // 0x84
        public float MoveSpeed; // 0x88
        public bool ParentExplosionToTarget; // 0x8C
        public GameObject ProjectilePrefab; // 0x90
        public bool RotateTowardsTarget; // 0x98
        public bool SetDamageUsingEnergyCost; // 0x99
        public ShieldDamageType ShieldDamageType; // 0x9C
        public float ThrustPower; // 0xA0
        public float MinThrust; // 0xA4
        public bool TimedDestruction; // 0xA8
        public float TimedExplosionInaccuracy; // 0xAC
        public float TurnRate; // 0xB0
        public bool InheritParentVelocity; // 0xB4
        public float InheritParentVelocityMultiplier; // 0xB8
        public float InaccuracyMultiplier; // 0xBC
        public float MissileIntelligentGuidanceMaxDist; // 0xC0
        public bool MissileIntelligentGuidance; // 0xC4
        public float MinTimeBeforeGuidanceActivation; // 0xC8
        public float MaxTimeBeforeGuidanceActivation; // 0xCC
        public float MaxDuration; // 0xD0

        // ---- Methods ----

        // RVA: 0x1F23AD4 Offset: 0x1F23AD4
        public float GetFuzzyDamage()
        {
            t1 = UnityEngine.Random.get_value();
            return x0;
        }

        // RVA: 0x1F23B24 Offset: 0x1F23B24
        public float GetMissileMaxSpd()
        {
            if ((*(0x3B0ABC9) & 1) != 0) {
                x19 = this;
                goto L_1F23B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Rigidbody>()));
            *(0x3B0ABC9) = 1;
            L_1F23B54:
            if (this.ProjectilePrefab == 0) {
                x0 = this.ProjectilePrefab;
                goto L_1F23BB0;
            }
            t1 = UnityEngine.GameObject.GetComponent<object>(this.ProjectilePrefab);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F23BB0;
            }
            t2 = UnityEngine.Rigidbody.get_drag(t1);
            t3 = UnityEngine.Rigidbody.get_mass(t1);
            return Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.CalculateMaxSpeed(0, x1, x2); // tail call
            L_1F23BB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F23BB4 Offset: 0x1F23BB4
        public float GetDamage(ProjectileTurretClass projectileTurretClass)
        {
            if (this.SetDamageUsingEnergyCost == 0) {
                x0 = this;
                goto L_1F23BD4;
            }
            if (projectileTurretClass == 0) {
                x1 = projectileTurretClass;
                goto L_1F23BE0;
            }
            goto L_1F23BD8;
            L_1F23BD4:
            L_1F23BD8:
            return this;
            L_1F23BE0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F23BE4 Offset: 0x1F23BE4
        public void .ctor()
        {
            this.AmmoRequirement = f0;
            this.InheritParentVelocityMultiplier = ?;
            this.EffectiveFiringRangeStationery = ?;
            this.BurstTimeBetweenRounds = 0x3e4c;
            this.DefaultAmmoComplement = 3;
            this.Damage = *(0x2B42590);
            this.DestroyOnCollideDelayTime = 0x40000000;
            this.MiningDamageMultiplier = *(0x2B42598);
            this.HomingAquiredTargetThreshold = 0x3f000000;
            this.ThrustPower = *(0x2B425A0);
            this.HomingLostTargetDotThreshold = 0x3e800000;
            this.TimedExplosionInaccuracy = *(0x2B425A8);
            this.IsWeapon = 1;
            this.IsConventionalWeapon = 1;
            this.CollisionEnabled = 1;
            this.HomingCanLoseTarget = 1;
            this.MaxMoveRange = 0x43480000;
            this.RotateTowardsTarget = 0x101;
            this.MissileIntelligentGuidanceMaxDist = 0x43480000;
            this.MissileIntelligentGuidance = 1;
            this.MinTimeBeforeGuidanceActivation = *(0x2B42340);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
