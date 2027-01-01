// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 35
// ============================================================================
namespace Pixelfactor.IP
{
    public struct PriorityQueueItem<TValue, TPriority>
    {
        // ---- Fields ----
        private TValue _value; // 0x0
        private TPriority _priority; // 0x0

        // ---- Methods ----

        public TValue get_Value() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueueItem<MineSearchSectorItem, float>.get_Value
        // RVA: 0x1798910 Offset: 0x1798910
        public TValue get_Value()
        {
            MEM64(x8) = this._priority;
            MEM64(x8 + 0x8) = MEM64(this + 0x8);
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<object, int>.get_Value
        // RVA: 0x1798954 Offset: 0x1798954
        public TValue get_Value()
        {
            return this._priority;
        }

        // GenericInstMethod: PriorityQueueItem<object, float>.get_Value
        // RVA: 0x179898C Offset: 0x179898C
        public TValue get_Value()
        {
            return this._priority;
        }

        // GenericInstMethod: PriorityQueueItem<RearmItem, float>.get_Value
        // RVA: 0x17989C4 Offset: 0x17989C4
        public TValue get_Value()
        {
            return this._priority;
        }

        // GenericInstMethod: PriorityQueueItem<UnitSearchSectorItem, float>.get_Value
        // RVA: 0x1798A04 Offset: 0x1798A04
        public TValue get_Value()
        {
            MEM64(x8) = this._priority;
            MEM64(x8 + 0x8) = MEM64(this + 0x8);
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<WorldSeederUnitDiscoverySectorNode, float>.get_Value
        // RVA: 0x1798A48 Offset: 0x1798A48
        public TValue get_Value()
        {
            return this._priority;
        }

        // GenericInstMethod: PriorityQueueItem<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Value
        // RVA: 0x1798A88 Offset: 0x1798A88
        public TValue get_Value()
        {
            local_b38 = MEM64(x24 + 0x28);
            if ((MEM8(MEM64(x2 + 0x20) + 0x132) & 1) != 0) {
                x19 = x1;
                x20 = this;
                x22 = x2;
                x8 = MEM64(x2 + 0x20);
                x9 = MEM8(MEM64(x2 + 0x20) + 0x132);
                goto L_1798AD0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x2 + 0x20));
            x19 = x1;
            x22 = x2;
            x8 = x0;
            L_1798AD0:
            if ((MEM8(MEM64(MEM64(x8 + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x8 + 0xC0) + 0x8);
                goto L_1798AE4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x8 + 0xC0) + 0x8));
            L_1798AE4:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_1798AF4;
            x21 = 8;
            goto L_1798AFC;
            L_1798AF4:
            il2cpp_helper_0xB0EEE8(x0);
            x21 = (x0 - 0x10);
            L_1798AFC:
            if ((MEM8(MEM64(x22 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x22 + 0x20);
                x23 = (sp - ((x21 + 15) & 0x1fffffff0));
                goto L_1798B20;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x22 + 0x20));
            x23 = (sp - ((x21 + 15) & 0x1fffffff0));
            L_1798B20:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0));
                goto L_1798B34;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0)));
            L_1798B34:
            il2cpp_helper_0xB0E96C(this);
            memcpy(x23, x0, x21);
            memcpy(x19, x23, x21);
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_1798B88;
            return x0;
            L_1798B88:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueueItem<AdvPathfinder.SectorPathNode, float>.get_Value
        // RVA: 0x1798EAC Offset: 0x1798EAC
        public TValue get_Value()
        {
            MEM32(x8 + 0x10) = MEM32(this + 0x10);
            MEM64(x8) = this._priority;
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<IntelUniversePathCalculator.UniversePathCalcNode, float>.get_Value
        // RVA: 0x1798EE0 Offset: 0x1798EE0
        public TValue get_Value()
        {
            MEM64(x8) = this._priority;
            MEM64(x8 + 0x8) = MEM64(this + 0x8);
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<NpcPathfinder.SectorPathNode, float>.get_Value
        // RVA: 0x1798F28 Offset: 0x1798F28
        public TValue get_Value()
        {
            MEM64(x8 + 0xC) = MEM64(this + 0xC);
            MEM64(x8) = this._priority;
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<PathFinder.SectorPathNode, float>.get_Value
        // RVA: 0x1798F64 Offset: 0x1798F64
        public TValue get_Value()
        {
            MEM64(x8 + 0x10) = MEM64(this + 0x10);
            MEM64(x8 + 0x18) = MEM64(this + 0x18);
            MEM64(x8) = this._priority;
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<WorldStationSeeder.StationSpawnSector, float>.get_Value
        // RVA: 0x1798FB8 Offset: 0x1798FB8
        public TValue get_Value()
        {
            return this._priority;
        }

        public TPriority get_Priority() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueueItem<MineSearchSectorItem, float>.get_Priority
        // RVA: 0x179891C Offset: 0x179891C
        public TPriority get_Priority()
        {
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<object, int>.get_Priority
        // RVA: 0x179895C Offset: 0x179895C
        public TPriority get_Priority()
        {
            return MEM32(this + 0x8);
        }

        // GenericInstMethod: PriorityQueueItem<object, float>.get_Priority
        // RVA: 0x1798994 Offset: 0x1798994
        public TPriority get_Priority()
        {
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<RearmItem, float>.get_Priority
        // RVA: 0x17989D0 Offset: 0x17989D0
        public TPriority get_Priority()
        {
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<UnitSearchSectorItem, float>.get_Priority
        // RVA: 0x1798A10 Offset: 0x1798A10
        public TPriority get_Priority()
        {
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<WorldSeederUnitDiscoverySectorNode, float>.get_Priority
        // RVA: 0x1798A54 Offset: 0x1798A54
        public TPriority get_Priority()
        {
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Priority
        // RVA: 0x1798B8C Offset: 0x1798B8C
        public TPriority get_Priority()
        {
            local_b38 = MEM64(x24 + 0x28);
            if ((MEM8(MEM64(x2 + 0x20) + 0x132) & 1) != 0) {
                x19 = x1;
                x20 = this;
                x22 = x2;
                x8 = MEM64(x2 + 0x20);
                x9 = MEM8(MEM64(x2 + 0x20) + 0x132);
                goto L_1798BD4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x2 + 0x20));
            x19 = x1;
            x22 = x2;
            x8 = x0;
            L_1798BD4:
            if ((MEM8(MEM64(MEM64(x8 + 0xC0) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x8 + 0xC0) + 0x10);
                goto L_1798BE8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x8 + 0xC0) + 0x10));
            L_1798BE8:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_1798BF8;
            x21 = 8;
            goto L_1798C00;
            L_1798BF8:
            il2cpp_helper_0xB0EEE8(x0);
            x21 = (x0 - 0x10);
            L_1798C00:
            if ((MEM8(MEM64(x22 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x22 + 0x20);
                x23 = (sp - ((x21 + 15) & 0x1fffffff0));
                goto L_1798C24;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x22 + 0x20));
            x23 = (sp - ((x21 + 15) & 0x1fffffff0));
            L_1798C24:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0));
                goto L_1798C38;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0)));
            L_1798C38:
            il2cpp_helper_0xB0E96C(this);
            memcpy(x23, x0, x21);
            memcpy(x19, x23, x21);
            if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_1798C90;
            return x0;
            L_1798C90:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueueItem<AdvPathfinder.SectorPathNode, float>.get_Priority
        // RVA: 0x1798EC0 Offset: 0x1798EC0
        public TPriority get_Priority()
        {
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<IntelUniversePathCalculator.UniversePathCalcNode, float>.get_Priority
        // RVA: 0x1798EEC Offset: 0x1798EEC
        public TPriority get_Priority()
        {
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<NpcPathfinder.SectorPathNode, float>.get_Priority
        // RVA: 0x1798F3C Offset: 0x1798F3C
        public TPriority get_Priority()
        {
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<PathFinder.SectorPathNode, float>.get_Priority
        // RVA: 0x1798F78 Offset: 0x1798F78
        public TPriority get_Priority()
        {
            return this;
        }

        // GenericInstMethod: PriorityQueueItem<WorldStationSeeder.StationSpawnSector, float>.get_Priority
        // RVA: 0x1798FC4 Offset: 0x1798FC4
        public TPriority get_Priority()
        {
            return this;
        }

        internal void .ctor(TValue val, TPriority pri) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: PriorityQueueItem<MineSearchSectorItem, float>..ctor
        // RVA: 0x1798924 Offset: 0x1798924
        internal void .ctor(TValue val, TPriority pri)
        {
            this._priority = MEM64(val);
            MEM64(this + 0x8) = MEM64(val + 0x8);
            IL2CPP_WRITE_BARRIER(this, 0);
            MEM32(this + 0x20) = f0;
            return;
        }

        // GenericInstMethod: PriorityQueueItem<object, int>..ctor
        // RVA: 0x1798964 Offset: 0x1798964
        internal void .ctor(TValue val, TPriority pri)
        {
            this._priority = val;
            IL2CPP_WRITE_BARRIER(this, val);
            MEM32(this + 0x8) = pri;
            return;
        }

        // GenericInstMethod: PriorityQueueItem<object, float>..ctor
        // RVA: 0x179899C Offset: 0x179899C
        internal void .ctor(TValue val, TPriority pri)
        {
            this._priority = val;
            IL2CPP_WRITE_BARRIER(this, val);
            MEM32(this + 0x8) = f0;
            return;
        }

        // GenericInstMethod: PriorityQueueItem<RearmItem, float>..ctor
        // RVA: 0x17989D8 Offset: 0x17989D8
        internal void .ctor(TValue val, TPriority pri)
        {
            this._priority = val;
            MEM64(this + 0x8) = pri;
            IL2CPP_WRITE_BARRIER(this, 0);
            MEM32(this + 0x10) = f0;
            return;
        }

        // GenericInstMethod: PriorityQueueItem<UnitSearchSectorItem, float>..ctor
        // RVA: 0x1798A18 Offset: 0x1798A18
        internal void .ctor(TValue val, TPriority pri)
        {
            this._priority = MEM64(val);
            MEM64(this + 0x8) = MEM64(val + 0x8);
            IL2CPP_WRITE_BARRIER(this, 0);
            MEM32(this + 0x20) = f0;
            return;
        }

        // GenericInstMethod: PriorityQueueItem<WorldSeederUnitDiscoverySectorNode, float>..ctor
        // RVA: 0x1798A5C Offset: 0x1798A5C
        internal void .ctor(TValue val, TPriority pri)
        {
            this._priority = val;
            MEM64(this + 0x8) = pri;
            IL2CPP_WRITE_BARRIER(this, 0);
            MEM32(this + 0x10) = f0;
            return;
        }

        // GenericInstMethod: PriorityQueueItem<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
        // RVA: 0x1798C94 Offset: 0x1798C94
        internal void .ctor(TValue val, TPriority pri)
        {
            local_b58 = MEM64(x28 + 0x28);
            local_b68 = pri;
            local_b60 = val;
            if ((MEM8(MEM64(x3 + 0x20) + 0x132) & 1) != 0) {
                x1 = val;
                x19 = this;
                x2 = pri;
                x20 = x3;
                x21 = pri;
                x24 = val;
                x8 = MEM64(x3 + 0x20);
                goto L_1798CEC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x3 + 0x20));
            x20 = x3;
            x8 = x0;
            L_1798CEC:
            if ((MEM8(MEM64(MEM64(x8 + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x8 + 0xC0) + 0x8);
                goto L_1798D00;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x8 + 0xC0) + 0x8));
            L_1798D00:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_1798D10;
            x25 = 8;
            goto L_1798D18;
            L_1798D10:
            il2cpp_helper_0xB0EEE8(x0);
            x25 = (x0 - 0x10);
            L_1798D18:
            if ((MEM8(MEM64(x20 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x20 + 0x20);
                goto L_1798D28;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x20 + 0x20));
            L_1798D28:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0) + 0x10);
                goto L_1798D3C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0) + 0x10));
            L_1798D3C:
            if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_1798D4C;
            x8 = 8;
            goto L_1798D54;
            L_1798D4C:
            il2cpp_helper_0xB0EEE8(x0);
            x8 = (x0 - 0x10);
            L_1798D54:
            if ((MEM8(MEM64(x20 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x20 + 0x20);
                x22 = x8;
                x23 = (sp - ((x8 + 15) & 0x1fffffff0));
                x26 = (sp - ((x25 + 15) & 0x1fffffff0));
                x27 = x25;
                goto L_1798D94;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x20 + 0x20));
            x22 = x8;
            x23 = (sp - ((x8 + 15) & 0x1fffffff0));
            x26 = (sp - ((x25 + 15) & 0x1fffffff0));
            x27 = x25;
            L_1798D94:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0) + 0x8);
                goto L_1798DA8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0) + 0x8));
            L_1798DA8:
            memcpy(x26, (MEM32(x0 + 0x28) < 0 ? val : (x29 - 0x60)), x27);
            if ((MEM8(MEM64(x20 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x20 + 0x20);
                goto L_1798DD4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x20 + 0x20));
            L_1798DD4:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0));
                goto L_1798DE8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0)));
            L_1798DE8:
            il2cpp_helper_0xB0E970(this);
            if ((MEM8(MEM64(x20 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x20 + 0x20);
                goto L_1798E0C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x20 + 0x20));
            L_1798E0C:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0) + 0x10);
                goto L_1798E20;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0) + 0x10));
            L_1798E20:
            memcpy(x23, (MEM32(x0 + 0x28) < 0 ? pri : (x29 - 0x68)), x22);
            if ((MEM8(MEM64(x20 + 0x20) + 0x132) & 1) != 0) {
                x0 = MEM64(x20 + 0x20);
                goto L_1798E4C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x20 + 0x20));
            L_1798E4C:
            if ((MEM8(MEM64(MEM64(x0 + 0xC0)) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x0 + 0xC0));
                goto L_1798E60;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x0 + 0xC0)));
            L_1798E60:
            il2cpp_helper_0xB0E970(this);
            if (MEM64(x28 + 0x28) != MEM64(x28 + 0x28)) goto L_1798EA8;
            return;
            L_1798EA8:
            __stack_chk_fail(x0);
        }

        // GenericInstMethod: PriorityQueueItem<AdvPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x1798EC8 Offset: 0x1798EC8
        internal void .ctor(TValue val, TPriority pri)
        {
            MEM32(this + 0x14) = f0;
            MEM32(this + 0x10) = MEM32(val + 0x10);
            this._priority = MEM64(val);
            return;
        }

        // GenericInstMethod: PriorityQueueItem<IntelUniversePathCalculator.UniversePathCalcNode, float>..ctor
        // RVA: 0x1798EF4 Offset: 0x1798EF4
        internal void .ctor(TValue val, TPriority pri)
        {
            this._priority = MEM64(val);
            MEM64(this + 0x8) = MEM64(val + 0x8);
            IL2CPP_WRITE_BARRIER((this + 8), 0);
            MEM32(this + 0x20) = f0;
            return;
        }

        // GenericInstMethod: PriorityQueueItem<NpcPathfinder.SectorPathNode, float>..ctor
        // RVA: 0x1798F44 Offset: 0x1798F44
        internal void .ctor(TValue val, TPriority pri)
        {
            MEM32(this + 0x1C) = f0;
            MEM32(this + 0x18) = MEM32(val + 0x18);
            MEM64(this + 0x10) = MEM64(val + 0x10);
            this._priority = MEM64(val);
            return;
        }

        // GenericInstMethod: PriorityQueueItem<PathFinder.SectorPathNode, float>..ctor
        // RVA: 0x1798F80 Offset: 0x1798F80
        internal void .ctor(TValue val, TPriority pri)
        {
            MEM64(this + 0x10) = MEM64(val + 0x10);
            MEM64(this + 0x18) = MEM64(val + 0x18);
            IL2CPP_WRITE_BARRIER(this, 0);
            MEM32(this + 0x30) = f0;
            return;
        }

        // GenericInstMethod: PriorityQueueItem<WorldStationSeeder.StationSpawnSector, float>..ctor
        // RVA: 0x1798FCC Offset: 0x1798FCC
        internal void .ctor(TValue val, TPriority pri)
        {
            this._priority = val;
            MEM64(this + 0x8) = pri;
            IL2CPP_WRITE_BARRIER(this, 0);
            MEM32(this + 0x10) = f0;
            return;
        }
    }
}
