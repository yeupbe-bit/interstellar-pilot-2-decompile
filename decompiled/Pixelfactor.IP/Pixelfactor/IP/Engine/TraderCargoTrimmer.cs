// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1394
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class TraderCargoTrimmer
    {
        // ---- Methods ----

        // RVA: 0x1FDB458 Offset: 0x1FDB458
        public static bool Trim(CargoTrader trader)
        {
            if ((*(0x3B0B30A) & 1) != 0) {
                x0 = trader;
                x19 = trader;
                goto L_1FDB4E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, CargoTraderStockLevels>.get_Key()));
            *(0x3B0B30A) = 1;
            L_1FDB4E0:
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (trader == 0) goto L_1FDB7DC;
            if (MEM64(trader + 0x20) == 0) goto L_1FDB7DC;
            if (MEM64(MEM64(trader + 0x20) + 0x188) == 0) {
                x0 = MEM64(MEM64(trader + 0x20) + 0x188);
                goto L_1FDB7DC;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(MEM64(trader + 0x20) + 0x188));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FDB7DC;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_UsagePercent(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = t2;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FDB530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FDB530:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_1FDB550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_1FDB550:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDB564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDB564:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FDB7DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_1FDB7DC;
            if (f8 <= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0xD0)) goto L_1FDB774;
            if (MEM64(trader + 0x58) == 0) {
                x0 = MEM64(trader + 0x58);
                goto L_1FDB7DC;
            }
            t3 = System.Collections.Generic.Dictionary<int, CargoTraderStockLevels>.GetEnumerator(MEM64(trader + 0x58));
            local_30 = local_0;
            local_38 = local_8;
            local_50 = local_20;
            f10 = ?;
            f11 = ?;
            f12 = ?;
            f9 = ?;
            x0 = t3;
            x21 = &slot(typeof(System.Math));
            x23 = 0;
            x24 = 0x7ff0000000000000;
            x27 = -0x80000000;
            x28 = 1;
            L_1FDB5DC:
            t4 = System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                x25 = x23;
                goto L_1FDB77C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x25 = x23;
                goto L_1FDB60C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x25 = x23;
            L_1FDB60C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FDB620;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x28;
            L_1FDB620:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDB634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDB634:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FDB7C0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), x22);
            if (MEM64(trader + 0x20) == 0) {
                x0 = t5;
                goto L_1FDB7C4;
            }
            if (MEM64(MEM64(trader + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(trader + 0x20) + 0xC8);
                goto L_1FDB7C8;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(MEM64(MEM64(trader + 0x20) + 0xC8), t5);
            if (MEM8(x26 + 0x7FB) != 0) {
                x22 = t5;
                x23 = t6;
                goto L_1FDB684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x28;
            x22 = t5;
            x23 = t6;
            L_1FDB684:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FDB698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FDB698:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FDB7CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_1FDB7D0;
            if (local_bc10 != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0xD4);
                goto L_1FDB6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            local_bc10 = x28;
            f8 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0xD4);
            L_1FDB6C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FDB6D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FDB6D4:
            t7 = modf(sp);
            if ((f8 * (float)(x23)) >= 0) {
                f8 = ((int)((f8 * (float)(x23))));
                x0 = t7;
                goto L_1FDB70C;
            }
            if (f0 != f9) {
                f8 = ((int)((f8 * (float)(x23))));
                x0 = t7;
                goto L_1FDB72C;
            }
            f0 = local_0;
            f1 = (local_0 + f10);
            x0 = t7;
            x8 = ((int)(local_0));
            goto L_1FDB720;
            L_1FDB70C:
            if (f0 != f11) goto L_1FDB738;
            f0 = local_0;
            f1 = (local_0 + f12);
            x8 = ((int)(local_0));
            L_1FDB720:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1FDB740;
            L_1FDB72C:
            f0 = ((int)((f8 + f9)));
            goto L_1FDB740;
            L_1FDB738:
            f0 = ((int)((f8 + f11)));
            L_1FDB740:
            if (MEM64(trader + 0x20) == 0) {
                x2 = (f0 == x24 ? x27 : ((int)(f0)));
                goto L_1FDB7D4;
            }
            if (MEM64(MEM64(trader + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(trader + 0x20) + 0xC8);
                x2 = (f0 == x24 ? x27 : ((int)(f0)));
                goto L_1FDB7D8;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.SetCount(MEM64(MEM64(trader + 0x20) + 0xC8), x22, (f0 == x24 ? x27 : ((int)(f0))));
            x23 = 1;
            goto L_1FDB5DC;
            L_1FDB774:
            x25 = 0;
            goto L_1FDB790;
            L_1FDB77C:
            System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.Dispose((sp + 0x30));
            L_1FDB790:
            return (x25 & 1);
            L_1FDB7C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB7C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB7C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB7CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB7D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB7D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB7D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FDB7DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FDB818;
            L_1FDB818:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FDB854;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.Dispose((sp + 0x30));
            if (MEM64(t8) == 0) goto L_1FDB790;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1FDB854:
            x20 = 0;
            goto L_1FDB860;
            L_1FDB860:
            System.Collections.Generic.Dictionary.Enumerator<int, CargoTraderStockLevels>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_1FDB880;
            _Unwind_Resume(x19);
            L_1FDB880:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
