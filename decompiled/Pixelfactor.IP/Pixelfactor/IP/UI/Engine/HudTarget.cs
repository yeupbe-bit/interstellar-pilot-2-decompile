// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Engine
// TypeDefIndex: 907
// ============================================================================
namespace Pixelfactor.IP.UI.Engine
{
    public struct HudTarget
    {
        // ---- Fields ----
        private Unit unit; // 0x0
        public Vector3 TargetWorldPosition; // 0x8
        private bool isUnit; // 0x14
        public Nullable<float> ExpiryTime; // 0x18

        // ---- Methods ----

        // RVA: 0x1EB74EC Offset: 0x1EB74EC
        public static HudTarget CreateFromUnit(Unit unit)
        {
            local_0 = unit;
            local_8 = 0;
            local_10 = 0x100000000;
            local_18 = 0;
            IL2CPP_WRITE_BARRIER(sp, unit);
            MEM64(x8) = unit;
            MEM64(x8 + 0x8) = 0;
            return x0;
        }

        // RVA: 0x1EB7524 Offset: 0x1EB7524
        public static HudTarget Position(Vector3 position, Nullable<float> expiryTime)
        {
            MEM64(x8) = 0;
            MEM64(x8 + 0x8) = f0;
            MEM64(x8 + 0x10) = f1;
            MEM32(x8 + 0x10) = f2;
            MEM32(x8 + 0x14) = 0;
            MEM64(x8 + 0x18) = position;
            return position;
        }

        // RVA: 0x1EB753C Offset: 0x1EB753C
        public Vector3 GetWorldPosition()
        {
            if ((*(0x3B0A7A9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB7570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7A9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB7570:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1EB7584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1EB7584:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1EB75B8;
            }
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1EB75CC;
            }
            t2 = UnityEngine.Component.get_transform(this.unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EB75CC;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            x0 = t3;
            goto L_1EB75C0;
            L_1EB75B8:
            L_1EB75C0:
            return x0;
            L_1EB75CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB75D0 Offset: 0x1EB75D0
        public Vector3 GetSectorPosition()
        {
            if ((*(0x3B0A7AA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EB7618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7AA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EB7618:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1EB762C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1EB762C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EB7658;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1EB76F4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.unit) + 0x1B8))(this.unit, MEM64(MEM64(this.unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            goto L_1EB76E0;
            L_1EB7658:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = this.TargetWorldPosition;
                f8 = MEM32(this + 0xC);
                f9 = MEM32(this + 0x10);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB7678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = this.TargetWorldPosition;
            f8 = MEM32(this + 0xC);
            f9 = MEM32(this + 0x10);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB7678:
            if (*(0x3B067FB) != 0) goto L_1EB7698;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB7698:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB76AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB76AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB76F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1EB76F4;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (t3 == 0) {
                x0 = t3;
                goto L_1EB76F4;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            x0 = t4;
            L_1EB76E0:
            return x0;
            L_1EB76F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB76F8 Offset: 0x1EB76F8
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1EB7700 Offset: 0x1EB7700
        public void set_Unit(Unit value)
        {
            if ((*(0x3B0A7AB) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EB773C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A7AB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EB773C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.unit;
                goto L_1EB7750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.unit;
            L_1EB7750:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1EB7780;
            this.unit = value;
            IL2CPP_WRITE_BARRIER(this, value); // tail call
            return;
            L_1EB7780:
            return;
        }

        // RVA: 0x1EB7790 Offset: 0x1EB7790
        public bool get_IsUnit()
        {
            return this.isUnit;
        }
    }
}
