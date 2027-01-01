// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9857
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public static class ComponentBayMap
    {
        // ---- Fields ----
        private static readonly Dictionary<ModelUnitClass, List<ModelComponentBayMapItem>> <UnitClassComponentBays>k__BackingField; // 0x0

        // ---- Methods ----

        // RVA: 0x1E50CDC Offset: 0x1E50CDC
        public static Dictionary<ModelUnitClass, List<ModelComponentBayMapItem>> get_UnitClassComponentBays()
        {
            if ((*(0x3B0A3A7) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
                goto L_1E50D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            *(0x3B0A3A7) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            L_1E50D0C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E50D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E50D20:
            return MEM64(MEM64(x0 + 0xB8));
        }

        // RVA: 0x1E50D34 Offset: 0x1E50D34
        private static void .cctor()
        {
            if ((*(0x3B0A3A8) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, List<ModelComponentBayMapItem>>));
                goto L_1E50F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, List<ModelComponentBayMapItem>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, List<ModelComponentBayMapItem>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            IL2CPP_RUNTIME_CLASS_INIT("Top Right Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mine Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Shield Bay" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Front Mining Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rear Left Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Main Mining Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Right Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Left Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mid Mining Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rear Right Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Tractor Beam" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Shield" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Main Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Electronics Bay" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Power Generator" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rear Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rear Upper Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Front Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mine" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Engine" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Top Left Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Capacitor" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Engine Bay" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Passenger Module" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mid Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Countermeasure" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Lower Mid Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Top Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Electronics" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Front Left Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mine Bay" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Passenger Module " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rear Lower Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Front Right Turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Countermeasure Bay" /* string literal */);
            *(0x3B0A3A8) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Dictionary<ModelUnitClass, List<ModelComponentBayMapItem>>));
            L_1E50F50:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            local_90 = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            local_88 = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            local_78 = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            local_a8 = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            local_b0 = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x64, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            local_b8 = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            local_68 = *(0x2B41DF0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Rear Lower Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Lower Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF8);
            local_60 = *(0x2B41DF8);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Rear Upper Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Upper Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            local_48 = *(0x2B41E00);
            MEM64(x0 + 0x10) = *(0x2B41E00);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            local_28 = *(0x2B41DB0);
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E08);
            local_58 = *(0x2B41E08);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f41, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E10);
            local_18 = *(0x2B41E10);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Rear Lower Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Lower Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Rear Upper Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Upper Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E00);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E08);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2328, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Rear Lower Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Lower Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF8);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Rear Upper Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Upper Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E00);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E08);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x1f40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            local_a0 = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Main Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Main Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF8);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E00);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E20);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9470, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Main Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Main Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E28);
            local_20 = *(0x2B41E28);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            local_98 = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9858, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E38);
            local_50 = *(0x2B41E38);
            MEM64(x0 + 0x18) = "Mine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF8);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2af8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E38);
            MEM64(x0 + 0x18) = "Mine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF8);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x2ee0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            local_70 = *(0x2B41DE0);
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E38);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF8);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x32c8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            local_80 = *(0x2B41DD0);
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E48);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3aa2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E48);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x36b0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E48);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3a98, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E48);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E48);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3afc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E50);
            MEM64(x0 + 0x18) = "Front Mining Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Mining Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E58);
            MEM64(x0 + 0x18) = "Mid Mining Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Mining Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E60);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E28);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = "Electronics Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x3e80, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            local_38 = *(0x2B41E68);
            MEM64(x0 + 0x10) = *(0x2B41E68);
            MEM64(x0 + 0x18) = "Mine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF8);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E70);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E08);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x9c40, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E68);
            MEM64(x0 + 0x18) = "Mine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF8);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E00);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E08);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa028, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E40);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E68);
            MEM64(x0 + 0x18) = "Mine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF8);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E00);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E08);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xa02b, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Main Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Main Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Rear Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            local_58 = *(0x2B41DB8);
            local_40 = *(0x2B41DA8);
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Rear Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            local_10 = *(0x2B41E50);
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55fa, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = MEM64(x29);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(x29));
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Main Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Main Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Rear Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Rear Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = MEM64(x29);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(x29));
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Rear Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Rear Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x5622, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DF0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Main Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Main Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Rear Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Rear Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E98);
            local_68 = *(0x2B41E98);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x55f5, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = MEM64(x29);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(x29));
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E38);
            MEM64(x0 + 0x18) = "Mine Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            local_30 = *(0x2B41DA0);
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E98);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA0);
            MEM64(x0 + 0x18) = "Top Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6e2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E38);
            MEM64(x0 + 0x18) = "Mine Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E98);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA0);
            MEM64(x0 + 0x18) = "Top Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6d8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA0);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E38);
            MEM64(x0 + 0x18) = "Mine Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Top Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E98);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA0);
            MEM64(x0 + 0x18) = "Top Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd6dd, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA0);
            MEM64(x0 + 0x18) = "Rear Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Lower Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Lower Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Rear Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61b2, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA0);
            MEM64(x0 + 0x18) = "Rear Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DA8);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Lower Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Lower Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Rear Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61a8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA0);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB8);
            MEM64(x0 + 0x18) = "Lower Mid Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Lower Mid Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E98);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x61ab, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E68);
            MEM64(x0 + 0x18) = "Mine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6590, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E68);
            MEM64(x0 + 0x18) = "Mine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE0);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6978, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E68);
            MEM64(x0 + 0x18) = "Mine" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E80);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E78);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E30);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E90);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E88);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x6d60, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x258, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x258, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x258, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Main Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Main Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x258, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x258, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x258, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x258, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB8);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x258, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EC0);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x258, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x26c, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x26c, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x26c, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Main Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Main Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x26c, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x26c, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x26c, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x26c, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB8);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x26c, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EC0);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x26c, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x271, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x271, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x271, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x271, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x271, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x271, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB8);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x271, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Main Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Main Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x271, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x276, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x276, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x276, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E50);
            MEM64(x0 + 0x18) = "Main Mining Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Main Mining Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x276, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x276, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x276, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x276, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB8);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x276, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EC0);
            MEM64(x0 + 0x18) = "Rear Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x276, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB8);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EC8);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41ED0);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x320, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB8);
            MEM64(x0 + 0x18) = "Mine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EC8);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41ED0);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x334, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x88b8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x88b8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x88b8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x88b8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB8);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x88b8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x88b8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x88b8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x88b8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x88b8, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x8ca0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x8ca0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DE8);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x8ca0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E18);
            MEM64(x0 + 0x18) = local_b0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), local_b0);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x8ca0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x8ca0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB8);
            MEM64(x0 + 0x18) = "Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x8ca0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E10);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x8ca0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA8);
            MEM64(x0 + 0x18) = "Shield Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x8ca0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0x8ca0, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E38);
            MEM64(x0 + 0x18) = "Mine Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41ED0);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EA8);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EB0);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E98);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41ED8);
            MEM64(x0 + 0x18) = "Rear Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EE0);
            MEM64(x0 + 0x18) = "Rear Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8d1, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E38);
            MEM64(x0 + 0x18) = "Mine Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41ED0);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E98);
            MEM64(x0 + 0x18) = "Electronics" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Electronics" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41ED8);
            MEM64(x0 + 0x18) = "Rear Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41EE0);
            MEM64(x0 + 0x18) = "Rear Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Rear Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cc, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D80);
            MEM64(x0 + 0x18) = "Capacitor" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Capacitor" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D88);
            MEM64(x0 + 0x18) = "Countermeasure" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Countermeasure" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D90);
            MEM64(x0 + 0x18) = "Engine Bay" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Engine Bay" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41D98);
            MEM64(x0 + 0x18) = "Front Left Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Left Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DB0);
            MEM64(x0 + 0x18) = "Front Right Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Front Right Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41E38);
            MEM64(x0 + 0x18) = "Mine Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Mine Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41ED0);
            MEM64(x0 + 0x18) = "Top Turret" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Top Turret" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC0);
            MEM64(x0 + 0x18) = "Power Generator" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Power Generator" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DC8);
            MEM64(x0 + 0x18) = "Shield" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Shield" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD0);
            MEM64(x0 + 0x18) = "Tractor Beam" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Tractor Beam" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayMapItem));
            if (x0 == 0) goto 0x1E593BC; // outside method
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = *(0x2B41DD8);
            MEM64(x0 + 0x18) = "Passenger Module" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), "Passenger Module" /* string literal */);
            Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap.AddBay(0xd8cf, x0);
        }

        // RVA: 0x1E595C8 Offset: 0x1E595C8
        public static IEnumerable<ModelComponentBayMapItem> GetComponentBays(ModelUnitClass unitClass)
        {
            if ((*(0x3B0A3A9) & 1) != 0) {
                x19 = unitClass;
                x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
                goto L_1E59624;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, List<ModelComponentBayMapItem>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayMapItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelComponentBayMapItem>));
            *(0x3B0A3A9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            L_1E59624:
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E59638;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E59638:
            if (*(0x3B0A3B3) != 0) goto L_1E59658;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            *(0x3B0A3B3) = 1;
            L_1E59658:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E5966C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E5966C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1E596DC;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(MEM64(MEM64(x0 + 0xB8)), unitClass, (sp + 8));
            if ((t1 & 1) == 0) goto L_1E5969C;
            goto L_1E596C8;
            L_1E5969C:
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelComponentBayMapItem>));
            if (x0 == 0) goto L_1E596DC;
            System.Collections.Generic.List<object>.ctor(x0);
            local_8 = x0;
            x19 = x0;
            L_1E596C8:
            return x19;
            L_1E596DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E593C8 Offset: 0x1E593C8
        private static void AddBay(ModelUnitClass unitClass, ModelComponentBayMapItem componentBay)
        {
            if ((*(0x3B0A3AA) & 1) != 0) {
                x1 = componentBay;
                x19 = componentBay;
                x20 = unitClass;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
                goto L_1E59444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, List<ModelComponentBayMapItem>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ModelUnitClass, List<ModelComponentBayMapItem>>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayMapItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayMapItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelComponentBayMapItem>));
            *(0x3B0A3AA) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            L_1E59444:
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E59458;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E59458:
            if (*(0x3B0A3B3) != 0) {
                x23 = 0x3b0a000;
                goto L_1E59478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            *(0x3B0A3B3) = 1;
            x23 = 0x3b0a000;
            L_1E59478:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E5948C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E5948C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1E595C4;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(MEM64(MEM64(x0 + 0xB8)), unitClass, (sp + 8));
            if ((t1 & 1) != 0) goto L_1E59544;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelComponentBayMapItem>));
            if (x0 == 0) goto L_1E595C4;
            System.Collections.Generic.List<object>.ctor(x0);
            local_8 = x0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E594F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E594F0:
            if (MEM8(x23 + 0x3B3) != 0) goto L_1E5950C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ComponentBayMap));
            MEM8(x23 + 0x3B3) = 1;
            L_1E5950C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E59520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E59520:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1E595C4;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.set_Item(MEM64(MEM64(x0 + 0xB8)), unitClass, x0);
            L_1E59544:
            if (x0 == 0) goto L_1E595C4;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1E595C4;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ModelComponentBayMapItem>.Add());
                goto L_1E5959C;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = componentBay;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), componentBay);
            goto L_1E595B0;
            L_1E5959C:
            System.Collections.Generic.List<object>.AddWithResize(x0, componentBay);
            L_1E595B0:
            return;
            L_1E595C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
