// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1967
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionFleetComposition
    {
        // ---- Fields ----
        private Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem> rpByFactionStategy; // 0x10
        private Faction faction; // 0x18
        private int totalFactionShipRp; // 0x20
        private float totalShipSize; // 0x24
        private int numShips; // 0x28

        // ---- Methods ----

        // RVA: 0x20F0104 Offset: 0x20F0104
        public int get_TotalFactionShipRp()
        {
            return this.totalFactionShipRp;
        }

        // RVA: 0x20F010C Offset: 0x20F010C
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x20F0114 Offset: 0x20F0114
        public void set_Faction(Faction value)
        {
            this.faction = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x20F011C Offset: 0x20F011C
        public void Compile()
        {
            if ((*(0x3B0BBD3) & 1) != 0) {
                x19 = this;
                goto L_20F018C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBD3) = 1;
            L_20F018C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.rpByFactionStategy == 0) {
                x0 = this.rpByFactionStategy;
                goto L_20F0290;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.Clear(this.rpByFactionStategy);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20F0290;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 1);
            if (t1 == 0) goto L_20F0274;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20F0200:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F0268;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20F0224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20F0224:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20F0200;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_20F0288;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t4;
                goto L_20F028C;
            }
            if (MEM32(MEM64(x20 + 0xE0) + 0xE0) != 1) {
                x0 = t4;
                goto L_20F0200;
            }
            if (MEM32(MEM64(x20 + 0xE0) + 0xA0) != 0) {
                x0 = t4;
                goto L_20F0200;
            }
            Pixelfactor.IP.Engine.Factions.FactionFleetComposition.AddShipInternal(this, x20);
            goto L_20F0200;
            L_20F0268:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20F0274:
            return;
            L_20F0288:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F028C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F0290:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F02A8;
            L_20F02A8:
            if (x1 != 1) {
                x19 = x0;
                goto L_20F02DC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20F0274;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_20F02DC:
            x20 = 0;
            goto L_20F02E8;
            L_20F02E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20F0300;
            _Unwind_Resume(x19);
            L_20F0300:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F070C Offset: 0x20F070C
        public void AddUnit(Unit ship)
        {
            if (ship == 0) {
                x0 = this;
                x1 = ship;
                goto L_20F0740;
            }
            if (MEM64(ship + 0xE0) == 0) goto L_20F0740;
            if (MEM32(MEM64(ship + 0xE0) + 0xE0) != 1) goto L_20F0730;
            if (MEM32(MEM64(ship + 0xE0) + 0xA0) == 0) goto L_20F0738;
            L_20F0730:
            return;
            L_20F0738:
            Pixelfactor.IP.Engine.Factions.FactionFleetComposition.AddShipInternal(this, ship); // tail call
            return;
            L_20F0740:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20F0744 Offset: 0x20F0744
        public void RemoveUnit(Unit ship)
        {
            if (ship == 0) {
                x0 = this;
                x1 = ship;
                goto L_20F0778;
            }
            if (MEM64(ship + 0xE0) == 0) goto L_20F0778;
            if (MEM32(MEM64(ship + 0xE0) + 0xE0) != 1) goto L_20F0768;
            if (MEM32(MEM64(ship + 0xE0) + 0xA0) == 0) goto L_20F0770;
            L_20F0768:
            return;
            L_20F0770:
            Pixelfactor.IP.Engine.Factions.FactionFleetComposition.RemoveShipInternal(this, ship); // tail call
            return;
            L_20F0778:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20F0340 Offset: 0x20F0340
        private void AddShipInternal(Unit ship)
        {
            if ((*(0x3B0BBD4) & 1) != 0) {
                x0 = this;
                x1 = ship;
                x19 = this;
                x20 = ship;
                goto L_20F0408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionFleetComposition.FactionFleetCompositionItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipPurposeItem>.GetEnumerator()));
            *(0x3B0BBD4) = 1;
            L_20F0408:
            local_58 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_20 = f0;
            local_28 = f0;
            this.numShips = (this.numShips + 1);
            if (ship == 0) goto L_20F0604;
            if (MEM64(ship + 0xE0) == 0) goto L_20F0604;
            if (MEM64(MEM64(ship + 0xE0) + 0x20) == 0) {
                x0 = MEM64(MEM64(ship + 0xE0) + 0x20);
                goto L_20F0604;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(ship + 0xE0) + 0x20));
            local_50 = local_8;
            local_60 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.TryGetValue()));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.set_Item()));
            L_20F0498:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20F053C;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_20F05F8;
            }
            if (this.rpByFactionStategy == 0) {
                x0 = this.rpByFactionStategy;
                goto L_20F05FC;
            }
            t3 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.rpByFactionStategy, MEM32(x23 + 0x10), (sp + 0x48));
            if ((t3 & 1) == 0) goto L_20F04D8;
            if (0x3b0b000 != 0) {
                x0 = t3;
                x21 = 0x3b0b000;
                goto L_20F04FC;
            }
            x0 = t3;
            goto L_20F05EC;
            L_20F04D8:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_20F0600;
            System.Object.ctor(x0);
            local_48 = x0;
            if (x0 == 0) goto L_20F05EC;
            x21 = x0;
            L_20F04FC:
            if (MEM64(ship + 0xE0) == 0) goto L_20F05F0;
            MEM32(x21 + 0x10) = (MEM32(x21 + 0x10) + (MEM32(x23 + 0x14) * (float)(MEM32(MEM64(ship + 0xE0) + 0xBC))));
            if (this.rpByFactionStategy == 0) {
                x0 = this.rpByFactionStategy;
                goto L_20F05F4;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.set_Item(this.rpByFactionStategy, MEM32(x23 + 0x10), x21);
            goto L_20F0498;
            L_20F053C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_20F0548:
            if (MEM64(ship + 0xE0) == 0) goto L_20F0604;
            this.totalFactionShipRp = (MEM32(MEM64(ship + 0xE0) + 0xBC) + this.totalFactionShipRp);
            this.totalShipSize = (this.totalShipSize + MEM32(MEM64(ship + 0xE0) + 0x18));
            if (this.rpByFactionStategy == 0) {
                x0 = this.rpByFactionStategy;
                goto L_20F0604;
            }
            t4 = System.Collections.Generic.Dictionary<Int32Enum, object>.GetEnumerator(this.rpByFactionStategy);
            x0 = t4;
            L_20F0584:
            t5 = System.Collections.Generic.Dictionary.Enumerator<Int32Enum, object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20F05B4;
            }
            if (local_38 == 0) {
                x0 = t5;
                goto L_20F05E8;
            }
            MEM32(local_38 + 0x14) = (MEM32(local_38 + 0x10) / (float)(this.totalFactionShipRp));
            x0 = t5;
            goto L_20F0584;
            L_20F05B4:
            System.Collections.Generic.Dictionary.Enumerator<Int32Enum, object>.Dispose((sp + 0x20));
            L_20F05C8:
            return;
            L_20F05E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F05EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F05F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F05F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F05F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F05FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F0600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F0604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F0630;
            L_20F0630:
            if (x1 != 1) {
                x21 = x0;
                goto L_20F066C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t6) == 0) goto L_20F0548;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x21 = x0;
            L_20F066C:
            x22 = 0;
            goto L_20F0678;
            L_20F0678:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x22 == 0) goto L_20F06F8;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_20F06D4;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.Dictionary.Enumerator<Int32Enum, object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20F05C8;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x21 = x0;
            L_20F06D4:
            x19 = 0;
            goto L_20F06E0;
            L_20F06E0:
            System.Collections.Generic.Dictionary.Enumerator<Int32Enum, object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_20F0700;
            L_20F06F8:
            _Unwind_Resume(x21);
            L_20F0700:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F077C Offset: 0x20F077C
        private void RemoveShipInternal(Unit ship)
        {
            if ((*(0x3B0BBD5) & 1) != 0) {
                x0 = this;
                x1 = ship;
                x19 = this;
                x20 = ship;
                goto L_20F0828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipPurposeItem>.GetEnumerator()));
            *(0x3B0BBD5) = 1;
            L_20F0828:
            local_58 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_20 = f0;
            local_28 = f0;
            this.numShips = (this.numShips - 1);
            if (ship == 0) goto L_20F09D0;
            if (MEM64(ship + 0xE0) == 0) goto L_20F09D0;
            if (MEM64(MEM64(ship + 0xE0) + 0x20) == 0) {
                x0 = MEM64(MEM64(ship + 0xE0) + 0x20);
                goto L_20F09D0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(ship + 0xE0) + 0x20));
            local_50 = local_8;
            local_60 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.TryGetValue()));
            L_20F08B0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20F0914;
            }
            if (x27 == 0) {
                x0 = t2;
                goto L_20F09C0;
            }
            if (this.rpByFactionStategy == 0) {
                x0 = this.rpByFactionStategy;
                goto L_20F09C4;
            }
            t3 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.rpByFactionStategy, MEM32(x27 + 0x10), (sp + 0x48));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20F08B0;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_20F09C8;
            }
            if (MEM64(ship + 0xE0) == 0) {
                x0 = t3;
                goto L_20F09CC;
            }
            *(0x10) = (*(0x10) - (MEM32(x27 + 0x14) * (float)(MEM32(MEM64(ship + 0xE0) + 0xBC))));
            x0 = t3;
            goto L_20F08B0;
            L_20F0914:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_20F0920:
            if (MEM64(ship + 0xE0) == 0) goto L_20F09D0;
            this.totalFactionShipRp = (this.totalFactionShipRp - MEM32(MEM64(ship + 0xE0) + 0xBC));
            this.totalShipSize = (this.totalShipSize - MEM32(MEM64(ship + 0xE0) + 0x18));
            if (cond_PL) {
                x8 = MEM64(ship + 0xE0);
                goto L_20F0950;
            }
            this.totalFactionShipRp = 0;
            x8 = MEM64(ship + 0xE0);
            L_20F0950:
            if (this.rpByFactionStategy == 0) {
                x0 = this.rpByFactionStategy;
                goto L_20F09D0;
            }
            t4 = System.Collections.Generic.Dictionary<Int32Enum, object>.GetEnumerator(this.rpByFactionStategy);
            x0 = t4;
            L_20F0964:
            t5 = System.Collections.Generic.Dictionary.Enumerator<Int32Enum, object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20F0994;
            }
            if (local_38 == 0) {
                x0 = t5;
                goto L_20F09BC;
            }
            MEM32(local_38 + 0x14) = (MEM32(local_38 + 0x10) / (float)(this.totalFactionShipRp));
            x0 = t5;
            goto L_20F0964;
            L_20F0994:
            System.Collections.Generic.Dictionary.Enumerator<Int32Enum, object>.Dispose((sp + 0x20));
            L_20F09A0:
            return;
            L_20F09BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F09C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F09C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F09C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F09CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20F09D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20F09EC;
            L_20F09EC:
            if (x1 != 1) {
                x21 = x0;
                goto L_20F0A28;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t6) == 0) goto L_20F0920;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x21 = x0;
            L_20F0A28:
            x22 = 0;
            goto L_20F0A34;
            L_20F0A34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x22 == 0) goto L_20F0AA4;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_20F0A88;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.Dictionary.Enumerator<Int32Enum, object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20F09A0;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x21 = x0;
            L_20F0A88:
            x19 = 0;
            goto L_20F0A94;
            L_20F0A94:
            System.Collections.Generic.Dictionary.Enumerator<Int32Enum, object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_20F0AAC;
            L_20F0AA4:
            _Unwind_Resume(x21);
            L_20F0AAC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F0AC0 Offset: 0x20F0AC0
        public float get_AverageShipSize()
        {
            if (this.totalShipSize <= 0) {
                x0 = this;
                goto L_20F0ADC;
            }
            L_20F0ADC:
            return this;
        }

        // RVA: 0x20F030C Offset: 0x20F030C
        public bool ShouldConsiderUnitClass(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_20F033C;
            }
            if (MEM32(unitClass + 0xE0) != 1) goto L_20F0330;
            x0 = (MEM32(unitClass + 0xA0) == 0 ? 1 : 0);
            goto L_20F0334;
            L_20F0330:
            x0 = 0;
            L_20F0334:
            return x0;
            L_20F033C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F0AE0 Offset: 0x20F0AE0
        public float GetPercentageOf(FactionStrategy strategy)
        {
            if ((*(0x3B0BBD6) & 1) != 0) {
                x1 = strategy;
                x19 = strategy;
                x20 = this;
                goto L_20F0B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>.TryGetValue()));
            *(0x3B0BBD6) = 1;
            L_20F0B14:
            local_8 = 0;
            if (this.rpByFactionStategy == 0) {
                x0 = this.rpByFactionStategy;
                goto L_20F0B5C;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.rpByFactionStategy, strategy, (sp + 8));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20F0B4C;
            }
            if (0 == 0) {
                x0 = t1;
                goto L_20F0B5C;
            }
            x0 = t1;
            L_20F0B4C:
            return x0;
            L_20F0B5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F0B60 Offset: 0x20F0B60
        public int get_NumShips()
        {
            return this.numShips;
        }

        // RVA: 0x20F0B68 Offset: 0x20F0B68
        public float get_TotalShipSize()
        {
            return this;
        }

        // RVA: 0x20F0B70 Offset: 0x20F0B70
        public IEnumerable<KeyValuePair<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>> get_RpByFactionStategy()
        {
            return this.rpByFactionStategy;
        }

        // RVA: 0x20F0B78 Offset: 0x20F0B78
        public void .ctor()
        {
            if ((*(0x3B0BBD7) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>));
                goto L_20F0BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>));
            *(0x3B0BBD7) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<FactionStrategy, FactionFleetComposition.FactionFleetCompositionItem>));
            L_20F0BB8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20F0BFC;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.rpByFactionStategy = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_20F0BFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
