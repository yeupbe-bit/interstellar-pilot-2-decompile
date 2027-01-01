// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 292
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TurretGridUI : ScrollList<TurretComponent>
    {
        // ---- Fields ----
        public bool EquipmentOnly; // 0xF8
        private HudScreen hud; // 0x100

        // ---- Methods ----

        // RVA: 0x20B3B80 Offset: 0x20B3B80
        public static void ToggleTurretActivated(TurretComponent turret, Unit currentTarget)
        {
            if (turret == 0) {
                x0 = turret;
                x1 = currentTarget;
                goto L_20B3C30;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(turret) + 0x2B8))(turret, MEM64(MEM64(turret) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) {
                x19 = turret;
                x20 = currentTarget;
                goto L_20B3BBC;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CancelFiring(turret); // tail call
            return;
            L_20B3BBC:
            t2 = INDIRECT_CALL(MEM64(MEM64(turret) + 0x2F8))(turret, currentTarget, 0, MEM64(MEM64(turret) + 0x300), x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_20B3C24;
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(turret, currentTarget);
            t3 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_IsMineDropper(turret);
            if ((t3 & 1) == 0) goto L_20B3C24;
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(turret);
            if (t4 == 0) {
                x0 = t4;
                goto L_20B3C30;
            }
            if (MEM64(t4 + 0x20) == 0) {
                x0 = MEM64(t4 + 0x20);
                goto L_20B3C30;
            }
            Pixelfactor.IP.Engine.Sector.RegisterMineDeployment(MEM64(t4 + 0x20)); // tail call
            return;
            L_20B3C24:
            return;
            L_20B3C30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B46C0 Offset: 0x20B46C0
        public static bool CanCancelWeaponFire(TurretComponent turret)
        {
            if (turret == 0) {
                x0 = turret;
                goto L_20B46DC;
            }
            goto MEM64(MEM64(turret) + 0x308); // indirect jump / switch
            L_20B46DC:
            IL2CPP_THROW_NULL_REFERENCE(turret);
        }

        // RVA: 0x20B4050 Offset: 0x20B4050
        public static bool CanToggleTurretActivated(TurretComponent turret, Unit currentTarget)
        {
            if (turret == 0) {
                x0 = turret;
                x1 = currentTarget;
                goto L_20B40C8;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_AutoFireActive(turret);
            if ((t1 & 1) == 0) {
                x19 = turret;
                x20 = currentTarget;
                goto L_20B4080;
            }
            return 0;
            L_20B4080:
            t2 = INDIRECT_CALL(MEM64(MEM64(turret) + 0x2B8))(turret, MEM64(MEM64(turret) + 0x2C0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_20B40B4;
            goto MEM64(MEM64(turret) + 0x308); // indirect jump / switch
            L_20B40B4:
            return Pixelfactor.IP.UI.TurretGridUI.CanFireTurret(turret, currentTarget); // tail call
            L_20B40C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B4920 Offset: 0x20B4920
        public static int FireConventionalWeapons()
        {
            if ((*(0x3B0B9C3) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B498C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B9C3) = 1;
            x19 = 0x3b0b000;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B498C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B49A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B49A4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_20B49C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_20B49C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B49D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B49D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B4BBC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) goto L_20B4B7C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B4A00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B4A00:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20B4A1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20B4A1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B4A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B4A30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B4BBC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20B4BBC;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = t2;
                goto L_20B4BBC;
            }
            if (MEM64(MEM64(t2 + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(t2 + 0x88) + 0x178);
                goto L_20B4BBC;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(t2 + 0x88) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x25 = 1;
            L_20B4A94:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20B4B84;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_20B4BAC;
            }
            if (MEM64(x21 + 0x78) == 0) {
                x0 = t4;
                goto L_20B4BB0;
            }
            if (MEM32(MEM64(x21 + 0x78) + 0xB0) != 0) {
                x0 = t4;
                goto L_20B4A94;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B4ACC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B4ACC:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20B4AE0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = x25;
            L_20B4AE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B4AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B4AF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B4BB4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B4BB8;
            t5 = Pixelfactor.IP.UI.TurretGridUI.CanFireTurret(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20B4A94;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B4B28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B4B28:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20B4B3C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = x25;
            L_20B4B3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B4B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B4B50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B4BC4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B4BC0;
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x0 = t6;
            x19 = (x19 + 1);
            goto L_20B4A94;
            L_20B4B7C:
            x19 = 0;
            goto L_20B4B90;
            L_20B4B84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20B4B90:
            return x19;
            L_20B4BAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4BB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4BB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4BBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4BC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4BC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20B4BF8;
            L_20B4BF8:
            if (x1 != 1) {
                x20 = x0;
                goto L_20B4C2C;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20B4B90;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_20B4C2C:
            x21 = 0;
            goto L_20B4C38;
            L_20B4C38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20B4C50;
            _Unwind_Resume(x20);
            L_20B4C50:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20B4C5C Offset: 0x20B4C5C
        public static int FireAllWeapons()
        {
            if ((*(0x3B0B9C4) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B4CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B9C4) = 1;
            x19 = 0x3b0b000;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B4CC8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B4CE0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B4CE0:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_20B4D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_20B4D00:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B4D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B4D14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B4EFC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) goto L_20B4EBC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B4D3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B4D3C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20B4D58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20B4D58:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B4D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B4D6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B4EFC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20B4EFC;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = t2;
                goto L_20B4EFC;
            }
            if (MEM64(MEM64(t2 + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(t2 + 0x88) + 0x178);
                goto L_20B4EFC;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(t2 + 0x88) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x25 = 1;
            L_20B4DD0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20B4EC4;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_20B4EEC;
            }
            if (MEM64(x21 + 0x78) == 0) {
                x0 = t4;
                goto L_20B4EF0;
            }
            if (MEM32(MEM64(x21 + 0x78) + 0xB0) >= 2) {
                x0 = t4;
                goto L_20B4DD0;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B4E0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B4E0C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20B4E20;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = x25;
            L_20B4E20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B4E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B4E34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B4EF4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B4EF8;
            t5 = Pixelfactor.IP.UI.TurretGridUI.CanFireTurret(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20B4DD0;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B4E68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B4E68:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20B4E7C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = x25;
            L_20B4E7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B4E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B4E90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B4F04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B4F00;
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x0 = t6;
            x19 = (x19 + 1);
            goto L_20B4DD0;
            L_20B4EBC:
            x19 = 0;
            goto L_20B4ED0;
            L_20B4EC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20B4ED0:
            return x19;
            L_20B4EEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4EF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4F00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B4F04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20B4F38;
            L_20B4F38:
            if (x1 != 1) {
                x20 = x0;
                goto L_20B4F6C;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20B4ED0;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_20B4F6C:
            x21 = 0;
            goto L_20B4F78;
            L_20B4F78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20B4F90;
            _Unwind_Resume(x20);
            L_20B4F90:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20B4F9C Offset: 0x20B4F9C
        public static int FireMissiles()
        {
        }

        // RVA: 0x20B4FA4 Offset: 0x20B4FA4
        public static int FireAllWeaponsOfType(TurretGroups turretGroups)
        {
            if ((*(0x3B0B9C5) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = turretGroups;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B5018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B9C5) = 1;
            x19 = 0x3b0b000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B5018:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20B5030;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20B5030:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_20B5050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_20B5050:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B5064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B5064:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B5250;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) goto L_20B520C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20B508C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20B508C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20B50A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20B50A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B50BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B50BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B5250;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20B5250;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = t2;
                goto L_20B5250;
            }
            if (MEM64(MEM64(t2 + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(t2 + 0x88) + 0x178);
                goto L_20B5250;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(t2 + 0x88) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x19 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x26 = 1;
            L_20B5120:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20B5214;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_20B5240;
            }
            if (MEM64(x22 + 0x78) == 0) {
                x0 = t4;
                goto L_20B5244;
            }
            if (MEM32(MEM64(x22 + 0x78) + 0xB0) != turretGroups) {
                x0 = t4;
                goto L_20B5120;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20B515C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20B515C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20B5170;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = x26;
            L_20B5170:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B5184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B5184:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B5248;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B524C;
            t5 = Pixelfactor.IP.UI.TurretGridUI.CanFireTurret(x22, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20B5120;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20B51B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20B51B8:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20B51CC;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = x26;
            L_20B51CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B51E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B51E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B5258;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B5254;
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(x22, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x0 = t6;
            x19 = (x19 + 1);
            goto L_20B5120;
            L_20B520C:
            x19 = 0;
            goto L_20B5220;
            L_20B5214:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20B5220:
            return x19;
            L_20B5240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B524C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20B528C;
            L_20B528C:
            if (x1 != 1) {
                x20 = x0;
                goto L_20B52C0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20B5220;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_20B52C0:
            x21 = 0;
            goto L_20B52CC;
            L_20B52CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20B52E4;
            _Unwind_Resume(x20);
            L_20B52E4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20B52F0 Offset: 0x20B52F0
        public static bool FireFirstWeaponOfType(TurretGroups turretGroup)
        {
            if ((*(0x3B0B9C6) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = turretGroup;
                goto L_20B5360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B9C6) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B5360:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B5378;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B5378:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_20B5398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_20B5398:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B53AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B53AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B55AC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) goto L_20B555C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B53D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B53D4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20B53F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20B53F0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B5404;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B5404:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B55AC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20B55AC;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = t2;
                goto L_20B55AC;
            }
            if (MEM64(MEM64(t2 + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(t2 + 0x88) + 0x178);
                goto L_20B55AC;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(t2 + 0x88) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x25 = 1;
            L_20B5464:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20B5564;
            }
            if (0x3b0b000 == 0) {
                x0 = t4;
                goto L_20B559C;
            }
            if (*(0x3B0B078) == 0) {
                x0 = t4;
                goto L_20B55A0;
            }
            if (MEM32(*(0x3B0B078) + 0xB0) != turretGroup) {
                x0 = t4;
                goto L_20B5464;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_20B54A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = 0x3b0b000;
            L_20B54A0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20B54B4;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x25;
            L_20B54B4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B54C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B54C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B55A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B55A8;
            t5 = Pixelfactor.IP.UI.TurretGridUI.CanFireTurret(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20B5464;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B54FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B54FC:
            if (MEM8(x23 + 0x7FB) != 0) goto L_20B5518;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_20B5518:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B552C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B552C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B55B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B55B4;
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(x21, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x0 = t6;
            x19 = 1;
            x20 = 5;
            goto L_20B556C;
            L_20B555C:
            x0 = 0;
            goto L_20B5584;
            L_20B5564:
            x19 = 0;
            x20 = 2;
            L_20B556C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20B5578:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_20B5584:
            return x0;
            L_20B559C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B55A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B55A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B55A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B55AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B55B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B55B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20B55E4;
            L_20B55E4:
            if (x1 != 1) {
                x19 = x0;
                goto L_20B5618;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) != 0) {
                x20 = MEM64(t7);
                goto L_20B5620;
            }
            x19 = 0;
            x20 = MEM64(t7);
            goto L_20B5578;
            L_20B5618:
            x20 = 0;
            goto L_20B562C;
            L_20B5620:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20B562C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20B5644;
            _Unwind_Resume(x19);
            L_20B5644:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20B5650 Offset: 0x20B5650
        public static bool FireFirstCountermeasure()
        {
            return Pixelfactor.IP.UI.TurretGridUI.FireFirstWeaponOfType(5); // tail call
        }

        // RVA: 0x20B5658 Offset: 0x20B5658
        public static bool ToggleCloak()
        {
            if ((*(0x3B0B9C7) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B56D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CloakComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B9C7) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B56D0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B56E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B56E8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20B5708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20B5708:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B571C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B571C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B5928;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) goto L_20B58E8;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B5744;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B5744:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20B5760;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20B5760:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B5774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B5774:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B5928;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20B5928;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = t2;
                goto L_20B5928;
            }
            if (MEM64(MEM64(t2 + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(t2 + 0x88) + 0x178);
                goto L_20B5928;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(t2 + 0x88) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CloakComponent));
            x25 = 1;
            L_20B57DC:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20B58F0;
            }
            if (0x3b0b000 == 0) {
                x0 = t4;
                goto L_20B57DC;
            }
            if (MEM8(*(0x3B0B000) + 0x12C) < MEM8(MEM64(x24) + 0x12C)) {
                x0 = t4;
                goto L_20B57DC;
            }
            if (MEM64((MEM64(*(0x3B0B000) + 0xC8) + MEM8(MEM64(x24) + 0x12C)) - 0x8) != MEM64(x24)) {
                x0 = t4;
                goto L_20B57DC;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20B5830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = 0x3b0b000;
            L_20B5830:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20B5844;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = x25;
            L_20B5844:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B5858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B5858:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B592C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B5930;
            t5 = Pixelfactor.IP.UI.TurretGridUI.CanToggleTurretActivated(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20B57DC;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B588C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B588C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20B58A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20B58A8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B58BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B58BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B5934;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B5938;
            Pixelfactor.IP.UI.TurretGridUI.ToggleTurretActivated(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x19 = 1;
            x20 = 5;
            goto L_20B58F8;
            L_20B58E8:
            x0 = 0;
            goto L_20B5910;
            L_20B58F0:
            x19 = 0;
            x20 = 2;
            L_20B58F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20B5904:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_20B5910:
            return x0;
            L_20B5928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B592C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20B5960;
            L_20B5960:
            if (x1 != 1) {
                x19 = x0;
                goto L_20B5994;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_20B599C;
            }
            x19 = 0;
            x20 = MEM64(t6);
            goto L_20B5904;
            L_20B5994:
            x20 = 0;
            goto L_20B59A8;
            L_20B599C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20B59A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20B59C0;
            _Unwind_Resume(x19);
            L_20B59C0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20B59CC Offset: 0x20B59CC
        internal static bool ToggleTractorBeam()
        {
            if ((*(0x3B0B9C8) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B5A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent));
            *(0x3B0B9C8) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B5A44:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B5A5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B5A5C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20B5A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20B5A7C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B5A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B5A90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B5C9C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) goto L_20B5C5C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B5AB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B5AB8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20B5AD4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20B5AD4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B5AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B5AE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B5C9C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20B5C9C;
            }
            if (MEM64(t2 + 0x88) == 0) {
                x0 = t2;
                goto L_20B5C9C;
            }
            if (MEM64(MEM64(t2 + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(t2 + 0x88) + 0x178);
                goto L_20B5C9C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(t2 + 0x88) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent));
            x25 = 1;
            L_20B5B50:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20B5C64;
            }
            if (0x3b0b000 == 0) {
                x0 = t4;
                goto L_20B5B50;
            }
            if (MEM8(*(0x3B0B000) + 0x12C) < MEM8(MEM64(x24) + 0x12C)) {
                x0 = t4;
                goto L_20B5B50;
            }
            if (MEM64((MEM64(*(0x3B0B000) + 0xC8) + MEM8(MEM64(x24) + 0x12C)) - 0x8) != MEM64(x24)) {
                x0 = t4;
                goto L_20B5B50;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20B5BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = 0x3b0b000;
            L_20B5BA4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20B5BB8;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = x25;
            L_20B5BB8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B5BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B5BCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B5CA0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B5CA4;
            t5 = Pixelfactor.IP.UI.TurretGridUI.CanToggleTurretActivated(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20B5B50;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20B5C00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20B5C00:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20B5C1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20B5C1C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B5C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B5C30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20B5CA8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_20B5CAC;
            Pixelfactor.IP.UI.TurretGridUI.ToggleTurretActivated(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178));
            x19 = 1;
            x20 = 5;
            goto L_20B5C6C;
            L_20B5C5C:
            x0 = 0;
            goto L_20B5C84;
            L_20B5C64:
            x19 = 0;
            x20 = 2;
            L_20B5C6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20B5C78:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_20B5C84:
            return x0;
            L_20B5C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B5CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20B5CD4;
            L_20B5CD4:
            if (x1 != 1) {
                x19 = x0;
                goto L_20B5D08;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_20B5D10;
            }
            x19 = 0;
            x20 = MEM64(t6);
            goto L_20B5C78;
            L_20B5D08:
            x20 = 0;
            goto L_20B5D1C;
            L_20B5D10:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20B5D1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20B5D34;
            _Unwind_Resume(x19);
            L_20B5D34:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20B5D40 Offset: 0x20B5D40
        internal static bool FireMines()
        {
            return Pixelfactor.IP.UI.TurretGridUI.FireFirstWeaponOfType(2); // tail call
        }

        // RVA: 0x20B46E0 Offset: 0x20B46E0
        public static bool CanFireTurret(TurretComponent turret, Unit currentTarget)
        {
            if ((*(0x3B0B9C9) & 1) != 0) {
                x0 = turret;
                x1 = currentTarget;
                x19 = currentTarget;
                x20 = turret;
                goto L_20B472C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9C9) = 1;
            L_20B472C:
            if (turret == 0) goto L_20B491C;
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_AutoFireActive(turret);
            if ((t1 & 1) == 0) goto L_20B4754;
            L_20B4740:
            return 0;
            L_20B4754:
            t2 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_IsWeapon(turret);
            if ((t2 & 1) == 0) goto L_20B48F4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_20B477C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_20B477C:
            t3 = UnityEngine.Object.op_Inequality(currentTarget, 0);
            if ((t3 & 1) == 0) goto L_20B48F4;
            if (MEM64(turret + 0x78) == 0) {
                x0 = t3;
                goto L_20B491C;
            }
            if (MEM8(MEM64(turret + 0x78) + 0xF0) == 0) goto L_20B48F4;
            if (currentTarget == 0) {
                x0 = t3;
                goto L_20B491C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsPlayerOrAllied(currentTarget);
            if ((t4 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B4820;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B47CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B47CC:
            if (*(0x3B07B16) != 0) goto L_20B47EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B47EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B4800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B4800:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B491C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_20B491C;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1C) != 0) goto L_20B48F4;
            goto L_20B4740;
            L_20B4820:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B4838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B4838:
            if (*(0x3B067FB) != 0) goto L_20B4858;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20B4858:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20B486C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20B486C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20B491C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_20B491C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(t5, currentTarget);
            if ((t6 & 1) != 0) goto L_20B48F4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20B48A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20B48A4:
            if (*(0x3B07B16) != 0) goto L_20B48C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B48C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20B48D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20B48D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B491C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_20B491C;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1B) == 0) goto L_20B4740;
            L_20B48F4:
            goto MEM64(MEM64(turret) + 0x2F8); // indirect jump / switch
            L_20B491C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B5D48 Offset: 0x20B5D48
        protected override bool DetermineIsStale()
        {
            return 0;
        }

        // RVA: 0x20B5D50 Offset: 0x20B5D50
        protected override void OnRefreshing()
        {
            if ((*(0x3B0B9CA) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.OnRefreshing()));
                goto L_20B5DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<TurretComponent, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<TurretComponent>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<TurretComponent, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<TurretComponent, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.OnRefreshing()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.get_Engine()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TurretGridUI.<OnRefreshing>b__16_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.TurretGridUI.<>c.<OnRefreshing>b__16_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TurretGridUI.<>c));
            *(0x3B0B9CA) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.OnRefreshing()));
            L_20B5DF4:
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_20B5F74;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(this + 0x50));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_20B5E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_20B5E30:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B5F64;
            if (x20 == 0) {
                x0 = t2;
                goto L_20B5F74;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t2;
                goto L_20B5F74;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<TurretComponent, bool>));
            if (x0 == 0) goto L_20B5F74;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.TurretGridUI.<OnRefreshing>b__16_0()));
            t3 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(x20 + 0x88) + 0x178), x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.TurretGridUI.<>c) + 0xE0) != 0) {
                x20 = t3;
                x23 = &slot(typeof(Pixelfactor.IP.UI.TurretGridUI.<>c));
                x8 = typeof(Pixelfactor.IP.UI.TurretGridUI.<>c);
                goto L_20B5EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.TurretGridUI.<>c));
            x20 = t3;
            x23 = &slot(typeof(Pixelfactor.IP.UI.TurretGridUI.<>c));
            x8 = typeof(Pixelfactor.IP.UI.TurretGridUI.<>c);
            L_20B5EC0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_20B5F2C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<TurretComponent, int>));
                goto L_20B5EE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<TurretComponent, int>));
            x8 = MEM64(x23);
            L_20B5EE8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20B5F74;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.TurretGridUI.<>c.<OnRefreshing>b__16_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_20B5F2C:
            t4 = System.Linq.Enumerable.OrderBy<object, int>(x20, x21);
            goto MEM64(MEM64(this) + 0x1E8); // indirect jump / switch
            L_20B5F64:
            return;
            L_20B5F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B5F78 Offset: 0x20B5F78
        public bool ShouldShowComponent(ComponentBase component)
        {
            if ((*(0x3B0B9CB) & 1) != 0) {
                x0 = this;
                x1 = component;
                x19 = this;
                x20 = component;
                goto L_20B5FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            *(0x3B0B9CB) = 1;
            L_20B5FB4:
            if (component == 0) goto L_20B60D0;
            t1 = INDIRECT_CALL(MEM64(MEM64(component) + 0x178))(component, MEM64(MEM64(component) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B60D0;
            }
            if (MEM64(t1 + 0x38) == 0) {
                x0 = t1;
                goto L_20B60D0;
            }
            if (MEM32(MEM64(t1 + 0x38) + 0x20) == 9) goto L_20B5FE8;
            if (MEM32(MEM64(t1 + 0x38) + 0x20) != 2) goto L_20B5FF8;
            L_20B5FE8:
            x0 = (this.EquipmentOnly != 0 ? 1 : 0);
            goto L_20B604C;
            L_20B5FF8:
            t2 = INDIRECT_CALL(MEM64(MEM64(component) + 0x178))(component, MEM64(MEM64(component) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) goto L_20B6040;
            if (MEM8(MEM64(t2) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) + 0x12C)) goto L_20B6040;
            if (MEM64((MEM64(MEM64(t2) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass)) {
                x0 = t2;
                goto L_20B6058;
            }
            L_20B6040:
            x0 = (this.EquipmentOnly == 0 ? 1 : 0);
            L_20B604C:
            return x0;
            L_20B6058:
            if (MEM8(x0 + 0x88) == 0) goto L_20B6040;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B6078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B6078:
            if (*(0x3B07B16) != 0) goto L_20B6098;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B6098:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B60AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B60AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B60D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_20B60D0;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1A) != 0) goto L_20B6040;
            x0 = 0;
            goto L_20B604C;
            L_20B60D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B60D4 Offset: 0x20B60D4
        public void OnPlayerUnitChanged()
        {
            if ((*(0x3B0B9CC) & 1) != 0) {
                x19 = this;
                goto L_20B6140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScrollListItem<TurretComponent>>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScrollListItem<TurretComponent>>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScrollListItem<TurretComponent>>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScrollListItem<TurretComponent>>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.get_UIItemPool()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.TurretGridItemUI));
            *(0x3B0B9CC) = 1;
            L_20B6140:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_20B620C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this + 0x90));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScrollListItem<TurretComponent>>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScrollListItem<TurretComponent>>.MoveNext()));
            x21 = &slot(typeof(Pixelfactor.IP.UI.TurretGridItemUI));
            L_20B618C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20B61E4;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_20B6208;
            }
            if (MEM8(MEM64(local_18) + 0x12C) < MEM8(MEM64(x21) + 0x12C)) {
                x0 = local_18;
                x1 = MEM64(x21);
                goto L_20B6200;
            }
            if (MEM64((MEM64(MEM64(local_18) + 0xC8) + MEM8(MEM64(x21) + 0x12C)) - 0x8) != MEM64(x21)) {
                x0 = local_18;
                x1 = MEM64(x21);
                goto L_20B6200;
            }
            if (MEM64(local_18 + 0x48) == 0) {
                x0 = MEM64(local_18 + 0x48);
                x1 = MEM64(x21);
                goto L_20B6204;
            }
            Pixelfactor.IP.UI.Screens.Hud.Components.TurretComponentUI.ClearFlashState(MEM64(local_18 + 0x48));
            goto L_20B618C;
            L_20B61E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20B61F0:
            return;
            L_20B6200:
            il2cpp_helper_0xB0EE7C(x0);
            L_20B6204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B6208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20B620C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20B6218;
            L_20B6218:
            if (x1 != 1) {
                x19 = x0;
                goto L_20B6254;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) == 0) goto L_20B61F0;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_20B6254:
            x20 = 0;
            goto L_20B6260;
            L_20B6260:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20B6280;
            _Unwind_Resume(x19);
            L_20B6280:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20B628C Offset: 0x20B628C
        public HudScreen get_Hud()
        {
            return this.hud;
        }

        // RVA: 0x20B6294 Offset: 0x20B6294
        private void set_Hud(HudScreen value)
        {
            this.hud = value;
            IL2CPP_WRITE_BARRIER((this + 0x100), value); // tail call
            return;
        }

        // RVA: 0x20B62A4 Offset: 0x20B62A4
        public void .ctor()
        {
            if ((*(0x3B0B9CD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<TurretComponent>));
                goto L_20B62E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<TurretComponent>));
            *(0x3B0B9CD) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<TurretComponent>));
            L_20B62E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>..ctor()));
                goto L_20B62FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>..ctor()));
            L_20B62FC:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }

        // RVA: 0x20B6310 Offset: 0x20B6310
        private bool <OnRefreshing>b__16_0(TurretComponent e)
        {
            return Pixelfactor.IP.UI.TurretGridUI.ShouldShowComponent(this, e); // tail call
        }
    }
}
