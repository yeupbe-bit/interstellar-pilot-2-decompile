// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Intel
// TypeDefIndex: 1911
// ============================================================================
namespace Pixelfactor.IP.Engine.Intel
{
    public static class IntelHelper
    {
        // ---- Methods ----

        // RVA: 0x20BF54C Offset: 0x20BF54C
        public static int GetCostToDiscoverUnits(IEnumerable<Unit> units, Faction buyingFaction)
        {
            if ((*(0x3B0BA1E) & 1) != 0) {
                x0 = units;
                x19 = units;
                x21 = buyingFaction;
                goto L_20BF5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0BA1E) = 1;
            L_20BF5A8:
            if (units == 0) goto L_20BF5F4;
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                goto L_20BF5E4;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_20BF5CC:
            if (MEM64(x10 - 0x8) == x1) goto L_20BF5FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20BF5CC;
            }
            L_20BF5E4:
            il2cpp_helper_0xB00148(units);
            goto L_20BF608;
            L_20BF5F4:
            x20 = 0;
            goto L_20BF760;
            L_20BF5FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20BF608:
            t1 = INDIRECT_CALL(MEM64(x0))(units, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_20BF778;
            }
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            L_20BF638:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_20BF668;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20BF650:
            if (MEM64(x10 - 0x8) == x1) goto L_20BF678;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20BF650;
            }
            L_20BF668:
            il2cpp_helper_0xB00148(x19);
            goto L_20BF684;
            L_20BF678:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20BF684:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20BF6FC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20BF6C4;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20BF6AC:
            if (MEM64(x10 - 0x8) == x1) goto L_20BF6D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20BF6AC;
            }
            L_20BF6C4:
            il2cpp_helper_0xB00148(x19);
            goto L_20BF6E0;
            L_20BF6D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20BF6E0:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Engine.Intel.IntelHelper.GetCostToDiscoverUnit(t3, buyingFaction);
            x0 = t4;
            x20 = (t4 + x20);
            goto L_20BF638;
            L_20BF6FC:
            x21 = 0;
            L_20BF700:
            if (x19 == 0) goto L_20BF75C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20BF734;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20BF71C:
            if (MEM64(x10 - 0x8) == x1) goto L_20BF744;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20BF71C;
            }
            L_20BF734:
            il2cpp_helper_0xB00148(x19);
            goto L_20BF750;
            L_20BF744:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20BF750:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20BF75C:
            if (x21 != 0) goto L_20BF77C;
            L_20BF760:
            return x20;
            L_20BF778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BF77C:
            il2cpp_helper_0xAF5570(x21);
            x20 = 0;
            x22 = x0;
            goto L_20BF79C;
            L_20BF79C:
            if (x1 != 1) goto L_20BF7B8;
            t6 = __cxa_begin_catch(x22);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_20BF700;
            L_20BF7B8:
            if (x19 == 0) {
                x21 = 0;
                goto L_20BF818;
            }
            x21 = 0;
            L_20BF7C0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20BF7F0;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20BF7D8:
            if (MEM64(x10 - 0x8) == x1) goto L_20BF800;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20BF7D8;
            }
            L_20BF7F0:
            il2cpp_helper_0xB00148(x19);
            goto L_20BF80C;
            L_20BF800:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20BF80C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20BF818:
            if (x21 != 0) goto L_20BF824;
            _Unwind_Resume(x22);
            L_20BF824:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x22 = x0;
                goto L_20BF7C0;
            }
            x22 = x0;
            goto L_20BF818;
        }

        // RVA: 0x20BF83C Offset: 0x20BF83C
        public static int GetCostToDiscoverUnit(Unit unit, Faction buyingFaction)
        {
            if ((*(0x3B0BA1F) & 1) != 0) {
                x0 = unit;
                x1 = buyingFaction;
                x19 = unit;
                x20 = buyingFaction;
                goto L_20BF878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA1F) = 1;
            L_20BF878:
            if (unit == 0) goto L_20BF9AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_20BF898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            L_20BF898:
            t1 = UnityEngine.Object.op_Inequality(x21, buyingFaction);
            if ((t1 & 1) == 0) goto L_20BF934;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20BF8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20BF8C4:
            if (*(0x3B067FB) != 0) goto L_20BF8E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20BF8E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20BF8F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20BF8F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20BF9AC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20BF9AC;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 != 0x10) {
                x20 = MEM64(t2 + 0x160);
                goto L_20BF944;
            }
            if (MEM64(t2 + 0x160) == 0) {
                x0 = t3;
                goto L_20BF9AC;
            }
            x0 = MEM32(MEM64(t2 + 0x160) + 0x20);
            goto L_20BF938;
            L_20BF934:
            x0 = 0;
            L_20BF938:
            return x0;
            L_20BF944:
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_20BF9AC;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.IsMinorStation(MEM64(unit + 0xE0));
            if ((t4 & 1) == 0) goto L_20BF964;
            if (x20 == 0) {
                x0 = t4;
                goto L_20BF9AC;
            }
            x0 = MEM32(x20 + 0x18);
            goto L_20BF938;
            L_20BF964:
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t5 != 2) goto L_20BF984;
            if (x20 == 0) {
                x0 = t5;
                goto L_20BF9AC;
            }
            x0 = MEM32(x20 + 0x1C);
            goto L_20BF938;
            L_20BF984:
            t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (x20 == 0) {
                x0 = t6;
                goto L_20BF9AC;
            }
            if (t6 != 8) goto L_20BF9A4;
            x0 = MEM32(x20 + 0x24);
            goto L_20BF938;
            L_20BF9A4:
            x0 = MEM32(x20 + 0x28);
            goto L_20BF938;
            L_20BF9AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BF9B0 Offset: 0x20BF9B0
        public static void AddIntelPurchasedQuickMessage()
        {
            if ((*(0x3B0BA20) & 1) != 0) goto L_20BF9D4;
            IL2CPP_RUNTIME_CLASS_INIT("Intel added to database" /* string literal */);
            *(0x3B0BA20) = 1;
            L_20BF9D4:
            if (*(0x3B067FC) != 0) goto L_20BF9F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_20BF9F4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_20BFA34;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_20BFA34;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Intel added to database" /* string literal */, 0, 0); // tail call
            return;
            L_20BFA34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
