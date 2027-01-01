// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
// TypeDefIndex: 2245
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy
{
    public static class DiplomacyOptionsController
    {
        // ---- Methods ----

        // RVA: 0x2138A58 Offset: 0x2138A58
        public static void PopulateOptions(DynamicCommsHandler commsHandler, List<ICommsStageOption> stageOptionCache)
        {
            if ((*(0x3B0BEA0) & 1) != 0) {
                x1 = stageOptionCache;
                x19 = stageOptionCache;
                x20 = commsHandler;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionGroup));
                goto L_2138B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionGroup));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyOption));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.PrepareToDieStageOption));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceOption));
            IL2CPP_RUNTIME_CLASS_INIT("Truce" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Pay off Bounty" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Diplomacy..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Prepare to die! [Declare War]" /* string literal */);
            *(0x3B0BEA0) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionGroup));
            L_2138B08:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2138DD4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = "Diplomacy..." /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), "Diplomacy..." /* string literal */);
            if (commsHandler == 0) goto L_2138DD4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = x0;
                x22 = MEM64(commsHandler + 0x20);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2138B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = x0;
            x22 = MEM64(commsHandler + 0x20);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2138B58:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_2138B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_2138B78:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2138B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2138B8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2138DD4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t1;
                goto L_2138DD4;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(x22, t1);
            if ((t2 & 1) == 0) {
                x23 = &slot(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
                goto L_2138BE0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.TruceOption));
            if (x0 == 0) goto L_2138DD4;
            x23 = &slot(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            x26 = &slot("Truce" /* string literal */);
            goto L_2138BFC;
            L_2138BE0:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.PrepareToDieStageOption));
            if (x0 == 0) goto L_2138DD4;
            x26 = &slot("Prepare to die! [Declare War]" /* string literal */);
            L_2138BFC:
            System.Object.ctor(x0);
            MEM64(x0 + 0x20) = MEM64(x26);
            IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(x26));
            MEM64(x0 + 0x18) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x21);
            if (stageOptionCache == 0) goto L_2138DD4;
            MEM32(stageOptionCache + 0x1C) = (MEM32(stageOptionCache + 0x1C) + 1);
            if (MEM64(stageOptionCache + 0x10) == 0) goto L_2138DD4;
            if (MEM64(stageOptionCache + 0x18) >= MEM32(MEM64(stageOptionCache + 0x10) + 0x18)) {
                x22 = x0;
                x9 = MEM64(x23);
                goto L_2138C74;
            }
            MEM32(stageOptionCache + 0x18) = (MEM64(stageOptionCache + 0x18) + 1);
            MEM64((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20), x0);
            goto L_2138C8C;
            L_2138C74:
            System.Collections.Generic.List<object>.AddWithResize(stageOptionCache, x22);
            L_2138C8C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2138C9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2138C9C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2138CB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2138CB8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2138CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2138CCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2138DD4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t4 = Pixelfactor.IP.Engine.BountyHelper.GetTotalBountyPlacedOnFactionByFaction(t3, MEM64(commsHandler + 0x20));
            if (t4 < 1) goto L_2138D90;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Diplomacy.PayOffBountyOption));
            if (x0 == 0) goto L_2138DD4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x20) = "Pay off Bounty" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Pay off Bounty" /* string literal */);
            MEM64(x0 + 0x18) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x21);
            MEM32(stageOptionCache + 0x1C) = (MEM32(stageOptionCache + 0x1C) + 1);
            if (MEM64(stageOptionCache + 0x10) == 0) goto L_2138DD4;
            if (MEM64(stageOptionCache + 0x18) >= MEM32(MEM64(stageOptionCache + 0x10) + 0x18)) {
                x20 = x0;
                x9 = MEM64(x23);
                goto L_2138DA8;
            }
            MEM32(stageOptionCache + 0x18) = (MEM64(stageOptionCache + 0x18) + 1);
            MEM64((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20), x0); // tail call
            return;
            L_2138D90:
            return;
            L_2138DA8:
            System.Collections.Generic.List<object>.AddWithResize(stageOptionCache, x20); // tail call
            return;
            L_2138DD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
