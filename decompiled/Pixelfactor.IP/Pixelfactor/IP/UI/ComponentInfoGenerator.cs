// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 99
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ComponentInfoGenerator : StatGeneratorUI<ComponentClass>
    {
        // ---- Methods ----

        // RVA: 0x1E630C8 Offset: 0x1E630C8
        protected override void refresh()
        {
            if ((*(0x3B0A3ED) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.refresh()));
                goto L_1E632EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CloakComponentClass));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<ProjectileClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<ProjectileClass, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ProjectileClass, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ComponentInfoGenerator.<>c__DisplayClass0_0.<refresh>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ComponentInfoGenerator.<>c__DisplayClass0_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass));
            IL2CPP_RUNTIME_CLASS_INIT("Engine Power" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Damage" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Damage (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Efficiency (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cloak Time" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Regen Rate" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Speed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Efficiency" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Avg. Price" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mining Pwr" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Charge Time" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Decloak Time" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Gen. Rate" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Shield Capacity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Energy Cost" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Capacity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Range" /* string literal */);
            *(0x3B0A3ED) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.refresh()));
            L_1E632EC:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.refresh(this);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1E63AEC;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentClass.GetActualCost(MEM64(this + 0x20));
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot("Avg. Price" /* string literal */);
                x26 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
                goto L_1E63338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = t1;
            x21 = &slot("Avg. Price" /* string literal */);
            x26 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
            L_1E63338:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x21), t2);
            if (MEM64(this + 0x20) == 0) goto L_1E63538;
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass) + 0x12C)) {
                x20 = MEM64(this + 0x20);
                x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
                x8 = MEM64(MEM64(this + 0x20));
                x9 = MEM8(MEM64(MEM64(this + 0x20)) + 0x12C);
                goto L_1E633A0;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass)) {
                x20 = MEM64(this + 0x20);
                x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
                goto L_1E63554;
            }
            x20 = MEM64(this + 0x20);
            x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
            x8 = MEM64(MEM64(this + 0x20));
            x9 = MEM8(MEM64(MEM64(this + 0x20)) + 0x12C);
            L_1E633A0:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass) + 0x12C)) {
                x22 = &slot("Energy Cost" /* string literal */);
                x25 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
                x27 = &slot("Range" /* string literal */);
                x28 = &slot("Charge Time" /* string literal */);
                goto L_1E633EC;
            }
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.TractorTurretClass)) {
                x22 = &slot("Energy Cost" /* string literal */);
                x25 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
                x27 = &slot("Range" /* string literal */);
                x28 = &slot("Charge Time" /* string literal */);
                goto L_1E63568;
            }
            x22 = &slot("Energy Cost" /* string literal */);
            x25 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.AddStat()));
            x27 = &slot("Range" /* string literal */);
            x28 = &slot("Charge Time" /* string literal */);
            L_1E633EC:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass) + 0x12C)) goto L_1E63428;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretClass)) {
                x13 = &slot("Efficiency" /* string literal */);
                goto L_1E635A4;
            }
            L_1E63428:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) goto L_1E63454;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass)) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
                goto L_1E63644;
            }
            L_1E63454:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass) + 0x12C)) {
                x10 = &slot("Capacity" /* string literal */);
                goto L_1E63488;
            }
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.PassengerModuleClass)) {
                x10 = &slot("Capacity" /* string literal */);
                goto L_1E636CC;
            }
            x10 = &slot("Capacity" /* string literal */);
            L_1E63488:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass) + 0x12C)) goto L_1E634B4;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass)) goto L_1E636E0;
            L_1E634B4:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CloakComponentClass) + 0x12C)) goto L_1E634E0;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CloakComponentClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.CloakComponentClass)) goto L_1E636EC;
            L_1E634E0:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass) + 0x12C)) goto L_1E6350C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass)) goto L_1E6375C;
            L_1E6350C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass) + 0x12C)) goto L_1E63538;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass)) goto L_1E63890;
            L_1E63538:
            return;
            L_1E63554:
            x8 = &slot("Gen. Rate" /* string literal */);
            L_1E6355C:
            goto L_1E63734;
            L_1E63568:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x22), 1, MEM64(x24));
            t3 = Pixelfactor.IP.UI.ComponentInfoGenerator.GetChargeTimeText(x0, x20);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x28), t3);
            goto L_1E63AC4;
            L_1E635A4:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x22), 1, MEM64(x24));
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x13), 2, MEM64(x24));
            if ((MEM32(x20 + 0xBC) * MEM32(x20 + 0xB4)) <= 0) {
                x21 = &slot("Mining Pwr" /* string literal */);
                goto L_1E63608;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, local_b0, 2, MEM64(x24));
            x21 = &slot("Mining Pwr" /* string literal */);
            L_1E63608:
            t4 = Pixelfactor.IP.UI.ComponentInfoGenerator.GetChargeTimeText(x0, x20);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x28), t4);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x27), MEM64(x25));
            goto L_1E63734;
            L_1E63644:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.ComponentInfoGenerator.<>c__DisplayClass0_0));
            if (x0 == 0) goto L_1E63AEC;
            System.Object.ctor(x0);
            if (MEM64(this + 0x20) == 0) {
                x1 = MEM64(this + 0x20);
                x21 = x0;
                goto L_1E63824;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(MEM64(x23) + 0x12C)) {
                x1 = MEM64(this + 0x20);
                x8 = MEM64(x23);
                goto L_1E636C0;
            }
            if (MEM64(MEM64(MEM64(MEM64(this + 0x20)) + 0xC8)[(MEM8(MEM64(x23) + 0x12C) - 1)]) != MEM64(x23)) {
                x1 = MEM64(this + 0x20);
                x8 = MEM64(x23);
                goto L_1E636C0;
            }
            MEM64(x0 + 0x10) = MEM64(this + 0x20);
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(MEM64(x23) + 0x12C)) {
                x1 = MEM64(this + 0x20);
                x20 = (x0 + 0x10);
                x8 = MEM64(x23);
                goto L_1E636C0;
            }
            if (MEM64(MEM64(MEM64(MEM64(this + 0x20)) + 0xC8)[(MEM8(MEM64(x23) + 0x12C) - 1)]) == MEM64(x23)) {
                x1 = MEM64(this + 0x20);
                x20 = (x0 + 0x10);
                x21 = x0;
                goto L_1E6382C;
            }
            x1 = MEM64(this + 0x20);
            x20 = (x0 + 0x10);
            x8 = MEM64(x23);
            L_1E636C0:
            il2cpp_helper_0xB0EE7C(x1);
            L_1E636CC:
            goto L_1E63ACC;
            L_1E636E0:
            goto L_1E63AC8;
            L_1E636EC:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x22), 1, MEM64(x24));
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Cloak Time" /* string literal */, 1, MEM64(x24));
            L_1E63734:
            L_1E6373C:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Decloak Time" /* string literal */, 1, MEM64(x24)); // tail call
            return;
            L_1E6375C:
            if (MEM64(x20 + 0x88) == 0) goto L_1E63AEC;
            if (MEM32(MEM64(x20 + 0x88) + 0x18) == 0) goto L_1E63AF0;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Shield Capacity" /* string literal */, MEM64(x25));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E637A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E637A0:
            if (*(0x3B07B16) != 0) goto L_1E637C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E637C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E637D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E637D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E63AEC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E63AEC;
            if (MEM64(x20 + 0x88) == 0) goto L_1E63AEC;
            if (MEM32(MEM64(x20 + 0x88) + 0x18) == 0) goto L_1E63AF0;
            goto L_1E6373C;
            L_1E63824:
            MEM64(x21 + 0x10) = 0;
            x20 = (x21 + 0x10);
            L_1E6382C:
            IL2CPP_WRITE_BARRIER(x20, x1);
            if (MEM64(x20) == 0) goto L_1E63AEC;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x22), 1, MEM64(x24));
            if (MEM64(x20) == 0) {
                x1 = MEM64(x20);
                goto L_1E63AEC;
            }
            if (MEM64(MEM64(x20) + 0x108) == 0) {
                x1 = MEM64(x20);
                goto L_1E63AEC;
            }
            if (MEM32(MEM64(MEM64(x20) + 0x108) + 0x18) < 1) {
                x1 = MEM64(x20);
                goto L_1E63AA0;
            }
            if (MEM32(MEM64(MEM64(x20) + 0x108) + 0x18) != 1) {
                x1 = MEM64(x20);
                x22 = MEM64(MEM64(x20) + 0x108);
                goto L_1E6389C;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x20) + 0x108), 0);
            x0 = t5;
            goto L_1E638F4;
            L_1E63890:
            x8 = &slot("Engine Power" /* string literal */);
            goto L_1E6355C;
            L_1E6389C:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ProjectileClass, float>));
            if (x0 == 0) goto L_1E63AEC;
            System.Func<object, float>.ctor(x0, x21, methodof(Pixelfactor.IP.UI.ComponentInfoGenerator.<>c__DisplayClass0_0.<refresh>b__0()));
            t6 = System.Linq.Enumerable.OrderByDescending<object, float>(x22, x0);
            t7 = System.Linq.Enumerable.First<object>(t6);
            x0 = t7;
            L_1E638F4:
            if (MEM64(x20) == 0) goto L_1E63AEC;
            if (MEM64(MEM64(x20) + 0x108) == 0) goto L_1E63AEC;
            if (MEM32(MEM64(MEM64(x20) + 0x108) + 0x18) >= 2) {
                x21 = x0;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E63924;
            }
            if (x0 != 0) {
                x21 = x0;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E63990;
            }
            goto L_1E63AEC;
            L_1E63924:
            if (x21 == 0) goto L_1E63AEC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x38);
                goto L_1E6393C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21 + 0x38);
            L_1E6393C:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1E63990;
            }
            if (MEM64(x21 + 0x38) == 0) {
                x0 = MEM64(x21 + 0x38);
                goto L_1E63AEC;
            }
            t9 = Pixelfactor.IP.Engine.CargoClass.GetShortNameElseLong(MEM64(x21 + 0x38));
            t10 = System.String.Concat("Damage (" /* string literal */, t9, ")" /* string literal */);
            x0 = t10;
            x22 = t10;
            goto L_1E63994;
            L_1E63990:
            x22 = local_b0;
            L_1E63994:
            if (MEM8(x21 + 0x99) == 0) goto L_1E63A6C;
            if (MEM64(x20) == 0) goto L_1E63AEC;
            if (MEM64(MEM64(x20) + 0x108) == 0) goto L_1E63AEC;
            if (MEM32(MEM64(MEM64(x20) + 0x108) + 0x18) < 2) goto L_1E63A18;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = MEM64(x21 + 0x38);
                goto L_1E639CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = MEM64(x21 + 0x38);
            L_1E639CC:
            t11 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1E63A18;
            }
            if (MEM64(x21 + 0x38) == 0) {
                x0 = MEM64(x21 + 0x38);
                goto L_1E63AEC;
            }
            t12 = Pixelfactor.IP.Engine.CargoClass.GetShortNameElseLong(MEM64(x21 + 0x38));
            t13 = System.String.Concat("Efficiency (" /* string literal */, t12, ")" /* string literal */);
            x0 = t13;
            L_1E63A18:
            if (MEM64(x20) == 0) goto L_1E63AEC;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Efficiency" /* string literal */, 2, MEM64(x24));
            if (MEM64(x20) == 0) goto L_1E63AEC;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, x22, 2, MEM64(x24));
            goto L_1E63A80;
            L_1E63A6C:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, x22, MEM64(x25));
            L_1E63A80:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Speed" /* string literal */, MEM64(x25));
            x1 = MEM64(x20);
            L_1E63AA0:
            t14 = Pixelfactor.IP.UI.ComponentInfoGenerator.GetChargeTimeText(x0, x1);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x28), t14);
            if (MEM64(x20) == 0) goto L_1E63AEC;
            L_1E63AC4:
            L_1E63AC8:
            L_1E63ACC:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x27), MEM64(x25)); // tail call
            return;
            L_1E63AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E63AF0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E63AF4 Offset: 0x1E63AF4
        private string GetChargeTimeText(TurretClass p)
        {
            if ((*(0x3B0A3EE) & 1) != 0) {
                x0 = this;
                x1 = p;
                x19 = p;
                goto L_1E63B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0:n2}s" /* string literal */);
            *(0x3B0A3EE) = 1;
            L_1E63B30:
            if (p == 0) goto L_1E63B84;
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretClass.get_FireInterval(p);
            local_c = t1;
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("{0:n2}s" /* string literal */, x0);
            return t2;
            L_1E63B84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E63B90 Offset: 0x1E63B90
        public void .ctor()
        {
            if ((*(0x3B0A3EF) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>..ctor()));
                goto L_1E63BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>..ctor()));
            *(0x3B0A3EF) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>..ctor()));
            L_1E63BC4:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.ctor(this); // tail call
            return;
        }
    }
}
