// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Claiming
// TypeDefIndex: 2258
// ============================================================================
namespace Pixelfactor.IP.Engine.Claiming
{
    public class ClaimingFaction
    {
        // ---- Fields ----
        private float <Progress>k__BackingField; // 0x10
        private Faction <Faction>k__BackingField; // 0x18
        private float <ClaimRateMultiplier>k__BackingField; // 0x20
        private float <NextUpdateClaimRateMultiplierTime>k__BackingField; // 0x24
        private Claim <Claim>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x21423B0 Offset: 0x21423B0
        public float get_Progress()
        {
            return this;
        }

        // RVA: 0x21423B8 Offset: 0x21423B8
        public void set_Progress(float value)
        {
            this.<Progress>k__BackingField = f0;
            return;
        }

        // RVA: 0x21423C0 Offset: 0x21423C0
        public Faction get_Faction()
        {
            return this.<Faction>k__BackingField;
        }

        // RVA: 0x21423C8 Offset: 0x21423C8
        public void set_Faction(Faction value)
        {
            this.<Faction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x21423D0 Offset: 0x21423D0
        public float get_ClaimRateMultiplier()
        {
            return this;
        }

        // RVA: 0x21423D8 Offset: 0x21423D8
        public void set_ClaimRateMultiplier(float value)
        {
            this.<ClaimRateMultiplier>k__BackingField = f0;
            return;
        }

        // RVA: 0x21423E0 Offset: 0x21423E0
        public float get_NextUpdateClaimRateMultiplierTime()
        {
            return this;
        }

        // RVA: 0x21423E8 Offset: 0x21423E8
        public void set_NextUpdateClaimRateMultiplierTime(float value)
        {
            this.<NextUpdateClaimRateMultiplierTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x21423F0 Offset: 0x21423F0
        public Claim get_Claim()
        {
            return this.<Claim>k__BackingField;
        }

        // RVA: 0x21423F8 Offset: 0x21423F8
        public void set_Claim(Claim value)
        {
            this.<Claim>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x2142400 Offset: 0x2142400
        public float get_RemainingProgress()
        {
            return this;
        }

        // RVA: 0x2140DC0 Offset: 0x2140DC0
        public void SetNextUpdateClaimRateMultiplierTime()
        {
            t1 = UnityEngine.Time.get_time();
            t2 = UnityEngine.Random.get_value();
            this.<NextUpdateClaimRateMultiplierTime>k__BackingField = ((t1 + ?) + (t2 * ?));
            return;
        }

        // RVA: 0x2142208 Offset: 0x2142208
        public Nullable<float> GetTimeUntilClaim(Claim claim)
        {
            if ((*(0x3B0BEE0) & 1) != 0) {
                x0 = this;
                x1 = claim;
                x19 = claim;
                x20 = this;
                goto L_214224C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BEE0) = 1;
            L_214224C:
            if (this.<ClaimRateMultiplier>k__BackingField <= 0) goto L_2142304;
            if (claim == 0) goto L_2142320;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = this.<Progress>k__BackingField;
                f8 = this.<ClaimRateMultiplier>k__BackingField;
                f9 = MEM32(claim + 0x28);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_214227C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = this.<Progress>k__BackingField;
            f8 = this.<ClaimRateMultiplier>k__BackingField;
            f9 = MEM32(claim + 0x28);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_214227C:
            if (*(0x3B07B16) != 0) goto L_214229C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_214229C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21422B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21422B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2142320;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2142320;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_2142320;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_214230C;
            L_2142304:
            local_8 = 0;
            x0 = 0;
            L_214230C:
            return x0;
            L_2142320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2140A94 Offset: 0x2140A94
        public float GetClaimRateMultiplier(Claim claim)
        {
            if ((*(0x3B0BEE1) & 1) != 0) {
                x0 = this;
                x1 = claim;
                x19 = this;
                x20 = claim;
                goto L_2140B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BEE1) = 1;
            L_2140B0C:
            if (claim == 0) goto L_2140DB8;
            if (MEM64(claim + 0x20) == 0) {
                x0 = MEM64(claim + 0x20);
                goto L_2140DB8;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(claim + 0x20));
            if (t1 == 0) {
                x0 = t1;
                goto L_2140DB8;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2140B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2140B50:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_2140B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_2140B70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2140B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2140B84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2140DB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2140DB8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_2140DB8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f11 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x28);
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2140BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f11 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x28);
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2140BC0:
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_2140BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_2140BE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2140BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2140BF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2140DB8;
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2AC));
            t3 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t2, 2, 0, x4);
            if (t3 < 1) {
                x0 = t3;
                goto L_2140D8C;
            }
            f8 = 0;
            x20 = t3;
            x25 = 0;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2140C60:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2140C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2140C74:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2140DB8;
            if (x25 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_2140DBC;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20);
                goto L_2140DB8;
            }
            t4 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t4;
                goto L_2140CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t4;
            L_2140CB8:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2140D7C;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_2140DB8;
            }
            if (MEM8(x21 + 0x30) == 0) {
                x0 = t5;
                goto L_2140D7C;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x21);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_2140D7C;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_2140CF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_2140CF8:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x21);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t7;
                goto L_2140D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t7;
            L_2140D1C:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2140D7C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xA8);
                x23 = this.<Faction>k__BackingField;
                goto L_2140D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x21 + 0xA8);
            x23 = this.<Faction>k__BackingField;
            L_2140D48:
            t9 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2140D7C;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_2140D6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_2140D6C:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.GetClaimRateMultiplier(x21);
            f8 = (f8 + t10);
            L_2140D7C:
            if (x20 != (x25 + 1)) {
                x25 = (x25 + 1);
                goto L_2140C60;
            }
            goto L_2140D90;
            L_2140D8C:
            f8 = 0;
            L_2140D90:
            return x0;
            L_2140DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2140DBC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21413A0 Offset: 0x21413A0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
