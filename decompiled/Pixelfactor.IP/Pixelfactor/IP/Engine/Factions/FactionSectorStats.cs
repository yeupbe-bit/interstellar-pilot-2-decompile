// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1997
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionSectorStats
    {
        // ---- Fields ----
        private int sectorIndex; // 0x10
        private float nextUpdateTime; // 0x14

        // ---- Methods ----

        // RVA: 0x20FF190 Offset: 0x20FF190
        public void Update()
        {
            if ((*(0x3B0BC60) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FF1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            *(0x3B0BC60) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FF1E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20FF1F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20FF1F0:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20FF210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20FF210:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20FF224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20FF224:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20FF324;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_20FF324;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) == 0) goto L_20FF314;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextUpdateTime) goto L_20FF314;
            this.sectorIndex = ((this.sectorIndex + 1) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) ? 0 : (this.sectorIndex + 1));
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20FF278;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20FF278:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20FF294;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20FF294:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20FF2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20FF2A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20FF324;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_20FF324;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), this.sectorIndex);
            t3 = UnityEngine.Time.get_time();
            if (t2 == 0) goto L_20FF324;
            if ((t3 - MEM32(t2 + 0x20)) <= 0x42f00000) goto L_20FF300;
            Pixelfactor.IP.Engine.Factions.FactionSectorStats.CompileForSector(x0, t2);
            L_20FF300:
            t4 = UnityEngine.Time.get_time();
            this.nextUpdateTime = (t4 + ?);
            L_20FF314:
            return;
            L_20FF324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FF548 Offset: 0x20FF548
        public void CompileAll()
        {
            if ((*(0x3B0BC61) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FF5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            *(0x3B0BC61) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FF5AC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20FF5C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20FF5C4:
            if (*(0x3B067FB) != 0) goto L_20FF5E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20FF5E4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20FF5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20FF5F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20FF668;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_20FF668;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_20FF630:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20FF64C;
            }
            Pixelfactor.IP.Engine.Factions.FactionSectorStats.CompileForSector(t2, 0);
            goto L_20FF630;
            L_20FF64C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20FF658:
            return;
            L_20FF668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FF670:
            if (x1 != 1) {
                x20 = x0;
                goto L_20FF6AC;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_20FF658;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_20FF6AC:
            x19 = 0;
            goto L_20FF6B8;
            L_20FF6B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20FF6D8;
            _Unwind_Resume(x20);
            L_20FF6D8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20FF328 Offset: 0x20FF328
        private void CompileForSector(Sector sector)
        {
            if ((*(0x3B0BC62) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                goto L_20FF3A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC62) = 1;
            L_20FF3A8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = UnityEngine.Time.get_time();
            if (sector == 0) goto L_20FF4C8;
            MEM32(sector + 0x20) = t1;
            if (MEM64(sector + 0x18) == 0) {
                x0 = MEM64(sector + 0x18);
                goto L_20FF4C8;
            }
            System.Collections.Generic.HashSet<object>.Clear(MEM64(sector + 0x18));
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 1);
            if (t2 == 0) goto L_20FF4A4;
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Faction>.Add()));
            L_20FF430:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20FF498;
            }
            if (x25 == 0) {
                x0 = t4;
                goto L_20FF4BC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x25 + 0xA8);
                goto L_20FF45C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x25 + 0xA8);
            L_20FF45C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20FF430;
            }
            if (MEM64(x25 + 0xE0) == 0) {
                x0 = t5;
                goto L_20FF4C0;
            }
            if (MEM32(MEM64(x25 + 0xE0) + 0xA0) != 0) {
                x0 = t5;
                goto L_20FF430;
            }
            if (MEM64(sector + 0x18) == 0) {
                x0 = MEM64(sector + 0x18);
                goto L_20FF4C4;
            }
            t6 = System.Collections.Generic.HashSet<object>.Add(MEM64(sector + 0x18), MEM64(x25 + 0xA8));
            x0 = t6;
            goto L_20FF430;
            L_20FF498:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20FF4A4:
            return;
            L_20FF4BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FF4C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FF4C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FF4C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20FF4E4;
            L_20FF4E4:
            if (x1 != 1) {
                x19 = x0;
                goto L_20FF518;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20FF4A4;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_20FF518:
            x20 = 0;
            goto L_20FF524;
            L_20FF524:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20FF53C;
            _Unwind_Resume(x19);
            L_20FF53C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20FF6E4 Offset: 0x20FF6E4
        public void .ctor()
        {
            this.sectorIndex = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
