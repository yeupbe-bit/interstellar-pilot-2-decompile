// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Claiming
// TypeDefIndex: 2256
// ============================================================================
namespace Pixelfactor.IP.Engine.Claiming
{
    public class Claim : MonoBehaviour
    {
        // ---- Fields ----
        private List<ClaimingFaction> claimingFactions; // 0x18
        private Unit <Unit>k__BackingField; // 0x20
        private float <ClaimTime>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x2140318 Offset: 0x2140318
        public Unit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x2140320 Offset: 0x2140320
        public void set_Unit(Unit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2140328 Offset: 0x2140328
        public float get_ClaimTime()
        {
            return this;
        }

        // RVA: 0x2140330 Offset: 0x2140330
        public void set_ClaimTime(float value)
        {
            this.<ClaimTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x2140338 Offset: 0x2140338
        public IEnumerable<ClaimingFaction> get_ClaimingFactions()
        {
            return this.claimingFactions;
        }

        // RVA: 0x2140340 Offset: 0x2140340
        public void Init(Unit unit)
        {
            if ((*(0x3B0BECC) & 1) != 0) {
                x19 = this;
                x20 = unit;
                goto L_2140374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BECC) = 1;
            L_2140374:
            this.<Unit>k__BackingField = unit;
            IL2CPP_WRITE_BARRIER((this + 0x20), unit);
            if (unit == 0) goto L_214041C;
            t1 = Pixelfactor.IP.Engine.Unit.GetMaxHealth(unit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21403B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21403B0:
            if (*(0x3B07B16) != 0) goto L_21403D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21403D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21403E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21403E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214041C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_214041C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_214041C;
            this.<ClaimTime>k__BackingField = (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x1C));
            return;
            L_214041C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2140420 Offset: 0x2140420
        private void Update()
        {
            if ((*(0x3B0BECD) & 1) != 0) {
                x19 = this;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21404AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ClaimingFaction>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ClaimingFaction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ClaimingFaction>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BECD) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21404AC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21404C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21404C0:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2140524;
            if (MEM32(x0 + 0xE0) != 0) goto L_21404D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21404D8:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_21404F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_21404F8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_214050C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_214050C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2140870;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_214054C;
            }
            L_2140524:
            return;
            L_214054C:
            t2 = Pixelfactor.IP.Engine.Claiming.Claim.IsUnitValidToBeClaimed(x0, this.<Unit>k__BackingField);
            if ((t2 & 1) == 0) goto L_214076C;
            if (this.claimingFactions == 0) {
                x0 = this.claimingFactions;
                goto L_2140870;
            }
            if (MEM32(this.claimingFactions + 0x18) == 0) goto L_214076C;
            if (MEM32(this.claimingFactions + 0x18) < 1) goto L_2140524;
            f10 = ?;
            f9 = ?;
            x0 = this.claimingFactions;
            x20 = 0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = &slot(methodof(System.Collections.Generic.List<ClaimingFaction>.get_Item()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<ClaimingFaction>.RemoveAt()));
            L_21405A0:
            t3 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_2140870;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t3;
                x23 = MEM64(t3 + 0x18);
                goto L_21405C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t3;
            x23 = MEM64(t3 + 0x18);
            L_21405C8:
            t4 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t4 & 1) == 0) goto L_21405F8;
            L_21405DC:
            if (this.claimingFactions == 0) {
                x0 = this.claimingFactions;
                goto L_2140870;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.claimingFactions, x20);
            x20 = (x20 - 1);
            goto L_2140750;
            L_21405F8:
            if (MEM32(x22 + 0x20) <= 0) {
                x0 = MEM64(x21);
                x8 = MEM32(MEM64(x21) + 0xE0);
                goto L_214068C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = MEM32(x22 + 0x20);
                goto L_2140614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = MEM32(x22 + 0x20);
            L_2140614:
            if (local_bb16 != 0) goto L_214062C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            local_bb16 = 1;
            L_214062C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2140640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2140640:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2140870;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2140870;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_2140870;
            t5 = UnityEngine.Time.get_deltaTime();
            if ((MEM32(x22 + 0x10) + (((f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x20)) / this.<ClaimTime>k__BackingField) * t5)) < f9) {
                f0 = (MEM32(x22 + 0x10) + (((f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x20)) / this.<ClaimTime>k__BackingField) * t5));
                goto L_2140704;
            }
            goto L_21407EC;
            L_214068C:
            if (x8 != 0) goto L_2140694;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2140694:
            if (1 != 0) goto L_21406AC;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            local_bb16 = 1;
            L_21406AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21406C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21406C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2140870;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2140870;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_2140870;
            t6 = UnityEngine.Time.get_deltaTime();
            if ((MEM32(x22 + 0x10) + ((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x24) / this.<ClaimTime>k__BackingField) * t6)) <= 0) goto L_21405DC;
            f0 = (MEM32(x22 + 0x10) + ((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x24) / this.<ClaimTime>k__BackingField) * t6));
            L_2140704:
            MEM32(x22 + 0x10) = f0;
            t7 = UnityEngine.Time.get_time();
            if (t7 <= MEM32(x22 + 0x24)) goto L_2140750;
            t8 = Pixelfactor.IP.Engine.Claiming.ClaimingFaction.GetClaimRateMultiplier(x22, this);
            MEM32(x22 + 0x20) = t8;
            t9 = UnityEngine.Time.get_time();
            t10 = UnityEngine.Random.get_value();
            MEM32(x22 + 0x24) = ((t9 + f10) + (t10 * f10));
            L_2140750:
            if (this.claimingFactions == 0) {
                x0 = this.claimingFactions;
                goto L_2140870;
            }
            if ((x20 + 1) < MEM32(this.claimingFactions + 0x18)) {
                x0 = this.claimingFactions;
                x20 = (x20 + 1);
                goto L_21405A0;
            }
            goto L_2140524;
            L_214076C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_214077C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_214077C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2140798;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2140798:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21407AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21407AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2140870;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                goto L_2140870;
            }
            Pixelfactor.IP.Engine.Claiming.ClaimController.CancelClaimInternal(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28), this); // tail call
            return;
            L_21407EC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21407FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21407FC:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2140818;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2140818:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_214082C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_214082C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2140870;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                goto L_2140870;
            }
            Pixelfactor.IP.Engine.Claiming.ClaimController.CompleteClaim(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28), this, x22); // tail call
            return;
            L_2140870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2140E00 Offset: 0x2140E00
        public Nullable<float> GetFullTimeToClaimForFleet(Fleet fleet)
        {
            if ((*(0x3B0BECE) & 1) != 0) {
                x19 = this;
                x20 = fleet;
                goto L_2140E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BECE) = 1;
            L_2140E44:
            t1 = Pixelfactor.IP.Engine.Core.FleetExtensions.GetClaimRateMultiplier(fleet);
            if (t1 <= 0) goto L_2140EF4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t1;
                f9 = this.<ClaimTime>k__BackingField;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2140E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t1;
            f9 = this.<ClaimTime>k__BackingField;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2140E78:
            if (*(0x3B07B16) != 0) goto L_2140E98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2140E98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2140EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2140EAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2140F10;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2140F10;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_2140F10;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_2140EFC;
            L_2140EF4:
            local_8 = 0;
            x0 = 0;
            L_2140EFC:
            return x0;
            L_2140F10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2140F14 Offset: 0x2140F14
        public Nullable<float> GetFullTimeToClaim(float claimRateMultiplier)
        {
            if ((*(0x3B0BECF) & 1) != 0) {
                f8 = f0;
                x1 = claimRateMultiplier;
                x19 = this;
                goto L_2140F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BECF) = 1;
            f8 = f0;
            L_2140F54:
            if (f8 <= 0) goto L_2140FF4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f9 = this.<ClaimTime>k__BackingField;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2140F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f9 = this.<ClaimTime>k__BackingField;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2140F78:
            if (*(0x3B07B16) != 0) goto L_2140F98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2140F98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2140FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2140FAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214100C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_214100C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_214100C;
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_2140FFC;
            L_2140FF4:
            local_18 = 0;
            x0 = 0;
            L_2140FFC:
            return x0;
            L_214100C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2141010 Offset: 0x2141010
        public ClaimingFaction AddClaimingFaction(Faction faction, Unit claimingUnit)
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.Claiming.Claim.TryGetClaimingFaction(this, faction, (sp + 8));
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_2141050;
            }
            t2 = Pixelfactor.IP.Engine.Claiming.Claim.AddClaimingFactionInternal(this, faction, claimingUnit);
            x0 = t2;
            L_2141050:
            return x0;
        }

        // RVA: 0x214137C Offset: 0x214137C
        public ClaimingFaction GetClaimingFaction(Faction faction)
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.Claiming.Claim.TryGetClaimingFaction(this, faction, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
        }

        // RVA: 0x2141060 Offset: 0x2141060
        public bool TryGetClaimingFaction(Faction faction, out ClaimingFaction claimingFactionResult)
        {
            if ((*(0x3B0BED0) & 1) != 0) {
                x19 = claimingFactionResult;
                x2 = claimingFactionResult;
                x20 = faction;
                x21 = this;
                goto L_21410D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ClaimingFaction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ClaimingFaction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ClaimingFaction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ClaimingFaction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BED0) = 1;
            L_21410D0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            MEM64(claimingFactionResult) = 0;
            IL2CPP_WRITE_BARRIER(claimingFactionResult, 0);
            if (this.claimingFactions == 0) {
                x0 = this.claimingFactions;
                goto L_21411B4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.claimingFactions);
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ClaimingFaction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ClaimingFaction>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_214111C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2141178;
            }
            if (this == 0) {
                x0 = t2;
                goto L_21411B0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = this.claimingFactions;
                goto L_2141148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = this.claimingFactions;
            L_2141148:
            t3 = UnityEngine.Object.op_Equality(x22, faction);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_214111C;
            }
            MEM64(claimingFactionResult) = this;
            IL2CPP_WRITE_BARRIER(claimingFactionResult, this);
            x19 = 1;
            x20 = 4;
            goto L_2141180;
            L_2141178:
            x19 = 0;
            x20 = 5;
            L_2141180:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_214118C:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_21411B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21411B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21411C8;
            L_21411C8:
            if (x1 != 1) {
                x19 = x0;
                goto L_21411FC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_2141204;
            }
            x19 = 0;
            x20 = MEM64(t4);
            goto L_214118C;
            L_21411FC:
            x20 = 0;
            goto L_2141210;
            L_2141204:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2141210:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2141228;
            _Unwind_Resume(x19);
            L_2141228:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2141234 Offset: 0x2141234
        internal ClaimingFaction AddClaimingFactionInternal(Faction faction, Unit claimingUnit)
        {
            if ((*(0x3B0BED1) & 1) != 0) {
                x1 = faction;
                x2 = claimingUnit;
                x20 = claimingUnit;
                x21 = this;
                x22 = faction;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Claiming.ClaimingFaction));
                goto L_2141290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Claiming.ClaimingFaction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BED1) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Claiming.ClaimingFaction));
            L_2141290:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2141378;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), faction);
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            Pixelfactor.IP.Engine.Claiming.Claim.AddClaimingFaction(this, x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = x0;
                goto L_21412EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = x0;
            L_21412EC:
            t1 = UnityEngine.Object.op_Inequality(claimingUnit, 0);
            if ((t1 & 1) == 0) goto L_2141328;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2141318;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2141318:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetClaimRateMultiplier(claimingUnit);
            f0 = t2;
            goto L_2141334;
            L_2141328:
            t3 = Pixelfactor.IP.Engine.Claiming.ClaimingFaction.GetClaimRateMultiplier(x19, this);
            f0 = t3;
            L_2141334:
            MEM32(x19 + 0x20) = f0;
            t4 = UnityEngine.Time.get_time();
            t5 = UnityEngine.Random.get_value();
            MEM32(x19 + 0x24) = ((t4 + ?) + (t5 * ?));
            return x19;
            L_2141378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21413A8 Offset: 0x21413A8
        public void AddClaimingFaction(ClaimingFaction claimingFaction)
        {
            if ((*(0x3B0BED2) & 1) != 0) {
                x1 = claimingFaction;
                x19 = claimingFaction;
                x20 = this;
                goto L_21413D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ClaimingFaction>.Add()));
            *(0x3B0BED2) = 1;
            L_21413D8:
            if (this.claimingFactions == 0) {
                x0 = this.claimingFactions;
                goto L_2141450;
            }
            MEM32(this.claimingFactions + 0x1C) = (MEM32(this.claimingFactions + 0x1C) + 1);
            if (MEM64(this.claimingFactions + 0x10) == 0) {
                x0 = this.claimingFactions;
                goto L_2141450;
            }
            if (MEM64(this.claimingFactions + 0x18) >= MEM32(MEM64(this.claimingFactions + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ClaimingFaction>.Add());
                goto L_2141434;
            }
            MEM32(this.claimingFactions + 0x18) = (MEM64(this.claimingFactions + 0x18) + 1);
            MEM64((MEM64(this.claimingFactions + 0x10) + MEM64(this.claimingFactions + 0x18)) + 0x20) = claimingFaction;
            IL2CPP_WRITE_BARRIER(((MEM64(this.claimingFactions + 0x10) + MEM64(this.claimingFactions + 0x18)) + 0x20), claimingFaction); // tail call
            return;
            L_2141434:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.claimingFactions + 0x10) + MEM64(this.claimingFactions + 0x18)) + 0x20), claimingFaction); // tail call
            return;
            L_2141450:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2140874 Offset: 0x2140874
        private bool IsUnitValidToBeClaimed(Unit unit)
        {
            if ((*(0x3B0BED3) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21408A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BED3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21408A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21408B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21408B8:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2140914;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_2140928;
            }
            if (MEM8(unit + 0x30) == 0) {
                x0 = t1;
                x8 = MEM8(unit + 0x30);
                goto L_2140918;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                goto L_21408EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(unit + 0xA8);
            L_21408EC:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2140914;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDismantling(unit);
            x0 = t3;
            x8 = (t3 ^ 1);
            goto L_2140918;
            L_2140914:
            x8 = 0;
            L_2140918:
            return (x8 & 1);
            L_2140928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2141454 Offset: 0x2141454
        public void Destroy()
        {
            if ((*(0x3B0BED4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2141488;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BED4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2141488:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21414AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21414AC:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
        }

        // RVA: 0x21414C0 Offset: 0x21414C0
        public float GetClaimProgressByFaction(Faction faction)
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.Claiming.Claim.TryGetClaimingFaction(this, faction, (sp + 8));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21414E4;
            }
            if (0 == 0) {
                x0 = t1;
                goto L_21414EC;
            }
            x0 = t1;
            L_21414E4:
            return x0;
            L_21414EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21414F0 Offset: 0x21414F0
        public void .ctor()
        {
            if ((*(0x3B0BED5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ClaimingFaction>));
                goto L_2141530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ClaimingFaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ClaimingFaction>));
            *(0x3B0BED5) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ClaimingFaction>));
            L_2141530:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2141578;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            this.claimingFactions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2141578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
