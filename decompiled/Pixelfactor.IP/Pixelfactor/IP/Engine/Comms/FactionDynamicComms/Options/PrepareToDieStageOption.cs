// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options
// TypeDefIndex: 2237
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options
{
    public class PrepareToDieStageOption : DynamicCommsStageOption
    {
        // ---- Methods ----

        // RVA: 0x21396C8 Offset: 0x21396C8
        public override void Select(ICommsController commsController)
        {
            if ((*(0x3B0BE82) & 1) != 0) {
                x0 = this;
                x1 = commsController;
                x19 = commsController;
                goto L_213973C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE82) = 1;
            L_213973C:
            if (commsController == 0) goto L_2139C30;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_2139778;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2139760:
            if (MEM64(x10 - 0x8) == x1) goto L_2139788;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2139760;
            }
            L_2139778:
            il2cpp_helper_0xB00148(commsController);
            goto L_2139798;
            L_2139788:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_2139798:
            t1 = INDIRECT_CALL(MEM64(x0))(commsController, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_2139C30;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
                x20 = t1;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
                goto L_21397E4;
            }
            x0 = t1;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsStage);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsStage));
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21397CC:
            if (MEM64(x10 - 0x8) == x1) goto L_21397F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21397CC;
            }
            L_21397E4:
            il2cpp_helper_0xB00148(x20);
            goto L_2139804;
            L_21397F4:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_2139804:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_2139C30;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = t2;
                x23 = &slot(typeof(UnityEngine.Object));
                x27 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
                goto L_2139858;
            }
            x0 = t2;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x20 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_2139840:
            if (MEM64(x10 - 0x8) == x1) goto L_2139868;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2139840;
            }
            L_2139858:
            il2cpp_helper_0xB00148(x20);
            goto L_2139878;
            L_2139868:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_2139878:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_213989C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_213989C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2139BC0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController));
            if (x0 == 0) goto L_2139C30;
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21398E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = x0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21398E8:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_2139908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_2139908:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_213991C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_213991C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2139C30;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t6 = Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.CreateWarDeclaration(x21, t5, x20, -1);
            Pixelfactor.IP.Engine.Factions.FactionWarDeclarationsController.ApplyWarDeclaration(x21, t6);
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2139988;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2139970:
            if (MEM64(x10 - 0x8) == x1) goto L_2139998;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2139970;
            }
            L_2139988:
            il2cpp_helper_0xB00148(commsController);
            goto L_21399A8;
            L_2139998:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_21399A8:
            t7 = INDIRECT_CALL(MEM64(x0))(commsController, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_2139C30;
            }
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x20 = t7;
                goto L_21399EC;
            }
            x0 = t7;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x20 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_21399D4:
            if (MEM64(x10 - 0x8) == x1) goto L_21399FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21399D4;
            }
            L_21399EC:
            il2cpp_helper_0xB00148(x20);
            goto L_2139A0C;
            L_21399FC:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_2139A0C:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_2139C30;
            }
            if (MEM16(MEM64(t8) + 0x12A) == 0) {
                x1 = MEM64(x27);
                x20 = t8;
                goto L_2139A50;
            }
            x0 = t8;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(t8) + 0xB0) + 8);
            x20 = t8;
            x8 = MEM64(t8);
            x9 = MEM16(MEM64(t8) + 0x12A);
            L_2139A38:
            if (MEM64(x10 - 0x8) == x1) goto L_2139A60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2139A38;
            }
            L_2139A50:
            il2cpp_helper_0xB00148(x20);
            goto L_2139A70;
            L_2139A60:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_2139A70:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM8(x25 + 0x7FB) != 0) {
                x21 = t9;
                goto L_2139A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            x21 = t9;
            L_2139A9C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2139AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2139AB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2139C30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_2139C30;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_2139AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
            L_2139AD8:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2139BC0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2139AFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2139AFC:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_2139BC0;
            }
            if (x20 == 0) {
                x0 = t11;
                goto L_2139C30;
            }
            t12 = Pixelfactor.IP.Engine.Person.get_IsPilot(x20);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_2139BC0;
            }
            t13 = Pixelfactor.IP.Engine.PersonExtensions.GetFleet(x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t13;
                goto L_2139B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t13;
            L_2139B48:
            t14 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_2139BC0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2139B6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2139B6C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2139B88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2139B88:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2139B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2139B9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2139C30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x598) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x598);
                goto L_2139C30;
            }
            Pixelfactor.IP.Engine.FleetRecentAttacksLog.LogAttack(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x598), MEM64(x20 + 0x68), x21);
            L_2139BC0:
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2139BF0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2139BD8:
            if (MEM64(x10 - 0x8) == x1) goto L_2139C00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2139BD8;
            }
            L_2139BF0:
            il2cpp_helper_0xB00148(commsController);
            goto L_2139C10;
            L_2139C00:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_2139C10:
            goto MEM64(x0); // indirect jump / switch
            L_2139C30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2139C34 Offset: 0x2139C34
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
