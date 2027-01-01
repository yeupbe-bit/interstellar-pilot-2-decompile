// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing.Spawning
// TypeDefIndex: 957
// ============================================================================
namespace Pixelfactor.IP.Testing.Spawning
{
    public static class SpawnUtils
    {
        // ---- Methods ----

        // RVA: 0x1EC47C8 Offset: 0x1EC47C8
        public static int SpawnEveryShip()
        {
            if ((*(0x3B0A849) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC48A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<UnitClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnEveryShip>b__0_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnEveryShip>b__0_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            *(0x3B0A849) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC48A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC48B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC48B8:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC4B54;
            if (*(0x3B0666F) != 0) {
                x20 = 0x3b06000;
                goto L_1EC48E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x0 = MEM64(x19);
            x20 = 0x3b06000;
            L_1EC48E8:
            if (MEM32(x0 + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f9 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                goto L_1EC490C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f9 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            L_1EC490C:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_1EC492C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_1EC492C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC4940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC4940:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC4E20;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.GetSpawnSectorPositionFromLocalUnit(t1, x1);
            local_10 = f0;
            local_0 = f1;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = f2;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EC4984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = f2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EC4984:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1EC49A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1EC49A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EC49B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EC49B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC4E20;
            if (MEM32(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
                x20 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
                goto L_1EC49E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
            x20 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
            L_1EC49E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EC4A4C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<UnitClass, bool>));
                goto L_1EC4A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            x22 = &slot(typeof(System.Func<UnitClass, bool>));
            L_1EC4A08:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EC4E20;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnEveryShip>b__0_0()));
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x20) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1EC4A4C:
            t2 = System.Linq.Enumerable.Where<object>(x21, x22);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = t2;
                x8 = MEM64(x20);
                goto L_1EC4A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = t2;
            x8 = MEM64(x20);
            L_1EC4A80:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1EC4AEC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<UnitClass, int>));
                goto L_1EC4AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<UnitClass, int>));
            x8 = MEM64(x20);
            L_1EC4AA8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EC4E20;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnEveryShip>b__0_1()));
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x20) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_1EC4AEC:
            t3 = System.Linq.Enumerable.OrderBy<object, int>(x21, x22);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EC4E20;
            }
            if (MEM16(MEM64(t3) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                x21 = t3;
                goto L_1EC4B44;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(t3) + 0xB0) + 8);
            x21 = t3;
            x8 = MEM64(t3);
            x9 = MEM16(MEM64(t3) + 0x12A);
            L_1EC4B2C:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC4B5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC4B2C;
            }
            L_1EC4B44:
            il2cpp_helper_0xB00148(x21);
            goto L_1EC4B68;
            L_1EC4B54:
            x22 = 0;
            goto L_1EC4DE4;
            L_1EC4B5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC4B68:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x21 = t4;
                goto L_1EC4E24;
            }
            local_10 = f1;
            f11 = ?;
            x0 = t4;
            x20 = 0x3b06000;
            x21 = t4;
            x22 = 0;
            x27 = 1;
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1EC4BA8:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1EC4BD8;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1EC4BC0:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC4BE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC4BC0;
            }
            L_1EC4BD8:
            il2cpp_helper_0xB00148(x21);
            goto L_1EC4BF4;
            L_1EC4BE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC4BF4:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1EC4D78;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1EC4C34;
            }
            x0 = t5;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1EC4C1C:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC4C44;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC4C1C;
            }
            L_1EC4C34:
            il2cpp_helper_0xB00148(x21);
            goto L_1EC4C50;
            L_1EC4C44:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC4C50:
            t6 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1EC4E10;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x23 = t6;
                x24 = MEM64(t6 + 0xC8);
                goto L_1EC4C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x23 = t6;
            x24 = MEM64(t6 + 0xC8);
            L_1EC4C78:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1EC4C8C;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x26 + 0x7FB) = x27;
            L_1EC4C8C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC4CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC4CA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC4E14;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x26 + 0x7FB) != 0) {
                x25 = t7;
                goto L_1EC4CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x26 + 0x7FB) = x27;
            x25 = t7;
            L_1EC4CCC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EC4CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EC4CE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC4E18;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t9 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.TrySpawnUnit(x24, x25, t8, 1, 0, 0, x6);
            if (MEM8(x20 + 0x70D) != 0) {
                x0 = t9;
                goto L_1EC4D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x20 + 0x70D) = x27;
            L_1EC4D38:
            if (MEM64(x23 + 0xC8) == 0) goto L_1EC4E1C;
            f10 = (f10 + (MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x44) * (MEM32(MEM64(x23 + 0xC8) + 0x60) + f11)));
            f9 = (f9 + (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x3C) * (MEM32(MEM64(x23 + 0xC8) + 0x60) + f11)));
            x22 = (x22 + 1);
            goto L_1EC4BA8;
            L_1EC4D78:
            x20 = 0;
            L_1EC4D7C:
            if (x21 == 0) goto L_1EC4DE0;
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1EC4DB8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1EC4DA0:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC4DC8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC4DA0;
            }
            L_1EC4DB8:
            il2cpp_helper_0xB00148(x21);
            goto L_1EC4DD4;
            L_1EC4DC8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC4DD4:
            t10 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EC4DE0:
            if (x20 != 0) goto L_1EC4E28;
            L_1EC4DE4:
            return x22;
            L_1EC4E10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC4E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC4E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC4E1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC4E20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC4E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC4E28:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            x22 = 0;
            goto L_1EC4E70;
            L_1EC4E70:
            if (x1 != 1) goto L_1EC4E8C;
            t11 = __cxa_begin_catch(x19);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x20 = MEM64(t11);
            goto L_1EC4D7C;
            L_1EC4E8C:
            if (x21 == 0) {
                x20 = 0;
                goto L_1EC4EF4;
            }
            x20 = 0;
            L_1EC4E94:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1EC4ECC;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1EC4EB4:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC4EDC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC4EB4;
            }
            L_1EC4ECC:
            il2cpp_helper_0xB00148(x21);
            goto L_1EC4EE8;
            L_1EC4EDC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC4EE8:
            t13 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EC4EF4:
            if (x20 != 0) goto L_1EC4F00;
            _Unwind_Resume(x19);
            L_1EC4F00:
            il2cpp_helper_0xAF5570(x20);
            if (x21 != 0) {
                x19 = x0;
                goto L_1EC4E94;
            }
            x19 = x0;
            goto L_1EC4EF4;
        }

        // RVA: 0x1EC51E8 Offset: 0x1EC51E8
        public static Unit SpawnUnitNearLocalUnit(Unit unitPrefab, Faction owner, float distance = 300)
        {
            if ((*(0x3B0A84A) & 1) != 0) {
                f8 = f0;
                x1 = owner;
                x19 = owner;
                x2 = distance;
                x20 = unitPrefab;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC5238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A84A) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC5238:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC5248;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC5248:
            if (*(0x3B067FB) != 0) goto L_1EC5268;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC5268:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EC5284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EC5284:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC52A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EC52A0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EC5328;
            if (x21 == 0) {
                x0 = t1;
                goto L_1EC5340;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t2;
                goto L_1EC52DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t2;
            L_1EC52DC:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1EC5328;
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.GetSpawnSectorPositionFromLocalUnit(x22, x1);
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitWithDefaultComponentsAtSafePosition(unitPrefab, MEM64(x21 + 0x2C8), owner, 1, 0, 0, x6); // tail call
            L_1EC5328:
            return 0;
            L_1EC5340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC5614 Offset: 0x1EC5614
        public static int SpawnEveryStation()
        {
            if ((*(0x3B0A84B) & 1) != 0) {
                x19 = 0x3b0a000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC5724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<UnitClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnEveryStation>b__2_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnEveryStation>b__2_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            *(0x3B0A84B) = 1;
            x19 = 0x3b0a000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC5724:
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC573C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC573C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC5930;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EC5760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EC5760:
            if (*(0x3B07B16) != 0) {
                x27 = 0x3b07000;
                goto L_1EC5780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x27 = 0x3b07000;
            L_1EC5780:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC5794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC5794:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC5DDC;
            if (MEM32(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
                x24 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
                goto L_1EC57C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
            x24 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            L_1EC57C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1EC5828;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<UnitClass, bool>));
                goto L_1EC57E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x20 = &slot(typeof(System.Func<UnitClass, bool>));
            L_1EC57E4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EC5DDC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnEveryStation>b__2_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_1EC5828:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = t1;
                x8 = MEM64(x24);
                goto L_1EC585C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = t1;
            x8 = MEM64(x24);
            L_1EC585C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                goto L_1EC58C8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<UnitClass, int>));
                goto L_1EC5884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<UnitClass, int>));
            x8 = MEM64(x24);
            L_1EC5884:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EC5DDC;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnEveryStation>b__2_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_1EC58C8:
            t2 = System.Linq.Enumerable.OrderBy<object, int>(x19, x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EC5DDC;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                x19 = t2;
                goto L_1EC5920;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x19 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_1EC5908:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC5938;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC5908;
            }
            L_1EC5920:
            il2cpp_helper_0xB00148(x19);
            goto L_1EC5944;
            L_1EC5930:
            x0 = 0;
            goto L_1EC5D90;
            L_1EC5938:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC5944:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                goto L_1EC5DE8;
            }
            local_1c = 0;
            f8 = ?;
            x0 = t3;
            x19 = t3;
            x20 = 0x3b06000;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1EC5978:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1EC59A8;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EC5990:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC59B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC5990;
            }
            L_1EC59A8:
            il2cpp_helper_0xB00148(x19);
            goto L_1EC59C4;
            L_1EC59B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC59C4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EC5D20;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<UnitClass>);
                goto L_1EC5A0C;
            }
            x0 = t4;
            x1 = typeof(System.Collections.Generic.IEnumerator<UnitClass>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EC59F4:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC5A1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC59F4;
            }
            L_1EC5A0C:
            il2cpp_helper_0xB00148(x19);
            goto L_1EC5A28;
            L_1EC5A1C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC5A28:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = t5;
                goto L_1EC5A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = t5;
            L_1EC5A48:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1EC5A5C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x20 + 0x7FB) = x29;
            L_1EC5A5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC5A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC5A70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC5DBC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnitSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinGateDistance(t6, 0);
            if (MEM8(x20 + 0x7FB) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                goto L_1EC5AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x20 + 0x7FB) = x29;
            f10 = f1;
            f11 = f2;
            f9 = f0;
            L_1EC5AB0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC5AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC5AC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC5DC0;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x24 = t7;
                goto L_1EC5AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x24 = t7;
            L_1EC5AEC:
            if (MEM8(x27 + 0xB16) != 0) goto L_1EC5B00;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x27 + 0xB16) = x29;
            L_1EC5B00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC5B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC5B14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC5DC4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1EC5DC8;
            if (MEM8(x27 + 0xB16) != 0) {
                f12 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F0);
                goto L_1EC5B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x27 + 0xB16) = x29;
            f12 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F0);
            x0 = MEM64(x22);
            L_1EC5B44:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EC5B54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_1EC5B54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC5DCC;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x25 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_1EC5B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x25 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_1EC5B74:
            t8 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(x24, x25, 4, 0, x4);
            local_0 = t8;
            local_8 = x1;
            if ((t8 & 0xff) == 0) {
                x0 = t8;
                goto L_1EC5978;
            }
            if (x23 == 0) {
                x0 = t8;
                goto L_1EC5DD0;
            }
            if (MEM32(x23 + 0x38) != 0x400) goto L_1EC5C38;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC5BC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC5BC4:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1EC5BD8;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x20 + 0x7FB) = x29;
            L_1EC5BD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC5BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC5BEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC5DD4;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnitSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t9 == 0) {
                x0 = t9;
                goto L_1EC5DD8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = MEM64(t9 + 0x110);
                goto L_1EC5C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = MEM64(t9 + 0x110);
            L_1EC5C24:
            t10 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t10 & 1) != 0) {
                x0 = t10;
                goto L_1EC5978;
            }
            L_1EC5C38:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = MEM64(x23 + 0xC8);
                goto L_1EC5C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = MEM64(x23 + 0xC8);
            L_1EC5C4C:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1EC5C60;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x20 + 0x7FB) = x29;
            L_1EC5C60:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC5C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC5C74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC5DE0;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            System.Nullable<Vector3>.get_Value(sp);
            if (MEM8(x20 + 0x7FB) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                x24 = t11;
                goto L_1EC5CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x20 + 0x7FB) = x29;
            f10 = f1;
            f11 = f2;
            f9 = f0;
            x24 = t11;
            L_1EC5CC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC5CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC5CD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC5DE4;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t13 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitWithDefaultComponentsAtSafePosition(x23, x24, t12, 1, 0, 1, x6);
            local_1c = 1;
            x0 = t13;
            goto L_1EC5978;
            L_1EC5D20:
            x22 = 0;
            L_1EC5D24:
            if (x19 == 0) goto L_1EC5D88;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1EC5D60;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EC5D48:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC5D70;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC5D48;
            }
            L_1EC5D60:
            il2cpp_helper_0xB00148(x19);
            goto L_1EC5D7C;
            L_1EC5D70:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC5D7C:
            t14 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EC5D88:
            if (x22 != 0) goto L_1EC5DEC;
            x0 = 1;
            L_1EC5D90:
            return x0;
            L_1EC5DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5DEC:
            il2cpp_helper_0xAF5570(x22);
            local_1c = 0;
            x21 = x0;
            goto L_1EC5E88;
            L_1EC5E88:
            if (x1 != 1) goto L_1EC5EA4;
            t15 = __cxa_begin_catch(x21);
            t16 = __cxa_end_catch(t15);
            x0 = t16;
            x22 = MEM64(t15);
            goto L_1EC5D24;
            L_1EC5EA4:
            if (x19 == 0) {
                x22 = 0;
                goto L_1EC5F0C;
            }
            x22 = 0;
            L_1EC5EAC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1EC5EE4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EC5ECC:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC5EF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC5ECC;
            }
            L_1EC5EE4:
            il2cpp_helper_0xB00148(x19);
            goto L_1EC5F00;
            L_1EC5EF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC5F00:
            t17 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EC5F0C:
            if (x22 != 0) goto L_1EC5F18;
            _Unwind_Resume(x21);
            L_1EC5F18:
            il2cpp_helper_0xAF5570(x22);
            if (x19 != 0) {
                x21 = x0;
                goto L_1EC5EAC;
            }
            x21 = x0;
            goto L_1EC5F0C;
        }

        // RVA: 0x1EC4F18 Offset: 0x1EC4F18
        public static Vector3 GetSpawnSectorPositionFromLocalUnit(Unit localUnit, float distance = 300)
        {
            if ((*(0x3B0A84C) & 1) != 0) {
                f8 = f0;
                x1 = distance;
                x19 = localUnit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EC4F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A84C) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EC4F60:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC4F70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC4F70:
            t1 = UnityEngine.Object.op_Equality(localUnit, 0);
            if ((t1 & 1) != 0) goto L_1EC5054;
            if (localUnit == 0) {
                x0 = t1;
                goto L_1EC5050;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(localUnit) + 0x1B8))(localUnit, MEM64(MEM64(localUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t3 = UnityEngine.Component.get_transform(localUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EC5050;
            }
            UnityEngine.Transform.get_rotation(t3);
            if (*(0x3B0666E) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f15 = f3;
                f9 = f0;
                goto L_1EC4FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f1;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f15 = f3;
            f9 = f0;
            L_1EC4FEC:
            t4 = UnityEngine.Quaternion.op_Multiply(0, x1);
            return t4;
            L_1EC5050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC5054:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Local unit missing" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.GetSpawnSectorPositionFromLocalUnit()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EC5F30 Offset: 0x1EC5F30
        public static Faction GetOrCreateHostileWithAllBanditFaction()
        {
            if ((*(0x3B0A84D) & 1) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC5FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<FactionSpawnerSpawnType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionSpawnerSpawnType, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<GetOrCreateHostileWithAllBanditFaction>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<GetOrCreateHostileWithAllBanditFaction>b__4_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            *(0x3B0A84D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC5FD4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EC5FE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EC5FE4:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_1EC6004;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_1EC6004:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC6018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC6018:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC6264;
            if (MEM32(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                x23 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
                goto L_1EC6044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
            x23 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            L_1EC6044:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_1EC60AC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Faction, bool>));
                goto L_1EC6068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<Faction, bool>));
            L_1EC6068:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EC6264;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<GetOrCreateHostileWithAllBanditFaction>b__4_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x28), x0);
            x20 = x0;
            L_1EC60AC:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1EC60F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1EC60F4:
            t3 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t3 & 1) == 0) goto L_1EC624C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EC6118;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EC6118:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1EC6134;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1EC6134:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC6148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC6148:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC6264;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_1EC6264;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) == 0) goto L_1EC6264;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x28);
                goto L_1EC617C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x28);
            L_1EC617C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_1EC61E4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<FactionSpawnerSpawnType, bool>));
                goto L_1EC61A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<FactionSpawnerSpawnType, bool>));
            L_1EC61A0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EC6264;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<GetOrCreateHostileWithAllBanditFaction>b__4_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x30), x0);
            x21 = x0;
            L_1EC61E4:
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(x20, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t4;
                goto L_1EC6214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t4;
            L_1EC6214:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1EC624C;
            t6 = Pixelfactor.IP.Scenarios.FactionSpawner.CreateFactionAndAIAndAssignName(x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_1EC6264;
            }
            if (MEM64(t6 + 0x110) == 0) {
                x0 = t6;
                goto L_1EC6264;
            }
            MEM8(MEM64(t6 + 0x110) + 0x4C) = 1;
            x19 = t6;
            L_1EC624C:
            return x19;
            L_1EC6264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC6268 Offset: 0x1EC6268
        public static int SpawnBanditHordesAtRandomSectorPositions(Sector sector, int bigFleetCount = 2, int smallFleetCount = 5)
        {
            if ((*(0x3B0A84E) & 1) != 0) {
                x1 = bigFleetCount;
                x19 = smallFleetCount;
                x2 = smallFleetCount;
                x20 = sector;
                x21 = bigFleetCount;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC62E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<FactionSpawnerSpawnType>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionSpawnerSpawnType, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnBanditHordesAtRandomSectorPositions>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            *(0x3B0A84E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC62E8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EC62F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EC62F8:
            if (*(0x3B067FB) != 0) goto L_1EC6318;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC6318:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC632C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC632C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC64D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_1EC64D4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) == 0) goto L_1EC64D4;
            if (MEM32(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
                x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x28);
                x25 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
                goto L_1EC6368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
            x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x28);
            x25 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            L_1EC6368:
            if (MEM64(MEM64(x0 + 0xB8) + 0x38) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x38);
                goto L_1EC63D0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<FactionSpawnerSpawnType, bool>));
                goto L_1EC638C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<FactionSpawnerSpawnType, bool>));
            L_1EC638C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1EC64D4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnBanditHordesAtRandomSectorPositions>b__5_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x38), x0);
            x23 = x0;
            L_1EC63D0:
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(x22, x23);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                goto L_1EC6408;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            L_1EC6408:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1EC64B8;
            t3 = Pixelfactor.IP.Scenarios.FactionSpawner.CreateFactionAndAIAndAssignName(x22);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EC64D4;
            }
            if (MEM64(t3 + 0x110) == 0) {
                x0 = t3;
                goto L_1EC64D4;
            }
            MEM8(MEM64(t3 + 0x110) + 0x4C) = 1;
            if (bigFleetCount < 1) {
                x22 = t3;
                x23 = 0;
                goto L_1EC647C;
            }
            x22 = t3;
            x23 = 0;
            L_1EC644C:
            t4 = UnityEngine.Random.Range(5, 8);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnFleetWithLargerUnitsAtRandomSectorPosition(sector, x22, t4);
            if (bigFleetCount != 1) {
                x21 = (bigFleetCount - 1);
                x23 = (t4 + x23);
                goto L_1EC644C;
            }
            x23 = (t4 + x23);
            L_1EC647C:
            if (smallFleetCount < 1) goto L_1EC64BC;
            L_1EC6484:
            t5 = UnityEngine.Random.Range(5, 8);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnFleetWithSmallUnitsAtRandomSectorPosition(sector, x22, t5);
            if (smallFleetCount != 1) {
                x19 = (smallFleetCount - 1);
                x23 = (t5 + x23);
                goto L_1EC6484;
            }
            x23 = (t5 + x23);
            goto L_1EC64BC;
            L_1EC64B8:
            x23 = 0;
            L_1EC64BC:
            return x23;
            L_1EC64D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC6558 Offset: 0x1EC6558
        public static int SpawnBanditHordesAtCurrentSectorPosition(int bigFleetCount = 2, int smallFleetCount = 5)
        {
            if ((*(0x3B0A84F) & 1) != 0) {
                x1 = smallFleetCount;
                x19 = smallFleetCount;
                x20 = bigFleetCount;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC6594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A84F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC6594:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EC65A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EC65A4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1EC65C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1EC65C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC65D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC65D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC6660;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnitSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = t1;
                goto L_1EC660C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x21 = t1;
            L_1EC660C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC6620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC6620:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC6660;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalRootUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1EC6660;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, MEM64(MEM64(t2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnBanditHordesAtSectorPosition(x21, bigFleetCount, smallFleetCount, x3); // tail call
            L_1EC6660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC6664 Offset: 0x1EC6664
        public static int SpawnBanditHordesAtSectorPosition(Sector sector, Vector3 sectorPosition, int bigFleetCount = 2, int smallFleetCount = 5)
        {
            if ((*(0x3B0A850) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sectorPosition;
                x19 = bigFleetCount;
                x2 = bigFleetCount;
                x20 = sector;
                x21 = sectorPosition;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = smallFleetCount;
                goto L_1EC6700;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<FactionSpawnerSpawnType>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionSpawnerSpawnType, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnBanditHordesAtSectorPosition>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            *(0x3B0A850) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC6700:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1EC6710;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1EC6710:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1EC6730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1EC6730:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EC6744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EC6744:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC6A8C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1EC676C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
            x25 = &slot(typeof(UnityEngine.Object));
            L_1EC676C:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) != 0) goto L_1EC6A60;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1EC6790;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1EC6790:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1EC67AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1EC67AC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EC67C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EC67C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC6A8C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_1EC6A8C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18);
                goto L_1EC67E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18);
            L_1EC67E8:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) != 0) goto L_1EC6A60;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1EC680C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1EC680C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1EC6828;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1EC6828:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EC683C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EC683C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC6A8C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_1EC6A8C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) == 0) goto L_1EC6A8C;
            if (MEM32(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
                x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x28);
                x26 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
                goto L_1EC6878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x0 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
            x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x18) + 0x28);
            x26 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            L_1EC6878:
            if (MEM64(MEM64(x0 + 0xB8) + 0x40) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x40);
                goto L_1EC68E0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<FactionSpawnerSpawnType, bool>));
                goto L_1EC689C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x23 = &slot(typeof(System.Func<FactionSpawnerSpawnType, bool>));
            L_1EC689C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1EC6A8C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnBanditHordesAtSectorPosition>b__7_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x40), x0);
            x23 = x0;
            L_1EC68E0:
            t3 = System.Linq.Enumerable.FirstOrDefault<object>(x22, x23);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t3;
                goto L_1EC6910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t3;
            L_1EC6910:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1EC6A60;
            t5 = Pixelfactor.IP.Scenarios.FactionSpawner.CreateFactionAndAIAndAssignName(x22);
            if (t5 == 0) {
                x0 = t5;
                goto L_1EC6A8C;
            }
            if (MEM64(t5 + 0x110) == 0) {
                x0 = t5;
                goto L_1EC6A8C;
            }
            MEM8(MEM64(t5 + 0x110) + 0x4C) = 1;
            if (sectorPosition < 1) {
                x22 = t5;
                x23 = 0;
                goto L_1EC69D4;
            }
            x22 = t5;
            x23 = 0;
            x25 = 0x42c80000;
            x26 = 0x43960000;
            L_1EC695C:
            t6 = UnityEngine.Random.Range(5, 8);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t7 = UnityEngine.Random.Range(0, x1);
            t8 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnLargerCombatUnits(x22, sector, t6, x3);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPlayerFleetWithUnits(x22, t8);
            if (sectorPosition != 1) {
                x21 = (sectorPosition - 1);
                x23 = (t6 + x23);
                goto L_1EC695C;
            }
            x23 = (t6 + x23);
            L_1EC69D4:
            if (bigFleetCount < 1) goto L_1EC6A64;
            x24 = 0x42c80000;
            x25 = 0x43960000;
            L_1EC69E4:
            t9 = UnityEngine.Random.Range(5, 8);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t10 = UnityEngine.Random.Range(0, x1);
            t11 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnSmallCombatUnits(x22, sector, t9, x3);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPlayerFleetWithUnits(x22, t11);
            if (bigFleetCount != 1) {
                x19 = (bigFleetCount - 1);
                x23 = (t9 + x23);
                goto L_1EC69E4;
            }
            x23 = (t9 + x23);
            goto L_1EC6A64;
            L_1EC6A60:
            x23 = 0;
            L_1EC6A64:
            return x23;
            L_1EC6A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC6518 Offset: 0x1EC6518
        public static void SpawnFleetWithSmallUnitsAtRandomSectorPosition(Sector sector, Faction faction, int count)
        {
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinGateDistance(sector);
            t1 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnSmallCombatUnits(faction, sector, count, x3);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPlayerFleetWithUnits(faction, t1); // tail call
            return;
        }

        // RVA: 0x1EC64D8 Offset: 0x1EC64D8
        public static void SpawnFleetWithLargerUnitsAtRandomSectorPosition(Sector sector, Faction faction, int count)
        {
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinGateDistance(sector);
            t1 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnLargerCombatUnits(faction, sector, count, x3);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPlayerFleetWithUnits(faction, t1); // tail call
            return;
        }

        // RVA: 0x1EC6AAC Offset: 0x1EC6AAC
        public static void SpawnFleetWithSmallUnits(Faction faction, Sector sector, Vector3 sectorPosition, int count)
        {
            t1 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnSmallCombatUnits(faction, sector, sectorPosition, count);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPlayerFleetWithUnits(faction, t1); // tail call
            return;
        }

        // RVA: 0x1EC6A90 Offset: 0x1EC6A90
        public static void SpawnFleetWithLargerUnits(Faction faction, Sector sector, Vector3 sectorPosition, int count)
        {
            t1 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnLargerCombatUnits(faction, sector, sectorPosition, count);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPlayerFleetWithUnits(faction, t1); // tail call
            return;
        }

        // RVA: 0x1EC7568 Offset: 0x1EC7568
        public static void SpawnFleetWithLargerMiningUnits(Faction faction, Sector sector, Vector3 sectorPosition, int count)
        {
            t1 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnLargeMiningUnits(faction, sector, sectorPosition, count);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPlayerFleetWithUnits(faction, t1); // tail call
            return;
        }

        // RVA: 0x1EC6D34 Offset: 0x1EC6D34
        public static void SpawnPlayerFleetWithUnits(Faction faction, IList<Unit> units)
        {
            if ((*(0x3B0A851) & 1) != 0) {
                x0 = faction;
                x1 = units;
                x19 = units;
                x20 = faction;
                goto L_1EC6DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IList<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A851) = 1;
            L_1EC6DBC:
            if (units == 0) goto L_1EC712C;
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IList<Unit>);
                x22 = &slot(typeof(System.Collections.Generic.IList<Unit>));
                goto L_1EC6DF8;
            }
            x1 = typeof(System.Collections.Generic.IList<Unit>);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x22 = &slot(typeof(System.Collections.Generic.IList<Unit>));
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_1EC6DE0:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC6E08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC6DE0;
            }
            L_1EC6DF8:
            il2cpp_helper_0xB00148(units);
            goto L_1EC6E14;
            L_1EC6E08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC6E14:
            t1 = INDIRECT_CALL(MEM64(x0))(units, 0, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EC712C;
            }
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x21 = MEM64(t1 + 0x20);
                goto L_1EC6E5C;
            }
            x0 = t1;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x21 = MEM64(t1 + 0x20);
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_1EC6E44:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC6E6C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC6E44;
            }
            L_1EC6E5C:
            il2cpp_helper_0xB00148(units);
            goto L_1EC6E78;
            L_1EC6E6C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC6E78:
            t2 = INDIRECT_CALL(MEM64(x0))(units, 0, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EC712C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, MEM64(MEM64(t2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC6EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC6EBC:
            if (*(0x3B067FB) != 0) goto L_1EC6EDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC6EDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EC6EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EC6EF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC712C;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                x24 = &slot(typeof(System.Collections.Generic.IEnumerable<Unit>));
                goto L_1EC6F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerable<Unit>));
            L_1EC6F20:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.CreateAndInitPlayerFleet(faction, x21, x22, 0);
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x20 = t4;
                goto L_1EC6F74;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x20 = t4;
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_1EC6F5C:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC6F84;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC6F5C;
            }
            L_1EC6F74:
            il2cpp_helper_0xB00148(units);
            goto L_1EC6F90;
            L_1EC6F84:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC6F90:
            t5 = INDIRECT_CALL(MEM64(x0))(units, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x19 = t5;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1EC7130;
            }
            x0 = t5;
            x19 = t5;
            x22 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            L_1EC6FBC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1EC6FEC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EC6FD4:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC6FFC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC6FD4;
            }
            L_1EC6FEC:
            il2cpp_helper_0xB00148(x19);
            goto L_1EC7008;
            L_1EC6FFC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC7008:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1EC70A8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1EC7048;
            }
            x0 = t6;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EC7030:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC7058;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC7030;
            }
            L_1EC7048:
            il2cpp_helper_0xB00148(x19);
            goto L_1EC7064;
            L_1EC7058:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC7064:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t7;
                goto L_1EC7084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t7;
            L_1EC7084:
            t8 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpc(x21, 1);
            if (t8 == 0) {
                x0 = t8;
                goto L_1EC7128;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t8, x20);
            goto L_1EC6FBC;
            L_1EC70A8:
            x20 = 0;
            L_1EC70AC:
            if (x19 == 0) goto L_1EC7108;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1EC70E0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EC70C8:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC70F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC70C8;
            }
            L_1EC70E0:
            il2cpp_helper_0xB00148(x19);
            goto L_1EC70FC;
            L_1EC70F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC70FC:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EC7108:
            if (x20 != 0) goto L_1EC7134;
            return;
            L_1EC7128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC712C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC7130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC7134:
            il2cpp_helper_0xAF5570(x20);
            goto L_1EC7150;
            L_1EC7150:
            if (x1 != 1) {
                x21 = x0;
                goto L_1EC7170;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x20 = MEM64(t10);
            goto L_1EC70AC;
            L_1EC7170:
            if (x19 == 0) {
                x20 = 0;
                goto L_1EC71D0;
            }
            x20 = 0;
            L_1EC7178:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1EC71A8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1EC7190:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC71B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC7190;
            }
            L_1EC71A8:
            il2cpp_helper_0xB00148(x19);
            goto L_1EC71C4;
            L_1EC71B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC71C4:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EC71D0:
            if (x20 != 0) goto L_1EC71DC;
            _Unwind_Resume(x21);
            L_1EC71DC:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1EC7178;
            }
            x21 = x0;
            goto L_1EC71D0;
        }

        // RVA: 0x1EC76E8 Offset: 0x1EC76E8
        public static Fleet SpawnGenericFleetWithUnits(Faction faction, IList<Unit> units)
        {
            if ((*(0x3B0A852) & 1) != 0) {
                x1 = units;
                x19 = 0x3b0a000;
                x20 = units;
                x21 = faction;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC7790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IList<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Fleet>()));
            *(0x3B0A852) = 1;
            x19 = 0x3b0a000;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC7790:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1EC77A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1EC77A0:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1EC77C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1EC77C0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EC77D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EC77D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC7BD8;
            if (units == 0) goto L_1EC7BD8;
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IList<Unit>);
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270);
                x25 = &slot(typeof(System.Collections.Generic.IList<Unit>));
                goto L_1EC7820;
            }
            x1 = typeof(System.Collections.Generic.IList<Unit>);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270);
            x25 = &slot(typeof(System.Collections.Generic.IList<Unit>));
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_1EC7808:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC7830;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC7808;
            }
            L_1EC7820:
            il2cpp_helper_0xB00148(units);
            goto L_1EC783C;
            L_1EC7830:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC783C:
            t1 = INDIRECT_CALL(MEM64(x0))(units, 0, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EC7BD8;
            }
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x22 = MEM64(t1 + 0x20);
                goto L_1EC7884;
            }
            x0 = t1;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x22 = MEM64(t1 + 0x20);
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_1EC786C:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC7894;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC786C;
            }
            L_1EC7884:
            il2cpp_helper_0xB00148(units);
            goto L_1EC78A0;
            L_1EC7894:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC78A0:
            t2 = INDIRECT_CALL(MEM64(x0))(units, 0, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EC7BD8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, MEM64(MEM64(t2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(x19, 0);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EC7BD8;
            }
            Pixelfactor.IP.Engine.Fleet.Init(t4);
            Pixelfactor.IP.Engine.Fleet.set_Faction(t4, faction);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t4, x22);
            t5 = UnityEngine.Component.get_transform(t4);
            if (t5 == 0) {
                x0 = t5;
                x19 = t4;
                goto L_1EC7BD8;
            }
            UnityEngine.Transform.set_localPosition(t5, 0);
            if (faction == 0) {
                x19 = t4;
                goto L_1EC7BD8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t4;
                x22 = MEM64(faction + 0x38);
                goto L_1EC7958;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t4;
            x22 = MEM64(faction + 0x38);
            L_1EC7958:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1EC79DC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1EC797C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1EC797C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1EC7998;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1EC7998:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EC79AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EC79AC:
            if (MEM64(faction + 0x38) == 0) goto L_1EC7BD8;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC7BD8;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFleetFormationById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(MEM64(faction + 0x38) + 0x18));
            MEM64(x19 + 0x30) = t7;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t7);
            L_1EC79DC:
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                goto L_1EC7A14;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_1EC79FC:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC7A24;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC79FC;
            }
            L_1EC7A14:
            il2cpp_helper_0xB00148(units);
            goto L_1EC7A30;
            L_1EC7A24:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC7A30:
            t8 = INDIRECT_CALL(MEM64(x0))(units, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                x20 = t8;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1EC7BDC;
            }
            x0 = t8;
            x20 = t8;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_1EC7A64:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1EC7A94;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1EC7A7C:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC7AA4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC7A7C;
            }
            L_1EC7A94:
            il2cpp_helper_0xB00148(x20);
            goto L_1EC7AB0;
            L_1EC7AA4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC7AB0:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1EC7B50;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1EC7AF0;
            }
            x0 = t9;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1EC7AD8:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC7B00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC7AD8;
            }
            L_1EC7AF0:
            il2cpp_helper_0xB00148(x20);
            goto L_1EC7B0C;
            L_1EC7B00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC7B0C:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t10;
                goto L_1EC7B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t10;
            L_1EC7B2C:
            t11 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpc(x21, 1);
            if (t11 == 0) {
                x0 = t11;
                goto L_1EC7BD4;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t11, x19);
            goto L_1EC7A64;
            L_1EC7B50:
            x21 = 0;
            L_1EC7B54:
            if (x20 == 0) goto L_1EC7BB0;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1EC7B88;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1EC7B70:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC7B98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC7B70;
            }
            L_1EC7B88:
            il2cpp_helper_0xB00148(x20);
            goto L_1EC7BA4;
            L_1EC7B98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC7BA4:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EC7BB0:
            if (x21 != 0) goto L_1EC7BE0;
            return x19;
            L_1EC7BD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC7BD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC7BDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC7BE0:
            il2cpp_helper_0xAF5570(x21);
            goto L_1EC7BFC;
            L_1EC7BFC:
            if (x1 != 1) goto L_1EC7C14;
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            x0 = t14;
            x21 = MEM64(t13);
            goto L_1EC7B54;
            L_1EC7C14:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_1EC7C78;
            }
            x19 = x0;
            x21 = 0;
            L_1EC7C20:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1EC7C50;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1EC7C38:
            if (MEM64(x10 - 0x8) == x1) goto L_1EC7C60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EC7C38;
            }
            L_1EC7C50:
            il2cpp_helper_0xB00148(x20);
            goto L_1EC7C6C;
            L_1EC7C60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EC7C6C:
            t15 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1EC7C78:
            if (x21 != 0) goto L_1EC7C84;
            _Unwind_Resume(x19);
            L_1EC7C84:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_1EC7C20;
            }
            x19 = x0;
            goto L_1EC7C78;
        }

        // RVA: 0x1EC6AC8 Offset: 0x1EC6AC8
        private static IList<Unit> SpawnSmallCombatUnits(Faction faction, Sector sector, Vector3 sectorPosition, int count)
        {
            if ((*(0x3B0A853) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = sector;
                x21 = faction;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = count;
                goto L_1EC6B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit[]));
            *(0x3B0A853) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EC6B34:
            il2cpp_helper_0xB0E9F0(MEM64(x23));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = x0;
                goto L_1EC6B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = x0;
            L_1EC6B58:
            if (*(0x3B07B16) != 0) {
                x25 = 0x3b07000;
                goto L_1EC6B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x25 = 0x3b07000;
            L_1EC6B78:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EC6B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EC6B8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC6D20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC6D20;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xE0) == 0) goto L_1EC6D20;
            if (x22 == 0) goto L_1EC6D20;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xE0) + 0xC8) == 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xE0) + 0xC8);
                goto L_1EC6BC8;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xE0) + 0xC8));
            if (x0 == 0) goto L_1EC6D28;
            x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xE0) + 0xC8);
            L_1EC6BC8:
            if (MEM32(x22 + 0x18) == 0) goto L_1EC6D24;
            MEM64(x22 + 0x20) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x23);
            if (MEM8(x25 + 0xB16) != 0) goto L_1EC6BFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1EC6BFC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EC6C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EC6C10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC6D20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC6D20;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) == 0) goto L_1EC6D20;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) + 0xC8) == 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) + 0xC8);
                goto L_1EC6C48;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) + 0xC8));
            if (x0 == 0) goto L_1EC6D28;
            x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) + 0xC8);
            L_1EC6C48:
            if (MEM32(x22 + 0x18) <= 1) goto L_1EC6D24;
            MEM64(x22 + 0x28) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), x23);
            if (MEM8(x25 + 0xB16) != 0) goto L_1EC6C80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1EC6C80:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EC6C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EC6C94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC6D20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC6D20;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF8) == 0) goto L_1EC6D20;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF8) + 0xC8) == 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF8) + 0xC8);
                goto L_1EC6CCC;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF8) + 0xC8));
            if (x0 == 0) goto L_1EC6D28;
            x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF8) + 0xC8);
            L_1EC6CCC:
            if (MEM32(x22 + 0x18) <= 2) goto L_1EC6D24;
            MEM64(x22 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x23);
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitsFromSet(faction, sector, x22, sectorPosition, x4); // tail call
            L_1EC6D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC6D24:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EC6D28:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EC7584 Offset: 0x1EC7584
        public static IList<Unit> SpawnLargeMiningUnits(Faction faction, Sector sector, Vector3 sectorPosition, int count)
        {
            if ((*(0x3B0A854) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = sector;
                x21 = faction;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
                x3 = count;
                goto L_1EC75F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit[]));
            *(0x3B0A854) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
            L_1EC75F0:
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = x0;
                goto L_1EC7614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = x0;
            L_1EC7614:
            if (*(0x3B07B16) != 0) goto L_1EC7634;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EC7634:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EC7648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EC7648:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC76D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC76D4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x120) == 0) goto L_1EC76D4;
            if (x22 == 0) goto L_1EC76D4;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x120) + 0xC8) == 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x120) + 0xC8);
                goto L_1EC7684;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x120) + 0xC8));
            if (x0 == 0) goto L_1EC76DC;
            x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x120) + 0xC8);
            L_1EC7684:
            if (MEM32(x22 + 0x18) == 0) goto L_1EC76D8;
            MEM64(x22 + 0x20) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x23);
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitsFromSet(faction, sector, x22, sectorPosition, x4); // tail call
            L_1EC76D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC76D8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EC76DC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EC71F4 Offset: 0x1EC71F4
        public static IList<Unit> SpawnLargerCombatUnits(Faction faction, Sector sector, Vector3 sectorPosition, int count)
        {
            if ((*(0x3B0A855) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = sector;
                x21 = faction;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = count;
                goto L_1EC7260;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit[]));
            *(0x3B0A855) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EC7260:
            il2cpp_helper_0xB0E9F0(MEM64(x23));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = x0;
                goto L_1EC7284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = x0;
            L_1EC7284:
            if (*(0x3B07B16) != 0) {
                x25 = 0x3b07000;
                goto L_1EC72A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x25 = 0x3b07000;
            L_1EC72A4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EC72B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EC72B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x160) == 0) goto L_1EC7554;
            if (x22 == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x160) + 0xC8) == 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x160) + 0xC8);
                goto L_1EC72F4;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x160) + 0xC8));
            if (x0 == 0) goto L_1EC755C;
            x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x160) + 0xC8);
            L_1EC72F4:
            if (MEM32(x22 + 0x18) == 0) goto L_1EC7558;
            MEM64(x22 + 0x20) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x23);
            if (MEM8(x25 + 0xB16) != 0) goto L_1EC7328;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1EC7328:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EC733C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EC733C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x158) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x158) + 0xC8) == 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x158) + 0xC8);
                goto L_1EC7374;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x158) + 0xC8));
            if (x0 == 0) goto L_1EC755C;
            x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x158) + 0xC8);
            L_1EC7374:
            if (MEM32(x22 + 0x18) <= 1) goto L_1EC7558;
            MEM64(x22 + 0x28) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), x23);
            if (MEM8(x25 + 0xB16) != 0) goto L_1EC73AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1EC73AC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EC73C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EC73C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) + 0xC8) == 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) + 0xC8);
                goto L_1EC73F8;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) + 0xC8));
            if (x0 == 0) goto L_1EC755C;
            x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xF0) + 0xC8);
            L_1EC73F8:
            if (MEM32(x22 + 0x18) <= 2) goto L_1EC7558;
            MEM64(x22 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x23);
            if (MEM8(x25 + 0xB16) != 0) goto L_1EC7430;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1EC7430:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EC7444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EC7444:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x98) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x98) + 0xC8) == 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x98) + 0xC8);
                goto L_1EC747C;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x98) + 0xC8));
            if (x0 == 0) goto L_1EC755C;
            x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x98) + 0xC8);
            L_1EC747C:
            if (MEM32(x22 + 0x18) <= 3) goto L_1EC7558;
            MEM64(x22 + 0x38) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x38), x23);
            if (MEM8(x25 + 0xB16) != 0) goto L_1EC74B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1EC74B4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EC74C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EC74C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xD0) == 0) goto L_1EC7554;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xD0) + 0xC8) == 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xD0) + 0xC8);
                goto L_1EC7500;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xD0) + 0xC8));
            if (x0 == 0) goto L_1EC755C;
            x23 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0xD0) + 0xC8);
            L_1EC7500:
            if (MEM32(x22 + 0x18) <= 4) goto L_1EC7558;
            MEM64(x22 + 0x40) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x40), x23);
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitsFromSet(faction, sector, x22, sectorPosition, x4); // tail call
            L_1EC7554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC7558:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EC755C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EC7E70 Offset: 0x1EC7E70
        public static IList<Unit> SpawnCombatShips(Faction faction, Sector sector, Vector3 sectorPosition, int count, float minCombatRating, float maxCombatRating)
        {
            if ((*(0x3B0A856) & 1) != 0) {
                f10 = f0;
                f11 = f4;
                f12 = f3;
                f8 = f2;
                f9 = f1;
                x1 = sector;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = sector;
                x21 = faction;
                x23 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass18_0));
                x3 = count;
                x4 = minCombatRating;
                x5 = maxCombatRating;
                goto L_1EC7F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitClass, Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnCombatShips>b__18_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass18_0.<SpawnCombatShips>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass18_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            *(0x3B0A856) = 1;
            f10 = f0;
            f11 = f4;
            f12 = f3;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass18_0));
            L_1EC7F38:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1EC80E0;
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass18_0.ctor(x0);
            MEM64(x0 + 0x10) = f12;
            MEM64(x0 + 0x18) = f11;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC7F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC7F6C:
            if (*(0x3B067FB) != 0) goto L_1EC7F8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC7F8C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EC7FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EC7FA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC80E0;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_1EC80E0;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass18_0.<SpawnCombatShips>b__0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618), x0);
            if (MEM32(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c) + 0xE0) != 0) {
                x22 = t1;
                x25 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
                x8 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
                goto L_1EC801C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x22 = t1;
            x25 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x8 = typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c);
            L_1EC801C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x48) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x48);
                goto L_1EC8088;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<UnitClass, Unit>));
                goto L_1EC8044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x23 = &slot(typeof(System.Func<UnitClass, Unit>));
            x8 = MEM64(x25);
            L_1EC8044:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1EC80E0;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnCombatShips>b__18_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x48) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x48), x0);
            x23 = x0;
            L_1EC8088:
            t2 = System.Linq.Enumerable.Select<object, object>(x22, x23);
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitsFromSet(faction, sector, t2, sectorPosition, x4); // tail call
            L_1EC80E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC7C9C Offset: 0x1EC7C9C
        public static IList<Unit> SpawnUnitsFromSet(Faction faction, Sector sector, Vector3 sectorPosition, IEnumerable<Unit> prefabs, int count)
        {
            if ((*(0x3B0A857) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = sector;
                x21 = faction;
                x23 = prefabs;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
                x3 = prefabs;
                x4 = count;
                goto L_1EC7D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit[]));
            *(0x3B0A857) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Unit[]));
            L_1EC7D10:
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (prefabs < 1) {
                x22 = x0;
                goto L_1EC7E30;
            }
            x22 = x0;
            x23 = &slot(typeof(UnityEngine.Vector3));
            x26 = 0;
            x27 = (x0 + 0x20);
            x28 = prefabs;
            L_1EC7D40:
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(sectorPosition);
            t2 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitWithDefaultComponentsAtSafePosition(t1, sector, faction, 1, 0, 0, x6);
            if (local_b70d != 0) {
                x0 = t2;
                x25 = t2;
                goto L_1EC7D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            local_b70d = 1;
            x25 = t2;
            L_1EC7D94:
            if (x25 == 0) goto L_1EC7E5C;
            t3 = UnityEngine.Component.get_transform(x25);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EC7E5C;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            if (x22 == 0) goto L_1EC7E5C;
            il2cpp_helper_0xB0EA84(x25);
            if (x0 == 0) goto L_1EC7E60;
            if (x26 >= MEM32(x22 + 0x18)) goto L_1EC7E6C;
            IL2CPP_WRITE_BARRIER(x27, x25);
            if (prefabs != (x26 + 1)) {
                x26 = (x26 + 1);
                goto L_1EC7D40;
            }
            L_1EC7E30:
            return x22;
            L_1EC7E5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EC7E60:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1EC7E6C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1EC50A0 Offset: 0x1EC50A0
        public static Unit TrySpawnUnit(Unit unitPrefab, Sector sector, Vector3 sectorPosition, Faction faction, bool addCargoLoadout = True, bool isUnderConstruction = False, bool silent = False)
        {
            if ((*(0x3B0A858) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sector;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = isUnderConstruction;
                x21 = addCargoLoadout;
                x22 = faction;
                x23 = sector;
                x24 = unitPrefab;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = faction;
                x4 = addCargoLoadout;
                x5 = isUnderConstruction;
                x6 = silent;
                goto L_1EC5108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A858) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC5108:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1EC5118;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1EC5118:
            if (*(0x3B067FB) != 0) goto L_1EC5138;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EC5138:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1EC514C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1EC514C:
            if (unitPrefab == 0) goto L_1EC51E4;
            if (MEM64(unitPrefab + 0xE0) == 0) goto L_1EC51E4;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC51E4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.CanSpawnUnitsInSector(MEM64(MEM64(x0 + 0xB8) + 0x10), sector, MEM32(MEM64(unitPrefab + 0xE0) + 0xE0), 1);
            if ((t1 & 1) == 0) goto L_1EC51C0;
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitWithDefaultComponentsAtSafePosition(unitPrefab, sector, sectorPosition, (faction & 1), (addCargoLoadout & 1), (isUnderConstruction & 1), x6); // tail call
            L_1EC51C0:
            return 0;
            L_1EC51E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC80E4 Offset: 0x1EC80E4
        public static Unit SpawnUnitAtSafePosition(Unit unitPrefab, Sector sector, Vector3 sectorPosition, Faction faction, bool installDefaultComponents, bool addCargoLoadout, bool isUnderConstruction, bool silent)
        {
            if ((*(0x3B0A859) & 1) != 0) {
                f8 = f2;
                f9 = f0;
                x1 = sector;
                x19 = isUnderConstruction;
                x2 = sectorPosition;
                x20 = sector;
                x21 = sectorPosition;
                x22 = unitPrefab;
                x23 = addCargoLoadout;
                x24 = installDefaultComponents;
                x25 = faction;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                x3 = faction;
                x4 = installDefaultComponents;
                x5 = addCargoLoadout;
                x6 = isUnderConstruction;
                x7 = silent;
                goto L_1EC816C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A859) = 1;
            f8 = f2;
            f9 = f0;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1EC816C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1EC817C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1EC817C:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAtSafePosition(unitPrefab, sector, (faction & 1), (installDefaultComponents & 1), (addCargoLoadout & 1), 0, 0, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EC83BC;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(t1, sectorPosition);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(t1 + 0xA8);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EC81DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(t1 + 0xA8);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EC81DC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1EC8250;
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = t2;
                goto L_1EC83BC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0xA8) + 0xA0);
                goto L_1EC820C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x20 + 0xA8) + 0xA0);
            L_1EC820C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1EC8250;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(x20);
            if ((t4 & 1) == 0) goto L_1EC8250;
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = t4;
                goto L_1EC83BC;
            }
            if (MEM64(MEM64(x20 + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(x20 + 0xA8) + 0xA0);
                goto L_1EC83BC;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(MEM64(x20 + 0xA8) + 0xA0), x20, 1);
            L_1EC8250:
            t5 = Pixelfactor.IP.Scenarios.TurretControllerSpawner.ShouldAutomateTurrets(x20);
            if ((t5 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_1EC82CC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_1EC827C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            L_1EC827C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EC8298;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EC8298:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC82AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC82AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC83BC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x260) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x260);
                goto L_1EC83BC;
            }
            Pixelfactor.IP.Scenarios.TurretControllerSpawner.AutomateTurrets(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x260), x20);
            L_1EC82CC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1EC82E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EC82E4:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsStation(x20);
            if ((t6 & 1) == 0) goto L_1EC839C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC8304;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC8304:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EC8320;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EC8320:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC8334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC8334:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC83BC;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyNewStationConstructionStarted(MEM64(MEM64(x0 + 0xB8) + 0x10), x20, (isUnderConstruction & 1));
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EC836C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EC836C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC8380;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC8380:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC83BC;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyUnitConstructionFinished(MEM64(MEM64(x0 + 0xB8) + 0x10), x20, (isUnderConstruction & 1));
            L_1EC839C:
            return x20;
            L_1EC83BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC5344 Offset: 0x1EC5344
        public static Unit SpawnUnitWithDefaultComponentsAtSafePosition(Unit unitPrefab, Sector sector, Vector3 sectorPosition, Faction faction, bool addCargoLoadout = True, bool isUnderConstruction = False, bool silent = False)
        {
            if ((*(0x3B0A85A) & 1) != 0) {
                f8 = f2;
                f9 = f0;
                x1 = sector;
                x19 = isUnderConstruction;
                x2 = sectorPosition;
                x20 = sector;
                x21 = sectorPosition;
                x22 = unitPrefab;
                x23 = addCargoLoadout;
                x24 = faction;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
                x3 = faction;
                x4 = addCargoLoadout;
                x5 = isUnderConstruction;
                x6 = silent;
                goto L_1EC53C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A85A) = 1;
            f8 = f2;
            f9 = f0;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldHelper));
            L_1EC53C8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1EC53D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1EC53D8:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponentsAtSafePosition(unitPrefab, sector, (faction & 1), (addCargoLoadout & 1), 0, x5);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EC5610;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(t1, sectorPosition);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(t1 + 0xA8);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EC5430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(t1 + 0xA8);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EC5430:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1EC54A4;
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = t2;
                goto L_1EC5610;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0xA8) + 0xA0);
                goto L_1EC5460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x20 + 0xA8) + 0xA0);
            L_1EC5460:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1EC54A4;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(x20);
            if ((t4 & 1) == 0) goto L_1EC54A4;
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = t4;
                goto L_1EC5610;
            }
            if (MEM64(MEM64(x20 + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(x20 + 0xA8) + 0xA0);
                goto L_1EC5610;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(MEM64(x20 + 0xA8) + 0xA0), x20, 1);
            L_1EC54A4:
            t5 = Pixelfactor.IP.Scenarios.TurretControllerSpawner.ShouldAutomateTurrets(x20);
            if ((t5 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_1EC5520;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_1EC54D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            L_1EC54D0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EC54EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EC54EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC5500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC5500:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC5610;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x260) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x260);
                goto L_1EC5610;
            }
            Pixelfactor.IP.Scenarios.TurretControllerSpawner.AutomateTurrets(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x260), x20);
            L_1EC5520:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1EC5538;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EC5538:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsStation(x20);
            if ((t6 & 1) == 0) goto L_1EC55F0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC5558;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC5558:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EC5574;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EC5574:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC5588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC5588:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC5610;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyNewStationConstructionStarted(MEM64(MEM64(x0 + 0xB8) + 0x10), x20, (isUnderConstruction & 1));
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EC55C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EC55C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC55D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC55D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC5610;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyUnitConstructionFinished(MEM64(MEM64(x0 + 0xB8) + 0x10), x20, (isUnderConstruction & 1));
            L_1EC55F0:
            return x20;
            L_1EC5610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC83C0 Offset: 0x1EC83C0
        public static Unit SpawnCargoContainerNearLocalUnit(CargoClass cargoClass, int quantity = 10, float distance = 50)
        {
            if ((*(0x3B0A85B) & 1) != 0) {
                f8 = f0;
                x1 = quantity;
                x19 = quantity;
                x2 = distance;
                x20 = cargoClass;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EC8408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A85B) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EC8408:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC8418;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EC8418:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1EC8438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1EC8438:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC844C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC844C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EC84E4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.GetSpawnSectorPositionFromLocalUnit(t1, x1);
            if (MEM8(x22 + 0x7FB) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1EC8490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1EC8490:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EC84A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EC84A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EC84E4;
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnCargoContainer(cargoClass, quantity, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8), 0, x4); // tail call
            L_1EC84E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC84E8 Offset: 0x1EC84E8
        public static Unit SpawnCargoContainer(CargoClass cargoClass, int quantity, Sector sector, Vector3 sectorPosition, Faction faction)
        {
            if ((*(0x3B0A85C) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = quantity;
                x19 = quantity;
                x2 = sector;
                x20 = cargoClass;
                x21 = sectorPosition;
                x22 = sector;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x3 = sectorPosition;
                x4 = faction;
                goto L_1EC8544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A85C) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EC8544:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1EC8554;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1EC8554:
            if (*(0x3B07B16) != 0) goto L_1EC8574;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EC8574:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EC8588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EC8588:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EC862C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1EC862C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x168) == 0) goto L_1EC862C;
            t1 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitWithDefaultComponentsAtSafePosition(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x168) + 0xC8), sector, sectorPosition, 0, 0, 0, x6);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EC862C;
            }
            if (MEM64(t1 + 0x80) == 0) {
                x0 = MEM64(t1 + 0x80);
                goto L_1EC862C;
            }
            MEM64(MEM64(t1 + 0x80) + 0x18) = cargoClass;
            IL2CPP_WRITE_BARRIER((MEM64(t1 + 0x80) + 0x18), cargoClass);
            if (MEM64(t1 + 0x80) == 0) {
                x0 = MEM64(t1 + 0x80);
                goto L_1EC862C;
            }
            MEM32(MEM64(t1 + 0x80) + 0x38) = quantity;
            Pixelfactor.IP.Engine.Cargo.SetSpawnTime(MEM64(t1 + 0x80));
            if (MEM64(t1 + 0x80) == 0) {
                x0 = MEM64(t1 + 0x80);
                goto L_1EC862C;
            }
            Pixelfactor.IP.Engine.Cargo.SetHealthBasedOnVolume(MEM64(t1 + 0x80));
            return t1;
            L_1EC862C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EC8630 Offset: 0x1EC8630
        public static List<Unit> SpawnPropertyEverywhere(Faction faction, Sector startSector, int maxJumpDistance = 5, float chanceOfStationInSector = 0.25, float chanceOfShipInSector = 0.35, int maxStationsInSector = 4, int maxShipsInSector = 20, float stationCountPower = 4, float shipCountPower = 1)
        {
            if ((*(0x3B0A85D) & 1) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f3;
                f9 = f1;
                x1 = startSector;
                x19 = maxJumpDistance;
                x2 = maxJumpDistance;
                x20 = startSector;
                x21 = chanceOfShipInSector;
                x23 = chanceOfStationInSector;
                x24 = faction;
                x25 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass25_0));
                x3 = chanceOfStationInSector;
                x4 = chanceOfShipInSector;
                x5 = maxStationsInSector;
                x6 = maxShipsInSector;
                x7 = stationCountPower;
                goto L_1EC86D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass25_0.<SpawnPropertyEverywhere>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass25_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A85D) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f3;
            f9 = f1;
            x25 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass25_0));
            L_1EC86D4:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1EC87DC;
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass25_0.ctor(x0);
            MEM64(x0 + 0x28) = faction;
            MEM32((x0 + 0x28) - 0x10) = f11;
            MEM32((x0 + 0x28) - 0xC) = chanceOfStationInSector;
            MEM32((x0 + 0x28) - 0x8) = f10;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), faction);
            MEM32((x0 + 0x28) + 0x8) = f9;
            MEM32((x0 + 0x28) + 0xC) = chanceOfShipInSector;
            MEM32((x0 + 0x28) + 0x10) = f8;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_1EC87DC;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            MEM64(x0 + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Action<Sector>));
            if (x0 == 0) goto L_1EC87DC;
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c__DisplayClass25_0.<SpawnPropertyEverywhere>b__0()));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x21 = (x0 + 0x10);
                x23 = x0;
                goto L_1EC87A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x21 = (x0 + 0x10);
            x23 = x0;
            L_1EC87A0:
            Pixelfactor.IP.Engine.WorldHelper.SimpleSectorSearch(startSector, maxJumpDistance, x23, 0);
            return MEM64(x21);
            L_1EC87DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c..cctor(); // tail call
            return x0;
        }
    }
}
