// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1123
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Person : MonoBehaviour
    {
        // ---- Fields ----
        public string CustomTitle; // 0x18
        public int Seed; // 0x20
        public AvatarProfile AvatarProfile; // 0x28
        private PilotRankingSystemRank rankingSystemRank; // 0x30
        public PilotRank Rank; // 0x38
        public int Deaths; // 0x40
        private Person.FactionChangedHandler FactionChanged; // 0x48
        private int kills; // 0x50
        private NpcPilot npcPilot; // 0x58
        public DialogBase CommsHandler; // 0x60
        private Unit currentUnit; // 0x68
        public bool DestroyGameObjectOnKill; // 0x70
        public DialogProfile DialogProfile; // 0x78
        private EngineASX engine; // 0x80
        private Faction faction; // 0x88
        private bool hasInit; // 0x90
        public bool IsMale; // 0x91
        public float Properness; // 0x94
        public float Aggression; // 0x98
        public float Greed; // 0x9C
        public string CustomName; // 0xA0
        public string CustomShortName; // 0xA8
        private bool hasGeneratedName; // 0xB0
        private int generatedFirstNameId; // 0xB4
        private int generatedLastNameId; // 0xB8
        public int UniqueId; // 0xBC
        public bool IsAutoPilot; // 0xC0
        private string <Name>k__BackingField; // 0xC8
        private string <ShortName>k__BackingField; // 0xD0
        private static StringBuilder nameBuilder; // 0x0

        // ---- Methods ----

        // RVA: 0x1F20144 Offset: 0x1F20144
        public void add_FactionChanged(Person.FactionChangedHandler value)
        {
            if ((*(0x3B0AB95) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F20178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Person.FactionChangedHandler));
            *(0x3B0AB95) = 1;
            L_1F20178:
            x20 = (this + 0x48);
            x21 = this.FactionChanged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Person.FactionChangedHandler));
            L_1F20184:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F201AC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F201D8;
            }
            x8 = t1;
            L_1F201AC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F20184;
            }
            return;
            L_1F201D8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F201E0 Offset: 0x1F201E0
        public void remove_FactionChanged(Person.FactionChangedHandler value)
        {
            if ((*(0x3B0AB96) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F20214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Person.FactionChangedHandler));
            *(0x3B0AB96) = 1;
            L_1F20214:
            x20 = (this + 0x48);
            x21 = this.FactionChanged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Person.FactionChangedHandler));
            L_1F20220:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F20248;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F20274;
            }
            x8 = t1;
            L_1F20248:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F20220;
            }
            return;
            L_1F20274:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F2027C Offset: 0x1F2027C
        public int GetTotalBounty()
        {
            if ((*(0x3B0AB97) & 1) != 0) {
                x19 = this;
                goto L_1F202D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            *(0x3B0AB97) = 1;
            L_1F202D4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F20380;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetBountiesOnPerson(this.engine, this);
            if (t1 == 0) goto L_1F20360;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            x0 = t2;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            L_1F2031C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F20350;
            }
            if (0x3b0a000 == 0) {
                x0 = t3;
                goto L_1F2037C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(0x3b0a000);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2031C;
            }
            x0 = t4;
            x19 = (*(0x3B0A020) + x19);
            goto L_1F2031C;
            L_1F20350:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            goto L_1F20364;
            L_1F20360:
            x19 = 0;
            L_1F20364:
            return x19;
            L_1F2037C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F20380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2038C;
            L_1F2038C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F203C8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1F20364;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1F203C8:
            x21 = 0;
            goto L_1F203D4;
            L_1F203D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F203F4;
            _Unwind_Resume(x20);
            L_1F203F4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F20400 Offset: 0x1F20400
        public Unit get_CurrentUnit()
        {
            return this.currentUnit;
        }

        // RVA: 0x1F20408 Offset: 0x1F20408
        public void set_CurrentUnit(Unit value)
        {
            if ((*(0x3B0AB98) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F2045C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot place a pilot on a unit without UnitComponentHolder component" /* string literal */);
            *(0x3B0AB98) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F2045C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.currentUnit;
                goto L_1F20470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.currentUnit;
            L_1F20470:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F2050C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F20494;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F20494:
            t2 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t2 & 1) == 0) goto L_1F2051C;
            if (value == 0) {
                x0 = t2;
                goto L_1F2053C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(value + 0x88);
                goto L_1F204C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(value + 0x88);
            L_1F204C0:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F2051C;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot place a pilot on a unit without UnitComponentHolder component" /* string literal */);
                goto L_1F204F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot place a pilot on a unit without UnitComponentHolder component" /* string literal */);
            L_1F204F4:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_1F2050C:
            return;
            L_1F2051C:
            Pixelfactor.IP.Engine.Person.SetCurrentUnitInternal(x19, value);
            Pixelfactor.IP.Engine.Person.SetParent(x19); // tail call
            return;
            L_1F2053C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F20A08 Offset: 0x1F20A08
        public Unit get_RootUnit()
        {
            if ((*(0x3B0AB99) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F20A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB99) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F20A3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1F20A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentUnit;
            L_1F20A50:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F20A7C;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1F20A8C;
            }
            return Pixelfactor.IP.Engine.Unit.GetRootUnit(this.currentUnit); // tail call
            L_1F20A7C:
            return 0;
            L_1F20A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F20A90 Offset: 0x1F20A90
        public bool get_IsLocalPlayer()
        {
            if ((*(0x3B0AB9A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F20AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB9A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F20AC4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1F20AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.engine;
            L_1F20AD8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F20B58;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F20B68;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x4B0);
                goto L_1F20B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.engine + 0x4B0);
            L_1F20B08:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F20B58;
            if (this.engine == 0) {
                x0 = t2;
                goto L_1F20B68;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = t2;
                goto L_1F20B68;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.engine + 0x4B0) + 0x48);
                goto L_1F20B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.engine + 0x4B0) + 0x48);
            L_1F20B40:
            return UnityEngine.Object.op_Equality(x20, this); // tail call
            L_1F20B58:
            return 0;
            L_1F20B68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F20B6C Offset: 0x1F20B6C
        public bool get_IsPilot()
        {
            if ((*(0x3B0AB9B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F20BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB9B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F20BA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1F20BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnit;
            L_1F20BB4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F20C34;
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_1F20C44;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.currentUnit + 0x88);
                goto L_1F20BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.currentUnit + 0x88);
            L_1F20BE4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F20C34;
            if (this.currentUnit == 0) {
                x0 = t2;
                goto L_1F20C44;
            }
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = t2;
                goto L_1F20C44;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x140);
                goto L_1F20C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x140);
            L_1F20C1C:
            return UnityEngine.Object.op_Equality(x20, this); // tail call
            L_1F20C34:
            return 0;
            L_1F20C44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F20C48 Offset: 0x1F20C48
        public void set_IsPilot(bool value)
        {
            if ((*(0x3B0AB9C) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F20C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot set pilot as no current unit or unit is not pilottable" /* string literal */);
            *(0x3B0AB9C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F20C9C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.currentUnit;
                goto L_1F20CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.currentUnit;
            L_1F20CB0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((value & 1) == 0) {
                x0 = t1;
                goto L_1F20D10;
            }
            if ((t1 & 1) == 0) goto L_1F20DF0;
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_1F20E2C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.currentUnit + 0x88);
                goto L_1F20CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.currentUnit + 0x88);
            L_1F20CE4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F20DF0;
            if (this.currentUnit == 0) {
                x0 = t2;
                goto L_1F20E2C;
            }
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_1F20E2C;
            }
            goto L_1F20DCC;
            L_1F20D10:
            if ((x0 & 1) == 0) goto L_1F20DE0;
            if (this.currentUnit == 0) goto L_1F20E2C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.currentUnit + 0x88);
                goto L_1F20D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.currentUnit + 0x88);
            L_1F20D30:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F20DE0;
            if (this.currentUnit == 0) {
                x0 = t3;
                goto L_1F20E2C;
            }
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = t3;
                goto L_1F20E2C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x140);
                goto L_1F20D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x140);
            L_1F20D68:
            t4 = UnityEngine.Object.op_Equality(x20, this);
            if ((t4 & 1) == 0) goto L_1F20DE0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.npcPilot;
                goto L_1F20D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.npcPilot;
            L_1F20D90:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F20DB8;
            }
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_1F20E2C;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnit(this.npcPilot, 0);
            L_1F20DB8:
            if (this.currentUnit == 0) goto L_1F20E2C;
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_1F20E2C;
            }
            L_1F20DCC:
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(this.currentUnit + 0x88), 0); // tail call
            return;
            L_1F20DE0:
            return;
            L_1F20DF0:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cannot set pilot as no current unit or unit is not pilottable" /* string literal */);
                goto L_1F20E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cannot set pilot as no current unit or unit is not pilottable" /* string literal */);
            L_1F20E10:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F20E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F20E30 Offset: 0x1F20E30
        public string GetShortNameElseLong()
        {
            t1 = System.String.IsNullOrWhiteSpace(this.<ShortName>k__BackingField);
            return MEM64(this[((t1 & 1) != 0 ? 0xc8 : 0xd0)]);
        }

        // RVA: 0x1F20E60 Offset: 0x1F20E60
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x1F20E68 Offset: 0x1F20E68
        public void set_Faction(Faction value)
        {
            if ((*(0x3B0AB9D) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F20EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB9D) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F20EA4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x88);
                x22 = this.faction;
                goto L_1F20EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x88);
            x22 = this.faction;
            L_1F20EBC:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F20EFC;
            this.faction = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            Pixelfactor.IP.Engine.Person.OnFactionChanged(this, this.faction); // tail call
            return;
            L_1F20EFC:
            return;
        }

        // RVA: 0x1F21000 Offset: 0x1F21000
        public void SetFactionOnly(Faction newFaction)
        {
            this.faction = newFaction;
            IL2CPP_WRITE_BARRIER((this + 0x88), newFaction); // tail call
            return;
        }

        // RVA: 0x1F1B81C Offset: 0x1F1B81C
        public Sector get_Sector()
        {
            if ((*(0x3B0AB9E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F1B850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB9E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F1B850:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1F1B864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentUnit;
            L_1F1B864:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F1B88C;
            }
            if (this.currentUnit == 0) {
                x0 = 0;
                goto L_1F1B898;
            }
            x0 = MEM64(this.currentUnit + 0x20);
            L_1F1B88C:
            return x0;
            L_1F1B898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21008 Offset: 0x1F21008
        public bool get_IsInActiveSector()
        {
            if ((*(0x3B0AB9F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F2103C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB9F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F2103C:
            t1 = Pixelfactor.IP.Engine.Person.get_Sector(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F2105C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F2105C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F21088;
            t3 = Pixelfactor.IP.Engine.Person.get_Sector(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F21098;
            }
            return Pixelfactor.IP.Engine.Sector.get_IsActive(t3); // tail call
            L_1F21088:
            return 0;
            L_1F21098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21140 Offset: 0x1F21140
        public void RandomizeNameAndPersonalityAndAssignDialog()
        {
            if ((*(0x3B0ABA0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F21174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0ABA0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F21174:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F21184;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F21184:
            if (*(0x3B07B16) != 0) goto L_1F211A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F211A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F211B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F211B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F21220;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F21220;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F21220;
            if (this.engine == 0) goto L_1F21220;
            Pixelfactor.IP.Engine.Person.RandomizeGenderAndName(this, MEM64(this.engine + 0x390), x2);
            Pixelfactor.IP.Engine.Person.RandomizePersonality(this);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F21220;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetDialogProfileForPerson(this.engine, this);
            this.DialogProfile = t1;
            IL2CPP_WRITE_BARRIER((this + 0x78), t1); // tail call
            return;
            L_1F21220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21274 Offset: 0x1F21274
        public void RandomizePersonality()
        {
            t1 = UnityEngine.Random.get_value();
            this.Properness = t1;
            t2 = UnityEngine.Random.get_value();
            this.Aggression = t2;
            t3 = UnityEngine.Random.get_value();
            this.Greed = t3;
            return;
        }

        // RVA: 0x1F212A8 Offset: 0x1F212A8
        public void SyncPersonalityWithFaction(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_1F212C8;
            }
            this.Aggression = MEM32(faction + 0x14C);
            this.Greed = MEM32(faction + 0x154);
            return;
            L_1F212C8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F21224 Offset: 0x1F21224
        public void RandomizeGenderAndName(float probabilityOfMale, CharacterNames characterNames)
        {
            t1 = UnityEngine.Random.get_value();
            this.IsMale = (t1 < 0 ? 1 : 0);
            if (probabilityOfMale == 0) goto L_1F21270;
            Pixelfactor.IP.Engine.CharacterNames.GenerateName(probabilityOfMale, this); // tail call
            return;
            L_1F21270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F212EC Offset: 0x1F212EC
        public void AssignRandomSeed()
        {
            t1 = UnityEngine.Random.Range(0, 0x7fffffff);
            this.Seed = t1;
            return;
        }

        // RVA: 0x1F21310 Offset: 0x1F21310
        public void Init()
        {
            if ((*(0x3B0ABA1) & 1) != 0) {
                x19 = this;
                goto L_1F2134C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABA1) = 1;
            L_1F2134C:
            if (this.hasInit != 0) goto L_1F214B4;
            if (((this.Seed >> 31) & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F21378;
            }
            t1 = UnityEngine.Random.Range(0, 0x7fffffff);
            this.Seed = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F21378:
            Pixelfactor.IP.Engine.Person.FindNpcPilot(this);
            this.hasInit = 1;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F21398;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F21398:
            if (*(0x3B067FB) != 0) goto L_1F213B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F213B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F213D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F213D4:
            Pixelfactor.IP.Engine.Person.set_Engine(this, MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.npcPilot;
                goto L_1F213F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.npcPilot;
            L_1F213F8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F2141C;
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_1F214C4;
            }
            Pixelfactor.IP.Engine.NpcPilot.Init(this.npcPilot);
            L_1F2141C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F21430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.faction;
            L_1F21430:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F21450;
            Pixelfactor.IP.Engine.Person.OnFactionChanged(this, 0);
            L_1F21450:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x78);
                x21 = this.DialogProfile;
                goto L_1F21468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x78);
            x21 = this.DialogProfile;
            L_1F21468:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F214B4;
            if (this.DialogProfile == 0) {
                x0 = t4;
                goto L_1F214C4;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F214C4;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetDialogProfileById(this.engine, MEM32(this.DialogProfile + 0x28));
            MEM64(x20) = t5;
            IL2CPP_WRITE_BARRIER(x20, t5); // tail call
            return;
            L_1F214B4:
            return;
            L_1F214C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F216A4 Offset: 0x1F216A4
        public void AutoAssignDialogProfileIfNone()
        {
            if ((*(0x3B0ABA2) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F216E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABA2) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F216E8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x78);
                x21 = this.DialogProfile;
                goto L_1F21700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x78);
            x21 = this.DialogProfile;
            L_1F21700:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F21794;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F2172C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F2172C:
            if (*(0x3B067FB) != 0) goto L_1F2174C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F2174C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F21760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F21760:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F217A4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetDialogProfileForPerson(MEM64(MEM64(x0 + 0xB8) + 0x10), this);
            this.DialogProfile = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_1F21794:
            return;
            L_1F217A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F214C8 Offset: 0x1F214C8
        public void FindNpcPilot()
        {
            if ((*(0x3B0ABA3) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F2150C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABA3) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F2150C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x58);
                x21 = this.npcPilot;
                goto L_1F21524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x58);
            x21 = this.npcPilot;
            L_1F21524:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F21568;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.npcPilot = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_1F21568:
            return;
        }

        // RVA: 0x1F217A8 Offset: 0x1F217A8
        public void AutoAssignName()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1F217CC;
            }
            if (MEM64(this.engine + 0x390) == 0) {
                x0 = MEM64(this.engine + 0x390);
                x1 = this;
                goto L_1F217CC;
            }
            Pixelfactor.IP.Engine.CharacterNames.GenerateName(MEM64(this.engine + 0x390), this); // tail call
            return;
            L_1F217CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F212CC Offset: 0x1F212CC
        public void AutoAssignName(CharacterNames characterNames)
        {
            if (characterNames == 0) {
                x0 = this;
                x1 = characterNames;
                goto L_1F212E4;
            }
            Pixelfactor.IP.Engine.CharacterNames.GenerateName(characterNames, this); // tail call
            return;
            L_1F212E4:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F217D0 Offset: 0x1F217D0
        public void NotifyPilotStatusChanged(UnitComponentHolder ship)
        {
            if ((*(0x3B0ABA4) & 1) != 0) {
                x1 = ship;
                x19 = this;
                x20 = ship;
                goto L_1F21804;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABA4) = 1;
            L_1F21804:
            t1 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(this);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F21888;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_IsPilot(this);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F21838;
            }
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1F218EC;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(this.currentUnit, this.faction);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F21838:
            if (ship == 0) goto L_1F218EC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.engine;
                x22 = MEM64(ship + 0x140);
                goto L_1F21854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.engine;
            x22 = MEM64(ship + 0x140);
            L_1F21854:
            t3 = UnityEngine.Object.op_Equality(x22, this);
            if (x21 == 0) {
                x0 = t3;
                goto L_1F218EC;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyLocalPlayerChangedPilotting(x21, ship, (t3 & 1)); // tail call
            return;
            L_1F21888:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.npcPilot;
                goto L_1F2189C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.npcPilot;
            L_1F2189C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F218DC;
            t5 = Pixelfactor.IP.Engine.Person.get_IsPilot(this);
            if (this.npcPilot == 0) {
                x0 = t5;
                goto L_1F218EC;
            }
            Pixelfactor.IP.Engine.NpcPilot.OnPilotStatusChanged(this.npcPilot, (t5 & 1)); // tail call
            return;
            L_1F218DC:
            return;
            L_1F218EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F218F0 Offset: 0x1F218F0
        public bool TryKill()
        {
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F2192C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.OnAboutToKillPerson(this.engine, this);
            if ((t1 & 1) == 0) goto L_1F21920;
            Pixelfactor.IP.Engine.Person.Kill(this);
            x0 = 1;
            goto L_1F21924;
            L_1F21920:
            x0 = 0;
            L_1F21924:
            return x0;
            L_1F2192C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21930 Offset: 0x1F21930
        public void Kill()
        {
            t1 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(this);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_1F21950;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F21980;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyLocalPlayerKilled(this.engine);
            L_1F21950:
            this.Deaths = (this.Deaths + 1);
            Pixelfactor.IP.Engine.Person.TryRemoveSpeedModelRequests(this);
            if (this.DestroyGameObjectOnKill == 0) goto L_1F21978;
            Pixelfactor.IP.Engine.Person.SafeDestroy(this); // tail call
            return;
            L_1F21978:
            return;
            L_1F21980:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21A80 Offset: 0x1F21A80
        public void SafeDestroy()
        {
            if ((*(0x3B0ABA5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F21AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABA5) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F21AB4:
            Pixelfactor.IP.Engine.Person.Cleanup(this);
            t1 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F21AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F21AE0:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
        }

        // RVA: 0x1F21984 Offset: 0x1F21984
        public void TryRemoveSpeedModelRequests()
        {
            if ((*(0x3B0ABA6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F219B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABA6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F219B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1F219CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.engine;
            L_1F219CC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F21A70;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F21A7C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x480);
                goto L_1F219FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.engine + 0x480);
            L_1F219FC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F21A70;
            if (this.engine == 0) {
                x0 = t2;
                goto L_1F21A7C;
            }
            if (MEM64(this.engine + 0x480) == 0) {
                x0 = t2;
                goto L_1F21A7C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.engine + 0x480) + 0x258);
                goto L_1F21A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.engine + 0x480) + 0x258);
            L_1F21A34:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F21A70;
            if (this.engine == 0) {
                x0 = t3;
                goto L_1F21A7C;
            }
            if (MEM64(this.engine + 0x480) == 0) {
                x0 = t3;
                goto L_1F21A7C;
            }
            if (MEM64(MEM64(this.engine + 0x480) + 0x258) == 0) {
                x0 = MEM64(MEM64(this.engine + 0x480) + 0x258);
                goto L_1F21A7C;
            }
            Pixelfactor.IP.Engine.SpeechModel.RemoveRequestsFromPilotWhereNotDeathMessage(MEM64(MEM64(this.engine + 0x480) + 0x258), this); // tail call
            return;
            L_1F21A70:
            return;
            L_1F21A7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21CE8 Offset: 0x1F21CE8
        public void FindCurrentUnit()
        {
            if ((*(0x3B0ABA7) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
                goto L_1F21D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
            *(0x3B0ABA7) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
            L_1F21D1C:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(this, t2); // tail call
            return;
        }

        // RVA: 0x1F20844 Offset: 0x1F20844
        public void SetParent()
        {
            if ((*(0x3B0ABA8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F20878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABA8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F20878:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F2089C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F2089C:
            t2 = UnityEngine.Object.op_Implicit(x20);
            if ((t2 & 1) == 0) goto L_1F209DC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1F208C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnit;
            L_1F208C0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F20A04;
            }
            t5 = UnityEngine.GameObject.get_transform(t4);
            if ((t3 & 1) == 0) {
                x0 = t5;
                x20 = t5;
                goto L_1F209E8;
            }
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1F20A04;
            }
            t6 = UnityEngine.Component.get_gameObject(this.currentUnit);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F20A04;
            }
            t7 = UnityEngine.GameObject.get_transform(t6);
            if (t5 == 0) {
                x0 = t7;
                goto L_1F20A04;
            }
            UnityEngine.Transform.SetParent(t5, t7);
            t8 = UnityEngine.Component.get_transform(this);
            if (*(0x3B0666F) != 0) {
                x0 = t8;
                x20 = t8;
                goto L_1F20954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t8;
            L_1F20954:
            if (x20 == 0) goto L_1F20A04;
            UnityEngine.Transform.set_localPosition(x20, 0);
            t9 = UnityEngine.Component.get_transform(this);
            if (*(0x3B06670) != 0) {
                x0 = t9;
                x19 = t9;
                goto L_1F209AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x19 = t9;
            L_1F209AC:
            if (x19 == 0) goto L_1F20A04;
            UnityEngine.Transform.set_localRotation(x19, 0); // tail call
            return;
            L_1F209DC:
            return;
            L_1F209E8:
            if (x20 == 0) goto L_1F20A04;
            UnityEngine.Transform.SetParent(x20, 0); // tail call
            return;
            L_1F20A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21D44 Offset: 0x1F21D44
        public void RaiseDialogEventRandomly(DialogEvent dialogEvent, float additionalDelay = 0, Nullable<DialogRequestArguments> args, Nullable<float> probabilityMultiplier)
        {
            if ((*(0x3B0ABA9) & 1) != 0) {
                f8 = f0;
                x1 = dialogEvent;
                x19 = args;
                x2 = additionalDelay;
                x20 = additionalDelay;
                x21 = dialogEvent;
                x22 = this;
                x23 = probabilityMultiplier;
                x3 = args;
                x4 = probabilityMultiplier;
                goto L_1F21D9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0ABA9) = 1;
            f8 = f0;
            L_1F21D9C:
            t1 = Pixelfactor.IP.Engine.Person.get_IsInActiveSector(this);
            if ((t1 & 1) == 0) goto L_1F21E04;
            t2 = UnityEngine.Random.get_value();
            if (dialogEvent == 0) goto L_1F21E1C;
            if (t2 >= 0) goto L_1F21E04;
            Pixelfactor.IP.Engine.Person.RaiseDialogEvent(this, dialogEvent, additionalDelay, args); // tail call
            return;
            L_1F21E04:
            return;
            L_1F21E1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21E20 Offset: 0x1F21E20
        public void RaiseDialogEvent(DialogEvent dialogEvent, float additionalDelay = 0, Nullable<DialogRequestArguments> args)
        {
            if ((*(0x3B0ABAA) & 1) != 0) {
                f8 = f0;
                x1 = dialogEvent;
                x19 = dialogEvent;
                x2 = additionalDelay;
                x20 = args;
                x21 = additionalDelay;
                x22 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = args;
                goto L_1F21E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABAA) = 1;
            f8 = f0;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F21E7C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = this.DialogProfile;
                goto L_1F21E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = this.DialogProfile;
            L_1F21E90:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_1F21FC8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = this.currentUnit;
                goto L_1F21EB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = this.currentUnit;
            L_1F21EB8:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_1F21FC8;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1F21FE0;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(this.currentUnit);
            if ((t3 & 1) != 0) goto L_1F21EF4;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1F21FE0;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsScannedByPlayer(this.currentUnit);
            if ((t4 & 1) == 0) goto L_1F21FC8;
            L_1F21EF4:
            if (this.DialogProfile == 0) {
                x0 = this.DialogProfile;
                goto L_1F21FE0;
            }
            t5 = Pixelfactor.IP.Engine.DialogProfile.GetDialogEventHandler(this.DialogProfile, dialogEvent);
            if (t5 == 0) goto L_1F21FC8;
            if (this.engine == 0) {
                x0 = this.engine;
                x3 = t5;
                goto L_1F21FE0;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.RequestSpeech(this.engine, this, dialogEvent, t5, additionalDelay, args);
            if (t6 == 0) goto L_1F21FC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t6;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F21F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t6;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F21F54:
            if (*(0x3B067FB) != 0) goto L_1F21F74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F21F74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F21F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F21F88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F21FE0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_1F21FE0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0x50);
                goto L_1F21FB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0x50);
            L_1F21FB0:
            t7 = UnityEngine.Object.op_Equality(dialogEvent, x21);
            MEM8(x20 + 0x50) = (t7 & 1);
            L_1F21FC8:
            return;
            L_1F21FE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F20540 Offset: 0x1F20540
        private void SetCurrentUnitInternal(Unit value)
        {
            if ((*(0x3B0ABAB) & 1) != 0) {
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F20594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABAB) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F20594:
            MEM64((this + 0x68)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.currentUnit;
                x21 = (this + 0x68);
                goto L_1F205BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.currentUnit;
            x21 = (this + 0x68);
            L_1F205BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F205F8;
            if (x20 == 0) {
                x0 = t1;
                goto L_1F20840;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t1;
                goto L_1F20840;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0xE0) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0xE0);
                goto L_1F20840;
            }
            System.Collections.Generic.List<object>.Remove(MEM64(MEM64(x20 + 0x88) + 0xE0), this);
            L_1F205F8:
            t2 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(this);
            if ((t2 & 1) == 0) goto L_1F20618;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F20840;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyLocalPlayerChangedCurrentUnit(this.engine, x20);
            L_1F20618:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_1F2062C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21);
            L_1F2062C:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F206A8;
            if (MEM64(x21) == 0) {
                x0 = t3;
                goto L_1F20840;
            }
            if (MEM64(MEM64(x21) + 0x88) == 0) {
                x0 = t3;
                goto L_1F20840;
            }
            if (MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0);
                goto L_1F20840;
            }
            MEM32(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0);
                goto L_1F20840;
            }
            if (MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0);
                x9 = methodof(System.Collections.Generic.List<Person>.Add());
                goto L_1F206E8;
            }
            MEM32(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x10) + MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x18)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x10) + MEM64(MEM64(MEM64(MEM64(x21) + 0x88) + 0xE0) + 0x18)) + 0x20), this);
            goto L_1F206FC;
            L_1F206A8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.npcPilot;
                goto L_1F206BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.npcPilot;
            L_1F206BC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F207B8;
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_1F20840;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnitComponents(this.npcPilot, 0);
            goto L_1F207B8;
            L_1F206E8:
            System.Collections.Generic.List<object>.AddWithResize(x0, this);
            L_1F206FC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.npcPilot;
                goto L_1F20710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.npcPilot;
            L_1F20710:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1F20740;
            if (this.currentUnit == 0) {
                x0 = t5;
                goto L_1F20840;
            }
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_1F20840;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnitComponents(this.npcPilot, MEM64(this.currentUnit + 0x88));
            L_1F20740:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.faction;
                goto L_1F20754;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.faction;
            L_1F20754:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_1F207B8;
            if (this.faction == 0) {
                x0 = t6;
                goto L_1F20840;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this.faction + 0xA0);
                goto L_1F20784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this.faction + 0xA0);
            L_1F20784:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_1F207B8;
            if (this.faction == 0) {
                x0 = t7;
                goto L_1F20840;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_1F20840;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(this.faction + 0xA0), MEM64(x21), 1);
            L_1F207B8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F207C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F207C8:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1F20830;
            if (x20 == 0) {
                x0 = t8;
                goto L_1F20840;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t8;
                goto L_1F20840;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x88) + 0x140);
                goto L_1F207FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x20 + 0x88) + 0x140);
            L_1F207FC:
            t9 = UnityEngine.Object.op_Equality(x21, this);
            if ((t9 & 1) == 0) goto L_1F20830;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_1F20840;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(x20 + 0x88), 0); // tail call
            return;
            L_1F20830:
            return;
            L_1F20840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21AF4 Offset: 0x1F21AF4
        private void Cleanup()
        {
            if ((*(0x3B0ABAC) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F21B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABAC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F21B2C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x58);
                x21 = this.npcPilot;
                goto L_1F21B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x58);
            x21 = this.npcPilot;
            L_1F21B44:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F21B78;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F21BB0;
            }
            Pixelfactor.IP.Engine.NpcPilot.SafeDestroy(MEM64(x20));
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            L_1F21B78:
            Pixelfactor.IP.Engine.Person.TryRemoveSpeedModelRequests(this);
            Pixelfactor.IP.Engine.Person.set_Faction(this, 0);
            Pixelfactor.IP.Engine.Person.SetCurrentUnitInternal(this, 0);
            Pixelfactor.IP.Engine.Person.set_Engine(this, 0); // tail call
            return;
            L_1F21BB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F21FE4 Offset: 0x1F21FE4
        internal void OnPilotStatusChanging(UnitComponentHolder ship)
        {
            if ((*(0x3B0ABAD) & 1) != 0) {
                x1 = ship;
                x19 = ship;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F22020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABAD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F22020:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.npcPilot;
                goto L_1F22034;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.npcPilot;
            L_1F22034:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F22068;
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_1F22078;
            }
            Pixelfactor.IP.Engine.NpcPilot.OnPilotStatusChanging(this.npcPilot, ship); // tail call
            return;
            L_1F22068:
            return;
            L_1F22078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F20F0C Offset: 0x1F20F0C
        private void OnFactionChanged(Faction oldFaction)
        {
            if ((*(0x3B0ABAE) & 1) != 0) {
                x1 = oldFaction;
                x19 = oldFaction;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F20F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABAE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F20F48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F20F58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F20F58:
            t1 = UnityEngine.Object.op_Inequality(oldFaction, 0);
            if ((t1 & 1) == 0) goto L_1F20F80;
            if (oldFaction == 0) {
                x0 = t1;
                goto L_1F20FFC;
            }
            Pixelfactor.IP.Engine.Factions.Faction.RemovePilot(oldFaction, this);
            L_1F20F80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F20F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.faction;
            L_1F20F94:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F20FBC;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F20FFC;
            }
            Pixelfactor.IP.Engine.Factions.Faction.AddPilot(this.faction, this);
            L_1F20FBC:
            if (this.FactionChanged == 0) goto L_1F20FEC;
            goto MEM64(this.FactionChanged + 0x18); // indirect jump / switch
            L_1F20FEC:
            return;
            L_1F20FFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2207C Offset: 0x1F2207C
        public void AutoNameGameObject()
        {
            if ((*(0x3B0ABAF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(int));
                x22 = &slot("Person: {0}_{1}_{2}" /* string literal */);
                goto L_1F220E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(" (Player)" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Person: {0}_{1}_{2}" /* string literal */);
            *(0x3B0ABAF) = 1;
            x20 = &slot(typeof(int));
            x22 = &slot("Person: {0}_{1}_{2}" /* string literal */);
            L_1F220E0:
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x20));
            t1 = Pixelfactor.IP.Engine.Person.GetNameAndRank(this, 0, 0);
            t2 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(this);
            if ((t2 & 1) == 0) {
                x20 = x0;
                x21 = t1;
                x8 = MEM64(x22);
                goto L_1F22128;
            }
            x20 = x0;
            x21 = t1;
            x8 = MEM64(x22);
            x9 = &slot(" (Player)" /* string literal */);
            goto L_1F22138;
            L_1F22128:
            x9 = MEM64(typeof(string) + 0xB8);
            L_1F22138:
            t3 = System.String.Format(x8, x20, x21, MEM64(x9));
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F22180;
            }
            UnityEngine.Object.set_name(t4, t3);
            return;
            L_1F22180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F22190 Offset: 0x1F22190
        public bool get_HasGeneratedName()
        {
            return this.hasGeneratedName;
        }

        // RVA: 0x1F22198 Offset: 0x1F22198
        public void set_HasGeneratedName(bool value)
        {
            this.hasGeneratedName = (value & 1);
            return;
        }

        // RVA: 0x1F221A4 Offset: 0x1F221A4
        public void ClearGeneratedName()
        {
            this.generatedFirstNameId = f0;
            this.hasGeneratedName = 0;
            return;
        }

        // RVA: 0x1F221B4 Offset: 0x1F221B4
        public int get_GeneratedFirstNameId()
        {
            return this.generatedFirstNameId;
        }

        // RVA: 0x1F221BC Offset: 0x1F221BC
        public void set_GeneratedFirstNameId(int value)
        {
            this.generatedFirstNameId = value;
            return;
        }

        // RVA: 0x1F221C4 Offset: 0x1F221C4
        public int get_GeneratedLastNameId()
        {
            return this.generatedLastNameId;
        }

        // RVA: 0x1F221CC Offset: 0x1F221CC
        public void set_GeneratedLastNameId(int value)
        {
            this.generatedLastNameId = value;
            return;
        }

        // RVA: 0x1F221D4 Offset: 0x1F221D4
        public bool get_IsActiveInGame()
        {
            if ((*(0x3B0ABB0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F22208;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABB0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F22208:
            t1 = Pixelfactor.IP.Engine.Person.get_Sector(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F22228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F22228:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F22268;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.currentUnit;
                goto L_1F22250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.currentUnit;
            L_1F22250:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F22268:
            return 0;
        }

        // RVA: 0x1F22278 Offset: 0x1F22278
        public bool get_IsRootUnitSameFaction()
        {
            if ((*(0x3B0ABB1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F222AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABB1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F222AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1F222C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnit;
            L_1F222C0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F2231C;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1F2232C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this.currentUnit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F2232C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.faction;
                x20 = MEM64(t2 + 0xA8);
                goto L_1F22304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.faction;
            x20 = MEM64(t2 + 0xA8);
            L_1F22304:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_1F2231C:
            return 0;
            L_1F2232C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F22330 Offset: 0x1F22330
        public NpcPilot get_NpcPilot()
        {
            return this.npcPilot;
        }

        // RVA: 0x1F22338 Offset: 0x1F22338
        public void set_NpcPilot(NpcPilot value)
        {
            this.npcPilot = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x1F22340 Offset: 0x1F22340
        public Unit get_PilottedUnit()
        {
            t1 = Pixelfactor.IP.Engine.Person.get_IsPilot(this);
            if ((t1 & 1) == 0) goto L_1F22358;
            x0 = this.currentUnit;
            goto L_1F2235C;
            L_1F22358:
            x0 = 0;
            L_1F2235C:
            return x0;
        }

        // RVA: 0x1F22364 Offset: 0x1F22364
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1F21578 Offset: 0x1F21578
        private void set_Engine(EngineASX value)
        {
            if ((*(0x3B0ABB2) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F215B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABB2) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F215B4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x80);
                x22 = this.engine;
                goto L_1F215CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x80);
            x22 = this.engine;
            L_1F215CC:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F21690;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1F21604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_1F21604:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F2162C;
            if (x22 == 0) {
                x0 = t2;
                goto L_1F216A0;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterPerson(x22, this);
            L_1F2162C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F21640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F21640:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F21690;
            if (((this.UniqueId >> 31) & 1) == 0) goto L_1F21670;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F216A0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniquePersonId(MEM64(x20));
            this.UniqueId = t4;
            L_1F21670:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F216A0;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterPerson(MEM64(x20), this); // tail call
            return;
            L_1F21690:
            return;
            L_1F216A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2236C Offset: 0x1F2236C
        public int get_Kills()
        {
            return this.kills;
        }

        // RVA: 0x1F22374 Offset: 0x1F22374
        public void set_Kills(int value)
        {
            this.kills = value;
            return;
        }

        // RVA: 0x1F2237C Offset: 0x1F2237C
        public void AddKill(Unit killedUnit)
        {
            if ((*(0x3B0ABB3) & 1) != 0) {
                x1 = killedUnit;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F223C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABB3) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F223C0:
            this.kills = (this.kills + 1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.npcPilot;
                goto L_1F223E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.npcPilot;
            L_1F223E0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F224C8;
            if (this.npcPilot == 0) {
                x0 = t1;
                goto L_1F224D8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.npcPilot + 0xE0);
                goto L_1F22410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.npcPilot + 0xE0);
            L_1F22410:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F224C8;
            if (this.npcPilot == 0) {
                x0 = t2;
                goto L_1F224D8;
            }
            if (MEM64(this.npcPilot + 0xE0) == 0) {
                x0 = t2;
                goto L_1F224D8;
            }
            if (MEM32(MEM64(this.npcPilot + 0xE0) + 0x18) >= 0) goto L_1F224C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(MEM64(this.npcPilot + 0xE0) + 0x18);
                f9 = ?;
                x19 = MEM64(this.npcPilot + 0xE0);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F2245C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(MEM64(this.npcPilot + 0xE0) + 0x18);
            f9 = ?;
            x19 = MEM64(this.npcPilot + 0xE0);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F2245C:
            if (*(0x3B07B16) != 0) goto L_1F2247C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F2247C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F22490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F22490:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F224D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F224D8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F224D8;
            MEM32(x19 + 0x18) = ((f8 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x30)) >= 0 ? min((f8 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x30)), f9) : 0);
            L_1F224C8:
            return;
            L_1F224D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F224DC Offset: 0x1F224DC
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x1F224E4 Offset: 0x1F224E4
        private void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xC8), value); // tail call
            return;
        }

        // RVA: 0x1F224EC Offset: 0x1F224EC
        public string get_ShortName()
        {
            return this.<ShortName>k__BackingField;
        }

        // RVA: 0x1F224F4 Offset: 0x1F224F4
        private void set_ShortName(string value)
        {
            this.<ShortName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xD0), value); // tail call
            return;
        }

        // RVA: 0x1F224FC Offset: 0x1F224FC
        public string get_ShortNameWithShortRank()
        {
        }

        // RVA: 0x1F22628 Offset: 0x1F22628
        public string get_ShortNameWithFullRank()
        {
            return Pixelfactor.IP.Engine.Person.GetNameAndRank(this, 1, 0); // tail call
        }

        // RVA: 0x1F22634 Offset: 0x1F22634
        public string get_FullNameWithShortRank()
        {
            return Pixelfactor.IP.Engine.Person.GetNameAndRank(this, 0, 1); // tail call
        }

        // RVA: 0x1F22184 Offset: 0x1F22184
        public string get_FullNameWithFullRank()
        {
            return Pixelfactor.IP.Engine.Person.GetNameAndRank(this, 0, 0); // tail call
        }

        // RVA: 0x1F22508 Offset: 0x1F22508
        public string GetNameAndRank(bool shortName = True, bool shortRank = True)
        {
            if ((*(0x3B0ABB4) & 1) != 0) {
                x1 = shortName;
                x19 = this;
                x2 = shortRank;
                x20 = shortName;
                x21 = shortRank;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F22554;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(". " /* string literal */);
            *(0x3B0ABB4) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F22554:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.Rank;
                goto L_1F22568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.Rank;
            L_1F22568:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F225A0;
            if (this.Rank == 0) {
                x0 = t1;
                goto L_1F22624;
            }
            if ((shortRank & 1) == 0) {
                x22 = &slot(". " /* string literal */);
                x8 = this.Rank;
                goto L_1F225BC;
            }
            t2 = System.String.IsNullOrWhiteSpace(MEM64(this.Rank + 0x28));
            if ((t2 & 1) == 0) {
                x0 = t2;
                x22 = &slot(". " /* string literal */);
                goto L_1F225D8;
            }
            L_1F225A0:
            if ((shortName & 1) == 0) goto L_1F225B4;
            t3 = System.String.IsNullOrWhiteSpace(this.<ShortName>k__BackingField);
            if ((t3 & 1) == 0) goto L_1F225C4;
            L_1F225B4:
            x0 = this.<Name>k__BackingField;
            goto L_1F225C8;
            L_1F225BC:
            x21 = MEM64(x8 + 0x20);
            goto L_1F225E4;
            L_1F225C4:
            x0 = this.<ShortName>k__BackingField;
            L_1F225C8:
            return x0;
            L_1F225D8:
            if (this.Rank == 0) goto L_1F22624;
            x21 = MEM64(this.Rank + 0x28);
            L_1F225E4:
            if ((shortName & 1) == 0) {
                x22 = MEM64(x22);
                goto L_1F22600;
            }
            t4 = System.String.IsNullOrWhiteSpace(this.<ShortName>k__BackingField);
            if ((t4 & 1) == 0) {
                x20 = (this + 0xD0);
                x22 = MEM64(x22);
                goto L_1F22604;
            }
            x20 = (this + 0xD0);
            x22 = MEM64(x22);
            L_1F22600:
            x20 = (this + 0xc8);
            L_1F22604:
            return System.String.Concat(x21, x22, MEM64(x20)); // tail call
            L_1F22624:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F22640 Offset: 0x1F22640
        public string GetNameAndTitle(bool shortName = True)
        {
            if ((*(0x3B0ABB5) & 1) != 0) {
                x19 = this;
                goto L_1F2266C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(". " /* string literal */);
            *(0x3B0ABB5) = 1;
            L_1F2266C:
            t1 = System.String.IsNullOrWhiteSpace(this.CustomTitle);
            if ((t1 & 1) == 0) goto L_1F2268C;
            return this.<Name>k__BackingField;
            L_1F2268C:
            t2 = System.String.IsNullOrWhiteSpace(this.<ShortName>k__BackingField);
            if ((t2 & 1) == 0) {
                x20 = &slot(". " /* string literal */);
                x8 = this.CustomTitle;
                goto L_1F226B0;
            }
            x20 = &slot(". " /* string literal */);
            x8 = this.CustomTitle;
            goto L_1F226B4;
            L_1F226B0:
            L_1F226B4:
            return System.String.Concat(x8, MEM64(x20), this.<ShortName>k__BackingField); // tail call
        }

        // RVA: 0x1F226CC Offset: 0x1F226CC
        public string GetNameAndTitleOrFullRank(bool shortName = True)
        {
            if ((*(0x3B0ABB6) & 1) != 0) {
                x19 = this;
                x20 = shortName;
                goto L_1F226FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(". " /* string literal */);
            *(0x3B0ABB6) = 1;
            L_1F226FC:
            t1 = System.String.IsNullOrWhiteSpace(this.CustomTitle);
            if ((t1 & 1) == 0) goto L_1F22724;
            return Pixelfactor.IP.Engine.Person.GetNameAndRank(this, (shortName & 1), (shortName & 1)); // tail call
            L_1F22724:
            t2 = System.String.IsNullOrWhiteSpace(this.<ShortName>k__BackingField);
            if ((t2 & 1) == 0) {
                x20 = &slot(". " /* string literal */);
                x8 = this.CustomTitle;
                goto L_1F22748;
            }
            x20 = &slot(". " /* string literal */);
            x8 = this.CustomTitle;
            goto L_1F2274C;
            L_1F22748:
            L_1F2274C:
            return System.String.Concat(x8, MEM64(x20), this.<ShortName>k__BackingField); // tail call
        }

        // RVA: 0x1F22764 Offset: 0x1F22764
        public void RefreshName()
        {
            if ((*(0x3B0ABB7) & 1) != 0) {
                x19 = this;
                goto L_1F22790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ABB7) = 1;
            L_1F22790:
            t1 = System.String.IsNullOrWhiteSpace(this.CustomName);
            if ((t1 & 1) == 0) goto L_1F2283C;
            if (this.hasGeneratedName == 0) goto L_1F22864;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F227C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F227C0:
            if (*(0x3B067FB) != 0) goto L_1F227E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F227E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F227F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F227F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F22884;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x390) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x390);
                goto L_1F22884;
            }
            t2 = Pixelfactor.IP.Engine.CharacterNames.GetName(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x390), this.generatedFirstNameId, this.generatedLastNameId);
            this.<Name>k__BackingField = t2;
            IL2CPP_WRITE_BARRIER((this + 0xC8), t2);
            t3 = Pixelfactor.IP.Engine.Person.ShortenName(x0, MEM64((this + 0xC8)));
            this.<ShortName>k__BackingField = t3;
            x19 = (this + 0xD0);
            goto L_1F22854;
            L_1F2283C:
            MEM64(x19 + 0xC8) = MEM64(x19 + 0xA0);
            IL2CPP_WRITE_BARRIER((x19 + 0xC8), MEM64(x19 + 0xA0));
            MEM64(x19 + 0xD0) = MEM64(x19 + 0xA8);
            x19 = (x19 + 0xD0);
            L_1F22854:
            L_1F22858:
            IL2CPP_WRITE_BARRIER(x19, MEM64(x19 + 0xA8)); // tail call
            return;
            L_1F22864:
            MEM64(x19 + 0xC8) = 0;
            IL2CPP_WRITE_BARRIER((x19 + 0xC8), 0);
            MEM64(x19 + 0xD0) = 0;
            goto L_1F22858;
            L_1F22884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F22888 Offset: 0x1F22888
        public string ShortenName(string name)
        {
            if ((*(0x3B0ABB8) & 1) != 0) {
                x0 = this;
                x1 = name;
                x19 = name;
                goto L_1F228D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Person));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            *(0x3B0ABB8) = 1;
            L_1F228D4:
            if (name == 0) goto L_1F22A48;
            t1 = System.String.Contains(name, " " /* string literal */);
            if ((t1 & 1) == 0) goto L_1F229E0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Person) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Person);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Person));
                goto L_1F22910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Person));
            x0 = typeof(Pixelfactor.IP.Engine.Person);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Person));
            L_1F22910:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F22A48;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            t2 = System.String.Split(name, 0x20, 1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F22A48;
            }
            if (MEM64(t2 + 0x18) < 2) goto L_1F229E0;
            x19 = t2;
            x22 = 0;
            x23 = &slot("." /* string literal */);
            x8 = MEM64(t2 + 0x18);
            L_1F2295C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x24 = (x8 - 1);
                goto L_1F22978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x24 = (x8 - 1);
            x8 = MEM64(x19 + 0x18);
            L_1F22978:
            if (x22 >= x24) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F229F8;
            }
            if (x8 == 0) goto L_1F22A4C;
            if (MEM64(x19 + 0x20) == 0) {
                x0 = MEM64(x19 + 0x20);
                goto L_1F22A48;
            }
            t3 = System.String.Substring(MEM64(x19 + 0x20), 0, 1);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t3;
                goto L_1F22A48;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), t3);
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_1F22A48;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x21) + 0xB8)), MEM64(x23));
            x22 = (x22 + 1);
            x8 = MEM64(x19 + 0x18);
            goto L_1F2295C;
            L_1F229E0:
            return 0;
            L_1F229F8:
            if (x8 == 0) goto L_1F22A4C;
            if (x20 == 0) goto L_1F22A48;
            System.Text.StringBuilder.Append(x20, MEM64((x19 + (-0x100000000 + x8)) + 0x20));
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_1F22A48;
            }
            goto MEM64(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8))) + 0x168); // indirect jump / switch
            L_1F22A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F22A4C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F22A50 Offset: 0x1F22A50
        public void AssignFirstPilotRankIfNull()
        {
            if ((*(0x3B0ABB9) & 1) != 0) {
                x19 = this;
                goto L_1F22A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PilotRankingSystemRank>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PilotRankingSystemRank>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABB9) = 1;
            L_1F22A94:
            if (this.IsAutoPilot != 0) goto L_1F22B4C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Rank;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F22AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Rank;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F22AB8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F22B4C;
            if (this.faction == 0) {
                x0 = t1;
                goto L_1F22B58;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x1D0);
                goto L_1F22AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.faction + 0x1D0);
            L_1F22AE8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F22B4C;
            if (this.faction == 0) {
                x0 = t2;
                goto L_1F22B58;
            }
            if (MEM64(this.faction + 0x1D0) == 0) {
                x0 = t2;
                goto L_1F22B58;
            }
            if (MEM64(MEM64(this.faction + 0x1D0) + 0x28) == 0) {
                x0 = MEM64(MEM64(this.faction + 0x1D0) + 0x28);
                goto L_1F22B58;
            }
            if (MEM32(MEM64(MEM64(this.faction + 0x1D0) + 0x28) + 0x18) < 1) goto L_1F22B4C;
            t3 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(this.faction + 0x1D0) + 0x28), 0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F22B58;
            }
            Pixelfactor.IP.Engine.Person.ChangeRank(this, MEM64(t3 + 0x10)); // tail call
            return;
            L_1F22B4C:
            return;
            L_1F22B58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F22B5C Offset: 0x1F22B5C
        public void ChangeRank(PilotRank pilotRank)
        {
            if ((*(0x3B0ABBA) & 1) != 0) {
                x1 = pilotRank;
                x19 = this;
                x20 = pilotRank;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F22B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABBA) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F22B98:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x38);
                x22 = this.Rank;
                goto L_1F22BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x38);
            x22 = this.Rank;
            L_1F22BB0:
            t1 = UnityEngine.Object.op_Inequality(pilotRank, x22);
            if ((t1 & 1) == 0) goto L_1F22BF8;
            this.Rank = pilotRank;
            IL2CPP_WRITE_BARRIER(x21, pilotRank);
            t2 = Pixelfactor.IP.Engine.Person.GetRankingSystemRank(this);
            this.rankingSystemRank = t2;
            IL2CPP_WRITE_BARRIER((this + 0x30), t2); // tail call
            return;
            L_1F22BF8:
            return;
        }

        // RVA: 0x1F22C08 Offset: 0x1F22C08
        public void FindRankingSystemRank()
        {
            t1 = Pixelfactor.IP.Engine.Person.GetRankingSystemRank(this);
            this.rankingSystemRank = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1); // tail call
            return;
        }

        // RVA: 0x1F22C28 Offset: 0x1F22C28
        private PilotRankingSystemRank GetRankingSystemRank()
        {
            if ((*(0x3B0ABBB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F22C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<PilotRankingSystemRank>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<PilotRankingSystemRank, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Person.<GetRankingSystemRank>b__125_0()));
            *(0x3B0ABBB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F22C84:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Rank;
                goto L_1F22C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Rank;
            L_1F22C98:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F22D04;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F22CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.faction;
            L_1F22CC0:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_1F22D04;
            if (this.faction == 0) {
                x0 = t2;
                goto L_1F22D80;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.faction + 0x1D0);
                goto L_1F22CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.faction + 0x1D0);
            L_1F22CF0:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F22D18;
            }
            L_1F22D04:
            return 0;
            L_1F22D18:
            if (this.faction == 0) goto L_1F22D80;
            if (MEM64(this.faction + 0x1D0) == 0) goto L_1F22D80;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<PilotRankingSystemRank, bool>));
            if (x0 == 0) goto L_1F22D80;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Person.<GetRankingSystemRank>b__125_0()));
            return System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(this.faction + 0x1D0) + 0x28), x0); // tail call
            L_1F22D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F22D84 Offset: 0x1F22D84
        public PilotRankingSystemRank get_RankingSystemRank()
        {
            return this.rankingSystemRank;
        }

        // RVA: 0x1F22D8C Offset: 0x1F22D8C
        public void AutoAssignAvatarProfileFromFactionIfNone()
        {
            if ((*(0x3B0ABBC) & 1) != 0) {
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F22DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AvatarProfile>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarProfile>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABBC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F22DEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x28);
                x21 = this.AvatarProfile;
                goto L_1F22E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x28);
            x21 = this.AvatarProfile;
            L_1F22E04:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) != 0) goto L_1F22EDC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F22E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F22E2C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F22EDC;
            if (this.faction == 0) {
                x0 = t2;
                goto L_1F22F88;
            }
            if (MEM64(this.faction + 0x28) == 0) {
                x0 = MEM64(this.faction + 0x28);
                goto L_1F22F88;
            }
            if (MEM32(MEM64(this.faction + 0x28) + 0x18) >= 1) {
                x0 = MEM64(this.faction + 0x28);
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AvatarProfile>()));
                goto L_1F22F60;
            }
            if (MEM32(this.faction + 0x150) >= 0) {
                f8 = MEM32(this.faction + 0x150);
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AvatarProfile>()));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F22EF0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AvatarProfile>()));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F22E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AvatarProfile>()));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F22E8C:
            if (*(0x3B07B16) != 0) goto L_1F22EAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F22EAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F22EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F22EC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F22F88;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) == 0) goto L_1F22F88;
            x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) + 0x38);
            goto L_1F22F60;
            L_1F22EDC:
            return;
            L_1F22EF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F22F00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F22F00:
            if (*(0x3B07B16) != 0) goto L_1F22F20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F22F20:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F22F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F22F34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F22F88;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) == 0) goto L_1F22F88;
            if (f8 >= 0) {
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88);
                goto L_1F22F5C;
            }
            x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) + 0x28);
            goto L_1F22F60;
            L_1F22F5C:
            x0 = MEM64(x8 + 0x40);
            L_1F22F60:
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x0);
            MEM64(x19) = t3;
            IL2CPP_WRITE_BARRIER(x19, t3); // tail call
            return;
            L_1F22F88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F22F8C Offset: 0x1F22F8C
        public bool OutRanks(Person pilotPerson)
        {
            if ((*(0x3B0ABBD) & 1) != 0) {
                x1 = pilotPerson;
                x19 = pilotPerson;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F22FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABBD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F22FC8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F22FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F22FDC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F23020;
            if (this.faction == 0) {
                x0 = t1;
                goto L_1F230B4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.faction + 0x88);
                goto L_1F2300C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.faction + 0x88);
            L_1F2300C:
            t2 = UnityEngine.Object.op_Equality(this, x21);
            if ((t2 & 1) != 0) goto L_1F23074;
            L_1F23020:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.Rank;
                goto L_1F23034;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.Rank;
            L_1F23034:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F2307C;
            if (pilotPerson == 0) {
                x0 = t3;
                goto L_1F230B4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(pilotPerson + 0x38);
                goto L_1F23060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(pilotPerson + 0x38);
            L_1F23060:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F23084;
            }
            L_1F23074:
            x0 = 1;
            goto L_1F230A4;
            L_1F2307C:
            x0 = 0;
            goto L_1F230A4;
            L_1F23084:
            if (this.Rank == 0) goto L_1F230B4;
            if (MEM64(pilotPerson + 0x38) == 0) goto L_1F230B4;
            x0 = (MEM32(this.Rank + 0x30) > MEM32(MEM64(pilotPerson + 0x38) + 0x30) ? 1 : 0);
            L_1F230A4:
            return x0;
            L_1F230B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F230B8 Offset: 0x1F230B8
        public string get_Title()
        {
            if ((*(0x3B0ABBE) & 1) != 0) {
                x19 = this;
                goto L_1F230FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT("Sir" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Maam" /* string literal */);
            *(0x3B0ABBE) = 1;
            L_1F230FC:
            t1 = System.String.IsNullOrEmpty(this.CustomTitle);
            if ((t1 & 1) == 0) {
                x20 = (this + 0x18);
                goto L_1F23198;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(this);
            if ((t2 & 1) == 0) goto L_1F2317C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F23134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F23134:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_1F23154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_1F23154:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F23168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F23168:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F231A8;
            x20 = (MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50);
            goto L_1F23198;
            L_1F2317C:
            x20 = (MEM8(x19 + 0x91) == 0 ? &slot("Maam" /* string literal */) : &slot("Sir" /* string literal */));
            L_1F23198:
            return MEM64(x20);
            L_1F231A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F231AC Offset: 0x1F231AC
        public void .ctor()
        {
            if ((*(0x3B0ABBF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(string));
                goto L_1F231E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0ABBF) = 1;
            x20 = &slot(typeof(string));
            L_1F231E0:
            this.Seed = -1;
            this.IsMale = 1;
            this.Properness = f0;
            this.Greed = 0x3f000000;
            this.CustomName = MEM64(MEM64(MEM64(x20) + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0xA0), MEM64(MEM64(MEM64(x20) + 0xB8)));
            this.CustomShortName = MEM64(MEM64(MEM64(x20) + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0xA8), MEM64(MEM64(MEM64(x20) + 0xB8)));
            this.generatedFirstNameId = f0;
            this.UniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1F23250 Offset: 0x1F23250
        private static void .cctor()
        {
            if ((*(0x3B0ABC0) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1F2328C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Person));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0ABC0) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1F2328C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F232D0;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Person) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Person) + 0xB8), x0); // tail call
            return;
            L_1F232D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F232D4 Offset: 0x1F232D4
        private bool <GetRankingSystemRank>b__125_0(PilotRankingSystemRank e)
        {
            if ((*(0x3B0ABC1) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_1F23304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABC1) = 1;
            L_1F23304:
            if (e == 0) goto L_1F23340;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(e + 0x10);
                x20 = this.Rank;
                goto L_1F23328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(e + 0x10);
            x20 = this.Rank;
            L_1F23328:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_1F23340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
