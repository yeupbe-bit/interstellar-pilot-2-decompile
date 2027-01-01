// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1491
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class ModdedUnitSeeder : MonoBehaviour
    {
        // ---- Fields ----
        private const float MaxEquipmentcargoCapacityMultiplier = 0.5;
        private static List<ComponentClass> componentClassCache; // 0x0
        public ModdedUnitSeederSettings ModdedUnitSettings; // 0x18
        public bool IncludePlayerShips; // 0x20

        // ---- Methods ----

        // RVA: 0x1FF87F0 Offset: 0x1FF87F0
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3DE) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x22 = 0x3b0b000;
                goto L_1FF88E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot mod units. Need Engine CompatibleComponentCacher" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Seeding modded units..." /* string literal */);
            *(0x3B0B3DE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x22 = 0x3b0b000;
            L_1FF88E8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF8908;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF8908:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF8940;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding modded units..." /* string literal */);
                goto L_1FF892C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding modded units..." /* string literal */);
            L_1FF892C:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF8940:
            if (world == 0) goto L_1FF8D40;
            if (MEM64(world + 0x70) == 0) goto L_1FF8D40;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF8D40;
            this.ModdedUnitSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x58);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x58));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FF8980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = (this + 0x18);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FF8980:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1FF89A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1FF89A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FF89B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FF89B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF8D40;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E8);
                goto L_1FF89DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E8);
            L_1FF89DC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FF8DCC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FF8A00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FF8A00:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1FF8A1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1FF8A1C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FF8A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FF8A30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF8D40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FF8D40;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            f8 = ?;
            x0 = t3;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1FF8A9C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FF8CD8;
            }
            if (MEM64(x20) == 0) {
                x0 = t4;
                goto L_1FF8D30;
            }
            if (MEM8(MEM64(x20) + 0x19) == 0) {
                x0 = t4;
                goto L_1FF8B94;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_1FF8D38;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x21, 1);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FF8B94;
            }
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1FF8AF4:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FF8B70;
            }
            if (x22 == 0) {
                x0 = t7;
                goto L_1FF8C6C;
            }
            t8 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x22);
            if ((t8 & 1) == 0) goto L_1FF8B24;
            if (this.IncludePlayerShips == 0) {
                x0 = t8;
                goto L_1FF8AF4;
            }
            L_1FF8B24:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = MEM64(x20);
                goto L_1FF8B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = MEM64(x20);
            L_1FF8B38:
            t9 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModUnitRandomly(x22, x23);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1FF8AF4;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = MEM64(x20);
                goto L_1FF8B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = MEM64(x20);
            L_1FF8B5C:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnitAndChangeEquipment(x23, x22, x2);
            goto L_1FF8AF4;
            L_1FF8B70:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x22 = 0;
                goto L_1FF8D44;
            }
            if (6 == 6) {
                x22 = 0;
                goto L_1FF8B94;
            }
            if (6 != 0) goto L_1FF8CD8;
            x22 = 0;
            L_1FF8B94:
            if (MEM64(x20) == 0) goto L_1FF8D34;
            if (MEM8(MEM64(x20) + 0x18) == 0) goto L_1FF8A9C;
            if (x21 == 0) goto L_1FF8D3C;
            t10 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x21, 2);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FF8A9C;
            }
            t11 = System.Collections.Generic.HashSet<object>.GetEnumerator(t10);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t11;
            L_1FF8BD8:
            t12 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1FF8C54;
            }
            if (x21 == 0) {
                x0 = t12;
                goto L_1FF8C74;
            }
            t13 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x21);
            if ((t13 & 1) == 0) goto L_1FF8C08;
            if (this.IncludePlayerShips == 0) {
                x0 = t13;
                goto L_1FF8BD8;
            }
            L_1FF8C08:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1FF8C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(x20);
            L_1FF8C1C:
            t14 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModUnitRandomly(x21, x22);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1FF8BD8;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1FF8C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(x20);
            L_1FF8C40:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnitAndChangeEquipment(x22, x21, x2);
            goto L_1FF8BD8;
            L_1FF8C54:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_1FF8A9C;
            }
            x21 = 0;
            goto L_1FF8D4C;
            L_1FF8C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8D30;
            L_1FF8C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8D30;
            L_1FF8CD8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            goto L_1FF8DF8;
            L_1FF8D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF8D34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF8D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF8D3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF8D40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF8D44:
            il2cpp_helper_0xAF5570(x22);
            L_1FF8D4C:
            il2cpp_helper_0xAF5570(x21);
            goto L_1FF8D9C;
            L_1FF8D9C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF8E1C;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t15) != 0) {
                x20 = MEM64(t15);
                goto L_1FF8E24;
            }
            L_1FF8DCC:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot mod units. Need Engine CompatibleComponentCacher" /* string literal */);
                goto L_1FF8DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot mod units. Need Engine CompatibleComponentCacher" /* string literal */);
            L_1FF8DEC:
            UnityEngine.Debug.LogError(MEM64(x19));
            L_1FF8DF8:
            return;
            L_1FF8E1C:
            x20 = 0;
            goto L_1FF8E30;
            L_1FF8E24:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1FF8E30:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1FF8E48;
            _Unwind_Resume(x19);
            L_1FF8E48:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFB718 Offset: 0x1FFB718
        public static void ModUnitAndChangeEquipment(ModdedUnitSeederSettings settings, Unit unit, float maxEquipmentCargoUsage = 0.5)
        {
            if ((*(0x3B0B3DF) & 1) != 0) {
                f8 = f0;
                x0 = settings;
                x1 = unit;
                x19 = unit;
                x2 = maxEquipmentCargoUsage;
                x20 = settings;
                goto L_1FFB750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            *(0x3B0B3DF) = 1;
            f8 = f0;
            L_1FFB750:
            if (unit == 0) goto L_1FFB7AC;
            if (MEM64(unit + 0x88) == 0) goto L_1FFB7AC;
            if (MEM64(MEM64(unit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xC8);
                goto L_1FFB7AC;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.RemoveAllEquipment(MEM64(MEM64(unit + 0x88) + 0xC8));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder) + 0xE0) != 0) goto L_1FFB784;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FFB784:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnit(unit, settings);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.AddUnitEquipment(unit, settings, x2); // tail call
            return;
            L_1FFB7AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFB7B0 Offset: 0x1FFB7B0
        public static void AddUnitEquipment(Unit unit, ModdedUnitSeederSettings settings, float maxEquipmentUsage = 0.5)
        {
            if ((*(0x3B0B3E0) & 1) != 0) {
                f8 = f0;
                x0 = unit;
                x1 = settings;
                x19 = settings;
                x2 = maxEquipmentUsage;
                x20 = unit;
                goto L_1FFB880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoBayItems>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0B3E0) = 1;
            f8 = f0;
            L_1FFB880:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_1FFBC34;
            if (MEM64(unit + 0x88) == 0) goto L_1FFBC34;
            if (MEM64(MEM64(unit + 0x88) + 0xB8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xB8);
                goto L_1FFBC34;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0xB8));
            local_40 = local_8;
            local_50 = local_18;
            f10 = ?;
            f11 = ?;
            f12 = ?;
            f13 = ?;
            x0 = t1;
            x21 = &slot(typeof(System.Math));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            x24 = 0x3b06000;
            x26 = -0x80000000;
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = 0x7ff0000000000000;
            L_1FFB900:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFBBA0;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1FFBC18;
            }
            if (MEM64(local_18 + 0x38) == 0) goto L_1FFB948;
            if (MEM8(MEM64(MEM64(local_18 + 0x38)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x10 = MEM64(MEM64(local_18 + 0x38));
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x8 = MEM64(local_18 + 0x38);
                x9 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                goto L_1FFB950;
            }
            L_1FFB948:
            x22 = 0;
            goto L_1FFB964;
            L_1FFB950:
            x22 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_1FFB964:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FFB974;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FFB974:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FFB900;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1FFBC1C;
            }
            if (MEM64(x22 + 0x88) == 0) {
                x0 = MEM64(x22 + 0x88);
                goto L_1FFBC20;
            }
            t4 = UnityEngine.Component.GetComponent<object>(MEM64(x22 + 0x88));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t4;
                goto L_1FFB9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t4;
            L_1FFB9B8:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FFB900;
            }
            if (x22 == 0) {
                x0 = t5;
                goto L_1FFBC24;
            }
            if (MEM64(x22 + 0x18) == 0) {
                x0 = MEM64(x22 + 0x18);
                goto L_1FFBC28;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x22 + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1FFB9FC:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FFBB1C;
            }
            if (x22 == 0) {
                x0 = t7;
                goto L_1FFB9FC;
            }
            if (settings == 0) {
                x0 = t7;
                goto L_1FFBB44;
            }
            t8 = UnityEngine.Random.Range(0, x1);
            if (MEM8(x24 + 0xC10) != 0) {
                f9 = t8;
                x25 = MEM32(x22 + 0x18);
                goto L_1FFBA40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xC10) = x29;
            f9 = t8;
            x25 = MEM32(x22 + 0x18);
            L_1FFBA40:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FFBA50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FFBA50:
            t9 = modf((sp + 8));
            if ((f9 * (float)(x25)) >= 0) {
                f9 = ((int)((f9 * (float)(x25))));
                x0 = t9;
                goto L_1FFBA88;
            }
            if (f0 != f10) {
                f9 = ((int)((f9 * (float)(x25))));
                x0 = t9;
                goto L_1FFBAA8;
            }
            f0 = local_8;
            f1 = (local_8 + f11);
            x0 = t9;
            x8 = ((int)(local_8));
            goto L_1FFBA9C;
            L_1FFBA88:
            if (f0 != f12) goto L_1FFBAB4;
            f0 = local_8;
            f1 = (local_8 + f13);
            x8 = ((int)(local_8));
            L_1FFBA9C:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1FFBABC;
            L_1FFBAA8:
            f0 = ((int)((f9 + f10)));
            goto L_1FFBABC;
            L_1FFBAB4:
            f0 = ((int)((f9 + f12)));
            L_1FFBABC:
            if (MEM64(unit + 0x88) == 0) goto L_1FFBB4C;
            if (MEM64(MEM64(unit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xC8);
                goto L_1FFBB3C;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(MEM64(MEM64(unit + 0x88) + 0xC8), MEM64(x22 + 0x10), 0);
            if ((t10 < (f0 == x28 ? x26 : ((int)(f0))) ? t10 : (f0 == x28 ? x26 : ((int)(f0)))) < 1) {
                x0 = t10;
                x2 = (t10 < (f0 == x28 ? x26 : ((int)(f0))) ? t10 : (f0 == x28 ? x26 : ((int)(f0))));
                goto L_1FFB9FC;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t10;
                x2 = (t10 < (f0 == x28 ? x26 : ((int)(f0))) ? t10 : (f0 == x28 ? x26 : ((int)(f0))));
                goto L_1FFBB54;
            }
            if (MEM64(MEM64(unit + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xC8);
                x2 = (t10 < (f0 == x28 ? x26 : ((int)(f0))) ? t10 : (f0 == x28 ? x26 : ((int)(f0))));
                goto L_1FFBB5C;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(MEM64(MEM64(unit + 0x88) + 0xC8), MEM64(x22 + 0x10), (t10 < (f0 == x28 ? x26 : ((int)(f0))) ? t10 : (f0 == x28 ? x26 : ((int)(f0)))));
            x0 = t11;
            goto L_1FFB9FC;
            L_1FFBB1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x22 = 0;
                goto L_1FFB900;
            }
            x22 = 0;
            goto L_1FFBC2C;
            L_1FFBB3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFBC18;
            L_1FFBB44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFBC18;
            L_1FFBB4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFBC18;
            L_1FFBB54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFBC18;
            L_1FFBB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFBC18;
            L_1FFBBA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FFBBB4:
            return;
            L_1FFBC18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFBC1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFBC20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFBC24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFBC28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFBC2C:
            il2cpp_helper_0xAF5570(x22);
            L_1FFBC34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFBC78;
            L_1FFBC78:
            if (x1 != 1) goto L_1FFBCAC;
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t12) == 0) goto L_1FFBBB4;
            il2cpp_helper_0xAF5570(MEM64(t12));
            L_1FFBCAC:
            x19 = 0;
            x20 = x0;
            goto L_1FFBCBC;
            L_1FFBCBC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FFBCDC;
            _Unwind_Resume(x20);
            L_1FFBCDC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF47CC Offset: 0x1FF47CC
        public static void ModUnit(Unit unit, ModdedUnitSeederSettings settings)
        {
            if ((*(0x3B0B3E1) & 1) != 0) {
                x0 = unit;
                x1 = settings;
                x19 = settings;
                x20 = unit;
                goto L_1FF4838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            *(0x3B0B3E1) = 1;
            L_1FF4838:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1FF490C;
            if (MEM64(unit + 0x88) == 0) goto L_1FF490C;
            if (MEM64(MEM64(unit + 0x88) + 0xB8) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xB8);
                goto L_1FF490C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0xB8));
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FF4880:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FF48E4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_1FF48A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = 0x3b0b000;
            L_1FF48A4:
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModComponentBayRandomly(x21, settings);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF4880;
            }
            if (settings == 0) {
                x0 = t3;
                goto L_1FF4908;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x25 = MEM8(settings + 0x35);
                goto L_1FF48CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x25 = MEM8(settings + 0x35);
            L_1FF48CC:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnitBaySimple(unit, x21, (x25 != 0 ? 1 : 0));
            goto L_1FF4880;
            L_1FF48E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FF48F0:
            return;
            L_1FF4908:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF490C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF4920;
            L_1FF4920:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF4954;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1FF48F0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FF4954:
            x20 = 0;
            goto L_1FF4960;
            L_1FF4960:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FF4978;
            _Unwind_Resume(x19);
            L_1FF4978:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFBD64 Offset: 0x1FFBD64
        public static void ModUnitBaySimple(Unit unit, ComponentBay componentBay, bool allowDowngrade)
        {
            if ((*(0x3B0B3E2) & 1) != 0) {
                x1 = componentBay;
                x19 = unit;
                x2 = allowDowngrade;
                x20 = componentBay;
                x21 = allowDowngrade;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFBDC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ComponentClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            *(0x3B0B3E2) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFBDC8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FFBDD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FFBDD8:
            if (*(0x3B067FB) != 0) goto L_1FFBDF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFBDF8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FFBE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FFBE0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFBEF0;
            if (unit == 0) goto L_1FFBEF0;
            if (componentBay == 0) goto L_1FFBEF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E8);
                goto L_1FFBEF0;
            }
            t1 = Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher.GetUnitBayComponents(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E8), MEM64(unit + 0xE0), MEM32(componentBay + 0x2C));
            if (t1 == 0) goto L_1FFBEE0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder) + 0xE0) != 0) {
                x22 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                goto L_1FFBE58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            x22 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FFBE58:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.PopulateComponentClassCache(unit, componentBay, x22, (allowDowngrade & 1), 0);
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = MEM64(x23);
                goto L_1FFBEF0;
            }
            if (MEM32(MEM64(MEM64(MEM64(x23) + 0xB8)) + 0x18) < 1) goto L_1FFBEE0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ComponentClass>()));
                goto L_1FFBEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ComponentClass>()));
            L_1FFBEA4:
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(x0 + 0xB8)));
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(componentBay, t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FFBEF0;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeFull(t3);
            if (MEM64(unit + 0x88) == 0) goto L_1FFBEF0;
            MEM8(MEM64(unit + 0x88) + 0xA0) = 1;
            L_1FFBEE0:
            return;
            L_1FFBEF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFC370 Offset: 0x1FFC370
        public static ComponentBase ModUnitBayForFaction(Unit unit, ComponentBay componentBay, bool allowDowngrade, Faction faction, int availableCredits)
        {
            if ((*(0x3B0B3E3) & 1) != 0) {
                x1 = componentBay;
                x19 = unit;
                x2 = allowDowngrade;
                x20 = componentBay;
                x21 = faction;
                x22 = allowDowngrade;
                x23 = availableCredits;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = faction;
                x4 = availableCredits;
                goto L_1FFC3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ComponentClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B3E3) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFC3F0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FFC400;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FFC400:
            if (*(0x3B067FB) != 0) goto L_1FFC420;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FFC420:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FFC434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FFC434:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FFC578;
            if (unit == 0) goto L_1FFC578;
            if (componentBay == 0) goto L_1FFC578;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E8);
                goto L_1FFC578;
            }
            t1 = Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher.GetUnitBayComponents(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E8), MEM64(unit + 0xE0), MEM32(componentBay + 0x2C));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FFC560;
            }
            local_18 = 0;
            System.Nullable<int>.ctor((sp + 0x18), availableCredits);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder) + 0xE0) != 0) {
                x24 = t1;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                goto L_1FFC49C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            x24 = t1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FFC49C:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.PopulateComponentClassCache(unit, componentBay, x24, (allowDowngrade & 1), 0);
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) {
                x0 = MEM64(x25);
                goto L_1FFC578;
            }
            if (MEM32(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x18) < 1) goto L_1FFC55C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x22 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ComponentClass>()));
                goto L_1FFC4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x22 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ComponentClass>()));
            L_1FFC4E8:
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(x0 + 0xB8)));
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.GetUpgradeCost(t2, componentBay, t2);
            if (faction == 0) {
                x0 = t3;
                goto L_1FFC578;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(faction, (-t3), 3, 0, unit, 0, 0, 0);
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(componentBay, t2);
            if (MEM64(unit + 0x88) == 0) {
                x0 = t4;
                goto L_1FFC578;
            }
            MEM8(MEM64(unit + 0x88) + 0xA0) = 1;
            x0 = t4;
            goto L_1FFC560;
            L_1FFC55C:
            x0 = 0;
            L_1FFC560:
            return x0;
            L_1FFC578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFBCE8 Offset: 0x1FFBCE8
        private static bool ShouldModComponentBayRandomly(ComponentBay bay, ModdedUnitSeederSettings settings)
        {
            if (settings == 0) {
                x0 = bay;
                x1 = settings;
                goto L_1FFBD60;
            }
            if (MEM8(settings + 0x34) == 0) goto L_1FFBD04;
            if (bay != 0) goto L_1FFBD24;
            goto L_1FFBD60;
            L_1FFBD04:
            if (bay == 0) goto L_1FFBD60;
            if (MEM64(bay + 0x18) == 0) goto L_1FFBD60;
            if (MEM32(MEM64(bay + 0x18) + 0x20) != 2) goto L_1FFBD24;
            x0 = 0;
            goto L_1FFBD54;
            L_1FFBD24:
            if (MEM64(x0 + 0x18) == 0) goto L_1FFBD60;
            t1 = UnityEngine.Random.get_value();
            x0 = (t1 < 0 ? 1 : 0);
            L_1FFBD54:
            return x0;
            L_1FFBD60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFBEF4 Offset: 0x1FFBEF4
        private static void PopulateComponentClassCache(Unit unit, ComponentBay componentBay, BayCompatibleComponents compatibleComponents, bool allowDowngrade, Nullable<int> availableCredits)
        {
            local_38 = availableCredits;
            if ((*(0x3B0B3E4) & 1) != 0) {
                x1 = componentBay;
                x19 = allowDowngrade;
                x2 = compatibleComponents;
                x20 = componentBay;
                x21 = unit;
                x22 = compatibleComponents;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                x3 = allowDowngrade;
                x4 = availableCredits;
                goto L_1FFBFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            *(0x3B0B3E4) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FFBFC4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_1c = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FFBFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FFBFE4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FFC2A8;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1FFC014;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1FFC014:
            if (compatibleComponents == 0) goto L_1FFC2A8;
            if (MEM64(compatibleComponents + 0x10) == 0) {
                x0 = MEM64(compatibleComponents + 0x10);
                goto L_1FFC2A8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(compatibleComponents + 0x10));
            local_20 = local_0;
            local_30 = local_10;
            x0 = t1;
            x24 = &slot(methodof(System.Nullable<int>.get_Value()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            L_1FFC06C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFC268;
            }
            if (componentBay == 0) {
                x0 = t2;
                goto L_1FFC29C;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_InstalledComponentClass(componentBay);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = t3;
                goto L_1FFC0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = t3;
            L_1FFC0A4:
            t4 = UnityEngine.Object.op_Inequality(compatibleComponents, x23);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FFC06C;
            }
            if ((allowDowngrade & 1) != 0) goto L_1FFC0EC;
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_InstalledComponentClass(componentBay);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t5;
                goto L_1FFC0DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t5;
            L_1FFC0DC:
            t6 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.IsDowngrade(x23, compatibleComponents);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_1FFC06C;
            }
            L_1FFC0EC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FFC0FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FFC0FC:
            t7 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.IsUpgradeSingleMissileWeapon(componentBay, compatibleComponents);
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_1FFC06C;
            }
            if (compatibleComponents == 0) {
                x0 = t7;
                goto L_1FFC13C;
            }
            if (MEM8(MEM64(compatibleComponents) + 0x12C) < MEM8(MEM64(x28) + 0x12C)) {
                x0 = t7;
                goto L_1FFC13C;
            }
            if (MEM64((MEM64(MEM64(compatibleComponents) + 0xC8) + MEM8(MEM64(x28) + 0x12C)) - 0x8) == MEM64(x28)) {
                x0 = t7;
                goto L_1FFC1FC;
            }
            x0 = t7;
            L_1FFC13C:
            if (availableCredits == 0) goto L_1FFC17C;
            t8 = System.Nullable<int>.get_Value((sp + 0x38));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x23 = t8;
                goto L_1FFC164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t8;
            L_1FFC164:
            t9 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.CanAffordUpgrade(x0, componentBay, compatibleComponents, x23, (sp + 0x1c));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1FFC06C;
            }
            L_1FFC17C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FFC190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FFC190:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FFC2A0;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FFC2A4;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x9 = local_b0;
                goto L_1FFC1E4;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = compatibleComponents;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), compatibleComponents);
            goto L_1FFC06C;
            L_1FFC1E4:
            System.Collections.Generic.List<object>.AddWithResize(x0, compatibleComponents);
            goto L_1FFC06C;
            L_1FFC1FC:
            if (unit == 0) goto L_1FFC2AC;
            t10 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t10 != 2) goto L_1FFC21C;
            if (MEM8(compatibleComponents + 0x9C) != 0) {
                x0 = t10;
                goto L_1FFC06C;
            }
            L_1FFC21C:
            if (MEM8(compatibleComponents + 0x88) == 0) {
                x0 = MEM64(x25);
                x8 = MEM32(MEM64(x25) + 0xE0);
                goto L_1FFC24C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FFC234;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FFC234:
            t11 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.CanAddPointDefenceTurret(unit, componentBay, compatibleComponents);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1FFC06C;
            }
            x0 = t11;
            goto L_1FFC13C;
            L_1FFC24C:
            if (x8 != 0) goto L_1FFC254;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FFC254:
            t12 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.MustAddPointDefenceTurret(unit, componentBay, x2);
            if ((t12 & 1) != 0) {
                x0 = t12;
                goto L_1FFC06C;
            }
            x0 = t12;
            goto L_1FFC13C;
            L_1FFC268:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FFC27C:
            return;
            L_1FFC29C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFC2A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFC2A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFC2A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFC2AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFC2FC;
            L_1FFC2FC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FFC338;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_1FFC27C;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x19 = x0;
            L_1FFC338:
            x20 = 0;
            goto L_1FFC344;
            L_1FFC344:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FFC364;
            _Unwind_Resume(x19);
            L_1FFC364:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFCC18 Offset: 0x1FFCC18
        public static bool CanAffordUpgrade(Unit unit, ComponentBay componentBay, ComponentClass componentClass, int availableCredits, out int upgradeCost)
        {
            if ((*(0x3B0B3E5) & 1) != 0) {
                x1 = componentBay;
                x19 = upgradeCost;
                x2 = componentClass;
                x20 = availableCredits;
                x21 = componentClass;
                x22 = componentBay;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                x3 = availableCredits;
                x4 = upgradeCost;
                goto L_1FFCC60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            *(0x3B0B3E5) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FFCC60:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FFCC70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FFCC70:
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.GetUpgradeCost(x0, componentBay, componentClass);
            MEM32(upgradeCost) = t1;
            return (t1 < availableCredits ? 1 : 0);
        }

        // RVA: 0x1FFC57C Offset: 0x1FFC57C
        public static int GetUpgradeCost(Unit unit, ComponentBay componentBay, ComponentClass componentClass)
        {
            if ((*(0x3B0B3E6) & 1) != 0) {
                x1 = componentBay;
                x19 = componentBay;
                x2 = componentClass;
                x20 = componentClass;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FFC5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3E6) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FFC5C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FFC5D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FFC5D4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1FFC5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1FFC5F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FFC608;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FFC608:
            t1 = Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentClassBuyCost(MEM64(MEM64(x0 + 0xB8) + 0x10), componentClass, 0, 0);
            if (componentBay == 0) {
                x0 = t1;
                goto L_1FFC6D0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(componentBay + 0x38);
                goto L_1FFC648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(componentBay + 0x38);
            L_1FFC648:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FFC6BC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FFC66C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FFC66C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1FFC688;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1FFC688:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FFC69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FFC69C:
            t3 = Pixelfactor.IP.Engine.ComponentTradeHelper.GetComponentBuyCost(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(componentBay + 0x38), 0, 0);
            x20 = (x20 - t3);
            L_1FFC6BC:
            return x20;
            L_1FFC6D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFCB38 Offset: 0x1FFCB38
        private static bool MustAddPointDefenceTurret(Unit unit, ComponentBay componentBay, TurretClass turretClass)
        {
            if ((*(0x3B0B3E7) & 1) != 0) {
                x0 = unit;
                x1 = componentBay;
                x19 = unit;
                x2 = turretClass;
                x20 = componentBay;
                goto L_1FFCB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3E7) = 1;
            L_1FFCB68:
            if (unit == 0) goto L_1FFCC14;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 2) goto L_1FFCBFC;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1FFCC14;
            }
            if (componentBay == 0) {
                x0 = t1;
                goto L_1FFCC14;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetCompatibleHullType(componentBay, MEM32(MEM64(unit + 0xE0) + 0x9C));
            if (t2 < 4) goto L_1FFCBFC;
            if (MEM32(componentBay + 0x54) < 0x43b40000) goto L_1FFCBFC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(componentBay + 0x38);
                goto L_1FFCBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(componentBay + 0x38);
            L_1FFCBD4:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FFCBFC;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t3;
                goto L_1FFCC14;
            }
            if (MEM32(MEM64(unit + 0x88) + 0x40) <= 0) goto L_1FFCC0C;
            L_1FFCBFC:
            x0 = 0;
            L_1FFCC00:
            return x0;
            L_1FFCC0C:
            x0 = 1;
            goto L_1FFCC00;
            L_1FFCC14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFCA40 Offset: 0x1FFCA40
        private static bool CanAddPointDefenceTurret(Unit unit, ComponentBay componentBay, TurretClass turretClass)
        {
            if ((*(0x3B0B3E8) & 1) != 0) {
                x0 = unit;
                x1 = componentBay;
                x19 = unit;
                x2 = turretClass;
                x20 = componentBay;
                goto L_1FFCA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3E8) = 1;
            L_1FFCA7C:
            if (unit == 0) goto L_1FFCB34;
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x178))(unit, MEM64(MEM64(unit) + 0x180), x2, x3, x4, x5, x6, x7);
            if (componentBay == 0) {
                x0 = t1;
                goto L_1FFCB34;
            }
            if ((t1 & 1) == 0) goto L_1FFCAB0;
            if (MEM32(componentBay + 0x54) >= 0) goto L_1FFCAC4;
            goto L_1FFCB24;
            L_1FFCAB0:
            if (MEM32(componentBay + 0x54) >= 0) goto L_1FFCAC4;
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetIsRearFacingOnly(componentBay);
            if ((t2 & 1) == 0) goto L_1FFCB24;
            L_1FFCAC4:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1FFCAE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1FFCAE0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FFCB1C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder) + 0xE0) != 0) {
                x19 = MEM64(unit + 0x88);
                goto L_1FFCB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            x19 = MEM64(unit + 0x88);
            L_1FFCB10:
            t4 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.NewPointDefenceTurretSatisfiesCount(x19, x1, x2);
            if ((t4 & 1) == 0) goto L_1FFCB24;
            L_1FFCB1C:
            x0 = 1;
            goto L_1FFCB28;
            L_1FFCB24:
            x0 = 0;
            L_1FFCB28:
            return x0;
            L_1FFCB34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFCCA0 Offset: 0x1FFCCA0
        private static bool NewPointDefenceTurretSatisfiesCount(UnitComponentHolder unitComponents, ComponentBay componentBay, TurretClass turretClass)
        {
            if ((*(0x3B0B3E9) & 1) != 0) {
                x0 = unitComponents;
                x1 = componentBay;
                x19 = unitComponents;
                x2 = turretClass;
                goto L_1FFCD14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B3E9) = 1;
            L_1FFCD14:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unitComponents == 0) goto L_1FFCE68;
            if (MEM64(unitComponents + 0xB8) == 0) {
                x0 = MEM64(unitComponents + 0xB8);
                goto L_1FFCE68;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(unitComponents + 0xB8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x22 = 0;
            x23 = 0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent));
            L_1FFCD74:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFCDE8;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1FFCE60;
            }
            if (MEM64(local_18 + 0x18) == 0) {
                x0 = t2;
                goto L_1FFCE64;
            }
            if (MEM64(local_18 + 0x38) == 0) {
                x0 = t2;
                x22 = (MEM32(MEM64(local_18 + 0x18) + 0x20) == 6 ? (x22 + 1) : x22);
                goto L_1FFCD74;
            }
            if (MEM8(MEM64(MEM64(local_18 + 0x38)) + 0x12C) < MEM8(MEM64(x25) + 0x12C)) {
                x0 = t2;
                x22 = (MEM32(MEM64(local_18 + 0x18) + 0x20) == 6 ? (x22 + 1) : x22);
                goto L_1FFCD74;
            }
            if (MEM64((MEM64(MEM64(MEM64(local_18 + 0x38)) + 0xC8) + MEM8(MEM64(x25) + 0x12C)) - 0x8) != MEM64(x25)) {
                x0 = t2;
                x22 = (MEM32(MEM64(local_18 + 0x18) + 0x20) == 6 ? (x22 + 1) : x22);
                goto L_1FFCD74;
            }
            if (MEM64(MEM64(local_18 + 0x38) + 0x78) == 0) {
                x0 = t2;
                x22 = (MEM32(MEM64(local_18 + 0x18) + 0x20) == 6 ? (x22 + 1) : x22);
                goto L_1FFCE6C;
            }
            x0 = t2;
            x22 = (MEM32(MEM64(local_18 + 0x18) + 0x20) == 6 ? (x22 + 1) : x22);
            x23 = (x23 + MEM8(MEM64(MEM64(local_18 + 0x38) + 0x78) + 0x88));
            goto L_1FFCD74;
            L_1FFCDE8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FFCDF4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(unitComponents + 0x188);
                goto L_1FFCE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(unitComponents + 0x188);
            L_1FFCE08:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsStation(x19);
            if (x22 <= 1) goto L_1FFCE44;
            x0 = (((float)(x23) / (float)(x22)) < 0 ? 1 : 0);
            goto L_1FFCE48;
            L_1FFCE44:
            x0 = 0;
            L_1FFCE48:
            return x0;
            L_1FFCE60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFCE64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFCE68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFCE6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFCE7C;
            L_1FFCE7C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FFCEB8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1FFCDF4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1FFCEB8:
            x21 = 0;
            goto L_1FFCEC4;
            L_1FFCEC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FFCEE4;
            _Unwind_Resume(x20);
            L_1FFCEE4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFCEF0 Offset: 0x1FFCEF0
        private static bool IsComponentClassMissileLauncher(ComponentClass componentClass)
        {
            if ((*(0x3B0B3EA) & 1) != 0) {
                x0 = componentClass;
                x19 = componentClass;
                goto L_1FFCF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            *(0x3B0B3EA) = 1;
            L_1FFCF1C:
            if (componentClass == 0) goto L_1FFCF74;
            if (MEM8(MEM64(componentClass) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                goto L_1FFCF6C;
            }
            if (MEM64((MEM64(MEM64(componentClass) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                goto L_1FFCF6C;
            }
            return (MEM32(componentClass + 0x110) == 3 ? 1 : 0);
            L_1FFCF6C:
            il2cpp_helper_0xB0EE7C(componentClass);
            L_1FFCF74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFC958 Offset: 0x1FFC958
        private static bool IsUpgradeSingleMissileWeapon(ComponentBay componentBay, ComponentClass componentClass)
        {
            if ((*(0x3B0B3EB) & 1) != 0) {
                x1 = componentClass;
                x19 = componentBay;
                x20 = componentClass;
                goto L_1FFC994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            *(0x3B0B3EB) = 1;
            L_1FFC994:
            if (componentClass == 0) goto L_1FFCA24;
            if (MEM8(MEM64(componentClass) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) goto L_1FFCA24;
            if (MEM64((MEM64(MEM64(componentClass) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass)) goto L_1FFCA24;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                goto L_1FFC9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FFC9E4:
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.IsComponentClassMissileLauncher(componentClass);
            if ((t1 & 1) == 0) goto L_1FFCA24;
            if (componentBay == 0) {
                x0 = t1;
                goto L_1FFCA3C;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_Unit(componentBay);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_1FFCA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_1FFCA18:
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.UnitHasNonMissileLaserOrProjectileWeapons(x19);
            if ((t3 & 1) == 0) goto L_1FFCA34;
            L_1FFCA24:
            x0 = 0;
            L_1FFCA28:
            return x0;
            L_1FFCA34:
            x0 = 1;
            goto L_1FFCA28;
            L_1FFCA3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFCF78 Offset: 0x1FFCF78
        private static bool UnitHasNonMissileLaserOrProjectileWeapons(Unit unit)
        {
            if ((*(0x3B0B3EC) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1FFCFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass));
            *(0x3B0B3EC) = 1;
            L_1FFCFF4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_1FFD13C;
            if (MEM64(unit + 0x88) == 0) goto L_1FFD13C;
            if (MEM64(MEM64(unit + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x178);
                goto L_1FFD13C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass));
            L_1FFD05C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFD100;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1FFD134;
            }
            if (MEM64(local_18 + 0x78) == 0) {
                x0 = t2;
                goto L_1FFD05C;
            }
            if (MEM8(MEM64(MEM64(local_18 + 0x78)) + 0x12C) < MEM8(MEM64(x21) + 0x12C)) {
                x0 = t2;
                x10 = MEM8(MEM64(MEM64(local_18 + 0x78)) + 0x12C);
                x8 = MEM64(local_18 + 0x78);
                x9 = MEM64(MEM64(local_18 + 0x78));
                goto L_1FFD0C8;
            }
            if (MEM64((MEM64(MEM64(MEM64(local_18 + 0x78)) + 0xC8) + MEM8(MEM64(x21) + 0x12C)) - 0x8) != MEM64(x21)) {
                x0 = t2;
                x10 = MEM8(MEM64(MEM64(local_18 + 0x78)) + 0x12C);
                x8 = MEM64(local_18 + 0x78);
                x9 = MEM64(MEM64(local_18 + 0x78));
                goto L_1FFD0C8;
            }
            if (MEM8(MEM64(MEM64(local_18 + 0x78)) + 0x12C) < MEM8(MEM64(x23) + 0x12C)) {
                x0 = t2;
                goto L_1FFD0F4;
            }
            if (MEM64((MEM64(MEM64(MEM64(local_18 + 0x78)) + 0xC8) + MEM8(MEM64(x23) + 0x12C)) - 0x8) != MEM64(x23)) {
                x0 = t2;
                goto L_1FFD0F4;
            }
            x0 = t2;
            x10 = MEM8(MEM64(MEM64(local_18 + 0x78)) + 0x12C);
            x8 = MEM64(local_18 + 0x78);
            x9 = MEM64(MEM64(local_18 + 0x78));
            L_1FFD0C8:
            if (x10 < MEM8(MEM64(x22) + 0x12C)) goto L_1FFD05C;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(MEM64(x22) + 0x12C)) - 0x8) != MEM64(x22)) goto L_1FFD05C;
            if (MEM32(x8 + 0x110) != 0) goto L_1FFD05C;
            L_1FFD0F4:
            x20 = 1;
            x21 = 6;
            goto L_1FFD108;
            L_1FFD100:
            x20 = 0;
            x21 = 7;
            L_1FFD108:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FFD114:
            return ((x21 == 6 ? 1 : 0) & x20);
            L_1FFD134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x19;
            L_1FFD13C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFD148;
            L_1FFD148:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FFD180;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) != 0) {
                x19 = MEM64(t3);
                goto L_1FFD188;
            }
            x20 = 0;
            x21 = 0;
            goto L_1FFD114;
            L_1FFD180:
            x19 = 0;
            goto L_1FFD194;
            L_1FFD188:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_1FFD194:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_1FFD1AC;
            _Unwind_Resume(x20);
            L_1FFD1AC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFC6D4 Offset: 0x1FFC6D4
        private static bool IsDowngrade(ComponentClass installedComponentClass, ComponentClass componentClass)
        {
            if ((*(0x3B0B3ED) & 1) != 0) {
                x1 = componentClass;
                x19 = installedComponentClass;
                x20 = componentClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FFC740;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass));
            *(0x3B0B3ED) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FFC740:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FFC750;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FFC750:
            t1 = UnityEngine.Object.op_Equality(installedComponentClass, 0);
            if ((t1 & 1) == 0) goto L_1FFC76C;
            x0 = 0;
            goto L_1FFC918;
            L_1FFC76C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FFC77C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FFC77C:
            t2 = UnityEngine.Object.op_Equality(componentClass, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFC798;
            }
            x0 = 1;
            goto L_1FFC918;
            L_1FFC798:
            if (installedComponentClass == 0) goto L_1FFC940;
            if (MEM64(installedComponentClass + 0x38) == 0) goto L_1FFC940;
            if (MEM32(MEM64(installedComponentClass + 0x38) + 0x20) > 8) goto L_1FFC808;
            goto (0x1ffc7c8 + MEM8(0x2b43640[MEM32(MEM64(installedComponentClass + 0x38) + 0x20)])); // indirect jump / switch
            L_1FFC808:
            if (componentClass == 0) goto L_1FFC940;
            x0 = (MEM32(componentClass + 0x34) < MEM32(installedComponentClass + 0x34) ? 1 : 0);
            goto L_1FFC918;
            L_1FFC918:
            return x0;
            L_1FFC940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xB0EE7C(installedComponentClass);
            il2cpp_helper_0xB0EE7C(componentClass);
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FF4740 Offset: 0x1FF4740
        public static bool ShouldModUnitRandomly(Unit unit, ModdedUnitSeederSettings settings)
        {
            if ((*(0x3B0B3EE) & 1) != 0) {
                x1 = settings;
                x19 = settings;
                x20 = unit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                goto L_1FF477C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            *(0x3B0B3EE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_1FF477C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FF478C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FF478C:
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModUnit(unit);
            if ((t1 & 1) == 0) goto L_1FF47B4;
            t2 = UnityEngine.Random.get_value();
            if (settings == 0) goto L_1FF47C8;
            x0 = (t2 < 0 ? 1 : 0);
            goto L_1FF47B8;
            L_1FF47B4:
            x0 = 0;
            L_1FF47B8:
            return x0;
            L_1FF47C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFD1B8 Offset: 0x1FFD1B8
        public static bool ShouldModUnit(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1FFD208;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(unit);
            if ((t1 & 1) != 0) goto L_1FFD1F4;
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 1) goto L_1FFD1FC;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t2;
                goto L_1FFD208;
            }
            if (MEM32(MEM64(unit + 0xE0) + 0xA0) == 0) goto L_1FFD1FC;
            L_1FFD1F4:
            x0 = 0;
            goto L_1FFD200;
            L_1FFD1FC:
            x0 = 1;
            L_1FFD200:
            return x0;
            L_1FFD208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFD20C Offset: 0x1FFD20C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1FFD214 Offset: 0x1FFD214
        private static void .cctor()
        {
            if ((*(0x3B0B3EF) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
                goto L_1FFD25C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            *(0x3B0B3EF) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
            L_1FFD25C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FFD2A8;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder) + 0xB8), x0); // tail call
            return;
            L_1FFD2A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
