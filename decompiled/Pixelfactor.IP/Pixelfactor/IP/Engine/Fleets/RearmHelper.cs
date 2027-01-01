// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets
// TypeDefIndex: 1794
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets
{
    public static class RearmHelper
    {
        // ---- Fields ----
        public static PriorityQueue<RearmItem, float> RearmItemsQueue; // 0x0
        private static Dictionary<int, RearmHelper.RearmComplement> ammoComplements; // 0x8

        // ---- Methods ----

        // RVA: 0x2080174 Offset: 0x2080174
        public static void PopulateRearmItems(Unit unit, float requiredEquipmentVolume)
        {
            if ((*(0x3B0B781) & 1) != 0) {
                f8 = f0;
                x1 = requiredEquipmentVolume;
                x19 = unit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper));
                goto L_20802BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, RearmHelper.RearmComplement>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, RearmHelper.RearmComplement>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, RearmHelper.RearmComplement>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, RearmHelper.RearmComplement>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper));
            *(0x3B0B781) = 1;
            f8 = f0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper));
            L_20802BC:
            local_a8 = 0;
            local_b0 = 0;
            local_a0 = 0;
            local_88 = 0;
            local_90 = 0;
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            local_40 = f0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20802F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20802F0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_208087C;
            }
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.Clear(MEM64(MEM64(x0 + 0xB8)));
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
                goto L_208087C;
            }
            System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.Clear(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8));
            if (f8 <= 0) goto L_208080C;
            if (unit == 0) goto L_208087C;
            if (MEM64(unit + 0x88) == 0) goto L_208087C;
            if (MEM64(MEM64(unit + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x178);
                goto L_208087C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x178));
            local_a0 = local_10;
            local_b0 = local_20;
            f9 = 0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<int, RearmHelper.RearmComplement>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.GetEnumerator()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            L_20803B0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xa0));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2080684;
            }
            if (local_20 == 0) {
                x0 = t2;
                goto L_208086C;
            }
            if (MEM64(local_20 + 0x78) == 0) {
                x0 = t2;
                goto L_2080870;
            }
            if (MEM8(MEM64(local_20 + 0x78) + 0x9C) == 0) {
                x0 = t2;
                goto L_20803B0;
            }
            if (MEM8(MEM64(local_20) + 0x12C) < MEM8(MEM64(x24) + 0x12C)) {
                x0 = t2;
                goto L_20803B0;
            }
            if (MEM64((MEM64(MEM64(local_20) + 0xC8) + MEM8(MEM64(x24) + 0x12C)) - 0x8) != MEM64(x24)) {
                x0 = t2;
                goto L_20803B0;
            }
            if (MEM64(local_20 + 0x88) == 0) {
                x0 = t2;
                goto L_2080884;
            }
            if (MEM64(MEM64(local_20 + 0x88) + 0x108) == 0) {
                x0 = MEM64(MEM64(local_20 + 0x88) + 0x108);
                goto L_2080888;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(local_20 + 0x88) + 0x108));
            local_80 = local_10;
            local_90 = local_20;
            x0 = t3;
            L_2080430:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x80));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2080598;
            }
            if (x28 == 0) {
                x0 = t4;
                goto L_20805D8;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(x28 + 0x38);
                goto L_208045C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(x28 + 0x38);
            L_208045C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2080430;
            }
            if (MEM32(x28 + 0x58) < 1) {
                x0 = t5;
                goto L_2080430;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2080490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2080490:
            if (MEM64(x28 + 0x38) == 0) goto L_20805E0;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20805E8;
            }
            t6 = System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.TryGetValue(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(MEM64(x28 + 0x38) + 0x60), (sp + 0x70));
            if ((t6 & 1) == 0) goto L_2080514;
            local_78 = (MEM32(x28 + 0x58) + 0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20804E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20804E4:
            if (MEM64(x28 + 0x38) == 0) goto L_20805F0;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20805F8;
            }
            System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.set_Item(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(MEM64(x28 + 0x38) + 0x60), 0);
            goto L_2080578;
            L_2080514:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2080528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2080528:
            if (MEM64(x28 + 0x38) == 0) {
                x1 = MEM64(x28 + 0x38);
                goto L_2080600;
            }
            local_10 = MEM64(x28 + 0x38);
            local_18 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x10), MEM64(x28 + 0x38));
            local_18 = MEM32(x28 + 0x58);
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2080608;
            }
            System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.set_Item(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(MEM64(x28 + 0x38) + 0x60), MEM64(x28 + 0x38));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.GetEnumerator()));
            L_2080578:
            if (MEM64(x28 + 0x38) == 0) goto L_2080610;
            f9 = (f9 + (MEM32(MEM64(x28 + 0x38) + 0x64) * (float)(MEM32(x28 + 0x58))));
            goto L_2080430;
            L_2080598:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x80));
            if (0 != 0) {
                x21 = 0;
                goto L_208088C;
            }
            if (3 == 3) {
                x21 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
                x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
                goto L_20803B0;
            }
            if (3 == 0) {
                x21 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
                x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
                goto L_20803B0;
            }
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            goto L_2080838;
            L_20805D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2080880;
            L_20805E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208088C;
            L_20805E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208088C;
            L_20805F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208088C;
            L_20805F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208088C;
            L_2080600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208088C;
            L_2080608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208088C;
            L_2080610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208088C;
            L_2080684:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xa0));
            L_2080690:
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t7 == 0) {
                x0 = t7;
                goto L_208087C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = MEM32(t7 + 0x34);
                x0 = MEM64(x23);
                goto L_20806BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = MEM32(t7 + 0x34);
            x0 = MEM64(x23);
            L_20806BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_208087C;
            }
            t8 = System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.GetEnumerator(MEM64(MEM64(x0 + 0xB8) + 0x8));
            local_40 = MEM64(x28 + 0x38);
            local_48 = MEM32(x28 + 0x58);
            local_60 = local_30;
            f10 = (f10 + f8);
            x0 = t8;
            x20 = &slot(typeof(System.Math));
            x24 = 0x3b07000;
            x27 = 1;
            x28 = 0x7f800000;
            L_2080700:
            t9 = System.Collections.Generic.Dictionary.Enumerator<int, RearmHelper.RearmComplement>.MoveNext((sp + 0x40));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20807F8;
            }
            if (x21 == 0) {
                x0 = t9;
                goto L_2080874;
            }
            t10 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t10 == 0) {
                x0 = t10;
                goto L_2080878;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetVolumeOf(t10, x21);
            if ((f10 * ((MEM32(x21 + 0x64) * (float)(f12)) / f9)) <= t11) {
                f8 = t11;
                goto L_2080700;
            }
            if (MEM8(x24 + 0x29D) != 0) {
                f11 = (f10 * ((MEM32(x21 + 0x64) * (float)(f12)) / f9));
                f12 = MEM32(x21 + 0x64);
                f8 = t11;
                goto L_2080770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0x29D) = x27;
            f11 = (f10 * ((MEM32(x21 + 0x64) * (float)(f12)) / f9));
            f12 = MEM32(x21 + 0x64);
            f8 = t11;
            L_2080770:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2080780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2080780:
            if ((((int)(((f11 - f8) / f12))) == x28 ? x29 : x8) < 1) {
                f8 = (f11 - f8);
                goto L_2080700;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f8 = (f11 - f8);
                x0 = MEM64(x23);
                x26 = (((int)(((f11 - f8) / f12))) == x28 ? x29 : x8);
                goto L_20807B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f8 = (f11 - f8);
            x0 = MEM64(x23);
            x26 = (((int)(((f11 - f8) / f12))) == x28 ? x29 : x8);
            L_20807B8:
            local_10 = x21;
            local_18 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x10), x21);
            local_18 = x26;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2080880;
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.Enqueue(MEM64(MEM64(x0 + 0xB8)), x21, x26);
            goto L_2080700;
            L_20807F8:
            System.Collections.Generic.Dictionary.Enumerator<int, RearmHelper.RearmComplement>.Dispose((sp + 0x40));
            L_208080C:
            return;
            L_2080838:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xa0));
            goto L_208080C;
            L_208086C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2080870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2080874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2080878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208087C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2080880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2080884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2080888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208088C:
            il2cpp_helper_0xAF5570(x21);
            goto L_208094C;
            L_208094C:
            if (x1 != 1) {
                x20 = x0;
                goto L_2080994;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xa0));
            if (MEM64(t12) == 0) {
                x21 = MEM64(t12);
                x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.GetEnumerator()));
                goto L_2080690;
            }
            il2cpp_helper_0xAF5570(MEM64(t12));
            x20 = x0;
            L_2080994:
            x21 = 0;
            goto L_20809A0;
            L_20809A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xa0));
            if (x21 != 0) goto L_20809C0;
            _Unwind_Resume(x20);
            L_20809C0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2080A1C Offset: 0x2080A1C
        public static Nullable<int> GetCostToRearmUnit(Unit unit, Unit currentRearmLocation, RearmItem item)
        {
            if ((*(0x3B0B782) & 1) != 0) {
                x0 = unit;
                x1 = currentRearmLocation;
                x19 = currentRearmLocation;
                x2 = item;
                x20 = x3;
                x21 = item;
                x22 = unit;
                goto L_2080A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("Equipment dealer did not give a price for rearm. This is not expected" /* string literal */);
            *(0x3B0B782) = 1;
            x20 = x3;
            L_2080A74:
            local_4 = 0;
            if (currentRearmLocation == 0) goto L_2080B20;
            if (MEM64(currentRearmLocation + 0x88) == 0) goto L_2080B20;
            if (unit == 0) goto L_2080B20;
            if (MEM64(MEM64(currentRearmLocation + 0x88) + 0x198) == 0) {
                x0 = MEM64(MEM64(currentRearmLocation + 0x88) + 0x198);
                goto L_2080B20;
            }
            t1 = Pixelfactor.IP.Engine.CargoTrader.GetSellPrice(MEM64(MEM64(currentRearmLocation + 0x88) + 0x198), item, MEM64(unit + 0xA8), x20, (sp + 4));
            if ((t1 & 1) == 0) goto L_2080AD4;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), (0 * x20));
            x0 = 0;
            goto L_2080B0C;
            L_2080AD4:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Equipment dealer did not give a price for rearm. This is not expected" /* string literal */);
                goto L_2080AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Equipment dealer did not give a price for rearm. This is not expected" /* string literal */);
            L_2080AF4:
            UnityEngine.Debug.LogError(MEM64(x20), currentRearmLocation);
            local_8 = 0;
            x0 = 0;
            L_2080B0C:
            return x0;
            L_2080B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2080B24 Offset: 0x2080B24
        public static void PerformRearmAndApplyTransaction(Unit unit, Unit currentRearmLocation, RearmItem rearmItem, int cost, ICreditsSource creditsSource)
        {
            if ((*(0x3B0B783) & 1) != 0) {
                x0 = unit;
                x1 = currentRearmLocation;
                x19 = x5;
                x2 = rearmItem;
                x20 = rearmItem;
                x21 = currentRearmLocation;
                x22 = creditsSource;
                x23 = cost;
                x24 = unit;
                x3 = cost;
                x4 = creditsSource;
                goto L_2080B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B783) = 1;
            x19 = x5;
            L_2080B70:
            if (unit == 0) goto L_2080C24;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_2080C24;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_IsOverloaded(t1);
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_2080C24;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t2, rearmItem, cost, 1);
            if (currentRearmLocation == 0) {
                x0 = t3;
                goto L_2080C24;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), cost);
            if (MEM64(unit + 0xA8) == 0) goto L_2080C24;
            local_0 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.RegisterNormalTradeWithFaction(MEM64(unit + 0xA8), currentRearmLocation, MEM64(currentRearmLocation + 0xA8), 4, rearmItem, 0, 0, x19);
            return;
            L_2080C24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2080C28 Offset: 0x2080C28
        private static void .cctor()
        {
            if ((*(0x3B0B784) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.PriorityQueue<RearmItem, float>));
                goto L_2080C88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<RearmItem, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<RearmItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper));
            *(0x3B0B784) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.PriorityQueue<RearmItem, float>));
            L_2080C88:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2080D18;
            Pixelfactor.IP.PriorityQueue<RearmItem, float>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>));
            if (x0 == 0) goto L_2080D18;
            System.Collections.Generic.Dictionary<int, RearmHelper.RearmComplement>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Fleets.RearmHelper) + 0xB8) + 0x8), x0); // tail call
            return;
            L_2080D18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
