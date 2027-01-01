// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1479
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionCustomIntelSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public List<Unit> Units; // 0x18
        private List<SeederFactionContextBase> seederFactionContexts; // 0x20

        // ---- Methods ----

        // RVA: 0x1FF9818 Offset: 0x1FF9818
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3C8) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF98F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction intel of other units" /* string literal */);
            *(0x3B0B3C8) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF98F0:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF9910;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF9910:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
                x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
                goto L_1FF9958;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding faction intel of other units" /* string literal */);
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
                x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
                goto L_1FF9944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding faction intel of other units" /* string literal */);
            x22 = &slot(methodof(System.Linq.Enumerable.ToList<SeederFactionContextBase>()));
            x23 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<SeederFactionContextBase>()));
            L_1FF9944:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF9958:
            t2 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            this.seederFactionContexts = t3;
            IL2CPP_WRITE_BARRIER((this + 0x20), t3);
            if (MEM64((this + 0x20) - 0x8) == 0) goto L_1FF9B18;
            if (world == 0) goto L_1FF9B60;
            if (MEM64(world + 0xE0) == 0) goto L_1FF9B60;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FF9B60;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t4;
            x21 = (this + 0x20);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_1FF99F0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FF9B0C;
            }
            t6 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionCustomIntelSeeder.IncludeFaction(this, world);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FF99F0;
            }
            if (this.Units == 0) {
                x0 = this.Units;
                goto L_1FF9B54;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(this.Units);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            L_1FF9A38:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FF9AA4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1FF9A5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1FF9A5C:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1FF9A38;
            }
            if (x21 == 0) {
                x0 = t9;
                goto L_1FF9ABC;
            }
            t10 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(x21);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FF9A38;
            }
            if (world == 0) {
                x0 = t10;
                goto L_1FF9AC4;
            }
            if (MEM64(world + 0xA0) == 0) {
                x0 = MEM64(world + 0xA0);
                goto L_1FF9ACC;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(world + 0xA0), x21, 1);
            x0 = t11;
            goto L_1FF9A38;
            L_1FF9AA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_1FF99F0;
            }
            x21 = 0;
            goto L_1FF9B58;
            L_1FF9ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF9B54;
            L_1FF9AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF9B54;
            L_1FF9ACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF9B54;
            L_1FF9B0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FF9B18:
            return;
            L_1FF9B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9B58:
            il2cpp_helper_0xAF5570(x21);
            L_1FF9B60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF9B84;
            L_1FF9B84:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF9BBC;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t12) == 0) goto L_1FF9B18;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x19 = x0;
            L_1FF9BBC:
            x20 = 0;
            goto L_1FF9BC8;
            L_1FF9BC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1FF9BE0;
            _Unwind_Resume(x19);
            L_1FF9BE0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF9BEC Offset: 0x1FF9BEC
        private bool IncludeFaction(Faction faction)
        {
            if ((*(0x3B0B3C9) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_1FF9C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SeederFactionContextBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SeederFactionContextBase>.get_Count()));
            *(0x3B0B3C9) = 1;
            L_1FF9C50:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.seederFactionContexts == 0) {
                x0 = this.seederFactionContexts;
                goto L_1FF9CF4;
            }
            if (MEM32(this.seederFactionContexts + 0x18) == 0) goto L_1FF9CC0;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.seederFactionContexts);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SeederFactionContextBase>.MoveNext()));
            L_1FF9C8C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FF9CC8;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FF9CF0;
            }
            t3 = INDIRECT_CALL(MEM64(*(0x0) + 0x178))(0, faction, MEM64(*(0x0) + 0x180), x3, x4, x5, x6, x7);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_1FF9C8C;
            }
            x0 = t3;
            x19 = 5;
            goto L_1FF9CCC;
            L_1FF9CC0:
            x0 = 1;
            goto L_1FF9CE0;
            L_1FF9CC8:
            x19 = 6;
            L_1FF9CCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FF9CD8:
            x0 = (x19 != 5 ? 1 : 0);
            L_1FF9CE0:
            return x0;
            L_1FF9CF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF9D00;
            L_1FF9D00:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF9D3C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1FF9D44;
            }
            x19 = 0;
            goto L_1FF9CD8;
            L_1FF9D3C:
            x20 = 0;
            goto L_1FF9D50;
            L_1FF9D44:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1FF9D50:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FF9D70;
            _Unwind_Resume(x19);
            L_1FF9D70:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF9D7C Offset: 0x1FF9D7C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
