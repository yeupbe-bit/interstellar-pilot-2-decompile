// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2004
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionStats : MonoBehaviour
    {
        // ---- Fields ----
        internal double LastTimeMadePeace; // 0x18
        internal double LastTimeWhenToWar; // 0x20
        private int highestScratchcardWin; // 0x28
        private int scratchcardsScratched; // 0x2C
        private Dictionary<UnitClass, int> unitsLostCountByClass; // 0x30
        private Dictionary<UnitClass, int> unitsDestroyedCountByClass; // 0x38
        public float StartingVirtue; // 0x40
        public int StartingShipCount; // 0x44
        public int StartingStationCount; // 0x48
        private int totalShipsClaimed; // 0x4C
        public int StartingCredits; // 0x50
        public long StartingNetWorth; // 0x58
        public double TotalDamageReceived; // 0x60
        public double TotalDamageInflicted; // 0x68
        public long TotalRevenue; // 0x70
        public long TotalExpenditure; // 0x78
        public long TotalExpenditureOnStationUpgrades; // 0x80
        private int mostShipsOwned; // 0x88
        private int mostStationsOwned; // 0x8C
        private int numShipsBuilt; // 0x90
        private int numShipsLost; // 0x94

        // ---- Methods ----

        // RVA: 0x2102C24 Offset: 0x2102C24
        public void RecordLostUnit(Unit unit)
        {
            Pixelfactor.IP.Engine.Factions.FactionStats.RecordUnitsLostCountByClass(this, unit);
            if (unit == 0) goto L_2102C68;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 1) goto L_2102C5C;
            this.numShipsLost = (this.numShipsLost + 1);
            L_2102C5C:
            return;
            L_2102C68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102D30 Offset: 0x2102D30
        public void RecordKilledUnit(Unit unit)
        {
        }

        // RVA: 0x2102DF8 Offset: 0x2102DF8
        public void RecordUnitClaimed(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_2102E2C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 1) goto L_2102E24;
            this.totalShipsClaimed = (this.totalShipsClaimed + 1);
            L_2102E24:
            return;
            L_2102E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102C6C Offset: 0x2102C6C
        private void RecordUnitsLostCountByClass(Unit unit)
        {
            if ((*(0x3B0BC80) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_2102CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.set_Item()));
            *(0x3B0BC80) = 1;
            L_2102CB4:
            if (unit == 0) goto L_2102D2C;
            if (this.unitsLostCountByClass == 0) {
                x0 = this.unitsLostCountByClass;
                goto L_2102D2C;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.ContainsKey(this.unitsLostCountByClass, MEM64(unit + 0xE0));
            if (this.unitsLostCountByClass == 0) {
                x0 = t1;
                goto L_2102D2C;
            }
            if ((t1 & 1) == 0) {
                x19 = MEM64(unit + 0xE0);
                x20 = this.unitsLostCountByClass;
                x21 = &slot(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.set_Item()));
                goto L_2102D10;
            }
            t2 = System.Collections.Generic.Dictionary<object, int>.get_Item(this.unitsLostCountByClass, MEM64(unit + 0xE0));
            x19 = MEM64(unit + 0xE0);
            x20 = this.unitsLostCountByClass;
            goto L_2102D18;
            L_2102D10:
            L_2102D18:
            System.Collections.Generic.Dictionary<object, int>.set_Item(x20, x19, 1); // tail call
            return;
            L_2102D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102D34 Offset: 0x2102D34
        private void RecordUnitsKilledCountByClass(Unit unit)
        {
            if ((*(0x3B0BC81) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_2102D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.set_Item()));
            *(0x3B0BC81) = 1;
            L_2102D7C:
            if (unit == 0) goto L_2102DF4;
            if (this.unitsDestroyedCountByClass == 0) {
                x0 = this.unitsDestroyedCountByClass;
                goto L_2102DF4;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.ContainsKey(this.unitsDestroyedCountByClass, MEM64(unit + 0xE0));
            if (this.unitsDestroyedCountByClass == 0) {
                x0 = t1;
                goto L_2102DF4;
            }
            if ((t1 & 1) == 0) {
                x19 = MEM64(unit + 0xE0);
                x20 = this.unitsDestroyedCountByClass;
                x21 = &slot(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.set_Item()));
                goto L_2102DD8;
            }
            t2 = System.Collections.Generic.Dictionary<object, int>.get_Item(this.unitsDestroyedCountByClass, MEM64(unit + 0xE0));
            x19 = MEM64(unit + 0xE0);
            x20 = this.unitsDestroyedCountByClass;
            goto L_2102DE0;
            L_2102DD8:
            L_2102DE0:
            System.Collections.Generic.Dictionary<object, int>.set_Item(x20, x19, 1); // tail call
            return;
            L_2102DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102E30 Offset: 0x2102E30
        public int GetUnitsLostCountByType(UnitType unitType)
        {
            if ((*(0x3B0BC82) & 1) != 0) {
                x1 = unitType;
                x19 = unitType;
                x20 = this;
                goto L_2102EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Value()));
            *(0x3B0BC82) = 1;
            L_2102EA4:
            local_20 = 0;
            local_0 = f0;
            local_8 = f0;
            if (this.unitsLostCountByClass == 0) {
                x0 = this.unitsLostCountByClass;
                goto L_2102F38;
            }
            System.Collections.Generic.Dictionary<object, int>.GetEnumerator(this.unitsLostCountByClass);
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.Dispose()));
            L_2102EE0:
            t1 = System.Collections.Generic.Dictionary.Enumerator<object, int>.MoveNext(sp);
            if ((t1 & 1) == 0) goto L_2102F10;
            if (local_10 == 0) {
                x0 = t1;
                goto L_2102F34;
            }
            if (MEM32(local_10 + 0xE0) != unitType) goto L_2102EE0;
            x20 = (x20 + local_18);
            goto L_2102EE0;
            L_2102F10:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            L_2102F1C:
            return x20;
            L_2102F34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2102F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2102F40:
            if (x1 != 1) {
                x21 = x0;
                goto L_2102F74;
            }
            t2 = __cxa_begin_catch(x0);
            __cxa_end_catch(t2);
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (MEM64(t2) == 0) goto L_2102F1C;
            il2cpp_helper_0xAF5570(MEM64(t2));
            x21 = x0;
            L_2102F74:
            x19 = 0;
            goto L_2102F80;
            L_2102F80:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (x19 != 0) goto L_2102F98;
            _Unwind_Resume(x21);
            L_2102F98:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2102FA4 Offset: 0x2102FA4
        public int GetUnitsLostCountByClass(UnitClass unitClass)
        {
            if ((*(0x3B0BC83) & 1) != 0) {
                x1 = unitClass;
                x19 = unitClass;
                x20 = this;
                goto L_2102FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.TryGetValue()));
            *(0x3B0BC83) = 1;
            L_2102FD8:
            local_c = 0;
            if (this.unitsLostCountByClass == 0) {
                x0 = this.unitsLostCountByClass;
                goto L_2103018;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.TryGetValue(this.unitsLostCountByClass, unitClass, (sp + 12));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_2103018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210301C Offset: 0x210301C
        public int GetUnitsKilledCountByClass(UnitClass unitClass)
        {
            if ((*(0x3B0BC84) & 1) != 0) {
                x1 = unitClass;
                x19 = unitClass;
                x20 = this;
                goto L_2103050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.TryGetValue()));
            *(0x3B0BC84) = 1;
            L_2103050:
            local_c = 0;
            if (this.unitsDestroyedCountByClass == 0) {
                x0 = this.unitsDestroyedCountByClass;
                goto L_2103090;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.TryGetValue(this.unitsDestroyedCountByClass, unitClass, (sp + 12));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_2103090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2103094 Offset: 0x2103094
        public int GetUnitsKilledCountByType(UnitType unitType)
        {
            if ((*(0x3B0BC85) & 1) != 0) {
                x1 = unitType;
                x19 = unitType;
                x20 = this;
                goto L_2103108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Value()));
            *(0x3B0BC85) = 1;
            L_2103108:
            local_20 = 0;
            local_0 = f0;
            local_8 = f0;
            if (this.unitsDestroyedCountByClass == 0) {
                x0 = this.unitsDestroyedCountByClass;
                goto L_210319C;
            }
            System.Collections.Generic.Dictionary<object, int>.GetEnumerator(this.unitsDestroyedCountByClass);
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<UnitClass, int>.Dispose()));
            L_2103144:
            t1 = System.Collections.Generic.Dictionary.Enumerator<object, int>.MoveNext(sp);
            if ((t1 & 1) == 0) goto L_2103174;
            if (local_10 == 0) {
                x0 = t1;
                goto L_2103198;
            }
            if (MEM32(local_10 + 0xE0) != unitType) goto L_2103144;
            x20 = (x20 + local_18);
            goto L_2103144;
            L_2103174:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            L_2103180:
            return x20;
            L_2103198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210319C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21031A4:
            if (x1 != 1) {
                x21 = x0;
                goto L_21031D8;
            }
            t2 = __cxa_begin_catch(x0);
            __cxa_end_catch(t2);
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (MEM64(t2) == 0) goto L_2103180;
            il2cpp_helper_0xAF5570(MEM64(t2));
            x21 = x0;
            L_21031D8:
            x19 = 0;
            goto L_21031E4;
            L_21031E4:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (x19 != 0) goto L_21031FC;
            _Unwind_Resume(x21);
            L_21031FC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2103208 Offset: 0x2103208
        public Dictionary<UnitClass, int> get_UnitsLostCountByClass()
        {
            return this.unitsLostCountByClass;
        }

        // RVA: 0x2103210 Offset: 0x2103210
        public Dictionary<UnitClass, int> get_UnitsDestroyedCountByClass()
        {
            return this.unitsDestroyedCountByClass;
        }

        // RVA: 0x2103218 Offset: 0x2103218
        public int get_TotalShipsClaimed()
        {
            return this.totalShipsClaimed;
        }

        // RVA: 0x2103220 Offset: 0x2103220
        public void set_TotalShipsClaimed(int value)
        {
            if (((value >> 31) & 1) != 0) {
                x1 = value;
                goto L_2103234;
            }
            this.totalShipsClaimed = value;
            return;
            L_2103234:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.ArgumentOutOfRangeException.ctor(x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.FactionStats.set_TotalShipsClaimed()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2103270 Offset: 0x2103270
        public int get_ScratchcardsScratched()
        {
            return this.scratchcardsScratched;
        }

        // RVA: 0x2103278 Offset: 0x2103278
        public void set_ScratchcardsScratched(int value)
        {
            this.scratchcardsScratched = value;
            return;
        }

        // RVA: 0x2103280 Offset: 0x2103280
        public int get_HighestScratchcardWin()
        {
            return this.highestScratchcardWin;
        }

        // RVA: 0x2103288 Offset: 0x2103288
        public void set_HighestScratchcardWin(int value)
        {
            this.highestScratchcardWin = value;
            return;
        }

        // RVA: 0x2103290 Offset: 0x2103290
        public int get_MostShipsOwned()
        {
            return this.mostShipsOwned;
        }

        // RVA: 0x2103298 Offset: 0x2103298
        public void set_MostShipsOwned(int value)
        {
            this.mostShipsOwned = value;
            return;
        }

        // RVA: 0x21032A0 Offset: 0x21032A0
        public int get_MostStationsOwned()
        {
            return this.mostStationsOwned;
        }

        // RVA: 0x21032A8 Offset: 0x21032A8
        public void set_MostStationsOwned(int value)
        {
            this.mostStationsOwned = value;
            return;
        }

        // RVA: 0x21032B0 Offset: 0x21032B0
        public int get_NumShipsBuilt()
        {
            return this.numShipsBuilt;
        }

        // RVA: 0x21032B8 Offset: 0x21032B8
        public int get_NumShipsLost()
        {
            return this.numShipsLost;
        }

        // RVA: 0x21032C0 Offset: 0x21032C0
        public void RecordShipBuilt(UnitClass unitClass)
        {
            this.numShipsBuilt = (this.numShipsBuilt + 1);
            return;
        }

        // RVA: 0x21032D0 Offset: 0x21032D0
        public void .ctor()
        {
            if ((*(0x3B0BC86) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<UnitClass, int>));
                goto L_2103314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitClass, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<UnitClass, int>));
            *(0x3B0BC86) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<UnitClass, int>));
            L_2103314:
            this.LastTimeMadePeace = ?;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2103394;
            System.Collections.Generic.Dictionary<object, int>.ctor(x0);
            this.unitsLostCountByClass = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2103394;
            System.Collections.Generic.Dictionary<object, int>.ctor(x0);
            this.unitsDestroyedCountByClass = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            this.StartingVirtue = -0x40800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2103394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
