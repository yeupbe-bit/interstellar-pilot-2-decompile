// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.Bounty
// TypeDefIndex: 2040
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.Bounty
{
    public class FactionBountyBoard : MonoBehaviour
    {
        // ---- Fields ----
        private float lastChangedTime; // 0x18
        private Faction faction; // 0x20
        private List<FactionBountyItem> bountyItems; // 0x28

        // ---- Methods ----

        // RVA: 0x210E828 Offset: 0x210E828
        public List<FactionBountyItem> get_BountyItems()
        {
            return this.bountyItems;
        }

        // RVA: 0x210E830 Offset: 0x210E830
        public void set_BountyItems(List<FactionBountyItem> value)
        {
            this.bountyItems = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x210E838 Offset: 0x210E838
        public void RemoveBountyPlacedByFaction(Faction faction)
        {
            if ((*(0x3B0BCD2) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_210E894;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCD2) = 1;
            L_210E894:
            if (this.bountyItems == 0) {
                x0 = this.bountyItems;
                goto L_210E924;
            }
            x0 = this.bountyItems;
            x21 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.RemoveAt()));
            L_210E8B8:
            if (x21 >= MEM32(x0 + 0x18)) goto L_210E928;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_210E924;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(t1 + 0x10);
                goto L_210E8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(t1 + 0x10);
            L_210E8EC:
            t2 = UnityEngine.Object.op_Equality(x22, faction);
            if ((t2 & 1) == 0) goto L_210E918;
            if (this.bountyItems == 0) {
                x0 = this.bountyItems;
                goto L_210E924;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.bountyItems, x21);
            x21 = (x21 - 1);
            L_210E918:
            if (this.bountyItems != 0) {
                x0 = this.bountyItems;
                x21 = (x21 + 1);
                goto L_210E8B8;
            }
            x0 = this.bountyItems;
            L_210E924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210E928:
            return;
        }

        // RVA: 0x210E93C Offset: 0x210E93C
        internal FactionBountyItem AddBounty(Faction source, Person pilot, int bounty, Nullable<double> timeOfSighting)
        {
            if ((*(0x3B0BCD3) & 1) != 0) {
                x1 = source;
                x19 = this;
                x2 = pilot;
                x20 = x5;
                x21 = timeOfSighting;
                x23 = bounty;
                x24 = source;
                x25 = pilot;
                x26 = &slot(typeof(UnityEngine.Object));
                x3 = bounty;
                x4 = timeOfSighting;
                goto L_210E9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("AddBounty: required valid pilot" /* string literal */);
            *(0x3B0BCD3) = 1;
            x20 = x5;
            x26 = &slot(typeof(UnityEngine.Object));
            L_210E9C0:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_210E9D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_210E9D0:
            t1 = UnityEngine.Object.op_Inequality(pilot, 0);
            if ((t1 & 1) == 0) goto L_210EA14;
            if (bounty < 1) goto L_210EA44;
            t2 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyBoard.GetExistingBounty(this, pilot, source);
            if (t2 == 0) goto L_210EA4C;
            MEM32(t2 + 0x20) = (MEM32(t2 + 0x20) + bounty);
            x22 = t2;
            goto L_210EAFC;
            L_210EA14:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("AddBounty: required valid pilot" /* string literal */);
                goto L_210EA34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("AddBounty: required valid pilot" /* string literal */);
            L_210EA34:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_210EA44:
            x22 = 0;
            goto L_210EB0C;
            L_210EA4C:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem));
            if (x0 == 0) goto L_210EB28;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = pilot;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), pilot);
            MEM64(x0 + 0x10) = source;
            MEM32((x0 + 0x10) + 0x10) = bounty;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), source);
            if (this.bountyItems == 0) {
                x0 = this.bountyItems;
                goto L_210EB28;
            }
            MEM32(this.bountyItems + 0x1C) = (MEM32(this.bountyItems + 0x1C) + 1);
            if (MEM64(this.bountyItems + 0x10) == 0) {
                x0 = this.bountyItems;
                goto L_210EB28;
            }
            if (MEM64(this.bountyItems + 0x18) >= MEM32(MEM64(this.bountyItems + 0x10) + 0x18)) {
                x0 = this.bountyItems;
                x22 = x0;
                x9 = methodof(System.Collections.Generic.List<FactionBountyItem>.Add());
                goto L_210EAE8;
            }
            MEM32(this.bountyItems + 0x18) = (MEM64(this.bountyItems + 0x18) + 1);
            MEM64((MEM64(this.bountyItems + 0x10) + MEM64(this.bountyItems + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.bountyItems + 0x10) + MEM64(this.bountyItems + 0x18)) + 0x20), x0);
            x22 = x0;
            goto L_210EAFC;
            L_210EAE8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_210EAFC:
            MEM64(x22 + 0x48) = timeOfSighting;
            MEM64(x22 + 0x50) = x20;
            t3 = UnityEngine.Time.get_time();
            this.lastChangedTime = t3;
            L_210EB0C:
            return x22;
            L_210EB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210ED20 Offset: 0x210ED20
        public bool RemoveBounty(FactionBountyItem item)
        {
            if ((*(0x3B0BCD4) & 1) != 0) {
                x1 = item;
                x19 = this;
                x20 = item;
                goto L_210ED50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.Remove()));
            *(0x3B0BCD4) = 1;
            L_210ED50:
            if (this.bountyItems == 0) {
                x0 = this.bountyItems;
                goto L_210ED8C;
            }
            t1 = System.Collections.Generic.List<object>.Remove(this.bountyItems, item);
            t2 = UnityEngine.Time.get_time();
            this.lastChangedTime = t2;
            return (t1 & 1);
            L_210ED8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210ED90 Offset: 0x210ED90
        public bool HasAnyBounty()
        {
            if ((*(0x3B0BCD5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_210EDBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            *(0x3B0BCD5) = 1;
            L_210EDBC:
            if (this.bountyItems == 0) goto L_210EDDC;
            return (MEM32(this.bountyItems + 0x18) > 0 ? 1 : 0);
            L_210EDDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210EB2C Offset: 0x210EB2C
        public FactionBountyItem GetExistingBounty(Person pilot, Faction sourceFaction)
        {
            if ((*(0x3B0BCD6) & 1) != 0) {
                x1 = pilot;
                x19 = sourceFaction;
                x2 = sourceFaction;
                x20 = pilot;
                x21 = this;
                x22 = 0x3b0b000;
                goto L_210EB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCD6) = 1;
            x22 = 0x3b0b000;
            L_210EB9C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.bountyItems == 0) {
                x0 = this.bountyItems;
                goto L_210EC90;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bountyItems);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_210EBE8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_210EC58;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_210EC8C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x23 + 0x18);
                goto L_210EC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x23 + 0x18);
            L_210EC14:
            t3 = UnityEngine.Object.op_Equality(x21, pilot);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_210EBE8;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x23 + 0x10);
                goto L_210EC3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x23 + 0x10);
            L_210EC3C:
            t4 = UnityEngine.Object.op_Equality(x21, sourceFaction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_210EBE8;
            }
            x0 = t4;
            x19 = 4;
            goto L_210EC60;
            L_210EC58:
            x19 = 5;
            x23 = 0;
            L_210EC60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_210EC6C:
            return (x19 == 4 ? x23 : 0);
            L_210EC8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210EC90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210ECA8;
            L_210ECA8:
            if (x1 != 1) {
                x19 = x0;
                goto L_210ECE0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_210ECE8;
            }
            x19 = 0;
            x23 = 0;
            goto L_210EC6C;
            L_210ECE0:
            x20 = 0;
            goto L_210ECF4;
            L_210ECE8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_210ECF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_210ED0C;
            _Unwind_Resume(x19);
            L_210ED0C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210EDE0 Offset: 0x210EDE0
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x210EDE8 Offset: 0x210EDE8
        public void set_Faction(Faction value)
        {
            this.faction = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x210EDF0 Offset: 0x210EDF0
        public float get_LastChangedTime()
        {
            return this;
        }

        // RVA: 0x210EDF8 Offset: 0x210EDF8
        public void TrimInvalids()
        {
            if ((*(0x3B0BCD7) & 1) != 0) {
                x19 = this;
                goto L_210EE40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Item()));
            *(0x3B0BCD7) = 1;
            L_210EE40:
            if (this.bountyItems == 0) {
                x0 = this.bountyItems;
                goto L_210EEA4;
            }
            x0 = this.bountyItems;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Item()));
            x22 = &slot(methodof(System.Collections.Generic.List<FactionBountyItem>.RemoveAt()));
            L_210EE5C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_210EEA8;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) goto L_210EE80;
            t2 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(t1);
            if ((t2 & 1) != 0) goto L_210EE98;
            L_210EE80:
            if (this.bountyItems == 0) {
                x0 = this.bountyItems;
                goto L_210EEA4;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.bountyItems, x20);
            x20 = (x20 - 1);
            L_210EE98:
            if (this.bountyItems != 0) {
                x0 = this.bountyItems;
                x20 = (x20 + 1);
                goto L_210EE5C;
            }
            x0 = this.bountyItems;
            L_210EEA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210EEA8:
            return;
        }

        // RVA: 0x210EF68 Offset: 0x210EF68
        public void .ctor()
        {
            if ((*(0x3B0BCD8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionBountyItem>));
                goto L_210EFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionBountyItem>));
            *(0x3B0BCD8) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionBountyItem>));
            L_210EFA8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_210EFEC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.bountyItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_210EFEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
