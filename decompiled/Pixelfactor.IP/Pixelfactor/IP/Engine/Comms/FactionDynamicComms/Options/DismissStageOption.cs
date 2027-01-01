// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options
// TypeDefIndex: 2236
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options
{
    public class DismissStageOption : DynamicCommsStageOption
    {
        // ---- Methods ----

        // RVA: 0x2139628 Offset: 0x2139628
        public override void Select(ICommsController commsController)
        {
            if ((*(0x3B0BE81) & 1) != 0) {
                x0 = this;
                x1 = commsController;
                x19 = commsController;
                goto L_2139654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            *(0x3B0BE81) = 1;
            L_2139654:
            if (commsController == 0) goto L_21396C4;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                goto L_2139690;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2139678:
            if (MEM64(x10 - 0x8) == x1) goto L_21396A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2139678;
            }
            L_2139690:
            il2cpp_helper_0xB00148(commsController);
            goto L_21396B0;
            L_21396A0:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_21396B0:
            goto MEM64(x0); // indirect jump / switch
            L_21396C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2139580 Offset: 0x2139580
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
