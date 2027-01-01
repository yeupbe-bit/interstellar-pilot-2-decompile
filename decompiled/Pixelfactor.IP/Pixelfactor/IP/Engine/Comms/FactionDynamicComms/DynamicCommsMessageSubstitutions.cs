// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2226
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public static class DynamicCommsMessageSubstitutions
    {
        // ---- Methods ----

        // RVA: 0x21374FC Offset: 0x21374FC
        public static string Substitute(string message, Person playerPilot, Faction aiFaction)
        {
            if ((*(0x3B0BE70) & 1) != 0) {
                x1 = playerPilot;
                x19 = playerPilot;
                x2 = aiFaction;
                x20 = message;
                x21 = aiFaction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2137564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("I" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("We" /* string literal */);
            *(0x3B0BE70) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2137564:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2137574;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2137574:
            if (*(0x3B07B16) != 0) goto L_2137594;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2137594:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21375A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21375A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21376B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21376B8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1B8) == 0) goto L_21376B8;
            if (aiFaction == 0) goto L_21376B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = "We" /* string literal */;
                x23 = MEM64(aiFaction + 0x110);
                x24 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1B8) + 0x18);
                goto L_21375F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = "We" /* string literal */;
            x23 = MEM64(aiFaction + 0x110);
            x24 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1B8) + 0x18);
            L_21375F4:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_213762C;
            }
            if (MEM64(aiFaction + 0x110) == 0) {
                x0 = MEM64(aiFaction + 0x110);
                goto L_21376B8;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(aiFaction + 0x110));
            x0 = t2;
            x22 = ((t2 & 1) != 0 ? "I" /* string literal */ : x22);
            L_213762C:
            if (x24 == 0) goto L_21376B8;
            if (message == 0) goto L_21376B8;
            t3 = System.String.Replace(message, MEM64(x24 + 0x28), x22);
            if (playerPilot == 0) {
                x0 = t3;
                goto L_21376B8;
            }
            t4 = Pixelfactor.IP.Engine.Person.GetNameAndTitleOrFullRank(playerPilot, 1);
            if (t3 == 0) {
                x0 = t4;
                goto L_21376B8;
            }
            t5 = System.String.Replace(t3, MEM64(x24 + 0x18), t4);
            t6 = Pixelfactor.IP.Engine.Person.get_Title(playerPilot);
            if (t5 == 0) {
                x0 = t6;
                goto L_21376B8;
            }
            return System.String.Replace(t5, MEM64(x24 + 0x20), t6); // tail call
            L_21376B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
