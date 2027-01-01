// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Actions
// TypeDefIndex: 10086
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Actions
{
    public class ActionUtils
    {
        // ---- Methods ----

        // RVA: 0x1E60634 Offset: 0x1E60634
        public static ModelAction CreateModelAction(ActionType actionType)
        {
            if ((*(0x3B0A3D5) & 1) != 0) {
                x19 = actionType;
                goto L_1E607D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Dialog_ChangeStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Dialog_SetAllowed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Dialog_SetInitialStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Faction_DiscoverFactionUnits));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Faction_SetNeutralityWith));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Faction_SetOpinionWith));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Faction_SetRpMultiplier));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Fleet_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Fleet_EnqueueOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Fleet_SetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_ChangeCargo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_ChangeCredits));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_DiscoverFactionUnits));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_DiscoverStaticUnitsInSectors));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Spawn_BanditHorde));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_AllowDestruction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_ChangeCargo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_ChangeCargos));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_ChangeFleet));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_Dock));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_LegacyInstallComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_LegacyUninstallComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_PerformScan));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_PositionRelativeToUnit));
            *(0x3B0A3D5) = 1;
            L_1E607D4:
            if (actionType > 0x76c0) goto L_1E60828;
            if (actionType > 0x4e84) goto L_1E60870;
            if (actionType > 0x283c) goto L_1E608EC;
            if (actionType > 0x2774) goto L_1E609DC;
            if (actionType == 0x2710) goto L_1E60B08;
            if (actionType != 0x2774) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_ChangeCargo));
            goto L_1E60BDC;
            L_1E60828:
            if (actionType > 0xc350) goto L_1E608AC;
            if (actionType > 0x9ca4) goto L_1E60930;
            if (actionType > 0x7788) goto L_1E60A00;
            if (actionType == 0x7724) goto L_1E60B14;
            if (actionType != 0x7788) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_PerformScan));
            goto L_1E60BDC;
            L_1E60870:
            if (actionType > 0x75f8) goto L_1E60960;
            if (actionType > 0x7530) goto L_1E60A24;
            if (actionType == 0x4ee8) goto L_1E60B20;
            if (actionType != 0x7530) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_ChangeFleet));
            goto L_1E60BDC;
            L_1E608AC:
            if (actionType >= 0x1) {
                x8 = 0x1;
                goto L_1E60990;
            }
            if (actionType > 0xc47c) goto L_1E60A48;
            if (actionType == 0xc3b4) goto L_1E60B2C;
            if (actionType != 0xc47c) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Dialog_SetInitialStage));
            goto L_1E60BDC;
            L_1E608EC:
            if (actionType > 0x28a1) goto L_1E60A70;
            if (actionType == 0x28a0) goto L_1E60B38;
            if (actionType != 0x28a1) goto L_1E60C08;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple));
            if (x0 == 0) goto L_1E60C80;
            Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple.ctor(x0);
            x19 = x0;
            goto L_1E60BF8;
            L_1E60930:
            if (x19 > 0x9d6c) goto L_1E60A94;
            if (x19 == 0x9d08) goto L_1E60B44;
            if (x19 != 0x9d6c) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Faction_SetRpMultiplier));
            goto L_1E60BDC;
            L_1E60960:
            if (x19 > 0x765c) goto L_1E60AB8;
            if (x19 == 0x75f9) goto L_1E60B50;
            if (x19 != 0x765c) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_LegacyInstallComponent));
            goto L_1E60BDC;
            L_1E60990:
            if (x19 >= (x8 + 10)) goto L_1E60ADC;
            if (x19 == 0x1) goto L_1E60B5C;
            if (x19 != 0x1) goto L_1E60C08;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective));
            if (x0 == 0) goto L_1E60C80;
            Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective.ctor(x0);
            x19 = x0;
            goto L_1E60BF8;
            L_1E609DC:
            if (x19 == 0x27d8) goto L_1E60B80;
            if (x19 != 0x283c) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_DiscoverFactionUnits));
            goto L_1E60BDC;
            L_1E60A00:
            if (x19 == 0x77ec) goto L_1E60B8C;
            if (x19 != 0x9ca4) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Faction_SetNeutralityWith));
            goto L_1E60BDC;
            L_1E60A24:
            if (x19 == 0x7594) goto L_1E60B98;
            if (x19 != 0x75f8) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_ChangeCargos));
            goto L_1E60BDC;
            L_1E60A48:
            if (x19 == 0xea60) goto L_1E60BA4;
            if (x19 != 0x1) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            goto L_1E60BDC;
            L_1E60A70:
            if (x19 == 0x4e20) goto L_1E60BB0;
            if (x19 != 0x4e84) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Fleet_Activate));
            goto L_1E60BDC;
            L_1E60A94:
            if (x19 == 0xa028) goto L_1E60BBC;
            if (x19 != 0xc350) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Dialog_ChangeStage));
            goto L_1E60BDC;
            L_1E60AB8:
            if (x19 == 0x765d) goto L_1E60BC8;
            if (x19 != 0x76c0) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_Activate));
            goto L_1E60BDC;
            L_1E60ADC:
            if (x19 == 0x1) goto L_1E60BD4;
            if (x19 != 0x1) goto L_1E60C08;
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            goto L_1E60BDC;
            L_1E60B08:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_ChangeCredits));
            goto L_1E60BDC;
            L_1E60B14:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_AllowDestruction));
            goto L_1E60BDC;
            L_1E60B20:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Fleet_SetOrder));
            goto L_1E60BDC;
            L_1E60B2C:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Dialog_SetAllowed));
            goto L_1E60BDC;
            L_1E60B38:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage));
            goto L_1E60BDC;
            L_1E60B44:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Faction_SetOpinionWith));
            goto L_1E60BDC;
            L_1E60B50:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_Dock));
            goto L_1E60BDC;
            L_1E60B5C:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective));
            if (x0 == 0) goto L_1E60C80;
            MEM8(x0 + 0x18) = 1;
            x19 = x0;
            goto L_1E60BEC;
            L_1E60B80:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_DiscoverStaticUnitsInSectors));
            goto L_1E60BDC;
            L_1E60B8C:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_PositionRelativeToUnit));
            goto L_1E60BDC;
            L_1E60B98:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_ChangeCargo));
            goto L_1E60BDC;
            L_1E60BA4:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Spawn_BanditHorde));
            goto L_1E60BDC;
            L_1E60BB0:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Fleet_EnqueueOrder));
            goto L_1E60BDC;
            L_1E60BBC:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Faction_DiscoverFactionUnits));
            goto L_1E60BDC;
            L_1E60BC8:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Unit_LegacyUninstallComponent));
            goto L_1E60BDC;
            L_1E60BD4:
            x8 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage));
            L_1E60BDC:
            il2cpp_helper_0xB0EBB0(MEM64(x8));
            if (x0 == 0) goto L_1E60C80;
            x19 = x0;
            L_1E60BEC:
            System.Object.ctor(x19);
            L_1E60BF8:
            return x19;
            L_1E60C08:
            local_c = x19;
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Common.Triggers.ActionType));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unknown action type: {0}" /* string literal */);
            t1 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t1);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ActionUtils.CreateModelAction()));
            il2cpp_helper_0xB0EA70(x0);
            L_1E60C80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E60E64 Offset: 0x1E60E64
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
