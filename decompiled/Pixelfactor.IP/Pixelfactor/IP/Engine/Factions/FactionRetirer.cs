// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1996
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionRetirer
    {
        // ---- Methods ----

        // RVA: 0x20FE7C8 Offset: 0x20FE7C8
        public static bool ShouldRetireFaction(Faction faction)
        {
            if ((*(0x3B0BC5A) & 1) != 0) {
                x19 = faction;
                goto L_20FE7F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.get_Count()));
            *(0x3B0BC5A) = 1;
            L_20FE7F4:
            t1 = Pixelfactor.IP.Engine.Factions.FactionRetirer.IsFactionOldEnoughToRetire(faction);
            if ((t1 & 1) == 0) goto L_20FE848;
            t2 = Pixelfactor.IP.Engine.Factions.FactionRetirer.EnoughTimeSinceNoBuiltUnits(faction);
            if ((t2 & 1) == 0) goto L_20FE848;
            if (faction == 0) {
                x0 = t2;
                goto L_20FE860;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            if ((t3 & 1) == 0) goto L_20FE830;
            if (MEM64(faction + 0x208) == 0) {
                x0 = t3;
                goto L_20FE860;
            }
            if (MEM32(MEM64(faction + 0x208) + 0x20) == 0) goto L_20FE858;
            L_20FE830:
            t4 = Pixelfactor.IP.Engine.Factions.Faction.EstimateNonMinorShipAndStationCount(faction);
            x0 = (t4 < 1 ? 1 : 0);
            goto L_20FE84C;
            L_20FE848:
            x0 = 0;
            L_20FE84C:
            return x0;
            L_20FE858:
            x0 = 1;
            goto L_20FE84C;
            L_20FE860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FE8FC Offset: 0x20FE8FC
        private static bool EnoughTimeSinceNoBuiltUnits(Faction faction)
        {
            if (faction == 0) {
                x0 = faction;
                goto L_20FE958;
            }
            if (MEM64(faction + 0x198) == 0) {
                x0 = MEM64(faction + 0x198);
                goto L_20FE958;
            }
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x198);
                goto L_20FE958;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(faction + 0x198));
            if (t1 == 0) {
                x0 = t1;
                goto L_20FE958;
            }
            if (MEM64(t1 + 0x2D0) == 0) {
                x0 = t1;
                goto L_20FE958;
            }
            return ((MEM64(MEM64(faction + 0x198) + 0x600) - MEM64(MEM64(faction + 0x1A0) + 0x90)) > ((int)(MEM32(MEM64(t1 + 0x2D0) + 0x5C))) ? 1 : 0);
            L_20FE958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FE864 Offset: 0x20FE864
        public static bool IsFactionOldEnoughToRetire(Faction faction)
        {
            if ((*(0x3B0BC5B) & 1) != 0) {
                x19 = faction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_20FE89C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0BC5B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_20FE89C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20FE8AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20FE8AC:
            t1 = Pixelfactor.IP.Engine.FactionExtensions.GetTimeSinceSpawn(faction);
            if (faction == 0) goto L_20FE8F8;
            if (MEM64(faction + 0x198) == 0) {
                x0 = MEM64(faction + 0x198);
                goto L_20FE8F8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(faction + 0x198));
            if (t2 == 0) {
                x0 = t2;
                goto L_20FE8F8;
            }
            if (MEM64(t2 + 0x2D0) == 0) {
                x0 = t2;
                goto L_20FE8F8;
            }
            return (t1 > MEM64(MEM64(t2 + 0x2D0) + 0x60) ? 1 : 0);
            L_20FE8F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FE95C Offset: 0x20FE95C
        public static void RetireFaction(Faction faction)
        {
            if ((*(0x3B0BC5C) & 1) != 0) {
                x19 = faction;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_20FE9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} retiring.." /* string literal */);
            *(0x3B0BC5C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_20FE9EC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20FEA04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20FEA04:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FEA5C;
            }
            t2 = System.String.Format("Faction {0} retiring.." /* string literal */, faction);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FEA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FEA48:
            Pixelfactor.IP.LogWrapper.Log(x20, faction, 1);
            L_20FEA5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20FEA6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20FEA6C:
            if (*(0x3B067FB) != 0) goto L_20FEA8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20FEA8C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20FEAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20FEAA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20FEBE0;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyFactionRetiring(MEM64(MEM64(x0 + 0xB8) + 0x10), faction);
            t3 = Pixelfactor.IP.Engine.Factions.FactionRetirer.ShouldShowFactionRetireMessage(faction);
            if ((t3 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_20FEAD4;
            }
            Pixelfactor.IP.Engine.Factions.FactionRetirer.CreateFactionRetireMessage(faction);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_20FEAD4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20FEAE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20FEAE4:
            Pixelfactor.IP.Engine.FactionExtensions.UndockAllUnits(faction);
            if (faction == 0) goto L_20FEBE0;
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t4 == 0) goto L_20FEB6C;
            t5 = System.Collections.Generic.List<object>.GetEnumerator(t4);
            x0 = t5;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_20FEB2C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20FEB60;
            }
            if (0 == 0) {
                x0 = t6;
                goto L_20FEBD8;
            }
            if (*(0x30) == 0) {
                x0 = t6;
                goto L_20FEB2C;
            }
            if (*(0x88) == 0) {
                x0 = *(0x88);
                goto L_20FEBDC;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.UndockAllDockedUnits(*(0x88));
            x0 = t7;
            goto L_20FEB2C;
            L_20FEB60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20FEB6C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20FEB7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20FEB7C:
            Pixelfactor.IP.Engine.FactionExtensions.LoseOwnershipOfAllUnitsOfType(faction, 4);
            Pixelfactor.IP.Engine.FactionExtensions.LoseOwnershipOfAllUnitsOfType(faction, 2);
            Pixelfactor.IP.Engine.FactionExtensions.LoseOwnershipOfAllUnitsOfType(faction, 1);
            Pixelfactor.IP.Engine.Factions.Faction.DestroyAllFactionPeople(faction);
            Pixelfactor.IP.Engine.Factions.Faction.SafeDestroy(faction);
            return;
            L_20FEBD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FEBDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FEBE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20FEBF0;
            L_20FEBF0:
            if (x1 != 1) {
                x20 = x0;
                goto L_20FEC2C;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) == 0) goto L_20FEB6C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_20FEC2C:
            x21 = 0;
            goto L_20FEC38;
            L_20FEC38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_20FEC58;
            _Unwind_Resume(x20);
            L_20FEC58:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20FEC64 Offset: 0x20FEC64
        private static bool ShouldShowFactionRetireMessage(Faction faction)
        {
            if ((*(0x3B0BC5D) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_20FEC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC5D) = 1;
            L_20FEC9C:
            if (faction == 0) goto L_20FED84;
            if (MEM32(faction + 0x1B4) == 0x10) goto L_20FECF8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x1A0);
                goto L_20FECC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x1A0);
            L_20FECC8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20FECF8;
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = t1;
                goto L_20FED84;
            }
            if (MEM64(MEM64(faction + 0x1A0) + 0xE0) == 0) {
                x0 = MEM64(MEM64(faction + 0x1A0) + 0xE0);
                goto L_20FED84;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(MEM64(faction + 0x1A0) + 0xE0));
            if ((t2 & 1) == 0) goto L_20FED08;
            L_20FECF8:
            x0 = 0;
            L_20FECFC:
            return x0;
            L_20FED08:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM64(faction + 0xD0);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20FED24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM64(faction + 0xD0);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20FED24:
            if (*(0x3B07B16) != 0) goto L_20FED44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20FED44:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20FED58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20FED58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20FED84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20FED84;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_20FED84;
            x0 = (x19 >= MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x58) ? 1 : 0);
            goto L_20FECFC;
            L_20FED84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FED88 Offset: 0x20FED88
        public static void CreateFactionRetireMessage(Faction faction)
        {
            if ((*(0x3B0BC5E) & 1) != 0) {
                x19 = faction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_20FEDE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("{0} resigned today" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("News: {0} {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("The {0} faction resigned today" /* string literal */);
            *(0x3B0BC5E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_20FEDE8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20FEEE0;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (faction == 0) goto L_20FEEE0;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(faction);
            t2 = Pixelfactor.IP.Engine.Factions.FactionRetirer.GetFactionRetiresSubject(faction);
            t3 = System.String.Format("News: {0} {1}" /* string literal */, t1, t2);
            MEM64(x0 + 0x60) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t3);
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            t5 = System.String.Format(MEM64(((t4 & 1) != 0 ? &slot("{0} resigned today" /* string literal */) : &slot("The {0} faction resigned today" /* string literal */))), MEM64(faction + 0x1C0));
            MEM64(x0 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t5);
            if (MEM64(faction + 0x198) == 0) goto L_20FEEE0;
            t6 = UnityEngine.Random.get_value();
            if (MEM64(MEM64(faction + 0x198) + 0x4B0) == 0) goto L_20FEEE0;
            Pixelfactor.IP.Engine.GamePlayer.AddMessageDelayed(MEM64(MEM64(faction + 0x198) + 0x4B0), x0, 1, 0, 0); // tail call
            return;
            L_20FEEE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FEEE4 Offset: 0x20FEEE4
        private static string GetFactionRetiresSubject(Faction faction)
        {
            if ((*(0x3B0BC5F) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_20FEF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT("Collapses" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Resigns" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Folds" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Retires" /* string literal */);
            *(0x3B0BC5F) = 1;
            L_20FEF4C:
            if (faction == 0) goto L_20FF17C;
            if (MEM64(faction + 0x110) == 0) {
                x0 = MEM64(faction + 0x110);
                goto L_20FF17C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(faction + 0x110));
            if ((t1 & 1) == 0) {
                x20 = &slot("Retires" /* string literal */);
                x21 = &slot("Resigns" /* string literal */);
                x8 = typeof(string[]);
                goto L_20FEFC0;
            }
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_20FF17C;
            if ("Resigns" /* string literal */ == 0) {
                x1 = "Resigns" /* string literal */;
                x19 = x0;
                x20 = &slot("Retires" /* string literal */);
                goto L_20FF000;
            }
            il2cpp_helper_0xB0EA84("Resigns" /* string literal */);
            if (x0 == 0) goto L_20FF184;
            x1 = "Resigns" /* string literal */;
            x19 = x0;
            x20 = &slot("Retires" /* string literal */);
            x8 = "Resigns" /* string literal */;
            goto L_20FF004;
            L_20FEFC0:
            il2cpp_helper_0xB0E9F0(x8);
            if (x0 == 0) goto L_20FF17C;
            if (MEM64(x21) == 0) {
                x1 = MEM64(x21);
                x19 = x0;
                goto L_20FF044;
            }
            il2cpp_helper_0xB0EA84(MEM64(x21));
            if (x0 == 0) goto L_20FF184;
            x1 = MEM64(x21);
            x19 = x0;
            x8 = MEM64(x21);
            goto L_20FF048;
            L_20FF000:
            x8 = 0;
            L_20FF004:
            if (MEM32(x19 + 0x18) == 0) goto L_20FF180;
            MEM64(x19 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x1);
            if (MEM64(x20) == 0) {
                x1 = MEM64(x20);
                goto L_20FF088;
            }
            il2cpp_helper_0xB0EA84(MEM64(x20));
            if (x0 == 0) goto L_20FF184;
            x1 = MEM64(x20);
            x8 = MEM64(x20);
            goto L_20FF08C;
            L_20FF044:
            x8 = 0;
            L_20FF048:
            if (MEM32(x19 + 0x18) == 0) goto L_20FF180;
            MEM64(x19 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x1);
            if (MEM64(x20) == 0) {
                x1 = MEM64(x20);
                goto L_20FF0A4;
            }
            il2cpp_helper_0xB0EA84(MEM64(x20));
            if (x0 == 0) goto L_20FF184;
            x1 = MEM64(x20);
            x8 = MEM64(x20);
            goto L_20FF0A8;
            L_20FF088:
            x8 = 0;
            L_20FF08C:
            if (MEM32(x19 + 0x18) <= 1) goto L_20FF180;
            MEM64(x19 + 0x28) = x8;
            x0 = (x19 + 0x28);
            goto L_20FF15C;
            L_20FF0A4:
            x8 = 0;
            L_20FF0A8:
            if (MEM32(x19 + 0x18) <= 1) goto L_20FF180;
            MEM64(x19 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x1);
            if ("Folds" /* string literal */ == 0) {
                x1 = "Folds" /* string literal */;
                goto L_20FF0F4;
            }
            il2cpp_helper_0xB0EA84("Folds" /* string literal */);
            if (x0 == 0) goto L_20FF184;
            x1 = "Folds" /* string literal */;
            x8 = "Folds" /* string literal */;
            goto L_20FF0F8;
            L_20FF0F4:
            x8 = 0;
            L_20FF0F8:
            if (MEM32(x19 + 0x18) <= 2) goto L_20FF180;
            MEM64(x19 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x1);
            if ("Collapses" /* string literal */ == 0) {
                x1 = "Collapses" /* string literal */;
                goto L_20FF144;
            }
            il2cpp_helper_0xB0EA84("Collapses" /* string literal */);
            if (x0 == 0) goto L_20FF184;
            x1 = "Collapses" /* string literal */;
            x8 = "Collapses" /* string literal */;
            goto L_20FF148;
            L_20FF144:
            x8 = 0;
            L_20FF148:
            if (MEM32(x19 + 0x18) <= 3) goto L_20FF180;
            MEM64(x19 + 0x38) = x8;
            x0 = (x19 + 0x38);
            L_20FF15C:
            IL2CPP_WRITE_BARRIER(x0, x1);
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x19); // tail call
            L_20FF17C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FF180:
            il2cpp_helper_0xB0EBC8(x0);
            L_20FF184:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }
    }
}
