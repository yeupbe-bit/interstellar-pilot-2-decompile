// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.GasClouds
// TypeDefIndex: 1790
// ============================================================================
namespace Pixelfactor.IP.Engine.GasClouds
{
    public static class GasCloudHelper
    {
        // ---- Fields ----
        private static Collider[] cache; // 0x0

        // ---- Methods ----

        // RVA: 0x207F6C8 Offset: 0x207F6C8
        public static UnitGasCloud GetGasCloudAtWorldPosition(Sector sector, Vector3 position)
        {
            if ((*(0x3B0B778) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = position;
                x19 = sector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_207F73C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitGasCloud>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B778) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_207F73C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_207F74C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_207F74C:
            t1 = UnityEngine.Object.op_Equality(sector, 0);
            if ((t1 & 1) != 0) {
                x20 = 0;
                goto L_207F900;
            }
            if (sector == 0) {
                x0 = t1;
                goto L_207F920;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x400);
            if (t2 == 0) goto L_207F8FC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207F7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            x0 = typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207F7A0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_207F7BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_207F7BC:
            if (*(0x3B07B16) != 0) goto L_207F7DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_207F7DC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_207F7F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_207F7F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207F920;
            t3 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2E8));
            t4 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t3, 2, 0, x4);
            if (t4 < 1) goto L_207F8FC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207F848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207F848:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_207F920;
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) == 0) goto L_207F924;
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20);
                goto L_207F920;
            }
            t5 = UnityEngine.Component.GetComponent<object>(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_207F88C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_207F88C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_207F8FC;
            if (x20 == 0) {
                x0 = t6;
                goto L_207F920;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                goto L_207F8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0x20);
            L_207F8B8:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_207F8FC;
            if (MEM64(x20 + 0x20) == 0) {
                x0 = t7;
                goto L_207F920;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x20) + 0x20);
                goto L_207F8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x20 + 0x20) + 0x20);
            L_207F8E8:
            t8 = UnityEngine.Object.op_Equality(x21, sector);
            if ((t8 & 1) != 0) goto L_207F900;
            L_207F8FC:
            x20 = 0;
            L_207F900:
            return x20;
            L_207F920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207F924:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x207F928 Offset: 0x207F928
        public static void FindGasCloudForUnitsInSector(Sector sector)
        {
            if ((*(0x3B0B779) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_207F954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            *(0x3B0B779) = 1;
            L_207F954:
            if (sector == 0) goto L_207F9D4;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 0x400);
            if (t1 == 0) goto L_207F9C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper) + 0xE0) != 0) goto L_207F984;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            L_207F984:
            Pixelfactor.IP.Engine.GasClouds.GasCloudHelper.FindGasCloudForUnitsOfType(sector, 1);
            Pixelfactor.IP.Engine.GasClouds.GasCloudHelper.FindGasCloudForUnitsOfType(sector, 2);
            Pixelfactor.IP.Engine.GasClouds.GasCloudHelper.FindGasCloudForUnitsOfType(sector, 4);
            Pixelfactor.IP.Engine.GasClouds.GasCloudHelper.FindGasCloudForUnitsOfType(sector, 8);
            Pixelfactor.IP.Engine.GasClouds.GasCloudHelper.FindGasCloudForUnitsOfType(sector, 0x10); // tail call
            return;
            L_207F9C8:
            return;
            L_207F9D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207F9D8 Offset: 0x207F9D8
        public static void FindGasCloudForUnitsOfType(Sector sector, UnitType unitType)
        {
            if ((*(0x3B0B77A) & 1) != 0) {
                x0 = sector;
                x1 = unitType;
                x19 = unitType;
                x20 = sector;
                goto L_207FA30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0B77A) = 1;
            L_207FA30:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_207FAB8;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, unitType);
            if (t1 == 0) goto L_207FAA4;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_207FA74:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_207FA98;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_207FAB4;
            }
            Pixelfactor.IP.Engine.Unit.UpdateGasCloud(0);
            goto L_207FA74;
            L_207FA98:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_207FAA4:
            return;
            L_207FAB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207FAB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_207FAC4;
            L_207FAC4:
            if (x1 != 1) {
                x19 = x0;
                goto L_207FB00;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_207FAA4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_207FB00:
            x20 = 0;
            goto L_207FB0C;
            L_207FB0C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_207FB2C;
            _Unwind_Resume(x19);
            L_207FB2C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x207FB38 Offset: 0x207FB38
        private static void .cctor()
        {
            if ((*(0x3B0B77B) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
                x21 = &slot(typeof(UnityEngine.Collider[]));
                goto L_207FB7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Collider[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            *(0x3B0B77B) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            x21 = &slot(typeof(UnityEngine.Collider[]));
            L_207FB7C:
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            MEM64(MEM64(MEM64(x19) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x19) + 0xB8), x0); // tail call
            return;
        }
    }
}
