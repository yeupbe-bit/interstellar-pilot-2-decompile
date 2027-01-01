// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 255
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ShipStatsGenerator : StatGeneratorUI<UnitClass>
    {
        // ---- Methods ----

        // RVA: 0x20AACB0 Offset: 0x20AACB0
        protected override void refresh()
        {
            if ((*(0x3B0B95D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.refresh()));
                goto L_20AAF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<PassengerModuleClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ComponentBay, PassengerModuleClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, PassengerModuleClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitHangarBay>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitHangarBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.TransformExtensions.AddComponentsInChildrenToList<UnitHangarBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_5()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass));
            IL2CPP_RUNTIME_CLASS_INIT("Shields" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Pwr Gen Rate" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Capacitor" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cost to Repair" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Avg. Price" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Hull Strength" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Repair Facilities" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Passenger Capacity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Repair Facilities Discount" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Turn Rate" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Hangar Bays" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Max Speed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Manufacturer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0:P1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo Space" /* string literal */);
            *(0x3B0B95D) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.refresh()));
            L_20AAF14:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.refresh(this);
            if (MEM64(this + 0x20) == 0) goto L_20AB960;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x20) + 0xB0);
                x21 = &slot("Manufacturer" /* string literal */);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20AAF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x20) + 0xB0);
            x21 = &slot("Manufacturer" /* string literal */);
            x25 = &slot(typeof(UnityEngine.Object));
            L_20AAF4C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x20 = MEM64(x21);
                goto L_20AAF84;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_20AB960;
            }
            if (MEM64(MEM64(this + 0x20) + 0xB0) == 0) {
                x0 = MEM64(MEM64(this + 0x20) + 0xB0);
                goto L_20AB960;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(MEM64(this + 0x20) + 0xB0));
            x2 = t2;
            x20 = MEM64(x21);
            goto L_20AAF90;
            L_20AAF84:
            x2 = "-" /* string literal */;
            L_20AAF90:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, x20, x2);
            if (MEM64(this + 0x20) == 0) goto L_20AB960;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Avg. Price" /* string literal */, methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
            if (MEM64(this + 0x20) == 0) goto L_20AB960;
            if (MEM64(MEM64(this + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this + 0x20) + 0xC8);
                goto L_20AB960;
            }
            t3 = UnityEngine.Component.GetComponentsInChildren<object>(MEM64(MEM64(this + 0x20) + 0xC8), 1);
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_20AB960;
            }
            Pixelfactor.IP.Engine.UnitClass.GetMaxHealth(MEM64(this + 0x20));
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Hull Strength" /* string literal */, methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
            if (MEM32(typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c);
                x20 = t3;
                x23 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
                x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
                x26 = &slot(typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c));
                goto L_20AB048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c);
            x20 = t3;
            x23 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
            x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
            x26 = &slot(typeof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c));
            L_20AB048:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20AB0B0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20AB06C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_20AB06C:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_20AB960;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_20AB0B0:
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(x20, x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t4;
                x28 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<ComponentBay>()));
                goto L_20AB0E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t4;
            x28 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<ComponentBay>()));
            L_20AB0E0:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x21 = 0;
                goto L_20AB138;
            }
            if (x22 == 0) {
                x0 = t5;
                x21 = 0;
                goto L_20AB960;
            }
            if (MEM64(x22 + 0x30) == 0) {
                x21 = MEM64(x22 + 0x30);
                goto L_20AB138;
            }
            if (MEM8(MEM64(MEM64(x22 + 0x30)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass);
                x21 = MEM64(x22 + 0x30);
                goto L_20AB964;
            }
            if (MEM64((MEM64(MEM64(MEM64(x22 + 0x30)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass);
                x21 = MEM64(x22 + 0x30);
                goto L_20AB964;
            }
            x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass);
            x21 = MEM64(x22 + 0x30);
            L_20AB138:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20AB148;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20AB148:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                x27 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
                goto L_20AB198;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_20AB960;
            }
            if (MEM64(x21 + 0x88) == 0) {
                x0 = t6;
                goto L_20AB960;
            }
            if (MEM32(MEM64(x21 + 0x88) + 0x18) == 0) {
                x0 = t6;
                goto L_20AB96C;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Shields" /* string literal */, 0, methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
            x27 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>.AddStat()));
            L_20AB198:
            if (MEM64(this + 0x20) == 0) goto L_20AB960;
            local_c = MEM32(MEM64(this + 0x20) + 0xB8);
            il2cpp_helper_0xB0EA88(typeof(float));
            t7 = System.String.Format("{0:P1}" /* string literal */, x0);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Cost to Repair" /* string literal */, t7);
            if (MEM64(this + 0x20) == 0) {
                x21 = &slot("Cost to Repair" /* string literal */);
                goto L_20AB960;
            }
            if (MEM32(MEM64(this + 0x20) + 0xE0) != 1) {
                x21 = &slot("Cost to Repair" /* string literal */);
                x8 = MEM64(this + 0x20);
                goto L_20AB3A0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20AB21C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20AB21C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20AB27C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20AB238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_20AB238:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_20AB960;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_5()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_20AB27C:
            t8 = System.Linq.Enumerable.FirstOrDefault<object>(x20, x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t8;
                goto L_20AB2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t8;
            L_20AB2A4:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) {
                x21 = 0;
                goto L_20AB2FC;
            }
            if (x22 == 0) {
                x0 = t9;
                x21 = 0;
                goto L_20AB960;
            }
            if (MEM64(x22 + 0x30) == 0) {
                x21 = MEM64(x22 + 0x30);
                goto L_20AB2FC;
            }
            if (MEM8(MEM64(MEM64(x22 + 0x30)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass);
                x21 = MEM64(x22 + 0x30);
                goto L_20AB964;
            }
            if (MEM64((MEM64(MEM64(MEM64(x22 + 0x30)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass);
                x21 = MEM64(x22 + 0x30);
                goto L_20AB964;
            }
            x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass);
            x21 = MEM64(x22 + 0x30);
            L_20AB2FC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = &slot("Max Speed" /* string literal */);
                goto L_20AB314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = &slot("Max Speed" /* string literal */);
            L_20AB314:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) {
                x22 = MEM64(x22);
                goto L_20AB358;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t10;
                goto L_20AB960;
            }
            if (MEM64(MEM64(this + 0x20) + 0xC8) == 0) {
                x0 = t10;
                goto L_20AB960;
            }
            if (x21 == 0) {
                x0 = t10;
                goto L_20AB960;
            }
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.CalculateMaxSpeed(x21, 0, x2);
            x22 = MEM64(x22);
            L_20AB358:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, x22, 1, MEM64(x27));
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_20AB960;
            }
            Pixelfactor.IP.Engine.UnitClass.GetTurnRate(MEM64(this + 0x20));
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Turn Rate" /* string literal */, 1, MEM64(x27));
            if (MEM64(this + 0x20) == 0) {
                x21 = &slot("Turn Rate" /* string literal */);
                goto L_20AB960;
            }
            x21 = &slot("Turn Rate" /* string literal */);
            x8 = MEM64(this + 0x20);
            L_20AB3A0:
            if (MEM64(x8 + 0xC8) == 0) {
                x0 = MEM64(x8 + 0xC8);
                goto L_20AB960;
            }
            t11 = UnityEngine.Component.GetComponent<object>(MEM64(x8 + 0xC8));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t11;
                goto L_20AB3D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t11;
            L_20AB3D0:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) goto L_20AB408;
            if (x21 == 0) {
                x0 = t12;
                goto L_20AB960;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Cargo Space" /* string literal */, 0, MEM64(x27));
            L_20AB408:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20AB41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20AB41C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_20AB47C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_20AB438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
            L_20AB438:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_20AB960;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_1()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_20AB47C:
            t13 = System.Linq.Enumerable.FirstOrDefault<object>(x20, x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t13;
                goto L_20AB4A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t13;
            L_20AB4A4:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) {
                x21 = 0;
                goto L_20AB4FC;
            }
            if (x22 == 0) {
                x0 = t14;
                x21 = 0;
                goto L_20AB960;
            }
            if (MEM64(x22 + 0x30) == 0) {
                x21 = MEM64(x22 + 0x30);
                goto L_20AB4FC;
            }
            if (MEM8(MEM64(MEM64(x22 + 0x30)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass);
                x21 = MEM64(x22 + 0x30);
                goto L_20AB964;
            }
            if (MEM64((MEM64(MEM64(MEM64(x22 + 0x30)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass);
                x21 = MEM64(x22 + 0x30);
                goto L_20AB964;
            }
            x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass);
            x21 = MEM64(x22 + 0x30);
            L_20AB4FC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20AB50C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20AB50C:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) goto L_20AB544;
            if (x21 == 0) {
                x0 = t15;
                goto L_20AB960;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Capacitor" /* string literal */, 0, MEM64(x27));
            L_20AB544:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20AB558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20AB558:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_20AB5B8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_20AB574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x20);
            L_20AB574:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_20AB960;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_2()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x20), x0);
            x21 = x0;
            L_20AB5B8:
            t16 = System.Linq.Enumerable.FirstOrDefault<object>(x20, x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t16;
                goto L_20AB5E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t16;
            L_20AB5E0:
            t17 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t17 & 1) == 0) {
                x21 = 0;
                goto L_20AB638;
            }
            if (x22 == 0) {
                x0 = t17;
                x21 = 0;
                goto L_20AB960;
            }
            if (MEM64(x22 + 0x30) == 0) {
                x21 = MEM64(x22 + 0x30);
                goto L_20AB638;
            }
            if (MEM8(MEM64(MEM64(x22 + 0x30)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass);
                x21 = MEM64(x22 + 0x30);
                goto L_20AB964;
            }
            if (MEM64((MEM64(MEM64(MEM64(x22 + 0x30)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass);
                x21 = MEM64(x22 + 0x30);
                goto L_20AB964;
            }
            x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass);
            x21 = MEM64(x22 + 0x30);
            L_20AB638:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20AB648;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20AB648:
            t18 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t18 & 1) == 0) goto L_20AB680;
            if (x21 == 0) {
                x0 = t18;
                goto L_20AB960;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Pwr Gen Rate" /* string literal */, 0, MEM64(x27));
            L_20AB680:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_20AB694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_20AB694:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_20AB6F4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_20AB6B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x28);
            L_20AB6B0:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_20AB960;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_3()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x28), x0);
            x21 = x0;
            L_20AB6F4:
            t19 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = t19;
                x8 = MEM64(x26);
                goto L_20AB728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = t19;
            x8 = MEM64(x26);
            L_20AB728:
            if (MEM64(MEM64(x8 + 0xB8) + 0x30) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x30);
                goto L_20AB794;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ComponentBay, PassengerModuleClass>));
                goto L_20AB750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ComponentBay, PassengerModuleClass>));
            x8 = MEM64(x26);
            L_20AB750:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20AB960;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.ShipStatsGenerator.<>c.<refresh>b__0_4()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x30), x0);
            x21 = x0;
            L_20AB794:
            t20 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t21 = System.Linq.Enumerable.FirstOrDefault<object>(t20);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t21;
                x22 = &slot("Passenger Capacity" /* string literal */);
                goto L_20AB7DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t21;
            x22 = &slot("Passenger Capacity" /* string literal */);
            L_20AB7DC:
            t22 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t22 & 1) == 0) {
                x1 = MEM64(x22);
                goto L_20AB804;
            }
            if (x20 == 0) {
                x0 = t22;
                x1 = MEM64(x22);
                goto L_20AB960;
            }
            x1 = MEM64(x22);
            L_20AB804:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, x1, MEM64(x23));
            if (MEM64(this + 0x20) == 0) goto L_20AB960;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = &slot("Repair Facilities" /* string literal */);
                x21 = MEM8(MEM64(this + 0x20) + 0x96);
                goto L_20AB83C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = &slot("Repair Facilities" /* string literal */);
            x21 = MEM8(MEM64(this + 0x20) + 0x96);
            L_20AB83C:
            t23 = Pixelfactor.IP.Helper.BoolToYesNo((x21 != 0 ? 1 : 0));
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x20), t23);
            if (MEM64(this + 0x20) == 0) goto L_20AB960;
            if (MEM8(MEM64(this + 0x20) + 0x96) == 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<UnitHangarBay>));
                goto L_20AB8D4;
            }
            local_8 = (? - MEM32(MEM64(this + 0x20) + 0x98));
            il2cpp_helper_0xB0EA88(typeof(float));
            t24 = System.String.Format("{0:P1}" /* string literal */, x0);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Repair Facilities Discount" /* string literal */, t24);
            x20 = &slot(typeof(System.Collections.Generic.List<UnitHangarBay>));
            x21 = &slot("Repair Facilities Discount" /* string literal */);
            L_20AB8D4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20AB960;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM64(this + 0x20) == 0) goto L_20AB960;
            if (MEM64(MEM64(this + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this + 0x20) + 0xC8);
                goto L_20AB960;
            }
            t25 = UnityEngine.Component.get_transform(MEM64(MEM64(this + 0x20) + 0xC8));
            Pixelfactor.IP.TransformExtensions.AddComponentsInChildrenToList<object>(t25, x0);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Hangar Bays" /* string literal */, MEM64(x23));
            return;
            L_20AB960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AB964:
            il2cpp_helper_0xB0EE7C(x21);
            L_20AB96C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20AB970 Offset: 0x20AB970
        public void .ctor()
        {
            if ((*(0x3B0B95E) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>..ctor()));
                goto L_20AB9A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>..ctor()));
            *(0x3B0B95E) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<UnitClass>..ctor()));
            L_20AB9A4:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.ctor(this); // tail call
            return;
        }
    }
}
