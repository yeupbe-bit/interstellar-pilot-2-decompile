// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9850
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public static class CreateFactionAIFromType
    {
        // ---- Methods ----

        // RVA: 0x1E50448 Offset: 0x1E50448
        public static ModelFactionAI Create(FactionAIType factionAIType)
        {
            if ((*(0x3B0A3A2) & 1) != 0) {
                x19 = factionAIType;
                x8 = *(0x3B0A3A2);
                goto L_1E5051C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIBandit));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIBountyHunter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIEquipmentDealer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIExplorer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIMiner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAINavy));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIOutlaw));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIPassengerTransport));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIPatroller));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIScavenger));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIStationBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAIStationOwner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionAI));
            *(0x3B0A3A2) = 1;
            x8 = 1;
            L_1E5051C:
            if ((factionAIType - 1) > 14) goto L_1E50768;
            goto (0x1e50540 + MEM8(0x2b41d64[(factionAIType - 1)])); // indirect jump / switch
            L_1E50768:
            local_c = factionAIType;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unknown faction AI type {0}" /* string literal */);
            t1 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.NotImplementedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.NotImplementedException.ctor(x0, t1);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.Model.CreateFactionAIFromType.Create()));
            il2cpp_helper_0xB0EA70(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
