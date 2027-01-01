// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 450
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class GodModeScreen : ScreenBase
    {
        // ---- Fields ----
        public MoveOptionsGenerator MoveCurrentUnitOptionsGenerator; // 0xA8
        public TimescaleOptionsGenerator TimescaleOptionsGenerator; // 0xB0

        // ---- Methods ----

        // RVA: 0x219E43C Offset: 0x219E43C
        protected override void awake()
        {
            if ((*(0x3B0C26A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_219E470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C26A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_219E470:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.MoveCurrentUnitOptionsGenerator;
                goto L_219E490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.MoveCurrentUnitOptionsGenerator;
            L_219E490:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_219E4B0;
            if (this.MoveCurrentUnitOptionsGenerator == 0) {
                x0 = this.MoveCurrentUnitOptionsGenerator;
                goto L_219E4F8;
            }
            Pixelfactor.IP.UI.Screens.Test.MoveCurrentUnit.MoveOptionsGenerator.Generate(this.MoveCurrentUnitOptionsGenerator);
            L_219E4B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TimescaleOptionsGenerator;
                goto L_219E4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TimescaleOptionsGenerator;
            L_219E4C4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_219E4EC;
            if (this.TimescaleOptionsGenerator == 0) {
                x0 = this.TimescaleOptionsGenerator;
                goto L_219E4F8;
            }
            Pixelfactor.IP.UI.Screens.Test.Timescale.TimescaleOptionsGenerator.Generate(this.TimescaleOptionsGenerator); // tail call
            return;
            L_219E4EC:
            return;
            L_219E4F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219ED40 Offset: 0x219ED40
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
