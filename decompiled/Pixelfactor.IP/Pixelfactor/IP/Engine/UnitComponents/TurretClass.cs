// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2157
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public abstract class TurretClass : ComponentClass
    {
        // ---- Fields ----
        public bool IsPointDefence; // 0x88
        public float ManualCombatRating; // 0x8C
        public float ManualDamagePerSecond; // 0x90
        public float CalculatedDamagePerSecond; // 0x94
        public float CalculatedCombatRating; // 0x98
        public bool UsesAmmo; // 0x9C
        public bool AIConventionalWeapon; // 0x9D
        public float AiFireProbabilityPower; // 0xA0
        public float AIMaxTimeBeforeFire; // 0xA4
        public float AIMinTimeBeforeFire; // 0xA8
        public float AIPointDefenseEffectiveness; // 0xAC
        public TurretGroups DefaultTurretGroup; // 0xB0
        public float EnergyCost; // 0xB4
        public float EnergyCostPerSecond; // 0xB8
        public float EnergyToDamageConversion; // 0xBC
        public GameObject FireAudioPrefab; // 0xC0
        public GameObject FireChargeAudioPrefab; // 0xC8
        public GameObject FireLoopAudioSource; // 0xD0
        public float FirePrewarmTime; // 0xD8
        public float InaccuracyPower; // 0xDC
        public float MaxFiringRange; // 0xE0
        public float InaccuracyMultiplier; // 0xE4
        public float MinAppliedDamage; // 0xE8
        public float MinFiringRange; // 0xEC
        public bool RequiresTarget; // 0xF0
        public bool RestrictAIUsage; // 0xF1
        public float AutoTurretFireCooldown; // 0xF4
        public ShieldDamageType ShieldDamageType; // 0xF8
        public GameObject TurretPrefab; // 0x100

        // ---- Methods ----

        // RVA: 0x21282D8 Offset: 0x21282D8
        public float get_FireInterval()
        {
            return this;
        }

        // RVA: 0x2126148 Offset: 0x2126148
        public float GetRandomDamageFromEnergyAtFullCharge()
        {
            t1 = UnityEngine.Random.Range(0, x1);
            return x0;
        }

        // RVA: 0x21244D0 Offset: 0x21244D0
        public float GetRandomDamageFromEnergy(float chargedEnergy)
        {
            t1 = UnityEngine.Random.Range(0, chargedEnergy);
            return x0;
        }

        // RVA: 0x21282E8 Offset: 0x21282E8
        public float GetMaxDamageFromEnergyCost()
        {
            return this;
        }

        // RVA: 0x21282F8 Offset: 0x21282F8
        public virtual bool CanFireAt(Unit target)
        {
            return 1;
        }

        // RVA: 0x2128300 Offset: 0x2128300
        public virtual float GetMinFireRequiredEnergy()
        {
            return this;
        }

        // RVA: 0x2128308 Offset: 0x2128308
        protected override ComponentBase createComponent(GameObject target)
        {
            if ((*(0x3B0BDD8) & 1) != 0) {
                x0 = this;
                x1 = target;
                x19 = this;
                x20 = target;
                goto L_2128338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<TurretComponent>()));
            *(0x3B0BDD8) = 1;
            L_2128338:
            if (target == 0) goto L_2128374;
            t1 = UnityEngine.GameObject.AddComponent<object>(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_2128374;
            }
            MEM64(t1 + 0x78) = this;
            IL2CPP_WRITE_BARRIER((t1 + 0x78), this);
            return t1;
            L_2128374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2128378 Offset: 0x2128378
        public bool get_IsMiningLaser()
        {
            if (MEM64(this + 0x38) == 0) {
                x0 = this;
                goto L_2128398;
            }
            return (MEM32(MEM64(this + 0x38) + 0x20) == 11 ? 1 : 0);
            L_2128398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212839C Offset: 0x212839C
        public override bool get_IsWeapon()
        {
            return 1;
        }

        // RVA: 0x212191C Offset: 0x212191C
        protected void .ctor()
        {
            this.ManualCombatRating = ?;
            this.EnergyCost = 0x42c80000;
            this.AiFireProbabilityPower = *(0x2B44E50);
            this.AIConventionalWeapon = 1;
            this.EnergyToDamageConversion = 0x3f800000;
            this.InaccuracyPower = *(0x2B44E60);
            this.RequiresTarget = 1;
            Pixelfactor.IP.Engine.UnitComponents.ComponentClass.ctor(this); // tail call
            return;
        }
    }
}
