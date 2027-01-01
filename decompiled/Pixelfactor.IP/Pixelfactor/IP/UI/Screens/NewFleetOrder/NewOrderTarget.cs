// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.NewFleetOrder
// TypeDefIndex: 664
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.NewFleetOrder
{
    public class NewOrderTarget
    {
        // ---- Fields ----
        private bool anyUnitHasMiningEquipment; // 0x10
        private bool anyFleetHasHomeBase; // 0x11
        private HashSet<int> allOrderedUnitIds; // 0x18
        private List<Unit> allUnits; // 0x20
        private List<Unit> orderedUnits; // 0x28
        private List<Fleet> orderedFleets; // 0x30
        private List<Unit> unitsWithoutFleet; // 0x38
        private List<Sector> sectors; // 0x40
        private bool allUnitsMobile; // 0x48
        private bool allUnitsCanDock; // 0x49
        private bool anyUnitCanTransportPassengers; // 0x4A
        private bool anyUnitArmed; // 0x4B
        private bool anyUnitIsDocked; // 0x4C
        private bool anyUnitHasTractorBeam; // 0x4D
        private Faction faction; // 0x50

        // ---- Methods ----

        // RVA: 0x21E6A1C Offset: 0x21E6A1C
        public static NewOrderTarget CreateFromUnits(IEnumerable<Unit> units)
        {
            if ((*(0x3B0C56B) & 1) != 0) {
                x19 = 0x3b0c000;
                x20 = units;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget));
                goto L_21E6AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C56B) = 1;
            x19 = 0x3b0c000;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget));
            L_21E6AD8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E6EC8;
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.ctor(x0);
            if (units == 0) {
                x19 = x0;
                goto L_21E6EC8;
            }
            if (MEM16(MEM64(units) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x19 = x0;
                goto L_21E6B28;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(units) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(units);
            x9 = MEM16(MEM64(units) + 0x12A);
            L_21E6B10:
            if (MEM64(x10 - 0x8) == x1) goto L_21E6B38;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E6B10;
            }
            L_21E6B28:
            il2cpp_helper_0xB00148(units);
            goto L_21E6B44;
            L_21E6B38:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E6B44:
            t1 = INDIRECT_CALL(MEM64(x0))(units, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                goto L_21E6ECC;
            }
            x0 = t1;
            x20 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<Fleet>.Add()));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x26 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x28 = &slot(typeof(UnityEngine.Object));
            L_21E6B90:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21E6BC0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E6BA8:
            if (MEM64(x10 - 0x8) == x1) goto L_21E6BD0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E6BA8;
            }
            L_21E6BC0:
            il2cpp_helper_0xB00148(x20);
            goto L_21E6BDC;
            L_21E6BD0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E6BDC:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21E6DD8;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21E6C1C;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E6C04:
            if (MEM64(x10 - 0x8) == x1) goto L_21E6C2C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E6C04;
            }
            L_21E6C1C:
            il2cpp_helper_0xB00148(x20);
            goto L_21E6C38;
            L_21E6C2C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E6C38:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x28) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_21E6EAC;
            }
            MEM32(MEM64(x19 + 0x28) + 0x1C) = (MEM32(MEM64(x19 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x28) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_21E6EB0;
            }
            if (MEM64(MEM64(x19 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x28);
                x21 = t3;
                x9 = MEM64(x26);
                goto L_21E6C98;
            }
            MEM32(MEM64(x19 + 0x28) + 0x18) = (MEM64(MEM64(x19 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x28) + 0x10) + MEM64(MEM64(x19 + 0x28) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x28) + 0x10) + MEM64(MEM64(x19 + 0x28) + 0x18)) + 0x20), t3);
            x21 = t3;
            goto L_21E6CAC;
            L_21E6C98:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_21E6CAC:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_21E6CBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_21E6CBC:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = t4;
                goto L_21E6CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = t4;
            L_21E6CDC:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_21E6D58;
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_21E6EB8;
            }
            t6 = System.Collections.Generic.List<object>.Contains(MEM64(x19 + 0x30), x22);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_21E6B90;
            }
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_21E6EC0;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_21E6EC4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x9 = MEM64(x23);
                goto L_21E6DC0;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + MEM64(MEM64(x19 + 0x30) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x30) + 0x10) + MEM64(MEM64(x19 + 0x30) + 0x18)) + 0x20), x22);
            goto L_21E6B90;
            L_21E6D58:
            if (MEM64(x19 + 0x38) == 0) {
                x0 = MEM64(x19 + 0x38);
                goto L_21E6EB4;
            }
            MEM32(MEM64(x19 + 0x38) + 0x1C) = (MEM32(MEM64(x19 + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x38) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x38);
                goto L_21E6EBC;
            }
            if (MEM64(MEM64(x19 + 0x38) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x38);
                x9 = MEM64(x26);
                goto L_21E6DA8;
            }
            MEM32(MEM64(x19 + 0x38) + 0x18) = (MEM64(MEM64(x19 + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x38) + 0x10) + MEM64(MEM64(x19 + 0x38) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x38) + 0x10) + MEM64(MEM64(x19 + 0x38) + 0x18)) + 0x20), x21);
            goto L_21E6B90;
            L_21E6DA8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_21E6B90;
            L_21E6DC0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            goto L_21E6B90;
            L_21E6DD8:
            if (x20 == 0) {
                x21 = 5;
                x22 = 0;
                goto L_21E6E44;
            }
            x21 = 5;
            x22 = 0;
            L_21E6DE4:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21E6E1C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E6E04:
            if (MEM64(x10 - 0x8) == x1) goto L_21E6E2C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E6E04;
            }
            L_21E6E1C:
            il2cpp_helper_0xB00148(x20);
            goto L_21E6E38;
            L_21E6E2C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E6E38:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21E6E44:
            if (x22 != 0) goto L_21E6ED0;
            if (x21 == 5) goto L_21E6E54;
            if (x21 != 0) goto L_21E6E8C;
            L_21E6E54:
            if (MEM64(x19 + 0x28) == 0) {
                x0 = MEM64(x19 + 0x28);
                goto L_21E6EC8;
            }
            t8 = System.Collections.Generic.List<object>.get_Item(MEM64(x19 + 0x28), 0);
            if (t8 == 0) {
                x0 = t8;
                goto L_21E6EC8;
            }
            MEM64(x19 + 0x50) = MEM64(t8 + 0xA8);
            IL2CPP_WRITE_BARRIER((x19 + 0x50), MEM64(t8 + 0xA8));
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CompileAllOrderedUnits(x19);
            L_21E6E8C:
            return x19;
            L_21E6EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6EB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6EC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6ECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E6ED0:
            il2cpp_helper_0xAF5570(x22);
            goto L_21E6F10;
            L_21E6F10:
            if (x1 != 1) {
                x21 = x0;
                goto L_21E6F38;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            if (x20 != 0) {
                x0 = t10;
                x21 = 0;
                x22 = MEM64(t9);
                goto L_21E6DE4;
            }
            x21 = 0;
            x22 = MEM64(t9);
            goto L_21E6E44;
            L_21E6F38:
            if (x20 == 0) {
                x22 = 0;
                goto L_21E6FA0;
            }
            x22 = 0;
            L_21E6F40:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21E6F78;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E6F60:
            if (MEM64(x10 - 0x8) == x1) goto L_21E6F88;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E6F60;
            }
            L_21E6F78:
            il2cpp_helper_0xB00148(x20);
            goto L_21E6F94;
            L_21E6F88:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E6F94:
            t11 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21E6FA0:
            if (x22 != 0) goto L_21E6FAC;
            _Unwind_Resume(x21);
            L_21E6FAC:
            il2cpp_helper_0xAF5570(x22);
            if (x20 != 0) {
                x21 = x0;
                goto L_21E6F40;
            }
            x21 = x0;
            goto L_21E6FA0;
        }

        // RVA: 0x21E7BE4 Offset: 0x21E7BE4
        public static NewOrderTarget CreateFromFleets(Fleet fleet)
        {
            if ((*(0x3B0C56C) & 1) != 0) {
                x20 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget));
                goto L_21E7C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget));
            *(0x3B0C56C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget));
            L_21E7C30:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E7CF8;
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.ctor(x0);
            if (MEM64(x0 + 0x30) == 0) {
                x0 = MEM64(x0 + 0x30);
                goto L_21E7CF8;
            }
            MEM32(MEM64(x0 + 0x30) + 0x1C) = (MEM32(MEM64(x0 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x0 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x0 + 0x30);
                goto L_21E7CF8;
            }
            if (MEM64(MEM64(x0 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x0 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x0 + 0x30);
                x19 = x0;
                x9 = methodof(System.Collections.Generic.List<Fleet>.Add());
                goto L_21E7C9C;
            }
            MEM32(MEM64(x0 + 0x30) + 0x18) = (MEM64(MEM64(x0 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x0 + 0x30) + 0x10) + MEM64(MEM64(x0 + 0x30) + 0x18)) + 0x20) = fleet;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x0 + 0x30) + 0x10) + MEM64(MEM64(x0 + 0x30) + 0x18)) + 0x20), fleet);
            x19 = x0;
            goto L_21E7CB0;
            L_21E7C9C:
            System.Collections.Generic.List<object>.AddWithResize(x0, fleet);
            L_21E7CB0:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_21E7CF8;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(x19 + 0x30), 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_21E7CF8;
            }
            MEM64(x19 + 0x50) = MEM64(t1 + 0x148);
            IL2CPP_WRITE_BARRIER((x19 + 0x50), MEM64(t1 + 0x148));
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CompileAllOrderedUnits(x19);
            return x19;
            L_21E7CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E7CFC Offset: 0x21E7CFC
        public static NewOrderTarget CreateFromFleets(IEnumerable<Fleet> fleets)
        {
            if ((*(0x3B0C56D) & 1) != 0) {
                x19 = 0x3b0c000;
                x20 = fleets;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget));
                goto L_21E7D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget));
            *(0x3B0C56D) = 1;
            x19 = 0x3b0c000;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget));
            L_21E7D80:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E7FF4;
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.ctor(x0);
            if (fleets == 0) {
                x19 = x0;
                goto L_21E7FF4;
            }
            if (MEM16(MEM64(fleets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = x0;
                goto L_21E7DD0;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(fleets) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(fleets);
            x9 = MEM16(MEM64(fleets) + 0x12A);
            L_21E7DB8:
            if (MEM64(x10 - 0x8) == x1) goto L_21E7DE0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E7DB8;
            }
            L_21E7DD0:
            il2cpp_helper_0xB00148(fleets);
            goto L_21E7DEC;
            L_21E7DE0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E7DEC:
            t1 = INDIRECT_CALL(MEM64(x0))(fleets, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21E7FF8;
            }
            x0 = t1;
            x20 = t1;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x24 = &slot(methodof(System.Collections.Generic.List<Fleet>.Add()));
            L_21E7E20:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21E7E50;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E7E38:
            if (MEM64(x10 - 0x8) == x1) goto L_21E7E60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E7E38;
            }
            L_21E7E50:
            il2cpp_helper_0xB00148(x20);
            goto L_21E7E6C;
            L_21E7E60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E7E6C:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21E7F38;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21E7EAC;
            }
            x0 = t2;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E7E94:
            if (MEM64(x10 - 0x8) == x1) goto L_21E7EBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E7E94;
            }
            L_21E7EAC:
            il2cpp_helper_0xB00148(x20);
            goto L_21E7EC8;
            L_21E7EBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E7EC8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                x1 = t3;
                goto L_21E7FEC;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                x1 = t3;
                goto L_21E7FF0;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x1 = t3;
                x9 = MEM64(x24);
                goto L_21E7F24;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + MEM64(MEM64(x19 + 0x30) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x30) + 0x10) + MEM64(MEM64(x19 + 0x30) + 0x18)) + 0x20), t3);
            goto L_21E7E20;
            L_21E7F24:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_21E7E20;
            L_21E7F38:
            x21 = 0;
            L_21E7F3C:
            if (x20 == 0) goto L_21E7F98;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21E7F70;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E7F58:
            if (MEM64(x10 - 0x8) == x1) goto L_21E7F80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E7F58;
            }
            L_21E7F70:
            il2cpp_helper_0xB00148(x20);
            goto L_21E7F8C;
            L_21E7F80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E7F8C:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21E7F98:
            if (x21 != 0) goto L_21E7FFC;
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_21E7FF4;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(x19 + 0x30), 0);
            if (t5 == 0) {
                x0 = t5;
                goto L_21E7FF4;
            }
            MEM64(x19 + 0x50) = MEM64(t5 + 0x148);
            IL2CPP_WRITE_BARRIER((x19 + 0x50), MEM64(t5 + 0x148));
            Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CompileAllOrderedUnits(x19);
            return x19;
            L_21E7FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7FFC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21E8014;
            L_21E8014:
            if (x1 != 1) goto L_21E802C;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_21E7F3C;
            L_21E802C:
            if (x20 == 0) {
                x19 = x0;
                x21 = 0;
                goto L_21E8090;
            }
            x19 = x0;
            x21 = 0;
            L_21E8038:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21E8068;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E8050:
            if (MEM64(x10 - 0x8) == x1) goto L_21E8078;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E8050;
            }
            L_21E8068:
            il2cpp_helper_0xB00148(x20);
            goto L_21E8084;
            L_21E8078:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E8084:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21E8090:
            if (x21 != 0) goto L_21E809C;
            _Unwind_Resume(x19);
            L_21E809C:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_21E8038;
            }
            x19 = x0;
            goto L_21E8090;
        }

        // RVA: 0x21E71B8 Offset: 0x21E71B8
        private void CompileAllOrderedUnits()
        {
            if ((*(0x3B0C56E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E72E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C56E) = 1;
            L_21E72E8:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            this.anyUnitCanTransportPassengers = 0;
            if (this.sectors == 0) goto L_21E7A0C;
            MEM32(this.sectors + 0x18) = 0;
            MEM32(this.sectors + 0x1C) = (MEM32(this.sectors + 0x1C) + 1);
            if (MEM32(this.sectors + 0x18) < 1) {
                x2 = MEM32(this.sectors + 0x18);
                goto L_21E7330;
            }
            System.Array.Clear(MEM64(this.sectors + 0x10), 0, MEM32(this.sectors + 0x18));
            L_21E7330:
            this.allUnitsMobile = 0x101;
            this.anyUnitArmed = 0;
            this.anyUnitIsDocked = 0;
            this.anyUnitHasMiningEquipment = 0;
            if (this.allUnits == 0) goto L_21E7A0C;
            MEM32(this.allUnits + 0x18) = 0;
            MEM32(this.allUnits + 0x1C) = (MEM32(this.allUnits + 0x1C) + 1);
            if (MEM32(this.allUnits + 0x18) < 1) {
                x2 = MEM32(this.allUnits + 0x18);
                goto L_21E7370;
            }
            System.Array.Clear(MEM64(this.allUnits + 0x10), 0, MEM32(this.allUnits + 0x18));
            L_21E7370:
            if (this.orderedUnits == 0) {
                x0 = this.orderedUnits;
                goto L_21E7A0C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.orderedUnits);
            local_60 = local_8;
            local_70 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<Sector>.Contains()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            L_21E73DC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21E7530;
            }
            if (0x3b0c000 == 0) {
                x0 = t2;
                goto L_21E79D0;
            }
            if (this.allOrderedUnitIds == 0) {
                x0 = this.allOrderedUnitIds;
                goto L_21E79D4;
            }
            t3 = System.Collections.Generic.HashSet<int>.Contains(this.allOrderedUnitIds, *(0x3B0C0D8));
            if ((t3 & 1) != 0) {
                x20 = 0x3b0c000;
                goto L_21E7420;
            }
            if (this.allOrderedUnitIds == 0) {
                x0 = this.allOrderedUnitIds;
                goto L_21E79E0;
            }
            System.Collections.Generic.HashSet<int>.Add(this.allOrderedUnitIds, *(0x3B0C0D8));
            x20 = 0x3b0c000;
            L_21E7420:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                goto L_21E7434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x21 = MEM64(x20 + 0x20);
            L_21E7434:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_21E74C8;
            if (this.sectors == 0) {
                x0 = this.sectors;
                goto L_21E79E4;
            }
            t5 = System.Collections.Generic.List<object>.Contains(this.sectors, MEM64(x20 + 0x20));
            if ((t5 & 1) != 0) goto L_21E74C8;
            if (this.sectors == 0) {
                x0 = this.sectors;
                goto L_21E7A04;
            }
            MEM32(this.sectors + 0x1C) = (MEM32(this.sectors + 0x1C) + 1);
            if (MEM64(this.sectors + 0x10) == 0) {
                x0 = this.sectors;
                x1 = MEM64(x20 + 0x20);
                goto L_21E7A08;
            }
            if (MEM64(this.sectors + 0x18) >= MEM32(MEM64(this.sectors + 0x10) + 0x18)) {
                x0 = this.sectors;
                x1 = MEM64(x20 + 0x20);
                x9 = methodof(System.Collections.Generic.List<Sector>.Add());
                goto L_21E74B8;
            }
            MEM32(this.sectors + 0x18) = (MEM64(this.sectors + 0x18) + 1);
            MEM64((MEM64(this.sectors + 0x10) + MEM64(this.sectors + 0x18)) + 0x20) = MEM64(x20 + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this.sectors + 0x10) + MEM64(this.sectors + 0x18)) + 0x20), MEM64(x20 + 0x20));
            goto L_21E74C8;
            L_21E74B8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_21E74C8:
            if (this.allUnits == 0) {
                x0 = this.allUnits;
                goto L_21E79D8;
            }
            MEM32(this.allUnits + 0x1C) = (MEM32(this.allUnits + 0x1C) + 1);
            if (MEM64(this.allUnits + 0x10) == 0) {
                x0 = this.allUnits;
                goto L_21E79DC;
            }
            if (MEM64(this.allUnits + 0x18) >= MEM32(MEM64(this.allUnits + 0x10) + 0x18)) {
                x0 = this.allUnits;
                x9 = MEM64(x24);
                goto L_21E7518;
            }
            MEM32(this.allUnits + 0x18) = (MEM64(this.allUnits + 0x18) + 1);
            MEM64((MEM64(this.allUnits + 0x10) + MEM64(this.allUnits + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(this.allUnits + 0x10) + MEM64(this.allUnits + 0x18)) + 0x20), x20);
            goto L_21E73DC;
            L_21E7518:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            goto L_21E73DC;
            L_21E7530:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_21E753C:
            if (this.orderedFleets == 0) {
                x0 = this.orderedFleets;
                goto L_21E7A0C;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(this.orderedFleets);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t6;
            L_21E7568:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21E780C;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_21E79F8;
            }
            t8 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(x21);
            if ((t8 & 1) == 0) goto L_21E75A0;
            this.anyFleetHasHomeBase = 1;
            L_21E75A0:
            if (MEM64(x21 + 0x128) == 0) {
                x0 = MEM64(x21 + 0x128);
                goto L_21E79FC;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            L_21E75CC:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_21E76AC;
            }
            if (MEM32(local_b0 + 0xE0) != 0) goto L_21E75F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_21E75F0:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_21E75CC;
            }
            if (x22 == 0) {
                x0 = t11;
                goto L_21E7784;
            }
            if (MEM64(x22 + 0x188) == 0) {
                x0 = t11;
                goto L_21E778C;
            }
            if (this.allOrderedUnitIds == 0) {
                x0 = this.allOrderedUnitIds;
                goto L_21E7794;
            }
            t12 = System.Collections.Generic.HashSet<int>.Contains(this.allOrderedUnitIds, MEM32(MEM64(x22 + 0x188) + 0xD8));
            if ((t12 & 1) != 0) {
                x20 = MEM64(x22 + 0x188);
                goto L_21E7644;
            }
            if (MEM64(x22 + 0x188) == 0) {
                x0 = t12;
                goto L_21E77B4;
            }
            if (this.allOrderedUnitIds == 0) {
                x0 = this.allOrderedUnitIds;
                goto L_21E77AC;
            }
            System.Collections.Generic.HashSet<int>.Add(this.allOrderedUnitIds, MEM32(MEM64(x22 + 0x188) + 0xD8));
            x20 = MEM64(x22 + 0x188);
            L_21E7644:
            if (this.allUnits == 0) {
                x0 = this.allUnits;
                goto L_21E779C;
            }
            MEM32(this.allUnits + 0x1C) = (MEM32(this.allUnits + 0x1C) + 1);
            if (MEM64(this.allUnits + 0x10) == 0) {
                x0 = this.allUnits;
                goto L_21E77A4;
            }
            if (MEM64(this.allUnits + 0x18) >= MEM32(MEM64(this.allUnits + 0x10) + 0x18)) {
                x0 = this.allUnits;
                x9 = MEM64(x24);
                goto L_21E7694;
            }
            MEM32(this.allUnits + 0x18) = (MEM64(this.allUnits + 0x18) + 1);
            MEM64((MEM64(this.allUnits + 0x10) + MEM64(this.allUnits + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(this.allUnits + 0x10) + MEM64(this.allUnits + 0x18)) + 0x20), x20);
            goto L_21E75CC;
            L_21E7694:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            goto L_21E75CC;
            L_21E76AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x22 = 0;
                goto L_21E79E8;
            }
            if (13 == 13) {
                x22 = 0;
                goto L_21E76D8;
            }
            if (13 != 0) goto L_21E7968;
            x22 = 0;
            L_21E76D8:
            if (MEM32(local_b0 + 0xE0) != 0) {
                x20 = MEM64(x21 + 0x20);
                goto L_21E76EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x20 = MEM64(x21 + 0x20);
            L_21E76EC:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_21E7568;
            }
            if (this.sectors == 0) {
                x0 = this.sectors;
                goto L_21E7A00;
            }
            t14 = System.Collections.Generic.List<object>.Contains(this.sectors, MEM64(x21 + 0x20));
            if ((t14 & 1) != 0) {
                x0 = t14;
                goto L_21E7568;
            }
            if (this.sectors == 0) {
                x0 = this.sectors;
                goto L_21E7A10;
            }
            MEM32(this.sectors + 0x1C) = (MEM32(this.sectors + 0x1C) + 1);
            if (MEM64(this.sectors + 0x10) == 0) {
                x0 = this.sectors;
                x1 = MEM64(x21 + 0x20);
                goto L_21E7A14;
            }
            if (MEM64(this.sectors + 0x18) >= MEM32(MEM64(this.sectors + 0x10) + 0x18)) {
                x0 = this.sectors;
                x1 = MEM64(x21 + 0x20);
                x9 = methodof(System.Collections.Generic.List<Sector>.Add());
                goto L_21E7770;
            }
            MEM32(this.sectors + 0x18) = (MEM64(this.sectors + 0x18) + 1);
            MEM64((MEM64(this.sectors + 0x10) + MEM64(this.sectors + 0x18)) + 0x20) = MEM64(x21 + 0x20);
            IL2CPP_WRITE_BARRIER(((MEM64(this.sectors + 0x10) + MEM64(this.sectors + 0x18)) + 0x20), MEM64(x21 + 0x20));
            goto L_21E7568;
            L_21E7770:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_21E7568;
            L_21E7784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E79D0;
            L_21E778C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E79D0;
            L_21E7794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E79D0;
            L_21E779C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E79D0;
            L_21E77A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E79D0;
            L_21E77AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E79D0;
            L_21E77B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E79D0;
            L_21E780C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21E7828:
            if (this.allUnits == 0) {
                x0 = this.allUnits;
                goto L_21E7A0C;
            }
            t15 = System.Collections.Generic.List<object>.GetEnumerator(this.allUnits);
            local_60 = local_8;
            local_70 = local_18;
            x0 = t15;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = 1;
            L_21E7860:
            t16 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_21E7960;
            }
            if (x20 == 0) {
                x0 = t16;
                goto L_21E79F0;
            }
            t17 = Pixelfactor.IP.Engine.Unit.get_IsMobile(x20);
            if ((t17 & 1) != 0) goto L_21E788C;
            this.allUnitsMobile = 0;
            L_21E788C:
            t18 = Pixelfactor.IP.Engine.Unit.get_IsArmed(x20);
            if ((t18 & 1) == 0) goto L_21E78A0;
            this.anyUnitArmed = x22;
            L_21E78A0:
            t19 = Pixelfactor.IP.Engine.Unit.get_CanDock(x20);
            if ((t19 & 1) != 0) goto L_21E78B4;
            this.allUnitsCanDock = 0;
            L_21E78B4:
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_21E79F4;
            }
            t20 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCapacity(MEM64(x20 + 0x88));
            if (t20 < 1) goto L_21E78D0;
            this.anyUnitCanTransportPassengers = x22;
            L_21E78D0:
            t21 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x20);
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_21E78E4;
            }
            this.anyUnitIsDocked = x22;
            x0 = t21;
            L_21E78E4:
            if (this.anyUnitHasMiningEquipment != 0) goto L_21E7930;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21E78FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21E78FC:
            t22 = Pixelfactor.IP.Engine.UnitExtensions.HasMiningLaser(x20);
            if ((t22 & 1) == 0) {
                x0 = t22;
                goto L_21E7930;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21E791C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21E791C:
            t23 = Pixelfactor.IP.Engine.UnitExtensions.HasTractorBeam(x20);
            if ((t23 & 1) == 0) {
                x0 = t23;
                goto L_21E7930;
            }
            this.anyUnitHasMiningEquipment = x22;
            x0 = t23;
            L_21E7930:
            if (this.anyUnitHasTractorBeam != 0) goto L_21E7860;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21E7948;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21E7948:
            t24 = Pixelfactor.IP.Engine.UnitExtensions.HasTractorBeam(x20);
            if ((t24 & 1) == 0) {
                x0 = t24;
                goto L_21E7860;
            }
            this.anyUnitHasTractorBeam = x22;
            x0 = t24;
            goto L_21E7860;
            L_21E7960:
            x0 = (sp + 0x60);
            goto L_21E7974;
            L_21E7968:
            x0 = (sp + 0x40);
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            L_21E7974:
            System.Collections.Generic.List.Enumerator<object>.Dispose(x0);
            L_21E797C:
            return;
            L_21E79D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E79D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E79D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E79DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E79E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E79E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E79E8:
            il2cpp_helper_0xAF5570(x22);
            L_21E79F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E79F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E79F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E79FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7A00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7A08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E7A14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E7AB0;
            L_21E7AB0:
            if (x1 != 1) {
                x20 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21E7AF0;
            }
            t25 = __cxa_begin_catch(x0);
            t26 = __cxa_end_catch(t25);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t25) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21E7828;
            }
            x20 = x0;
            x21 = MEM64(t25);
            goto L_21E7BAC;
            L_21E7AF0:
            x21 = 0;
            goto L_21E7AFC;
            L_21E7AFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 == 0) goto L_21E7BD0;
            il2cpp_helper_0xAF5570(x21);
            if (x1 != 1) {
                x20 = x0;
                goto L_21E7B50;
            }
            t27 = __cxa_begin_catch(x0);
            t28 = __cxa_end_catch(t27);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t27) == 0) goto L_21E797C;
            il2cpp_helper_0xAF5570(MEM64(t27));
            x20 = x0;
            L_21E7B50:
            x19 = 0;
            goto L_21E7B5C;
            L_21E7B5C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 == 0) goto L_21E7BD0;
            il2cpp_helper_0xAF5570(x19);
            goto L_21E7B80;
            L_21E7B80:
            if (x1 != 1) {
                x20 = x0;
                goto L_21E7BB4;
            }
            t29 = __cxa_begin_catch(x0);
            t30 = __cxa_end_catch(t29);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t29) == 0) goto L_21E753C;
            x20 = x0;
            x21 = MEM64(t29);
            L_21E7BAC:
            il2cpp_helper_0xAF5570(x21);
            L_21E7BB4:
            x21 = 0;
            goto L_21E7BC0;
            L_21E7BC0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x21 != 0) goto L_21E7BD8;
            L_21E7BD0:
            _Unwind_Resume(x20);
            L_21E7BD8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21E80B4 Offset: 0x21E80B4
        public bool get_AnyUnitHasTractorBeam()
        {
            return this.anyUnitHasTractorBeam;
        }

        // RVA: 0x21E80BC Offset: 0x21E80BC
        public bool get_AnyUnitHasMiningEquipment()
        {
            return this.anyUnitHasMiningEquipment;
        }

        // RVA: 0x21E80C4 Offset: 0x21E80C4
        public bool get_AnyUnitCanTransportPassengers()
        {
            return this.anyUnitCanTransportPassengers;
        }

        // RVA: 0x21E80CC Offset: 0x21E80CC
        public bool get_AnyUnitDocked()
        {
            return this.anyUnitIsDocked;
        }

        // RVA: 0x21E80D4 Offset: 0x21E80D4
        public bool get_AnyFleetHasHomeBase()
        {
            return this.anyFleetHasHomeBase;
        }

        // RVA: 0x21E80DC Offset: 0x21E80DC
        public bool get_AnyUnitArmed()
        {
            return this.anyUnitArmed;
        }

        // RVA: 0x21E80E4 Offset: 0x21E80E4
        public bool get_AllUnitsMobile()
        {
            return this.allUnitsMobile;
        }

        // RVA: 0x21E80EC Offset: 0x21E80EC
        public bool get_AllUnitsCanDock()
        {
            return this.allUnitsCanDock;
        }

        // RVA: 0x21E80F4 Offset: 0x21E80F4
        public IEnumerable<Fleet> get_OrderedFleets()
        {
            return this.orderedFleets;
        }

        // RVA: 0x21E80FC Offset: 0x21E80FC
        public IEnumerable<Unit> get_OrderedUnits()
        {
            return this.orderedUnits;
        }

        // RVA: 0x21E8104 Offset: 0x21E8104
        public IEnumerable<Unit> get_UnitsWithoutFleet()
        {
            return this.unitsWithoutFleet;
        }

        // RVA: 0x21E810C Offset: 0x21E810C
        public IEnumerable<Unit> get_AllUnits()
        {
            return this.allUnits;
        }

        // RVA: 0x21E8114 Offset: 0x21E8114
        public bool get_IsSingleFleet()
        {
            if ((*(0x3B0C56F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E814C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            *(0x3B0C56F) = 1;
            L_21E814C:
            if (this.orderedFleets == 0) goto L_21E81A0;
            if (MEM32(this.orderedFleets + 0x18) != 1) goto L_21E8188;
            if (this.orderedUnits == 0) goto L_21E81A0;
            if (MEM32(this.orderedUnits + 0x18) == 0) goto L_21E8190;
            if (this.unitsWithoutFleet == 0) goto L_21E81A0;
            x0 = (MEM32(this.unitsWithoutFleet + 0x18) == 0 ? 1 : 0);
            goto L_21E8194;
            L_21E8188:
            x0 = 0;
            goto L_21E8194;
            L_21E8190:
            x0 = 1;
            L_21E8194:
            return x0;
            L_21E81A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E81A4 Offset: 0x21E81A4
        public bool get_IsSingleUnitWithoutFleet()
        {
            if ((*(0x3B0C570) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E81DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            *(0x3B0C570) = 1;
            L_21E81DC:
            if (this.orderedFleets == 0) goto L_21E8214;
            if (MEM32(this.orderedFleets + 0x18) == 0) goto L_21E81F4;
            x0 = 0;
            goto L_21E8208;
            L_21E81F4:
            if (this.orderedUnits == 0) goto L_21E8214;
            x0 = (MEM32(this.orderedUnits + 0x18) == 1 ? 1 : 0);
            L_21E8208:
            return x0;
            L_21E8214:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E8218 Offset: 0x21E8218
        public Unit get_SingleUnitWithoutFleet()
        {
            if ((*(0x3B0C571) & 1) != 0) {
                x19 = this;
                goto L_21E8244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            *(0x3B0C571) = 1;
            L_21E8244:
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_IsSingleUnitWithoutFleet(this);
            if ((t1 & 1) == 0) goto L_21E8274;
            if (this.orderedUnits == 0) {
                x0 = this.orderedUnits;
                goto L_21E8284;
            }
            return System.Collections.Generic.List<object>.get_Item(this.orderedUnits, 0); // tail call
            L_21E8274:
            return 0;
            L_21E8284:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E8288 Offset: 0x21E8288
        public Fleet get_SingleFleet()
        {
            if ((*(0x3B0C572) & 1) != 0) {
                x19 = this;
                goto L_21E82B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
            *(0x3B0C572) = 1;
            L_21E82B4:
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.get_IsSingleFleet(this);
            if ((t1 & 1) == 0) goto L_21E82E4;
            if (this.orderedFleets == 0) {
                x0 = this.orderedFleets;
                goto L_21E82F4;
            }
            return System.Collections.Generic.List<object>.get_Item(this.orderedFleets, 0); // tail call
            L_21E82E4:
            return 0;
            L_21E82F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E82F8 Offset: 0x21E82F8
        public bool get_HasMultipleFleets()
        {
            if ((*(0x3B0C573) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E8324;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            *(0x3B0C573) = 1;
            L_21E8324:
            if (this.orderedFleets == 0) goto L_21E8344;
            return (MEM32(this.orderedFleets + 0x18) > 1 ? 1 : 0);
            L_21E8344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E61E8 Offset: 0x21E61E8
        public bool get_MixedUnitsAndFleets()
        {
            if ((*(0x3B0C574) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E6220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            *(0x3B0C574) = 1;
            L_21E6220:
            if (this.orderedFleets == 0) goto L_21E625C;
            if (MEM32(this.orderedFleets + 0x18) < 1) goto L_21E624C;
            if (this.unitsWithoutFleet == 0) goto L_21E625C;
            x0 = (MEM32(this.unitsWithoutFleet + 0x18) > 0 ? 1 : 0);
            goto L_21E6250;
            L_21E624C:
            x0 = 0;
            L_21E6250:
            return x0;
            L_21E625C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E8348 Offset: 0x21E8348
        public bool IsUnitOrdered(Unit unit)
        {
            if ((*(0x3B0C575) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21E8390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C575) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21E8390:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21E83A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21E83A0:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_21E83E0;
            if (unit == 0) {
                x0 = t1;
                goto L_21E83F4;
            }
            if (this.allOrderedUnitIds == 0) {
                x0 = this.allOrderedUnitIds;
                goto L_21E83F4;
            }
            return System.Collections.Generic.HashSet<int>.Contains(this.allOrderedUnitIds, MEM32(unit + 0xD8)); // tail call
            L_21E83E0:
            return 0;
            L_21E83F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E83F8 Offset: 0x21E83F8
        public bool IsFleetOrdered(Fleet fleet)
        {
            if ((*(0x3B0C576) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_21E8428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Contains()));
            *(0x3B0C576) = 1;
            L_21E8428:
            if (this.orderedFleets == 0) {
                x0 = this.orderedFleets;
                goto L_21E844C;
            }
            return System.Collections.Generic.List<object>.Contains(this.orderedFleets, fleet); // tail call
            L_21E844C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E8450 Offset: 0x21E8450
        public Sector get_SingleSector()
        {
            if ((*(0x3B0C577) & 1) != 0) {
                x19 = this;
                goto L_21E8488;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            *(0x3B0C577) = 1;
            L_21E8488:
            if (this.sectors == 0) {
                x0 = this.sectors;
                goto L_21E84C8;
            }
            if (MEM32(this.sectors + 0x18) != 1) goto L_21E84B8;
            return System.Collections.Generic.List<object>.get_Item(this.sectors, 0); // tail call
            L_21E84B8:
            return 0;
            L_21E84C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E84CC Offset: 0x21E84CC
        public List<Sector> get_Sectors()
        {
            return this.sectors;
        }

        // RVA: 0x21E84D4 Offset: 0x21E84D4
        public IEnumerable<Fleet> CreateAndReturnFleets()
        {
            if ((*(0x3B0C578) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<Fleet>));
                x20 = this;
                goto L_21E8590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C578) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<Fleet>));
            L_21E8590:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_21E872C;
            System.Collections.Generic.List<object>.ctor(x0);
            System.Collections.Generic.List<object>.AddRange(x0, this.orderedFleets);
            if (this.unitsWithoutFleet == 0) {
                x0 = this.unitsWithoutFleet;
                x19 = x0;
                goto L_21E872C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.unitsWithoutFleet);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = x0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x27 = &slot(methodof(System.Collections.Generic.List<Fleet>.Add()));
            L_21E862C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21E86FC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21E8650;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21E8650:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_21E8670;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_21E8670:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21E862C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_21E8694;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_21E8694:
            t5 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpcAndFleetAndPilotShip(this);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t5;
                x1 = t5;
                goto L_21E8728;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x1 = t5;
                x9 = MEM64(x27);
                goto L_21E86E4;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = t5;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), t5);
            goto L_21E862C;
            L_21E86E4:
            System.Collections.Generic.List<object>.AddWithResize(x19, x1);
            goto L_21E862C;
            L_21E86FC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21E8708:
            return x19;
            L_21E8728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E872C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E8750;
            L_21E8750:
            if (x1 != 1) goto L_21E877C;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_21E8708;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_21E877C:
            x19 = x0;
            x20 = 0;
            goto L_21E878C;
            L_21E878C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_21E87A4;
            _Unwind_Resume(x19);
            L_21E87A4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21E87B0 Offset: 0x21E87B0
        public bool get_IsValid()
        {
            if ((*(0x3B0C579) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21E87DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0C579) = 1;
            L_21E87DC:
            if (this.allOrderedUnitIds == 0) goto L_21E87FC;
            return (MEM32(this.allOrderedUnitIds + 0x20) > 0 ? 1 : 0);
            L_21E87FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E8800 Offset: 0x21E8800
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x21E4D04 Offset: 0x21E4D04
        public bool AnyUnitNeedsRepair(float hullConditionThreshold, float componentsConditionThreshold, float shieldConditionThreshold)
        {
            if ((*(0x3B0C57A) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = hullConditionThreshold;
                x19 = this;
                x2 = componentsConditionThreshold;
                x20 = 0x3b0c000;
                x3 = shieldConditionThreshold;
                goto L_21E4D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C57A) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x20 = 0x3b0c000;
            L_21E4D7C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.allUnits == 0) {
                x0 = this.allUnits;
                goto L_21E4E54;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.allUnits);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_21E4DB8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21E4E18;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21E4DDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21E4DDC:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21E4DB8;
            }
            t4 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveWaitForAutoRepairOrder.DoesUnitNeedRepair(this, 0, x2, x3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21E4DB8;
            }
            x0 = t4;
            x19 = 1;
            x21 = 4;
            goto L_21E4E20;
            L_21E4E18:
            x19 = 0;
            x21 = 5;
            L_21E4E20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21E4E2C:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_21E4E54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E4E64;
            L_21E4E64:
            if (x1 != 1) {
                x19 = x0;
                x21 = x20;
                goto L_21E4EA0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                x21 = x20;
                goto L_21E4EA8;
            }
            x19 = 0;
            x21 = 0;
            goto L_21E4E2C;
            L_21E4EA0:
            x20 = 0;
            goto L_21E4EB4;
            L_21E4EA8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21E4EB4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_21E4ECC;
            _Unwind_Resume(x19);
            L_21E4ECC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21E8808 Offset: 0x21E8808
        public List<CargoClass> GetAllCargoTypes()
        {
            if ((*(0x3B0C57B) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                x20 = this;
                x21 = 0x3b0c000;
                goto L_21E88E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C57B) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            x21 = 0x3b0c000;
            L_21E88E0:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_21E8CE8;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.allUnits == 0) {
                x0 = this.allUnits;
                x19 = x0;
                goto L_21E8CE8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.allUnits);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t1;
            x19 = x0;
            x22 = &slot(methodof(System.Collections.Generic.List<CargoClass>.Add()));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            L_21E8974:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21E8C28;
            }
            if (this == 0) {
                x0 = t2;
                goto L_21E8CD4;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_21E89AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_21E89AC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21E8974;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_21E8CD8;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_CargoClasses(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_21E8CDC;
            }
            if (MEM16(MEM64(t6) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x20 = t6;
                goto L_21E8A10;
            }
            x0 = t6;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(t6) + 0xB0) + 8);
            x20 = t6;
            x8 = MEM64(t6);
            x9 = MEM16(MEM64(t6) + 0x12A);
            L_21E89F8:
            if (MEM64(x10 - 0x8) == x1) goto L_21E8A20;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E89F8;
            }
            L_21E8A10:
            il2cpp_helper_0xB00148(x20);
            goto L_21E8A2C;
            L_21E8A20:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E8A2C:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_21E8BF0;
            }
            x0 = t7;
            x20 = t7;
            L_21E8A40:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_21E8A70;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E8A58:
            if (MEM64(x10 - 0x8) == x1) goto L_21E8A80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E8A58;
            }
            L_21E8A70:
            il2cpp_helper_0xB00148(x20);
            goto L_21E8A8C;
            L_21E8A80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E8A8C:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_21E8B78;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_21E8ACC;
            }
            x0 = t8;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E8AB4:
            if (MEM64(x10 - 0x8) == x1) goto L_21E8ADC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E8AB4;
            }
            L_21E8ACC:
            il2cpp_helper_0xB00148(x20);
            goto L_21E8AE8;
            L_21E8ADC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E8AE8:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t9 == 0) {
                x0 = t9;
                x21 = t9;
                goto L_21E8BE0;
            }
            if (MEM8(t9 + 0x25) != 0) {
                x0 = t9;
                goto L_21E8A40;
            }
            t10 = System.Collections.Generic.List<object>.Contains(x19, t9);
            if ((t10 & 1) != 0) {
                x0 = t10;
                goto L_21E8A40;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t10;
                x21 = t9;
                goto L_21E8BE8;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x21 = t9;
                x9 = MEM64(x22);
                goto L_21E8B5C;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = t9;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), t9);
            goto L_21E8A40;
            L_21E8B5C:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            goto L_21E8A40;
            L_21E8B78:
            if (x20 == 0) {
                x21 = 0;
                goto L_21E8BD8;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x21 = 0;
                goto L_21E8BB0;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x21 = 0;
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21E8B98:
            if (MEM64(x10 - 0x8) == x1) goto L_21E8BC0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21E8B98;
            }
            L_21E8BB0:
            il2cpp_helper_0xB00148(x20);
            goto L_21E8BCC;
            L_21E8BC0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21E8BCC:
            t11 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t11;
            L_21E8BD8:
            if (x21 == 0) goto L_21E8974;
            goto L_21E8CE0;
            L_21E8BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E8CD4;
            L_21E8BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E8CD4;
            L_21E8BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E8CE8;
            L_21E8C28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_21E8C3C:
            return x19;
            L_21E8CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E8CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E8CDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E8CE0:
            il2cpp_helper_0xAF5570(x21);
            L_21E8CE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21E8D20;
            L_21E8D20:
            if (x1 != 1) goto L_21E8D54;
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t12) == 0) goto L_21E8C3C;
            il2cpp_helper_0xAF5570(MEM64(t12));
            L_21E8D54:
            x19 = x0;
            x20 = 0;
            goto L_21E8D64;
            L_21E8D64:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_21E8D84;
            _Unwind_Resume(x19);
            L_21E8D84:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21E6FC4 Offset: 0x21E6FC4
        public void .ctor()
        {
            if ((*(0x3B0C57C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_21E705C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Fleet>));
            *(0x3B0C57C) = 1;
            x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_21E705C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21E71B4;
            System.Collections.Generic.HashSet<int>.ctor(x0, 8);
            this.allOrderedUnitIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_21E71B4;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            this.allUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_21E71B4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.orderedUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Fleet>));
            if (x0 == 0) goto L_21E71B4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.orderedFleets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_21E71B4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.unitsWithoutFleet = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Sector>));
            if (x0 == 0) goto L_21E71B4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.sectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            this.allUnitsMobile = 0x101;
            System.Object.ctor(this); // tail call
            return;
            L_21E71B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
