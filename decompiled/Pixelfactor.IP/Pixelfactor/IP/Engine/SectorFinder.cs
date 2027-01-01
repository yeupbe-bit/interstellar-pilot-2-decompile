// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1134
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class SectorFinder
    {
        // ---- Fields ----
        public static List<SectorFinder.SectorResult> Results; // 0x0
        private static HashSet<int> visitedSectors; // 0x8
        private static List<SectorFinder.QueueItem> queue; // 0x10

        // ---- Methods ----

        // RVA: 0x1F2CABC Offset: 0x1F2CABC
        public static void FindSectorsWithinJumpDistanceOfSimple(Sector startSector, int maxJumpDist, bool includeUnstableWormholes)
        {
            if ((*(0x3B0AC20) & 1) != 0) {
                x1 = maxJumpDist;
                x19 = includeUnstableWormholes;
                x2 = includeUnstableWormholes;
                x21 = startSector;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                x25 = maxJumpDist;
                goto L_1F2CBB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            *(0x3B0AC20) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_1F2CBB4:
            local_40 = 0;
            local_48 = 0;
            local_20 = f0;
            local_28 = f0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F2CBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F2CBD4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F2D070;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                x8 = MEM64(x0 + 0xB8);
                goto L_1F2CC0C;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x8 = MEM64(MEM64(x24) + 0xB8);
            L_1F2CC0C:
            if (MEM64(x8 + 0x8) == 0) {
                x0 = MEM64(x8 + 0x8);
                goto L_1F2D070;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(x8 + 0x8));
            if (MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) == 0) goto L_1F2D070;
            MEM32(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18) = 0;
            MEM32(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18);
                goto L_1F2CC58;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x10), 0, MEM32(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18));
            L_1F2CC58:
            local_40 = startSector;
            local_48 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x40), startSector);
            local_48 = 0;
            if (MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10);
                goto L_1F2D070;
            }
            MEM32(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10);
                x2 = 0;
                goto L_1F2D070;
            }
            if (MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10);
                x2 = 0;
                x9 = methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add());
                goto L_1F2CCD8;
            }
            MEM32(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18)) + 0x20) = startSector;
            MEM64(((MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) + 0x18)) + 0x20), 0);
            if (startSector != 0) goto L_1F2CCF0;
            goto L_1F2D070;
            L_1F2CCD8:
            System.Collections.Generic.List<SectorFinder.QueueItem>.AddWithResize(x0, startSector);
            if (startSector == 0) goto L_1F2D070;
            L_1F2CCF0:
            if (MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8);
                goto L_1F2D070;
            }
            t1 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8), MEM32(startSector + 0x70));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.get_Item()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_1F2CD2C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x8 = MEM64(x24);
                goto L_1F2CD44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x8 = MEM64(x24);
            L_1F2CD44:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) == 0) goto L_1F2D070;
            if (MEM32(MEM64(MEM64(x8 + 0xB8) + 0x10) + 0x18) < 1) goto L_1F2D050;
            if (MEM32(x8 + 0xE0) != 0) {
                x9 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1F2CD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            if (MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) == 0) goto L_1F2D070;
            x9 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10);
            L_1F2CD7C:
            t2 = System.Collections.Generic.List<SectorFinder.QueueItem>.get_Item(x9, 0);
            if (MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10);
                goto L_1F2D070;
            }
            System.Collections.Generic.List<SectorFinder.QueueItem>.RemoveAt(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10), 0);
            local_0 = t2;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, t2);
            local_8 = 0;
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x21 = x1;
                goto L_1F2D070;
            }
            MEM32(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x10) == 0) {
                x1 = t2;
                x2 = 0;
                x21 = x1;
                goto L_1F2D070;
            }
            if (MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x10) + 0x18)) {
                x1 = t2;
                x2 = 0;
                x21 = x1;
                x22 = t2;
                x23 = MEM64(MEM64(MEM64(x24) + 0xB8));
                x9 = methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.Add());
                goto L_1F2CE34;
            }
            MEM32(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x18)) + 0x20) = t2;
            MEM64(((MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x18)) + 0x20), 0);
            if (((maxJumpDist >> 31) & 1) == 0) {
                x21 = x1;
                x22 = t2;
                goto L_1F2CE4C;
            }
            x21 = x1;
            x22 = t2;
            goto L_1F2CE54;
            L_1F2CE34:
            System.Collections.Generic.List<SectorFinder.SectorResult>.AddWithResize(x23, x1);
            if (((maxJumpDist >> 31) & 1) != 0) goto L_1F2CE54;
            L_1F2CE4C:
            if (x21 >= maxJumpDist) goto L_1F2CD2C;
            L_1F2CE54:
            if (x22 == 0) goto L_1F2D070;
            if (MEM64(x22 + 0xB8) == 0) {
                x0 = MEM64(x22 + 0xB8);
                goto L_1F2D070;
            }
            t3 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(x22 + 0xB8));
            local_20 = t2;
            local_28 = 0;
            x0 = t3;
            x26 = (x21 + 1);
            L_1F2CE80:
            t4 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2CFA0;
            }
            if (local_38 == 0) {
                x0 = t4;
                goto L_1F2CFB8;
            }
            if (MEM8(local_38 + 0x30) == 0) goto L_1F2CEA8;
            if ((includeUnstableWormholes & 1) == 0) {
                x0 = t4;
                goto L_1F2CE80;
            }
            L_1F2CEA8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F2CEBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F2CEBC:
            if (x21 == 0) goto L_1F2CFC0;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F2CFC8;
            }
            t5 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(x21 + 0x70));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1F2CE80;
            }
            local_40 = x21;
            local_48 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x40), x21);
            local_48 = x26;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F2CF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F2CF08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2CFD0;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2CFD8;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x9 = methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add());
                goto L_1F2CF68;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20) = x22;
            MEM64(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20) + 0x8) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20), 0);
            goto L_1F2CF80;
            L_1F2CF68:
            System.Collections.Generic.List<SectorFinder.QueueItem>.AddWithResize(x0, x22);
            L_1F2CF80:
            if (MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8);
                goto L_1F2CFE0;
            }
            t6 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8), MEM32(x21 + 0x70));
            x0 = t6;
            goto L_1F2CE80;
            L_1F2CFA0:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            goto L_1F2CD2C;
            L_1F2CFB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D070;
            L_1F2CFC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D070;
            L_1F2CFC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D070;
            L_1F2CFD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D074;
            L_1F2CFD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D074;
            L_1F2CFE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D074;
            L_1F2D050:
            return;
            L_1F2D070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2D074:
            x22 = 0;
            goto L_1F2D080;
            L_1F2D080:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1F2D0A0;
            _Unwind_Resume(x21);
            L_1F2D0A0:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F28010 Offset: 0x1F28010
        public static Sector FindNearestSectorWithinJumpDistanceOfSimple(Sector startSector, int maxJumpDist, bool includeUnstableWormholes, Func<Sector, bool> predicate, out int jumps)
        {
            if ((*(0x3B0AC21) & 1) != 0) {
                x0 = startSector;
                x1 = maxJumpDist;
                x2 = includeUnstableWormholes;
                x20 = predicate;
                x21 = includeUnstableWormholes;
                x22 = maxJumpDist;
                x23 = startSector;
                x24 = jumps;
                x3 = predicate;
                x4 = jumps;
                goto L_1F280FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            *(0x3B0AC21) = 1;
            L_1F280FC:
            local_50 = 0;
            local_58 = 0;
            local_30 = f0;
            local_38 = f0;
            if (predicate == 0) goto L_1F285B8;
            t1 = INDIRECT_CALL(MEM64(predicate + 0x18))(MEM64(predicate + 0x40), startSector, MEM64(predicate + 0x28), x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1F2812C;
            MEM32(jumps) = 0;
            goto L_1F28594;
            L_1F2812C:
            MEM32(jumps) = -1;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SectorFinder);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_1F28150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x0 = typeof(Pixelfactor.IP.Engine.SectorFinder);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_1F28150:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F285B8;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(MEM64(x0 + 0xB8) + 0x8));
            if (MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) == 0) goto L_1F285B8;
            MEM32(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18) = 0;
            MEM32(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18);
                goto L_1F281A0;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x10), 0, MEM32(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18));
            L_1F281A0:
            local_50 = startSector;
            local_58 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x50), startSector);
            local_58 = 0;
            if (MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10);
                goto L_1F285B8;
            }
            local_8 = jumps;
            MEM32(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10);
                x1 = startSector;
                x2 = 0;
                goto L_1F285B8;
            }
            if (MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10);
                x19 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
                x2 = 0;
                x27 = &slot(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add()));
                x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
                x9 = methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add());
                goto L_1F28238;
            }
            MEM32(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18)) + 0x20) = startSector;
            MEM64(((MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) + 0x18)) + 0x20), 0);
            x19 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x27 = &slot(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            goto L_1F28248;
            L_1F28238:
            System.Collections.Generic.List<SectorFinder.QueueItem>.AddWithResize(x0, x1);
            L_1F28248:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1F2825C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1F2825C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F285B8;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) < 1) goto L_1F28590;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F28290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) == 0) goto L_1F285B8;
            x8 = MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10);
            L_1F28290:
            t2 = System.Collections.Generic.List<SectorFinder.QueueItem>.get_Item(x8, 0);
            if (MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10);
                goto L_1F285B8;
            }
            System.Collections.Generic.List<SectorFinder.QueueItem>.RemoveAt(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10), 0);
            if (t2 == 0) {
                x23 = x1;
                goto L_1F285B8;
            }
            if (MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8);
                x23 = x1;
                goto L_1F285B8;
            }
            t3 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8), MEM32(t2 + 0x70));
            local_10 = t2;
            local_18 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x10), t2);
            local_18 = 0;
            if (MEM64(MEM64(MEM64(x26) + 0xB8)) == 0) {
                x23 = x1;
                goto L_1F285B8;
            }
            MEM32(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x10) == 0) {
                x1 = t2;
                x2 = 0;
                x23 = x1;
                goto L_1F285B8;
            }
            if (MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x10) + 0x18)) {
                x1 = t2;
                x2 = 0;
                x23 = x1;
                x24 = t2;
                x25 = MEM64(MEM64(MEM64(x26) + 0xB8));
                x9 = local_b0;
                goto L_1F28370;
            }
            MEM32(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x18)) + 0x20) = t2;
            MEM64(((MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(MEM64(x26) + 0xB8)) + 0x18)) + 0x20), 0);
            if (((maxJumpDist >> 31) & 1) == 0) {
                x23 = x1;
                x24 = t2;
                x25 = MEM64(MEM64(MEM64(x26) + 0xB8));
                goto L_1F28388;
            }
            x23 = x1;
            x24 = t2;
            x25 = MEM64(MEM64(MEM64(x26) + 0xB8));
            goto L_1F28390;
            L_1F28370:
            System.Collections.Generic.List<SectorFinder.SectorResult>.AddWithResize(x25, x1);
            if (((maxJumpDist >> 31) & 1) != 0) goto L_1F28390;
            L_1F28388:
            if (x23 >= maxJumpDist) goto L_1F28248;
            L_1F28390:
            if (MEM64(x24 + 0xB8) == 0) {
                x0 = MEM64(x24 + 0xB8);
                goto L_1F285B8;
            }
            t4 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(x24 + 0xB8));
            local_30 = t2;
            local_38 = 0;
            x0 = t4;
            x25 = (x23 + 1);
            L_1F283B8:
            t5 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x30));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F284CC;
            }
            if (local_48 == 0) {
                x0 = t5;
                goto L_1F284E4;
            }
            if (MEM8(local_48 + 0x30) == 0) goto L_1F283E0;
            if ((includeUnstableWormholes & 1) == 0) {
                x0 = t5;
                goto L_1F283B8;
            }
            L_1F283E0:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1F283F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1F283F4:
            if (x23 == 0) goto L_1F284EC;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F284F4;
            }
            t6 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(x23 + 0x70));
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_1F283B8;
            }
            t7 = INDIRECT_CALL(MEM64(predicate + 0x18))(MEM64(predicate + 0x40), x23, MEM64(predicate + 0x28), x3, x4, x5, x6, x7);
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_1F28570;
            }
            local_50 = x23;
            local_58 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x50), x23);
            local_58 = x25;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1F28458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1F28458:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F284FC;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F28504;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x9 = MEM64(x27);
                goto L_1F284B0;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20) = x23;
            MEM64(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20) + 0x8) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20), 0);
            goto L_1F283B8;
            L_1F284B0:
            System.Collections.Generic.List<SectorFinder.QueueItem>.AddWithResize(x0, x23);
            goto L_1F283B8;
            L_1F284CC:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            goto L_1F28248;
            L_1F284E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F285B8;
            L_1F284EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F285BC;
            L_1F284F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F285BC;
            L_1F284FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F285BC;
            L_1F28504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F285BC;
            L_1F28570:
            MEM32(jumps) = x25;
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            goto L_1F28594;
            L_1F28590:
            x23 = 0;
            L_1F28594:
            return x23;
            L_1F285B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F285BC:
            x24 = 0;
            goto L_1F285C8;
            L_1F285C8:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (x24 != 0) goto L_1F285E8;
            _Unwind_Resume(x23);
            L_1F285E8:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2D0D4 Offset: 0x1F2D0D4
        public static void FindNavigableDiscoveredSectorsWithinJumpDistanceOf(Sector startSector, Nullable<int> maxJumpDist, Faction faction, bool includeUnstableWormholes = False)
        {
            if ((*(0x3B0AC22) & 1) != 0) {
                x1 = maxJumpDist;
                x19 = includeUnstableWormholes;
                x2 = faction;
                x20 = faction;
                x21 = maxJumpDist;
                x22 = startSector;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                x3 = includeUnstableWormholes;
                goto L_1F2D1E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            *(0x3B0AC22) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_1F2D1E8:
            local_40 = 0;
            local_48 = 0;
            local_20 = f0;
            local_28 = f0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x26 = ((maxJumpDist & 0xff) != 0 ? 1 : 0);
                goto L_1F2D210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x26 = ((maxJumpDist & 0xff) != 0 ? 1 : 0);
            L_1F2D210:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F2D714;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                x8 = MEM64(x0 + 0xB8);
                goto L_1F2D248;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x8 = MEM64(MEM64(x25) + 0xB8);
            L_1F2D248:
            if (MEM64(x8 + 0x8) == 0) {
                x0 = MEM64(x8 + 0x8);
                goto L_1F2D714;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(x8 + 0x8));
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) goto L_1F2D714;
            MEM32(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18) = 0;
            MEM32(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18);
                goto L_1F2D294;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x10), 0, MEM32(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18));
            L_1F2D294:
            local_40 = startSector;
            local_48 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x40), startSector);
            local_48 = 0;
            if (faction == 0) goto L_1F2D714;
            if (MEM64(faction + 0xA0) == 0) goto L_1F2D714;
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(faction + 0xA0), startSector);
            if ((t1 & 1) == 0) goto L_1F2D6F4;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x20 = MEM64(faction + 0xA0);
                x23 = 0x3b0a000;
                goto L_1F2D2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x20 = MEM64(faction + 0xA0);
            x23 = 0x3b0a000;
            L_1F2D2E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2D714;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F2D714;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x22 = (x26 & (maxJumpDist >> 63));
                x9 = methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add());
                goto L_1F2D348;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20) = x24;
            MEM64(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20) + 0x8) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x18)) + 0x20), 0);
            x22 = (x26 & (maxJumpDist >> 63));
            goto L_1F2D360;
            L_1F2D348:
            System.Collections.Generic.List<SectorFinder.QueueItem>.AddWithResize(x0, x24);
            L_1F2D360:
            x24 = (((maxJumpDist & 0xff) == 0 ? 1 : 0) | (x22 != 0 ? 1 : 0));
            x26 = (x22 == 0 ? (maxJumpDist >> 32) : 0);
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            L_1F2D394:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x8 = MEM64(x25);
                goto L_1F2D3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x8 = MEM64(x25);
            L_1F2D3AC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) == 0) goto L_1F2D714;
            if (MEM32(MEM64(MEM64(x8 + 0xB8) + 0x10) + 0x18) < 1) goto L_1F2D6F4;
            if (MEM32(x8 + 0xE0) != 0) {
                x9 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1F2D3E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) goto L_1F2D714;
            x9 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
            L_1F2D3E4:
            t2 = System.Collections.Generic.List<SectorFinder.QueueItem>.get_Item(x9, 0);
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_1F2D714;
            }
            System.Collections.Generic.List<SectorFinder.QueueItem>.RemoveAt(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10), 0);
            if (t2 == 0) {
                x21 = x1;
                goto L_1F2D714;
            }
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8);
                x21 = x1;
                goto L_1F2D714;
            }
            System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8), MEM32(t2 + 0x70));
            local_0 = t2;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, t2);
            local_8 = x1;
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) {
                x21 = x1;
                goto L_1F2D714;
            }
            MEM32(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x10) == 0) {
                x1 = t2;
                x2 = x1;
                x21 = x1;
                goto L_1F2D714;
            }
            if (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x10) + 0x18)) {
                x1 = t2;
                x2 = x1;
                x21 = x1;
                x22 = t2;
                x23 = MEM64(MEM64(MEM64(x25) + 0xB8));
                x9 = methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.Add());
                goto L_1F2D4C0;
            }
            MEM32(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x18)) + 0x20) = t2;
            MEM64(((MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x18)) + 0x20) + 0x8) = x1;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(MEM64(x25) + 0xB8)) + 0x18)) + 0x20), 0);
            x21 = x1;
            x22 = t2;
            x23 = MEM64(MEM64(MEM64(x25) + 0xB8));
            goto L_1F2D4D4;
            L_1F2D4C0:
            System.Collections.Generic.List<SectorFinder.SectorResult>.AddWithResize(x23, x1);
            L_1F2D4D4:
            if ((((x26 <= x21 ? 1 : 0) & ~ x24) & 1) != 0) goto L_1F2D394;
            if (MEM64(x22 + 0xB8) == 0) {
                x0 = MEM64(x22 + 0xB8);
                goto L_1F2D714;
            }
            t3 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(x22 + 0xB8));
            local_20 = t2;
            local_28 = x1;
            x0 = t3;
            x23 = (x21 + 1);
            L_1F2D50C:
            t4 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2D640;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_1F2D658;
            }
            if (MEM8(x22 + 0x30) == 0) goto L_1F2D534;
            if ((includeUnstableWormholes & 1) == 0) {
                x0 = t4;
                goto L_1F2D50C;
            }
            L_1F2D534:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F2D548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F2D548:
            if (x21 == 0) goto L_1F2D668;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F2D660;
            }
            t5 = System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(x21 + 0x70));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1F2D50C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionIntel.CanTraverseIntoNeighbour(x20, x21, x22);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F2D50C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F2D598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F2D598:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F2D670;
            }
            t7 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(x21 + 0x70));
            local_40 = x21;
            local_48 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x40), x21);
            local_48 = x23;
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_1F2D678;
            }
            MEM32(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                x1 = x21;
                x2 = x23;
                goto L_1F2D680;
            }
            if (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                x1 = x21;
                x2 = x23;
                x9 = methodof(System.Collections.Generic.List<SectorFinder.QueueItem>.Add());
                goto L_1F2D62C;
            }
            MEM32(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18)) + 0x20) = x21;
            MEM64(((MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18)) + 0x20) + 0x8) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x10) + MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) + 0x18)) + 0x20), 0);
            goto L_1F2D50C;
            L_1F2D62C:
            System.Collections.Generic.List<SectorFinder.QueueItem>.AddWithResize(x0, x1);
            goto L_1F2D50C;
            L_1F2D640:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            goto L_1F2D394;
            L_1F2D658:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D714;
            L_1F2D660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D714;
            L_1F2D668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D714;
            L_1F2D670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D718;
            L_1F2D678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D718;
            L_1F2D680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2D718;
            L_1F2D6F4:
            return;
            L_1F2D714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2D718:
            x22 = 0;
            goto L_1F2D724;
            L_1F2D724:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1F2D744;
            _Unwind_Resume(x21);
            L_1F2D744:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2D750 Offset: 0x1F2D750
        private static void .cctor()
        {
            if ((*(0x3B0AC23) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<SectorFinder.SectorResult>));
                goto L_1F2D7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.QueueItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SectorFinder.SectorResult>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SectorFinder.QueueItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            *(0x3B0AC23) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<SectorFinder.SectorResult>));
            L_1F2D7C8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F2D890;
            System.Collections.Generic.List<SectorFinder.SectorResult>.ctor(x0, 0x1e);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_1F2D890;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xB8) + 0x8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<SectorFinder.QueueItem>));
            if (x0 == 0) goto L_1F2D890;
            System.Collections.Generic.List<SectorFinder.QueueItem>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xB8) + 0x10), x0); // tail call
            return;
            L_1F2D890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
