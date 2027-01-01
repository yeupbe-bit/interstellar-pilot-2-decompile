// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes
// TypeDefIndex: 1514
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes
{
    public class UnstableWormholeSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public UnstableWormholeSeederSettings Settings; // 0x18
        private List<UnstableWormholeSeeder.SectorScore> scores; // 0x20

        // ---- Methods ----

        // RVA: 0x2005410 Offset: 0x2005410
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B422) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x22 = 0x3b0b000;
                goto L_20054E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Create spawn points..." /* string literal */);
            *(0x3B0B422) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x22 = 0x3b0b000;
            L_20054E0:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2005500;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2005500:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2005538;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Create spawn points..." /* string literal */);
                goto L_2005524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Create spawn points..." /* string literal */);
            L_2005524:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_2005538:
            if (world == 0) goto L_2005870;
            if (MEM64(world + 0x70) == 0) goto L_2005870;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_2005870;
            this.Settings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xC8);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xC8));
            if (MEM64((this + 0x18)) == 0) goto L_2005870;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = MEM32(MEM64((this + 0x18)) + 0x18);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2005584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = MEM32(MEM64((this + 0x18)) + 0x18);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2005584:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20055A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20055A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20055B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20055B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2005870;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_2005870;
            if (*(0x3B06C10) != 0) {
                f9 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18));
                goto L_20055F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f9 = (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18));
            L_20055F4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_2005610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_2005610:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_2005640;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_2005668;
            }
            f0 = local_8;
            f1 = ?;
            goto L_2005654;
            L_2005640:
            if (f0 != ?) {
                f1 = ?;
                goto L_2005674;
            }
            f0 = local_8;
            f1 = ?;
            L_2005654:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_200567C;
            L_2005668:
            f0 = ((int)((f8 + f1)));
            goto L_200567C;
            L_2005674:
            f0 = ((int)((f8 + f1)));
            L_200567C:
            if ((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) < 1) {
                x1 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
                goto L_20056A8;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes.UnstableWormholeSeeder.CreateWormholes(this, (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))), world);
            L_20056A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20056B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20056B8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20056D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20056D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20056E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20056E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2005870;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2005870;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_2005748:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200581C;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_2005864;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 8);
            if (t4 == 0) {
                x0 = t4;
                goto L_2005748;
            }
            t5 = System.Collections.Generic.HashSet<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_200578C:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20057C4;
            }
            if (local_18 == 0) {
                x0 = t6;
                goto L_20057DC;
            }
            if (MEM64(local_18 + 0xB8) == 0) {
                x0 = t6;
                goto L_20057E4;
            }
            if (MEM8(MEM64(local_18 + 0xB8) + 0x30) == 0) {
                x0 = t6;
                goto L_200578C;
            }
            Pixelfactor.IP.Engine.Wormhole.RandomizeTargetAndSetNextChangeTime(MEM64(local_18 + 0xB8));
            goto L_200578C;
            L_20057C4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_2005748;
            }
            x21 = 0;
            goto L_2005868;
            L_20057DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2005864;
            L_20057E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2005864;
            L_200581C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2005828:
            return;
            L_2005864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2005868:
            il2cpp_helper_0xAF5570(x21);
            L_2005870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2005894;
            L_2005894:
            if (x1 != 1) {
                x19 = x0;
                goto L_20058CC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t7) == 0) goto L_2005828;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_20058CC:
            x20 = 0;
            goto L_20058D8;
            L_20058D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_20058F0;
            _Unwind_Resume(x19);
            L_20058F0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20058FC Offset: 0x20058FC
        private void CreateWormholes(int count, WorldBase world)
        {
            local_58 = world;
            local_4 = count;
            if ((*(0x3B0B423) & 1) != 0) {
                x1 = count;
                x19 = &slot(typeof(System.Collections.Generic.List<Unit>));
                x2 = world;
                x21 = this;
                goto L_20059F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnstableWormholeSeeder.SectorScore>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnstableWormholeSeeder.SectorScore>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B423) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_20059F4:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2005EFC;
            System.Collections.Generic.List<object>.ctor(x0);
            if (x29 < 1) goto L_2005ED0;
            f11 = *(0x2ADDBE4);
            f12 = *(0x2ADDC54);
            x19 = &slot(methodof(System.Collections.Generic.List<UnstableWormholeSeeder.SectorScore>.Add()));
            x20 = 0x3b06000;
            x22 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x25 = 0;
            x27 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            L_2005A68:
            if (this.scores == 0) goto L_2005EFC;
            MEM32(this.scores + 0x18) = 0;
            MEM32(this.scores + 0x1C) = (MEM32(this.scores + 0x1C) + 1);
            if (MEM32(this.scores + 0x18) < 1) {
                x2 = MEM32(this.scores + 0x18);
                goto L_2005A94;
            }
            System.Array.Clear(MEM64(this.scores + 0x10), 0, MEM32(this.scores + 0x18));
            L_2005A94:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2005AA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2005AA4:
            if (MEM8(x20 + 0x7FB) != 0) goto L_2005ABC;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x20 + 0x7FB) = 1;
            L_2005ABC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2005AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2005AD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2005EFC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2005EFC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_30 = local_8;
            local_40 = local_18;
            x0 = t1;
            x28 = x27;
            L_2005B0C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2005BA0;
            }
            t3 = Pixelfactor.IP.Engine.SectorExtensions.GetUnstableWormholeCount(x27);
            if (t3 >= 2) {
                x0 = t3;
                goto L_2005B0C;
            }
            t4 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes.UnstableWormholeSeeder.ScoreSector(t3, x27);
            if (this.scores == 0) {
                x0 = t4;
                x1 = t4;
                x26 = this.scores;
                goto L_2005E78;
            }
            MEM32(this.scores + 0x1C) = (MEM32(this.scores + 0x1C) + 1);
            if (MEM64(this.scores + 0x10) == 0) {
                x0 = t4;
                x1 = t4;
                x26 = this.scores;
                goto L_2005E80;
            }
            if (MEM64(this.scores + 0x18) >= MEM32(MEM64(this.scores + 0x10) + 0x18)) {
                x1 = t4;
                x26 = this.scores;
                x9 = MEM64(x19);
                goto L_2005B88;
            }
            MEM32(this.scores + 0x18) = (MEM64(this.scores + 0x18) + 1);
            MEM64((MEM64(this.scores + 0x10) + MEM64(this.scores + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(this.scores + 0x10) + MEM64(this.scores + 0x18)) + 0x20), t4);
            goto L_2005B0C;
            L_2005B88:
            System.Collections.Generic.List<object>.AddWithResize(x26, x1);
            goto L_2005B0C;
            L_2005BA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            t5 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes.UnstableWormholeSeeder.FindSectorForWormhole(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x26 = t5;
                goto L_2005BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x26 = t5;
            L_2005BDC:
            t6 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                x27 = x28;
                goto L_2005E68;
            }
            t7 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes.UnstableWormholeSeeder.GetLocalPositionForWormhole(this, x26, world);
            local_20 = t7;
            local_28 = x1;
            if ((t7 & 0xff) == 0) {
                x0 = t7;
                x27 = x28;
                goto L_2005E68;
            }
            t8 = System.Nullable<Vector3>.get_Value((sp + 0x20));
            if (this.Settings == 0) {
                x0 = t8;
                goto L_2005EFC;
            }
            t9 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes.UnstableWormholeSeeder.CreateWormhole(t8, x26, MEM64(this.Settings + 0x20), x3, x4);
            t10 = System.Nullable<Vector3>.get_Value((sp + 0x20));
            if (*(0x3B0666F) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = t10;
                x26 = t9;
                x27 = x28;
                goto L_2005C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x26 = t9;
            x27 = x28;
            L_2005C70:
            if ((((f10 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8)) * (f10 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8))) + (((f8 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8))) * (f8 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8)))) + ((f9 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4)) * (f9 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4))))) < 0) goto L_2005DF4;
            if (x26 == 0) goto L_2005EFC;
            t11 = UnityEngine.Component.get_transform(x26);
            System.Nullable<Vector3>.get_Value((sp + 0x20));
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x27 = t11;
                goto L_2005D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x27 = t11;
            L_2005D00:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_2005D18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_2005D18:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= f12) goto L_2005D54;
            f10 = ((-f10) / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f8 = ((-f8) / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f9 = ((-f9) / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            goto L_2005D90;
            L_2005D54:
            if (*(0x3B0666F) != 0) goto L_2005D78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2005D78:
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            L_2005D90:
            if (*(0x3B06671) != 0) goto L_2005DB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            L_2005DB4:
            t12 = UnityEngine.Quaternion.LookRotation(0, x1);
            if (x27 == 0) {
                x0 = t12;
                goto L_2005EFC;
            }
            UnityEngine.Transform.set_localRotation(x27, 0);
            x27 = x28;
            L_2005DF4:
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) goto L_2005EFC;
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<Unit>.Add());
                goto L_2005E40;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x26;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x26);
            goto L_2005E58;
            L_2005E40:
            System.Collections.Generic.List<object>.AddWithResize(x22, x26);
            L_2005E58:
            if (MEM32(x22 + 0x18) == count) goto L_2005ED0;
            L_2005E68:
            if ((x25 + 1) != x29) {
                x25 = (x25 + 1);
                goto L_2005A68;
            }
            goto L_2005ED0;
            L_2005E78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2005EFC;
            L_2005E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2005EFC;
            L_2005ED0:
            return;
            L_2005EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x27 = 0;
            goto L_2005F0C;
            L_2005F0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x27 != 0) goto L_2005F2C;
            _Unwind_Resume(x26);
            L_2005F2C:
            il2cpp_helper_0xAF5570(x27);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2005F38 Offset: 0x2005F38
        private bool CanGenerateUnstableWormholeInSector(Sector sectorToScore)
        {
            t1 = Pixelfactor.IP.Engine.SectorExtensions.GetUnstableWormholeCount(sectorToScore);
            return (t1 < 2 ? 1 : 0);
        }

        // RVA: 0x2005F58 Offset: 0x2005F58
        private UnstableWormholeSeeder.SectorScore ScoreSector(Sector sector)
        {
            if ((*(0x3B0B424) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                goto L_2005F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes.UnstableWormholeSeeder.SectorScore));
            *(0x3B0B424) = 1;
            L_2005F88:
            if (sector == 0) goto L_2006000;
            t1 = Pixelfactor.IP.Engine.SectorExtensions.GetUnstableWormholeCount(sector);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.UnstableWormholes.UnstableWormholeSeeder.SectorScore));
            if (x0 == 0) goto L_2006000;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), sector);
            MEM32(x0 + 0x18) = ((MEM32(sector + 0x120) * ?) - ((float)(t1) * ?));
            return x0;
            L_2006000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2006004 Offset: 0x2006004
        private Sector FindSectorForWormhole()
        {
            if ((*(0x3B0B425) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<UnstableWormholeSeeder.SectorScore>()));
                goto L_2006038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<UnstableWormholeSeeder.SectorScore>()));
            *(0x3B0B425) = 1;
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<UnstableWormholeSeeder.SectorScore>()));
            L_2006038:
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<object>(this.scores, -1);
            if (t1 == 0) {
                x0 = t1;
                goto L_200605C;
            }
            return MEM64(t1 + 0x10);
            L_200605C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200618C Offset: 0x200618C
        private Unit CreateWormhole(Sector sector, Vector3 sectorPosition, UnitClass unitClass, WorldBase world)
        {
            if ((*(0x3B0B426) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = sectorPosition;
                x20 = sectorPosition;
                x3 = unitClass;
                x4 = world;
                goto L_20061D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B426) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_20061D0:
            if (sectorPosition == 0) goto L_2006248;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = MEM64(sectorPosition + 0xC8);
                goto L_20061F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = MEM64(sectorPosition + 0xC8);
            L_20061F0:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x20, sector, 1, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_2006248;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2006248;
            }
            UnityEngine.Transform.set_localPosition(t2, 0);
            return t1;
            L_2006248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2006060 Offset: 0x2006060
        private Nullable<Vector3> GetLocalPositionForWormhole(Sector sector, WorldBase world)
        {
            if ((*(0x3B0B427) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = world;
                x20 = this;
                x21 = world;
                goto L_20060B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B427) = 1;
            L_20060B0:
            if (this.Settings == 0) goto L_2006188;
            if (sector == 0) goto L_2006188;
            t1 = UnityEngine.Random.Range(0, x1);
            if (world == 0) goto L_2006188;
            t2 = Pixelfactor.Maths.RandomXZDirection();
            if (this.Settings == 0) {
                x0 = t2;
                goto L_2006188;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = ((t1 * MEM32(world + 0xE8)) * f0);
                f11 = MEM32(this.Settings + 0x30);
                f8 = ((t1 * MEM32(world + 0xE8)) * f2);
                f9 = ((t1 * MEM32(world + 0xE8)) * f1);
                goto L_2006124;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = ((t1 * MEM32(world + 0xE8)) * f0);
            f11 = MEM32(this.Settings + 0x30);
            f8 = ((t1 * MEM32(world + 0xE8)) * f2);
            f9 = ((t1 * MEM32(world + 0xE8)) * f1);
            L_2006124:
            t3 = Pixelfactor.IP.Engine.WorldHelper.AnyOverlappingStationOrWormhole(sector, 0, x2);
            local_0 = 0;
            local_8 = 0;
            if ((t3 & 1) != 0) goto L_2006168;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            L_2006168:
            return 0;
            L_2006188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2006254 Offset: 0x2006254
        public void .ctor()
        {
            if ((*(0x3B0B428) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnstableWormholeSeeder.SectorScore>));
                goto L_2006294;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnstableWormholeSeeder.SectorScore>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnstableWormholeSeeder.SectorScore>));
            *(0x3B0B428) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnstableWormholeSeeder.SectorScore>));
            L_2006294:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20062D8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.scores = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20062D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
