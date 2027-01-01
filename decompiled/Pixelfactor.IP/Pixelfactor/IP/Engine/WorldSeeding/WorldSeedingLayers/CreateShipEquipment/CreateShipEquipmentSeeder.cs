// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipEquipment
// TypeDefIndex: 1543
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipEquipment
{
    public class CreateShipEquipmentSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x200D970 Offset: 0x200D970
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B455) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_200DA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding ship equipment..." /* string literal */);
            *(0x3B0B455) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_200DA48:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200DA68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200DA68:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_200DAA8;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Seeding ship equipment..." /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_200DA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Seeding ship equipment..." /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_200DA94:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_200DAA8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_200DAB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_200DAB8:
            if (*(0x3B07B16) != 0) goto L_200DAD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_200DAD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200DAEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200DAEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200DCE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_200DCE4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200DB1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_200DB1C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_200DB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_200DB3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200DB50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200DB50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200DCE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_200DCE4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            f8 = ?;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_200DBBC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200DC84;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_200DCD8;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 1);
            if (t4 == 0) {
                x0 = t4;
                goto L_200DBBC;
            }
            t5 = System.Collections.Generic.HashSet<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_200DC00:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_200DC3C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_200DC24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_200DC24:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.AddUnitEquipment(x20, x19, 0);
            goto L_200DC00;
            L_200DC3C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x20 = 0;
                goto L_200DCDC;
            }
            if (3 == 3) {
                x20 = 0;
                goto L_200DBBC;
            }
            if (3 == 0) {
                x20 = 0;
                goto L_200DBBC;
            }
            goto L_200DC84;
            L_200DC84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_200DC90:
            return;
            L_200DCD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200DCDC:
            il2cpp_helper_0xAF5570(x20);
            L_200DCE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200DD08;
            L_200DD08:
            if (x1 != 1) {
                x19 = x0;
                goto L_200DD3C;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t7) == 0) goto L_200DC90;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_200DD3C:
            x20 = 0;
            goto L_200DD48;
            L_200DD48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_200DD60;
            _Unwind_Resume(x19);
            L_200DD60:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200DD6C Offset: 0x200DD6C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
