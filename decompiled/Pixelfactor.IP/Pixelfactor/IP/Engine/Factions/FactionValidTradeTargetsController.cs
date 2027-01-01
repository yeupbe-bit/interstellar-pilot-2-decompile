// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2006
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionValidTradeTargetsController
    {
        // ---- Methods ----

        // RVA: 0x2103440 Offset: 0x2103440
        public static void Get(Faction faction, List<CargoTrader> list, out bool foundRefinery)
        {
            if ((*(0x3B0BC87) & 1) != 0) {
                x0 = faction;
                x1 = list;
                x19 = 0x3b0b000;
                x2 = foundRefinery;
                x20 = foundRefinery;
                x21 = list;
                x22 = faction;
                goto L_21034CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC87) = 1;
            x19 = 0x3b0b000;
            L_21034CC:
            if (faction == 0) goto L_2103824;
            MEM8(foundRefinery) = 0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(faction + 0xA0);
                x23 = MEM64(faction + 0x198);
                goto L_21034F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(faction + 0xA0);
            x23 = MEM64(faction + 0x198);
            L_21034F4:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_21037E8;
            if (MEM64(faction + 0xA0) == 0) {
                x0 = t1;
                goto L_2103824;
            }
            if (MEM64(MEM64(faction + 0xA0) + 0x28) == 0) {
                x0 = t1;
                x19 = MEM64(MEM64(faction + 0xA0) + 0x28);
                goto L_2103824;
            }
            if (MEM16(MEM64(MEM64(MEM64(faction + 0xA0) + 0x28)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<int>);
                x19 = MEM64(MEM64(faction + 0xA0) + 0x28);
                goto L_2103550;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<int>);
            x10 = (MEM64(MEM64(MEM64(MEM64(faction + 0xA0) + 0x28)) + 0xB0) + 8);
            x19 = MEM64(MEM64(faction + 0xA0) + 0x28);
            x8 = MEM64(MEM64(MEM64(faction + 0xA0) + 0x28));
            x9 = MEM16(MEM64(MEM64(MEM64(faction + 0xA0) + 0x28)) + 0x12A);
            L_2103538:
            if (MEM64(x10 - 0x8) == x1) goto L_2103560;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2103538;
            }
            L_2103550:
            il2cpp_helper_0xB00148(x19);
            goto L_210356C;
            L_2103560:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_210356C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_2103828;
            }
            x0 = t2;
            x19 = t2;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = 1;
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(typeof(System.Collections.Generic.IEnumerator<int>));
            L_21035A0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_21035D0;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21035B8:
            if (MEM64(x10 - 0x8) == x1) goto L_21035E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21035B8;
            }
            L_21035D0:
            il2cpp_helper_0xB00148(x19);
            goto L_21035EC;
            L_21035E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21035EC:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_210377C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_210362C;
            }
            x0 = t3;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2103614:
            if (MEM64(x10 - 0x8) == x1) goto L_210363C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2103614;
            }
            L_210362C:
            il2cpp_helper_0xB00148(x19);
            goto L_2103648;
            L_210363C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2103648:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x25 = t4;
                goto L_2103668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x25 = t4;
            L_2103668:
            if (local_b7fb != 0) goto L_210367C;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            local_b7fb = x26;
            L_210367C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2103690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2103690:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2103804;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x25);
            t6 = Pixelfactor.IP.Engine.Factions.FactionValidTradeTargetsController.IsTraderUnitValid(faction, x23, t5);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21035A0;
            }
            if (t5 == 0) {
                x0 = t6;
                goto L_2103808;
            }
            if (MEM64(t5 + 0xA8) == 0) {
                x0 = MEM64(t5 + 0xA8);
                goto L_210380C;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(MEM64(t5 + 0xA8));
            if ((t7 & 1) == 0) {
                x0 = t7;
                x25 = t5;
                goto L_21036F4;
            }
            if (MEM64(t5 + 0xA8) == 0) {
                x0 = MEM64(t5 + 0xA8);
                goto L_2103820;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.RequestDock(MEM64(t5 + 0xA8), t5, faction);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_21035A0;
            }
            x0 = t8;
            x25 = t5;
            L_21036F4:
            if (MEM64(x25 + 0xE0) == 0) goto L_2103810;
            if (MEM32(MEM64(x25 + 0xE0) + 0x38) != 1) goto L_210370C;
            MEM8(foundRefinery) = x26;
            L_210370C:
            if (MEM64(x25 + 0x88) == 0) goto L_2103814;
            if (list == 0) goto L_2103818;
            MEM32(list + 0x1C) = (MEM32(list + 0x1C) + 1);
            if (MEM64(list + 0x10) == 0) {
                x1 = MEM64(MEM64(x25 + 0x88) + 0x198);
                goto L_210381C;
            }
            if (MEM64(list + 0x18) >= MEM32(MEM64(list + 0x10) + 0x18)) {
                x1 = MEM64(MEM64(x25 + 0x88) + 0x198);
                x9 = methodof(System.Collections.Generic.List<CargoTrader>.Add());
                goto L_2103764;
            }
            MEM32(list + 0x18) = (MEM64(list + 0x18) + 1);
            MEM64((MEM64(list + 0x10) + MEM64(list + 0x18)) + 0x20) = MEM64(MEM64(x25 + 0x88) + 0x198);
            IL2CPP_WRITE_BARRIER(((MEM64(list + 0x10) + MEM64(list + 0x18)) + 0x20), MEM64(MEM64(x25 + 0x88) + 0x198));
            goto L_21035A0;
            L_2103764:
            System.Collections.Generic.List<object>.AddWithResize(list, x1);
            goto L_21035A0;
            L_210377C:
            x21 = 0;
            L_2103780:
            if (x19 == 0) goto L_21037E4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21037BC;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21037A4:
            if (MEM64(x10 - 0x8) == x1) goto L_21037CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21037A4;
            }
            L_21037BC:
            il2cpp_helper_0xB00148(x19);
            goto L_21037D8;
            L_21037CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21037D8:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21037E4:
            if (x21 != 0) goto L_210382C;
            L_21037E8:
            return;
            L_2103804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2103808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210380C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2103810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2103814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2103818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210381C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2103820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2103824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2103828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210382C:
            il2cpp_helper_0xAF5570(x21);
            goto L_2103870;
            L_2103870:
            if (x1 != 1) {
                x20 = x0;
                goto L_2103890;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x21 = MEM64(t10);
            goto L_2103780;
            L_2103890:
            if (x19 == 0) {
                x21 = 0;
                goto L_21038F8;
            }
            x21 = 0;
            L_2103898:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21038D0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21038B8:
            if (MEM64(x10 - 0x8) == x1) goto L_21038E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21038B8;
            }
            L_21038D0:
            il2cpp_helper_0xB00148(x19);
            goto L_21038EC;
            L_21038E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21038EC:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21038F8:
            if (x21 != 0) goto L_2103904;
            _Unwind_Resume(x20);
            L_2103904:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_2103898;
            }
            x20 = x0;
            goto L_21038F8;
        }

        // RVA: 0x2103B2C Offset: 0x2103B2C
        public static void CheckValidTraderTarget(Unit traderUnit, Faction faction, List<CargoTrader> list)
        {
            if ((*(0x3B0BC88) & 1) != 0) {
                x1 = faction;
                x19 = list;
                x2 = list;
                x20 = traderUnit;
                x21 = faction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2103B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.Contains()));
            *(0x3B0BC88) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2103B84:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2103B94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2103B94:
            if (*(0x3B067FB) != 0) goto L_2103BB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2103BB4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2103BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2103BC8:
            t1 = Pixelfactor.IP.Engine.Factions.FactionValidTradeTargetsController.IsTraderUnitValid(faction, MEM64(MEM64(x0 + 0xB8) + 0x10), traderUnit);
            if ((t1 & 1) == 0) goto L_2103C0C;
            if (traderUnit == 0) {
                x0 = t1;
                goto L_2103C98;
            }
            if (MEM64(traderUnit + 0x88) == 0) {
                x0 = t1;
                goto L_2103C98;
            }
            if (list == 0) {
                x0 = t1;
                goto L_2103C98;
            }
            t2 = System.Collections.Generic.List<object>.Contains(list, MEM64(MEM64(traderUnit + 0x88) + 0x198));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2103C1C;
            }
            L_2103C0C:
            return;
            L_2103C1C:
            if (MEM64(traderUnit + 0x88) == 0) goto L_2103C98;
            MEM32(list + 0x1C) = (MEM32(list + 0x1C) + 1);
            if (MEM64(list + 0x10) == 0) {
                x1 = MEM64(MEM64(traderUnit + 0x88) + 0x198);
                goto L_2103C98;
            }
            if (MEM64(list + 0x18) >= MEM32(MEM64(list + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<CargoTrader>.Add());
                goto L_2103C78;
            }
            MEM32(list + 0x18) = (MEM64(list + 0x18) + 1);
            MEM64((MEM64(list + 0x10) + MEM64(list + 0x18)) + 0x20) = MEM64(MEM64(traderUnit + 0x88) + 0x198);
            IL2CPP_WRITE_BARRIER(((MEM64(list + 0x10) + MEM64(list + 0x18)) + 0x20), MEM64(MEM64(traderUnit + 0x88) + 0x198)); // tail call
            return;
            L_2103C78:
            System.Collections.Generic.List<object>.AddWithResize(list, MEM64(MEM64(traderUnit + 0x88) + 0x198)); // tail call
            return;
            L_2103C98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210391C Offset: 0x210391C
        private static bool IsTraderUnitValid(Faction faction, EngineASX engine, Unit traderUnit)
        {
            if ((*(0x3B0BC89) & 1) != 0) {
                x1 = engine;
                x19 = traderUnit;
                x2 = traderUnit;
                x20 = faction;
                x21 = engine;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2103978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC89) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2103978:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2103988;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2103988:
            t1 = UnityEngine.Object.op_Inequality(traderUnit, 0);
            if ((t1 & 1) == 0) goto L_2103A90;
            if (traderUnit == 0) {
                x0 = t1;
                goto L_2103B28;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(traderUnit);
            if ((t2 & 1) == 0) goto L_2103A90;
            if (faction == 0) {
                x0 = t2;
                goto L_2103B28;
            }
            if (MEM64(traderUnit + 0x20) == 0) {
                x0 = t2;
                goto L_2103B28;
            }
            if (MEM64(faction + 0xF0) == 0) {
                x0 = MEM64(faction + 0xF0);
                goto L_2103B28;
            }
            t3 = System.Collections.Generic.HashSet<int>.Contains(MEM64(faction + 0xF0), MEM32(MEM64(traderUnit + 0x20) + 0x70));
            if ((t3 & 1) != 0) goto L_2103A90;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(traderUnit + 0xA8);
                goto L_21039F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(traderUnit + 0xA8);
            L_21039F0:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_2103A90;
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(faction);
            if ((t5 & 1) != 0) goto L_2103A2C;
            if (MEM8(faction + 0x1F1) != 0) goto L_2103A2C;
            if (MEM64(traderUnit + 0xE0) == 0) {
                x0 = t5;
                goto L_2103B28;
            }
            if (MEM8(MEM64(traderUnit + 0xE0) + 0x30) == 0) goto L_2103A90;
            L_2103A2C:
            if (MEM64(traderUnit + 0xA8) == 0) {
                x0 = MEM64(traderUnit + 0xA8);
                goto L_2103B28;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(MEM64(traderUnit + 0xA8), faction);
            if ((t6 & 1) != 0) goto L_2103A90;
            t7 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(faction, MEM64(traderUnit + 0xA8));
            if ((t7 & 1) != 0) goto L_2103A90;
            if (MEM64(traderUnit + 0xA8) == 0) {
                x0 = MEM64(traderUnit + 0xA8);
                goto L_2103B28;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(traderUnit + 0xA8), faction);
            if (engine == 0) goto L_2103B28;
            t9 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(engine);
            if (t9 == 0) {
                x0 = t9;
                goto L_2103B28;
            }
            if (t8 >= MEM32(t9 + 0x374)) goto L_2103AA8;
            L_2103A90:
            x0 = 0;
            L_2103A94:
            return x0;
            L_2103AA8:
            t10 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(faction);
            if ((t10 & 1) != 0) goto L_2103B20;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2103AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2103AD0:
            if (*(0x3B067FB) != 0) goto L_2103AF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2103AF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2103B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2103B04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2103B28;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.IsUnitExcludedFromNpcTraderTargets(MEM64(MEM64(x0 + 0xB8) + 0x10), traderUnit);
            if ((t11 & 1) != 0) goto L_2103A90;
            L_2103B20:
            x0 = 1;
            goto L_2103A94;
            L_2103B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
