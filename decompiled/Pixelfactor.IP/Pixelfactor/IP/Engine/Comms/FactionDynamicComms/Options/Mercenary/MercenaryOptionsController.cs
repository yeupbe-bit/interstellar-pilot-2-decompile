// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary
// TypeDefIndex: 2240
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary
{
    public static class MercenaryOptionsController
    {
        // ---- Methods ----

        // RVA: 0x21387D4 Offset: 0x21387D4
        public static void PopulateOptions(DynamicCommsHandler commsHandler, List<ICommsStageOption> stageOptionCache)
        {
            if ((*(0x3B0BE8E) & 1) != 0) {
                x0 = commsHandler;
                x1 = stageOptionCache;
                x19 = stageOptionCache;
                x21 = commsHandler;
                goto L_2138844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryOption));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Hire you..." /* string literal */);
            *(0x3B0BE8E) = 1;
            L_2138844:
            if (commsHandler == 0) goto L_2138A54;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(commsHandler + 0x28);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2138864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(commsHandler + 0x28);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2138864:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2138A20;
            t2 = Pixelfactor.IP.Engine.PersonExtensions.GetFleet(MEM64(commsHandler + 0x28));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_213889C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_213889C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2138A20;
            if (MEM64(commsHandler + 0x20) == 0) {
                x0 = t3;
                goto L_2138A54;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(MEM64(commsHandler + 0x20) + 0x1A0);
                goto L_21388CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(MEM64(commsHandler + 0x20) + 0x1A0);
            L_21388CC:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_2138A20;
            if (MEM64(commsHandler + 0x20) == 0) {
                x0 = t4;
                goto L_2138A54;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM64(MEM64(commsHandler + 0x20) + 0x1A0);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2138904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(MEM64(commsHandler + 0x20) + 0x1A0);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2138904:
            if (*(0x3B067FB) != 0) goto L_2138924;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2138924:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2138938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2138938:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2138A54;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_2138A54;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_2138968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
            L_2138968:
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.CanFleetBeHiredAsMercenaryByPerson(x21, x20, x22);
            if ((t5 & 1) == 0) goto L_2138A20;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Mercenary.HireMercenaryOption));
            if (x0 == 0) goto L_2138A54;
            System.Object.ctor(x0);
            MEM64(x0 + 0x20) = "Hire you..." /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Hire you..." /* string literal */);
            MEM64(x0 + 0x18) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), 0);
            if (stageOptionCache == 0) goto L_2138A54;
            MEM32(stageOptionCache + 0x1C) = (MEM32(stageOptionCache + 0x1C) + 1);
            if (MEM64(stageOptionCache + 0x10) == 0) goto L_2138A54;
            if (MEM64(stageOptionCache + 0x18) >= MEM32(MEM64(stageOptionCache + 0x10) + 0x18)) {
                x20 = x0;
                x9 = methodof(System.Collections.Generic.List<ICommsStageOption>.Add());
                goto L_2138A30;
            }
            MEM32(stageOptionCache + 0x18) = (MEM64(stageOptionCache + 0x18) + 1);
            MEM64((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20), x0); // tail call
            return;
            L_2138A20:
            return;
            L_2138A30:
            System.Collections.Generic.List<object>.AddWithResize(stageOptionCache, x20); // tail call
            return;
            L_2138A54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
