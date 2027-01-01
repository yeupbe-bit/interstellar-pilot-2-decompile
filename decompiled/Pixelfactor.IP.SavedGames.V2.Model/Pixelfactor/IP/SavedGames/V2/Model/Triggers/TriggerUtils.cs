// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9964
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public static class TriggerUtils
    {
        // ---- Methods ----

        // RVA: 0x1E5D6BC Offset: 0x1E5D6BC
        public static ModelTrigger CreateModelTrigger(TriggerType triggerType)
        {
            if ((*(0x3B0A3C4) & 1) != 0) {
                x19 = triggerType;
                goto L_1E5D820;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Always));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_MessageConfirmed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_NumTimesStageShown));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_StageFinished));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Fleet_DestroyedOrNoPilots));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Fleet_HostileTargets));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Fleet_InSector));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Fleet_InState));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_DockedAtUnit));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_HasMissileLock));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_HasOpenedMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_InSector));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NearSectorTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NearUnit));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NoHostileFactions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_TimePilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_AllowDialog));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeSinceDialogShown));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Unit_HasCargo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Unit_NearSectorTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Unit_ReceivedDamage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Unit_TotalDamageReceivedd));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Units_Destroyed));
            *(0x3B0A3C4) = 1;
            L_1E5D820:
            if (triggerType > 0x4268) goto L_1E5D880;
            if (triggerType > 0x2af8) goto L_1E5D8C8;
            if (triggerType > 0xc8) goto L_1E5D96C;
            if (triggerType == 0) goto L_1E5DAFC;
            if (triggerType == 0x64) goto L_1E5DA94;
            if (triggerType != 0xc8) goto L_1E5DBC0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeSinceDialogShown));
            if (x0 == 0) goto L_1E5DC38;
            MEM8(x0 + 0x11) = 1;
            MEM32(x0 + 0x14) = 0x3f000000;
            x19 = x0;
            goto L_1E5DBA4;
            L_1E5D880:
            if (x19 > 0x7918) goto L_1E5D91C;
            if (x19 > 0x5208) goto L_1E5D998;
            if (x19 == 0x4650) goto L_1E5DB08;
            if (x19 == 0x4e20) goto L_1E5DAB4;
            if (x19 != 0x5208) goto L_1E5DBC0;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Fleet_InState));
            goto L_1E5DB94;
            L_1E5D8C8:
            if (x19 > 0x32c8) goto L_1E5D9C8;
            if (x19 == 0x2ee0) goto L_1E5DB14;
            if (x19 == 0x2f44) goto L_1E5DAC0;
            if (x19 != 0x32c8) goto L_1E5DBC0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            if (x0 == 0) goto L_1E5DC38;
            MEM8(x0 + 0x11) = 1;
            x19 = x0;
            goto L_1E5DBA4;
            L_1E5D91C:
            if (x19 > 0x8ca0) goto L_1E5D9F8;
            if (x19 == 0x84d0) goto L_1E5DB20;
            if (x19 == 0x88b8) goto L_1E5DACC;
            if (x19 != 0x8ca0) goto L_1E5DBC0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Units_Destroyed));
            if (x0 == 0) goto L_1E5DC38;
            Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Units_Destroyed.ctor(x0);
            x19 = x0;
            goto L_1E5DBB0;
            L_1E5D96C:
            if (x19 == 0x12c) goto L_1E5DB44;
            if (x19 == 0x2710) goto L_1E5DAF0;
            if (x19 != 0x2af8) goto L_1E5DBC0;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_HasMissileLock));
            goto L_1E5DB94;
            L_1E5D998:
            if (x19 > 0x59d8) goto L_1E5DA28;
            if (x19 == 0x55f0) goto L_1E5DB50;
            if (x19 != 0x59d8) goto L_1E5DBC0;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Fleet_DestroyedOrNoPilots));
            goto L_1E5DB94;
            L_1E5D9C8:
            if (x19 > 0x3a98) goto L_1E5DA4C;
            if (x19 == 0x36b0) goto L_1E5DB5C;
            if (x19 != 0x3a98) goto L_1E5DBC0;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_TimePilotting));
            goto L_1E5DA9C;
            L_1E5D9F8:
            if (x19 > 0xc738) goto L_1E5DA70;
            if (x19 == 0xc350) goto L_1E5DB68;
            if (x19 != 0xc738) goto L_1E5DBC0;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_NumTimesStageShown));
            goto L_1E5DB94;
            L_1E5DA28:
            if (x19 == 0x7530) goto L_1E5DB74;
            if (x19 != 0x7918) goto L_1E5DBC0;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Unit_TotalDamageReceivedd));
            goto L_1E5DB94;
            L_1E5DA4C:
            if (x19 == 0x3e80) goto L_1E5DB80;
            if (x19 != 0x4268) goto L_1E5DBC0;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NoHostileFactions));
            goto L_1E5DB94;
            L_1E5DA70:
            if (x19 == 0xcb20) goto L_1E5DB8C;
            if (x19 != 0xcf08) goto L_1E5DBC0;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_StageFinished));
            goto L_1E5DB94;
            L_1E5DA94:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            L_1E5DA9C:
            il2cpp_helper_0xB0EBB0(MEM64(x8));
            if (x0 == 0) goto L_1E5DC38;
            x19 = x0;
            x8 = 0x40800000;
            goto L_1E5DB3C;
            L_1E5DAB4:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Fleet_InSector));
            goto L_1E5DB94;
            L_1E5DAC0:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NearUnit));
            goto L_1E5DB28;
            L_1E5DACC:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Unit_HasCargo));
            if (x0 == 0) goto L_1E5DC38;
            MEM64(x0 + 0x18) = f0;
            x19 = x0;
            goto L_1E5DBA4;
            L_1E5DAF0:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_InSector));
            goto L_1E5DB94;
            L_1E5DAFC:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Always));
            goto L_1E5DB94;
            L_1E5DB08:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_HasOpenedMessage));
            goto L_1E5DB94;
            L_1E5DB14:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_NearSectorTarget));
            goto L_1E5DB28;
            L_1E5DB20:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Unit_NearSectorTarget));
            L_1E5DB28:
            il2cpp_helper_0xB0EBB0(MEM64(x8));
            if (x0 == 0) goto L_1E5DC38;
            x19 = x0;
            x8 = 0x43480000;
            L_1E5DB3C:
            MEM32(x19 + 0x14) = x8;
            goto L_1E5DBA4;
            L_1E5DB44:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_AllowDialog));
            goto L_1E5DB94;
            L_1E5DB50:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Fleet_HostileTargets));
            goto L_1E5DB94;
            L_1E5DB5C:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_DockedAtUnit));
            goto L_1E5DB94;
            L_1E5DB68:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_MessageConfirmed));
            goto L_1E5DB94;
            L_1E5DB74:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Unit_ReceivedDamage));
            goto L_1E5DB94;
            L_1E5DB80:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            goto L_1E5DB94;
            L_1E5DB8C:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed));
            L_1E5DB94:
            il2cpp_helper_0xB0EBB0(MEM64(x8));
            if (x0 == 0) goto L_1E5DC38;
            x19 = x0;
            L_1E5DBA4:
            System.Object.ctor(x19);
            L_1E5DBB0:
            return x19;
            L_1E5DBC0:
            local_c = x19;
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Common.Triggers.TriggerType));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unknown trigger type: {0}" /* string literal */);
            t1 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t1);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.TriggerUtils.CreateModelTrigger()));
            il2cpp_helper_0xB0EA70(x0);
            L_1E5DC38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
