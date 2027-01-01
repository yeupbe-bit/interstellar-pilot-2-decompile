// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1497
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class RandomShipDamageSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public RandomShipDamageSeederSettings RandomShipDamageSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FF95B8 Offset: 0x1FF95B8
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3F9) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x22 = 0x3b0b000;
                goto L_1FF9644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding random ship damage..." /* string literal */);
            *(0x3B0B3F9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x22 = 0x3b0b000;
            L_1FF9644:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF965C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF965C:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF9694;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding random ship damage..." /* string literal */);
                goto L_1FF9680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding random ship damage..." /* string literal */);
            L_1FF9680:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF9694:
            if (world == 0) goto L_1FF978C;
            if (MEM64(world + 0x70) == 0) goto L_1FF978C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF978C;
            this.RandomShipDamageSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xB8);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xB8));
            if (MEM64(world + 0xE0) == 0) goto L_1FF978C;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FF978C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FF9704:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF9764;
            }
            if (world == 0) {
                x0 = t3;
                goto L_1FF9788;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(world + 0x1A0);
                goto L_1FF9730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(world + 0x1A0);
            L_1FF9730:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FF9704;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(world);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1FF9704;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomShipDamageSeeder.FactionSeedDamageToShips(this, x1, world);
            goto L_1FF9704;
            L_1FF9764:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FF9770:
            return;
            L_1FF9788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF978C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF97A4;
            L_1FF97A4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF97D8;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1FF9770;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1FF97D8:
            x20 = 0;
            goto L_1FF97E4;
            L_1FF97E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FF97FC;
            _Unwind_Resume(x19);
            L_1FF97FC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFE4D0 Offset: 0x1FFE4D0
        private void FactionSeedDamageToShips(WorldBase world, Faction faction)
        {
            if ((*(0x3B0B3FA) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = this;
                x2 = faction;
                x20 = faction;
                x21 = 0x3b0b000;
                goto L_1FFE578;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3FA) = 1;
            x21 = 0x3b0b000;
            L_1FFE578:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1FFE7C4;
            if (MEM64(faction + 0x1A8) == 0) {
                x0 = MEM64(faction + 0x1A8);
                goto L_1FFE7C4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x1A8));
            local_40 = local_8;
            local_50 = local_18;
            f8 = ?;
            f9 = 0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FFE5F0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFE758;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_1FFE7B4;
            }
            if (MEM64(local_18 + 0x120) == 0) {
                x0 = MEM64(local_18 + 0x120);
                goto L_1FFE7B8;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(local_18 + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_1FFE62C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FFE6D8;
            }
            if (x27 == 0) {
                x0 = t4;
                goto L_1FFE6F0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = MEM64(x27 + 0x18);
                goto L_1FFE658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = MEM64(x27 + 0x18);
            L_1FFE658:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FFE62C;
            }
            t6 = UnityEngine.Random.get_value();
            if (this.RandomShipDamageSeederSettings == 0) goto L_1FFE6F8;
            if (t6 > MEM32(this.RandomShipDamageSeederSettings + 0x18)) goto L_1FFE62C;
            UnityEngine.Random.get_value();
            if (this.RandomShipDamageSeederSettings == 0) goto L_1FFE700;
            t7 = powf(f0, MEM32(this.RandomShipDamageSeederSettings + 0x24));
            if (MEM64(x27 + 0x18) == 0) goto L_1FFE708;
            if (MEM64(MEM64(x27 + 0x18) + 0x90) == 0) {
                x0 = MEM64(MEM64(x27 + 0x18) + 0x90);
                goto L_1FFE710;
            }
            Pixelfactor.IP.Engine.DestructableUnit.set_NormalizedDamage(MEM64(MEM64(x27 + 0x18) + 0x90), 0);
            goto L_1FFE62C;
            L_1FFE6D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_1FFE5F0;
            }
            x20 = 0;
            goto L_1FFE7BC;
            L_1FFE6F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFE7B4;
            L_1FFE6F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFE7B4;
            L_1FFE700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFE7B4;
            L_1FFE708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFE7B4;
            L_1FFE710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFE7B4;
            L_1FFE758:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FFE764:
            return;
            L_1FFE7B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFE7B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFE7BC:
            il2cpp_helper_0xAF5570(x20);
            L_1FFE7C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFE7E8;
            L_1FFE7E8:
            if (x1 != 1) goto L_1FFE814;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_1FFE764;
            il2cpp_helper_0xAF5570(MEM64(t8));
            L_1FFE814:
            x19 = 0;
            x20 = x0;
            goto L_1FFE824;
            L_1FFE824:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FFE83C;
            _Unwind_Resume(x20);
            L_1FFE83C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFE848 Offset: 0x1FFE848
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
