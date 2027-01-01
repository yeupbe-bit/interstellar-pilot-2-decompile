// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2234
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public class DynamicCommsWelcomeMessageCalculator : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x21382B0 Offset: 0x21382B0
        public string GetMessage(ICommsController commsController)
        {
            if ((*(0x3B0BE7B) & 1) != 0) {
                x1 = commsController;
                x19 = commsController;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2138318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            *(0x3B0BE7B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2138318:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2138328;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2138328:
            if (*(0x3B07B16) != 0) goto L_2138348;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2138348:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_213835C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_213835C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21385AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21385AC;
            if (commsController == 0) goto L_21385AC;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1B8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_21383B0;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1B8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2138398:
            if (MEM64(x10 - 0x8) == x1) goto L_21383C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2138398;
            }
            L_21383B0:
            il2cpp_helper_0xB00148(commsController);
            goto L_21383D0;
            L_21383C0:
            x0 = ((x8 + (MEM32(x10) + 6)) + 0x138);
            L_21383D0:
            t1 = INDIRECT_CALL(MEM64(x0))(commsController, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t1;
                goto L_21385AC;
            }
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x21);
                x20 = MEM64((t1 < 2 ? (x20 + 0x20) : (x20 + 0x28)));
                goto L_2138424;
            }
            x0 = t1;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x20 = MEM64((t1 < 2 ? (x20 + 0x20) : (x20 + 0x28)));
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213840C:
            if (MEM64(x10 - 0x8) == x1) goto L_2138434;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213840C;
            }
            L_2138424:
            il2cpp_helper_0xB00148(commsController);
            goto L_2138444;
            L_2138434:
            x0 = ((x8 + (MEM32(x10) + 5)) + 0x138);
            L_2138444:
            t2 = INDIRECT_CALL(MEM64(x0))(commsController, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_21385AC;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x19 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2138498;
            }
            x0 = t2;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x19 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_2138480:
            if (MEM64(x10 - 0x8) == x1) goto L_21384A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2138480;
            }
            L_2138498:
            il2cpp_helper_0xB00148(x19);
            goto L_21384B8;
            L_21384A8:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_21384B8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_21384DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_21384DC:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21384FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21384FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2138510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2138510:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21385AC;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t5 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsProfileFinder.GetProfile(t4, x19, x20);
            if (t5 == 0) {
                x0 = t5;
                goto L_21385AC;
            }
            t6 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(t5 + 0x20));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t6;
                goto L_2138568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t6;
            L_2138568:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213857C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213857C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21385AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_21385AC;
            return Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsMessageSubstitutions.Substitute(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48), x19); // tail call
            L_21385AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21385B0 Offset: 0x21385B0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
