// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 990
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class FactionTypeInfo : MonoBehaviour
    {
        // ---- Fields ----
        public FactionShipCapType ShipCapType; // 0x18
        public bool GeneratePassengerGroups; // 0x20
        public bool ReceivePassengerGroups; // 0x21
        public float ProbabilityOfRandomGroupStartPositionMultiplier; // 0x24
        public FactionType FactionType; // 0x28
        public FactionAIType FactionAIType; // 0x2C
        public int BaseRpProvision; // 0x30
        public List<StationPurpose> AllowableStationPurposes; // 0x38
        public float SecurityRatingMultiplier; // 0x40
        public string CustomUnitDesignation; // 0x48
        public string WarPartyUnitDesignation; // 0x50
        public string ShortCustomUnitDesignation; // 0x58
        public float ProbabilityOfBountySeededOnPilots; // 0x60
        public float ProbabilityOfSeedingBountyPlacedOnOthers; // 0x64
        public float MinShipCombatRating; // 0x68
        public float MaxShipCombatRating; // 0x6C
        public bool BuildCloakedShips; // 0x70
        public bool CanMakeHomeInHostileControlledSector; // 0x71
        public bool BuildIllegalStations; // 0x72
        public SecurityTypePreference SecurityTypePreference; // 0x74
        public float SecurityTypePreferenceMultiplier; // 0x78
        public float BorderSectorPreference; // 0x7C
        public float DistressCallProbabilityMultiplier; // 0x80
        public float ProbabilityOfDistressCallGoingToPlayerMultiplier; // 0x84

        // ---- Methods ----

        // RVA: 0x1ED6170 Offset: 0x1ED6170
        public StationPurpose get_AllowableStationPurposesFlags()
        {
            if ((*(0x3B0A8C3) & 1) != 0) {
                x19 = this;
                goto L_1ED61C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<StationPurpose>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<StationPurpose>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<StationPurpose>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<StationPurpose>.GetEnumerator()));
            *(0x3B0A8C3) = 1;
            L_1ED61C4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.AllowableStationPurposes == 0) {
                x0 = this.AllowableStationPurposes;
                goto L_1ED6238;
            }
            t1 = System.Collections.Generic.List<Int32Enum>.GetEnumerator(this.AllowableStationPurposes);
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<StationPurpose>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<StationPurpose>.MoveNext()));
            L_1ED61FC:
            t2 = System.Collections.Generic.List.Enumerator<Int32Enum>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ED6218;
            }
            x0 = t2;
            x19 = (0 | x19);
            goto L_1ED61FC;
            L_1ED6218:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 8));
            L_1ED6224:
            return x19;
            L_1ED6238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x21 = x0;
                goto L_1ED6278;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1ED6224;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x21 = x0;
            L_1ED6278:
            x20 = 0;
            goto L_1ED6284;
            L_1ED6284:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 8));
            if (x20 != 0) goto L_1ED62A4;
            _Unwind_Resume(x21);
            L_1ED62A4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED62B0 Offset: 0x1ED62B0
        public void .ctor()
        {
            this.GeneratePassengerGroups = 0x101;
            this.ProbabilityOfRandomGroupStartPositionMultiplier = 0x3f800000;
            this.BaseRpProvision = 0x1f4;
            this.MaxShipCombatRating = 0x41200000;
            this.ProbabilityOfBountySeededOnPilots = ?;
            this.SecurityTypePreferenceMultiplier = 0x3e4c;
            this.DistressCallProbabilityMultiplier = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
