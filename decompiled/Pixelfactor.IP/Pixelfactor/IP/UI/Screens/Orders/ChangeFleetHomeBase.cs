// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders
// TypeDefIndex: 563
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders
{
    public static class ChangeFleetHomeBase
    {
        // ---- Fields ----
        private static IEnumerable<Fleet> changingFleets; // 0x0
        private static Action callback; // 0x8

        // ---- Methods ----

        // RVA: 0x21CEFEC Offset: 0x21CEFEC
        public static void Change(IEnumerable<Fleet> fleets, Action cb)
        {
            il2cpp_helper_0x21E3228(fleets); // tail call
            return;
        }

        // RVA: 0x21CF148 Offset: 0x21CF148
        private static void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0C445) & 1) != 0) {
                x1 = selectedSector;
                x19 = selectedSector;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21CF17C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C445) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21CF17C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21CF18C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21CF18C:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_21CF1B0;
            Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.ShowSectorMap(selectedSector); // tail call
            return;
            L_21CF1B0:
            return;
        }

        // RVA: 0x21CF1BC Offset: 0x21CF1BC
        private static void ShowSectorMap(Sector selectedSector)
        {
            if ((*(0x3B0C446) & 1) != 0) {
                x0 = selectedSector;
                x19 = selectedSector;
                goto L_21CF204;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<SectorMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c.<ShowSectorMap>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
            *(0x3B0C446) = 1;
            L_21CF204:
            if (*(0x3B067FC) != 0) goto L_21CF224;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21CF224:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21CF2E4;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c);
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
                goto L_21CF25C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c);
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c));
            L_21CF25C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_21CF2C4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<SectorMapScreen>));
                goto L_21CF280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Action<SectorMapScreen>));
            L_21CF280:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21CF2E4;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase.<>c.<ShowSectorMap>b__4_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_21CF2C4:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(x20, selectedSector, x21); // tail call
            return;
            L_21CF2E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21CF2E8 Offset: 0x21CF2E8
        private static void SectorMapItemPicked(SectorMapForm sender, SectorMapSelectionItem selected)
        {
            if ((*(0x3B0C447) & 1) != 0) {
                x1 = selected;
                x19 = selected;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21CF364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C447) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21CF364:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = MEM64(selected);
                goto L_21CF378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = MEM64(selected);
            L_21CF378:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase));
                x24 = &slot(typeof(System.IDisposable));
                x25 = &slot(typeof(System.Collections.Generic.IEnumerable<Fleet>));
                goto L_21CF560;
            }
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8)) == 0) {
                x0 = t1;
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8));
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase));
                x24 = &slot(typeof(System.IDisposable));
                x25 = &slot(typeof(System.Collections.Generic.IEnumerable<Fleet>));
                goto L_21CF778;
            }
            if (MEM16(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8))) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8));
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase));
                x24 = &slot(typeof(System.IDisposable));
                x25 = &slot(typeof(System.Collections.Generic.IEnumerable<Fleet>));
                goto L_21CF3E4;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8))) + 0xB0) + 8);
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8));
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase));
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            x8 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8)));
            x9 = MEM16(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Orders.ChangeFleetHomeBase) + 0xB8))) + 0x12A);
            L_21CF3CC:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF3F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF3CC;
            }
            L_21CF3E4:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF400;
            L_21CF3F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF400:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x20 = t2;
                goto L_21CF788;
            }
            x0 = t2;
            x20 = t2;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21CF424:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CF454;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CF43C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF464;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF43C;
            }
            L_21CF454:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF470;
            L_21CF464:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF470:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21CF4EC;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_21CF4B0;
            }
            x0 = t3;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CF498:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF4C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF498;
            }
            L_21CF4B0:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF4CC;
            L_21CF4C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF4CC:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_21CF774;
            }
            Pixelfactor.IP.Engine.Fleet.SetHomeBaseToUnit(t4, x21);
            goto L_21CF424;
            L_21CF4EC:
            if (x20 == 0) {
                x21 = 0;
                x22 = 5;
                goto L_21CF550;
            }
            x21 = 0;
            x22 = 5;
            L_21CF4F8:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CF528;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CF510:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF538;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF510;
            }
            L_21CF528:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF544;
            L_21CF538:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF544:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_21CF550:
            if (x21 != 0) goto L_21CF78C;
            if (x22 == 5) goto L_21CF724;
            if (x22 != 0) goto L_21CF758;
            L_21CF560:
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x20 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_21CF778;
            }
            if (MEM16(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8))) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x20 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_21CF5A0;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8))) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(x23) + 0xB8));
            x8 = MEM64(MEM64(MEM64(MEM64(x23) + 0xB8)));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8))) + 0x12A);
            L_21CF588:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF5B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF588;
            }
            L_21CF5A0:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF5BC;
            L_21CF5B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF5BC:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                x20 = t6;
                goto L_21CF77C;
            }
            x0 = t6;
            x20 = t6;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            L_21CF5E0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21CF610;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CF5F8:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF620;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF5F8;
            }
            L_21CF610:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF62C;
            L_21CF620:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF62C:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21CF6B0;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21CF66C;
            }
            x0 = t7;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CF654:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF67C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF654;
            }
            L_21CF66C:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF688;
            L_21CF67C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF688:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_21CF770;
            }
            Pixelfactor.IP.Engine.Fleet.SetHomeBaseToSectorPosition(t8, MEM64(selected + 0x8), 0);
            goto L_21CF5E0;
            L_21CF6B0:
            if (x20 == 0) {
                x19 = 0;
                x21 = 5;
                goto L_21CF714;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x19 = 0;
                x21 = 5;
                goto L_21CF6EC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x19 = 0;
            x21 = 5;
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CF6D4:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF6FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF6D4;
            }
            L_21CF6EC:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF708;
            L_21CF6FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF708:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            L_21CF714:
            if (x19 != 0) goto L_21CF780;
            if (x21 == 5) goto L_21CF724;
            if (x21 != 0) goto L_21CF758;
            L_21CF724:
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) goto L_21CF778;
            goto MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) + 0x18); // indirect jump / switch
            L_21CF758:
            return;
            L_21CF770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CF774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CF778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CF77C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CF780:
            il2cpp_helper_0xAF5570(x19);
            L_21CF788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21CF78C:
            il2cpp_helper_0xAF5570(x21);
            goto L_21CF7B0;
            L_21CF7B0:
            if (x1 != 1) {
                x22 = x0;
                goto L_21CF7D8;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            if (x20 != 0) {
                x0 = t11;
                x21 = MEM64(t10);
                x22 = 0;
                goto L_21CF4F8;
            }
            x0 = t11;
            x21 = MEM64(t10);
            x22 = 0;
            goto L_21CF550;
            L_21CF7D8:
            if (x20 == 0) {
                x21 = 0;
                goto L_21CF838;
            }
            x21 = 0;
            L_21CF7E0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CF810;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CF7F8:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF820;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF7F8;
            }
            L_21CF810:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF82C;
            L_21CF820:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF82C:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CF838:
            if (x21 == 0) goto L_21CF8E0;
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21CF7E0;
            }
            x22 = x0;
            goto L_21CF838;
            L_21CF884:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21CF8B4;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21CF89C:
            if (MEM64(x10 - 0x8) == x1) goto L_21CF8C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21CF89C;
            }
            L_21CF8B4:
            il2cpp_helper_0xB00148(x20);
            goto L_21CF8D0;
            L_21CF8C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21CF8D0:
            t13 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21CF8DC:
            if (x19 != 0) goto L_21CF8E8;
            L_21CF8E0:
            _Unwind_Resume(x22);
            L_21CF8E8:
            il2cpp_helper_0xAF5570(x19);
            if (x20 != 0) {
                x22 = x0;
                goto L_21CF884;
            }
            x22 = x0;
            goto L_21CF8DC;
        }

        // RVA: 0x21CF900 Offset: 0x21CF900
        private static bool CanUnitBeHomeBase(Unit unit, Faction playerFaction)
        {
            if ((*(0x3B0C448) & 1) != 0) {
                x1 = playerFaction;
                x19 = playerFaction;
                x20 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21CF954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C448) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21CF954:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21CF964;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21CF964:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21CFAC8;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_21CFAE0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(unit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21CFAC8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_21CF9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0xA8);
            L_21CF9A0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21CFAC8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x178))(unit, MEM64(MEM64(unit) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) != 0) goto L_21CFA5C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21CF9E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21CF9E0:
            if (*(0x3B067FB) != 0) goto L_21CFA00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21CFA00:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21CFA14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21CFA14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21CFAE0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_21CFAE0;
            }
            if (MEM8(t5 + 0x58C) != 0) goto L_21CFA5C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21CFA4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21CFA4C:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsOwnedByPlayerOrAllied(unit);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21CFAC8;
            }
            L_21CFA5C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_21CFA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0xA8);
            L_21CFA70:
            t7 = UnityEngine.Object.op_Equality(x21, playerFaction);
            if ((t7 & 1) == 0) goto L_21CFA8C;
            x0 = t7;
            x8 = 1;
            goto L_21CFACC;
            L_21CFA8C:
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_21CFAE0;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(unit + 0xA8), playerFaction);
            if (t8 <= ?) goto L_21CFAC8;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_21CFAE0;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(MEM64(unit + 0xA8), playerFaction);
            x0 = t9;
            x8 = (t9 ^ 1);
            goto L_21CFACC;
            L_21CFAC8:
            x8 = 0;
            L_21CFACC:
            return (x8 & 1);
            L_21CFAE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
