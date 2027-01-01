// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2090
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_PerformScan : EngineAction
    {
        // ---- Fields ----
        public Unit Unit; // 0x18

        // ---- Methods ----

        // RVA: 0x2115F64 Offset: 0x2115F64
        public override ActionType get_Type()
        {
            return 0x7788;
        }

        // RVA: 0x2115F6C Offset: 0x2115F6C
        public override void Execute()
        {
            if ((*(0x3B0BD12) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2115FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD12) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2115FA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2115FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_2115FB4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2116080;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_211608C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0xA8);
                goto L_2115FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Unit + 0xA8);
            L_2115FE4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2116080;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_211608C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x88);
                goto L_2116014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Unit + 0x88);
            L_2116014:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2116080;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_211608C;
            }
            if (MEM64(this.Unit + 0xA8) == 0) {
                x0 = this.Unit;
                goto L_211608C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.Unit) + 0x1B8))(this.Unit, MEM64(MEM64(this.Unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.Unit == 0) {
                x0 = t4;
                x2 = this.Unit;
                goto L_211608C;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t4;
                x2 = this.Unit;
                goto L_211608C;
            }
            if (MEM64(MEM64(this.Unit + 0xA8) + 0xA0) == 0) {
                x0 = t4;
                x2 = this.Unit;
                goto L_211608C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.PerformScanImmediate(MEM64(MEM64(this.Unit + 0xA8) + 0xA0), MEM64(this.Unit + 0x20), this.Unit, 1, 0, x5); // tail call
            return;
            L_2116080:
            return;
            L_211608C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2116090 Offset: 0x2116090
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
