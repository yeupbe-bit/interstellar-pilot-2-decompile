// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1173
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DestructableUnit : MonoBehaviour
    {
        // ---- Fields ----
        public bool AllowDestruction; // 0x18
        private Unit unit; // 0x20
        private float totalDamageReceived; // 0x28
        public bool IsInvulnerable; // 0x2C
        private bool isDestroyed; // 0x2D
        private DestructableUnit.DamagedHandler Damaged; // 0x30
        private float currentHealth; // 0x38
        public float MaxHealth; // 0x3C

        // ---- Methods ----

        // RVA: 0x1F38AA8 Offset: 0x1F38AA8
        public void add_Damaged(DestructableUnit.DamagedHandler value)
        {
            if ((*(0x3B0ACA3) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F38ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler));
            *(0x3B0ACA3) = 1;
            L_1F38ADC:
            x20 = (this + 0x30);
            x21 = this.Damaged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler));
            L_1F38AE8:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F38B10;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F38B3C;
            }
            x8 = t1;
            L_1F38B10:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F38AE8;
            }
            return;
            L_1F38B3C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F38B44 Offset: 0x1F38B44
        public void remove_Damaged(DestructableUnit.DamagedHandler value)
        {
            if ((*(0x3B0ACA4) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F38B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler));
            *(0x3B0ACA4) = 1;
            L_1F38B78:
            x20 = (this + 0x30);
            x21 = this.Damaged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler));
            L_1F38B84:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F38BAC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F38BD8;
            }
            x8 = t1;
            L_1F38BAC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F38B84;
            }
            return;
            L_1F38BD8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F38BE0 Offset: 0x1F38BE0
        public void Init(Unit unit)
        {
            this.unit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x20), unit); // tail call
            return;
        }

        // RVA: 0x1F38BE8 Offset: 0x1F38BE8
        public UnitDamageInfo ApplyDamage(Vector3 sourceWorldPosition, Faction sourceFaction, Unit sourceUnit, DamageDirectType damageDirectType, DamageType damageType)
        {
            if (this.unit == 0) {
                x0 = this.unit;
                x1 = sourceWorldPosition;
                x2 = sourceFaction;
                x3 = sourceUnit;
                x4 = damageDirectType;
                x5 = damageType;
                goto L_1F38C90;
            }
            t1 = Pixelfactor.IP.Engine.Unit.GetShieldIndex(this.unit, sourceWorldPosition);
            t2 = Pixelfactor.IP.Engine.DestructableUnit.ApplyDamage(this, sourceWorldPosition, sourceFaction, damageDirectType, sourceUnit, t1, x6);
            MEM64(x8 + 0x10) = local_18;
            MEM64(x8) = local_8;
            return t2;
            L_1F38C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F38D44 Offset: 0x1F38D44
        public UnitDamageInfo ApplyDamage(Vector3 sourceWorldPosition, Faction sourceFaction, Unit sourceUnit, DamageType damageType, DamageDirectType damageDirectType, int shieldIndex)
        {
            local_30 = f0;
            local_38 = f1;
            local_38 = f2;
            if ((*(0x3B0ACA5) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f9 = f2;
                x1 = sourceWorldPosition;
                x19 = x8;
                x2 = sourceFaction;
                x20 = sourceWorldPosition;
                x21 = sourceFaction;
                x22 = this;
                x23 = damageType;
                x24 = sourceUnit;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x26 = damageDirectType;
                x3 = sourceUnit;
                x4 = damageType;
                x5 = damageDirectType;
                x6 = shieldIndex;
                goto L_1F38DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACA5) = 1;
            f10 = f1;
            f11 = f0;
            f9 = f2;
            x19 = x8;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F38DD8:
            local_14 = 0;
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F38DF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F38DF4:
            if (*(0x3B067FB) != 0) goto L_1F38E14;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F38E14:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F38E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F38E28:
            if (this.isDestroyed != 0) goto L_1F39088;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x27 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F38E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x27 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F38E54:
            t1 = UnityEngine.Object.op_Inequality(x27, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F39088;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F39470;
            }
            if (sourceUnit == 0) {
                x0 = t1;
                goto L_1F39470;
            }
            if (x27 == 0) {
                x0 = t1;
                goto L_1F39470;
            }
            local_0 = MEM64(this.unit + 0x88);
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(x27);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F39470;
            }
            if (MEM64(t2 + 0xA0) == 0) {
                x0 = t2;
                goto L_1F39470;
            }
            Pixelfactor.IP.Engine.EngineASX.HandleUnitAttacked(x27, this.unit, sourceWorldPosition, sourceFaction, damageType, 0);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F39470;
            }
            local_8 = sourceUnit;
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = this.unit;
                goto L_1F39470;
            }
            if (MEM32(MEM64(this.unit + 0xE0) + 0xE0) != 0x80) {
                f8 = (MEM32(sourceUnit + 0x10) * MEM32(MEM64(t2 + 0xA0) + 0x6C));
                x0 = this.unit;
                x24 = sourceFaction;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x28 = 0x3b07000;
                goto L_1F38F00;
            }
            f8 = (MEM32(sourceUnit + 0x10) * MEM32(MEM64(t2 + 0xA0) + 0x6C));
            x0 = this.unit;
            x21 = damageDirectType;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = damageType;
            x28 = 0x3b07000;
            goto L_1F39008;
            L_1F38F00:
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x0);
            if ((t3 & 1) == 0) goto L_1F38F6C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F38F18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F38F18:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F38F34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            L_1F38F34:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F38F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F38F48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F39470;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x248) == 0) goto L_1F39470;
            f8 = (f8 * MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x248) + 0x20));
            x21 = damageType;
            goto L_1F38F70;
            L_1F38F6C:
            L_1F38F70:
            if (MEM32(local_b0 + 0xE0) != 0) goto L_1F38F84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_1F38F84:
            t4 = UnityEngine.Object.op_Inequality(sourceFaction, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F39008;
            }
            if (sourceFaction == 0) {
                x0 = t4;
                goto L_1F39470;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(sourceFaction);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F39008;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F38FBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F38FBC:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F38FD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            L_1F38FD8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F38FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F38FEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F39470;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x248) == 0) goto L_1F39470;
            f8 = (f8 * MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x248) + 0x24));
            L_1F39008:
            local_20 = 0;
            if (this.unit == 0) goto L_1F39470;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = x28;
                x28 = MEM64(this.unit + 0x78);
                goto L_1F3902C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = x28;
            x28 = MEM64(this.unit + 0x78);
            L_1F3902C:
            t6 = UnityEngine.Object.op_Inequality(x28, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                x21 = sourceFaction;
                x23 = damageType;
                x28 = x23;
                goto L_1F39074;
            }
            if (this.unit == 0) {
                x0 = t6;
                goto L_1F39470;
            }
            if (MEM64(this.unit + 0x78) == 0) {
                x0 = MEM64(this.unit + 0x78);
                goto L_1F39470;
            }
            Pixelfactor.IP.Engine.Asteroid.RegisterDamageWithYield(MEM64(this.unit + 0x78), (sp + 0x30), sourceFaction, x3);
            x28 = x23;
            L_1F39074:
            this.totalDamageReceived = (f8 + this.totalDamageReceived);
            if (this.IsInvulnerable == 0) goto L_1F390C0;
            L_1F39088:
            MEM64(x19 + 0x10) = 0;
            MEM64(x19) = 0;
            return x0;
            L_1F390C0:
            if (f8 <= 0) goto L_1F39088;
            if (this.isDestroyed != 0) goto L_1F39088;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F390E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F390E0:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F390FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            L_1F390FC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F39110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F39110:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F39470;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F39470;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F39470;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x45) == 0) goto L_1F39164;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F39470;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(this.unit);
            if ((t7 & 1) == 0) goto L_1F39164;
            if (this.unit == 0) {
                x0 = t7;
                goto L_1F39470;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = t7;
                goto L_1F39470;
            }
            if (MEM64(MEM64(this.unit + 0x88) + 0xD8) == 0) {
                x0 = MEM64(MEM64(this.unit + 0x88) + 0xD8);
                goto L_1F39470;
            }
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.StartDecloak(MEM64(MEM64(this.unit + 0x88) + 0xD8));
            L_1F39164:
            local_14 = f8;
            if (MEM32(local_b0 + 0xE0) != 0) goto L_1F39178;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_1F39178:
            t8 = UnityEngine.Object.op_Inequality(MEM64(this.unit + 0x88), 0);
            if ((t8 & 1) == 0) goto L_1F39288;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F3919C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F3919C:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F391B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            L_1F391B8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F391CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F391CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F39470;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F39470;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F39470;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x22) == 0) goto L_1F39288;
            if (MEM32(sourceFaction + 0x18) == 1) goto L_1F39288;
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = MEM64(this.unit + 0x88);
                goto L_1F39470;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponentHolder.get_ShieldEnabled(MEM64(this.unit + 0x88));
            if ((t9 & 1) == 0) goto L_1F39288;
            Pixelfactor.IP.Engine.UnitComponentHolder.DamageShields(MEM64(this.unit + 0x88), damageType, MEM32(sourceFaction + 0x18), (sp + 0x18), (sp + 0x14), 0);
            if (((damageType >> 31) & 1) != 0) goto L_1F39288;
            if (MEM64(MEM64(this.unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(this.unit + 0x88) + 0x158);
                goto L_1F39470;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDepleted(MEM64(MEM64(this.unit + 0x88) + 0x158), damageType);
            if (0 <= 0) goto L_1F39288;
            if ((t10 & 1) != 0) goto L_1F39288;
            if (this.unit == 0) {
                x0 = t10;
                goto L_1F39470;
            }
            if (MEM8(this.unit + 0xB1) == 0) goto L_1F39288;
            Pixelfactor.IP.Engine.DestructableUnit.CreateShieldHitEffectIfNeeded(this, x27, (sp + 0x18), x3);
            L_1F39288:
            if (MEM32(local_b0 + 0xE0) != 0) goto L_1F39298;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_1F39298:
            t11 = UnityEngine.Object.op_Inequality(x27, 0);
            if ((t11 & 1) == 0) {
                x26 = 0;
                goto L_1F392BC;
            }
            if (x27 == 0) {
                x0 = t11;
                goto L_1F39470;
            }
            x26 = MEM64(x27 + 0x140);
            L_1F392BC:
            if (f9 <= 0) goto L_1F393B8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F392D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F392D8:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F392F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            L_1F392F4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F39308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F39308:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F39470;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F39470;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F39470;
            local_14 = (f9 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x70));
            if (this.AllowDestruction == 0) goto L_1F39398;
            if ((this.currentHealth - (f9 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x70))) > 0) goto L_1F39398;
            if (this.unit == 0) goto L_1F39470;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x27 = MEM64(this.unit + 0x88);
                goto L_1F39364;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x27 = MEM64(this.unit + 0x88);
            L_1F39364:
            t12 = UnityEngine.Object.op_Inequality(x27, 0);
            if ((t12 & 1) == 0) goto L_1F39398;
            if (this.unit == 0) {
                x0 = t12;
                goto L_1F39470;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = MEM64(this.unit + 0x88);
                goto L_1F39470;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.OnAboutToBeDestroyed(MEM64(this.unit + 0x88), sourceFaction);
            L_1F39398:
            Pixelfactor.IP.Engine.DestructableUnit.ApplyHullDamage(this, sourceWorldPosition, sourceFaction, damageType, x27, x5, x6);
            L_1F393B8:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = this.unit;
                goto L_1F393CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = this.unit;
            L_1F393CC:
            t13 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1F39444;
            }
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F39470;
            }
            t14 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.unit);
            if ((t14 & 1) != 0) {
                x0 = t14;
                goto L_1F39444;
            }
            if (this.unit == 0) {
                x0 = t14;
                goto L_1F39470;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = MEM64(this.unit + 0x88);
                goto L_1F3940C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = MEM64(this.unit + 0x88);
            L_1F3940C:
            t15 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1F39444;
            }
            if (x27 == 0) {
                x0 = t15;
                goto L_1F39470;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.OnUnitDamagedButNotDestroyed(x27, (sp + 0x18), sourceFaction, sourceWorldPosition, x26, 0);
            L_1F39444:
            if (this.Damaged == 0) goto L_1F39088;
            t16 = INDIRECT_CALL(MEM64(this.Damaged + 0x18))(MEM64(this.Damaged + 0x40), this, sourceFaction, sourceWorldPosition, MEM64(this.Damaged + 0x28), x5, x6, x7);
            x0 = t16;
            goto L_1F39088;
            L_1F39470:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F39698 Offset: 0x1F39698
        private void ApplyHullDamage(Faction sourceFaction, Unit sourceUnit, DamageDirectType damageDirectType, UnitComponentHolder components, float hullDamage, float componentDamageMultiplier = 1)
        {
            if ((*(0x3B0ACA6) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = sourceFaction;
                x19 = this;
                x2 = sourceUnit;
                x20 = damageDirectType;
                x21 = sourceUnit;
                x22 = sourceFaction;
                x23 = components;
                x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x3 = damageDirectType;
                x4 = components;
                x5 = hullDamage;
                x6 = componentDamageMultiplier;
                goto L_1F3972C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Decreasing heatlh by {1}" /* string literal */);
            *(0x3B0ACA6) = 1;
            f8 = f1;
            f9 = f0;
            x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F3972C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F3973C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F3973C:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1F397B4;
            }
            local_c = f9;
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("{0}: Decreasing heatlh by {1}" /* string literal */, this, x0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x24 = t2;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1F397A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x24 = t2;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F397A0:
            Pixelfactor.IP.LogWrapper.Log(x24, this, 3);
            L_1F397B4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f10 = (this.currentHealth > f9 ? f9 : this.currentHealth);
                goto L_1F397D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f10 = (this.currentHealth > f9 ? f9 : this.currentHealth);
            L_1F397D0:
            t3 = UnityEngine.Object.op_Inequality(components, 0);
            if ((t3 & 1) == 0) goto L_1F39854;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F397FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F397FC:
            if (*(0x3B067FB) != 0) goto L_1F3981C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3981C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F39830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F39830:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F398B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1A0);
                goto L_1F398B4;
            }
            Pixelfactor.IP.Engine.CargoLeakage.CargoLeakageController.LeakCargo(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1A0), this.unit, 0);
            L_1F39854:
            Pixelfactor.IP.Engine.DestructableUnit.ApplyHullDamageAndKillWhenDestroyed(this, sourceFaction, sourceUnit, damageDirectType, x4, x5);
            if (this.unit == 0) goto L_1F398B4;
            if (MEM8(this.unit + 0xB1) == 0) goto L_1F39890;
            if (this.isDestroyed != 0) goto L_1F39890;
            Pixelfactor.IP.Engine.DestructableUnit.PlayHullHitAudio(this);
            L_1F39890:
            return;
            L_1F398B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F398B8 Offset: 0x1F398B8
        public void ApplyHullDamageAndKillWhenDestroyed(float baseDamage, Faction sourceFaction, Unit sourceUnit, DamageDirectType damageDirectType, float componentDamageMultiplier = 1)
        {
            if ((*(0x3B0ACA7) & 1) != 0) {
                f8 = f0;
                f9 = f1;
                x19 = baseDamage;
                x20 = this;
                x21 = sourceUnit;
                x22 = sourceFaction;
                x4 = damageDirectType;
                x5 = componentDamageMultiplier;
                goto L_1F39914;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACA7) = 1;
            f8 = f0;
            f9 = f1;
            L_1F39914:
            this.currentHealth = (this.currentHealth - f8);
            Pixelfactor.IP.Engine.DestructableUnit.KillUnitWhenDestroyedRecursive(this, baseDamage, sourceFaction, sourceUnit);
            if (this.isDestroyed != 0) goto L_1F39AF0;
            if (this.unit == 0) goto L_1F39B0C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = this.currentHealth;
                x23 = MEM64(this.unit + 0x88);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F39960;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = this.currentHealth;
            x23 = MEM64(this.unit + 0x88);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F39960:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F3998C;
            }
            if (x23 == 0) {
                x0 = t1;
                goto L_1F39B0C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.ApplyHullDamageToComponents(x23, 0, x2);
            L_1F3998C:
            if (this.unit == 0) goto L_1F39B0C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(this.unit + 0x70);
                goto L_1F399A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(this.unit + 0x70);
            L_1F399A8:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_1F399E4;
            if (x23 == 0) {
                x0 = t2;
                goto L_1F39B0C;
            }
            if (MEM32(x23 + 0x64) >= 0) goto L_1F399E4;
            Pixelfactor.IP.Engine.ActiveUnit.CreateDamageParticles(x23, 0);
            L_1F399E4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F399FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F399FC:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1F39A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1F39A1C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F39A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F39A30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F39B0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x118) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x118);
                goto L_1F39B0C;
            }
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.ConsiderForDitching(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x118), this.unit, baseDamage, sourceFaction, sourceUnit);
            t3 = Pixelfactor.IP.Engine.Core.UnitCaptureModule.CanUnitBeCapturedBy(this.unit, baseDamage);
            if ((t3 & 1) == 0) goto L_1F39AF0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F39A80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F39A80:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1F39A9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1F39A9C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F39AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F39AB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F39B0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x110) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x110);
                goto L_1F39B0C;
            }
            Pixelfactor.IP.Engine.Core.UnitCaptureModule.ConsiderForCapture(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x110), this.unit, baseDamage, 0); // tail call
            return;
            L_1F39AF0:
            return;
            L_1F39B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F39C2C Offset: 0x1F39C2C
        private void KillUnitWhenDestroyedRecursive(Faction sourceFaction, Unit sourceUnit, DamageDirectType damageDirectType)
        {
            if ((*(0x3B0ACA8) & 1) != 0) {
                x1 = sourceFaction;
                x19 = damageDirectType;
                x2 = sourceUnit;
                x20 = sourceFaction;
                x21 = sourceUnit;
                x22 = this;
                x3 = damageDirectType;
                goto L_1F39C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Destroying due to zero health..." /* string literal */);
            *(0x3B0ACA8) = 1;
            L_1F39C74:
            if (this.currentHealth > 0) goto L_1F39C8C;
            this.currentHealth = 0;
            if (this.isDestroyed == 0) goto L_1F39C9C;
            L_1F39C8C:
            return;
            L_1F39C9C:
            if (this.AllowDestruction == 0) goto L_1F39D2C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F39CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F39CBC:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_1F39D0C;
            t2 = System.String.Format("{0}: Destroying due to zero health..." /* string literal */, this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = t2;
                goto L_1F39CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = t2;
            L_1F39CF8:
            Pixelfactor.IP.LogWrapper.Log(x23, this, 2);
            L_1F39D0C:
            return Pixelfactor.IP.Engine.DestructableUnit.KillUnitAndChildren(this, sourceUnit, sourceFaction, damageDirectType); // tail call
            L_1F39D2C:
            this.currentHealth = 0x3a83;
            goto L_1F39C8C;
        }

        // RVA: 0x1F39D3C Offset: 0x1F39D3C
        public bool get_AllowInstantDestruction()
        {
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F39D5C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(this.unit);
            return ((-t1) & 1);
            L_1F39D5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F39E68 Offset: 0x1F39E68
        public float get_CurrentHealth()
        {
            return this;
        }

        // RVA: 0x1F39E70 Offset: 0x1F39E70
        public void set_CurrentHealth(float value)
        {
            this.currentHealth = f0;
            return;
        }

        // RVA: 0x1F39E78 Offset: 0x1F39E78
        public void ClampHealth()
        {
            this.currentHealth = (this.currentHealth >= 0 ? (this.currentHealth > this.MaxHealth ? this.MaxHealth : this.currentHealth) : 0);
            return;
        }

        // RVA: 0x1F39E98 Offset: 0x1F39E98
        public float get_HealthNormalized()
        {
            if (this.MaxHealth <= 0) {
                x0 = this;
                goto L_1F39EB0;
            }
            return this;
            L_1F39EB0:
            return this;
        }

        // RVA: 0x1F39EB8 Offset: 0x1F39EB8
        public void set_HealthNormalized(float value)
        {
            this.currentHealth = (this.MaxHealth * f0);
            return;
        }

        // RVA: 0x1F39EC8 Offset: 0x1F39EC8
        public float get_TotalHullDamage()
        {
            return this;
        }

        // RVA: 0x1F39EDC Offset: 0x1F39EDC
        public bool get_IsDestroyed()
        {
            return this.isDestroyed;
        }

        // RVA: 0x1F39EE4 Offset: 0x1F39EE4
        public void set_IsDestroyed(bool value)
        {
            if ((*(0x3B0ACA9) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = (value & 1);
                goto L_1F39F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ACA9) = 1;
            x20 = (value & 1);
            L_1F39F14:
            if (this.isDestroyed == x20) goto L_1F39FA4;
            this.isDestroyed = x20;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F39FB0;
            }
            Pixelfactor.IP.Engine.Unit.RefreshIsValidAndNotDestroyed(this.unit);
            if (this.isDestroyed == 0) goto L_1F39FA4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F39F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F39F50:
            if (*(0x3B067FB) != 0) goto L_1F39F70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F39F70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F39F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F39F84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F39FB0;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterDestroyedUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), this.unit); // tail call
            return;
            L_1F39FA4:
            return;
            L_1F39FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F39FF0 Offset: 0x1F39FF0
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F39B10 Offset: 0x1F39B10
        public void PlayHullHitAudio()
        {
            if ((*(0x3B0ACAA) & 1) != 0) {
                x19 = this;
                goto L_1F39B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACAA) = 1;
            L_1F39B4C:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F39C28;
            }
            t1 = Pixelfactor.IP.Engine.Unit.GetHullHitAudio(this.unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F39B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F39B78:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F39C18;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F39BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F39BA4:
            if (*(0x3B067FB) != 0) goto L_1F39BC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F39BC4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F39BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F39BD8:
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F39C28;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t4;
                goto L_1F39C28;
            }
            return Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(MEM64(MEM64(x0 + 0xB8) + 0x10), x20, 0); // tail call
            L_1F39C18:
            return;
            L_1F39C28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3602C Offset: 0x1F3602C
        public KillData KillUnitAndChildren(Unit attacker, Faction attackerFaction, DamageDirectType damageDirectType)
        {
            if ((*(0x3B0ACAB) & 1) != 0) {
                x1 = attacker;
                x19 = attackerFaction;
                x2 = attackerFaction;
                x20 = attacker;
                x21 = damageDirectType;
                x22 = this;
                x3 = damageDirectType;
                goto L_1F36068;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.KillData));
            *(0x3B0ACAB) = 1;
            L_1F36068:
            if (this.isDestroyed == 0) goto L_1F36078;
            x23 = 0;
            goto L_1F360DC;
            L_1F36078:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Core.Units.KillData));
            if (x0 == 0) goto L_1F360F0;
            Pixelfactor.IP.Engine.Core.Units.KillData.ctor(x0);
            MEM64(x0 + 0x10) = attackerFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), attackerFaction);
            MEM64(x0 + 0x18) = attacker;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), attacker);
            MEM32(x0 + 0x30) = damageDirectType;
            Pixelfactor.IP.Engine.DestructableUnit.KillNestedUnit(this, attacker, attackerFaction, x0);
            Pixelfactor.IP.Engine.Core.Units.KilledUnitHandler.Handle(x0);
            x23 = x0;
            L_1F360DC:
            return x23;
            L_1F360F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3A084 Offset: 0x1F3A084
        public void KillNestedUnit(Unit attacker, Faction attackerFaction, KillData killData)
        {
            if ((*(0x3B0ACAC) & 1) != 0) {
                x1 = attacker;
                x19 = this;
                x2 = attackerFaction;
                x20 = attackerFaction;
                x21 = attacker;
                x22 = killData;
                x3 = killData;
                goto L_1F3A13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<KilledUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Killing " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(": Attacker: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" AttackingFaction: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0ACAC) = 1;
            L_1F3A13C:
            local_30 = f0;
            local_38 = f0;
            local_20 = 0;
            local_28 = 0;
            if (this.isDestroyed != 0) goto L_1F3A750;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1F3A168;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1F3A168:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x28 = &slot(typeof(UnityEngine.Object));
                goto L_1F3A464;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x28 = &slot(typeof(UnityEngine.Object));
                goto L_1F3A18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1F3A18C:
            t2 = UnityEngine.Object.op_Inequality(attacker, 0);
            if ((t2 & 1) == 0) {
                x23 = &slot("[None]" /* string literal */);
                goto L_1F3A1C4;
            }
            if (attacker == 0) {
                x0 = t2;
                goto L_1F3A770;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(attacker) + 0x168))(attacker, MEM64(MEM64(attacker) + 0x170), x2, x3, x4, x5, x6, x7);
            x23 = &slot("[None]" /* string literal */);
            x24 = t3;
            goto L_1F3A1C8;
            L_1F3A1C4:
            x24 = MEM64(x23);
            L_1F3A1C8:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1F3A1D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1F3A1D8:
            t4 = UnityEngine.Object.op_Inequality(attackerFaction, 0);
            if ((t4 & 1) == 0) goto L_1F3A208;
            if (attackerFaction == 0) {
                x0 = t4;
                goto L_1F3A770;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(attackerFaction) + 0x168))(attackerFaction, MEM64(MEM64(attackerFaction) + 0x170), x2, x3, x4, x5, x6, x7);
            x23 = t5;
            goto L_1F3A20C;
            L_1F3A208:
            x23 = MEM64(x23);
            L_1F3A20C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x25 = this.unit;
                x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F3A228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x25 = this.unit;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F3A228:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x25);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = this.unit;
                x26 = &slot(typeof(string[]));
                x27 = ((t6 & 1) == 0 ? (2 + 1) : 2);
                goto L_1F3A260;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = this.unit;
            x26 = &slot(typeof(string[]));
            x27 = ((t6 & 1) == 0 ? (2 + 1) : 2);
            L_1F3A260:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.IsMajorStation(x25);
            il2cpp_helper_0xB0E9F0(MEM64(x26));
            if (x0 == 0) goto L_1F3A770;
            if ("Killing " /* string literal */ == 0) {
                x1 = "Killing " /* string literal */;
                x25 = ((t7 & 1) == 0 ? x27 : (0 + 1));
                x26 = x0;
                goto L_1F3A2C0;
            }
            il2cpp_helper_0xB0EA84("Killing " /* string literal */);
            if (x0 == 0) goto L_1F3A778;
            x1 = "Killing " /* string literal */;
            x25 = ((t7 & 1) == 0 ? x27 : (0 + 1));
            x26 = x0;
            x8 = "Killing " /* string literal */;
            goto L_1F3A2C4;
            L_1F3A2C0:
            x8 = 0;
            L_1F3A2C4:
            if (MEM32(x26 + 0x18) == 0) goto L_1F3A774;
            MEM64(x26 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x26 + 0x20), x1);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F3A770;
            }
            t8 = Pixelfactor.IP.Engine.Unit.GetEditorName(this.unit);
            if (t8 == 0) {
                x0 = t8;
                x27 = t8;
                goto L_1F3A300;
            }
            il2cpp_helper_0xB0EA84(t8);
            if (x0 == 0) goto L_1F3A778;
            x27 = t8;
            L_1F3A300:
            if (MEM32(x26 + 0x18) <= 1) goto L_1F3A774;
            MEM64(x26 + 0x28) = x27;
            IL2CPP_WRITE_BARRIER((x26 + 0x28), x27);
            if (local_b0 == 0) {
                x1 = local_b0;
                goto L_1F3A350;
            }
            il2cpp_helper_0xB0EA84(local_b0);
            if (x0 == 0) goto L_1F3A778;
            x1 = local_b0;
            x8 = local_b0;
            goto L_1F3A354;
            L_1F3A350:
            x8 = 0;
            L_1F3A354:
            if (MEM32(x26 + 0x18) <= 2) goto L_1F3A774;
            MEM64(x26 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x26 + 0x30), x1);
            if (x24 == 0) goto L_1F3A384;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 == 0) goto L_1F3A778;
            L_1F3A384:
            if (MEM32(x26 + 0x18) <= 3) goto L_1F3A774;
            MEM64(x26 + 0x38) = x24;
            IL2CPP_WRITE_BARRIER((x26 + 0x38), x24);
            if (" AttackingFaction: " /* string literal */ == 0) {
                x1 = " AttackingFaction: " /* string literal */;
                goto L_1F3A3D4;
            }
            il2cpp_helper_0xB0EA84(" AttackingFaction: " /* string literal */);
            if (x0 == 0) goto L_1F3A778;
            x1 = " AttackingFaction: " /* string literal */;
            x8 = " AttackingFaction: " /* string literal */;
            goto L_1F3A3D8;
            L_1F3A3D4:
            x8 = 0;
            L_1F3A3D8:
            if (MEM32(x26 + 0x18) <= 4) goto L_1F3A774;
            MEM64(x26 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x26 + 0x40), x1);
            if (x23 == 0) goto L_1F3A408;
            il2cpp_helper_0xB0EA84(x23);
            if (x0 == 0) goto L_1F3A778;
            L_1F3A408:
            if (MEM32(x26 + 0x18) <= 5) goto L_1F3A774;
            MEM64(x26 + 0x48) = x23;
            IL2CPP_WRITE_BARRIER((x26 + 0x48), x23);
            t9 = System.String.Concat(x26);
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x23 = t9;
                goto L_1F3A450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x23 = t9;
            L_1F3A450:
            Pixelfactor.IP.LogWrapper.Log(x23, this, x25);
            L_1F3A464:
            Pixelfactor.IP.Engine.DestructableUnit.set_IsDestroyed(this, 1);
            if (killData == 0) goto L_1F3A770;
            local_30 = f0;
            local_38 = f0;
            if (this.unit == 0) goto L_1F3A770;
            local_40 = MEM64(this.unit + 0xA8);
            IL2CPP_WRITE_BARRIER(((sp + 0x30) + 0x10), MEM64(this.unit + 0xA8));
            if (this.unit == 0) goto L_1F3A770;
            local_38 = MEM64(this.unit + 0xE0);
            IL2CPP_WRITE_BARRIER(((sp + 0x30) | 8), MEM64(this.unit + 0xE0));
            if (this.unit == 0) {
                x1 = this.unit;
                goto L_1F3A770;
            }
            local_48 = this.unit;
            local_30 = MEM32(this.unit + 0xD8);
            IL2CPP_WRITE_BARRIER(((sp + 0x30) + 0x18), this.unit);
            local_0 = MEM32(this.unit + 0xD8);
            local_8 = MEM64(this.unit + 0xE0);
            if (MEM64(killData + 0x28) == 0) goto L_1F3A770;
            local_50 = MEM32(this.unit + 0xD8);
            local_58 = MEM64(this.unit + 0xE0);
            MEM32(MEM64(killData + 0x28) + 0x1C) = (MEM32(MEM64(killData + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(killData + 0x28) + 0x10) == 0) goto L_1F3A770;
            if (MEM64(MEM64(killData + 0x28) + 0x18) >= MEM32(MEM64(MEM64(killData + 0x28) + 0x10) + 0x18)) {
                x23 = MEM64(killData + 0x28);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x9 = methodof(System.Collections.Generic.List<KilledUnit>.Add());
                goto L_1F3A544;
            }
            MEM32(MEM64(killData + 0x28) + 0x18) = (MEM64(MEM64(killData + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(killData + 0x28) + 0x10) + MEM64(MEM64(killData + 0x28) + 0x18)) + 0x20) = MEM32(this.unit + 0xD8);
            MEM64((MEM64(MEM64(killData + 0x28) + 0x10) + MEM64(MEM64(killData + 0x28) + 0x18)) + 0x28) = MEM64(this.unit + 0xE0);
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(killData + 0x28) + 0x10) + MEM64(MEM64(killData + 0x28) + 0x18)) + 0x28), 0);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1F3A564;
            L_1F3A544:
            local_70 = MEM32(this.unit + 0xD8);
            local_78 = MEM64(this.unit + 0xE0);
            System.Collections.Generic.List<KilledUnit>.AddWithResize(x23, (sp + 0x70));
            L_1F3A564:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F3A574;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F3A574:
            if (*(0x3B067FB) != 0) goto L_1F3A594;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3A594:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F3A5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F3A5A8:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3A5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F3A5C4:
            t10 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t10 & 1) == 0) goto L_1F3A5FC;
            if (this.unit == 0) {
                x0 = t10;
                x1 = this.unit;
                goto L_1F3A770;
            }
            if (x23 == 0) {
                x0 = t10;
                x1 = this.unit;
                goto L_1F3A770;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyUnitKilled(x23, this.unit, MEM64(this.unit + 0x20), attacker, attackerFaction);
            L_1F3A5FC:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F3A770;
            }
            Pixelfactor.IP.Engine.Unit.UpdateRigidBodyOnDeath(this.unit);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = MEM64(this.unit + 0x88);
                goto L_1F3A61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = MEM64(this.unit + 0x88);
            L_1F3A61C:
            t11 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1F3A648;
            }
            if (x24 == 0) {
                x0 = t11;
                goto L_1F3A770;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.Kill(x24, attackerFaction, killData);
            L_1F3A648:
            if (this.unit == 0) goto L_1F3A770;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = MEM64(this.unit + 0x70);
                goto L_1F3A664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = MEM64(this.unit + 0x70);
            L_1F3A664:
            t12 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                x24 = 0;
                goto L_1F3A6D4;
            }
            if (x22 == 0) {
                x0 = t12;
                goto L_1F3A770;
            }
            Pixelfactor.IP.Engine.ActiveUnit.OnUnitDestroyed(x22);
            t13 = Pixelfactor.IP.Engine.ActiveUnit.RequestAnimatedExplosion(x22);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t13;
                goto L_1F3A6B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t13;
            L_1F3A6B0:
            t14 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1F3A6D4;
            }
            MEM64(x22 + 0x50) = x24;
            IL2CPP_WRITE_BARRIER((x22 + 0x50), x24);
            x22 = (x22 + 0x50);
            L_1F3A6D4:
            local_20 = attacker;
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x20), attacker);
            local_28 = x24;
            IL2CPP_WRITE_BARRIER(((sp + 0x20) + 8), x24);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F3A770;
            }
            Pixelfactor.IP.Engine.Unit.AwardPlayerWithKilledUnitXp(this.unit, attackerFaction);
            if (x23 == 0) goto L_1F3A770;
            if (MEM64(x23 + 0x6F8) == 0) {
                x0 = MEM64(x23 + 0x6F8);
                goto L_1F3A770;
            }
            Pixelfactor.IP.Engine.MissileLockController.RemoveMissileLocks(MEM64(x23 + 0x6F8), this.unit);
            if (this.unit == 0) {
                x1 = this.unit;
                goto L_1F3A770;
            }
            if (MEM64(this.unit + 0xF8) == 0) goto L_1F3A750;
            t15 = INDIRECT_CALL(MEM64(MEM64(this.unit + 0xF8) + 0x18))(MEM64(MEM64(this.unit + 0xF8) + 0x40), this.unit, ((sp + 0x20) + 8), attacker, MEM64(MEM64(this.unit + 0xF8) + 0x28), x5, x6, x7);
            L_1F3A750:
            return;
            L_1F3A770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F3A774:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F3A778:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F37364 Offset: 0x1F37364
        public bool get_IsHullDamaged()
        {
            if (this.MaxHealth <= 0) goto L_1F37388;
            return ((this.currentHealth / this.MaxHealth) < 0 ? 1 : 0);
            L_1F37388:
            return 0;
        }

        // RVA: 0x1F3ADC0 Offset: 0x1F3ADC0
        public float get_TotalDamageReceived()
        {
            return this;
        }

        // RVA: 0x1F3ADC8 Offset: 0x1F3ADC8
        public void set_TotalDamageReceived(float value)
        {
            this.totalDamageReceived = f0;
            return;
        }

        // RVA: 0x1F3ADD0 Offset: 0x1F3ADD0
        public float get_NormalizedDamage()
        {
            if (this.MaxHealth <= 0) {
                f0 = ?;
                f2 = ?;
                x0 = this;
                goto L_1F3ADEC;
            }
            f0 = ?;
            f2 = (this.currentHealth / this.MaxHealth);
            L_1F3ADEC:
            return this;
        }

        // RVA: 0x1F3ADF4 Offset: 0x1F3ADF4
        public void set_NormalizedDamage(float value)
        {
            this.currentHealth = ((? - f0) * this.MaxHealth);
            return;
        }

        // RVA: 0x1F3AE0C Offset: 0x1F3AE0C
        public int get_HullRepairCost()
        {
            if ((*(0x3B0ACAD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F3AE40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ACAD) = 1;
            L_1F3AE40:
            if (this.unit == 0) goto L_1F3AF9C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = this.currentHealth;
                f9 = this.MaxHealth;
                x20 = MEM64(this.unit + 0xE0);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3AE68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = this.currentHealth;
            f9 = this.MaxHealth;
            x20 = MEM64(this.unit + 0xE0);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3AE68:
            if (*(0x3B067FB) != 0) goto L_1F3AE88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3AE88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F3AE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F3AE9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F3AF9C;
            if (x20 == 0) goto L_1F3AF9C;
            t1 = Pixelfactor.IP.Engine.UnitClass.CalculateHullValue(x0, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440), x2);
            if (*(0x3B06C10) != 0) {
                f8 = MEM32(x20 + 0xB8);
                f9 = (float)(t1);
                goto L_1F3AEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = MEM32(x20 + 0xB8);
            f9 = (float)(t1);
            L_1F3AEE8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_1F3AF04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_1F3AF04:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_1F3AF34;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_1F3AF5C;
            }
            f0 = local_8;
            f1 = ?;
            goto L_1F3AF48;
            L_1F3AF34:
            if (f0 != ?) {
                f1 = ?;
                goto L_1F3AF68;
            }
            f0 = local_8;
            f1 = ?;
            L_1F3AF48:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1F3AF70;
            L_1F3AF5C:
            f0 = ((int)((f8 + f1)));
            goto L_1F3AF70;
            L_1F3AF68:
            f0 = ((int)((f8 + f1)));
            L_1F3AF70:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_1F3AF9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3B08C Offset: 0x1F3B08C
        public bool KillAnonymously()
        {
            if (this.isDestroyed == 0) {
                x0 = this;
                goto L_1F3B0A0;
            }
            x0 = 0;
            goto L_1F3B0B4;
            L_1F3B0A0:
            Pixelfactor.IP.Engine.DestructableUnit.KillUnitAndChildren(x0, 0, 0, 0);
            x0 = 1;
            L_1F3B0B4:
            return x0;
        }

        // RVA: 0x1F3B0BC Offset: 0x1F3B0BC
        public void KillUnitAsPlayer()
        {
            if ((*(0x3B0ACAE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3B0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ACAE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3B0F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F3B104;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F3B104:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F3B124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F3B124:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F3B138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F3B138:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3B1B4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t1;
                goto L_1F3B16C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t1;
            L_1F3B16C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F3B180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F3B180:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F3B1B4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            return Pixelfactor.IP.Engine.DestructableUnit.KillUnitAndChildren(this, t2, x20, 0); // tail call
            L_1F3B1B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3B1B8 Offset: 0x1F3B1B8
        public KillData KillUnitAsFaction(Faction faction)
        {
            return Pixelfactor.IP.Engine.DestructableUnit.KillUnitAndChildren(this, 0, faction, 0); // tail call
        }

        // RVA: 0x1F3B1C8 Offset: 0x1F3B1C8
        public void RestoreHealth()
        {
            if ((*(0x3B0ACAF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F3B1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACAF) = 1;
            L_1F3B1F4:
            if (this.unit == 0) goto L_1F3B25C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x80);
                goto L_1F3B218;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0x80);
            L_1F3B218:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F3B248;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F3B25C;
            }
            if (MEM64(this.unit + 0x80) == 0) {
                x0 = MEM64(this.unit + 0x80);
                goto L_1F3B25C;
            }
            Pixelfactor.IP.Engine.Cargo.SetHealthBasedOnVolume(MEM64(this.unit + 0x80)); // tail call
            return;
            L_1F3B248:
            this.currentHealth = this.MaxHealth;
            return;
            L_1F3B25C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3B260 Offset: 0x1F3B260
        public void Respawn()
        {
            if ((*(0x3B0ACB0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F3B2B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Respawning" /* string literal */);
            *(0x3B0ACB0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F3B2B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F3B2C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F3B2C8:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_1F3B31C;
            t2 = System.String.Format("{0}: Respawning" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F3B30C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t2;
            L_1F3B30C:
            UnityEngine.Debug.Log(x20, this);
            L_1F3B31C:
            Pixelfactor.IP.Engine.DestructableUnit.set_IsDestroyed(this, 0);
            Pixelfactor.IP.Engine.DestructableUnit.RestoreHealth(this);
            if (this.unit == 0) goto L_1F3B3B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x88);
                goto L_1F3B354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0x88);
            L_1F3B354:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F3B388;
            if (x20 == 0) {
                x0 = t3;
                goto L_1F3B3B8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.SetComponentsEnabled(x20, 1);
            Pixelfactor.IP.Engine.UnitComponentHolder.RestoreComponentsHealth(x20);
            L_1F3B388:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F3B3B8;
            }
            Pixelfactor.IP.Engine.Unit.FindParents(this.unit);
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F3B3B8;
            }
            UnityEngine.GameObject.SetActive(t4, 1); // tail call
            return;
            L_1F3B3B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F394FC Offset: 0x1F394FC
        public void CreateShieldHitEffectIfNeeded(Vector3 sourceWorldPosition, EngineASX eng, ref UnitDamageInfo damageInfo)
        {
            if ((*(0x3B0ACB1) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sourceWorldPosition;
                x19 = eng;
                x2 = eng;
                x20 = this;
                x21 = sourceWorldPosition;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = damageInfo;
                goto L_1F3955C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACB1) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3955C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F3956C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F3956C:
            if (*(0x3B067FB) != 0) goto L_1F3958C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3958C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F395A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F395A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F39694;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F39694;
            }
            if (MEM8(t1 + 0x56) == 0) goto L_1F3967C;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F39694;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = t1;
                goto L_1F39694;
            }
            if (MEM64(MEM64(this.unit + 0x70) + 0x30) == 0) {
                x0 = t1;
                goto L_1F39694;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(this.unit + 0x70) + 0x30) + 0x98);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F395F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(MEM64(MEM64(this.unit + 0x70) + 0x30) + 0x98);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F395F4:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F3967C;
            if (sourceWorldPosition == 0) {
                x0 = t2;
                goto L_1F39694;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(sourceWorldPosition + 0x5D8);
                goto L_1F39620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(sourceWorldPosition + 0x5D8);
            L_1F39620:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F3967C;
            if (MEM64(sourceWorldPosition + 0x5D8) == 0) {
                x0 = MEM64(sourceWorldPosition + 0x5D8);
                goto L_1F39694;
            }
            t4 = Pixelfactor.IP.ShieldHitRenderer.RequestShieldHit(MEM64(sourceWorldPosition + 0x5D8), this.unit, 0, x3);
            MEM64(eng) = t4;
            IL2CPP_WRITE_BARRIER(eng, t4); // tail call
            return;
            L_1F3967C:
            return;
            L_1F39694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3B444 Offset: 0x1F3B444
        public void .ctor()
        {
            this.AllowDestruction = 1;
            this.currentHealth = *(0x2B428F8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
