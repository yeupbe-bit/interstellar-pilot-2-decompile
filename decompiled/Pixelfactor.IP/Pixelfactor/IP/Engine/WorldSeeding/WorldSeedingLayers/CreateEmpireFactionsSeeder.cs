// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1457
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateEmpireFactionsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public CreateEmpireFactionsSeederSettings CreateEmpireFactionsSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FEDDD4 Offset: 0x1FEDDD4
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B39B) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = this;
                x20 = world;
                goto L_1FEDE68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding empire factions..." /* string literal */);
            *(0x3B0B39B) = 1;
            L_1FEDE68:
            if (world == 0) goto L_1FEE284;
            if (MEM64(world + 0x70) == 0) goto L_1FEE284;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FEE284;
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) == 0) goto L_1FEE284;
            if (MEM8(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) + 0x18) == 0) goto L_1FEE1BC;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FEDEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FEDEA4:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FEDEDC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding empire factions..." /* string literal */);
                goto L_1FEDEC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding empire factions..." /* string literal */);
            L_1FEDEC8:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FEDEDC:
            if (MEM64(world + 0x70) == 0) goto L_1FEE284;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FEE284;
            this.CreateEmpireFactionsSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xD8);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xD8));
            if (MEM64((this + 0x18)) == 0) goto L_1FEE284;
            t2 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (MEM64((this + 0x18)) == 0) goto L_1FEE284;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = t2;
                x21 = (this + 0x18);
                x22 = MEM32(MEM64((this + 0x18)) + 0x44);
                x23 = MEM32(MEM64((this + 0x18)) + 0x48);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FEDF40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = t2;
            x21 = (this + 0x18);
            x22 = MEM32(MEM64((this + 0x18)) + 0x44);
            x23 = MEM32(MEM64((this + 0x18)) + 0x48);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FEDF40:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_1FEDF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_1FEDF60:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FEDF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FEDF74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEE284;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_1FEE284;
            if (*(0x3B06C10) != 0) {
                f9 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18));
                x27 = 0x3b06000;
                goto L_1FEDFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f9 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18));
            x27 = 0x3b06000;
            L_1FEDFB0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                x28 = &slot(typeof(System.Math));
                goto L_1FEDFCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            x28 = &slot(typeof(System.Math));
            L_1FEDFCC:
            t3 = modf((sp + 0x38));
            if (f9 >= 0) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f8 = ((int)(f9));
                f9 = ?;
                x0 = t3;
                goto L_1FEE00C;
            }
            if (f0 != ?) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f8 = ((int)(f9));
                f9 = ?;
                x0 = t3;
                goto L_1FEE02C;
            }
            f0 = local_38;
            f1 = (local_38 + ?);
            f10 = ?;
            f11 = ?;
            f12 = ?;
            f9 = ?;
            x0 = t3;
            x8 = ((int)(local_38));
            goto L_1FEE020;
            L_1FEE00C:
            if (f0 != f10) goto L_1FEE038;
            f0 = local_38;
            f1 = (local_38 + f9);
            x8 = ((int)(local_38));
            L_1FEE020:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1FEE040;
            L_1FEE02C:
            f0 = ((int)((f8 + f12)));
            goto L_1FEE040;
            L_1FEE038:
            f0 = ((int)((f8 + f10)));
            L_1FEE040:
            if ((x23 < (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) ? x23 : (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)))) < 1) goto L_1FEE1BC;
            if (MEM64(x21) == 0) goto L_1FEE284;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Faction>));
            if (x0 == 0) goto L_1FEE284;
            System.Collections.Generic.List<object>.ctor(x0, MEM64(MEM64(x21) + 0x60));
            t4 = UnityEngine.Random.Range(x22, ((x23 < (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) ? x23 : (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)))) & ~ (x23 < (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) ? x23 : (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))))));
            if (MEM64(world + 0x70) == 0) {
                x0 = t4;
                goto L_1FEE284;
            }
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) {
                x0 = t4;
                goto L_1FEE284;
            }
            t5 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.CreateEmpireFactions(this, t4, x0, MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA0));
            if (this.CreateEmpireFactionsSeederSettings == 0) {
                x0 = t5;
                goto L_1FEE284;
            }
            t6 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = t6;
                x20 = t5;
                goto L_1FEE108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = t6;
            x20 = t5;
            L_1FEE108:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1FEE124;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_1FEE124:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FEE138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FEE138:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEE284;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_1FEE284;
            if (MEM8(x27 + 0xC10) != 0) {
                f13 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18));
                goto L_1FEE170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x27 + 0xC10) = 1;
            f13 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18));
            L_1FEE170:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                f13 = (f8 * f13);
                x0 = MEM64(x28);
                goto L_1FEE184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            f13 = (f8 * f13);
            L_1FEE184:
            modf((sp + 0x38));
            if (f13 >= 0) {
                f8 = ((int)(f13));
                x21 = &slot(methodof(System.Linq.Enumerable.ToList<Faction>()));
                goto L_1FEE1E4;
            }
            if (f0 != f12) {
                f8 = ((int)(f13));
                x21 = &slot(methodof(System.Linq.Enumerable.ToList<Faction>()));
                goto L_1FEE204;
            }
            f0 = local_38;
            f1 = (local_38 + f11);
            x21 = &slot(methodof(System.Linq.Enumerable.ToList<Faction>()));
            x8 = ((int)(local_38));
            goto L_1FEE1F8;
            L_1FEE1BC:
            return;
            L_1FEE1E4:
            if (f0 != f10) goto L_1FEE210;
            f0 = local_38;
            f1 = (local_38 + f9);
            x8 = ((int)(local_38));
            L_1FEE1F8:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1FEE218;
            L_1FEE204:
            f0 = ((int)((f8 + f12)));
            goto L_1FEE218;
            L_1FEE210:
            f0 = ((int)((f8 + f10)));
            L_1FEE218:
            t7 = System.Linq.Enumerable.ToList<object>(x20);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.ExpandEmpireFactions(this, t7, ((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) > 1 ? (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) : (0 + 1)));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.BuildStationsInControlledSectors(this, x20); // tail call
            return;
            L_1FEE284:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEECE4 Offset: 0x1FEECE4
        private void BuildStationsInControlledSectors(IEnumerable<Faction> empireFactions)
        {
            if ((*(0x3B0B39C) & 1) != 0) {
                x0 = this;
                x1 = empireFactions;
                x19 = empireFactions;
                x20 = 0x3b0b000;
                goto L_1FEED38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B39C) = 1;
            x20 = 0x3b0b000;
            L_1FEED38:
            if (empireFactions == 0) goto L_1FEEEF0;
            if (MEM16(MEM64(empireFactions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                goto L_1FEED74;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(empireFactions) + 0xB0) + 8);
            x8 = MEM64(empireFactions);
            x9 = MEM16(MEM64(empireFactions) + 0x12A);
            L_1FEED5C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEED84;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEED5C;
            }
            L_1FEED74:
            il2cpp_helper_0xB00148(empireFactions);
            goto L_1FEED90;
            L_1FEED84:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEED90:
            t1 = INDIRECT_CALL(MEM64(x0))(empireFactions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1FEEEF4;
            }
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(System.Collections.IEnumerator));
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            L_1FEEDBC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_1FEEDEC;
            }
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FEEDD4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEEDFC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEEDD4;
            }
            L_1FEEDEC:
            il2cpp_helper_0xB00148(x19);
            goto L_1FEEE08;
            L_1FEEDFC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEEE08:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FEEE7C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FEEE48;
            }
            x0 = t2;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FEEE30:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEEE58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEEE30;
            }
            L_1FEEE48:
            il2cpp_helper_0xB00148(x19);
            goto L_1FEEE64;
            L_1FEEE58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEEE64:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.BuildStationsInControlledSectors(t3, t3);
            goto L_1FEEDBC;
            L_1FEEE7C:
            x20 = 0;
            L_1FEEE80:
            if (x19 == 0) goto L_1FEEEDC;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FEEEB4;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FEEE9C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEEEC4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEEE9C;
            }
            L_1FEEEB4:
            il2cpp_helper_0xB00148(x19);
            goto L_1FEEED0;
            L_1FEEEC4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEEED0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FEEEDC:
            if (x20 != 0) goto L_1FEEEF8;
            return;
            L_1FEEEF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEEF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEEF8:
            il2cpp_helper_0xAF5570(x20);
            goto L_1FEEF0C;
            L_1FEEF0C:
            if (x1 != 1) goto L_1FEEF24;
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            x0 = t6;
            x20 = MEM64(t5);
            goto L_1FEEE80;
            L_1FEEF24:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1FEEF88;
            }
            x20 = 0;
            L_1FEEF30:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FEEF60;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FEEF48:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEEF70;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEEF48;
            }
            L_1FEEF60:
            il2cpp_helper_0xB00148(x19);
            goto L_1FEEF7C;
            L_1FEEF70:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEEF7C:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FEEF88:
            if (x20 != 0) goto L_1FEEF94;
            _Unwind_Resume(x0);
            L_1FEEF94:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1FEEF30;
            goto L_1FEEF88;
        }

        // RVA: 0x1FEEFAC Offset: 0x1FEEFAC
        private void BuildStationsInControlledSectors(Faction faction)
        {
            if ((*(0x3B0B39D) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                goto L_1FEF020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Sector>.GetEnumerator()));
            *(0x3B0B39D) = 1;
            L_1FEF020:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1FEF1F0;
            if (MEM64(faction + 0xC0) == 0) {
                x0 = MEM64(faction + 0xC0);
                goto L_1FEF1F0;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(faction + 0xC0));
            local_20 = local_8;
            local_30 = local_18;
            f12 = ?;
            f8 = *(0x2B421D8);
            x0 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.MoveNext()));
            x24 = 0x3b07000;
            x25 = 1;
            L_1FEF084:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FEF1AC;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FEF0A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FEF0A8:
            if (MEM8(x24 + 0xB16) != 0) goto L_1FEF0BC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = x25;
            L_1FEF0BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FEF0D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FEF0D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FEF1E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FEF1EC;
            if (MEM8(x24 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F0);
                goto L_1FEF100;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = x25;
            f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F0);
            x0 = MEM64(x20);
            L_1FEF100:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FEF110;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1FEF110:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FEF1DC;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(x21, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4), 0, x3, x4);
            if (MEM8(x24 + 0xB16) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                goto L_1FEF158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = x25;
            f10 = f1;
            f11 = f2;
            f9 = f0;
            L_1FEF158:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FEF16C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FEF16C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FEF1E0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_1FEF1E4;
            t3 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.BuildStation(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x178), x21, faction, 1, 0, 0);
            x0 = t3;
            goto L_1FEF084;
            L_1FEF1AC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1FEF1B8:
            return;
            L_1FEF1DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEF1E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEF1E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEF1E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEF1EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEF1F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEF220;
            L_1FEF220:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FEF254;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1FEF1B8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FEF254:
            x20 = 0;
            goto L_1FEF260;
            L_1FEF260:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FEF278;
            _Unwind_Resume(x19);
            L_1FEF278:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEE3F8 Offset: 0x1FEE3F8
        private void ExpandEmpireFactions(IList<Faction> factions, int maxControlledSectors)
        {
            local_14 = maxControlledSectors;
            if ((*(0x3B0B39E) & 1) != 0) {
                x1 = factions;
                x19 = this;
                x2 = maxControlledSectors;
                x21 = &slot(typeof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>));
                x22 = factions;
                goto L_1FEE518;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.ExpansionOperation));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIEmpire));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Max empire expansion iterations reached" /* string literal */);
            *(0x3B0B39E) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>));
            L_1FEE518:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FEEBB8;
            System.Collections.Generic.List<object>.ctor(x0);
            if (factions == 0) {
                x21 = x0;
                goto L_1FEEBB8;
            }
            if (MEM16(MEM64(factions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                x21 = x0;
                goto L_1FEE574;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(factions) + 0xB0) + 8);
            x21 = x0;
            x8 = MEM64(factions);
            x9 = MEM16(MEM64(factions) + 0x12A);
            L_1FEE55C:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEE584;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEE55C;
            }
            L_1FEE574:
            il2cpp_helper_0xB00148(factions);
            goto L_1FEE590;
            L_1FEE584:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEE590:
            t1 = INDIRECT_CALL(MEM64(x0))(factions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_8 = this;
            if (t1 == 0) {
                x0 = t1;
                x22 = t1;
                goto L_1FEEBE4;
            }
            f10 = 0;
            f11 = ?;
            f13 = ?;
            f14 = ?;
            f9 = ?;
            x0 = t1;
            x20 = &slot(typeof(System.Collections.Generic.IEnumerator<Faction>));
            x22 = t1;
            x23 = &slot(typeof(System.Math));
            x25 = 0x7ff0000000000000;
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = 0x3b06000;
            L_1FEE5DC:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1FEE60C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1FEE5F4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEE61C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEE5F4;
            }
            L_1FEE60C:
            il2cpp_helper_0xB00148(x22);
            goto L_1FEE628;
            L_1FEE61C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEE628:
            t2 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FEE8CC;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x20);
                goto L_1FEE668;
            }
            x0 = t2;
            x1 = MEM64(x20);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1FEE650:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEE678;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEE650;
            }
            L_1FEE668:
            il2cpp_helper_0xB00148(x22);
            goto L_1FEE684;
            L_1FEE678:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEE684:
            t3 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (this.CreateEmpireFactionsSeederSettings == 0) {
                x0 = t3;
                goto L_1FEEBBC;
            }
            UnityEngine.Random.get_value();
            if (this.CreateEmpireFactionsSeederSettings == 0) {
                x24 = t3;
                goto L_1FEEBC0;
            }
            t4 = powf(f0, MEM32(this.CreateEmpireFactionsSeederSettings + 0x24));
            if (MEM8(x27 + 0xC10) != 0) {
                f12 = (t4 >= 0 ? min(t4, f9) : f10);
                f15 = MEM32(this.CreateEmpireFactionsSeederSettings + 0x20);
                f8 = MEM32(this.CreateEmpireFactionsSeederSettings + 0x1C);
                x24 = t3;
                goto L_1FEE6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0xC10) = 1;
            f12 = (t4 >= 0 ? min(t4, f9) : f10);
            f15 = MEM32(this.CreateEmpireFactionsSeederSettings + 0x20);
            f8 = MEM32(this.CreateEmpireFactionsSeederSettings + 0x1C);
            x24 = t3;
            L_1FEE6DC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FEE6EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FEE6EC:
            t5 = modf((sp + 0x18));
            if ((f8 + ((f15 - f8) * f12)) >= 0) {
                f8 = ((int)((f8 + ((f15 - f8) * f12))));
                x0 = t5;
                goto L_1FEE72C;
            }
            if (f0 != f11) {
                f8 = ((int)((f8 + ((f15 - f8) * f12))));
                x0 = t5;
                goto L_1FEE74C;
            }
            f0 = local_18;
            f1 = (local_18 + ?);
            x0 = t5;
            x8 = ((int)(local_18));
            goto L_1FEE740;
            L_1FEE72C:
            if (f0 != f13) goto L_1FEE758;
            f0 = local_18;
            f1 = (local_18 + f14);
            x8 = ((int)(local_18));
            L_1FEE740:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1FEE760;
            L_1FEE74C:
            f0 = ((int)((f8 + f11)));
            goto L_1FEE760;
            L_1FEE758:
            f0 = ((int)((f8 + f13)));
            L_1FEE760:
            if (x29 < 1) goto L_1FEE5DC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.ExpansionOperation));
            if (x0 == 0) goto L_1FEEBD0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x24;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x24);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch));
            if (x0 == 0) goto L_1FEEBD4;
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.ctor(x0);
            MEM8(x0 + 0x30) = 0;
            MEM64(x0 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x0);
            MEM32(x0 + 0x18) = x29;
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) goto L_1FEEBD8;
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x25 = x0;
                x26 = (x0 + 0x20);
                x28 = x26;
                x9 = methodof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>.Add());
                goto L_1FEE854;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), x0);
            x19 = x23;
            x26 = (x0 + 0x20);
            x28 = x26;
            goto L_1FEE870;
            L_1FEE854:
            System.Collections.Generic.List<object>.AddWithResize(x21, x25);
            x19 = x23;
            L_1FEE870:
            if (x24 == 0) goto L_1FEEBDC;
            if (MEM64(x26) == 0) {
                x0 = MEM64(x26);
                goto L_1FEEBE0;
            }
            if (MEM64(x24 + 0x1A0) == 0) {
                x0 = MEM64(x26);
                x1 = MEM64(x24 + 0x1A0);
                x25 = 0x7ff0000000000000;
                x26 = x28;
                goto L_1FEE8C0;
            }
            if (MEM8(MEM64(MEM64(x24 + 0x1A0)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Factions.FactionAIEmpire) + 0x12C)) {
                x1 = MEM64(x24 + 0x1A0);
                x8 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIEmpire);
                goto L_1FEEBC4;
            }
            if (MEM64((MEM64(MEM64(MEM64(x24 + 0x1A0)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Factions.FactionAIEmpire) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Factions.FactionAIEmpire)) {
                x1 = MEM64(x24 + 0x1A0);
                x8 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIEmpire);
                goto L_1FEEBC4;
            }
            x0 = MEM64(x26);
            x1 = MEM64(x24 + 0x1A0);
            x25 = 0x7ff0000000000000;
            x26 = x28;
            L_1FEE8C0:
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.Initialise(x0, x1);
            goto L_1FEE5DC;
            L_1FEE8CC:
            x24 = 0;
            L_1FEE8D0:
            if (x22 == 0) goto L_1FEE934;
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1FEE90C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1FEE8F4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEE91C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEE8F4;
            }
            L_1FEE90C:
            il2cpp_helper_0xB00148(x22);
            goto L_1FEE928;
            L_1FEE91C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEE928:
            t6 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FEE934:
            if (x24 != 0) goto L_1FEEBE8;
            if (MEM32(x21 + 0x18) < 1) goto L_1FEEB2C;
            x20 = 0x3b06000;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x27 = 0;
            x28 = &slot(methodof(System.Collections.Generic.List<CreateEmpireFactionsSeeder.ExpansionOperation>.get_Item()));
            L_1FEE964:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FEE974;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FEE974:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1FEE98C;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x20 + 0x7FB) = 1;
            L_1FEE98C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FEE9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FEE9A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEEBB8;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x178) >= maxControlledSectors) goto L_1FEEB2C;
            if (x27 == 0x1) goto L_1FEEB5C;
            if (MEM32(x21 + 0x18) < 1) goto L_1FEEB2C;
            x23 = 0;
            x27 = (x27 + 1);
            L_1FEE9E0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FEE9EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FEE9EC:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1FEEA04;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x20 + 0x7FB) = 1;
            L_1FEEA04:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FEEA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FEEA18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEEBB8;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x178) >= maxControlledSectors) goto L_1FEEB2C;
            t7 = System.Collections.Generic.List<object>.get_Item(x21, x23);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FEEBB8;
            }
            if (MEM64(t7 + 0x20) == 0) {
                x0 = t7;
                x24 = MEM64(t7 + 0x20);
                goto L_1FEEBB8;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.get_HasFinished(MEM64(t7 + 0x20));
            if ((t8 & 1) != 0) {
                x24 = MEM64(t7 + 0x20);
                x25 = t7;
                goto L_1FEEA70;
            }
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.ProcessUntilCompletion(MEM64(t7 + 0x20));
            x24 = MEM64(t7 + 0x20);
            x25 = t7;
            L_1FEEA70:
            t9 = Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.get_HasFinished(x24);
            if ((t9 & 1) == 0) goto L_1FEEB0C;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x26 = MEM64(x24 + 0x28);
                goto L_1FEEA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x26 = MEM64(x24 + 0x28);
            L_1FEEA94:
            t10 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t10 & 1) == 0) goto L_1FEEAF0;
            if (MEM64(x24 + 0x10) == 0) {
                x0 = t10;
                goto L_1FEEBB8;
            }
            if (MEM64(x24 + 0x28) == 0) {
                x0 = MEM64(x24 + 0x28);
                goto L_1FEEBB8;
            }
            Pixelfactor.IP.Engine.Sector.ChangeControllingFaction(MEM64(x24 + 0x28), MEM64(MEM64(x24 + 0x10) + 0xA8), 0);
            MEM32(x25 + 0x18) = (MEM32(x25 + 0x18) - 1);
            if ((MEM32(x25 + 0x18) - 1) < 1) goto L_1FEEAF0;
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.Initialise(x24, MEM64(x24 + 0x10));
            goto L_1FEEB0C;
            L_1FEEAF0:
            System.Collections.Generic.List<object>.RemoveAt(x21, x23);
            x23 = (x23 - 1);
            L_1FEEB0C:
            if ((x23 + 1) >= MEM32(x21 + 0x18)) {
                x8 = MEM32(x21 + 0x18);
                goto L_1FEEB24;
            }
            x0 = MEM64(x22);
            x23 = (x23 + 1);
            goto L_1FEE9E0;
            L_1FEEB24:
            if (x8 >= 1) goto L_1FEE964;
            L_1FEEB2C:
            return;
            L_1FEEB5C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) goto L_1FEEB74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            L_1FEEB74:
            UnityEngine.Debug.LogError("Max empire expansion iterations reached" /* string literal */, x19); // tail call
            return;
            L_1FEEBB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEBBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEBC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEBC4:
            il2cpp_helper_0xB0EE7C(x1);
            L_1FEEBD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEBD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEBD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEBDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEBE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEBE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEEBE8:
            il2cpp_helper_0xAF5570(x24);
            goto L_1FEEC24;
            L_1FEEC24:
            goto L_1FEEC38;
            L_1FEEC38:
            if (x1 != 1) {
                x23 = x0;
                goto L_1FEEC58;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x24 = MEM64(t11);
            goto L_1FEE8D0;
            L_1FEEC58:
            if (x22 == 0) {
                x24 = 0;
                goto L_1FEECC0;
            }
            x24 = 0;
            L_1FEEC60:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1FEEC98;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1FEEC80:
            if (MEM64(x10 - 0x8) == x1) goto L_1FEECA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FEEC80;
            }
            L_1FEEC98:
            il2cpp_helper_0xB00148(x22);
            goto L_1FEECB4;
            L_1FEECA8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FEECB4:
            t13 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FEECC0:
            if (x24 != 0) goto L_1FEECCC;
            _Unwind_Resume(x23);
            L_1FEECCC:
            il2cpp_helper_0xAF5570(x24);
            if (x22 != 0) {
                x23 = x0;
                goto L_1FEEC60;
            }
            x23 = x0;
            goto L_1FEECC0;
        }

        // RVA: 0x1FEE288 Offset: 0x1FEE288
        private IEnumerable<Faction> CreateEmpireFactions(int numEmpireFactionsToSpawn, List<Faction> specialEmpireFactions, FactionIntelSeederSettings factionIntelSeederSettings)
        {
            if ((*(0x3B0B39F) & 1) != 0) {
                x1 = numEmpireFactionsToSpawn;
                x19 = factionIntelSeederSettings;
                x2 = specialEmpireFactions;
                x20 = specialEmpireFactions;
                x21 = numEmpireFactionsToSpawn;
                x22 = this;
                x24 = &slot(typeof(System.Collections.Generic.List<Faction>));
                x3 = factionIntelSeederSettings;
                goto L_1FEE2F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B39F) = 1;
            x24 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_1FEE2F8:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1FEE3F4;
            System.Collections.Generic.List<object>.ctor(x0);
            if (numEmpireFactionsToSpawn < 1) {
                x23 = x0;
                goto L_1FEE3D8;
            }
            x23 = x0;
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.List<Faction>.Add()));
            x27 = 1;
            L_1FEE334:
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.CreateEmpireFactionAndSetup(this, specialEmpireFactions, factionIntelSeederSettings);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FEE3F4;
            }
            MEM8(t1 + 0x40) = x27;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t1;
                goto L_1FEE360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t1;
            L_1FEE360:
            t2 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t2 & 1) == 0) goto L_1FEE3D0;
            MEM32(x23 + 0x1C) = (MEM32(x23 + 0x1C) + 1);
            if (MEM64(x23 + 0x10) == 0) {
                x0 = t2;
                goto L_1FEE3F4;
            }
            if (MEM64(x23 + 0x18) >= MEM32(MEM64(x23 + 0x10) + 0x18)) {
                x9 = MEM64(x26);
                goto L_1FEE3B8;
            }
            MEM32(x23 + 0x18) = (MEM64(x23 + 0x18) + 1);
            MEM64((MEM64(x23 + 0x10) + MEM64(x23 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x23 + 0x10) + MEM64(x23 + 0x18)) + 0x20), x24);
            goto L_1FEE3D0;
            L_1FEE3B8:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_1FEE3D0:
            if (MEM64(x23 + 0x18) != MEM32(MEM64(x23 + 0x10) + 0x18)) {
                x21 = (numEmpireFactionsToSpawn - 1);
                goto L_1FEE334;
            }
            L_1FEE3D8:
            return x23;
            L_1FEE3F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEF28C Offset: 0x1FEF28C
        private Faction CreateEmpireFactionAndSetup(List<Faction> specialEmpireFactions, FactionIntelSeederSettings factionIntelSeederSettings)
        {
            if ((*(0x3B0B3A0) & 1) != 0) {
                x1 = specialEmpireFactions;
                x19 = factionIntelSeederSettings;
                x2 = factionIntelSeederSettings;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = specialEmpireFactions;
                x23 = this;
                goto L_1FEF328;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Could not find a home planet for seed empire faction" /* string literal */);
            *(0x3B0B3A0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FEF328:
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.FindHomeSectorForEmpireFaction(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FEF348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1FEF348:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FEF4F8;
            if (this.CreateEmpireFactionsSeederSettings == 0) {
                x0 = t2;
                goto L_1FEF5A8;
            }
            t3 = Pixelfactor.IP.Scenarios.FactionSpawner.CreateFactionAndAI(MEM64(this.CreateEmpireFactionsSeederSettings + 0x38));
            if (this.CreateEmpireFactionsSeederSettings == 0) {
                x0 = t3;
                goto L_1FEF5A8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = t3;
                x24 = MEM64(this.CreateEmpireFactionsSeederSettings + 0x38);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FEF398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = t3;
            x24 = MEM64(this.CreateEmpireFactionsSeederSettings + 0x38);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FEF398:
            if (*(0x3B067FB) != 0) goto L_1FEF3B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FEF3B8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FEF3CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FEF3CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEF5A8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1FEF5A8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) == 0) goto L_1FEF5A8;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) == 0) goto L_1FEF5A8;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionSeeder.SetSeededFactionCredits(x24, x21, MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0xA8));
            if (this.CreateEmpireFactionsSeederSettings == 0) goto L_1FEF5A8;
            if (x21 == 0) goto L_1FEF5A8;
            MEM64(x21 + 0x210) = MEM64(this.CreateEmpireFactionsSeederSettings + 0x38);
            IL2CPP_WRITE_BARRIER((x21 + 0x210), MEM64(this.CreateEmpireFactionsSeederSettings + 0x38));
            if (specialEmpireFactions == 0) goto L_1FEF5A8;
            if (MEM32(specialEmpireFactions + 0x18) < 1) {
                x1 = MEM32(specialEmpireFactions + 0x18);
                goto L_1FEF530;
            }
            if (this.CreateEmpireFactionsSeederSettings == 0) {
                x1 = MEM32(specialEmpireFactions + 0x18);
                goto L_1FEF5A8;
            }
            if (MEM8(this.CreateEmpireFactionsSeederSettings + 0x58) != 0) {
                x1 = MEM32(specialEmpireFactions + 0x18);
                goto L_1FEF454;
            }
            t4 = UnityEngine.Random.get_value();
            if (t4 >= 0) goto L_1FEF530;
            x1 = MEM32(specialEmpireFactions + 0x18);
            L_1FEF454:
            t5 = UnityEngine.Random.Range(0, x1);
            t6 = System.Collections.Generic.List<object>.get_Item(specialEmpireFactions, t5);
            System.Collections.Generic.List<object>.RemoveAt(specialEmpireFactions, t5);
            if (t6 == 0) goto L_1FEF5A8;
            MEM64(x21 + 0x1E8) = MEM64(t6 + 0x1E8);
            IL2CPP_WRITE_BARRIER((x21 + 0x1e8), MEM64(t6 + 0x1E8));
            MEM64(x21 + 0x1C0) = MEM64(t6 + 0x1C0);
            IL2CPP_WRITE_BARRIER((x21 + 0x1c0), MEM64(t6 + 0x1C0));
            MEM64(x21 + 0x188) = MEM64(t6 + 0x188);
            IL2CPP_WRITE_BARRIER((x21 + 0x188), MEM64(t6 + 0x188));
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x23 = t6;
                goto L_1FEF4E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x23 = t6;
            L_1FEF4E4:
            Pixelfactor.IP.Engine.FactionExtensions.CopyPersonalityTo(x23, x21);
            goto L_1FEF548;
            L_1FEF4F8:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Could not find a home planet for seed empire faction" /* string literal */);
                goto L_1FEF518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Could not find a home planet for seed empire faction" /* string literal */);
            L_1FEF518:
            UnityEngine.Debug.LogWarning(MEM64(x19), x23);
            x21 = 0;
            goto L_1FEF58C;
            L_1FEF530:
            if (MEM64(x23 + 0x18) == 0) goto L_1FEF5A8;
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignNewFactionName(MEM64(MEM64(x23 + 0x18) + 0x38), x21);
            L_1FEF548:
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(x21, x20);
            if (MEM64(x21 + 0x70) == 0) {
                x0 = MEM64(x21 + 0x70);
                goto L_1FEF5A8;
            }
            Pixelfactor.IP.Engine.Sector.ChangeControllingFaction(MEM64(x21 + 0x70), x21, 0);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.SeedFactionStaticIntel(x21, MEM64(x21 + 0x70), x19, 0, 0);
            L_1FEF58C:
            return x21;
            L_1FEF5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEF5AC Offset: 0x1FEF5AC
        private Sector FindHomeSectorForEmpireFaction()
        {
            if ((*(0x3B0B3A1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FEF638;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.<FindHomeSectorForEmpireFaction>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.<FindHomeSectorForEmpireFaction>b__8_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.LastOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Sector, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            *(0x3B0B3A1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FEF638:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FEF648;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FEF648:
            if (*(0x3B067FB) != 0) goto L_1FEF668;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FEF668:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FEF67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FEF67C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEF740;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, bool>));
            if (x0 == 0) goto L_1FEF740;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.<FindHomeSectorForEmpireFaction>b__8_0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, float>));
            if (x0 == 0) goto L_1FEF740;
            System.Func<object, float>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.<FindHomeSectorForEmpireFaction>b__8_1()));
            System.Linq.Enumerable.OrderBy<object, float>(t1, x0);
            return System.Linq.Enumerable.LastOrDefault<object>(x0); // tail call
            L_1FEF740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEF7B8 Offset: 0x1FEF7B8
        private float GetSectorScoreAsHomeSectorForEmpire(Sector sector)
        {
            if (sector == 0) {
                x0 = this;
                x1 = sector;
                goto L_1FEF85C;
            }
            if (this.CreateEmpireFactionsSeederSettings == 0) goto L_1FEF85C;
            if (MEM8(this.CreateEmpireFactionsSeederSettings + 0x18) == 0) {
                f8 = (MEM8(sector + 0x118) == 0 ? 0 : ?);
                goto L_1FEF83C;
            }
            t1 = Pixelfactor.IP.Engine.Sector.get_FringeSectorRating(sector);
            t2 = Pixelfactor.IP.Engine.Sector.CalculateJumpDistanceToNearestControlledSector(sector);
            if (t2 < 4) {
                f8 = ((MEM8(sector + 0x118) == 0 ? 0 : ?) + (t1 * ?));
                f9 = ?;
                x19 = sector;
                goto L_1FEF828;
            }
            f8 = (((MEM8(sector + 0x118) == 0 ? 0 : ?) + (t1 * ?)) + ((float)((t2 - 3)) * ?));
            f9 = ?;
            L_1FEF828:
            t3 = Pixelfactor.IP.Engine.Sector.get_FringeSectorRating(sector);
            f8 = (f8 + (t3 * f9));
            L_1FEF83C:
            t4 = UnityEngine.Random.get_value();
            return x0;
            L_1FEF85C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEF860 Offset: 0x1FEF860
        private bool CanBeHomeSectorForEmpire(Sector sector)
        {
            if ((*(0x3B0B3A2) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_1FEF890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3A2) = 1;
            L_1FEF890:
            if (sector == 0) goto L_1FEF8F4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(sector + 0x110);
                goto L_1FEF8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(sector + 0x110);
            L_1FEF8B0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FEF8CC;
            }
            x0 = 0;
            goto L_1FEF8E8;
            L_1FEF8CC:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.MinDistanceFromSectorToControlledSector(x0, sector);
            if (this.CreateEmpireFactionsSeederSettings == 0) {
                x0 = t2;
                goto L_1FEF8F4;
            }
            x0 = (t2 >= MEM32(this.CreateEmpireFactionsSeederSettings + 0x40) ? 1 : 0);
            L_1FEF8E8:
            return x0;
            L_1FEF8F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEF8F8 Offset: 0x1FEF8F8
        private int MinDistanceFromSectorToControlledSector(Sector sector)
        {
            if ((*(0x3B0B3A3) & 1) != 0) {
                x1 = sector;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = sector;
                goto L_1FEF978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3A3) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FEF978:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FEF990;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FEF990:
            if (*(0x3B067FB) != 0) goto L_1FEF9B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FEF9B0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FEF9C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FEF9C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEFAD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FEFAD0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0x7fffffff;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = -1;
            L_1FEFA1C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FEFAA0;
            }
            if (0x3b06000 == 0) {
                x0 = t2;
                goto L_1FEFACC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b06000;
                x22 = ptr_AA4038;
                goto L_1FEFA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b06000;
            x22 = ptr_AA4038;
            L_1FEFA48:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FEFA1C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FEFA6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FEFA6C:
            t4 = UnityEngine.Object.op_Inequality(x21, sector);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FEFA1C;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(x21, sector);
            x0 = t5;
            x19 = (t5 > x19 ? t5 : x19);
            goto L_1FEFA1C;
            L_1FEFAA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FEFAAC:
            return x19;
            L_1FEFACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEFAD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEFAEC;
            L_1FEFAEC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FEFB20;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1FEFAAC;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1FEFB20:
            x21 = 0;
            goto L_1FEFB2C;
            L_1FEFB2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FEFB44;
            _Unwind_Resume(x20);
            L_1FEFB44:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEFB50 Offset: 0x1FEFB50
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1FEFB58 Offset: 0x1FEFB58
        private bool <FindHomeSectorForEmpireFaction>b__8_0(Sector sector)
        {
            return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.CanBeHomeSectorForEmpire(this, sector); // tail call
        }

        // RVA: 0x1FEFB5C Offset: 0x1FEFB5C
        private float <FindHomeSectorForEmpireFaction>b__8_1(Sector sector)
        {
            return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateEmpireFactionsSeeder.GetSectorScoreAsHomeSectorForEmpire(this, sector); // tail call
        }
    }
}
