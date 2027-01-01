// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 339
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public static class OrdersHelper
    {
        // ---- Fields ----
        private static StringBuilder orderTextBuilder; // 0x0

        // ---- Methods ----

        // RVA: 0x215C78C Offset: 0x215C78C
        public static void SetFleetOrder(Fleet fleet, FleetOrder objective, bool stack)
        {
            if ((stack & 1) == 0) {
                x0 = fleet;
                x1 = objective;
                x19 = fleet;
                x2 = stack;
                x20 = objective;
                goto L_215C7BC;
            }
            if (fleet == 0) goto L_215C800;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, objective, 1);
            goto L_215C7EC;
            L_215C7BC:
            if (fleet == 0) goto L_215C800;
            Pixelfactor.IP.Engine.Fleet.ClearOrders(fleet);
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, objective, 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(fleet);
            L_215C7EC:
            Pixelfactor.IP.Engine.Fleet.DiscoverOwnUnits(fleet); // tail call
            return;
            L_215C800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215C804 Offset: 0x215C804
        public static void OrderMineAsteroids(NewOrderTarget orderTarget, bool stack, Sector targetSector)
        {
            if ((*(0x3B0BFFC) & 1) != 0) {
                x0 = orderTarget;
                x1 = stack;
                x19 = orderTarget;
                x2 = targetSector;
                x20 = targetSector;
                x21 = stack;
                goto L_215C874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0BFFC) = 1;
            L_215C874:
            if (orderTarget == 0) goto L_215CA8C;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215CA8C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215C8C4;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215C8AC:
            if (MEM64(x10 - 0x8) == x1) goto L_215C8D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215C8AC;
            }
            L_215C8C4:
            il2cpp_helper_0xB00148(x19);
            goto L_215C8E0;
            L_215C8D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215C8E0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_215CA90;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215C918:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215C948;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215C930:
            if (MEM64(x10 - 0x8) == x1) goto L_215C958;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215C930;
            }
            L_215C948:
            il2cpp_helper_0xB00148(x19);
            goto L_215C964;
            L_215C958:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215C964:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215CA0C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215C9A4;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215C98C:
            if (MEM64(x10 - 0x8) == x1) goto L_215C9B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215C98C;
            }
            L_215C9A4:
            il2cpp_helper_0xB00148(x19);
            goto L_215C9C0;
            L_215C9B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215C9C0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_215CA88;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.HasMiningEquipment(t4);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_215C918;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_215C9F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_215C9F4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMineAsteroids(x22, x21, 0, targetSector);
            goto L_215C918;
            L_215CA0C:
            x20 = 0;
            L_215CA10:
            if (x19 == 0) goto L_215CA6C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215CA44;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215CA2C:
            if (MEM64(x10 - 0x8) == x1) goto L_215CA54;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215CA2C;
            }
            L_215CA44:
            il2cpp_helper_0xB00148(x19);
            goto L_215CA60;
            L_215CA54:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215CA60:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215CA6C:
            if (x20 != 0) goto L_215CA94;
            return;
            L_215CA88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215CA8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215CA90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215CA94:
            il2cpp_helper_0xAF5570(x20);
            goto L_215CAB0;
            L_215CAB0:
            if (x1 != 1) {
                x21 = x0;
                goto L_215CAD0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_215CA10;
            L_215CAD0:
            if (x19 == 0) {
                x20 = 0;
                goto L_215CB30;
            }
            x20 = 0;
            L_215CAD8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215CB08;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215CAF0:
            if (MEM64(x10 - 0x8) == x1) goto L_215CB18;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215CAF0;
            }
            L_215CB08:
            il2cpp_helper_0xB00148(x19);
            goto L_215CB24;
            L_215CB18:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215CB24:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215CB30:
            if (x20 != 0) goto L_215CB3C;
            _Unwind_Resume(x21);
            L_215CB3C:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215CAD8;
            }
            x21 = x0;
            goto L_215CB30;
        }

        // RVA: 0x215CB54 Offset: 0x215CB54
        public static void OrderMineAsteroids(Fleet fleet, bool stack, Asteroid manualAsteroidTarget, Sector targetSector)
        {
            if ((*(0x3B0BFFD) & 1) != 0) {
                x1 = stack;
                x19 = fleet;
                x2 = manualAsteroidTarget;
                x20 = stack;
                x21 = manualAsteroidTarget;
                x22 = targetSector;
                x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MineOrder>()));
                x3 = targetSector;
                goto L_215CBB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MineOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellCargoOrder>()));
            *(0x3B0BFFD) = 1;
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MineOrder>()));
            L_215CBB4:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215CC70;
            }
            MEM8(t1 + 0x28) = 0;
            MEM32(t1 + 0x38) = 2;
            MEM64(t1 + 0x68) = targetSector;
            IL2CPP_WRITE_BARRIER((t1 + 0x68), targetSector);
            MEM64(t1 + 0x58) = manualAsteroidTarget;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), manualAsteroidTarget);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x23 = t1;
                x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellCargoOrder>()));
                goto L_215CC0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x23 = t1;
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellCargoOrder>()));
            L_215CC0C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x23, (stack & 1));
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t2 == 0) {
                x0 = t2;
                goto L_215CC70;
            }
            MEM32(t2 + 0x38) = 2;
            MEM16(t2 + 0x54) = 0x100;
            MEM32(t2 + 0x68) = 0x3d4c;
            MEM8(t2 + 0x28) = 0;
            if (fleet == 0) {
                x0 = t2;
                x1 = t2;
                goto L_215CC70;
            }
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t2, 1); // tail call
            return;
            L_215CC70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215CC74 Offset: 0x215CC74
        public static void OrderMineAsteroid(NewOrderTarget orderTarget, Unit asteroid, bool stack)
        {
            if ((*(0x3B0BFFE) & 1) != 0) {
                x0 = orderTarget;
                x1 = asteroid;
                x19 = orderTarget;
                x2 = stack;
                x20 = asteroid;
                x21 = stack;
                goto L_215CCE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0BFFE) = 1;
            L_215CCE4:
            if (orderTarget == 0) goto L_215CF08;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215CF08;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215CD34;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215CD1C:
            if (MEM64(x10 - 0x8) == x1) goto L_215CD44;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215CD1C;
            }
            L_215CD34:
            il2cpp_helper_0xB00148(x19);
            goto L_215CD50;
            L_215CD44:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215CD50:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x24 = &slot(typeof(System.IDisposable));
                goto L_215CF0C;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215CD88:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215CDB8;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215CDA0:
            if (MEM64(x10 - 0x8) == x1) goto L_215CDC8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215CDA0;
            }
            L_215CDB8:
            il2cpp_helper_0xB00148(x19);
            goto L_215CDD4;
            L_215CDC8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215CDD4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215CE84;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_215CE14;
            }
            x0 = t3;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215CDFC:
            if (MEM64(x10 - 0x8) == x1) goto L_215CE24;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215CDFC;
            }
            L_215CE14:
            il2cpp_helper_0xB00148(x19);
            goto L_215CE30;
            L_215CE24:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215CE30:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_215CF00;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.HasMiningEquipment(t4);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_215CD88;
            }
            if (asteroid == 0) {
                x0 = t5;
                goto L_215CF04;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t4;
                x23 = MEM64(asteroid + 0x78);
                goto L_215CE6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t4;
            x23 = MEM64(asteroid + 0x78);
            L_215CE6C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMineAsteroids(x22, x21, x23, 0);
            goto L_215CD88;
            L_215CE84:
            x20 = 0;
            L_215CE88:
            if (x19 == 0) goto L_215CEE4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215CEBC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215CEA4:
            if (MEM64(x10 - 0x8) == x1) goto L_215CECC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215CEA4;
            }
            L_215CEBC:
            il2cpp_helper_0xB00148(x19);
            goto L_215CED8;
            L_215CECC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215CED8:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215CEE4:
            if (x20 != 0) goto L_215CF10;
            return;
            L_215CF00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215CF04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215CF08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215CF0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215CF10:
            il2cpp_helper_0xAF5570(x20);
            goto L_215CF30;
            L_215CF30:
            if (x1 != 1) {
                x21 = x0;
                goto L_215CF50;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_215CE88;
            L_215CF50:
            if (x19 == 0) {
                x20 = 0;
                goto L_215CFB0;
            }
            x20 = 0;
            L_215CF58:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215CF88;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215CF70:
            if (MEM64(x10 - 0x8) == x1) goto L_215CF98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215CF70;
            }
            L_215CF88:
            il2cpp_helper_0xB00148(x19);
            goto L_215CFA4;
            L_215CF98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215CFA4:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215CFB0:
            if (x20 != 0) goto L_215CFBC;
            _Unwind_Resume(x21);
            L_215CFBC:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215CF58;
            }
            x21 = x0;
            goto L_215CFB0;
        }

        // RVA: 0x215CFD4 Offset: 0x215CFD4
        public static void OrderScavenge(NewOrderTarget orderTarget, Sector sector, bool stack)
        {
            if ((*(0x3B0BFFF) & 1) != 0) {
                x0 = orderTarget;
                x1 = sector;
                x19 = orderTarget;
                x2 = stack;
                x20 = sector;
                goto L_215D040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0BFFF) = 1;
            L_215D040:
            if (orderTarget == 0) goto L_215D250;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215D250;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215D090;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215D078:
            if (MEM64(x10 - 0x8) == x1) goto L_215D0A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D078;
            }
            L_215D090:
            il2cpp_helper_0xB00148(x19);
            goto L_215D0AC;
            L_215D0A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D0AC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_215D254;
            }
            x0 = t2;
            x19 = t2;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215D0E0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215D110;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215D0F8:
            if (MEM64(x10 - 0x8) == x1) goto L_215D120;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D0F8;
            }
            L_215D110:
            il2cpp_helper_0xB00148(x19);
            goto L_215D12C;
            L_215D120:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D12C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215D1D0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215D16C;
            }
            x0 = t3;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215D154:
            if (MEM64(x10 - 0x8) == x1) goto L_215D17C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D154;
            }
            L_215D16C:
            il2cpp_helper_0xB00148(x19);
            goto L_215D188;
            L_215D17C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D188:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_215D24C;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.HasAnyShipGotATractorTurret(t4);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_215D0E0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_215D1BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_215D1BC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderScavenge(x21, sector, 0);
            goto L_215D0E0;
            L_215D1D0:
            x20 = 0;
            L_215D1D4:
            if (x19 == 0) goto L_215D230;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_215D208;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215D1F0:
            if (MEM64(x10 - 0x8) == x1) goto L_215D218;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D1F0;
            }
            L_215D208:
            il2cpp_helper_0xB00148(x19);
            goto L_215D224;
            L_215D218:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D224:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215D230:
            if (x20 != 0) goto L_215D258;
            return;
            L_215D24C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215D250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215D254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215D258:
            il2cpp_helper_0xAF5570(x20);
            goto L_215D274;
            L_215D274:
            if (x1 != 1) goto L_215D28C;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_215D1D4;
            L_215D28C:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_215D2F0;
            }
            x20 = 0;
            L_215D298:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_215D2C8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215D2B0:
            if (MEM64(x10 - 0x8) == x1) goto L_215D2D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D2B0;
            }
            L_215D2C8:
            il2cpp_helper_0xB00148(x19);
            goto L_215D2E4;
            L_215D2D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D2E4:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215D2F0:
            if (x20 != 0) goto L_215D2FC;
            _Unwind_Resume(x0);
            L_215D2FC:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_215D298;
            goto L_215D2F0;
        }

        // RVA: 0x215D314 Offset: 0x215D314
        public static void OrderScavenge(Fleet fleet, Sector sector, bool stack)
        {
            if ((*(0x3B0C000) & 1) != 0) {
                x1 = sector;
                x19 = fleet;
                x2 = stack;
                x20 = sector;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
                goto L_215D35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
            *(0x3B0C000) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ScavengeOrder>()));
            L_215D35C:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215D3AC;
            }
            MEM64(t1 + 0x60) = sector;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), sector);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_215D390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t1;
            L_215D390:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x21, 1); // tail call
            return;
            L_215D3AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215D3B0 Offset: 0x215D3B0
        internal static void OrderBuildStation(Fleet fleet, UnitClass unitClassToBuild, CustomUnitVariant customUnitVariant, Sector sector, Vector3 sectorPosition, bool stack)
        {
            if ((*(0x3B0C001) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = unitClassToBuild;
                x19 = sectorPosition;
                x2 = customUnitVariant;
                x20 = fleet;
                x22 = customUnitVariant;
                x23 = unitClassToBuild;
                x24 = sector;
                x25 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<BuildStationOrder>()));
                x3 = sector;
                x4 = sectorPosition;
                x5 = stack;
                goto L_215D420;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<BuildStationOrder>()));
            *(0x3B0C001) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x25 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<BuildStationOrder>()));
            L_215D420:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215D528;
            }
            MEM64(t1 + 0x60) = customUnitVariant;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), customUnitVariant);
            MEM64(t1 + 0x58) = unitClassToBuild;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), unitClassToBuild);
            MEM64(t1 + 0x68) = sector;
            IL2CPP_WRITE_BARRIER((t1 + 0x68), sector);
            MEM64((t1 + 0x68) + 0x8) = f10;
            MEM64((t1 + 0x68) + 0x10) = f9;
            MEM32((t1 + 0x68) + 0x10) = f8;
            MEM32((t1 + 0x68) - 0x14) = 1;
            if (fleet == 0) goto L_215D528;
            t2 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetCost(0, MEM64(fleet + 0x148), unitClassToBuild, customUnitVariant);
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.SetCreditsAndSetAsRestrictedSpend(t1, fleet, t2);
            t3 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(fleet);
            if (MEM64(fleet + 0x148) == 0) {
                x0 = t3;
                goto L_215D528;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(fleet + 0x148), (-t2), 0x11, 0, t3, 0, 0, 0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_215D4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t1;
            L_215D4FC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x21, (sectorPosition & 1)); // tail call
            return;
            L_215D528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215D52C Offset: 0x215D52C
        public static void OrderManualTrade(NewOrderTarget orderTarget, Unit buyLocation, Unit sellLocation, CargoClass cargoClass, bool stack)
        {
            if ((*(0x3B0C002) & 1) != 0) {
                x0 = orderTarget;
                x1 = buyLocation;
                x19 = orderTarget;
                x2 = sellLocation;
                x20 = cargoClass;
                x21 = sellLocation;
                x22 = buyLocation;
                x23 = stack;
                x3 = cargoClass;
                x4 = stack;
                goto L_215D5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C002) = 1;
            L_215D5A8:
            if (orderTarget == 0) goto L_215D7B0;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215D7B0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215D5F8;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215D5E0:
            if (MEM64(x10 - 0x8) == x1) goto L_215D608;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D5E0;
            }
            L_215D5F8:
            il2cpp_helper_0xB00148(x19);
            goto L_215D614;
            L_215D608:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D614:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x25 = &slot(typeof(System.IDisposable));
                goto L_215D7B4;
            }
            x0 = t2;
            x19 = t2;
            x23 = (stack & 1);
            x25 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x28 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215D64C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_215D67C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215D664:
            if (MEM64(x10 - 0x8) == x1) goto L_215D68C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D664;
            }
            L_215D67C:
            il2cpp_helper_0xB00148(x19);
            goto L_215D698;
            L_215D68C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D698:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215D730;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_215D6D8;
            }
            x0 = t3;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215D6C0:
            if (MEM64(x10 - 0x8) == x1) goto L_215D6E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D6C0;
            }
            L_215D6D8:
            il2cpp_helper_0xB00148(x19);
            goto L_215D6F4;
            L_215D6E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D6F4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t4;
                goto L_215D714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t4;
            L_215D714:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderManualTrade(x24, buyLocation, sellLocation, cargoClass, x23);
            goto L_215D64C;
            L_215D730:
            x20 = 0;
            L_215D734:
            if (x19 == 0) goto L_215D790;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215D768;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215D750:
            if (MEM64(x10 - 0x8) == x1) goto L_215D778;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D750;
            }
            L_215D768:
            il2cpp_helper_0xB00148(x19);
            goto L_215D784;
            L_215D778:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D784:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215D790:
            if (x20 != 0) goto L_215D7B8;
            return;
            L_215D7B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215D7B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215D7B8:
            il2cpp_helper_0xAF5570(x20);
            goto L_215D7CC;
            L_215D7CC:
            if (x1 != 1) {
                x21 = x0;
                goto L_215D7EC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_215D734;
            L_215D7EC:
            if (x19 == 0) {
                x20 = 0;
                goto L_215D84C;
            }
            x20 = 0;
            L_215D7F4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215D824;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215D80C:
            if (MEM64(x10 - 0x8) == x1) goto L_215D834;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215D80C;
            }
            L_215D824:
            il2cpp_helper_0xB00148(x19);
            goto L_215D840;
            L_215D834:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215D840:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215D84C:
            if (x20 != 0) goto L_215D858;
            _Unwind_Resume(x21);
            L_215D858:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215D7F4;
            }
            x21 = x0;
            goto L_215D84C;
        }

        // RVA: 0x215D870 Offset: 0x215D870
        public static void OrderManualTrade(Fleet fleet, Unit buyLocation, Unit sellLocation, CargoClass cargoClass, bool stack)
        {
            if ((*(0x3B0C003) & 1) != 0) {
                x1 = buyLocation;
                x19 = stack;
                x2 = sellLocation;
                x20 = fleet;
                x21 = cargoClass;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
                x23 = sellLocation;
                x25 = buyLocation;
                x26 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualTradeOrder>()));
                x3 = cargoClass;
                x4 = stack;
                goto L_215D8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualTradeOrder>()));
            *(0x3B0C003) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute));
            x26 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualTradeOrder>()));
            L_215D8E0:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_215D9A8;
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AITradeRoute.ctor(x0);
            if (buyLocation == 0) goto L_215D9A8;
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoTrader(buyLocation);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (sellLocation == 0) goto L_215D9A8;
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoTrader(sellLocation);
            MEM64(x0 + 0x28) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t3);
            MEM64(x0 + 0x20) = cargoClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), cargoClass);
            if (t1 == 0) goto L_215D9A8;
            MEM64(t1 + 0x60) = x0;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_215D984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_215D984:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (stack & 1)); // tail call
            return;
            L_215D9A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215D9AC Offset: 0x215D9AC
        public static void OrderTowUnit(NewOrderTarget orderTarget, Unit targetUnit, SectorTarget destination, bool stack)
        {
            if ((*(0x3B0C004) & 1) != 0) {
                x0 = orderTarget;
                x1 = targetUnit;
                x19 = orderTarget;
                x2 = destination;
                x20 = destination;
                x21 = targetUnit;
                x22 = stack;
                x3 = stack;
                goto L_215DA20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C004) = 1;
            L_215DA20:
            if (orderTarget == 0) goto L_215DC20;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215DC20;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215DA70;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215DA58:
            if (MEM64(x10 - 0x8) == x1) goto L_215DA80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215DA58;
            }
            L_215DA70:
            il2cpp_helper_0xB00148(x19);
            goto L_215DA8C;
            L_215DA80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215DA8C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x24 = &slot(typeof(System.IDisposable));
                goto L_215DC24;
            }
            x0 = t2;
            x19 = t2;
            x22 = (stack & 1);
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215DAC4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215DAF4;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215DADC:
            if (MEM64(x10 - 0x8) == x1) goto L_215DB04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215DADC;
            }
            L_215DAF4:
            il2cpp_helper_0xB00148(x19);
            goto L_215DB10;
            L_215DB04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215DB10:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215DBA4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_215DB50;
            }
            x0 = t3;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215DB38:
            if (MEM64(x10 - 0x8) == x1) goto L_215DB60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215DB38;
            }
            L_215DB50:
            il2cpp_helper_0xB00148(x19);
            goto L_215DB6C;
            L_215DB60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215DB6C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = t4;
                goto L_215DB8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = t4;
            L_215DB8C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderTowUnit(x23, targetUnit, destination, x22);
            goto L_215DAC4;
            L_215DBA4:
            x20 = 0;
            L_215DBA8:
            if (x19 == 0) goto L_215DC04;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215DBDC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215DBC4:
            if (MEM64(x10 - 0x8) == x1) goto L_215DBEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215DBC4;
            }
            L_215DBDC:
            il2cpp_helper_0xB00148(x19);
            goto L_215DBF8;
            L_215DBEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215DBF8:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215DC04:
            if (x20 != 0) goto L_215DC28;
            return;
            L_215DC20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215DC24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215DC28:
            il2cpp_helper_0xAF5570(x20);
            goto L_215DC3C;
            L_215DC3C:
            if (x1 != 1) {
                x21 = x0;
                goto L_215DC5C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_215DBA8;
            L_215DC5C:
            if (x19 == 0) {
                x20 = 0;
                goto L_215DCBC;
            }
            x20 = 0;
            L_215DC64:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215DC94;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215DC7C:
            if (MEM64(x10 - 0x8) == x1) goto L_215DCA4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215DC7C;
            }
            L_215DC94:
            il2cpp_helper_0xB00148(x19);
            goto L_215DCB0;
            L_215DCA4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215DCB0:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215DCBC:
            if (x20 != 0) goto L_215DCC8;
            _Unwind_Resume(x21);
            L_215DCC8:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215DC64;
            }
            x21 = x0;
            goto L_215DCBC;
        }

        // RVA: 0x215DCE0 Offset: 0x215DCE0
        public static void OrderTowUnit(Fleet fleet, Unit targetUnit, SectorTarget destination, bool stack)
        {
            if ((*(0x3B0C005) & 1) != 0) {
                x1 = targetUnit;
                x19 = stack;
                x2 = destination;
                x20 = fleet;
                x21 = destination;
                x22 = targetUnit;
                x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<TowOrder>()));
                x3 = stack;
                goto L_215DD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<TowOrder>()));
            *(0x3B0C005) = 1;
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<TowOrder>()));
            L_215DD34:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215DD98;
            }
            MEM64(t1 + 0x58) = targetUnit;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), targetUnit);
            MEM64(t1 + 0x60) = destination;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), destination);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x23 = t1;
                goto L_215DD78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x23 = t1;
            L_215DD78:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x23, (stack & 1)); // tail call
            return;
            L_215DD98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215DD9C Offset: 0x215DD9C
        public static void OrderClaimUnit(NewOrderTarget orderTarget, Unit unit, bool stack)
        {
            if ((*(0x3B0C006) & 1) != 0) {
                x0 = orderTarget;
                x1 = unit;
                x19 = orderTarget;
                x2 = stack;
                x20 = unit;
                x21 = stack;
                goto L_215DE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C006) = 1;
            L_215DE0C:
            if (orderTarget == 0) goto L_215E008;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215E008;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215DE5C;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215DE44:
            if (MEM64(x10 - 0x8) == x1) goto L_215DE6C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215DE44;
            }
            L_215DE5C:
            il2cpp_helper_0xB00148(x19);
            goto L_215DE78;
            L_215DE6C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215DE78:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_215E00C;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215DEB0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215DEE0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215DEC8:
            if (MEM64(x10 - 0x8) == x1) goto L_215DEF0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215DEC8;
            }
            L_215DEE0:
            il2cpp_helper_0xB00148(x19);
            goto L_215DEFC;
            L_215DEF0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215DEFC:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215DF8C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215DF3C;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215DF24:
            if (MEM64(x10 - 0x8) == x1) goto L_215DF4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215DF24;
            }
            L_215DF3C:
            il2cpp_helper_0xB00148(x19);
            goto L_215DF58;
            L_215DF4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215DF58:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_215DF78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_215DF78:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderClaimUnit(x22, unit, x21);
            goto L_215DEB0;
            L_215DF8C:
            x20 = 0;
            L_215DF90:
            if (x19 == 0) goto L_215DFEC;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215DFC4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215DFAC:
            if (MEM64(x10 - 0x8) == x1) goto L_215DFD4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215DFAC;
            }
            L_215DFC4:
            il2cpp_helper_0xB00148(x19);
            goto L_215DFE0;
            L_215DFD4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215DFE0:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215DFEC:
            if (x20 != 0) goto L_215E010;
            return;
            L_215E008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215E00C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215E010:
            il2cpp_helper_0xAF5570(x20);
            goto L_215E024;
            L_215E024:
            if (x1 != 1) {
                x21 = x0;
                goto L_215E044;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_215DF90;
            L_215E044:
            if (x19 == 0) {
                x20 = 0;
                goto L_215E0A4;
            }
            x20 = 0;
            L_215E04C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215E07C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215E064:
            if (MEM64(x10 - 0x8) == x1) goto L_215E08C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E064;
            }
            L_215E07C:
            il2cpp_helper_0xB00148(x19);
            goto L_215E098;
            L_215E08C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E098:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215E0A4:
            if (x20 != 0) goto L_215E0B0;
            _Unwind_Resume(x21);
            L_215E0B0:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215E04C;
            }
            x21 = x0;
            goto L_215E0A4;
        }

        // RVA: 0x215E0C8 Offset: 0x215E0C8
        public static void OrderClaimUnit(Fleet fleet, Unit unit, bool stack)
        {
            if ((*(0x3B0C007) & 1) != 0) {
                x1 = unit;
                x19 = stack;
                x2 = stack;
                x20 = fleet;
                x21 = unit;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ClaimUnitOrder>()));
                goto L_215E114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ClaimUnitOrder>()));
            *(0x3B0C007) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ClaimUnitOrder>()));
            L_215E114:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215E164;
            }
            MEM64(t1 + 0x58) = unit;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), unit);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_215E148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_215E148:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (stack & 1)); // tail call
            return;
            L_215E164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215E168 Offset: 0x215E168
        public static void OrderExploreSector(NewOrderTarget orderTarget, Sector selectedSector, bool stack)
        {
            if ((*(0x3B0C008) & 1) != 0) {
                x0 = orderTarget;
                x1 = selectedSector;
                x19 = orderTarget;
                x2 = stack;
                x20 = selectedSector;
                x21 = stack;
                goto L_215E1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C008) = 1;
            L_215E1D8:
            if (orderTarget == 0) goto L_215E3D4;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215E3D4;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215E228;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215E210:
            if (MEM64(x10 - 0x8) == x1) goto L_215E238;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E210;
            }
            L_215E228:
            il2cpp_helper_0xB00148(x19);
            goto L_215E244;
            L_215E238:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E244:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_215E3D8;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215E27C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215E2AC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215E294:
            if (MEM64(x10 - 0x8) == x1) goto L_215E2BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E294;
            }
            L_215E2AC:
            il2cpp_helper_0xB00148(x19);
            goto L_215E2C8;
            L_215E2BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E2C8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215E358;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215E308;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215E2F0:
            if (MEM64(x10 - 0x8) == x1) goto L_215E318;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E2F0;
            }
            L_215E308:
            il2cpp_helper_0xB00148(x19);
            goto L_215E324;
            L_215E318:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E324:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_215E344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_215E344:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderExploreSector(x22, selectedSector, x21);
            goto L_215E27C;
            L_215E358:
            x20 = 0;
            L_215E35C:
            if (x19 == 0) goto L_215E3B8;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215E390;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215E378:
            if (MEM64(x10 - 0x8) == x1) goto L_215E3A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E378;
            }
            L_215E390:
            il2cpp_helper_0xB00148(x19);
            goto L_215E3AC;
            L_215E3A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E3AC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215E3B8:
            if (x20 != 0) goto L_215E3DC;
            return;
            L_215E3D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215E3D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215E3DC:
            il2cpp_helper_0xAF5570(x20);
            goto L_215E3F0;
            L_215E3F0:
            if (x1 != 1) {
                x21 = x0;
                goto L_215E410;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_215E35C;
            L_215E410:
            if (x19 == 0) {
                x20 = 0;
                goto L_215E470;
            }
            x20 = 0;
            L_215E418:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215E448;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215E430:
            if (MEM64(x10 - 0x8) == x1) goto L_215E458;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E430;
            }
            L_215E448:
            il2cpp_helper_0xB00148(x19);
            goto L_215E464;
            L_215E458:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E464:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215E470:
            if (x20 != 0) goto L_215E47C;
            _Unwind_Resume(x21);
            L_215E47C:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215E418;
            }
            x21 = x0;
            goto L_215E470;
        }

        // RVA: 0x215E548 Offset: 0x215E548
        public static void OrderCollectCargo(NewOrderTarget orderTarget, Unit unit, bool stack)
        {
            if ((*(0x3B0C009) & 1) != 0) {
                x0 = orderTarget;
                x1 = unit;
                x19 = orderTarget;
                x2 = stack;
                x20 = unit;
                x21 = stack;
                goto L_215E5B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C009) = 1;
            L_215E5B8:
            if (orderTarget == 0) goto L_215E7CC;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215E7CC;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215E608;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215E5F0:
            if (MEM64(x10 - 0x8) == x1) goto L_215E618;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E5F0;
            }
            L_215E608:
            il2cpp_helper_0xB00148(x19);
            goto L_215E624;
            L_215E618:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E624:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_215E7D0;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215E65C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215E68C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215E674:
            if (MEM64(x10 - 0x8) == x1) goto L_215E69C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E674;
            }
            L_215E68C:
            il2cpp_helper_0xB00148(x19);
            goto L_215E6A8;
            L_215E69C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E6A8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215E74C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215E6E8;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215E6D0:
            if (MEM64(x10 - 0x8) == x1) goto L_215E6F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E6D0;
            }
            L_215E6E8:
            il2cpp_helper_0xB00148(x19);
            goto L_215E704;
            L_215E6F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E704:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_215E7C8;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.HasAnyShipGotATractorTurret(t4);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_215E65C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_215E738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_215E738:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderCollectCargo(x22, unit, x21);
            goto L_215E65C;
            L_215E74C:
            x20 = 0;
            L_215E750:
            if (x19 == 0) goto L_215E7AC;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215E784;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215E76C:
            if (MEM64(x10 - 0x8) == x1) goto L_215E794;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E76C;
            }
            L_215E784:
            il2cpp_helper_0xB00148(x19);
            goto L_215E7A0;
            L_215E794:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E7A0:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215E7AC:
            if (x20 != 0) goto L_215E7D4;
            return;
            L_215E7C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215E7CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215E7D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215E7D4:
            il2cpp_helper_0xAF5570(x20);
            goto L_215E7F0;
            L_215E7F0:
            if (x1 != 1) {
                x21 = x0;
                goto L_215E810;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_215E750;
            L_215E810:
            if (x19 == 0) {
                x20 = 0;
                goto L_215E870;
            }
            x20 = 0;
            L_215E818:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215E848;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215E830:
            if (MEM64(x10 - 0x8) == x1) goto L_215E858;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E830;
            }
            L_215E848:
            il2cpp_helper_0xB00148(x19);
            goto L_215E864;
            L_215E858:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215E864:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215E870:
            if (x20 != 0) goto L_215E87C;
            _Unwind_Resume(x21);
            L_215E87C:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215E818;
            }
            x21 = x0;
            goto L_215E870;
        }

        // RVA: 0x215E894 Offset: 0x215E894
        public static void OrderCollectCargo(Fleet fleet, Unit unit, bool stack)
        {
            if ((*(0x3B0C00A) & 1) != 0) {
                x1 = unit;
                x19 = stack;
                x2 = stack;
                x20 = fleet;
                x21 = unit;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CollectCargoOrder>()));
                goto L_215E8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CollectCargoOrder>()));
            *(0x3B0C00A) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CollectCargoOrder>()));
            L_215E8E0:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215E930;
            }
            MEM64(t1 + 0x58) = unit;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), unit);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_215E914;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_215E914:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (stack & 1)); // tail call
            return;
            L_215E930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215E494 Offset: 0x215E494
        public static void OrderExploreSector(Fleet fleet, Sector sector, bool stack)
        {
            if ((*(0x3B0C00B) & 1) != 0) {
                x1 = sector;
                x19 = stack;
                x2 = stack;
                x20 = fleet;
                x21 = sector;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreSectorOrder>()));
                goto L_215E4E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreSectorOrder>()));
            *(0x3B0C00B) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreSectorOrder>()));
            L_215E4E4:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215E544;
            }
            MEM64(t1 + 0x58) = sector;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), sector);
            MEM8((t1 + 0x58) - 0x30) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_215E524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_215E524:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (stack & 1)); // tail call
            return;
            L_215E544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215E934 Offset: 0x215E934
        internal static void OrderMoveToSector(NewOrderTarget orderTarget, Sector sector, bool stack)
        {
            if ((*(0x3B0C00C) & 1) != 0) {
                x0 = orderTarget;
                x1 = sector;
                x19 = orderTarget;
                x2 = stack;
                x20 = sector;
                goto L_215E9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C00C) = 1;
            L_215E9A0:
            if (orderTarget == 0) goto L_215EB98;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215EB98;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215E9F0;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215E9D8:
            if (MEM64(x10 - 0x8) == x1) goto L_215EA00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215E9D8;
            }
            L_215E9F0:
            il2cpp_helper_0xB00148(x19);
            goto L_215EA0C;
            L_215EA00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215EA0C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_215EB9C;
            }
            x0 = t2;
            x19 = t2;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215EA40:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215EA70;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215EA58:
            if (MEM64(x10 - 0x8) == x1) goto L_215EA80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215EA58;
            }
            L_215EA70:
            il2cpp_helper_0xB00148(x19);
            goto L_215EA8C;
            L_215EA80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215EA8C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215EB1C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215EACC;
            }
            x0 = t3;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215EAB4:
            if (MEM64(x10 - 0x8) == x1) goto L_215EADC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215EAB4;
            }
            L_215EACC:
            il2cpp_helper_0xB00148(x19);
            goto L_215EAE8;
            L_215EADC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215EAE8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_215EB08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_215EB08:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSector(x21, sector, 0);
            goto L_215EA40;
            L_215EB1C:
            x20 = 0;
            L_215EB20:
            if (x19 == 0) goto L_215EB7C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_215EB54;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215EB3C:
            if (MEM64(x10 - 0x8) == x1) goto L_215EB64;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215EB3C;
            }
            L_215EB54:
            il2cpp_helper_0xB00148(x19);
            goto L_215EB70;
            L_215EB64:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215EB70:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215EB7C:
            if (x20 != 0) goto L_215EBA0;
            return;
            L_215EB98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215EB9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215EBA0:
            il2cpp_helper_0xAF5570(x20);
            goto L_215EBB4;
            L_215EBB4:
            if (x1 != 1) goto L_215EBCC;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_215EB20;
            L_215EBCC:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_215EC30;
            }
            x20 = 0;
            L_215EBD8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_215EC08;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215EBF0:
            if (MEM64(x10 - 0x8) == x1) goto L_215EC18;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215EBF0;
            }
            L_215EC08:
            il2cpp_helper_0xB00148(x19);
            goto L_215EC24;
            L_215EC18:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215EC24:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215EC30:
            if (x20 != 0) goto L_215EC3C;
            _Unwind_Resume(x0);
            L_215EC3C:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_215EBD8;
            goto L_215EC30;
        }

        // RVA: 0x215EC54 Offset: 0x215EC54
        private static void OrderMoveToSector(Fleet fleet, Sector sector, bool stack)
        {
            if ((*(0x3B0C00D) & 1) != 0) {
                x1 = sector;
                x19 = fleet;
                x2 = stack;
                x20 = sector;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToSectorOrder>()));
                goto L_215EC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToSectorOrder>()));
            *(0x3B0C00D) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToSectorOrder>()));
            L_215EC9C:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215ECF8;
            }
            MEM64(t1 + 0x58) = sector;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), sector);
            MEM8((t1 + 0x58) - 0x30) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_215ECDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t1;
            L_215ECDC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x21, 1); // tail call
            return;
            L_215ECF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215ECFC Offset: 0x215ECFC
        public static void OrderReturnToBase(NewOrderTarget newOrderTarget, bool stack)
        {
            if ((*(0x3B0C00E) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = stack;
                x19 = newOrderTarget;
                x20 = stack;
                goto L_215ED68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C00E) = 1;
            L_215ED68:
            if (newOrderTarget == 0) goto L_215EF6C;
            if (MEM64(newOrderTarget + 0x30) == 0) {
                x19 = MEM64(newOrderTarget + 0x30);
                goto L_215EF6C;
            }
            if (MEM16(MEM64(MEM64(newOrderTarget + 0x30)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = MEM64(newOrderTarget + 0x30);
                goto L_215EDAC;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(MEM64(newOrderTarget + 0x30)) + 0xB0) + 8);
            x19 = MEM64(newOrderTarget + 0x30);
            x8 = MEM64(MEM64(newOrderTarget + 0x30));
            x9 = MEM16(MEM64(MEM64(newOrderTarget + 0x30)) + 0x12A);
            L_215ED94:
            if (MEM64(x10 - 0x8) == x1) goto L_215EDBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215ED94;
            }
            L_215EDAC:
            il2cpp_helper_0xB00148(x19);
            goto L_215EDC8;
            L_215EDBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215EDC8:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_215EF70;
            }
            x0 = t1;
            x19 = t1;
            x20 = (stack & 1);
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215EE00:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215EE30;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215EE18:
            if (MEM64(x10 - 0x8) == x1) goto L_215EE40;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215EE18;
            }
            L_215EE30:
            il2cpp_helper_0xB00148(x19);
            goto L_215EE4C;
            L_215EE40:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215EE4C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_215EEEC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215EE8C;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215EE74:
            if (MEM64(x10 - 0x8) == x1) goto L_215EE9C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215EE74;
            }
            L_215EE8C:
            il2cpp_helper_0xB00148(x19);
            goto L_215EEA8;
            L_215EE9C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215EEA8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_215EF68;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(t3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_215EE00;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_215EEDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_215EEDC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderReturnToBase(x21, x20);
            goto L_215EE00;
            L_215EEEC:
            x20 = 0;
            L_215EEF0:
            if (x19 == 0) goto L_215EF4C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_215EF24;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215EF0C:
            if (MEM64(x10 - 0x8) == x1) goto L_215EF34;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215EF0C;
            }
            L_215EF24:
            il2cpp_helper_0xB00148(x19);
            goto L_215EF40;
            L_215EF34:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215EF40:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215EF4C:
            if (x20 != 0) goto L_215EF74;
            return;
            L_215EF68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215EF6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215EF70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215EF74:
            il2cpp_helper_0xAF5570(x20);
            goto L_215EF90;
            L_215EF90:
            if (x1 != 1) goto L_215EFA8;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_215EEF0;
            L_215EFA8:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_215F00C;
            }
            x20 = 0;
            L_215EFB4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_215EFE4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215EFCC:
            if (MEM64(x10 - 0x8) == x1) goto L_215EFF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215EFCC;
            }
            L_215EFE4:
            il2cpp_helper_0xB00148(x19);
            goto L_215F000;
            L_215EFF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F000:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215F00C:
            if (x20 != 0) goto L_215F018;
            _Unwind_Resume(x0);
            L_215F018:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_215EFB4;
            goto L_215F00C;
        }

        // RVA: 0x215F030 Offset: 0x215F030
        public static void OrderReturnToBase(Fleet fleet, bool stack)
        {
            if ((*(0x3B0C00F) & 1) != 0) {
                x1 = stack;
                x19 = fleet;
                x20 = stack;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
                goto L_215F078;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
            *(0x3B0C00F) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
            L_215F078:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215F0C0;
            }
            MEM8(t1 + 0x28) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_215F0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t1;
            L_215F0A4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x21, (stack & 1)); // tail call
            return;
            L_215F0C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215F0C4 Offset: 0x215F0C4
        public static bool CanFleetTow(NewOrderTarget orderTarget)
        {
            if ((*(0x3B0C010) & 1) != 0) {
                x0 = orderTarget;
                x19 = orderTarget;
                x20 = 0x3b0c000;
                goto L_215F118;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0C010) = 1;
            x20 = 0x3b0c000;
            L_215F118:
            if (orderTarget == 0) goto L_215F300;
            if (MEM64(orderTarget + 0x20) == 0) {
                x19 = MEM64(orderTarget + 0x20);
                goto L_215F300;
            }
            if (MEM16(MEM64(MEM64(orderTarget + 0x20)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x19 = MEM64(orderTarget + 0x20);
                goto L_215F15C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(MEM64(orderTarget + 0x20)) + 0xB0) + 8);
            x19 = MEM64(orderTarget + 0x20);
            x8 = MEM64(MEM64(orderTarget + 0x20));
            x9 = MEM16(MEM64(MEM64(orderTarget + 0x20)) + 0x12A);
            L_215F144:
            if (MEM64(x10 - 0x8) == x1) goto L_215F16C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F144;
            }
            L_215F15C:
            il2cpp_helper_0xB00148(x19);
            goto L_215F178;
            L_215F16C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F178:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_215F304;
            }
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(System.Collections.IEnumerator));
            x21 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x22 = &slot(typeof(System.IDisposable));
            L_215F1A4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_215F1D4;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F1BC:
            if (MEM64(x10 - 0x8) == x1) goto L_215F1E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F1BC;
            }
            L_215F1D4:
            il2cpp_helper_0xB00148(x19);
            goto L_215F1F0;
            L_215F1E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F1F0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_215F278;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_215F230;
            }
            x0 = t2;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F218:
            if (MEM64(x10 - 0x8) == x1) goto L_215F240;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F218;
            }
            L_215F230:
            il2cpp_helper_0xB00148(x19);
            goto L_215F24C;
            L_215F240:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F24C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder.IsTractorerValid(t3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_215F1A4;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_215F288;
            }
            x0 = t4;
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_215F2E0;
            L_215F278:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_215F2E0;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_215F288:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_215F2B8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F2A0:
            if (MEM64(x10 - 0x8) == x1) goto L_215F2C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F2A0;
            }
            L_215F2B8:
            il2cpp_helper_0xB00148(x19);
            goto L_215F2D4;
            L_215F2C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F2D4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_215F2E0:
            if (x20 != 0) goto L_215F308;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_215F300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215F304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215F308:
            il2cpp_helper_0xAF5570(x20);
            goto L_215F31C;
            L_215F31C:
            if (x1 != 1) {
                x21 = x0;
                goto L_215F348;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                x23 = 0;
                goto L_215F288;
            }
            x0 = t7;
            x20 = MEM64(t6);
            x21 = 0;
            x23 = 0;
            goto L_215F2E0;
            L_215F348:
            if (x19 == 0) {
                x20 = 0;
                goto L_215F3A8;
            }
            x20 = 0;
            L_215F350:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_215F380;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F368:
            if (MEM64(x10 - 0x8) == x1) goto L_215F390;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F368;
            }
            L_215F380:
            il2cpp_helper_0xB00148(x19);
            goto L_215F39C;
            L_215F390:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F39C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215F3A8:
            if (x20 != 0) goto L_215F3B4;
            _Unwind_Resume(x21);
            L_215F3B4:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215F350;
            }
            x21 = x0;
            goto L_215F3A8;
        }

        // RVA: 0x215F3CC Offset: 0x215F3CC
        public static bool CanFleetFollowTarget(NewOrderTarget orderTarget, Unit targetUnit)
        {
            if ((*(0x3B0C011) & 1) != 0) {
                x1 = targetUnit;
                x19 = targetUnit;
                x20 = orderTarget;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_215F408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C011) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_215F408:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_215F418;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_215F418:
            t1 = UnityEngine.Object.op_Equality(targetUnit, 0);
            if ((t1 & 1) != 0) goto L_215F478;
            if (targetUnit == 0) {
                x0 = t1;
                goto L_215F48C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(targetUnit) + 0x178))(targetUnit, MEM64(MEM64(targetUnit) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) != 0) goto L_215F478;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(targetUnit);
            if (t3 != 1) goto L_215F478;
            if (orderTarget == 0) {
                x0 = t3;
                goto L_215F48C;
            }
            t4 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(orderTarget, targetUnit);
            x0 = ((-t4) & 1);
            goto L_215F47C;
            L_215F478:
            x0 = 0;
            L_215F47C:
            return x0;
            L_215F48C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215F490 Offset: 0x215F490
        internal static void OrderProtectTarget(NewOrderTarget newOrderTarget, SectorTarget target, bool stack)
        {
            if ((*(0x3B0C012) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = target;
                x19 = newOrderTarget;
                x2 = stack;
                x20 = target;
                x21 = stack;
                goto L_215F500;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C012) = 1;
            L_215F500:
            if (newOrderTarget == 0) goto L_215F6FC;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215F6FC;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215F550;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215F538:
            if (MEM64(x10 - 0x8) == x1) goto L_215F560;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F538;
            }
            L_215F550:
            il2cpp_helper_0xB00148(x19);
            goto L_215F56C;
            L_215F560:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F56C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_215F700;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215F5A4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215F5D4;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F5BC:
            if (MEM64(x10 - 0x8) == x1) goto L_215F5E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F5BC;
            }
            L_215F5D4:
            il2cpp_helper_0xB00148(x19);
            goto L_215F5F0;
            L_215F5E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F5F0:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215F680;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215F630;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F618:
            if (MEM64(x10 - 0x8) == x1) goto L_215F640;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F618;
            }
            L_215F630:
            il2cpp_helper_0xB00148(x19);
            goto L_215F64C;
            L_215F640:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F64C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_215F66C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_215F66C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderProtectTarget(x22, target, x21);
            goto L_215F5A4;
            L_215F680:
            x20 = 0;
            L_215F684:
            if (x19 == 0) goto L_215F6E0;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215F6B8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F6A0:
            if (MEM64(x10 - 0x8) == x1) goto L_215F6C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F6A0;
            }
            L_215F6B8:
            il2cpp_helper_0xB00148(x19);
            goto L_215F6D4;
            L_215F6C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F6D4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215F6E0:
            if (x20 != 0) goto L_215F704;
            return;
            L_215F6FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215F700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215F704:
            il2cpp_helper_0xAF5570(x20);
            goto L_215F718;
            L_215F718:
            if (x1 != 1) {
                x21 = x0;
                goto L_215F738;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_215F684;
            L_215F738:
            if (x19 == 0) {
                x20 = 0;
                goto L_215F798;
            }
            x20 = 0;
            L_215F740:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215F770;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F758:
            if (MEM64(x10 - 0x8) == x1) goto L_215F780;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F758;
            }
            L_215F770:
            il2cpp_helper_0xB00148(x19);
            goto L_215F78C;
            L_215F780:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F78C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215F798:
            if (x20 != 0) goto L_215F7A4;
            _Unwind_Resume(x21);
            L_215F7A4:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215F740;
            }
            x21 = x0;
            goto L_215F798;
        }

        // RVA: 0x215F7BC Offset: 0x215F7BC
        public static void OrderProtectTarget(Fleet orderedFleet, SectorTarget target, bool stack)
        {
            if ((*(0x3B0C013) & 1) != 0) {
                x1 = target;
                x19 = stack;
                x2 = stack;
                x20 = orderedFleet;
                x21 = target;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ProtectOrder>()));
                goto L_215F80C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ProtectOrder>()));
            *(0x3B0C013) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ProtectOrder>()));
            L_215F80C:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215F870;
            }
            MEM64(t1 + 0x70) = target;
            IL2CPP_WRITE_BARRIER((t1 + 0x70), target);
            MEM8((t1 + 0x70) - 0x17) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_215F850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_215F850:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(orderedFleet, x22, (stack & 1)); // tail call
            return;
            L_215F870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215F874 Offset: 0x215F874
        public static void OrderMergeWithFleet(NewOrderTarget newOrderTarget, Fleet targetFleet, bool stack)
        {
            if ((*(0x3B0C014) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = targetFleet;
                x19 = newOrderTarget;
                x2 = stack;
                x20 = targetFleet;
                x21 = stack;
                goto L_215F8E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C014) = 1;
            L_215F8E4:
            if (newOrderTarget == 0) goto L_215FAE0;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215FAE0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215F934;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215F91C:
            if (MEM64(x10 - 0x8) == x1) goto L_215F944;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F91C;
            }
            L_215F934:
            il2cpp_helper_0xB00148(x19);
            goto L_215F950;
            L_215F944:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F950:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_215FAE4;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_215F988:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_215F9B8;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F9A0:
            if (MEM64(x10 - 0x8) == x1) goto L_215F9C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F9A0;
            }
            L_215F9B8:
            il2cpp_helper_0xB00148(x19);
            goto L_215F9D4;
            L_215F9C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215F9D4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215FA64;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_215FA14;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215F9FC:
            if (MEM64(x10 - 0x8) == x1) goto L_215FA24;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215F9FC;
            }
            L_215FA14:
            il2cpp_helper_0xB00148(x19);
            goto L_215FA30;
            L_215FA24:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215FA30:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_215FA50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_215FA50:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMergeWithFleet(x22, targetFleet, x21);
            goto L_215F988;
            L_215FA64:
            x20 = 0;
            L_215FA68:
            if (x19 == 0) goto L_215FAC4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215FA9C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215FA84:
            if (MEM64(x10 - 0x8) == x1) goto L_215FAAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215FA84;
            }
            L_215FA9C:
            il2cpp_helper_0xB00148(x19);
            goto L_215FAB8;
            L_215FAAC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215FAB8:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215FAC4:
            if (x20 != 0) goto L_215FAE8;
            return;
            L_215FAE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215FAE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215FAE8:
            il2cpp_helper_0xAF5570(x20);
            goto L_215FAFC;
            L_215FAFC:
            if (x1 != 1) {
                x21 = x0;
                goto L_215FB1C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_215FA68;
            L_215FB1C:
            if (x19 == 0) {
                x20 = 0;
                goto L_215FB7C;
            }
            x20 = 0;
            L_215FB24:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_215FB54;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215FB3C:
            if (MEM64(x10 - 0x8) == x1) goto L_215FB64;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215FB3C;
            }
            L_215FB54:
            il2cpp_helper_0xB00148(x19);
            goto L_215FB70;
            L_215FB64:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215FB70:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215FB7C:
            if (x20 != 0) goto L_215FB88;
            _Unwind_Resume(x21);
            L_215FB88:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_215FB24;
            }
            x21 = x0;
            goto L_215FB7C;
        }

        // RVA: 0x215FBA0 Offset: 0x215FBA0
        public static void OrderMergeWithFleet(Fleet orderedFleet, Fleet targetFleet, bool stack)
        {
            if ((*(0x3B0C015) & 1) != 0) {
                x1 = targetFleet;
                x19 = stack;
                x2 = stack;
                x20 = orderedFleet;
                x21 = targetFleet;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<JoinFleetOrder>()));
                goto L_215FBEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<JoinFleetOrder>()));
            *(0x3B0C015) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<JoinFleetOrder>()));
            L_215FBEC:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_215FC3C;
            }
            MEM64(t1 + 0x58) = targetFleet;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), targetFleet);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_215FC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_215FC20:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(orderedFleet, x22, (stack & 1)); // tail call
            return;
            L_215FC3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215FC40 Offset: 0x215FC40
        public static void OrderTransportPassengers(NewOrderTarget newOrderTarget, bool stack)
        {
            if ((*(0x3B0C016) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = stack;
                x19 = newOrderTarget;
                x20 = stack;
                goto L_215FCE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c.<OrderTransportPassengers>b__27_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
            *(0x3B0C016) = 1;
            L_215FCE0:
            if (newOrderTarget == 0) goto L_215FF98;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_215FF98;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_215FD30;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_215FD18:
            if (MEM64(x10 - 0x8) == x1) goto L_215FD40;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215FD18;
            }
            L_215FD30:
            il2cpp_helper_0xB00148(x19);
            goto L_215FD4C;
            L_215FD40:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215FD4C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_215FF9C;
            }
            x0 = t2;
            x19 = t2;
            x20 = (stack & 1);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x28 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
            L_215FD8C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_215FDBC;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215FDA4:
            if (MEM64(x10 - 0x8) == x1) goto L_215FDCC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215FDA4;
            }
            L_215FDBC:
            il2cpp_helper_0xB00148(x19);
            goto L_215FDD8;
            L_215FDCC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215FDD8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_215FF08;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_215FE18;
            }
            x0 = t3;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215FE00:
            if (MEM64(x10 - 0x8) == x1) goto L_215FE28;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215FE00;
            }
            L_215FE18:
            il2cpp_helper_0xB00148(x19);
            goto L_215FE34;
            L_215FE28:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215FE34:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_215FF90;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = t4;
                x22 = MEM64(t4 + 0x128);
                x8 = MEM64(x28);
                goto L_215FE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = t4;
            x22 = MEM64(t4 + 0x128);
            x8 = MEM64(x28);
            L_215FE64:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_215FED4;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_215FE84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x28);
            L_215FE84:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitComponentHolder, bool>));
            if (x0 == 0) goto L_215FF94;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c.<OrderTransportPassengers>b__27_0()));
            MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x28) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_215FED4:
            t5 = System.Linq.Enumerable.Any<object>(x22, x23);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_215FD8C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_215FEF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_215FEF8:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderTransportPassengers(x21, x20);
            goto L_215FD8C;
            L_215FF08:
            x20 = 0;
            L_215FF0C:
            if (x19 == 0) goto L_215FF70;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_215FF48;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_215FF30:
            if (MEM64(x10 - 0x8) == x1) goto L_215FF58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215FF30;
            }
            L_215FF48:
            il2cpp_helper_0xB00148(x19);
            goto L_215FF64;
            L_215FF58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_215FF64:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_215FF70:
            if (x20 != 0) goto L_215FFA0;
            return;
            L_215FF90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215FF94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215FF98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215FF9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_215FFA0:
            il2cpp_helper_0xAF5570(x20);
            goto L_215FFD0;
            L_215FFD0:
            if (x1 != 1) goto L_215FFE8;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_215FF0C;
            L_215FFE8:
            if (x19 == 0) {
                x20 = 0;
                x21 = x0;
                goto L_2160054;
            }
            L_215FFF4:
            il2cpp_helper_0x2174EE0(x0); // tail call
            return;
            L_2160054:
            if (x20 != 0) goto L_2160060;
            _Unwind_Resume(x21);
            L_2160060:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) goto L_215FFF4;
            x21 = x0;
            goto L_2160054;
        }

        // RVA: 0x2160078 Offset: 0x2160078
        public static void OrderTransportPassengers(Fleet orderedFleet, bool stack)
        {
            if ((*(0x3B0C017) & 1) != 0) {
                x1 = stack;
                x19 = orderedFleet;
                x20 = stack;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTransportPassengersOrder>()));
                goto L_21600C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTransportPassengersOrder>()));
            *(0x3B0C017) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTransportPassengersOrder>()));
            L_21600C0:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2160108;
            }
            MEM8(t1 + 0x28) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_21600EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t1;
            L_21600EC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(orderedFleet, x21, (stack & 1)); // tail call
            return;
            L_2160108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216010C Offset: 0x216010C
        public static NpcPilot FindNpcPilot(Unit unit)
        {
            if ((*(0x3B0C018) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_2160170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C018) = 1;
            L_2160170:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_21602B4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2160198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2160198:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_2160298;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_21601D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_21601D8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21601FC;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
            x0 = t4;
            goto L_2160298;
            L_21601FC:
            if (MEM64(unit + 0x88) == 0) goto L_21602B4;
            if (MEM64(MEM64(unit + 0x88) + 0xE0) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xE0);
                goto L_21602B4;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0xE0));
            x0 = t5;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.MoveNext()));
            L_2160230:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_216027C;
            }
            if (x23 == 0) {
                x0 = t6;
                goto L_21602AC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x58);
                goto L_216025C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x23 + 0x58);
            L_216025C:
            t7 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2160230;
            }
            x0 = t7;
            x19 = MEM64(x23 + 0x58);
            x21 = 6;
            goto L_2160284;
            L_216027C:
            x19 = 0;
            x21 = 7;
            L_2160284:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2160290:
            x0 = (x21 == 6 ? x19 : 0);
            L_2160298:
            return x0;
            L_21602AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_21602B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21602C8;
            L_21602C8:
            if (x1 != 1) {
                x19 = x0;
                goto L_2160300;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t8) != 0) {
                x20 = MEM64(t8);
                goto L_2160308;
            }
            x19 = 0;
            x21 = 0;
            goto L_2160290;
            L_2160300:
            x20 = 0;
            goto L_2160314;
            L_2160308:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2160314:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_216032C;
            _Unwind_Resume(x19);
            L_216032C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2160338 Offset: 0x2160338
        public static void OrderRepairAtNearest(NewOrderTarget orderTarget, bool stack)
        {
            if ((*(0x3B0C019) & 1) != 0) {
                x0 = orderTarget;
                x1 = stack;
                x19 = orderTarget;
                x20 = 0x3b0c000;
                goto L_216039C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C019) = 1;
            x20 = 0x3b0c000;
            L_216039C:
            if (orderTarget == 0) goto L_216058C;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_216058C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_21603EC;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21603D4:
            if (MEM64(x10 - 0x8) == x1) goto L_21603FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21603D4;
            }
            L_21603EC:
            il2cpp_helper_0xB00148(x19);
            goto L_2160408;
            L_21603FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160408:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x21 = &slot(typeof(System.IDisposable));
                goto L_2160590;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_216043C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_216046C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2160454:
            if (MEM64(x10 - 0x8) == x1) goto L_216047C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160454;
            }
            L_216046C:
            il2cpp_helper_0xB00148(x19);
            goto L_2160488;
            L_216047C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160488:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2160514;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21604C8;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21604B0:
            if (MEM64(x10 - 0x8) == x1) goto L_21604D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21604B0;
            }
            L_21604C8:
            il2cpp_helper_0xB00148(x19);
            goto L_21604E4;
            L_21604D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21604E4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t4;
                goto L_2160504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t4;
            L_2160504:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderRepairAtNearest(x20, 0);
            goto L_216043C;
            L_2160514:
            x20 = 0;
            L_2160518:
            if (x19 == 0) goto L_2160574;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_216054C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2160534:
            if (MEM64(x10 - 0x8) == x1) goto L_216055C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160534;
            }
            L_216054C:
            il2cpp_helper_0xB00148(x19);
            goto L_2160568;
            L_216055C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160568:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2160574:
            if (x20 != 0) goto L_2160594;
            return;
            L_216058C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2160590:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2160594:
            il2cpp_helper_0xAF5570(x20);
            goto L_21605A8;
            L_21605A8:
            if (x1 != 1) goto L_21605C0;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2160518;
            L_21605C0:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_2160624;
            }
            x20 = 0;
            L_21605CC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21605FC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21605E4:
            if (MEM64(x10 - 0x8) == x1) goto L_216060C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21605E4;
            }
            L_21605FC:
            il2cpp_helper_0xB00148(x19);
            goto L_2160618;
            L_216060C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160618:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2160624:
            if (x20 != 0) goto L_2160630;
            _Unwind_Resume(x0);
            L_2160630:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_21605CC;
            goto L_2160624;
        }

        // RVA: 0x2160648 Offset: 0x2160648
        private static void OrderRepairAtNearest(Fleet fleet, bool stack)
        {
            if ((*(0x3B0C01A) & 1) != 0) {
                x1 = stack;
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RepairAtNearestStationOrder>()));
                goto L_2160688;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RepairAtNearestStationOrder>()));
            *(0x3B0C01A) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RepairAtNearestStationOrder>()));
            L_2160688:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_21606CC;
            }
            MEM8(t1 + 0x28) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_21606B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_21606B4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x20, 1); // tail call
            return;
            L_21606CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21606D0 Offset: 0x21606D0
        public static void OrderSellShipAtNearest(NewOrderTarget orderTarget, bool stack)
        {
            if ((*(0x3B0C01B) & 1) != 0) {
                x0 = orderTarget;
                x1 = stack;
                x19 = orderTarget;
                x20 = 0x3b0c000;
                goto L_2160734;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C01B) = 1;
            x20 = 0x3b0c000;
            L_2160734:
            if (orderTarget == 0) goto L_2160924;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_2160924;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2160784;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_216076C:
            if (MEM64(x10 - 0x8) == x1) goto L_2160794;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216076C;
            }
            L_2160784:
            il2cpp_helper_0xB00148(x19);
            goto L_21607A0;
            L_2160794:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21607A0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x21 = &slot(typeof(System.IDisposable));
                goto L_2160928;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21607D4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2160804;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21607EC:
            if (MEM64(x10 - 0x8) == x1) goto L_2160814;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21607EC;
            }
            L_2160804:
            il2cpp_helper_0xB00148(x19);
            goto L_2160820;
            L_2160814:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160820:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21608AC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2160860;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2160848:
            if (MEM64(x10 - 0x8) == x1) goto L_2160870;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160848;
            }
            L_2160860:
            il2cpp_helper_0xB00148(x19);
            goto L_216087C;
            L_2160870:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216087C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t4;
                goto L_216089C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t4;
            L_216089C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderSellShipAtNearest(x20, 0);
            goto L_21607D4;
            L_21608AC:
            x20 = 0;
            L_21608B0:
            if (x19 == 0) goto L_216090C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_21608E4;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21608CC:
            if (MEM64(x10 - 0x8) == x1) goto L_21608F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21608CC;
            }
            L_21608E4:
            il2cpp_helper_0xB00148(x19);
            goto L_2160900;
            L_21608F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160900:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_216090C:
            if (x20 != 0) goto L_216092C;
            return;
            L_2160924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2160928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216092C:
            il2cpp_helper_0xAF5570(x20);
            goto L_2160940;
            L_2160940:
            if (x1 != 1) goto L_2160958;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_21608B0;
            L_2160958:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_21609BC;
            }
            x20 = 0;
            L_2160964:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2160994;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216097C:
            if (MEM64(x10 - 0x8) == x1) goto L_21609A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216097C;
            }
            L_2160994:
            il2cpp_helper_0xB00148(x19);
            goto L_21609B0;
            L_21609A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21609B0:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21609BC:
            if (x20 != 0) goto L_21609C8;
            _Unwind_Resume(x0);
            L_21609C8:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_2160964;
            goto L_21609BC;
        }

        // RVA: 0x21609E0 Offset: 0x21609E0
        public static void OrderSellShipAtNearest(Fleet fleet, bool stack)
        {
            if ((*(0x3B0C01C) & 1) != 0) {
                x1 = stack;
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellShipAtNearestOrder>()));
                goto L_2160A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellShipAtNearestOrder>()));
            *(0x3B0C01C) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellShipAtNearestOrder>()));
            L_2160A20:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2160A64;
            }
            MEM8(t1 + 0x28) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_2160A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_2160A4C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x20, 1); // tail call
            return;
            L_2160A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2160A68 Offset: 0x2160A68
        public static void OrderManualSellShip(NewOrderTarget orderTarget, Unit shipTrader, bool stack)
        {
            if ((*(0x3B0C01D) & 1) != 0) {
                x0 = orderTarget;
                x1 = shipTrader;
                x19 = orderTarget;
                x2 = stack;
                x20 = shipTrader;
                goto L_2160AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C01D) = 1;
            L_2160AD4:
            if (orderTarget == 0) goto L_2160CCC;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_2160CCC;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2160B24;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2160B0C:
            if (MEM64(x10 - 0x8) == x1) goto L_2160B34;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160B0C;
            }
            L_2160B24:
            il2cpp_helper_0xB00148(x19);
            goto L_2160B40;
            L_2160B34:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160B40:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_2160CD0;
            }
            x0 = t2;
            x19 = t2;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2160B74:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2160BA4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2160B8C:
            if (MEM64(x10 - 0x8) == x1) goto L_2160BB4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160B8C;
            }
            L_2160BA4:
            il2cpp_helper_0xB00148(x19);
            goto L_2160BC0;
            L_2160BB4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160BC0:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2160C50;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2160C00;
            }
            x0 = t3;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2160BE8:
            if (MEM64(x10 - 0x8) == x1) goto L_2160C10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160BE8;
            }
            L_2160C00:
            il2cpp_helper_0xB00148(x19);
            goto L_2160C1C;
            L_2160C10:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160C1C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_2160C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_2160C3C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderManualSellShip(x21, shipTrader, 0);
            goto L_2160B74;
            L_2160C50:
            x20 = 0;
            L_2160C54:
            if (x19 == 0) goto L_2160CB0;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2160C88;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2160C70:
            if (MEM64(x10 - 0x8) == x1) goto L_2160C98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160C70;
            }
            L_2160C88:
            il2cpp_helper_0xB00148(x19);
            goto L_2160CA4;
            L_2160C98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160CA4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2160CB0:
            if (x20 != 0) goto L_2160CD4;
            return;
            L_2160CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2160CD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2160CD4:
            il2cpp_helper_0xAF5570(x20);
            goto L_2160CE8;
            L_2160CE8:
            if (x1 != 1) goto L_2160D00;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2160C54;
            L_2160D00:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_2160D64;
            }
            x20 = 0;
            L_2160D0C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2160D3C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2160D24:
            if (MEM64(x10 - 0x8) == x1) goto L_2160D4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160D24;
            }
            L_2160D3C:
            il2cpp_helper_0xB00148(x19);
            goto L_2160D58;
            L_2160D4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160D58:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2160D64:
            if (x20 != 0) goto L_2160D70;
            _Unwind_Resume(x0);
            L_2160D70:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_2160D0C;
            goto L_2160D64;
        }

        // RVA: 0x2160D88 Offset: 0x2160D88
        public static void OrderManualSellShip(Fleet fleet, Unit shipTrader, bool stack)
        {
            if ((*(0x3B0C01E) & 1) != 0) {
                x1 = shipTrader;
                x19 = fleet;
                x2 = stack;
                x20 = shipTrader;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualSellShipOrder>()));
                goto L_2160DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualSellShipOrder>()));
            *(0x3B0C01E) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualSellShipOrder>()));
            L_2160DD0:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2160E2C;
            }
            MEM64(t1 + 0x58) = shipTrader;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), shipTrader);
            MEM8((t1 + 0x58) - 0x30) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_2160E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t1;
            L_2160E10:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x21, 1); // tail call
            return;
            L_2160E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2160E30 Offset: 0x2160E30
        public static void OrderRepairAt(NewOrderTarget newOrderTarget, Unit repairLocation, bool stack)
        {
            if ((*(0x3B0C01F) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = repairLocation;
                x19 = newOrderTarget;
                x2 = stack;
                x20 = repairLocation;
                x21 = stack;
                goto L_2160EA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C01F) = 1;
            L_2160EA0:
            if (newOrderTarget == 0) goto L_216109C;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_216109C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2160EF0;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2160ED8:
            if (MEM64(x10 - 0x8) == x1) goto L_2160F00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160ED8;
            }
            L_2160EF0:
            il2cpp_helper_0xB00148(x19);
            goto L_2160F0C;
            L_2160F00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160F0C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21610A0;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2160F44:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2160F74;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2160F5C:
            if (MEM64(x10 - 0x8) == x1) goto L_2160F84;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160F5C;
            }
            L_2160F74:
            il2cpp_helper_0xB00148(x19);
            goto L_2160F90;
            L_2160F84:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160F90:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2161020;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2160FD0;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2160FB8:
            if (MEM64(x10 - 0x8) == x1) goto L_2160FE0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2160FB8;
            }
            L_2160FD0:
            il2cpp_helper_0xB00148(x19);
            goto L_2160FEC;
            L_2160FE0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2160FEC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_216100C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_216100C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderRepairAt(x22, repairLocation, x21);
            goto L_2160F44;
            L_2161020:
            x20 = 0;
            L_2161024:
            if (x19 == 0) goto L_2161080;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2161058;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2161040:
            if (MEM64(x10 - 0x8) == x1) goto L_2161068;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2161040;
            }
            L_2161058:
            il2cpp_helper_0xB00148(x19);
            goto L_2161074;
            L_2161068:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161074:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2161080:
            if (x20 != 0) goto L_21610A4;
            return;
            L_216109C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21610A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21610A4:
            il2cpp_helper_0xAF5570(x20);
            goto L_21610B8;
            L_21610B8:
            if (x1 != 1) {
                x21 = x0;
                goto L_21610D8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2161024;
            L_21610D8:
            if (x19 == 0) {
                x20 = 0;
                goto L_2161138;
            }
            x20 = 0;
            L_21610E0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2161110;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21610F8:
            if (MEM64(x10 - 0x8) == x1) goto L_2161120;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21610F8;
            }
            L_2161110:
            il2cpp_helper_0xB00148(x19);
            goto L_216112C;
            L_2161120:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216112C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2161138:
            if (x20 != 0) goto L_2161144;
            _Unwind_Resume(x21);
            L_2161144:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21610E0;
            }
            x21 = x0;
            goto L_2161138;
        }

        // RVA: 0x216115C Offset: 0x216115C
        public static void OrderRepairAt(Fleet fleet, Unit repairLocation, bool stack)
        {
            if ((*(0x3B0C020) & 1) != 0) {
                x1 = repairLocation;
                x19 = stack;
                x2 = stack;
                x20 = fleet;
                x21 = repairLocation;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRepairFleetOrder>()));
                goto L_21611AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRepairFleetOrder>()));
            *(0x3B0C020) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRepairFleetOrder>()));
            L_21611AC:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_216120C;
            }
            MEM64(t1 + 0x58) = repairLocation;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), repairLocation);
            MEM8((t1 + 0x58) - 0x30) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_21611EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_21611EC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (stack & 1)); // tail call
            return;
            L_216120C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2161210 Offset: 0x2161210
        public static void OrderRearmAt(NewOrderTarget newOrderTarget, Unit rearmLocation, float equipmentUsage01, bool stack)
        {
            if ((*(0x3B0C021) & 1) != 0) {
                f8 = f0;
                x0 = newOrderTarget;
                x1 = rearmLocation;
                x19 = newOrderTarget;
                x2 = equipmentUsage01;
                x20 = rearmLocation;
                x21 = equipmentUsage01;
                x3 = stack;
                goto L_2161288;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C021) = 1;
            f8 = f0;
            L_2161288:
            if (newOrderTarget == 0) goto L_216148C;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_216148C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_21612D8;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21612C0:
            if (MEM64(x10 - 0x8) == x1) goto L_21612E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21612C0;
            }
            L_21612D8:
            il2cpp_helper_0xB00148(x19);
            goto L_21612F4;
            L_21612E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21612F4:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2161490;
            }
            x0 = t2;
            x19 = t2;
            x21 = (equipmentUsage01 & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_216132C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_216135C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2161344:
            if (MEM64(x10 - 0x8) == x1) goto L_216136C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2161344;
            }
            L_216135C:
            il2cpp_helper_0xB00148(x19);
            goto L_2161378;
            L_216136C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161378:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_216140C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21613B8;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21613A0:
            if (MEM64(x10 - 0x8) == x1) goto L_21613C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21613A0;
            }
            L_21613B8:
            il2cpp_helper_0xB00148(x19);
            goto L_21613D4;
            L_21613C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21613D4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_21613F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_21613F4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderRearmAt(x22, rearmLocation, x21, x3);
            goto L_216132C;
            L_216140C:
            x20 = 0;
            L_2161410:
            if (x19 == 0) goto L_216146C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2161444;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216142C:
            if (MEM64(x10 - 0x8) == x1) goto L_2161454;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216142C;
            }
            L_2161444:
            il2cpp_helper_0xB00148(x19);
            goto L_2161460;
            L_2161454:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161460:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_216146C:
            if (x20 != 0) goto L_2161494;
            return;
            L_216148C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2161490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2161494:
            il2cpp_helper_0xAF5570(x20);
            goto L_21614A8;
            L_21614A8:
            if (x1 != 1) {
                x21 = x0;
                goto L_21614C8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2161410;
            L_21614C8:
            if (x19 == 0) {
                x20 = 0;
                goto L_2161528;
            }
            x20 = 0;
            L_21614D0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2161500;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21614E8:
            if (MEM64(x10 - 0x8) == x1) goto L_2161510;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21614E8;
            }
            L_2161500:
            il2cpp_helper_0xB00148(x19);
            goto L_216151C;
            L_2161510:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216151C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2161528:
            if (x20 != 0) goto L_2161534;
            _Unwind_Resume(x21);
            L_2161534:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21614D0;
            }
            x21 = x0;
            goto L_2161528;
        }

        // RVA: 0x216154C Offset: 0x216154C
        public static void OrderRearmAt(Fleet fleet, Unit rearmLocation, float equipmentUsage01, bool stack)
        {
            if ((*(0x3B0C022) & 1) != 0) {
                f8 = f0;
                x1 = rearmLocation;
                x19 = equipmentUsage01;
                x2 = equipmentUsage01;
                x20 = fleet;
                x21 = rearmLocation;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRearmOrder>()));
                x3 = stack;
                goto L_21615A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRearmOrder>()));
            *(0x3B0C022) = 1;
            f8 = f0;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRearmOrder>()));
            L_21615A4:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_216160C;
            }
            MEM64(t1 + 0x60) = rearmLocation;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), rearmLocation);
            MEM8((t1 + 0x60) - 0x38) = 0;
            MEM32((t1 + 0x60) - 0x8) = f8;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_21615E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_21615E8:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (equipmentUsage01 & 1)); // tail call
            return;
            L_216160C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2161610 Offset: 0x2161610
        public static void OrderRearmAtNearest(NewOrderTarget newOrderTarget, float equipmentUsage01, bool stack)
        {
            if ((*(0x3B0C023) & 1) != 0) {
                f8 = f0;
                x0 = newOrderTarget;
                x1 = equipmentUsage01;
                x19 = newOrderTarget;
                x2 = stack;
                x20 = equipmentUsage01;
                goto L_2161680;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C023) = 1;
            f8 = f0;
            L_2161680:
            if (newOrderTarget == 0) goto L_216187C;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_216187C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_21616D0;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21616B8:
            if (MEM64(x10 - 0x8) == x1) goto L_21616E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21616B8;
            }
            L_21616D0:
            il2cpp_helper_0xB00148(x19);
            goto L_21616EC;
            L_21616E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21616EC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_2161880;
            }
            x0 = t2;
            x19 = t2;
            x20 = (equipmentUsage01 & 1);
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2161724:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2161754;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216173C:
            if (MEM64(x10 - 0x8) == x1) goto L_2161764;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216173C;
            }
            L_2161754:
            il2cpp_helper_0xB00148(x19);
            goto L_2161770;
            L_2161764:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161770:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2161800;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21617B0;
            }
            x0 = t3;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2161798:
            if (MEM64(x10 - 0x8) == x1) goto L_21617C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2161798;
            }
            L_21617B0:
            il2cpp_helper_0xB00148(x19);
            goto L_21617CC;
            L_21617C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21617CC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_21617EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_21617EC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderRearmAtNearest(x21, x20, x2);
            goto L_2161724;
            L_2161800:
            x20 = 0;
            L_2161804:
            if (x19 == 0) goto L_2161860;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2161838;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2161820:
            if (MEM64(x10 - 0x8) == x1) goto L_2161848;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2161820;
            }
            L_2161838:
            il2cpp_helper_0xB00148(x19);
            goto L_2161854;
            L_2161848:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161854:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2161860:
            if (x20 != 0) goto L_2161884;
            return;
            L_216187C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2161880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2161884:
            il2cpp_helper_0xAF5570(x20);
            goto L_2161898;
            L_2161898:
            if (x1 != 1) goto L_21618B0;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2161804;
            L_21618B0:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_2161914;
            }
            x20 = 0;
            L_21618BC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21618EC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21618D4:
            if (MEM64(x10 - 0x8) == x1) goto L_21618FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21618D4;
            }
            L_21618EC:
            il2cpp_helper_0xB00148(x19);
            goto L_2161908;
            L_21618FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161908:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2161914:
            if (x20 != 0) goto L_2161920;
            _Unwind_Resume(x0);
            L_2161920:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_21618BC;
            goto L_2161914;
        }

        // RVA: 0x2161938 Offset: 0x2161938
        public static void OrderRearmAtNearest(Fleet fleet, float equipmentUsage01, bool stack)
        {
            if ((*(0x3B0C024) & 1) != 0) {
                f8 = f0;
                x1 = equipmentUsage01;
                x19 = equipmentUsage01;
                x2 = stack;
                x20 = fleet;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RearmAtNearestOrder>()));
                goto L_2161988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RearmAtNearestOrder>()));
            *(0x3B0C024) = 1;
            f8 = f0;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RearmAtNearestOrder>()));
            L_2161988:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_21619D8;
            }
            MEM8(t1 + 0x28) = 0;
            MEM32(t1 + 0x58) = f8;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_21619B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t1;
            L_21619B8:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x21, (equipmentUsage01 & 1)); // tail call
            return;
            L_21619D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215C05C Offset: 0x215C05C
        public static bool CanStackOrderOn(Fleet orderedFleet)
        {
            if ((*(0x3B0C025) & 1) != 0) {
                x19 = orderedFleet;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_215C090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C025) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_215C090:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_215C0A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_215C0A0:
            t1 = UnityEngine.Object.op_Equality(orderedFleet, 0);
            if ((t1 & 1) != 0) goto L_215C0E8;
            if (orderedFleet == 0) {
                x0 = t1;
                goto L_215C0F8;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_HasAnyOrders(orderedFleet);
            if ((t2 & 1) == 0) goto L_215C0E8;
            t3 = Pixelfactor.IP.Engine.Fleet.GetLastOrder(orderedFleet);
            if (t3 == 0) {
                x0 = t3;
                goto L_215C0F8;
            }
            return Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.CanBeStackedOn(t3); // tail call
            L_215C0E8:
            return 1;
            L_215C0F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21619DC Offset: 0x21619DC
        public static bool CanStackOrderOn(NewOrderTarget newOrderTarget)
        {
            if ((*(0x3B0C026) & 1) != 0) {
                x0 = newOrderTarget;
                x19 = newOrderTarget;
                x20 = 0x3b0c000;
                goto L_2161A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C026) = 1;
            x20 = 0x3b0c000;
            L_2161A40:
            if (newOrderTarget == 0) goto L_2161C3C;
            if (MEM64(newOrderTarget + 0x30) == 0) {
                x19 = MEM64(newOrderTarget + 0x30);
                goto L_2161C3C;
            }
            if (MEM16(MEM64(MEM64(newOrderTarget + 0x30)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = MEM64(newOrderTarget + 0x30);
                goto L_2161A84;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(MEM64(newOrderTarget + 0x30)) + 0xB0) + 8);
            x19 = MEM64(newOrderTarget + 0x30);
            x8 = MEM64(MEM64(newOrderTarget + 0x30));
            x9 = MEM16(MEM64(MEM64(newOrderTarget + 0x30)) + 0x12A);
            L_2161A6C:
            if (MEM64(x10 - 0x8) == x1) goto L_2161A94;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2161A6C;
            }
            L_2161A84:
            il2cpp_helper_0xB00148(x19);
            goto L_2161AA0;
            L_2161A94:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161AA0:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_2161C40;
            }
            x0 = t1;
            x19 = t1;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2161AD4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2161B04;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2161AEC:
            if (MEM64(x10 - 0x8) == x1) goto L_2161B14;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2161AEC;
            }
            L_2161B04:
            il2cpp_helper_0xB00148(x19);
            goto L_2161B20;
            L_2161B14:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161B20:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2161BB8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2161B60;
            }
            x0 = t2;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2161B48:
            if (MEM64(x10 - 0x8) == x1) goto L_2161B70;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2161B48;
            }
            L_2161B60:
            il2cpp_helper_0xB00148(x19);
            goto L_2161B7C;
            L_2161B70:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161B7C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t3;
                goto L_2161B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t3;
            L_2161B9C:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanStackOrderOn(x20);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_2161AD4;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 4;
                goto L_2161BC4;
            }
            x20 = 0;
            x21 = 4;
            goto L_2161C1C;
            L_2161BB8:
            if (x19 == 0) {
                x20 = 0;
                x21 = 5;
                goto L_2161C1C;
            }
            x20 = 0;
            x21 = 5;
            L_2161BC4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2161BF4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2161BDC:
            if (MEM64(x10 - 0x8) == x1) goto L_2161C04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2161BDC;
            }
            L_2161BF4:
            il2cpp_helper_0xB00148(x19);
            goto L_2161C10;
            L_2161C04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161C10:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2161C1C:
            if (x20 != 0) goto L_2161C44;
            return (x21 != 4 ? 1 : 0);
            L_2161C3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2161C40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2161C44:
            il2cpp_helper_0xAF5570(x20);
            goto L_2161C58;
            L_2161C58:
            if (x1 != 1) {
                x21 = x0;
                goto L_2161C80;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                goto L_2161BC4;
            }
            x20 = MEM64(t6);
            x21 = 0;
            goto L_2161C1C;
            L_2161C80:
            if (x19 == 0) {
                x20 = 0;
                goto L_2161CE0;
            }
            x20 = 0;
            L_2161C88:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2161CB8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2161CA0:
            if (MEM64(x10 - 0x8) == x1) goto L_2161CC8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2161CA0;
            }
            L_2161CB8:
            il2cpp_helper_0xB00148(x19);
            goto L_2161CD4;
            L_2161CC8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2161CD4:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2161CE0:
            if (x20 != 0) goto L_2161CEC;
            _Unwind_Resume(x21);
            L_2161CEC:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2161C88;
            }
            x21 = x0;
            goto L_2161CE0;
        }

        // RVA: 0x2161D04 Offset: 0x2161D04
        public static NpcPilot FindOrCreateNpc(Unit unit, bool pilotShip = True)
        {
            if ((*(0x3B0C027) & 1) != 0) {
                x1 = pilotShip;
                x19 = unit;
                x20 = pilotShip;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2161D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C027) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2161D50:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2161D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x24 = &slot(typeof(UnityEngine.Object));
            L_2161D68:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindNpcPilot(unit);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                goto L_2161D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            L_2161D88:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_2161DE8;
            if (unit == 0) {
                x0 = t2;
                goto L_2161E6C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                goto L_2161DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(unit + 0xA8);
            L_2161DB4:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_2161DE8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_2161DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(unit + 0xA8);
            L_2161DDC:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindNpcPilotFromPilotPool(x21);
            x21 = t4;
            L_2161DE8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2161DF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2161DF8:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2161E28;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2161E1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2161E1C:
            t6 = Pixelfactor.IP.UI.Screens.OrdersHelper.CreateNpcPilot(unit);
            x0 = t6;
            x21 = t6;
            L_2161E28:
            if ((pilotShip & 1) == 0) goto L_2161E54;
            if (x21 == 0) goto L_2161E6C;
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnit(x21, unit);
            if (MEM64(x21 + 0x58) == 0) {
                x0 = MEM64(x21 + 0x58);
                goto L_2161E6C;
            }
            Pixelfactor.IP.Engine.Person.set_IsPilot(MEM64(x21 + 0x58), 1);
            L_2161E54:
            return x21;
            L_2161E6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2161E70 Offset: 0x2161E70
        private static NpcPilot FindNpcPilotFromPilotPool(Faction faction)
        {
            if ((*(0x3B0C028) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_2161EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C028) = 1;
            L_2161EE4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_2162064;
            if (MEM64(faction + 0x208) == 0) {
                x0 = MEM64(faction + 0x208);
                goto L_2162064;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(faction + 0x208));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            x23 = &slot(methodof(UnityEngine.GameObject.AddComponent<NpcPilot>()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_2161F3C:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2161FF8;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = 0x3b0c000;
                goto L_2161F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = 0x3b0c000;
            L_2161F60:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2161F3C;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_2162060;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x68);
                goto L_2161F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x20 + 0x68);
            L_2161F8C:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2161F3C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x88);
                goto L_2161FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(faction + 0x88);
            L_2161FB4:
            t5 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2161F3C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0x58);
                goto L_2161FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = MEM64(x20 + 0x58);
            L_2161FDC:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_216202C;
            x0 = t6;
            x19 = MEM64(x20 + 0x58);
            goto L_2162058;
            L_2161FF8:
            x19 = 0;
            x20 = 6;
            L_2162000:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_216200C:
            return (x20 == 5 ? x19 : 0);
            L_216202C:
            t7 = UnityEngine.Component.get_gameObject(x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_2162068;
            }
            t8 = UnityEngine.GameObject.AddComponent<object>(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_216206C;
            }
            Pixelfactor.IP.Engine.NpcPilot.Init(t8);
            x19 = t8;
            L_2162058:
            x20 = 5;
            goto L_2162000;
            L_2162060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2162064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2162068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216206C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21620A0;
            L_21620A0:
            if (x1 != 1) {
                x19 = x0;
                goto L_21620D4;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) != 0) {
                x20 = MEM64(t9);
                goto L_21620DC;
            }
            x19 = 0;
            x20 = MEM64(t9);
            goto L_216200C;
            L_21620D4:
            x20 = 0;
            goto L_21620E8;
            L_21620DC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21620E8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2162100;
            _Unwind_Resume(x19);
            L_2162100:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21623D0 Offset: 0x21623D0
        public static Fleet FindOrCreateNpcAndFleet(Unit unit)
        {
            if ((*(0x3B0C029) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2162404;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C029) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2162404:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2162414;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2162414:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpc(unit, 0);
        }

        // RVA: 0x2162658 Offset: 0x2162658
        public static Fleet FindOrCreateNpcAndFleetAndPilotShip(Unit unit)
        {
            if ((*(0x3B0C02A) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_216268C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C02A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_216268C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216269C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_216269C:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpc(unit, 1);
            return Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateFleet(unit, t1); // tail call
        }

        // RVA: 0x2162434 Offset: 0x2162434
        private static Fleet FindOrCreateFleet(Unit unit, NpcPilot controller)
        {
            if ((*(0x3B0C02B) & 1) != 0) {
                x0 = unit;
                x1 = controller;
                x19 = controller;
                x20 = unit;
                goto L_216248C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C02B) = 1;
            L_216248C:
            if (controller == 0) goto L_2162654;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(controller + 0x98);
                goto L_21624AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(controller + 0x98);
            L_21624AC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) != 0) goto L_2162634;
            if (unit == 0) {
                x0 = t1;
                goto L_2162654;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = MEM64(unit + 0x20);
                x22 = MEM64(unit + 0xA8);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2162500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = MEM64(unit + 0x20);
            x22 = MEM64(unit + 0xA8);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2162500:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_2162520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_2162520:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2162534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2162534:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2162654;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
                goto L_216255C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x23 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
            L_216255C:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.CreateAndInitPlayerFleet(x22, x21, x23, x3);
            if (t3 == 0) {
                x0 = t3;
                goto L_2162654;
            }
            t4 = UnityEngine.Component.get_transform(t3);
            t5 = UnityEngine.Component.get_transform(unit);
            if (t5 == 0) {
                x0 = t5;
                goto L_2162654;
            }
            t6 = UnityEngine.Transform.get_localRotation(t5);
            if (t4 == 0) {
                x0 = t6;
                goto L_2162654;
            }
            UnityEngine.Transform.set_localRotation(t4, 0);
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(controller, t3);
            t7 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t7 & 1) == 0) goto L_2162634;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21625E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21625E4:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2162600;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2162600:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2162614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2162614:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2162654;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50);
                goto L_2162654;
            }
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.ApplyCachedUnitFleetSettings(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50), unit);
            L_2162634:
            return MEM64(controller + 0x98);
            L_2162654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2162908 Offset: 0x2162908
        public static Fleet FindFleetFromUnit(Unit unit)
        {
            if ((*(0x3B0C02C) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2162948;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C02C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2162948:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2162960;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_2162960:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindNpcPilot(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_2162980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_2162980:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_21629A4;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_21629B0;
            }
            x0 = MEM64(x19 + 0x98);
            L_21629A4:
            return x0;
            L_21629B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21629B4 Offset: 0x21629B4
        public static string GetQueuedOrdersText(Fleet fleet)
        {
            if ((*(0x3B0C02D) & 1) != 0) {
                x20 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c__DisplayClass51_0));
                goto L_2162A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<FleetOrder, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<FleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetOrder, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetOrder, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c.<GetQueuedOrdersText>b__51_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c__DisplayClass51_0.<GetQueuedOrdersText>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c__DisplayClass51_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            *(0x3B0C02D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c__DisplayClass51_0));
            L_2162A74:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2162C24;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = fleet;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = x0;
                x20 = MEM64((x0 + 0x10));
                x21 = (x0 + 0x10);
                goto L_2162ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = x0;
            x20 = MEM64((x0 + 0x10));
            x21 = (x0 + 0x10);
            L_2162ABC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2162C04;
            if (MEM64(x21) == 0) {
                x0 = t1;
                goto L_2162C24;
            }
            if (MEM64(MEM64(x21) + 0x180) == 0) {
                x0 = t1;
                goto L_2162C24;
            }
            if (MEM32(MEM64(MEM64(x21) + 0x180) + 0x18) < 1) goto L_2162C04;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c);
                x20 = &slot(", " /* string literal */);
                x21 = MEM64(MEM64(x21) + 0x180);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
                goto L_2162B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c);
            x20 = &slot(", " /* string literal */);
            x21 = MEM64(MEM64(x21) + 0x180);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
            L_2162B10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(x20);
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2162B7C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(x20);
                x22 = &slot(typeof(System.Func<FleetOrder, bool>));
                goto L_2162B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x20 = MEM64(x20);
            x22 = &slot(typeof(System.Func<FleetOrder, bool>));
            L_2162B38:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2162C24;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c.<GetQueuedOrdersText>b__51_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            L_2162B7C:
            t2 = System.Linq.Enumerable.Where<object>(x21, x22);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<FleetOrder, string>));
            if (x0 == 0) goto L_2162C24;
            System.Func<object, object>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c__DisplayClass51_0.<GetQueuedOrdersText>b__1()));
            t3 = System.Linq.Enumerable.Select<object, object>(t2, x0);
            return System.String.Join(x20, t3); // tail call
            L_2162C04:
            return "None" /* string literal */;
            L_2162C24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2162C30 Offset: 0x2162C30
        public static string GetFleetOrderText(FleetOrder order, Faction faction, Sector currentSector)
        {
            if ((*(0x3B0C02E) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = order;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2162C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown order" /* string literal */);
            *(0x3B0C02E) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2162C7C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2162C8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2162C8C:
            t1 = UnityEngine.Object.op_Inequality(order, 0);
            if ((t1 & 1) == 0) goto L_2162CE0;
            if (order == 0) {
                x0 = t1;
                goto L_2162CF4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(order) + 0x1B8))(order, faction, currentSector, MEM64(MEM64(order) + 0x1C0), x4, x5, x6, x7);
            t3 = System.String.IsNullOrWhiteSpace(t2);
            x0 = ((t3 & 1) != 0 ? "Unknown order" /* string literal */ : t2);
            goto L_2162CE4;
            L_2162CE0:
            x0 = 0;
            L_2162CE4:
            return x0;
            L_2162CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2162CF8 Offset: 0x2162CF8
        public static string GetActiveOrderTextWithQueuedCount(ActiveFleetOrder activeOrder, Faction localFaction)
        {
            if ((*(0x3B0C02F) & 1) != 0) {
                x1 = localFaction;
                x19 = activeOrder;
                x20 = localFaction;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2162D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (+{0} more)" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" - " /* string literal */);
            *(0x3B0C02F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2162D74:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2162D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2162D88:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2162F84;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_2162DB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_2162DB8:
            t1 = UnityEngine.Object.op_Inequality(activeOrder, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_2162F70;
            }
            if (activeOrder == 0) {
                x0 = 0;
                goto L_2162F84;
            }
            if (MEM64(activeOrder + 0x38) == 0) {
                x0 = 0;
                goto L_2162F84;
            }
            if (MEM64(activeOrder + 0x40) == 0) {
                x0 = MEM64(activeOrder + 0x40);
                goto L_2162F84;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(activeOrder + 0x40)) + 0x1B8))(MEM64(activeOrder + 0x40), localFaction, MEM64(MEM64(activeOrder + 0x38) + 0x20), MEM64(MEM64(MEM64(activeOrder + 0x40)) + 0x1C0), x4, x5, x6, x7);
            t3 = System.String.IsNullOrWhiteSpace(t2);
            if ((t3 & 1) == 0) {
                x21 = t2;
                goto L_2162E20;
            }
            x20 = 0;
            x21 = "Unknown" /* string literal */;
            goto L_2162E34;
            L_2162E20:
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusText(activeOrder, x20);
            x20 = t4;
            L_2162E34:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2162E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2162E48:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2162F84;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), x21);
            t5 = System.String.IsNullOrEmpty(x20);
            if ((t5 & 1) != 0) goto L_2162EB8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x23 = &slot(" - " /* string literal */);
                goto L_2162E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x23 = &slot(" - " /* string literal */);
            L_2162E8C:
            t6 = System.String.Concat(MEM64(x23), x20);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t6;
                goto L_2162F84;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), t6);
            L_2162EB8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(activeOrder + 0x38);
                goto L_2162ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(activeOrder + 0x38);
            L_2162ECC:
            t7 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetQueueOrderCount(x19);
            if (t7 < 1) goto L_2162F44;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x19 = t7;
                x21 = &slot(" (+{0} more)" /* string literal */);
                x23 = &slot(typeof(int));
                goto L_2162F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x19 = t7;
            x21 = &slot(" (+{0} more)" /* string literal */);
            x23 = &slot(typeof(int));
            L_2162F04:
            local_c = x19;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t8 = System.String.Format(MEM64(x21), x0);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t8;
                goto L_2162F84;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), t8);
            L_2162F44:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2162F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2162F58:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2162F84;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x168))(MEM64(MEM64(x0 + 0xB8)), MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x170), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            L_2162F70:
            return x0;
            L_2162F84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2163014 Offset: 0x2163014
        public static string GetActiveOrderText(Fleet fleet)
        {
            if ((*(0x3B0C030) & 1) != 0) {
                x19 = fleet;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2163060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            *(0x3B0C030) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2163060:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2163070;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2163070:
            t1 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t1 & 1) == 0) goto L_21630DC;
            if (fleet == 0) {
                x0 = t1;
                goto L_21630F4;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x110);
                goto L_216309C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(fleet + 0x110);
            L_216309C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21630DC;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x19 = MEM64(fleet + 0x110);
                goto L_21630CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x19 = MEM64(fleet + 0x110);
            L_21630CC:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.GetActiveOrderText(x19); // tail call
            L_21630DC:
            return "None" /* string literal */;
            L_21630F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21630F8 Offset: 0x21630F8
        public static string GetActiveOrderText(ActiveFleetOrder activeOrder)
        {
            if ((*(0x3B0C031) & 1) != 0) {
                x19 = activeOrder;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2163154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" - " /* string literal */);
            *(0x3B0C031) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2163154:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2163168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2163168:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21632E4;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_2163198;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_2163198:
            t1 = UnityEngine.Object.op_Inequality(activeOrder, 0);
            if ((t1 & 1) == 0) goto L_21631F8;
            if (activeOrder == 0) {
                x0 = t1;
                goto L_21632E4;
            }
            if (MEM64(activeOrder + 0x38) == 0) {
                x0 = t1;
                goto L_21632E4;
            }
            if (MEM64(activeOrder + 0x40) == 0) {
                x0 = MEM64(activeOrder + 0x40);
                goto L_21632E4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(activeOrder + 0x40)) + 0x1B8))(MEM64(activeOrder + 0x40), MEM64(MEM64(activeOrder + 0x38) + 0x148), MEM64(MEM64(activeOrder + 0x38) + 0x20), MEM64(MEM64(MEM64(activeOrder + 0x40)) + 0x1C0), x4, x5, x6, x7);
            t3 = System.String.IsNullOrWhiteSpace(t2);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x20 = t2;
                goto L_216320C;
            }
            x19 = 0;
            x20 = "Unknown" /* string literal */;
            goto L_2163228;
            L_21631F8:
            return 0;
            L_216320C:
            if (MEM64(x19 + 0x38) == 0) goto L_21632E4;
            t4 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusText(x19, MEM64(MEM64(x19 + 0x38) + 0x148));
            x19 = t4;
            L_2163228:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_216323C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_216323C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21632E4;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), x20);
            t5 = System.String.IsNullOrEmpty(x19);
            if ((t5 & 1) != 0) goto L_21632AC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(" - " /* string literal */);
                goto L_2163280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(" - " /* string literal */);
            L_2163280:
            t6 = System.String.Concat(MEM64(x22), x19);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t6;
                goto L_21632E4;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), t6);
            L_21632AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21632C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21632C0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21632E4;
            }
            goto MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x168); // indirect jump / switch
            L_21632E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21632E8 Offset: 0x21632E8
        public static string GetOrdersTextAndFleetStatus(Unit unit, Faction localFaction)
        {
            if ((*(0x3B0C032) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = unit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2163330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C032) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2163330:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2163340;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2163340:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_2163368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_2163368:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetOrdersTextAndFleetStatus(x20, localFaction);
            return t2;
        }

        // RVA: 0x2163548 Offset: 0x2163548
        public static bool HasFleetGotStatusToDisplay(Unit unit)
        {
            if ((*(0x3B0C033) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2163588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C033) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2163588:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21635A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_21635A0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21635C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21635C4:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21635E0;
            }
            x0 = 0;
            goto L_2163620;
            L_21635E0:
            if (x19 == 0) goto L_216362C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x110);
                goto L_21635F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x19 + 0x110);
            L_21635F8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2163614;
            x0 = 1;
            goto L_2163620;
            L_2163614:
            x0 = (MEM32(x19 + 0x130) != 0 ? 1 : 0);
            L_2163620:
            return x0;
            L_216362C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2163630 Offset: 0x2163630
        public static bool HasFleetGotStatusToDisplay(Fleet fleet)
        {
            if ((*(0x3B0C034) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                goto L_216365C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C034) = 1;
            L_216365C:
            if (fleet == 0) goto L_21636B0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x110);
                goto L_216367C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x110);
            L_216367C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2163698;
            x0 = 1;
            goto L_21636A4;
            L_2163698:
            x0 = (MEM32(fleet + 0x130) != 0 ? 1 : 0);
            L_21636A4:
            return x0;
            L_21636B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2163414 Offset: 0x2163414
        public static string GetOrdersTextAndFleetStatus(Fleet fleet, Faction localFaction)
        {
            if ((*(0x3B0C035) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = fleet;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2163474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("No order" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No order - " /* string literal */);
            *(0x3B0C035) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2163474:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2163484;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2163484:
            t1 = UnityEngine.Object.op_Equality(fleet, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x22 = &slot("No order" /* string literal */);
                goto L_21634B4;
            }
            x22 = &slot("No order" /* string literal */);
            L_21634A0:
            return MEM64(x22);
            L_21634B4:
            if (fleet == 0) goto L_2163544;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x110);
                goto L_21634CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(fleet + 0x110);
            L_21634CC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2163510;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_21634F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21634F8:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.GetActiveOrderTextWithQueuedCount(x21, localFaction); // tail call
            L_2163510:
            t3 = Pixelfactor.IP.Engine.Fleet.GetFleetStatus(fleet);
            if (t3 == 0) goto L_21634A0;
            return System.String.Concat("No order - " /* string literal */, t3); // tail call
            L_2163544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21636B4 Offset: 0x21636B4
        public static ActiveFleetOrder GetFleetCurrentOrder(Unit unit)
        {
            if ((*(0x3B0C036) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21636F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C036) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21636F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_216370C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_216370C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_2163730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_2163730:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_2163754;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_2163760;
            }
            x0 = MEM64(x19 + 0x110);
            L_2163754:
            return x0;
            L_2163760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2162F88 Offset: 0x2162F88
        public static int GetQueueOrderCount(Fleet fleet)
        {
            if ((*(0x3B0C037) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2162FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C037) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2162FC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2162FD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2162FD8:
            t1 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t1 & 1) == 0) goto L_2163000;
            if (fleet == 0) {
                x0 = t1;
                goto L_2163010;
            }
            if (MEM64(fleet + 0x180) == 0) {
                x0 = t1;
                goto L_2163010;
            }
            x0 = MEM32(MEM64(fleet + 0x180) + 0x18);
            goto L_2163004;
            L_2163000:
            x0 = 0;
            L_2163004:
            return x0;
            L_2163010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2163764 Offset: 0x2163764
        public static int GetQueueOrderCount(Unit unit)
        {
            if ((*(0x3B0C038) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21637A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C038) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21637A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21637BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21637BC:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21637E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21637E0:
            return Pixelfactor.IP.UI.Screens.OrdersHelper.GetQueueOrderCount(x19); // tail call
        }

        // RVA: 0x21637F0 Offset: 0x21637F0
        public static FleetOrder GetGroupCurrentOrNextObjective(Unit unit)
        {
            if ((*(0x3B0C039) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2163830;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C039) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2163830:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2163848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_2163848:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindNpcPilot(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_2163868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_2163868:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_21638C0;
            if (x19 == 0) {
                x0 = t2;
                goto L_21638D0;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x98);
                goto L_2163894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x19 + 0x98);
            L_2163894:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21638C0;
            if (MEM64(x19 + 0x98) == 0) {
                x0 = MEM64(x19 + 0x98);
                goto L_21638D0;
            }
            return Pixelfactor.IP.Engine.Fleet.GetCurrentOrNextOrder(MEM64(x19 + 0x98)); // tail call
            L_21638C0:
            return 0;
            L_21638D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21638D4 Offset: 0x21638D4
        public static bool CanPlayerOrderUnit(Unit orderedUnit)
        {
            if ((*(0x3B0C03A) & 1) != 0) {
                x19 = orderedUnit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2163914;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C03A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2163914:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2163924;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2163924:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottable(orderedUnit);
            if ((t1 & 1) == 0) goto L_21639C4;
            if (orderedUnit == 0) {
                x0 = t1;
                goto L_21639D4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(orderedUnit);
            if ((t2 & 1) == 0) goto L_21639C4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2163960;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2163960:
            if (*(0x3B067FB) != 0) goto L_2163980;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2163980:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2163994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2163994:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21639D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_21639D4;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t3 == 0) {
                x0 = t3;
                goto L_21639D4;
            }
            x0 = (MEM8(t3 + 0x2B) != 0 ? 1 : 0);
            goto L_21639C8;
            L_21639C4:
            x0 = 0;
            L_21639C8:
            return x0;
            L_21639D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21639D8 Offset: 0x21639D8
        public static void OrderPatrol(NewOrderTarget newOrderTarget, IEnumerable<SectorTarget> sectorTargets, bool isLoop, bool repeat, bool stack)
        {
            if ((*(0x3B0C03B) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = sectorTargets;
                x19 = newOrderTarget;
                x2 = isLoop;
                x20 = sectorTargets;
                x21 = isLoop;
                x22 = repeat;
                x23 = stack;
                x3 = repeat;
                x4 = stack;
                goto L_2163A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C03B) = 1;
            L_2163A54:
            if (newOrderTarget == 0) goto L_2163C64;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_2163C64;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2163AA4;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2163A8C:
            if (MEM64(x10 - 0x8) == x1) goto L_2163AB4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2163A8C;
            }
            L_2163AA4:
            il2cpp_helper_0xB00148(x19);
            goto L_2163AC0;
            L_2163AB4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2163AC0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x25 = &slot(typeof(System.IDisposable));
                goto L_2163C68;
            }
            x0 = t2;
            x19 = t2;
            x21 = (isLoop & 1);
            x22 = (repeat & 1);
            x23 = (stack & 1);
            x25 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x28 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2163B00:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_2163B30;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2163B18:
            if (MEM64(x10 - 0x8) == x1) goto L_2163B40;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2163B18;
            }
            L_2163B30:
            il2cpp_helper_0xB00148(x19);
            goto L_2163B4C;
            L_2163B40:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2163B4C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2163BE4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_2163B8C;
            }
            x0 = t3;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2163B74:
            if (MEM64(x10 - 0x8) == x1) goto L_2163B9C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2163B74;
            }
            L_2163B8C:
            il2cpp_helper_0xB00148(x19);
            goto L_2163BA8;
            L_2163B9C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2163BA8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t4;
                goto L_2163BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t4;
            L_2163BC8:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderPatrol(x24, sectorTargets, x21, x22, x23);
            goto L_2163B00;
            L_2163BE4:
            x20 = 0;
            L_2163BE8:
            if (x19 == 0) goto L_2163C44;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2163C1C;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2163C04:
            if (MEM64(x10 - 0x8) == x1) goto L_2163C2C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2163C04;
            }
            L_2163C1C:
            il2cpp_helper_0xB00148(x19);
            goto L_2163C38;
            L_2163C2C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2163C38:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2163C44:
            if (x20 != 0) goto L_2163C6C;
            return;
            L_2163C64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2163C68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2163C6C:
            il2cpp_helper_0xAF5570(x20);
            goto L_2163C80;
            L_2163C80:
            if (x1 != 1) {
                x21 = x0;
                goto L_2163CA0;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2163BE8;
            L_2163CA0:
            if (x19 == 0) {
                x20 = 0;
                goto L_2163D00;
            }
            x20 = 0;
            L_2163CA8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2163CD8;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2163CC0:
            if (MEM64(x10 - 0x8) == x1) goto L_2163CE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2163CC0;
            }
            L_2163CD8:
            il2cpp_helper_0xB00148(x19);
            goto L_2163CF4;
            L_2163CE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2163CF4:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2163D00:
            if (x20 != 0) goto L_2163D0C;
            _Unwind_Resume(x21);
            L_2163D0C:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2163CA8;
            }
            x21 = x0;
            goto L_2163D00;
        }

        // RVA: 0x2163D24 Offset: 0x2163D24
        public static void OrderPatrol(Fleet fleet, IEnumerable<SectorTarget> sectorTargets, bool isLoop, bool repeat, bool stack)
        {
            local_c = stack;
            local_0 = fleet;
            if ((*(0x3B0C03C) & 1) != 0) {
                x1 = sectorTargets;
                x2 = isLoop;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PatrolOrder>()));
                x21 = repeat;
                x22 = isLoop;
                x24 = sectorTargets;
                x3 = repeat;
                x4 = stack;
                goto L_2163DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AIPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorTarget>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorTarget>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIPatrolPathNode>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PatrolOrder>()));
            *(0x3B0C03C) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<PatrolOrder>()));
            L_2163DD0:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (sectorTargets == 0) {
                x0 = t1;
                goto L_21640B4;
            }
            if (MEM16(MEM64(sectorTargets) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorTarget>);
                x23 = t1;
                goto L_2163E18;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorTarget>);
            x10 = (MEM64(MEM64(sectorTargets) + 0xB0) + 8);
            x23 = t1;
            x8 = MEM64(sectorTargets);
            x9 = MEM16(MEM64(sectorTargets) + 0x12A);
            L_2163E00:
            if (MEM64(x10 - 0x8) == x1) goto L_2163E28;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2163E00;
            }
            L_2163E18:
            il2cpp_helper_0xB00148(sectorTargets);
            goto L_2163E34;
            L_2163E28:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2163E34:
            t2 = INDIRECT_CALL(MEM64(x0))(sectorTargets, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x24 = t2;
                goto L_21640B8;
            }
            x0 = t2;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.AIPatrolPathNode));
            x20 = &slot(methodof(System.Collections.Generic.List<AIPatrolPathNode>.Add()));
            x24 = t2;
            x28 = &slot(typeof(System.Collections.Generic.IEnumerator<SectorTarget>));
            L_2163E68:
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_2163E98;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_2163E80:
            if (MEM64(x10 - 0x8) == x1) goto L_2163EA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2163E80;
            }
            L_2163E98:
            il2cpp_helper_0xB00148(x24);
            goto L_2163EB4;
            L_2163EA8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2163EB4:
            t3 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2163FCC;
            }
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_2163EF4;
            }
            x0 = t3;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_2163EDC:
            if (MEM64(x10 - 0x8) == x1) goto L_2163F04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2163EDC;
            }
            L_2163EF4:
            il2cpp_helper_0xB00148(x24);
            goto L_2163F10;
            L_2163F04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2163F10:
            t4 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x23 == 0) {
                x0 = t4;
                goto L_21640A0;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) {
                x25 = MEM64(x23 + 0x60);
                goto L_21640A4;
            }
            Pixelfactor.IP.Engine.AIPatrolPathNode.ctor(x0);
            if (t4 == 0) {
                x25 = MEM64(x23 + 0x60);
                goto L_21640A8;
            }
            MEM64(x0 + 0x20) = MEM64(t4 + 0x30);
            IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(t4 + 0x30));
            MEM64(x0 + 0x10) = MEM64(t4 + 0x14);
            MEM32(x0 + 0x18) = MEM32(t4 + 0x1C);
            if (MEM64(x23 + 0x60) == 0) {
                x25 = MEM64(x23 + 0x60);
                goto L_21640AC;
            }
            MEM32(MEM64(x23 + 0x60) + 0x1C) = (MEM32(MEM64(x23 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x23 + 0x60) + 0x10) == 0) {
                x25 = MEM64(x23 + 0x60);
                goto L_21640B0;
            }
            if (MEM64(MEM64(x23 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x23 + 0x60) + 0x10) + 0x18)) {
                x25 = MEM64(x23 + 0x60);
                x26 = x0;
                x9 = MEM64(x20);
                goto L_2163FB0;
            }
            MEM32(MEM64(x23 + 0x60) + 0x18) = (MEM64(MEM64(x23 + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(x23 + 0x60) + 0x10) + MEM64(MEM64(x23 + 0x60) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x23 + 0x60) + 0x10) + MEM64(MEM64(x23 + 0x60) + 0x18)) + 0x20), x0);
            x25 = MEM64(x23 + 0x60);
            goto L_2163E68;
            L_2163FB0:
            System.Collections.Generic.List<object>.AddWithResize(x25, x26);
            goto L_2163E68;
            L_2163FCC:
            x25 = 0;
            L_2163FD0:
            if (x24 == 0) goto L_2164034;
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_216400C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_2163FF4:
            if (MEM64(x10 - 0x8) == x1) goto L_216401C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2163FF4;
            }
            L_216400C:
            il2cpp_helper_0xB00148(x24);
            goto L_2164028;
            L_216401C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2164028:
            t5 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_2164034:
            if (x25 != 0) goto L_21640BC;
            if (x23 == 0) goto L_21640B4;
            MEM32(x23 + 0x38) = 1;
            MEM8(x23 + 0x28) = 1;
            MEM8(x23 + 0x5C) = (isLoop & 1);
            MEM8(x23 + 0x54) = (repeat & 1);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_2164070;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2164070:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x23, (stack & 1)); // tail call
            return;
            L_21640A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21640A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21640A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21640AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21640B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21640B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21640B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21640BC:
            il2cpp_helper_0xAF5570(x25);
            goto L_21640E8;
            L_21640E8:
            if (x1 != 1) goto L_2164100;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x25 = MEM64(t6);
            goto L_2163FD0;
            L_2164100:
            if (x24 == 0) {
                x19 = x0;
                x25 = 0;
                goto L_216416C;
            }
            x19 = x0;
            x25 = 0;
            L_216410C:
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2164144;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_216412C:
            if (MEM64(x10 - 0x8) == x1) goto L_2164154;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216412C;
            }
            L_2164144:
            il2cpp_helper_0xB00148(x24);
            goto L_2164160;
            L_2164154:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2164160:
            t8 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_216416C:
            if (x25 != 0) goto L_2164178;
            _Unwind_Resume(x19);
            L_2164178:
            il2cpp_helper_0xAF5570(x25);
            if (x24 != 0) {
                x19 = x0;
                goto L_216410C;
            }
            x19 = x0;
            goto L_216416C;
        }

        // RVA: 0x2164190 Offset: 0x2164190
        public static void OrderDockAtTarget(NewOrderTarget newOrderTarget, Unit targetUnit, bool stack)
        {
            if ((*(0x3B0C03D) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = targetUnit;
                x19 = newOrderTarget;
                x2 = stack;
                x20 = targetUnit;
                x21 = stack;
                goto L_2164200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C03D) = 1;
            L_2164200:
            if (newOrderTarget == 0) goto L_21643FC;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_21643FC;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2164250;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2164238:
            if (MEM64(x10 - 0x8) == x1) goto L_2164260;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164238;
            }
            L_2164250:
            il2cpp_helper_0xB00148(x19);
            goto L_216426C;
            L_2164260:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216426C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2164400;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21642A4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21642D4;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21642BC:
            if (MEM64(x10 - 0x8) == x1) goto L_21642E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21642BC;
            }
            L_21642D4:
            il2cpp_helper_0xB00148(x19);
            goto L_21642F0;
            L_21642E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21642F0:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2164380;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2164330;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2164318:
            if (MEM64(x10 - 0x8) == x1) goto L_2164340;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164318;
            }
            L_2164330:
            il2cpp_helper_0xB00148(x19);
            goto L_216434C;
            L_2164340:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216434C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_216436C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_216436C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderDockAtTarget(x22, targetUnit, x21);
            goto L_21642A4;
            L_2164380:
            x20 = 0;
            L_2164384:
            if (x19 == 0) goto L_21643E0;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21643B8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21643A0:
            if (MEM64(x10 - 0x8) == x1) goto L_21643C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21643A0;
            }
            L_21643B8:
            il2cpp_helper_0xB00148(x19);
            goto L_21643D4;
            L_21643C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21643D4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21643E0:
            if (x20 != 0) goto L_2164404;
            return;
            L_21643FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2164400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2164404:
            il2cpp_helper_0xAF5570(x20);
            goto L_2164418;
            L_2164418:
            if (x1 != 1) {
                x21 = x0;
                goto L_2164438;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2164384;
            L_2164438:
            if (x19 == 0) {
                x20 = 0;
                goto L_2164498;
            }
            x20 = 0;
            L_2164440:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2164470;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2164458:
            if (MEM64(x10 - 0x8) == x1) goto L_2164480;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164458;
            }
            L_2164470:
            il2cpp_helper_0xB00148(x19);
            goto L_216448C;
            L_2164480:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216448C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2164498:
            if (x20 != 0) goto L_21644A4;
            _Unwind_Resume(x21);
            L_21644A4:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2164440;
            }
            x21 = x0;
            goto L_2164498;
        }

        // RVA: 0x21644BC Offset: 0x21644BC
        public static void OrderDockAtTarget(Fleet orderedFleet, Unit targetUnit, bool stack)
        {
            if ((*(0x3B0C03E) & 1) != 0) {
                x1 = targetUnit;
                x19 = stack;
                x2 = stack;
                x20 = orderedFleet;
                x21 = targetUnit;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DockOrder>()));
                goto L_216450C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DockOrder>()));
            *(0x3B0C03E) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DockOrder>()));
            L_216450C:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2164574;
            }
            MEM64(t1 + 0x58) = targetUnit;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), targetUnit);
            MEM32((t1 + 0x58) - 0x20) = 1;
            MEM8((t1 + 0x58) - 0x30) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_2164554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_2164554:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(orderedFleet, x22, (stack & 1)); // tail call
            return;
            L_2164574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2164578 Offset: 0x2164578
        public static bool CanOrderDockAtTarget(NewOrderTarget orderTarget, Unit targetUnit)
        {
            if ((*(0x3B0C03F) & 1) != 0) {
                x0 = orderTarget;
                x1 = targetUnit;
                x19 = orderTarget;
                x20 = targetUnit;
                goto L_21645E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C03F) = 1;
            L_21645E0:
            if (orderTarget == 0) goto L_21647E0;
            if (MEM64(orderTarget + 0x20) == 0) {
                x19 = MEM64(orderTarget + 0x20);
                goto L_21647E0;
            }
            if (MEM16(MEM64(MEM64(orderTarget + 0x20)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x19 = MEM64(orderTarget + 0x20);
                goto L_2164624;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(MEM64(orderTarget + 0x20)) + 0xB0) + 8);
            x19 = MEM64(orderTarget + 0x20);
            x8 = MEM64(MEM64(orderTarget + 0x20));
            x9 = MEM16(MEM64(MEM64(orderTarget + 0x20)) + 0x12A);
            L_216460C:
            if (MEM64(x10 - 0x8) == x1) goto L_2164634;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216460C;
            }
            L_2164624:
            il2cpp_helper_0xB00148(x19);
            goto L_2164640;
            L_2164634:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2164640:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21647E4;
            }
            x0 = t1;
            x19 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2164674:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21646A4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216468C:
            if (MEM64(x10 - 0x8) == x1) goto L_21646B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216468C;
            }
            L_21646A4:
            il2cpp_helper_0xB00148(x19);
            goto L_21646C0;
            L_21646B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21646C0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_216475C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2164700;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21646E8:
            if (MEM64(x10 - 0x8) == x1) goto L_2164710;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21646E8;
            }
            L_2164700:
            il2cpp_helper_0xB00148(x19);
            goto L_216471C;
            L_2164710:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216471C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_216473C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_216473C:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(x21, targetUnit);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_2164674;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 4;
                goto L_2164768;
            }
            x20 = 0;
            x21 = 4;
            goto L_21647C0;
            L_216475C:
            if (x19 == 0) {
                x20 = 0;
                x21 = 5;
                goto L_21647C0;
            }
            x20 = 0;
            x21 = 5;
            L_2164768:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2164798;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2164780:
            if (MEM64(x10 - 0x8) == x1) goto L_21647A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164780;
            }
            L_2164798:
            il2cpp_helper_0xB00148(x19);
            goto L_21647B4;
            L_21647A8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21647B4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21647C0:
            if (x20 != 0) goto L_21647E8;
            return (x21 != 4 ? 1 : 0);
            L_21647E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21647E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21647E8:
            il2cpp_helper_0xAF5570(x20);
            goto L_2164800;
            L_2164800:
            if (x1 != 1) {
                x21 = x0;
                goto L_2164828;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                goto L_2164768;
            }
            x20 = MEM64(t6);
            x21 = 0;
            goto L_21647C0;
            L_2164828:
            if (x19 == 0) {
                x20 = 0;
                goto L_2164888;
            }
            x20 = 0;
            L_2164830:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2164860;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2164848:
            if (MEM64(x10 - 0x8) == x1) goto L_2164870;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164848;
            }
            L_2164860:
            il2cpp_helper_0xB00148(x19);
            goto L_216487C;
            L_2164870:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216487C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2164888:
            if (x20 != 0) goto L_2164894;
            _Unwind_Resume(x21);
            L_2164894:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2164830;
            }
            x21 = x0;
            goto L_2164888;
        }

        // RVA: 0x21648AC Offset: 0x21648AC
        public static bool CanOrderDockAtTarget(Unit orderedUnit, Unit targetUnit)
        {
            if ((*(0x3B0C040) & 1) != 0) {
                x1 = targetUnit;
                x19 = orderedUnit;
                x20 = targetUnit;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2164900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C040) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2164900:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2164910;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2164910:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(orderedUnit);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2164A04;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2164934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = &slot(typeof(UnityEngine.Object));
            L_2164934:
            t2 = UnityEngine.Object.op_Inequality(orderedUnit, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2164A04;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2164958;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2164958:
            t3 = UnityEngine.Object.op_Inequality(targetUnit, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2164A04;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216497C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_216497C:
            t4 = UnityEngine.Object.op_Inequality(orderedUnit, targetUnit);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2164A04;
            }
            if (orderedUnit == 0) {
                x0 = t4;
                goto L_2164A1C;
            }
            if (MEM8(orderedUnit + 0x30) == 0) {
                x0 = t4;
                x8 = MEM8(orderedUnit + 0x30);
                goto L_2164A08;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsMobile(orderedUnit);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2164A04;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21649C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21649C4:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.CanFitInDockIgnoreOccupancy(orderedUnit, targetUnit);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2164A04;
            }
            if (targetUnit == 0) {
                x0 = t6;
                goto L_2164A1C;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_IsDockable(targetUnit);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2164A04;
            }
            t8 = Pixelfactor.IP.Engine.Unit.IsHostileTo(targetUnit, orderedUnit);
            x0 = t8;
            x8 = (t8 ^ 1);
            goto L_2164A08;
            L_2164A04:
            x8 = 0;
            L_2164A08:
            return (x8 & 1);
            L_2164A1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2164A20 Offset: 0x2164A20
        public static bool CanOrderDockAtTarget(Fleet orderedFleet, Unit targetUnit)
        {
            if ((*(0x3B0C041) & 1) != 0) {
                x1 = targetUnit;
                x19 = orderedFleet;
                x20 = targetUnit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2164A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C041) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2164A68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2164A78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2164A78:
            t1 = UnityEngine.Object.op_Inequality(orderedFleet, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2164B64;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2164A9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2164A9C:
            t2 = UnityEngine.Object.op_Inequality(targetUnit, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2164B64;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2164AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2164AC8:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(targetUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t3;
                goto L_2164AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t3;
            L_2164AEC:
            t4 = UnityEngine.Object.op_Inequality(orderedFleet, x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2164B64;
            }
            if (orderedFleet == 0) {
                x0 = t4;
                goto L_2164B7C;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.get_IsMobile(orderedFleet);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2164B64;
            }
            if (targetUnit == 0) {
                x0 = t5;
                goto L_2164B7C;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsDockable(targetUnit);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2164B64;
            }
            t7 = Pixelfactor.IP.Engine.Fleet.CanUnitsFitInHangarIgnoreOccupancy(orderedFleet, targetUnit);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2164B64;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2164B4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2164B4C:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.IsHostileTo(targetUnit, orderedFleet);
            x0 = t8;
            x8 = (t8 ^ 1);
            goto L_2164B68;
            L_2164B64:
            x8 = 0;
            L_2164B68:
            return (x8 & 1);
            L_2164B7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2164B80 Offset: 0x2164B80
        public static bool CanOrderRepairAtTarget(NewOrderTarget newOrderTarget, Unit targetUnit)
        {
            if ((*(0x3B0C042) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = targetUnit;
                x19 = newOrderTarget;
                x20 = targetUnit;
                goto L_2164BE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C042) = 1;
            L_2164BE8:
            if (newOrderTarget == 0) goto L_2164DF4;
            if (MEM64(newOrderTarget + 0x20) == 0) {
                x19 = MEM64(newOrderTarget + 0x20);
                goto L_2164DF4;
            }
            if (MEM16(MEM64(MEM64(newOrderTarget + 0x20)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x19 = MEM64(newOrderTarget + 0x20);
                goto L_2164C2C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(MEM64(newOrderTarget + 0x20)) + 0xB0) + 8);
            x19 = MEM64(newOrderTarget + 0x20);
            x8 = MEM64(MEM64(newOrderTarget + 0x20));
            x9 = MEM16(MEM64(MEM64(newOrderTarget + 0x20)) + 0x12A);
            L_2164C14:
            if (MEM64(x10 - 0x8) == x1) goto L_2164C3C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164C14;
            }
            L_2164C2C:
            il2cpp_helper_0xB00148(x19);
            goto L_2164C48;
            L_2164C3C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2164C48:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_2164DF8;
            }
            x0 = t1;
            x19 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2164C7C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2164CAC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2164C94:
            if (MEM64(x10 - 0x8) == x1) goto L_2164CBC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164C94;
            }
            L_2164CAC:
            il2cpp_helper_0xB00148(x19);
            goto L_2164CC8;
            L_2164CBC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2164CC8:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2164D68;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2164D08;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2164CF0:
            if (MEM64(x10 - 0x8) == x1) goto L_2164D18;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164CF0;
            }
            L_2164D08:
            il2cpp_helper_0xB00148(x19);
            goto L_2164D24;
            L_2164D18:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2164D24:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_2164D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_2164D44:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderRepairAtTarget(x21, targetUnit);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2164C7C;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_2164D78;
            }
            x0 = t4;
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_2164DD0;
            L_2164D68:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_2164DD0;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_2164D78:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2164DA8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2164D90:
            if (MEM64(x10 - 0x8) == x1) goto L_2164DB8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164D90;
            }
            L_2164DA8:
            il2cpp_helper_0xB00148(x19);
            goto L_2164DC4;
            L_2164DB8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2164DC4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_2164DD0:
            if (x20 != 0) goto L_2164DFC;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_2164DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2164DF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2164DFC:
            il2cpp_helper_0xAF5570(x20);
            goto L_2164E14;
            L_2164E14:
            if (x1 != 1) {
                x21 = x0;
                goto L_2164E40;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                x23 = 0;
                goto L_2164D78;
            }
            x0 = t7;
            x20 = MEM64(t6);
            x21 = 0;
            x23 = 0;
            goto L_2164DD0;
            L_2164E40:
            if (x19 == 0) {
                x20 = 0;
                goto L_2164EA0;
            }
            x20 = 0;
            L_2164E48:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2164E78;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2164E60:
            if (MEM64(x10 - 0x8) == x1) goto L_2164E88;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164E60;
            }
            L_2164E78:
            il2cpp_helper_0xB00148(x19);
            goto L_2164E94;
            L_2164E88:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2164E94:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2164EA0:
            if (x20 != 0) goto L_2164EAC;
            _Unwind_Resume(x21);
            L_2164EAC:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2164E48;
            }
            x21 = x0;
            goto L_2164EA0;
        }

        // RVA: 0x2164EC4 Offset: 0x2164EC4
        public static bool CanOrderRepairAtTarget(Unit orderedUnit, Unit targetUnit)
        {
            if ((*(0x3B0C043) & 1) != 0) {
                x1 = targetUnit;
                x19 = targetUnit;
                x20 = orderedUnit;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2164F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C043) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2164F00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2164F10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2164F10:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(orderedUnit, targetUnit);
            if ((t1 & 1) == 0) goto L_2164F3C;
            if (targetUnit == 0) {
                x0 = t1;
                goto L_2164F50;
            }
            if (MEM64(targetUnit + 0xE0) == 0) {
                x0 = t1;
                goto L_2164F50;
            }
            x0 = (MEM8(MEM64(targetUnit + 0xE0) + 0x96) != 0 ? 1 : 0);
            goto L_2164F40;
            L_2164F3C:
            x0 = 0;
            L_2164F40:
            return x0;
            L_2164F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2164F54 Offset: 0x2164F54
        public static bool CanOrderRearmAtTarget(NewOrderTarget newOrderTarget, Unit targetUnit)
        {
            if ((*(0x3B0C044) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = targetUnit;
                x19 = newOrderTarget;
                x20 = targetUnit;
                goto L_2164FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C044) = 1;
            L_2164FBC:
            if (newOrderTarget == 0) goto L_21651C8;
            if (MEM64(newOrderTarget + 0x20) == 0) {
                x19 = MEM64(newOrderTarget + 0x20);
                goto L_21651C8;
            }
            if (MEM16(MEM64(MEM64(newOrderTarget + 0x20)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x19 = MEM64(newOrderTarget + 0x20);
                goto L_2165000;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(MEM64(newOrderTarget + 0x20)) + 0xB0) + 8);
            x19 = MEM64(newOrderTarget + 0x20);
            x8 = MEM64(MEM64(newOrderTarget + 0x20));
            x9 = MEM16(MEM64(MEM64(newOrderTarget + 0x20)) + 0x12A);
            L_2164FE8:
            if (MEM64(x10 - 0x8) == x1) goto L_2165010;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2164FE8;
            }
            L_2165000:
            il2cpp_helper_0xB00148(x19);
            goto L_216501C;
            L_2165010:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216501C:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21651CC;
            }
            x0 = t1;
            x19 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2165050:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2165080;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2165068:
            if (MEM64(x10 - 0x8) == x1) goto L_2165090;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2165068;
            }
            L_2165080:
            il2cpp_helper_0xB00148(x19);
            goto L_216509C;
            L_2165090:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216509C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_216513C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21650DC;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21650C4:
            if (MEM64(x10 - 0x8) == x1) goto L_21650EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21650C4;
            }
            L_21650DC:
            il2cpp_helper_0xB00148(x19);
            goto L_21650F8;
            L_21650EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21650F8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_2165118;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_2165118:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderRearmAtTarget(x21, targetUnit);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2165050;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_216514C;
            }
            x0 = t4;
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_21651A4;
            L_216513C:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_21651A4;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_216514C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_216517C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2165164:
            if (MEM64(x10 - 0x8) == x1) goto L_216518C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2165164;
            }
            L_216517C:
            il2cpp_helper_0xB00148(x19);
            goto L_2165198;
            L_216518C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165198:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_21651A4:
            if (x20 != 0) goto L_21651D0;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_21651C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21651CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21651D0:
            il2cpp_helper_0xAF5570(x20);
            goto L_21651E8;
            L_21651E8:
            if (x1 != 1) {
                x21 = x0;
                goto L_2165214;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                x23 = 0;
                goto L_216514C;
            }
            x0 = t7;
            x20 = MEM64(t6);
            x21 = 0;
            x23 = 0;
            goto L_21651A4;
            L_2165214:
            if (x19 == 0) {
                x20 = 0;
                goto L_2165274;
            }
            x20 = 0;
            L_216521C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_216524C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2165234:
            if (MEM64(x10 - 0x8) == x1) goto L_216525C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2165234;
            }
            L_216524C:
            il2cpp_helper_0xB00148(x19);
            goto L_2165268;
            L_216525C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165268:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2165274:
            if (x20 != 0) goto L_2165280;
            _Unwind_Resume(x21);
            L_2165280:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_216521C;
            }
            x21 = x0;
            goto L_2165274;
        }

        // RVA: 0x2165298 Offset: 0x2165298
        public static bool CanOrderRearmAtTarget(Unit orderedUnit, Unit unit)
        {
            if ((*(0x3B0C045) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = orderedUnit;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21652E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C045) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21652E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21652F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21652F0:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(orderedUnit, unit);
            if ((t1 & 1) == 0) goto L_2165330;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2165318;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2165318:
            return Pixelfactor.IP.Engine.UnitExtensions.IsEquipmentTrader(unit); // tail call
            L_2165330:
            return 0;
        }

        // RVA: 0x2165344 Offset: 0x2165344
        public static void OrderMoveToSectorTarget(NewOrderTarget newOrderTarget, SectorTarget sectorTarget, bool stack)
        {
            if ((*(0x3B0C046) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = sectorTarget;
                x19 = newOrderTarget;
                x2 = stack;
                x20 = sectorTarget;
                x21 = stack;
                goto L_21653B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C046) = 1;
            L_21653B4:
            if (newOrderTarget == 0) goto L_21655B0;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_21655B0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2165404;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21653EC:
            if (MEM64(x10 - 0x8) == x1) goto L_2165414;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21653EC;
            }
            L_2165404:
            il2cpp_helper_0xB00148(x19);
            goto L_2165420;
            L_2165414:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165420:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21655B4;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2165458:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2165488;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2165470:
            if (MEM64(x10 - 0x8) == x1) goto L_2165498;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2165470;
            }
            L_2165488:
            il2cpp_helper_0xB00148(x19);
            goto L_21654A4;
            L_2165498:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21654A4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2165534;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21654E4;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21654CC:
            if (MEM64(x10 - 0x8) == x1) goto L_21654F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21654CC;
            }
            L_21654E4:
            il2cpp_helper_0xB00148(x19);
            goto L_2165500;
            L_21654F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165500:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_2165520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_2165520:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSectorTarget(x22, sectorTarget, x21);
            goto L_2165458;
            L_2165534:
            x20 = 0;
            L_2165538:
            if (x19 == 0) goto L_2165594;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_216556C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2165554:
            if (MEM64(x10 - 0x8) == x1) goto L_216557C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2165554;
            }
            L_216556C:
            il2cpp_helper_0xB00148(x19);
            goto L_2165588;
            L_216557C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165588:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2165594:
            if (x20 != 0) goto L_21655B8;
            return;
            L_21655B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21655B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21655B8:
            il2cpp_helper_0xAF5570(x20);
            goto L_21655CC;
            L_21655CC:
            if (x1 != 1) {
                x21 = x0;
                goto L_21655EC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2165538;
            L_21655EC:
            if (x19 == 0) {
                x20 = 0;
                goto L_216564C;
            }
            x20 = 0;
            L_21655F4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2165624;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216560C:
            if (MEM64(x10 - 0x8) == x1) goto L_2165634;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216560C;
            }
            L_2165624:
            il2cpp_helper_0xB00148(x19);
            goto L_2165640;
            L_2165634:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165640:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_216564C:
            if (x20 != 0) goto L_2165658;
            _Unwind_Resume(x21);
            L_2165658:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21655F4;
            }
            x21 = x0;
            goto L_216564C;
        }

        // RVA: 0x2165670 Offset: 0x2165670
        public static void OrderMoveToSectorTarget(Fleet fleet, SectorTarget sectorTarget, bool stack)
        {
            if ((*(0x3B0C047) & 1) != 0) {
                x0 = fleet;
                x1 = sectorTarget;
                x19 = stack;
                x2 = stack;
                x20 = fleet;
                x21 = sectorTarget;
                goto L_21656C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            *(0x3B0C047) = 1;
            L_21656C0:
            if (sectorTarget == 0) goto L_21657C0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(sectorTarget + 0x40);
                goto L_21656E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(sectorTarget + 0x40);
            L_21656E0:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_2165738;
            if (MEM64(sectorTarget + 0x40) == 0) {
                x0 = MEM64(sectorTarget + 0x40);
                goto L_21657C0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(sectorTarget + 0x40));
            if (t2 != 0x800) goto L_2165738;
            t3 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(sectorTarget);
            Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(sectorTarget);
            t4 = Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(t3, 0);
            x21 = t4;
            L_2165738:
            t5 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t5 == 0) {
                x0 = t5;
                goto L_21657C0;
            }
            MEM64(t5 + 0x70) = x21;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), x21);
            MEM8((t5 + 0x70) - 0x48) = 1;
            MEM8((t5 + 0x70) - 0x17) = 1;
            if (MEM64((t5 + 0x70)) == 0) {
                x0 = MEM64((t5 + 0x70));
                goto L_21657C0;
            }
            t6 = Pixelfactor.IP.Engine.SectorTarget.get_IsMovingTarget(MEM64((t5 + 0x70)));
            MEM8(t5 + 0x58) = ((-t6) & 1);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t5;
                goto L_21657A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t5;
            L_21657A4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (stack & 1)); // tail call
            return;
            L_21657C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21657C4 Offset: 0x21657C4
        public static void OrderEnterWormhole(NewOrderTarget newOrderTarget, Wormhole wormhole, bool stack)
        {
            if ((*(0x3B0C048) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = wormhole;
                x19 = newOrderTarget;
                x2 = stack;
                x20 = wormhole;
                x21 = stack;
                goto L_2165834;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C048) = 1;
            L_2165834:
            if (newOrderTarget == 0) goto L_2165A30;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_2165A30;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2165884;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_216586C:
            if (MEM64(x10 - 0x8) == x1) goto L_2165894;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216586C;
            }
            L_2165884:
            il2cpp_helper_0xB00148(x19);
            goto L_21658A0;
            L_2165894:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21658A0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2165A34;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21658D8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2165908;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21658F0:
            if (MEM64(x10 - 0x8) == x1) goto L_2165918;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21658F0;
            }
            L_2165908:
            il2cpp_helper_0xB00148(x19);
            goto L_2165924;
            L_2165918:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165924:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21659B4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2165964;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216594C:
            if (MEM64(x10 - 0x8) == x1) goto L_2165974;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216594C;
            }
            L_2165964:
            il2cpp_helper_0xB00148(x19);
            goto L_2165980;
            L_2165974:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165980:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_21659A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_21659A0:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderEnterWormhole(x22, wormhole, x21);
            goto L_21658D8;
            L_21659B4:
            x20 = 0;
            L_21659B8:
            if (x19 == 0) goto L_2165A14;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21659EC;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21659D4:
            if (MEM64(x10 - 0x8) == x1) goto L_21659FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21659D4;
            }
            L_21659EC:
            il2cpp_helper_0xB00148(x19);
            goto L_2165A08;
            L_21659FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165A08:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2165A14:
            if (x20 != 0) goto L_2165A38;
            return;
            L_2165A30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2165A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2165A38:
            il2cpp_helper_0xAF5570(x20);
            goto L_2165A4C;
            L_2165A4C:
            if (x1 != 1) {
                x21 = x0;
                goto L_2165A6C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_21659B8;
            L_2165A6C:
            if (x19 == 0) {
                x20 = 0;
                goto L_2165ACC;
            }
            x20 = 0;
            L_2165A74:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2165AA4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2165A8C:
            if (MEM64(x10 - 0x8) == x1) goto L_2165AB4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2165A8C;
            }
            L_2165AA4:
            il2cpp_helper_0xB00148(x19);
            goto L_2165AC0;
            L_2165AB4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2165AC0:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2165ACC:
            if (x20 != 0) goto L_2165AD8;
            _Unwind_Resume(x21);
            L_2165AD8:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2165A74;
            }
            x21 = x0;
            goto L_2165ACC;
        }

        // RVA: 0x2165AF0 Offset: 0x2165AF0
        public static void OrderEnterWormhole(Fleet fleet, Wormhole wormhole, bool stack)
        {
            if ((*(0x3B0C049) & 1) != 0) {
                x1 = wormhole;
                x19 = stack;
                x2 = stack;
                x20 = fleet;
                x21 = wormhole;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<EnterWormholeOrder>()));
                goto L_2165B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<EnterWormholeOrder>()));
            *(0x3B0C049) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<EnterWormholeOrder>()));
            L_2165B40:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2165BA4;
            }
            MEM64(t1 + 0x58) = wormhole;
            IL2CPP_WRITE_BARRIER((t1 + 0x58), wormhole);
            MEM8((t1 + 0x58) - 0x30) = 1;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = t1;
                goto L_2165B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = t1;
            L_2165B84:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (stack & 1)); // tail call
            return;
            L_2165BA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2165BA8 Offset: 0x2165BA8
        public static void StopGroupOrderFromTimingOut(Unit orderedUnit)
        {
            if ((*(0x3B0C04A) & 1) != 0) {
                x19 = orderedUnit;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2165C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C04A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2165C1C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2165C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_2165C3C:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindFleetFromUnit(orderedUnit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_2165C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_2165C5C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_2165D08;
            if (x19 == 0) {
                x0 = t2;
                goto L_2165D1C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x110);
                goto L_2165C88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x19 + 0x110);
            L_2165C88:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2165CB0;
            if (MEM64(x19 + 0x110) == 0) {
                x0 = t3;
                goto L_2165D1C;
            }
            if (MEM64(MEM64(x19 + 0x110) + 0x40) == 0) {
                x0 = t3;
                goto L_2165D1C;
            }
            MEM8(MEM64(MEM64(x19 + 0x110) + 0x40) + 0x28) = 0;
            L_2165CB0:
            if (MEM64(x19 + 0x180) == 0) {
                x0 = MEM64(x19 + 0x180);
                goto L_2165D1C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x19 + 0x180));
            x0 = t4;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            L_2165CDC:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2165CFC;
            }
            if (0 == 0) {
                x0 = t5;
                goto L_2165D18;
            }
            *(0x28) = 0;
            x0 = t5;
            goto L_2165CDC;
            L_2165CFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2165D08:
            return;
            L_2165D18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2165D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2165D24:
            if (x1 != 1) {
                x20 = x0;
                goto L_2165D60;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_2165D08;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_2165D60:
            x19 = 0;
            goto L_2165D6C;
            L_2165D6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_2165D8C;
            _Unwind_Resume(x20);
            L_2165D8C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2165D98 Offset: 0x2165D98
        public static void StopUnitAndCancelAutoPilot(Unit unit)
        {
            if ((*(0x3B0C04B) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2165DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C04B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2165DD8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2165DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_2165DF0:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderStop(unit);
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindNpcPilot(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_2165E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_2165E18:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_2165E5C;
            if (x19 == 0) {
                x0 = t2;
                goto L_2165E68;
            }
            if (MEM64(x19 + 0x58) == 0) {
                x0 = MEM64(x19 + 0x58);
                goto L_2165E68;
            }
            Pixelfactor.IP.Engine.Person.set_IsPilot(MEM64(x19 + 0x58), 0);
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(x19, 0); // tail call
            return;
            L_2165E5C:
            return;
            L_2165E68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2165E6C Offset: 0x2165E6C
        public static void OrderStop(Unit unit)
        {
            if ((*(0x3B0C04C) & 1) != 0) {
                x19 = unit;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2165EE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C04C) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2165EE8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2165F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x24 = &slot(typeof(UnityEngine.Object));
            L_2165F08:
            Pixelfactor.IP.UI.Screens.OrdersHelper.StopUnit(unit);
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindFleetFromUnit(unit);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = t1;
                goto L_2165F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = t1;
            L_2165F30:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_2166020;
            if (x19 == 0) {
                x0 = t2;
                goto L_216603C;
            }
            if (MEM64(x19 + 0x128) == 0) {
                x0 = MEM64(x19 + 0x128);
                goto L_216603C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x19 + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            L_2165F84:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2166008;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b0c000;
                goto L_2165FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0c000;
            L_2165FA8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2165F84;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_2166038;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x188);
                goto L_2165FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x188);
            L_2165FD4:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2165F84;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0x188);
                goto L_2165FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x20 + 0x188);
            L_2165FFC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.StopUnit(x20);
            goto L_2165F84;
            L_2166008:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2166014:
            Pixelfactor.IP.Engine.Fleet.ClearOrders(x19);
            L_2166020:
            return;
            L_2166038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216603C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2166058;
            L_2166058:
            if (x1 != 1) {
                x20 = x0;
                goto L_216608C;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_2166014;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_216608C:
            x21 = 0;
            goto L_2166098;
            L_2166098:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_21660B0;
            _Unwind_Resume(x20);
            L_21660B0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21660BC Offset: 0x21660BC
        private static void StopUnit(Unit unit)
        {
            if ((*(0x3B0C04D) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_21660E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C04D) = 1;
            L_21660E8:
            if (unit == 0) goto L_2166190;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_2166190;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_EngineThrottle(MEM64(unit + 0x88), 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x70);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_216611C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x70);
            x21 = &slot(typeof(UnityEngine.Object));
            L_216611C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2166184;
            if (MEM64(unit + 0x70) == 0) {
                x0 = t1;
                goto L_2166190;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x70) + 0xC8);
                goto L_216614C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x70) + 0xC8);
            L_216614C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2166184;
            if (MEM64(unit + 0x70) == 0) {
                x0 = t2;
                goto L_2166190;
            }
            if (MEM64(MEM64(unit + 0x70) + 0xC8) == 0) {
                x0 = MEM64(MEM64(unit + 0x70) + 0xC8);
                goto L_2166190;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(MEM64(MEM64(unit + 0x70) + 0xC8), 0); // tail call
            return;
            L_2166184:
            return;
            L_2166190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2166194 Offset: 0x2166194
        public static bool IsPilottedByNpc(Unit playerUnit)
        {
            if ((*(0x3B0C04E) & 1) != 0) {
                x0 = playerUnit;
                x19 = playerUnit;
                goto L_21661D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C04E) = 1;
            L_21661D0:
            if (playerUnit == 0) goto L_21662E4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(playerUnit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21661F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(playerUnit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_21661F0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21662D0;
            if (MEM64(playerUnit + 0x88) == 0) {
                x0 = t1;
                goto L_21662E4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(playerUnit + 0x88) + 0x140);
                goto L_2166220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(playerUnit + 0x88) + 0x140);
            L_2166220:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21662D0;
            if (MEM64(playerUnit + 0x88) == 0) {
                x0 = t2;
                goto L_21662E4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(playerUnit + 0x88) + 0x140);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2166258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(playerUnit + 0x88) + 0x140);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2166258:
            if (*(0x3B067FB) != 0) goto L_2166278;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2166278:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_216628C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_216628C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21662E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_21662E4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_21662B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
            L_21662B4:
            return UnityEngine.Object.op_Inequality(x19, x20); // tail call
            L_21662D0:
            return 0;
            L_21662E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21662E8 Offset: 0x21662E8
        public static bool DoesUnitHaveOrders(Unit unit)
        {
            if ((*(0x3B0C04F) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_2166314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C04F) = 1;
            L_2166314:
            if (unit == 0) goto L_2166404;
            t1 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2166344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2166344:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21663F4;
            t3 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_216637C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_216637C:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_21663F4;
            if (x19 == 0) {
                x0 = t4;
                goto L_2166404;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x98);
                goto L_21663A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x19 + 0x98);
            L_21663A8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_21663F4;
            if (MEM64(x19 + 0x98) == 0) {
                x0 = t5;
                goto L_2166404;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x19 + 0x98) + 0x110);
                goto L_21663D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(x19 + 0x98) + 0x110);
            L_21663D8:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_21663F4;
            x0 = 1;
            goto L_21663F8;
            L_21663F4:
            x0 = 0;
            L_21663F8:
            return x0;
            L_2166404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21626BC Offset: 0x21626BC
        public static Fleet CreateAndInitPlayerFleet(Faction faction, Sector sector, Vector3 sectorPosition, Fleet fleetPrefab)
        {
            if ((*(0x3B0C050) & 1) != 0) {
                f8 = f2;
                f9 = f0;
                x19 = sectorPosition;
                x20 = faction;
                x21 = sector;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Fleet>()));
                x3 = fleetPrefab;
                goto L_2162720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Fleet>()));
            *(0x3B0C050) = 1;
            f8 = f2;
            f9 = f0;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Fleet>()));
            L_2162720:
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(sectorPosition, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_2162904;
            }
            Pixelfactor.IP.Engine.Fleet.Init(t1);
            Pixelfactor.IP.Engine.Fleet.set_Faction(t1, faction);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t1, sector);
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2162904;
            }
            UnityEngine.Transform.set_localPosition(t2, 0);
            if (faction == 0) goto L_2162904;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = MEM64(faction + 0x38);
                goto L_21627A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = MEM64(faction + 0x38);
            L_21627A4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x21 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2162834;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = 0x3b06000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21627D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = 0x3b06000;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21627D4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21627F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21627F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2162804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2162804:
            if (MEM64(faction + 0x38) == 0) goto L_2162904;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2162904;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetFleetFormationById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(MEM64(faction + 0x38) + 0x18));
            MEM64(x19 + 0x30) = t4;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t4);
            L_2162834:
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(faction);
            if ((t5 & 1) == 0) goto L_21628EC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2162854;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2162854:
            if (MEM8(x21 + 0x7FB) != 0) goto L_2162870;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2162870:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2162884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2162884:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2162904;
            }
            Pixelfactor.IP.Engine.EngineASX.OnPlayerFleetCreated(MEM64(MEM64(x0 + 0xB8) + 0x10), x19);
            if (MEM8(x21 + 0x7FB) != 0) goto L_21628B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21628B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21628CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21628CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2162904;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50);
                goto L_2162904;
            }
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.ApplyDefaultSettingsToFleet(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50), x19);
            L_21628EC:
            return x19;
            L_2162904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216210C Offset: 0x216210C
        private static NpcPilot CreateNpcPilot(Unit unit)
        {
            if ((*(0x3B0C051) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2162180;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilotSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<NpcPilotSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Person>()));
            *(0x3B0C051) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2162180:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2162190;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2162190:
            if (*(0x3B067FB) != 0) goto L_21621B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21621B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21621C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21621C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21623CC;
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x670), 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_21623CC;
            }
            Pixelfactor.IP.Engine.Person.Init(t1);
            t2 = UnityEngine.Component.get_transform(t1);
            if (unit == 0) {
                x0 = t2;
                goto L_21623CC;
            }
            t3 = UnityEngine.Component.get_transform(unit);
            if (t2 == 0) {
                x0 = t3;
                goto L_21623CC;
            }
            UnityEngine.Transform.SetParent(t2, t3);
            t4 = UnityEngine.Component.get_transform(t1);
            if (*(0x3B0666F) != 0) {
                x0 = t4;
                x20 = t1;
                x21 = t4;
                goto L_216225C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t1;
            x21 = t4;
            L_216225C:
            if (x21 == 0) goto L_21623CC;
            UnityEngine.Transform.set_localPosition(x21, 0);
            Pixelfactor.IP.Engine.Person.set_Faction(x20, MEM64(unit + 0xA8));
            MEM8(x20 + 0x70) = 1;
            Pixelfactor.IP.Engine.Person.AutoAssignAvatarProfileFromFactionIfNone(x20);
            Pixelfactor.IP.Engine.Person.RandomizeNameAndPersonalityAndAssignDialog(x20);
            Pixelfactor.IP.Engine.Person.AssignFirstPilotRankIfNull(x20);
            t5 = UnityEngine.Component.GetComponent<object>(x20);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t5;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21622F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t5;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21622F4:
            t6 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t6 & 1) == 0) goto L_216232C;
            t7 = UnityEngine.Component.get_gameObject(x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_21623CC;
            }
            t8 = UnityEngine.GameObject.AddComponent<object>(t7);
            x21 = t8;
            L_216232C:
            t9 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (x21 == 0) goto L_21623CC;
            MEM32(x21 + 0x18) = t9;
            t10 = UnityEngine.Component.GetComponent<object>(x20);
            if (t10 == 0) {
                x0 = t10;
                goto L_21623CC;
            }
            Pixelfactor.IP.Engine.NpcPilot.Init(t10);
            if (MEM64(t10 + 0xE0) == 0) goto L_21623CC;
            MEM8(MEM64(t10 + 0xE0) + 0x25) = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t10;
                x21 = MEM64(unit + 0xA8);
                goto L_2162394;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t10;
            x21 = MEM64(unit + 0xA8);
            L_2162394:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) goto L_21623B8;
            Pixelfactor.IP.Engine.NpcPilot.SetCombatEfficiencyFromFactionRange(x20, MEM64(unit + 0xA8));
            L_21623B8:
            return x20;
            L_21623CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2166408 Offset: 0x2166408
        private static void RemoveAutoPilotController(NpcPilot controller)
        {
            if ((*(0x3B0C052) & 1) != 0) {
                x19 = controller;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_216643C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C052) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_216643C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_216644C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_216644C:
            t1 = UnityEngine.Object.op_Inequality(controller, 0);
            if ((t1 & 1) == 0) goto L_21664F8;
            if (controller == 0) {
                x0 = t1;
                goto L_2166504;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(controller + 0x98);
                goto L_2166478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(controller + 0x98);
            L_2166478:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21664C0;
            if (MEM64(controller + 0x98) == 0) {
                x0 = MEM64(controller + 0x98);
                goto L_2166504;
            }
            t3 = UnityEngine.Component.get_gameObject(MEM64(controller + 0x98));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_21664B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_21664B4:
            UnityEngine.Object.DestroyImmediate(x20);
            L_21664C0:
            t4 = UnityEngine.Component.get_gameObject(controller);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t4;
                goto L_21664E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t4;
            L_21664E4:
            UnityEngine.Object.DestroyImmediate(x19); // tail call
            return;
            L_21664F8:
            return;
            L_2166504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2166508 Offset: 0x2166508
        public static void OrderAttackUnit(NewOrderTarget newOrderTarget, Unit targetUnit, bool stack)
        {
            if ((*(0x3B0C053) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = targetUnit;
                x19 = newOrderTarget;
                x2 = stack;
                x20 = targetUnit;
                x21 = stack;
                goto L_2166578;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C053) = 1;
            L_2166578:
            if (newOrderTarget == 0) goto L_2166774;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_2166774;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_21665C8;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21665B0:
            if (MEM64(x10 - 0x8) == x1) goto L_21665D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21665B0;
            }
            L_21665C8:
            il2cpp_helper_0xB00148(x19);
            goto L_21665E4;
            L_21665D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21665E4:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2166778;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_216661C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_216664C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2166634:
            if (MEM64(x10 - 0x8) == x1) goto L_216665C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166634;
            }
            L_216664C:
            il2cpp_helper_0xB00148(x19);
            goto L_2166668;
            L_216665C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2166668:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21666F8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21666A8;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2166690:
            if (MEM64(x10 - 0x8) == x1) goto L_21666B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166690;
            }
            L_21666A8:
            il2cpp_helper_0xB00148(x19);
            goto L_21666C4;
            L_21666B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21666C4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_21666E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_21666E4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderAttackUnit(x22, targetUnit, x21);
            goto L_216661C;
            L_21666F8:
            x20 = 0;
            L_21666FC:
            if (x19 == 0) goto L_2166758;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2166730;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2166718:
            if (MEM64(x10 - 0x8) == x1) goto L_2166740;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166718;
            }
            L_2166730:
            il2cpp_helper_0xB00148(x19);
            goto L_216674C;
            L_2166740:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_216674C:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2166758:
            if (x20 != 0) goto L_216677C;
            return;
            L_2166774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2166778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216677C:
            il2cpp_helper_0xAF5570(x20);
            goto L_2166790;
            L_2166790:
            if (x1 != 1) {
                x21 = x0;
                goto L_21667B0;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_21666FC;
            L_21667B0:
            if (x19 == 0) {
                x20 = 0;
                goto L_2166810;
            }
            x20 = 0;
            L_21667B8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21667E8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21667D0:
            if (MEM64(x10 - 0x8) == x1) goto L_21667F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21667D0;
            }
            L_21667E8:
            il2cpp_helper_0xB00148(x19);
            goto L_2166804;
            L_21667F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2166804:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2166810:
            if (x20 != 0) goto L_216681C;
            _Unwind_Resume(x21);
            L_216681C:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21667B8;
            }
            x21 = x0;
            goto L_2166810;
        }

        // RVA: 0x2166834 Offset: 0x2166834
        public static void OrderAttackUnit(Fleet fleet, Unit targetUnit, bool stack)
        {
            if ((*(0x3B0C054) & 1) != 0) {
                x1 = targetUnit;
                x19 = stack;
                x2 = stack;
                x20 = fleet;
                x22 = targetUnit;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackTargetOrder>()));
                goto L_2166880;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackTargetOrder>()));
            *(0x3B0C054) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AttackTargetOrder>()));
            L_2166880:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2166904;
            }
            MEM64(t1 + 0x60) = targetUnit;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), targetUnit);
            if (fleet == 0) goto L_2166904;
            if (MEM64(fleet + 0x148) == 0) {
                x0 = MEM64(fleet + 0x148);
                goto L_2166904;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(fleet + 0x148), targetUnit);
            MEM8(t1 + 0x28) = 0;
            MEM8(t1 + 0x58) = (t2 & 1);
            MEM32(t1 + 0x38) = 1;
            MEM32(t1 + 0x54) = 0x42200000;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_21668E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t1;
            L_21668E8:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x21, (stack & 1)); // tail call
            return;
            L_2166904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2166908 Offset: 0x2166908
        public static bool CanOrderAttackTarget(NewOrderTarget newOrderTarget, Unit target)
        {
            if ((*(0x3B0C055) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = target;
                x19 = newOrderTarget;
                x20 = target;
                goto L_2166970;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C055) = 1;
            L_2166970:
            if (newOrderTarget == 0) goto L_2166B84;
            if (MEM64(newOrderTarget + 0x20) == 0) {
                x19 = MEM64(newOrderTarget + 0x20);
                goto L_2166B84;
            }
            if (MEM16(MEM64(MEM64(newOrderTarget + 0x20)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x19 = MEM64(newOrderTarget + 0x20);
                goto L_21669B4;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(MEM64(newOrderTarget + 0x20)) + 0xB0) + 8);
            x19 = MEM64(newOrderTarget + 0x20);
            x8 = MEM64(MEM64(newOrderTarget + 0x20));
            x9 = MEM16(MEM64(MEM64(newOrderTarget + 0x20)) + 0x12A);
            L_216699C:
            if (MEM64(x10 - 0x8) == x1) goto L_21669C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216699C;
            }
            L_21669B4:
            il2cpp_helper_0xB00148(x19);
            goto L_21669D0;
            L_21669C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21669D0:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_2166B88;
            }
            x0 = t1;
            x19 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2166A04:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2166A34;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2166A1C:
            if (MEM64(x10 - 0x8) == x1) goto L_2166A44;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166A1C;
            }
            L_2166A34:
            il2cpp_helper_0xB00148(x19);
            goto L_2166A50;
            L_2166A44:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2166A50:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2166AF4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2166A90;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2166A78:
            if (MEM64(x10 - 0x8) == x1) goto L_2166AA0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166A78;
            }
            L_2166A90:
            il2cpp_helper_0xB00148(x19);
            goto L_2166AAC;
            L_2166AA0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2166AAC:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_2166B80;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_2166AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_2166AD0:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderAttackTarget(target, x21, x2);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2166A04;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_2166B04;
            }
            x0 = t4;
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_2166B5C;
            L_2166AF4:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_2166B5C;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_2166B04:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2166B34;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2166B1C:
            if (MEM64(x10 - 0x8) == x1) goto L_2166B44;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166B1C;
            }
            L_2166B34:
            il2cpp_helper_0xB00148(x19);
            goto L_2166B50;
            L_2166B44:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2166B50:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_2166B5C:
            if (x20 != 0) goto L_2166B8C;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_2166B80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2166B84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2166B88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2166B8C:
            il2cpp_helper_0xAF5570(x20);
            goto L_2166BA8;
            L_2166BA8:
            if (x1 != 1) {
                x21 = x0;
                goto L_2166BD4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                x23 = 0;
                goto L_2166B04;
            }
            x0 = t7;
            x20 = MEM64(t6);
            x21 = 0;
            x23 = 0;
            goto L_2166B5C;
            L_2166BD4:
            if (x19 == 0) {
                x20 = 0;
                goto L_2166C34;
            }
            x20 = 0;
            L_2166BDC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2166C0C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2166BF4:
            if (MEM64(x10 - 0x8) == x1) goto L_2166C1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166BF4;
            }
            L_2166C0C:
            il2cpp_helper_0xB00148(x19);
            goto L_2166C28;
            L_2166C1C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2166C28:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2166C34:
            if (x20 != 0) goto L_2166C40;
            _Unwind_Resume(x21);
            L_2166C40:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2166BDC;
            }
            x21 = x0;
            goto L_2166C34;
        }

        // RVA: 0x2166C58 Offset: 0x2166C58
        public static bool CanOrderAttackTarget(Unit target, Unit orderedUnit, Faction orderedUnitFaction)
        {
            if ((*(0x3B0C056) & 1) != 0) {
                x1 = orderedUnit;
                x19 = target;
                x2 = orderedUnitFaction;
                x20 = orderedUnit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2166CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C056) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2166CA0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2166CB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2166CB0:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2166DE8;
            }
            if (target == 0) {
                x0 = t1;
                goto L_2166E00;
            }
            if (MEM8(target + 0x30) == 0) {
                x0 = t1;
                x8 = MEM8(target + 0x30);
                goto L_2166DEC;
            }
            if (MEM64(target + 0xE0) == 0) {
                x0 = t1;
                goto L_2166E00;
            }
            if (MEM8(MEM64(target + 0xE0) + 0x68) == 0) {
                x0 = t1;
                x8 = MEM8(MEM64(target + 0xE0) + 0x68);
                goto L_2166DEC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2166CF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2166CF0:
            t2 = UnityEngine.Object.op_Inequality(target, orderedUnit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2166DE8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2166D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2166D1C:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(target);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_2166D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_2166D40:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) != 0) goto L_2166DAC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2166D64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2166D64:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(target);
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(orderedUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t6;
                x21 = t5;
                goto L_2166D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t6;
            x21 = t5;
            L_2166D98:
            t7 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2166DE8;
            }
            L_2166DAC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(target + 0x90);
                goto L_2166DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(target + 0x90);
            L_2166DC0:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2166DE8;
            }
            t9 = Pixelfactor.IP.Engine.Unit.get_IsDocked(target);
            x0 = t9;
            x8 = (t9 ^ 1);
            goto L_2166DEC;
            L_2166DE8:
            x8 = 0;
            L_2166DEC:
            return (x8 & 1);
            L_2166E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2166E04 Offset: 0x2166E04
        public static bool CanOrderCollectTarget(NewOrderTarget newOrderTarget, Unit targetUnit)
        {
            if ((*(0x3B0C057) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = targetUnit;
                x19 = newOrderTarget;
                x20 = targetUnit;
                goto L_2166E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C057) = 1;
            L_2166E6C:
            if (newOrderTarget == 0) goto L_2167078;
            if (MEM64(newOrderTarget + 0x20) == 0) {
                x19 = MEM64(newOrderTarget + 0x20);
                goto L_2167078;
            }
            if (MEM16(MEM64(MEM64(newOrderTarget + 0x20)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x19 = MEM64(newOrderTarget + 0x20);
                goto L_2166EB0;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(MEM64(newOrderTarget + 0x20)) + 0xB0) + 8);
            x19 = MEM64(newOrderTarget + 0x20);
            x8 = MEM64(MEM64(newOrderTarget + 0x20));
            x9 = MEM16(MEM64(MEM64(newOrderTarget + 0x20)) + 0x12A);
            L_2166E98:
            if (MEM64(x10 - 0x8) == x1) goto L_2166EC0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166E98;
            }
            L_2166EB0:
            il2cpp_helper_0xB00148(x19);
            goto L_2166ECC;
            L_2166EC0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2166ECC:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_216707C;
            }
            x0 = t1;
            x19 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2166F00:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2166F30;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2166F18:
            if (MEM64(x10 - 0x8) == x1) goto L_2166F40;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166F18;
            }
            L_2166F30:
            il2cpp_helper_0xB00148(x19);
            goto L_2166F4C;
            L_2166F40:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2166F4C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2166FEC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2166F8C;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2166F74:
            if (MEM64(x10 - 0x8) == x1) goto L_2166F9C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2166F74;
            }
            L_2166F8C:
            il2cpp_helper_0xB00148(x19);
            goto L_2166FA8;
            L_2166F9C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2166FA8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_2166FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_2166FC8:
            t4 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderCollectTarget(x21, targetUnit);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2166F00;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_2166FFC;
            }
            x0 = t4;
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_2167054;
            L_2166FEC:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_2167054;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_2166FFC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_216702C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167014:
            if (MEM64(x10 - 0x8) == x1) goto L_216703C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167014;
            }
            L_216702C:
            il2cpp_helper_0xB00148(x19);
            goto L_2167048;
            L_216703C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167048:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_2167054:
            if (x20 != 0) goto L_2167080;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_2167078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216707C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2167080:
            il2cpp_helper_0xAF5570(x20);
            goto L_2167098;
            L_2167098:
            if (x1 != 1) {
                x21 = x0;
                goto L_21670C4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                x23 = 0;
                goto L_2166FFC;
            }
            x0 = t7;
            x20 = MEM64(t6);
            x21 = 0;
            x23 = 0;
            goto L_2167054;
            L_21670C4:
            if (x19 == 0) {
                x20 = 0;
                goto L_2167124;
            }
            x20 = 0;
            L_21670CC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21670FC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21670E4:
            if (MEM64(x10 - 0x8) == x1) goto L_216710C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21670E4;
            }
            L_21670FC:
            il2cpp_helper_0xB00148(x19);
            goto L_2167118;
            L_216710C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167118:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2167124:
            if (x20 != 0) goto L_2167130;
            _Unwind_Resume(x21);
            L_2167130:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21670CC;
            }
            x21 = x0;
            goto L_2167124;
        }

        // RVA: 0x2167148 Offset: 0x2167148
        public static bool CanOrderCollectTarget(Unit unit, Unit target)
        {
            if ((*(0x3B0C058) & 1) != 0) {
                x0 = unit;
                x1 = target;
                x19 = target;
                x20 = unit;
                goto L_2167188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C058) = 1;
            L_2167188:
            if (unit == 0) goto L_2167264;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21671B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21671B8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2167250;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21671E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21671E4:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.HasTractorBeam(unit);
            if ((t3 & 1) == 0) goto L_2167250;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2167204;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2167204:
            t4 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t4 & 1) == 0) goto L_2167250;
            if (target == 0) {
                x0 = t4;
                goto L_2167264;
            }
            if (MEM8(target + 0x30) == 0) goto L_2167250;
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(target);
            if (t5 != 4) goto L_2167250;
            if (MEM64(target + 0x80) == 0) {
                x0 = t5;
                goto L_2167264;
            }
            x0 = (MEM32(MEM64(target + 0x80) + 0x38) > 0 ? 1 : 0);
            goto L_2167254;
            L_2167250:
            x0 = 0;
            L_2167254:
            return x0;
            L_2167264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2167268 Offset: 0x2167268
        public static void OrderAutonomousTrade(NewOrderTarget newOrderTarget, bool stack, Action<AutonomousTradeOrder> setupAction)
        {
            if ((*(0x3B0C059) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = stack;
                x19 = newOrderTarget;
                x2 = setupAction;
                x20 = setupAction;
                x21 = stack;
                goto L_21672D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C059) = 1;
            L_21672D8:
            if (newOrderTarget == 0) goto L_21674D4;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_21674D4;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2167328;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2167310:
            if (MEM64(x10 - 0x8) == x1) goto L_2167338;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167310;
            }
            L_2167328:
            il2cpp_helper_0xB00148(x19);
            goto L_2167344;
            L_2167338:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167344:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21674D8;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_216737C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21673AC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167394:
            if (MEM64(x10 - 0x8) == x1) goto L_21673BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167394;
            }
            L_21673AC:
            il2cpp_helper_0xB00148(x19);
            goto L_21673C8;
            L_21673BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21673C8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2167458;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2167408;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21673F0:
            if (MEM64(x10 - 0x8) == x1) goto L_2167418;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21673F0;
            }
            L_2167408:
            il2cpp_helper_0xB00148(x19);
            goto L_2167424;
            L_2167418:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167424:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_2167444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_2167444:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderAutonomousTrade(x22, x21, setupAction);
            goto L_216737C;
            L_2167458:
            x20 = 0;
            L_216745C:
            if (x19 == 0) goto L_21674B8;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2167490;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167478:
            if (MEM64(x10 - 0x8) == x1) goto L_21674A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167478;
            }
            L_2167490:
            il2cpp_helper_0xB00148(x19);
            goto L_21674AC;
            L_21674A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21674AC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21674B8:
            if (x20 != 0) goto L_21674DC;
            return;
            L_21674D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21674D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21674DC:
            il2cpp_helper_0xAF5570(x20);
            goto L_21674F0;
            L_21674F0:
            if (x1 != 1) {
                x21 = x0;
                goto L_2167510;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_216745C;
            L_2167510:
            if (x19 == 0) {
                x20 = 0;
                goto L_2167570;
            }
            x20 = 0;
            L_2167518:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2167548;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167530:
            if (MEM64(x10 - 0x8) == x1) goto L_2167558;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167530;
            }
            L_2167548:
            il2cpp_helper_0xB00148(x19);
            goto L_2167564;
            L_2167558:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167564:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2167570:
            if (x20 != 0) goto L_216757C;
            _Unwind_Resume(x21);
            L_216757C:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2167518;
            }
            x21 = x0;
            goto L_2167570;
        }

        // RVA: 0x2167594 Offset: 0x2167594
        public static void OrderAutonomousTrade(Fleet fleet, bool stack, Action<AutonomousTradeOrder> setupAction)
        {
            if ((*(0x3B0C05A) & 1) != 0) {
                x1 = stack;
                x19 = fleet;
                x2 = setupAction;
                x20 = stack;
                x21 = setupAction;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTradeOrder>()));
                goto L_21675E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTradeOrder>()));
            *(0x3B0C05A) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<AutonomousTradeOrder>()));
            L_21675E0:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2167640;
            }
            MEM8(t1 + 0x28) = 0;
            if (setupAction == 0) {
                x22 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_2167614;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x22 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2167614:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2167624;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2167624:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (stack & 1)); // tail call
            return;
            L_2167640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2167644 Offset: 0x2167644
        public static void OrderSellCargo(NewOrderTarget newOrderTarget, bool stack, Action<SellCargoOrder> setupAction)
        {
            if ((*(0x3B0C05B) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = stack;
                x19 = newOrderTarget;
                x2 = setupAction;
                x20 = setupAction;
                x21 = stack;
                goto L_21676B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C05B) = 1;
            L_21676B4:
            if (newOrderTarget == 0) goto L_21678B0;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_21678B0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2167704;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21676EC:
            if (MEM64(x10 - 0x8) == x1) goto L_2167714;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21676EC;
            }
            L_2167704:
            il2cpp_helper_0xB00148(x19);
            goto L_2167720;
            L_2167714:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167720:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_21678B4;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2167758:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2167788;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167770:
            if (MEM64(x10 - 0x8) == x1) goto L_2167798;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167770;
            }
            L_2167788:
            il2cpp_helper_0xB00148(x19);
            goto L_21677A4;
            L_2167798:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21677A4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2167834;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21677E4;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21677CC:
            if (MEM64(x10 - 0x8) == x1) goto L_21677F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21677CC;
            }
            L_21677E4:
            il2cpp_helper_0xB00148(x19);
            goto L_2167800;
            L_21677F4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167800:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_2167820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_2167820:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderSellCargo(x22, x21, setupAction);
            goto L_2167758;
            L_2167834:
            x20 = 0;
            L_2167838:
            if (x19 == 0) goto L_2167894;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_216786C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167854:
            if (MEM64(x10 - 0x8) == x1) goto L_216787C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167854;
            }
            L_216786C:
            il2cpp_helper_0xB00148(x19);
            goto L_2167888;
            L_216787C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167888:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2167894:
            if (x20 != 0) goto L_21678B8;
            return;
            L_21678B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21678B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21678B8:
            il2cpp_helper_0xAF5570(x20);
            goto L_21678CC;
            L_21678CC:
            if (x1 != 1) {
                x21 = x0;
                goto L_21678EC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2167838;
            L_21678EC:
            if (x19 == 0) {
                x20 = 0;
                goto L_216794C;
            }
            x20 = 0;
            L_21678F4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2167924;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216790C:
            if (MEM64(x10 - 0x8) == x1) goto L_2167934;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216790C;
            }
            L_2167924:
            il2cpp_helper_0xB00148(x19);
            goto L_2167940;
            L_2167934:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167940:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_216794C:
            if (x20 != 0) goto L_2167958;
            _Unwind_Resume(x21);
            L_2167958:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21678F4;
            }
            x21 = x0;
            goto L_216794C;
        }

        // RVA: 0x2167970 Offset: 0x2167970
        public static void OrderSellCargo(Fleet fleet, bool stack, Action<SellCargoOrder> setupAction)
        {
            if ((*(0x3B0C05C) & 1) != 0) {
                x1 = stack;
                x19 = fleet;
                x2 = setupAction;
                x20 = stack;
                x21 = setupAction;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellCargoOrder>()));
                goto L_21679BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellCargoOrder>()));
            *(0x3B0C05C) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<SellCargoOrder>()));
            L_21679BC:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2167A1C;
            }
            MEM8(t1 + 0x28) = 0;
            if (setupAction == 0) {
                x22 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21679F0;
            }
            t2 = INDIRECT_CALL(MEM64(setupAction + 0x18))(MEM64(setupAction + 0x40), t1, MEM64(setupAction + 0x28), x3, x4, x5, x6, x7);
            x22 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21679F0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2167A00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2167A00:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x22, (stack & 1)); // tail call
            return;
            L_2167A1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2167A20 Offset: 0x2167A20
        public static void OrderFollowTarget(NewOrderTarget newOrderTarget, Unit target, bool stack)
        {
            if ((*(0x3B0C05D) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = target;
                x19 = newOrderTarget;
                x2 = stack;
                x20 = target;
                x21 = stack;
                goto L_2167A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C05D) = 1;
            L_2167A90:
            if (newOrderTarget == 0) goto L_2167C8C;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_2167C8C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2167AE0;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2167AC8:
            if (MEM64(x10 - 0x8) == x1) goto L_2167AF0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167AC8;
            }
            L_2167AE0:
            il2cpp_helper_0xB00148(x19);
            goto L_2167AFC;
            L_2167AF0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167AFC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2167C90;
            }
            x0 = t2;
            x19 = t2;
            x21 = (stack & 1);
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2167B34:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2167B64;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167B4C:
            if (MEM64(x10 - 0x8) == x1) goto L_2167B74;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167B4C;
            }
            L_2167B64:
            il2cpp_helper_0xB00148(x19);
            goto L_2167B80;
            L_2167B74:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167B80:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2167C10;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2167BC0;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167BA8:
            if (MEM64(x10 - 0x8) == x1) goto L_2167BD0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167BA8;
            }
            L_2167BC0:
            il2cpp_helper_0xB00148(x19);
            goto L_2167BDC;
            L_2167BD0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167BDC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t4;
                goto L_2167BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t4;
            L_2167BFC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderFollowTarget(x22, target, x21);
            goto L_2167B34;
            L_2167C10:
            x20 = 0;
            L_2167C14:
            if (x19 == 0) goto L_2167C70;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2167C48;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167C30:
            if (MEM64(x10 - 0x8) == x1) goto L_2167C58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167C30;
            }
            L_2167C48:
            il2cpp_helper_0xB00148(x19);
            goto L_2167C64;
            L_2167C58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167C64:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2167C70:
            if (x20 != 0) goto L_2167C94;
            return;
            L_2167C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2167C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2167C94:
            il2cpp_helper_0xAF5570(x20);
            goto L_2167CA8;
            L_2167CA8:
            if (x1 != 1) {
                x21 = x0;
                goto L_2167CC8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2167C14;
            L_2167CC8:
            if (x19 == 0) {
                x20 = 0;
                goto L_2167D28;
            }
            x20 = 0;
            L_2167CD0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2167D00;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2167CE8:
            if (MEM64(x10 - 0x8) == x1) goto L_2167D10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2167CE8;
            }
            L_2167D00:
            il2cpp_helper_0xB00148(x19);
            goto L_2167D1C;
            L_2167D10:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2167D1C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2167D28:
            if (x20 != 0) goto L_2167D34;
            _Unwind_Resume(x21);
            L_2167D34:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2167CD0;
            }
            x21 = x0;
            goto L_2167D28;
        }

        // RVA: 0x2167D4C Offset: 0x2167D4C
        public static void OrderFollowTarget(Fleet fleet, Unit target, bool stack)
        {
            if ((*(0x3B0C05E) & 1) != 0) {
                x1 = target;
                x19 = stack;
                x2 = stack;
                x20 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
                x22 = target;
                x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
                goto L_2167DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            *(0x3B0C05E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            L_2167DC4:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2167EC8;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            MEM64(x0 + 0x40) = target;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), target);
            MEM8((x0 + 0x40) - 0x30) = 1;
            if (t1 == 0) goto L_2167EC8;
            MEM64(t1 + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((t1 + 0x70), x0);
            MEM8((t1 + 0x70) - 0x17) = 1;
            MEM8((t1 + 0x70) - 0x48) = 1;
            if (*(0x3B080F3) != 0) {
                x21 = t1;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                x25 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                goto L_2167E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            x21 = t1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x25 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            L_2167E58:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, MEM64(x25));
            MEM8(x21 + 0x58) = 0;
            MEM64(x21 + 0x5C) = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2167E9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2167E9C:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x21, (stack & 1));
            return;
            L_2167EC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2167ECC Offset: 0x2167ECC
        public static void DisbandPlayerFleet(Fleet fleet)
        {
            if ((*(0x3B0C05F) & 1) != 0) {
                x19 = fleet;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2167F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Null fleet" /* string literal */);
            *(0x3B0C05F) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2167F34:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2167F44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2167F44:
            t1 = UnityEngine.Object.op_Equality(fleet, 0);
            if ((t1 & 1) == 0) goto L_2167F90;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Null fleet" /* string literal */);
                goto L_2167F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Null fleet" /* string literal */);
            L_2167F78:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_2167F90:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2167FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2167FA8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_2167FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_2167FC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2167FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2167FDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2168128;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t2;
                goto L_2168010;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t2;
            L_2168010:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_2168034;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_2168034:
            t4 = UnityEngine.Object.op_Equality(x20, x19);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_216810C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2168058;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2168058:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2168074;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2168074:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2168088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2168088:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2168128;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnitAutoPilotEnabled(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_216810C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21680B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21680B0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_21680CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21680CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21680E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21680E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2168128;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_2168128;
            }
            if (MEM64(t6 + 0x88) == 0) {
                x0 = MEM64(t6 + 0x88);
                goto L_2168128;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(t6 + 0x88), 0);
            L_216810C:
            if (x19 == 0) goto L_2168128;
            Pixelfactor.IP.Engine.Fleet.SafeDestroy(x19); // tail call
            return;
            L_2168128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216812C Offset: 0x216812C
        public static bool CanOrderProtectTarget(NewOrderTarget newOrderTarget, Unit targetUnit)
        {
            if ((*(0x3B0C060) & 1) != 0) {
                x1 = targetUnit;
                x19 = targetUnit;
                x20 = newOrderTarget;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2168168;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C060) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2168168:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2168178;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2168178:
            t1 = UnityEngine.Object.op_Equality(targetUnit, 0);
            if ((t1 & 1) != 0) goto L_21681F4;
            if (targetUnit == 0) {
                x0 = t1;
                goto L_2168208;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(targetUnit + 0x90);
                goto L_21681A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(targetUnit + 0x90);
            L_21681A4:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) goto L_21681F4;
            if (newOrderTarget == 0) {
                x0 = t2;
                goto L_2168208;
            }
            t3 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(newOrderTarget, targetUnit);
            if ((t3 & 1) != 0) goto L_21681F4;
            if (MEM8(newOrderTarget + 0x48) == 0) goto L_21681F4;
            t4 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(targetUnit, MEM64(newOrderTarget + 0x50));
            x0 = ((-t4) & 1);
            goto L_21681F8;
            L_21681F4:
            x0 = 0;
            L_21681F8:
            return x0;
            L_2168208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216820C Offset: 0x216820C
        public static bool CanOrderProtectTarget(Fleet fleet, Unit targetUnit)
        {
            if ((*(0x3B0C061) & 1) != 0) {
                x1 = targetUnit;
                x19 = targetUnit;
                x20 = fleet;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2168254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C061) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2168254:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2168264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2168264:
            t1 = UnityEngine.Object.op_Inequality(targetUnit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21682F8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2168290;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2168290:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(targetUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_21682B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_21682B4:
            t3 = UnityEngine.Object.op_Inequality(x21, fleet);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21682F8;
            }
            if (fleet == 0) {
                x0 = t3;
                goto L_2168310;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_IsMobile(fleet);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21682F8;
            }
            if (targetUnit == 0) {
                x0 = t4;
                goto L_2168310;
            }
            t5 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(targetUnit, MEM64(fleet + 0x148));
            x0 = t5;
            x8 = (t5 ^ 1);
            goto L_21682FC;
            L_21682F8:
            x8 = 0;
            L_21682FC:
            return (x8 & 1);
            L_2168310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2168314 Offset: 0x2168314
        public static void OrderWaitForAutoRepair(NewOrderTarget newOrderTarget, bool stack)
        {
            if ((*(0x3B0C062) & 1) != 0) {
                x0 = newOrderTarget;
                x1 = stack;
                x19 = newOrderTarget;
                x20 = stack;
                goto L_2168380;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C062) = 1;
            L_2168380:
            if (newOrderTarget == 0) goto L_2168578;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(newOrderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_2168578;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_21683D0;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21683B8:
            if (MEM64(x10 - 0x8) == x1) goto L_21683E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21683B8;
            }
            L_21683D0:
            il2cpp_helper_0xB00148(x19);
            goto L_21683EC;
            L_21683E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21683EC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_216857C;
            }
            x0 = t2;
            x19 = t2;
            x20 = (stack & 1);
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2168424:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2168454;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216843C:
            if (MEM64(x10 - 0x8) == x1) goto L_2168464;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216843C;
            }
            L_2168454:
            il2cpp_helper_0xB00148(x19);
            goto L_2168470;
            L_2168464:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168470:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21684FC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21684B0;
            }
            x0 = t3;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2168498:
            if (MEM64(x10 - 0x8) == x1) goto L_21684C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168498;
            }
            L_21684B0:
            il2cpp_helper_0xB00148(x19);
            goto L_21684CC;
            L_21684C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21684CC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_21684EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_21684EC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderWaitForAutoRepair(x21, x20);
            goto L_2168424;
            L_21684FC:
            x20 = 0;
            L_2168500:
            if (x19 == 0) goto L_216855C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2168534;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216851C:
            if (MEM64(x10 - 0x8) == x1) goto L_2168544;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216851C;
            }
            L_2168534:
            il2cpp_helper_0xB00148(x19);
            goto L_2168550;
            L_2168544:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168550:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_216855C:
            if (x20 != 0) goto L_2168580;
            return;
            L_2168578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_216857C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2168580:
            il2cpp_helper_0xAF5570(x20);
            goto L_2168594;
            L_2168594:
            if (x1 != 1) goto L_21685AC;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2168500;
            L_21685AC:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_2168610;
            }
            x20 = 0;
            L_21685B8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21685E8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21685D0:
            if (MEM64(x10 - 0x8) == x1) goto L_21685F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21685D0;
            }
            L_21685E8:
            il2cpp_helper_0xB00148(x19);
            goto L_2168604;
            L_21685F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168604:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2168610:
            if (x20 != 0) goto L_216861C;
            _Unwind_Resume(x0);
            L_216861C:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_21685B8;
            goto L_2168610;
        }

        // RVA: 0x2168634 Offset: 0x2168634
        public static void OrderWaitForAutoRepair(Fleet fleet, bool stack)
        {
            if ((*(0x3B0C063) & 1) != 0) {
                x1 = stack;
                x19 = fleet;
                x20 = stack;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitForAutoRepairOrder>()));
                goto L_216867C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitForAutoRepairOrder>()));
            *(0x3B0C063) = 1;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitForAutoRepairOrder>()));
            L_216867C:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_21686D0;
            }
            MEM32(t1 + 0x5C) = 0x3f800000;
            MEM64(t1 + 0x54) = ?;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_21686B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x21 = t1;
            L_21686B4:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x21, (stack & 1)); // tail call
            return;
            L_21686D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21686D4 Offset: 0x21686D4
        public static List<Sector> GetPlayerUniverseMapPickableSectors()
        {
            if ((*(0x3B0C064) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2168710;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Sector>()));
            *(0x3B0C064) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2168710:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2168720;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2168720:
            if (*(0x3B067FB) != 0) goto L_2168740;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2168740:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2168754;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2168754:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2168794;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2168794;
            }
            if (MEM64(t1 + 0xA0) == 0) {
                x0 = MEM64(t1 + 0xA0);
                goto L_2168794;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.GetCopyOfDiscoveredSectors(MEM64(t1 + 0xA0));
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_2168794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2168798 Offset: 0x2168798
        public static List<Sector> GetPlayerUniverseMapPickableSectorsWithEnabledNavigation()
        {
            if ((*(0x3B0C065) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2168808;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c.<GetPlayerUniverseMapPickableSectorsWithEnabledNavigation>b__107_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
            *(0x3B0C065) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2168808:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2168818;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2168818:
            if (*(0x3B067FB) != 0) goto L_2168838;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2168838:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_216884C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_216884C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2168938;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2168938;
            }
            if (MEM64(t1 + 0xA0) == 0) {
                x0 = MEM64(t1 + 0xA0);
                goto L_2168938;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetCopyOfDiscoveredSectors(MEM64(t1 + 0xA0));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c) + 0xE0) != 0) {
                x19 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c);
                goto L_2168898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
            x19 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c);
            L_2168898:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_2168904;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Sector, bool>));
                goto L_21688C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<Sector, bool>));
            x8 = MEM64(x22);
            L_21688C0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2168938;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.OrdersHelper.<>c.<GetPlayerUniverseMapPickableSectorsWithEnabledNavigation>b__107_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_2168904:
            System.Linq.Enumerable.Where<object>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_2168938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216893C Offset: 0x216893C
        public static void OrderUndock(NewOrderTarget orderTarget, bool stack)
        {
            if ((*(0x3B0C066) & 1) != 0) {
                x0 = orderTarget;
                x1 = stack;
                x19 = orderTarget;
                x20 = 0x3b0c000;
                goto L_21689A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C066) = 1;
            x20 = 0x3b0c000;
            L_21689A0:
            if (orderTarget == 0) goto L_2168B90;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_2168B90;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_21689F0;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21689D8:
            if (MEM64(x10 - 0x8) == x1) goto L_2168A00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21689D8;
            }
            L_21689F0:
            il2cpp_helper_0xB00148(x19);
            goto L_2168A0C;
            L_2168A00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168A0C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x21 = &slot(typeof(System.IDisposable));
                goto L_2168B94;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2168A40:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2168A70;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2168A58:
            if (MEM64(x10 - 0x8) == x1) goto L_2168A80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168A58;
            }
            L_2168A70:
            il2cpp_helper_0xB00148(x19);
            goto L_2168A8C;
            L_2168A80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168A8C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2168B18;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2168ACC;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2168AB4:
            if (MEM64(x10 - 0x8) == x1) goto L_2168ADC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168AB4;
            }
            L_2168ACC:
            il2cpp_helper_0xB00148(x19);
            goto L_2168AE8;
            L_2168ADC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168AE8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t4;
                goto L_2168B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t4;
            L_2168B08:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderUndock(x20, 0);
            goto L_2168A40;
            L_2168B18:
            x20 = 0;
            L_2168B1C:
            if (x19 == 0) goto L_2168B78;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2168B50;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2168B38:
            if (MEM64(x10 - 0x8) == x1) goto L_2168B60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168B38;
            }
            L_2168B50:
            il2cpp_helper_0xB00148(x19);
            goto L_2168B6C;
            L_2168B60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168B6C:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2168B78:
            if (x20 != 0) goto L_2168B98;
            return;
            L_2168B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2168B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2168B98:
            il2cpp_helper_0xAF5570(x20);
            goto L_2168BAC;
            L_2168BAC:
            if (x1 != 1) goto L_2168BC4;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2168B1C;
            L_2168BC4:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_2168C28;
            }
            x20 = 0;
            L_2168BD0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2168C00;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2168BE8:
            if (MEM64(x10 - 0x8) == x1) goto L_2168C10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168BE8;
            }
            L_2168C00:
            il2cpp_helper_0xB00148(x19);
            goto L_2168C1C;
            L_2168C10:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168C1C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2168C28:
            if (x20 != 0) goto L_2168C34;
            _Unwind_Resume(x0);
            L_2168C34:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_2168BD0;
            goto L_2168C28;
        }

        // RVA: 0x2168C4C Offset: 0x2168C4C
        public static void OrderUndock(Fleet fleet, bool stack)
        {
            if ((*(0x3B0C067) & 1) != 0) {
                x1 = stack;
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<UndockOrder>()));
                goto L_2168C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<UndockOrder>()));
            *(0x3B0C067) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<UndockOrder>()));
            L_2168C8C:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2168CD0;
            }
            MEM8(t1 + 0x28) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_2168CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_2168CB8:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x20, 1); // tail call
            return;
            L_2168CD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2168CD4 Offset: 0x2168CD4
        public static void OrderExplore(NewOrderTarget orderTarget, bool stack)
        {
            if ((*(0x3B0C068) & 1) != 0) {
                x0 = orderTarget;
                x1 = stack;
                x19 = orderTarget;
                x20 = 0x3b0c000;
                goto L_2168D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C068) = 1;
            x20 = 0x3b0c000;
            L_2168D38:
            if (orderTarget == 0) goto L_2168F28;
            t1 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.CreateAndReturnFleets(orderTarget);
            if (t1 == 0) {
                x0 = t1;
                goto L_2168F28;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
                x19 = t1;
                goto L_2168D88;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Fleet>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2168D70:
            if (MEM64(x10 - 0x8) == x1) goto L_2168D98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168D70;
            }
            L_2168D88:
            il2cpp_helper_0xB00148(x19);
            goto L_2168DA4;
            L_2168D98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168DA4:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x21 = &slot(typeof(System.IDisposable));
                goto L_2168F2C;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Fleet>));
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_2168DD8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2168E08;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2168DF0:
            if (MEM64(x10 - 0x8) == x1) goto L_2168E18;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168DF0;
            }
            L_2168E08:
            il2cpp_helper_0xB00148(x19);
            goto L_2168E24;
            L_2168E18:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168E24:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2168EB0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2168E64;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2168E4C:
            if (MEM64(x10 - 0x8) == x1) goto L_2168E74;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168E4C;
            }
            L_2168E64:
            il2cpp_helper_0xB00148(x19);
            goto L_2168E80;
            L_2168E74:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168E80:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t4;
                goto L_2168EA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t4;
            L_2168EA0:
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderExplore(x20, 0);
            goto L_2168DD8;
            L_2168EB0:
            x20 = 0;
            L_2168EB4:
            if (x19 == 0) goto L_2168F10;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2168EE8;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2168ED0:
            if (MEM64(x10 - 0x8) == x1) goto L_2168EF8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168ED0;
            }
            L_2168EE8:
            il2cpp_helper_0xB00148(x19);
            goto L_2168F04;
            L_2168EF8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168F04:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2168F10:
            if (x20 != 0) goto L_2168F30;
            return;
            L_2168F28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2168F2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2168F30:
            il2cpp_helper_0xAF5570(x20);
            goto L_2168F44;
            L_2168F44:
            if (x1 != 1) goto L_2168F5C;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_2168EB4;
            L_2168F5C:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_2168FC0;
            }
            x20 = 0;
            L_2168F68:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2168F98;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2168F80:
            if (MEM64(x10 - 0x8) == x1) goto L_2168FA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2168F80;
            }
            L_2168F98:
            il2cpp_helper_0xB00148(x19);
            goto L_2168FB4;
            L_2168FA8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2168FB4:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2168FC0:
            if (x20 != 0) goto L_2168FCC;
            _Unwind_Resume(x0);
            L_2168FCC:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_2168F68;
            goto L_2168FC0;
        }

        // RVA: 0x2168FE4 Offset: 0x2168FE4
        public static void OrderExplore(Fleet fleet, bool stack)
        {
            if ((*(0x3B0C069) & 1) != 0) {
                x1 = stack;
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
                goto L_2169024;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
            *(0x3B0C069) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ExploreOrder>()));
            L_2169024:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_2169068;
            }
            MEM8(t1 + 0x28) = 0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t1;
                goto L_2169050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t1;
            L_2169050:
            Pixelfactor.IP.UI.Screens.OrdersHelper.SetFleetOrder(fleet, x20, 1); // tail call
            return;
            L_2169068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216906C Offset: 0x216906C
        public static Fleet CreateFleetForUnits(Sector sector, Vector3 sectorPosition, IEnumerable<Unit> units)
        {
            if ((*(0x3B0C06A) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sectorPosition;
                x19 = sectorPosition;
                x2 = units;
                x20 = sector;
                x21 = 0x3b0c000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21690FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C06A) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x21 = 0x3b0c000;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21690FC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_216910C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_216910C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_216912C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_216912C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2169140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2169140:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21693C4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = t1;
                goto L_2169174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x21 = t1;
            L_2169174:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2169188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2169188:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21693C4;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_21691B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_21691B0:
            t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.CreateAndInitPlayerFleet(x21, sector, x22, x3);
            if (sectorPosition == 0) {
                x0 = t2;
                goto L_21693C4;
            }
            if (MEM16(MEM64(sectorPosition) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
                x20 = t2;
                goto L_216920C;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<Unit>);
            x10 = (MEM64(MEM64(sectorPosition) + 0xB0) + 8);
            x20 = t2;
            x8 = MEM64(sectorPosition);
            x9 = MEM16(MEM64(sectorPosition) + 0x12A);
            L_21691F4:
            if (MEM64(x10 - 0x8) == x1) goto L_216921C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21691F4;
            }
            L_216920C:
            il2cpp_helper_0xB00148(sectorPosition);
            goto L_2169228;
            L_216921C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2169228:
            t3 = INDIRECT_CALL(MEM64(x0))(sectorPosition, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21693C8;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Unit>));
            L_2169254:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2169284;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216926C:
            if (MEM64(x10 - 0x8) == x1) goto L_2169294;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216926C;
            }
            L_2169284:
            il2cpp_helper_0xB00148(x19);
            goto L_21692A0;
            L_2169294:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21692A0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_216933C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21692E0;
            }
            x0 = t4;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21692C8:
            if (MEM64(x10 - 0x8) == x1) goto L_21692F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21692C8;
            }
            L_21692E0:
            il2cpp_helper_0xB00148(x19);
            goto L_21692FC;
            L_21692F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21692FC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t5;
                goto L_216931C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t5;
            L_216931C:
            t6 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpc(x21, 1);
            if (t6 == 0) {
                x0 = t6;
                goto L_21693C0;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t6, x20);
            goto L_2169254;
            L_216933C:
            x21 = 0;
            L_2169340:
            if (x19 == 0) goto L_216939C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2169374;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_216935C:
            if (MEM64(x10 - 0x8) == x1) goto L_2169384;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216935C;
            }
            L_2169374:
            il2cpp_helper_0xB00148(x19);
            goto L_2169390;
            L_2169384:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2169390:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_216939C:
            if (x21 != 0) goto L_21693CC;
            return x20;
            L_21693C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21693C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21693C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21693CC:
            il2cpp_helper_0xAF5570(x21);
            goto L_21693E8;
            L_21693E8:
            if (x1 != 1) goto L_2169400;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x21 = MEM64(t8);
            goto L_2169340;
            L_2169400:
            if (x19 == 0) {
                x20 = x0;
                x21 = 0;
                goto L_2169464;
            }
            x20 = x0;
            x21 = 0;
            L_216940C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_216943C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2169424:
            if (MEM64(x10 - 0x8) == x1) goto L_216944C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2169424;
            }
            L_216943C:
            il2cpp_helper_0xB00148(x19);
            goto L_2169458;
            L_216944C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2169458:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2169464:
            if (x21 != 0) goto L_2169470;
            _Unwind_Resume(x20);
            L_2169470:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_216940C;
            }
            x20 = x0;
            goto L_2169464;
        }

        // RVA: 0x2169488 Offset: 0x2169488
        private static void .cctor()
        {
            if ((*(0x3B0C06B) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_21694C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0C06B) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_21694C4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2169508;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xB8), x0); // tail call
            return;
            L_2169508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
