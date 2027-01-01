// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Claiming
// TypeDefIndex: 2257
// ============================================================================
namespace Pixelfactor.IP.Engine.Claiming
{
    public class ClaimController : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<Unit, Claim> claimsByUnit; // 0x18

        // ---- Methods ----

        // RVA: 0x214157C Offset: 0x214157C
        public Claim GetOrStartClaim(Unit unitBeingClaimed, Unit claimingUnit, Faction faction)
        {
            if ((*(0x3B0BED6) & 1) != 0) {
                x1 = unitBeingClaimed;
                x19 = faction;
                x2 = claimingUnit;
                x20 = claimingUnit;
                x21 = this;
                x22 = unitBeingClaimed;
                x3 = faction;
                goto L_2141604;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, Claim>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BED6) = 1;
            L_2141604:
            local_18 = 0;
            local_8 = 0;
            if (this.claimsByUnit == 0) {
                x0 = this.claimsByUnit;
                goto L_21418BC;
            }
            t1 = System.Collections.Generic.Dictionary<object, object>.TryGetValue(this.claimsByUnit, unitBeingClaimed, (sp + 0x18));
            if ((t1 & 1) == 0) goto L_21416A0;
            if (0 == 0) {
                x0 = 0;
                goto L_21418BC;
            }
            t2 = Pixelfactor.IP.Engine.Claiming.Claim.TryGetClaimingFaction(0, faction, (sp + 8));
            if ((t2 & 1) != 0) {
                x8 = 0;
                goto L_2141890;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_21418BC;
            }
            if (*(0x18) == 0) {
                x0 = t2;
                x21 = *(0x18);
                goto L_21418BC;
            }
            if (MEM16(MEM64(*(0x18)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
                x21 = *(0x18);
                goto L_2141690;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
            x10 = (MEM64(MEM64(*(0x18)) + 0xB0) + 8);
            x21 = *(0x18);
            x8 = MEM64(*(0x18));
            x9 = MEM16(MEM64(*(0x18)) + 0x12A);
            L_2141678:
            if (MEM64(x10 - 0x8) == x1) goto L_21416BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2141678;
            }
            L_2141690:
            il2cpp_helper_0xB00148(x21);
            goto L_21416C8;
            L_21416A0:
            t3 = Pixelfactor.IP.Engine.Claiming.ClaimController.StartClaim(x21, unitBeingClaimed, claimingUnit, faction);
            x8 = t3;
            goto L_2141890;
            L_21416BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21416C8:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x21 = t4;
                x25 = &slot(typeof(System.IDisposable));
                goto L_21418C0;
            }
            x0 = t4;
            x21 = t4;
            x25 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<ClaimingFaction>));
            x28 = &slot(typeof(UnityEngine.Object));
            L_21416FC:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_214172C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2141714:
            if (MEM64(x10 - 0x8) == x1) goto L_214173C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2141714;
            }
            L_214172C:
            il2cpp_helper_0xB00148(x21);
            goto L_2141748;
            L_214173C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2141748:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2141804;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_2141788;
            }
            x0 = t5;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2141770:
            if (MEM64(x10 - 0x8) == x1) goto L_2141798;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2141770;
            }
            L_2141788:
            il2cpp_helper_0xB00148(x21);
            goto L_21417A4;
            L_2141798:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21417A4:
            t6 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_21418B4;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = t6;
                x24 = MEM64(t6 + 0x18);
                goto L_21417CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = t6;
            x24 = MEM64(t6 + 0x18);
            L_21417CC:
            t7 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21416FC;
            }
            if (MEM64(x23 + 0x18) == 0) {
                x0 = MEM64(x23 + 0x18);
                goto L_21418B8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.OnFactionStartedClaimingSameUnit(MEM64(x23 + 0x18), unitBeingClaimed, x23, faction, claimingUnit);
            goto L_21416FC;
            L_2141804:
            if (x21 == 0) {
                x22 = 0;
                x23 = 6;
                goto L_2141868;
            }
            x22 = 0;
            x23 = 6;
            L_2141810:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2141840;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2141828:
            if (MEM64(x10 - 0x8) == x1) goto L_2141850;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2141828;
            }
            L_2141840:
            il2cpp_helper_0xB00148(x21);
            goto L_214185C;
            L_2141850:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_214185C:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2141868:
            if (x22 != 0) goto L_21418C4;
            if (x23 == 6) goto L_2141878;
            if (x23 != 0) goto L_2141890;
            L_2141878:
            if (0 == 0) {
                x0 = 0;
                goto L_21418BC;
            }
            Pixelfactor.IP.Engine.Claiming.Claim.AddClaimingFactionInternal(0, faction, claimingUnit);
            x8 = 0;
            L_2141890:
            return x8;
            L_21418B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21418B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21418BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21418C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21418C4:
            il2cpp_helper_0xAF5570(x22);
            goto L_21418E8;
            L_21418E8:
            if (x1 != 1) {
                x23 = x0;
                goto L_2141910;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            if (x21 != 0) {
                x0 = t10;
                x22 = MEM64(t9);
                x23 = 0;
                goto L_2141810;
            }
            x22 = MEM64(t9);
            x23 = 0;
            goto L_2141868;
            L_2141910:
            if (x21 == 0) {
                x22 = 0;
                goto L_2141970;
            }
            x22 = 0;
            L_2141918:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2141948;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2141930:
            if (MEM64(x10 - 0x8) == x1) goto L_2141958;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2141930;
            }
            L_2141948:
            il2cpp_helper_0xB00148(x21);
            goto L_2141964;
            L_2141958:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2141964:
            t11 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2141970:
            if (x22 != 0) goto L_214197C;
            _Unwind_Resume(x23);
            L_214197C:
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x23 = x0;
                goto L_2141918;
            }
            x23 = x0;
            goto L_2141970;
        }

        // RVA: 0x2141994 Offset: 0x2141994
        private Claim StartClaim(Unit targetUnit, Unit claimingUnit, Faction claimingFaction)
        {
            t1 = Pixelfactor.IP.Engine.Claiming.ClaimController.CreateClaim(this, targetUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_21419CC;
            }
            Pixelfactor.IP.Engine.Claiming.Claim.AddClaimingFactionInternal(t1, claimingFaction, claimingUnit);
            return t1;
            L_21419CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21419D0 Offset: 0x21419D0
        public Claim CreateClaim(Unit targetUnit)
        {
            if ((*(0x3B0BED7) & 1) != 0) {
                x19 = targetUnit;
                x20 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Claim>()));
                goto L_2141A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, Claim>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Claim>()));
            *(0x3B0BED7) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Claim>()));
            L_2141A18:
            t1 = UnityEngine.Component.get_transform(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2141A70;
            }
            Pixelfactor.IP.Engine.Claiming.Claim.Init(t2, targetUnit);
            if (this.claimsByUnit == 0) {
                x0 = this.claimsByUnit;
                goto L_2141A70;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(this.claimsByUnit, targetUnit, t2);
            return t2;
            L_2141A70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2141A74 Offset: 0x2141A74
        public Claim GetClaim(Unit targetUnit)
        {
            if ((*(0x3B0BED8) & 1) != 0) {
                x19 = targetUnit;
                x20 = this;
                x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<Unit, Claim>()));
                goto L_2141AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<Unit, Claim>()));
            *(0x3B0BED8) = 1;
            x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<Unit, Claim>()));
            L_2141AB0:
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<object, object>(this.claimsByUnit, targetUnit); // tail call
        }

        // RVA: 0x2141ACC Offset: 0x2141ACC
        public ClaimingFaction GetClaimByFaction(Unit targetUnit, Faction claimingFaction)
        {
            if ((*(0x3B0BED9) & 1) != 0) {
                x19 = claimingFaction;
                x2 = claimingFaction;
                x20 = targetUnit;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2141B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BED9) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2141B10:
            t1 = Pixelfactor.IP.Engine.Claiming.ClaimController.GetClaim(this, targetUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_2141B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_2141B34:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) {
                x0 = 0;
                goto L_2141B74;
            }
            if (x20 == 0) {
                x0 = 0;
                goto L_2141B88;
            }
            local_8 = 0;
            t3 = Pixelfactor.IP.Engine.Claiming.Claim.TryGetClaimingFaction(x20, claimingFaction, (sp + 8));
            x0 = ((t3 & 1) != 0 ? 0 : 0);
            L_2141B74:
            return x0;
            L_2141B88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2141B8C Offset: 0x2141B8C
        public void CancelClaim(Unit targetUnit)
        {
            if ((*(0x3B0BEDA) & 1) != 0) {
                x19 = this;
                x20 = targetUnit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2141BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEDA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2141BC8:
            t1 = Pixelfactor.IP.Engine.Claiming.ClaimController.GetClaim(this, targetUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_2141BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_2141BEC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2141C18;
            Pixelfactor.IP.Engine.Claiming.ClaimController.CancelClaimInternal(this, x20); // tail call
            return;
            L_2141C18:
            return;
        }

        // RVA: 0x214092C Offset: 0x214092C
        internal void CancelClaimInternal(Claim claim)
        {
            if ((*(0x3B0BEDB) & 1) != 0) {
                x0 = this;
                x1 = claim;
                x19 = claim;
                x20 = this;
                goto L_214095C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, Claim>.Remove()));
            *(0x3B0BEDB) = 1;
            L_214095C:
            if (claim == 0) goto L_214098C;
            Pixelfactor.IP.Engine.Claiming.Claim.Destroy(claim);
            if (this.claimsByUnit == 0) {
                x0 = this.claimsByUnit;
                goto L_214098C;
            }
            return System.Collections.Generic.Dictionary<object, object>.Remove(this.claimsByUnit, MEM64(claim + 0x20)); // tail call
            L_214098C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2140990 Offset: 0x2140990
        public void CompleteClaim(Claim claim, ClaimingFaction claimingFaction)
        {
            if ((*(0x3B0BEDC) & 1) != 0) {
                x1 = claim;
                x19 = claim;
                x2 = claimingFaction;
                x20 = this;
                x21 = claimingFaction;
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_21409DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Completing claim of unit {0} by faction {1}" /* string literal */);
            *(0x3B0BEDC) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_21409DC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21409EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21409EC:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2140A50;
            }
            if (claim == 0) {
                x0 = t1;
                goto L_2140A90;
            }
            if (claimingFaction == 0) {
                x0 = t1;
                goto L_2140A90;
            }
            t2 = System.String.Format("Completing claim of unit {0} by faction {1}" /* string literal */, MEM64(claim + 0x20), MEM64(claimingFaction + 0x18));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(claim + 0x20);
                x23 = t2;
                goto L_2140A38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(claim + 0x20);
            x23 = t2;
            L_2140A38:
            Pixelfactor.IP.LogWrapper.Log(x23, x22, 2);
            goto L_2140A58;
            L_2140A50:
            if (claimingFaction == 0) goto L_2140A90;
            if (claim == 0) goto L_2140A90;
            L_2140A58:
            if (MEM64(claimingFaction + 0x18) == 0) {
                x0 = MEM64(claimingFaction + 0x18);
                goto L_2140A90;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ClaimUnit(MEM64(claimingFaction + 0x18), MEM64(claim + 0x20), 0, 0, 1);
            Pixelfactor.IP.Engine.Claiming.ClaimController.CancelClaimInternal(this, claim); // tail call
            return;
            L_2140A90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2141C28 Offset: 0x2141C28
        public IEnumerable<Claim> get_Claims()
        {
            if ((*(0x3B0BEDD) & 1) != 0) {
                x19 = this;
                goto L_2141C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, Claim>.get_Values()));
            *(0x3B0BEDD) = 1;
            L_2141C54:
            if (this.claimsByUnit == 0) {
                x0 = this.claimsByUnit;
                goto L_2141C74;
            }
            return System.Collections.Generic.Dictionary<object, object>.get_Values(this.claimsByUnit); // tail call
            L_2141C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2141C78 Offset: 0x2141C78
        public float GetClaimChanceOfSuccessForFleet(Unit unit, Faction faction, Fleet fleet, out Claim existingClaim)
        {
            if ((*(0x3B0BEDE) & 1) != 0) {
                x19 = existingClaim;
                x2 = faction;
                x20 = fleet;
                x21 = unit;
                x22 = this;
                x23 = faction;
                x24 = 0x3b0b000;
                x26 = &slot(typeof(UnityEngine.Object));
                x3 = fleet;
                x4 = existingClaim;
                goto L_2141D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ClaimingFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEDE) = 1;
            x24 = 0x3b0b000;
            x26 = &slot(typeof(UnityEngine.Object));
            L_2141D44:
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.Claiming.ClaimController.GetClaim(this, unit);
            MEM64(existingClaim) = t1;
            IL2CPP_WRITE_BARRIER(existingClaim, t1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(existingClaim);
                goto L_2141D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(existingClaim);
            L_2141D7C:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) {
                f8 = ?;
                x0 = t2;
                goto L_21420F0;
            }
            if (MEM64(existingClaim) == 0) {
                f8 = ?;
                x0 = t2;
                goto L_2142120;
            }
            t3 = System.Linq.Enumerable.Any<object>(MEM64(MEM64(existingClaim) + 0x18));
            if ((t3 & 1) == 0) {
                f8 = ?;
                x0 = t3;
                goto L_21420F0;
            }
            if (MEM64(existingClaim) == 0) {
                f8 = ?;
                x0 = t3;
                goto L_2142120;
            }
            if (MEM64(MEM64(existingClaim) + 0x18) == 0) {
                f8 = ?;
                x0 = t3;
                x21 = MEM64(MEM64(existingClaim) + 0x18);
                goto L_2142120;
            }
            if (MEM16(MEM64(MEM64(MEM64(existingClaim) + 0x18)) + 0x12A) == 0) {
                f8 = ?;
                x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
                x21 = MEM64(MEM64(existingClaim) + 0x18);
                goto L_2141DFC;
            }
            f8 = ?;
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
            x10 = (MEM64(MEM64(MEM64(MEM64(existingClaim) + 0x18)) + 0xB0) + 8);
            x21 = MEM64(MEM64(existingClaim) + 0x18);
            x8 = MEM64(MEM64(MEM64(existingClaim) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(existingClaim) + 0x18)) + 0x12A);
            L_2141DE4:
            if (MEM64(x10 - 0x8) == x1) goto L_2141E0C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2141DE4;
            }
            L_2141DFC:
            il2cpp_helper_0xB00148(x21);
            goto L_2141E18;
            L_2141E0C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2141E18:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            f10 = 0;
            f9 = 0;
            x0 = t4;
            x21 = t4;
            x22 = 0;
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<ClaimingFaction>));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_2141E4C:
            f0 = f10;
            L_2141E50:
            if (x21 == 0) goto L_2142124;
            f10 = f0;
            L_2141E58:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_2141E88;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2141E70:
            if (MEM64(x10 - 0x8) == x1) goto L_2141E98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2141E70;
            }
            L_2141E88:
            il2cpp_helper_0xB00148(x21);
            goto L_2141EA4;
            L_2141E98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2141EA4:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2141FB4;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_2141EE4;
            }
            x0 = t5;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2141ECC:
            if (MEM64(x10 - 0x8) == x1) goto L_2141EF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2141ECC;
            }
            L_2141EE4:
            il2cpp_helper_0xB00148(x21);
            goto L_2141F00;
            L_2141EF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2141F00:
            t6 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                x24 = t6;
                goto L_214211C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t6;
                x25 = MEM64(t6 + 0x18);
                goto L_2141F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t6;
            x25 = MEM64(t6 + 0x18);
            L_2141F28:
            t7 = UnityEngine.Object.op_Inequality(x25, faction);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2141FAC;
            }
            t8 = Pixelfactor.IP.Engine.Claiming.ClaimingFaction.GetTimeUntilClaim(x24, MEM64(existingClaim));
            local_8 = t8;
            if ((t8 & 0xff) == 0) {
                x0 = t8;
                goto L_2141E58;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2141F64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2141F64:
            t9 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_2141F90;
            }
            if (local_c >= 0) {
                x0 = t9;
                goto L_2141E58;
            }
            if ((t8 & 0xff) == 0) {
                x0 = t9;
                goto L_2141E58;
            }
            x0 = t9;
            L_2141F90:
            t10 = System.Nullable<float>.get_Value((sp + 8));
            f0 = t10;
            x22 = MEM64(x24 + 0x18);
            goto L_2141E50;
            L_2141FAC:
            f9 = MEM32(x24 + 0x20);
            goto L_2141E4C;
            L_2141FB4:
            x24 = 0;
            L_2141FB8:
            if (x21 == 0) goto L_2142014;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_2141FEC;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_2141FD4:
            if (MEM64(x10 - 0x8) == x1) goto L_2141FFC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2141FD4;
            }
            L_2141FEC:
            il2cpp_helper_0xB00148(x21);
            goto L_2142008;
            L_2141FFC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2142008:
            t11 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2142014:
            if (x24 != 0) goto L_2142128;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2142028;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2142028:
            t12 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t12 & 1) != 0) {
                x0 = t12;
                goto L_21420F0;
            }
            if (f9 != 0) {
                x0 = t12;
                goto L_2142054;
            }
            t13 = Pixelfactor.IP.Engine.Core.FleetExtensions.GetClaimRateMultiplier(fleet);
            f9 = t13;
            L_2142054:
            if (f9 <= 0) goto L_21420EC;
            if (MEM64(existingClaim) == 0) {
                x0 = MEM64(existingClaim);
                goto L_2142120;
            }
            t14 = Pixelfactor.IP.Engine.Claiming.Claim.GetFullTimeToClaim(MEM64(existingClaim), x1);
            if ((t14 & 0xff) == 0) {
                x0 = t14;
                goto L_21420EC;
            }
            if (f10 > (t14 >> 32)) {
                x0 = t14;
                goto L_21420F0;
            }
            if (f10 < 0) {
                x0 = t14;
                goto L_21420EC;
            }
            local_0 = 0;
            System.Nullable<float>.ctor(sp, methodof(System.Nullable<float>..ctor()));
            local_18 = 0;
            t15 = System.Nullable<float>.get_Value((sp + 0x18));
            if (((t15 / ?) + ?) < 0) {
                f8 = 0;
                goto L_21420F0;
            }
            f8 = min(((t15 / ?) + ?), ?);
            goto L_21420F0;
            L_21420EC:
            f8 = 0;
            L_21420F0:
            return x0;
            L_214211C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2142120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2142124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2142128:
            il2cpp_helper_0xAF5570(x24);
            f10 = 0;
            f9 = 0;
            x22 = 0;
            x23 = x0;
            goto L_2142168;
            L_2142168:
            if (x1 != 1) goto L_2142184;
            t16 = __cxa_begin_catch(x23);
            t17 = __cxa_end_catch(t16);
            x0 = t17;
            x24 = MEM64(t16);
            goto L_2141FB8;
            L_2142184:
            if (x21 == 0) {
                x24 = 0;
                goto L_21421E4;
            }
            x24 = 0;
            L_214218C:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_21421BC;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_21421A4:
            if (MEM64(x10 - 0x8) == x1) goto L_21421CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21421A4;
            }
            L_21421BC:
            il2cpp_helper_0xB00148(x21);
            goto L_21421D8;
            L_21421CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21421D8:
            t18 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21421E4:
            if (x24 != 0) goto L_21421F0;
            _Unwind_Resume(x23);
            L_21421F0:
            il2cpp_helper_0xAF5570(x24);
            if (x21 != 0) {
                x23 = x0;
                goto L_214218C;
            }
            x23 = x0;
            goto L_21421E4;
        }

        // RVA: 0x2142324 Offset: 0x2142324
        public void .ctor()
        {
            if ((*(0x3B0BEDF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<Unit, Claim>));
                goto L_2142364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, Claim>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<Unit, Claim>));
            *(0x3B0BEDF) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<Unit, Claim>));
            L_2142364:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21423AC;
            System.Collections.Generic.Dictionary<object, object>.ctor(x0, 10);
            this.claimsByUnit = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_21423AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
