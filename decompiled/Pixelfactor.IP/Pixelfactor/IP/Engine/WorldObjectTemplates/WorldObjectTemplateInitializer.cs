// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldObjectTemplates
// TypeDefIndex: 1685
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldObjectTemplates
{
    public static class WorldObjectTemplateInitializer
    {
        // ---- Methods ----

        // RVA: 0x2026D00 Offset: 0x2026D00
        public static WorldObjectTemplateInitializerResult InitObjectsInSector(GameObject prefab, Sector sector, Vector3 sectorPosition, Quaternion localRotation)
        {
            if ((*(0x3B0B51B) & 1) != 0) {
                f10 = f4;
                f11 = f3;
                f12 = f2;
                f13 = f1;
                f14 = f0;
                f8 = f5;
                f9 = f6;
                x0 = prefab;
                x1 = sector;
                x19 = prefab;
                x2 = sectorPosition;
                x23 = sector;
                x3 = localRotation;
                goto L_2026DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<FleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B51B) = 1;
            f10 = f4;
            f11 = f3;
            f12 = f2;
            f13 = f1;
            f14 = f0;
            f8 = f5;
            f9 = f6;
            L_2026DDC:
            local_8 = 0;
            if (sector == 0) goto L_2027430;
            local_0 = f9;
            local_8 = f8;
            t1 = UnityEngine.Component.get_transform(sector);
            if (t1 == 0) {
                x0 = t1;
                goto L_2027430;
            }
            UnityEngine.Transform.get_position(t1);
            t2 = UnityEngine.Component.get_transform(sector);
            if (t2 == 0) {
                x0 = t2;
                goto L_2027430;
            }
            UnityEngine.Transform.get_rotation(t2);
            t3 = UnityEngine.Component.get_transform(sector);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = ((f18 + (f16 + f17)) - f19);
                f11 = (((f24 * f1) + ((f11 * f3) + (f23 * f0))) - (f10 * f2));
                f12 = (f12 + f2);
                f14 = (f14 + f0);
                f15 = (f13 + f1);
                f8 = ((((f23 * f3) - (f11 * f0)) - (f10 * f1)) - (f24 * f2));
                f9 = ((f20 + f16) - f21);
                x20 = t3;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2026EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = ((f18 + (f16 + f17)) - f19);
            f11 = (((f24 * f1) + ((f11 * f3) + (f23 * f0))) - (f10 * f2));
            f12 = (f12 + f2);
            f14 = (f14 + f0);
            f15 = (f13 + f1);
            f8 = ((((f23 * f3) - (f11 * f0)) - (f10 * f1)) - (f24 * f2));
            f9 = ((f20 + f16) - f21);
            x20 = t3;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_2026EE0:
            t4 = UnityEngine.Object.Instantiate<object>(prefab, x20, MEM64(x21), x3);
            if (t4 == 0) {
                x0 = t4;
                goto L_2027430;
            }
            t5 = UnityEngine.GameObject.GetComponentsInChildren<object>(t4);
            local_8 = t5;
            IL2CPP_WRITE_BARRIER((sp + 8), t5);
            t6 = UnityEngine.GameObject.GetComponentsInChildren<object>(t4, 1);
            t7 = UnityEngine.GameObject.GetComponentsInChildren<object>(t4, 1);
            t8 = UnityEngine.GameObject.GetComponentsInChildren<object>(t4, 1);
            t9 = UnityEngine.GameObject.GetComponentsInChildren<object>(t4, 1);
            t10 = UnityEngine.GameObject.GetComponentsInChildren<object>(t4, 1);
            if (x27 == 0) {
                x0 = t10;
                goto L_2027430;
            }
            if (MEM32(x27 + 0x18) < 1) {
                x0 = t10;
                x19 = t7;
                x20 = t6;
                x21 = t10;
                x22 = t9;
                x24 = t8;
                x25 = &slot(methodof(UnityEngine.GameObject.GetComponentsInChildren<FleetOrder>()));
                goto L_2027014;
            }
            x0 = t10;
            x19 = t7;
            x20 = t6;
            x21 = t10;
            x22 = t9;
            x24 = t8;
            x28 = 0;
            x8 = MEM32(x27 + 0x18);
            L_2026FD8:
            if (x28 >= x8) goto L_2027434;
            if (MEM64((x27 + x28) + 0x20) == 0) goto L_2027430;
            Pixelfactor.IP.Engine.Factions.Faction.Init(MEM64((x27 + x28) + 0x20));
            Pixelfactor.IP.Engine.Factions.Faction.CreateOrInitFactionAIIfNeeded(MEM64((x27 + x28) + 0x20));
            if ((x28 + 1) < MEM32(x27 + 0x18)) {
                x28 = (x28 + 1);
                x8 = MEM32(x27 + 0x18);
                goto L_2026FD8;
            }
            x25 = MEM64((x27 + x28) + 0x20);
            x28 = (x28 + 1);
            L_2027014:
            if (x20 == 0) goto L_2027430;
            if (MEM32(x20 + 0x18) < 1) goto L_2027088;
            x27 = 0;
            x8 = MEM32(x20 + 0x18);
            L_2027028:
            if (x27 >= x8) goto L_2027434;
            if (MEM64((x20 + x27) + 0x20) == 0) goto L_2027430;
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64((x20 + x27) + 0x20), sector);
            Pixelfactor.IP.Engine.Fleet.Init(MEM64((x20 + x27) + 0x20));
            t11 = INDIRECT_CALL(MEM64(MEM64(MEM64((x20 + x27) + 0x20)) + 0x1D8))(MEM64((x20 + x27) + 0x20), MEM64(MEM64(MEM64((x20 + x27) + 0x20)) + 0x1E0), x2, x3, x4, x5, x6, x7);
            if ((t11 & 1) == 0) {
                x0 = t11;
                x25 = MEM64((x20 + x27) + 0x20);
                goto L_2027078;
            }
            Pixelfactor.IP.Engine.SectorObject.ZeroPositionY(MEM64((x20 + x27) + 0x20));
            x25 = MEM64((x20 + x27) + 0x20);
            L_2027078:
            if ((x27 + 1) < MEM32(x20 + 0x18)) {
                x27 = (x27 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_2027028;
            }
            L_2027088:
            if (x19 == 0) goto L_2027430;
            if (MEM64(x19 + 0x18) < 1) goto L_20270E4;
            x25 = 0;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            x28 = (x19 + 0x20);
            x8 = (MEM64(x19 + 0x18) & 0xffffffff);
            L_20270AC:
            if (x25 >= x8) goto L_2027434;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(x28[x25]);
                goto L_20270C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(x28[x25]);
            L_20270C8:
            Pixelfactor.IP.Engine.WorldBase.InitNewGameUnit(x23);
            if ((x25 + 1) < MEM32(x19 + 0x18)) {
                x25 = (x25 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_20270AC;
            }
            x25 = (x25 + 1);
            L_20270E4:
            if (x24 == 0) goto L_2027430;
            if (MEM32(x24 + 0x18) < 1) goto L_20271A8;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x27 = 0;
            x28 = 0x3b06000;
            x8 = MEM32(x24 + 0x18);
            L_2027108:
            if (x27 >= x8) goto L_2027434;
            if (MEM64((x24 + x27) + 0x20) == 0) goto L_2027430;
            Pixelfactor.IP.Engine.Person.Init(MEM64((x24 + x27) + 0x20));
            Pixelfactor.IP.Engine.Person.RefreshName(MEM64((x24 + x27) + 0x20));
            Pixelfactor.IP.Engine.Person.FindCurrentUnit(MEM64((x24 + x27) + 0x20));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x25 = MEM64((x24 + x27) + 0x20);
                goto L_2027150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x25 = MEM64((x24 + x27) + 0x20);
            L_2027150:
            if (MEM8(x28 + 0x7FB) != 0) goto L_2027164;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x28 + 0x7FB) = x29;
            L_2027164:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2027178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2027178:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2027430;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2027430;
            }
            Pixelfactor.IP.Engine.WorldBase.OnInitNewGamePerson(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678), x25);
            if ((x27 + 1) < MEM32(x24 + 0x18)) {
                x27 = (x27 + 1);
                x8 = MEM32(x24 + 0x18);
                goto L_2027108;
            }
            L_20271A8:
            if (MEM32(x19 + 0x18) < 1) goto L_2027248;
            x24 = 0;
            x25 = (x19 + 0x20);
            x8 = MEM32(x19 + 0x18);
            L_20271BC:
            if (x24 >= x8) goto L_2027434;
            if (MEM64(x25[x24]) == 0) goto L_2027430;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(MEM64(x25[x24]) + 0x88);
                x27 = MEM64(x25[x24]);
                goto L_20271E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(MEM64(x25[x24]) + 0x88);
            x27 = MEM64(x25[x24]);
            L_20271E0:
            t12 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_2027238;
            }
            if (MEM64(x27 + 0x88) == 0) {
                x0 = t12;
                goto L_2027430;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(MEM64(x27 + 0x88) + 0x140);
                goto L_2027210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(MEM64(x27 + 0x88) + 0x140);
            L_2027210:
            t13 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_2027238;
            }
            if (MEM64(x27 + 0x88) == 0) {
                x0 = MEM64(x27 + 0x88);
                goto L_2027430;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.OnPilotChanged(MEM64(x27 + 0x88), 0);
            L_2027238:
            if ((x24 + 1) < MEM32(x19 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_20271BC;
            }
            L_2027248:
            if (x22 == 0) goto L_2027430;
            if (MEM32(x22 + 0x18) < 1) goto L_2027288;
            x23 = 0;
            x8 = MEM32(x22 + 0x18);
            L_202725C:
            if (x23 >= x8) goto L_2027434;
            if (MEM64((x22 + x23) + 0x20) == 0) {
                x0 = MEM64((x22 + x23) + 0x20);
                goto L_2027430;
            }
            Pixelfactor.IP.Engine.NpcPilot.Init(MEM64((x22 + x23) + 0x20));
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x22 + 0x18);
                goto L_202725C;
            }
            x23 = (x23 + 1);
            L_2027288:
            if (x21 == 0) goto L_2027430;
            if (MEM32(x21 + 0x18) < 1) goto L_20272C8;
            x22 = 0;
            x8 = MEM32(x21 + 0x18);
            L_202729C:
            if (x22 >= x8) goto L_2027434;
            if (MEM64((x21 + x22) + 0x20) == 0) {
                x0 = MEM64((x21 + x22) + 0x20);
                goto L_2027430;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.Init(MEM64((x21 + x22) + 0x20));
            if ((x22 + 1) < MEM32(x21 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_202729C;
            }
            x22 = (x22 + 1);
            L_20272C8:
            if (MEM32(x20 + 0x18) < 1) goto L_2027304;
            x21 = 0;
            x22 = (x20 + 0x20);
            x8 = MEM32(x20 + 0x18);
            L_20272DC:
            if (x21 >= x8) goto L_2027434;
            if (MEM64(x22[x21]) == 0) {
                x0 = MEM64(x22[x21]);
                goto L_2027430;
            }
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(MEM64(x22[x21]));
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_20272DC;
            }
            L_2027304:
            if (MEM32(x19 + 0x18) < 1) goto L_20273FC;
            x22 = 0;
            x23 = (x19 + 0x20);
            x8 = MEM32(x19 + 0x18);
            L_2027318:
            if (x22 >= x8) goto L_2027434;
            if (MEM64(x23[x22]) == 0) goto L_2027430;
            t14 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(x23[x22]));
            if (t14 != 1) {
                x0 = t14;
                goto L_20273EC;
            }
            if (MEM64(MEM64(x23[x22]) + 0x88) == 0) {
                x0 = t14;
                goto L_2027430;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = MEM64(x23[x22]);
                x21 = MEM64(MEM64(MEM64(x23[x22]) + 0x88) + 0x140);
                goto L_2027358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = MEM64(x23[x22]);
            x21 = MEM64(MEM64(MEM64(x23[x22]) + 0x88) + 0x140);
            L_2027358:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_20273EC;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t15;
                goto L_2027430;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x140) == 0) {
                x0 = t15;
                goto L_2027430;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20 + 0x88) + 0x140) + 0x88);
                goto L_2027390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(MEM64(MEM64(x20 + 0x88) + 0x140) + 0x88);
            L_2027390:
            t16 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_20273EC;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA8);
                goto L_20273B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(x20 + 0xA8);
            L_20273B8:
            t17 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_20273EC;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t17;
                goto L_2027430;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x140) == 0) {
                x0 = t17;
                goto L_2027430;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(x20, MEM64(MEM64(MEM64(x20 + 0x88) + 0x140) + 0x88));
            L_20273EC:
            if ((x22 + 1) < MEM32(x19 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_2027318;
            }
            L_20273FC:
            return t5;
            L_2027430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2027434:
            il2cpp_helper_0xB0EBC8(x0);
        }
    }
}
