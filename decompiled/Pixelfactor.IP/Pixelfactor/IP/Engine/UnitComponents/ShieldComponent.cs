// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2154
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class ShieldComponent : ComponentBase
    {
        // ---- Fields ----
        public const int ForwardShieldIndex = 0;
        private const float restoreShieldsInterval = 0.5;
        private const float timeBetweenShieldUpdates = 3;
        private float[] currentShieldPoints; // 0x50
        private float lastShieldUpdateTime; // 0x58
        public ShieldClass ShieldClass; // 0x60
        private float[] shieldPointRestoreTimes; // 0x68
        private float currentTotalShieldPoints; // 0x70

        // ---- Methods ----

        // RVA: 0x2126D98 Offset: 0x2126D98
        public override ComponentClass get_ComponentClass()
        {
            return this.ShieldClass;
        }

        // RVA: 0x2126DA0 Offset: 0x2126DA0
        public bool get_IsFullyCharged()
        {
            if (this.ShieldClass == 0) {
                x0 = this;
                goto L_2126DC4;
            }
            return (this.currentTotalShieldPoints >= MEM32(this.ShieldClass + 0x9C) ? 1 : 0);
            L_2126DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2126DC8 Offset: 0x2126DC8
        public float GetNormalizedShieldCharge()
        {
            if (this.ShieldClass == 0) {
                x0 = this;
                goto L_2126DE8;
            }
            return this;
            L_2126DE8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2126DEC Offset: 0x2126DEC
        public void SetShieldsPoints(int index, float shieldPoints)
        {
            if (this.currentShieldPoints == 0) {
                x0 = this;
                x1 = index;
                x2 = shieldPoints;
                goto L_2126EB8;
            }
            if (MEM32(this.currentShieldPoints + 0x18) <= index) goto L_2126EBC;
            if (f0 <= 0) {
                f1 = MEM32((this.currentShieldPoints + (int)(index)) + 0x20);
                f2 = 0;
                x19 = this;
                x20 = index;
                x21 = (int)(index);
                x8 = ((this.currentShieldPoints + (int)(index)) + 0x20);
                goto L_2126E60;
            }
            if (this.ShieldClass == 0) goto L_2126EB8;
            if (MEM64(this.ShieldClass + 0x88) == 0) goto L_2126EB8;
            if (MEM32(MEM64(this.ShieldClass + 0x88) + 0x18) <= index) goto L_2126EBC;
            if (MEM32((MEM64(this.ShieldClass + 0x88) + (int)(index)) + 0x20) >= 0) {
                f1 = MEM32((this.currentShieldPoints + (int)(index)) + 0x20);
                f2 = f0;
                x21 = (int)(index);
                x8 = ((this.currentShieldPoints + (int)(index)) + 0x20);
                goto L_2126E60;
            }
            f1 = MEM32((this.currentShieldPoints + (int)(index)) + 0x20);
            f2 = MEM32((MEM64(this.ShieldClass + 0x88) + (int)(index)) + 0x20);
            x21 = (int)(index);
            x8 = ((this.currentShieldPoints + (int)(index)) + 0x20);
            L_2126E60:
            MEM32(x8) = f2;
            if (f1 < 0) goto L_2126EA4;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDepleted(this, index);
            if ((t1 & 1) == 0) goto L_2126EA4;
            t2 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.CalculateShieldRestoreTime(this, index);
            if (this.shieldPointRestoreTimes == 0) goto L_2126EB8;
            if (MEM32(this.shieldPointRestoreTimes + 0x18) <= index) goto L_2126EBC;
            MEM32((this.shieldPointRestoreTimes + x21) + 0x20) = t2;
            L_2126EA4:
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.UpdateCurrentTotalShieldPoints(this); // tail call
            return;
            L_2126EB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2126EBC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x212709C Offset: 0x212709C
        public void DepleteAllShields()
        {
            x19 = this;
            x20 = 0;
            L_21270AC:
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetShieldsPoints(this, x20, x2);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_21270AC;
            }
            return;
        }

        // RVA: 0x21270D4 Offset: 0x21270D4
        public void DepleteShield(int i)
        {
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetShieldsPoints(this, i, x2); // tail call
            return;
        }

        // RVA: 0x21270DC Offset: 0x21270DC
        public float GetShieldPoints(int index)
        {
            if (this.currentShieldPoints == 0) {
                x0 = this;
                x1 = index;
                goto L_2127104;
            }
            if (MEM32(this.currentShieldPoints + 0x18) <= index) goto L_2127108;
            return this;
            L_2127104:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_2127108:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x212710C Offset: 0x212710C
        public void SetNormalizedShieldPoints(int index, float value)
        {
            if (this.ShieldClass == 0) {
                x0 = this;
                x1 = index;
                x2 = value;
                goto L_2127140;
            }
            if (MEM64(this.ShieldClass + 0x88) == 0) goto L_2127140;
            if (MEM32(MEM64(this.ShieldClass + 0x88) + 0x18) <= index) goto L_2127144;
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetShieldsPoints(this, index, value); // tail call
            return;
            L_2127140:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_2127144:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2127148 Offset: 0x2127148
        public void RechargeFull(int index)
        {
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetNormalizedShieldPoints(this, index, x2); // tail call
            return;
        }

        // RVA: 0x2127150 Offset: 0x2127150
        public void RechargeAllFull()
        {
            f8 = ?;
            x19 = this;
            x20 = 0;
            L_2127168:
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetNormalizedShieldPoints(this, x20, x2);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_2127168;
            }
            return;
        }

        // RVA: 0x2127194 Offset: 0x2127194
        public float GetShieldPointNormalized(int index)
        {
            if (this.ShieldClass == 0) {
                x0 = this;
                x1 = index;
                goto L_21271F4;
            }
            if (MEM64(this.ShieldClass + 0x88) == 0) goto L_21271F4;
            if (MEM32(MEM64(this.ShieldClass + 0x88) + 0x18) <= index) goto L_21271F8;
            if (MEM32((MEM64(this.ShieldClass + 0x88) + (int)(index)) + 0x20) <= 0) goto L_21271EC;
            if (this.currentShieldPoints == 0) goto L_21271F4;
            if (MEM32(this.currentShieldPoints + 0x18) <= index) goto L_21271F8;
            L_21271EC:
            return this;
            L_21271F4:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_21271F8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2126EF8 Offset: 0x2126EF8
        public float CalculateShieldRestoreTime(int index)
        {
            if (this.ShieldClass == 0) {
                x0 = this;
                x1 = index;
                goto L_2126FDC;
            }
            if (MEM64(this.ShieldClass + 0x88) == 0) goto L_2126FDC;
            if (MEM32(MEM64(this.ShieldClass + 0x88) + 0x18) <= index) goto L_2126FE0;
            if (MEM32((MEM64(this.ShieldClass + 0x88) + index) + 0x20) <= 0) goto L_2126FD0;
            if (MEM64(this + 0x40) == 0) goto L_2126FDC;
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2126FDC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t1 == 0) {
                x0 = t1;
                goto L_2126FDC;
            }
            if (MEM64(this + 0x40) == 0) {
                x0 = t1;
                goto L_2126FDC;
            }
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2126FDC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t2 == 0) {
                x0 = t2;
                goto L_2126FDC;
            }
            if (MEM64(this + 0x40) == 0) {
                x0 = t2;
                goto L_2126FDC;
            }
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = t2;
                goto L_2126FDC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t3 == 0) {
                x0 = t3;
                goto L_2126FDC;
            }
            t4 = UnityEngine.Time.get_time();
            L_2126FD0:
            return x0;
            L_2126FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2126FE0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21271FC Offset: 0x21271FC
        public void RestoreShield(int index)
        {
            if ((*(0x3B0BDCA) & 1) != 0) {
                x0 = this;
                x1 = index;
                x19 = this;
                x20 = index;
                goto L_212722C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDCA) = 1;
            L_212722C:
            if (this.ShieldClass == 0) goto L_212733C;
            if (MEM64(this.ShieldClass + 0x88) == 0) goto L_212733C;
            if (MEM32(MEM64(this.ShieldClass + 0x88) + 0x18) <= index) goto L_2127340;
            if (MEM32((MEM64(this.ShieldClass + 0x88) + (int)(index)) + 0x20) <= 0) goto L_2127330;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDepleted(this, index);
            if ((t1 & 1) == 0) goto L_2127330;
            if (MEM64(this + 0x40) == 0) {
                x0 = t1;
                goto L_212733C;
            }
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_212733C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            if (t2 == 0) {
                x0 = t2;
                goto L_212733C;
            }
            if (this.ShieldClass == 0) {
                x0 = t2;
                goto L_212733C;
            }
            if (MEM64(this.ShieldClass + 0x88) == 0) {
                x0 = t2;
                goto L_212733C;
            }
            if (MEM32(MEM64(this.ShieldClass + 0x88) + 0x18) <= index) {
                x0 = t2;
                goto L_2127340;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetShieldsPoints(this, index, x2);
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                goto L_21272F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            L_21272F0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2127330;
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_212733C;
            }
            if (MEM8(t5 + 0xB1) == 0) goto L_2127330;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_212733C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.PlayShieldsUpAudio(MEM64(this + 0x40)); // tail call
            return;
            L_2127330:
            return;
            L_212733C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2127340:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2127344 Offset: 0x2127344
        public void ChangeShieldPoints(int index, float charge)
        {
            if (this.currentShieldPoints == 0) {
                x0 = this;
                x1 = index;
                x2 = charge;
                goto L_2127370;
            }
            if (MEM32(this.currentShieldPoints + 0x18) <= index) goto L_2127374;
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetShieldsPoints(this, index, charge); // tail call
            return;
            L_2127370:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_2127374:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2126EC0 Offset: 0x2126EC0
        public bool IsShieldDepleted(int shieldIndex)
        {
            if (this.currentShieldPoints == 0) {
                x0 = this;
                x1 = shieldIndex;
                goto L_2126EF0;
            }
            if (MEM32(this.currentShieldPoints + 0x18) <= shieldIndex) goto L_2126EF4;
            return (MEM32((this.currentShieldPoints + shieldIndex) + 0x20) <= 0 ? 1 : 0);
            L_2126EF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2126EF4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2127378 Offset: 0x2127378
        public bool IsAnyShieldDamaged()
        {
            if (this.ShieldClass == 0) {
                x0 = this;
                goto L_212739C;
            }
            return (this.currentTotalShieldPoints < MEM32(this.ShieldClass + 0x9C) ? 1 : 0);
            L_212739C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21273A0 Offset: 0x21273A0
        public bool IsShieldDamaged(int shieldIndex)
        {
            if (this.currentShieldPoints == 0) {
                x0 = this;
                x1 = shieldIndex;
                goto L_21273F8;
            }
            if (MEM32(this.currentShieldPoints + 0x18) <= shieldIndex) goto L_21273FC;
            if (this.ShieldClass == 0) goto L_21273F8;
            if (MEM64(this.ShieldClass + 0x88) == 0) goto L_21273F8;
            if (MEM32(MEM64(this.ShieldClass + 0x88) + 0x18) <= shieldIndex) goto L_21273FC;
            return (MEM32((this.currentShieldPoints + (int)(shieldIndex)) + 0x20) < 0 ? 1 : 0);
            L_21273F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21273FC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2127400 Offset: 0x2127400
        public float get_CurrentTotalShieldPoints()
        {
            return this;
        }

        // RVA: 0x2127408 Offset: 0x2127408
        public override bool RequiresRecharge()
        {
            if (this.ShieldClass == 0) {
                x0 = this;
                goto L_212742C;
            }
            return (this.currentTotalShieldPoints < 0 ? 1 : 0);
            L_212742C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2127430 Offset: 0x2127430
        protected override void rechargeTick(float elapsedTime)
        {
            if ((*(0x3B0BDCB) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2127464;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDCB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2127464:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Faction(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_2127484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_2127484:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21274E8;
            if (this.lastShieldUpdateTime != 0) goto L_21274B0;
            t3 = UnityEngine.Time.get_time();
            this.lastShieldUpdateTime = t3;
            L_21274B0:
            t4 = UnityEngine.Time.get_time();
            if ((t4 - this.lastShieldUpdateTime) <= ?) goto L_21274E8;
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.RegenerateShields(this, x1);
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.RestoreDepletedShields(this);
            t5 = UnityEngine.Time.get_time();
            this.lastShieldUpdateTime = t5;
            L_21274E8:
            return;
        }

        // RVA: 0x21276F8 Offset: 0x21276F8
        protected override void init()
        {
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.init(this);
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.UpdateCurrentTotalShieldPoints(this); // tail call
            return;
        }

        // RVA: 0x2127710 Offset: 0x2127710
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_212773C;
            }
            MEM64(unit + 0x158) = this;
            IL2CPP_WRITE_BARRIER((unit + 0x158), this);
            Pixelfactor.IP.Engine.UnitComponentHolder.InvalidateCombatRating(unit); // tail call
            return;
            L_212773C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2127740 Offset: 0x2127740
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_212776C;
            }
            MEM64(unit + 0x158) = 0;
            IL2CPP_WRITE_BARRIER((unit + 0x158), 0);
            Pixelfactor.IP.Engine.UnitComponentHolder.InvalidateCombatRating(unit); // tail call
            return;
            L_212776C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2127770 Offset: 0x2127770
        protected override void rechargeFull()
        {
            f8 = ?;
            x19 = this;
            x20 = 0;
            L_2127788:
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetNormalizedShieldPoints(this, x20, x2);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_2127788;
            }
            return;
        }

        // RVA: 0x21277B4 Offset: 0x21277B4
        protected override void removeCharge()
        {
            x19 = this;
            x20 = 0;
            L_21277C4:
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetShieldsPoints(this, x20, x2);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_21277C4;
            }
            return;
        }

        // RVA: 0x2126FE4 Offset: 0x2126FE4
        private void UpdateCurrentTotalShieldPoints()
        {
            if ((*(0x3B0BDCC) & 1) != 0) {
                x19 = this;
                goto L_2127010;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDCC) = 1;
            L_2127010:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.CalculateCurrentTotalShieldPoints(this);
            if (t1 == this.currentTotalShieldPoints) goto L_2127038;
            this.currentTotalShieldPoints = t1;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_2127098;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InvalidateCombatRating(MEM64(this + 0x40));
            L_2127038:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x40);
                goto L_2127054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x40);
            L_2127054:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_212708C;
            if (this.ShieldClass == 0) {
                x0 = t2;
                goto L_2127098;
            }
            if (this.currentTotalShieldPoints >= 0) goto L_212708C;
            if (x20 == 0) {
                x0 = t2;
                goto L_2127098;
            }
            MEM8(x20 + 0x1B0) = 1;
            L_212708C:
            return;
            L_2127098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21274F4 Offset: 0x21274F4
        private void RegenerateShields(float elapsedTime)
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                x1 = elapsedTime;
                goto L_2127678;
            }
            if (MEM64(MEM64(this + 0x40) + 0xF8) == 0) {
                x0 = MEM64(MEM64(this + 0x40) + 0xF8);
                goto L_2127678;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(this + 0x40) + 0xF8));
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(this);
            f8 = f0;
            f9 = t2;
            x19 = this;
            x20 = t1;
            x21 = 0;
            L_212753C:
            if (this.ShieldClass == 0) goto L_2127678;
            if (MEM64(this.ShieldClass + 0x88) == 0) goto L_2127678;
            if (x21 >= MEM32(MEM64(this.ShieldClass + 0x88) + 0x18)) goto L_212767C;
            if (MEM32((MEM64(this.ShieldClass + 0x88) + x21) + 0x20) <= 0) goto L_2127654;
            t3 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDepleted(this, x21);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_2127654;
            }
            if (this.currentShieldPoints == 0) {
                x0 = t3;
                goto L_2127678;
            }
            if (x21 >= MEM32(this.currentShieldPoints + 0x18)) {
                x0 = t3;
                goto L_212767C;
            }
            if (MEM32((this.currentShieldPoints + x21) + 0x20) >= 0) {
                x0 = t3;
                goto L_2127654;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_2127678;
            }
            if (this.ShieldClass == 0) {
                x0 = t3;
                goto L_2127678;
            }
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_2127678;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CapacitorCharge(MEM64(this + 0x40));
            if (this.ShieldClass == 0) goto L_2127678;
            if (MEM64(x20 + 0xC8) == 0) goto L_2127678;
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.ChangeShieldPoints(this, x21, x2);
            if (MEM64(this + 0x40) == 0) goto L_2127678;
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CapacitorCharge(MEM64(this + 0x40));
            if (this.ShieldClass == 0) goto L_2127678;
            Pixelfactor.IP.Engine.UnitComponentHolder.set_CapacitorCharge(MEM64(this + 0x40), 0);
            L_2127654:
            if ((x21 + 1) != 6) {
                x21 = (x21 + 1);
                goto L_212753C;
            }
            return;
            L_2127678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212767C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2127680 Offset: 0x2127680
        private void RestoreDepletedShields()
        {
            x19 = this;
            x20 = 0;
            L_2127690:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDepleted(this, x20);
            if ((t1 & 1) == 0) goto L_21276D8;
            t2 = UnityEngine.Time.get_time();
            if (this.shieldPointRestoreTimes == 0) goto L_21276F0;
            if (x20 >= MEM32(this.shieldPointRestoreTimes + 0x18)) goto L_21276F4;
            if (t2 <= MEM32((this.shieldPointRestoreTimes + x20) + 0x20)) goto L_21276D8;
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.RestoreShield(this, x20);
            L_21276D8:
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_2127690;
            }
            return;
            L_21276F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21276F4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21277EC Offset: 0x21277EC
        private float CalculateCurrentTotalShieldPoints()
        {
            if (this.currentShieldPoints == 0) {
                x0 = this;
                goto L_2127830;
            }
            f0 = 0;
            x10 = (this.currentShieldPoints + 0x20);
            x8 = 0;
            x9 = MEM32(this.currentShieldPoints + 0x18);
            L_2127808:
            if (x8 >= x9) goto L_212782C;
            if ((x8 + 1) != 6) {
                f0 = (f0 + MEM32(x10[x8]));
                x8 = (x8 + 1);
                goto L_2127808;
            }
            return this;
            L_212782C:
            il2cpp_helper_0xB0EBC8(this);
            L_2127830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2127834 Offset: 0x2127834
        public float GetTotalCapacity()
        {
            if (this.ShieldClass == 0) {
                x0 = this;
                goto L_212784C;
            }
            return this;
            L_212784C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2127850 Offset: 0x2127850
        public float GetTotalDepletedShieldPoints()
        {
            if (this.ShieldClass == 0) {
                x0 = this;
                goto L_2127870;
            }
            return this;
            L_2127870:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2127874 Offset: 0x2127874
        public override void OnUpgradedFrom(ComponentBase oldComponent)
        {
            if ((*(0x3B0BDCD) & 1) != 0) {
                x0 = this;
                x1 = oldComponent;
                x19 = this;
                x20 = oldComponent;
                goto L_21278A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldComponent));
            *(0x3B0BDCD) = 1;
            L_21278A4:
            if (oldComponent == 0) goto L_212790C;
            if (MEM8(MEM64(oldComponent) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldComponent) + 0x12C)) goto L_212790C;
            if (MEM64((MEM64(MEM64(oldComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldComponent) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldComponent)) goto L_212790C;
            if ((MEM64((MEM64(MEM64(oldComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldComponent) ? oldComponent : 0) == 0) goto L_2127918;
            x20 = (MEM64((MEM64(MEM64(oldComponent) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldComponent) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldComponent) ? oldComponent : 0);
            x21 = 0;
            L_21278E8:
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPoints(x20, x21);
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.SetShieldsPoints(this, x21, x2);
            if ((x21 + 1) != 6) {
                x21 = (x21 + 1);
                goto L_21278E8;
            }
            L_212790C:
            return;
            L_2127918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212791C Offset: 0x212791C
        public void .ctor()
        {
            if ((*(0x3B0BDCE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(float[]));
                goto L_2127950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float[]));
            *(0x3B0BDCE) = 1;
            x20 = &slot(typeof(float[]));
            L_2127950:
            il2cpp_helper_0xB0E9F0(MEM64(x20));
            this.currentShieldPoints = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0E9F0(MEM64(x20));
            this.shieldPointRestoreTimes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            MEM8(this + 0x20) = 1;
            MEM32(this + 0x30) = 0x3f800000;
            MEM32(this + 0x38) = 0x3f800000;
            MEM8(this + 0x48) = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
