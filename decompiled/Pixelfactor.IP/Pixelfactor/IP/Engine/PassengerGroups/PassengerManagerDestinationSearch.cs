// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.PassengerGroups
// TypeDefIndex: 1730
// ============================================================================
namespace Pixelfactor.IP.Engine.PassengerGroups
{
    public class PassengerManagerDestinationSearch
    {
        // ---- Fields ----
        private Faction faction; // 0x10
        private Sector startSector; // 0x18
        private List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem> searchItems; // 0x20
        private float bestDestinationUnitScore; // 0x28
        private Unit bestDestinationUnit; // 0x30
        private Unit currentUnit; // 0x38
        public int MaxJumpDistance; // 0x40
        public int MaxSectorsConsidered; // 0x44
        public bool ScoreControlledSectors; // 0x48
        private static List<Sector> sectorCache; // 0x0

        // ---- Methods ----

        // RVA: 0x2066134 Offset: 0x2066134
        public void Initialise(Unit currentUnit)
        {
            if ((*(0x3B0B68E) & 1) != 0) {
                x19 = this;
                x20 = currentUnit;
                goto L_2066164;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.Clear()));
            *(0x3B0B68E) = 1;
            L_2066164:
            this.bestDestinationUnit = 0;
            IL2CPP_WRITE_BARRIER((this + 0x30), 0);
            MEM32((this + 0x30) - 0x8) = 0;
            if (MEM64((this + 0x30) - 0x10) == 0) goto L_20661EC;
            MEM32(MEM64((this + 0x30) - 0x10) + 0x18) = 0;
            MEM32(MEM64((this + 0x30) - 0x10) + 0x1C) = (MEM32(MEM64((this + 0x30) - 0x10) + 0x1C) + 1);
            if (MEM32(MEM64((this + 0x30) - 0x10) + 0x18) < 1) {
                x2 = MEM32(MEM64((this + 0x30) - 0x10) + 0x18);
                goto L_20661A8;
            }
            System.Array.Clear(MEM64(MEM64((this + 0x30) - 0x10) + 0x10), 0, MEM32(MEM64((this + 0x30) - 0x10) + 0x18));
            L_20661A8:
            if (currentUnit == 0) goto L_20661EC;
            this.faction = MEM64(currentUnit + 0xA8);
            IL2CPP_WRITE_BARRIER((this + 0x10), MEM64(currentUnit + 0xA8));
            this.currentUnit = currentUnit;
            IL2CPP_WRITE_BARRIER((this + 0x38), currentUnit);
            this.startSector = MEM64(currentUnit + 0x20);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(currentUnit + 0x20));
            Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.PopulateSearchItems(this); // tail call
            return;
            L_20661EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20661F0 Offset: 0x20661F0
        private void PopulateSearchItems()
        {
            if ((*(0x3B0B68F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20662FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            *(0x3B0B68F) = 1;
            L_20662FC:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.currentUnit == 0) goto L_20668E0;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), this.MaxJumpDistance);
            if (this.currentUnit == 0) goto L_20668E0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x20 = MEM64(this.currentUnit + 0x20);
                x21 = MEM64(this.currentUnit + 0xA8);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_2066358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x20 = MEM64(this.currentUnit + 0x20);
            x21 = MEM64(this.currentUnit + 0xA8);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_2066358:
            Pixelfactor.IP.Engine.SectorFinder.FindNavigableDiscoveredSectorsWithinJumpDistanceOf(x20, 0, x21, 0);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_20668E0;
            if (MEM32(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x18) < 1) goto L_206687C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
                goto L_20663A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
            x0 = typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
            L_20663A8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20668E0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_20663D8;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_20663D8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x20 = this.MaxSectorsConsidered;
                goto L_20663F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x20 = this.MaxSectorsConsidered;
            L_20663F0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20668E0;
            if ((x20 < MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) ? x20 : MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) < 1) goto L_2066524;
            x24 = (x20 < MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) ? x20 : MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x25 = &slot(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.get_Item()));
            x26 = &slot(methodof(System.Collections.Generic.List<Sector>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.RemoveAt()));
            x28 = 1;
            L_206642C:
            if (MEM32(x0 + 0xE0) != 0) goto L_206643C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_206643C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20668E0;
            t1 = UnityEngine.Random.Range(0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_2066474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_2066474:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_20668E0;
            }
            t2 = System.Collections.Generic.List<SectorFinder.SectorResult>.get_Item(MEM64(MEM64(MEM64(x22) + 0xB8)), x20);
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = t2;
                x21 = MEM64(MEM64(x8 + 0xB8));
                goto L_20668E0;
            }
            MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) == 0) {
                x0 = t2;
                x21 = MEM64(MEM64(x8 + 0xB8));
                goto L_20668E0;
            }
            if (MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + 0x18)) {
                x1 = t2;
                x21 = MEM64(MEM64(x8 + 0xB8));
                x9 = MEM64(x26);
                goto L_20664E0;
            }
            MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18)) + 0x20), t2);
            x21 = MEM64(MEM64(x8 + 0xB8));
            goto L_20664F4;
            L_20664E0:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            L_20664F4:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_20668E0;
            }
            System.Collections.Generic.List<SectorFinder.SectorResult>.RemoveAt(MEM64(MEM64(MEM64(x22) + 0xB8)), x20);
            if (x28 >= x24) goto L_2066524;
            x0 = MEM64(x22);
            x28 = (x28 + 1);
            goto L_206642C;
            L_2066524:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2066538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2066538:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20668E0;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x0 + 0xB8)));
            local_40 = 0;
            local_50 = local_18;
            x0 = t3;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
            L_20665A0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2066870;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_20668E4;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x20, 2);
            if (t5 == 0) {
                x0 = t5;
                goto L_20666C0;
            }
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(t5);
            local_20 = 0;
            local_30 = local_18;
            x0 = t6;
            L_20665E8:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_206669C;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = this.currentUnit;
                goto L_2066610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = this.currentUnit;
            L_2066610:
            t8 = Pixelfactor.IP.Engine.PassengerManager.CanUnitBeDestination(x21, x22);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20665E8;
            }
            local_8 = x22;
            IL2CPP_WRITE_BARRIER((sp + 8), x22);
            if (this.searchItems == 0) {
                x21 = this.searchItems;
                goto L_20667E0;
            }
            MEM32(this.searchItems + 0x1C) = (MEM32(this.searchItems + 0x1C) + 1);
            if (MEM64(this.searchItems + 0x10) == 0) {
                x1 = x22;
                x21 = this.searchItems;
                goto L_20667E8;
            }
            if (MEM64(this.searchItems + 0x18) >= MEM32(MEM64(this.searchItems + 0x10) + 0x18)) {
                x1 = x22;
                x21 = this.searchItems;
                x9 = local_b0;
                goto L_2066684;
            }
            MEM32(this.searchItems + 0x18) = (MEM64(this.searchItems + 0x18) + 1);
            MEM64((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20), 0);
            goto L_20665E8;
            L_2066684:
            System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.AddWithResize(x21, x1);
            goto L_20665E8;
            L_206669C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_20668EC;
            }
            if (7 == 7) {
                x21 = 0;
                goto L_20666C0;
            }
            if (7 != 0) goto L_2066870;
            x21 = 0;
            L_20666C0:
            if (this.faction == 0) goto L_20668E8;
            if (MEM32(this.faction + 0x1B4) != 0x20) goto L_20665A0;
            t9 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x20, 1);
            if (t9 == 0) {
                x0 = t9;
                goto L_20665A0;
            }
            t10 = System.Collections.Generic.HashSet<object>.GetEnumerator(t9);
            local_20 = x22;
            local_30 = local_18;
            x0 = t10;
            L_2066704:
            t11 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20667B8;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_206672C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = this.currentUnit;
            L_206672C:
            t12 = Pixelfactor.IP.Engine.PassengerManager.CanUnitBeDestination(x20, x21);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_2066704;
            }
            local_8 = x21;
            IL2CPP_WRITE_BARRIER((sp + 8), x21);
            if (this.searchItems == 0) goto L_20667F0;
            MEM32(this.searchItems + 0x1C) = (MEM32(this.searchItems + 0x1C) + 1);
            if (MEM64(this.searchItems + 0x10) == 0) {
                x1 = x21;
                goto L_20667F8;
            }
            if (MEM64(this.searchItems + 0x18) >= MEM32(MEM64(this.searchItems + 0x10) + 0x18)) {
                x1 = x21;
                x20 = this.searchItems;
                x9 = local_b0;
                goto L_20667A0;
            }
            MEM32(this.searchItems + 0x18) = (MEM64(this.searchItems + 0x18) + 1);
            MEM64((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20), 0);
            goto L_2066704;
            L_20667A0:
            System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.AddWithResize(x20, x1);
            goto L_2066704;
            L_20667B8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_20668F4;
            }
            if (5 == 5) {
                x21 = 0;
                goto L_20665A0;
            }
            if (5 == 0) {
                x21 = 0;
                goto L_20665A0;
            }
            goto L_2066870;
            L_20667E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20668E0;
            L_20667E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20668E0;
            L_20667F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20668E4;
            L_20667F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20668E4;
            L_2066870:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_206687C:
            return;
            L_20668E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20668E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20668E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20668EC:
            il2cpp_helper_0xAF5570(x21);
            L_20668F4:
            il2cpp_helper_0xAF5570(x21);
            goto L_206693C;
            L_206693C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2066974;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t13) == 0) goto L_206687C;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x19 = x0;
            L_2066974:
            x20 = 0;
            goto L_2066980;
            L_2066980:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2066998;
            _Unwind_Resume(x19);
            L_2066998:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20669AC Offset: 0x20669AC
        public void ProcessUntilCompletion()
        {
            x0 = this;
            x19 = this;
            L_20669B4:
            t1 = Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.get_HasFinished(this);
            if ((t1 & 1) != 0) goto L_20669D8;
            t2 = Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.GetItemsToProcess(this);
            Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.ProcessItems(this, t2);
            x0 = this;
            goto L_20669B4;
            L_20669D8:
            return;
        }

        // RVA: 0x20669E0 Offset: 0x20669E0
        public void Process()
        {
            t1 = Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.GetItemsToProcess(this);
            Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.ProcessItems(this, t1); // tail call
            return;
        }

        // RVA: 0x2066A4C Offset: 0x2066A4C
        private int GetItemsToProcess()
        {
            if ((*(0x3B0B690) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2066A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.get_Count()));
            *(0x3B0B690) = 1;
            L_2066A88:
            if (this.searchItems == 0) goto L_2066B80;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM32(this.searchItems + 0x18);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2066AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM32(this.searchItems + 0x18);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2066AAC:
            if (*(0x3B067FB) != 0) goto L_2066ACC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2066ACC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2066AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2066AE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2066B80;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2066B80;
            }
            t2 = UnityEngine.Time.get_deltaTime();
            if (*(0x3B0729D) != 0) {
                f8 = t2;
                f9 = MEM32(t1 + 0x84);
                goto L_2066B28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = t2;
            f9 = MEM32(t1 + 0x84);
            L_2066B28:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_2066B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_2066B44:
            return (x19 < ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) > 1 ? (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) : (0 + 1)) ? x19 : ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) > 1 ? (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) : (0 + 1)));
            L_2066B80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2066B84 Offset: 0x2066B84
        public void ProcessItems(int processCount)
        {
            if ((*(0x3B0B691) & 1) != 0) {
                x0 = this;
                x1 = processCount;
                x19 = processCount;
                x20 = this;
                goto L_2066BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.get_Count()));
            *(0x3B0B691) = 1;
            L_2066BB4:
            if (processCount < 1) goto L_2066BE0;
            L_2066BBC:
            if (this.searchItems == 0) goto L_2066BEC;
            if (MEM32(this.searchItems + 0x18) < 1) goto L_2066BE0;
            Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.ProcessNextItem(this);
            if (MEM32(this.searchItems + 0x18) != 1) {
                x19 = (processCount - 1);
                goto L_2066BBC;
            }
            L_2066BE0:
            return;
            L_2066BEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2066D64 Offset: 0x2066D64
        private void OnNoMoreSearchItems()
        {
            return;
        }

        // RVA: 0x2066BF0 Offset: 0x2066BF0
        private void ProcessNextItem()
        {
            if ((*(0x3B0B692) & 1) != 0) {
                x19 = this;
                goto L_2066C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B692) = 1;
            L_2066C6C:
            local_8 = 0;
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_2066D60;
            }
            t1 = System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.get_Item(this.searchItems, (MEM32(this.searchItems + 0x18) - 1));
            if (this.searchItems == 0) {
                x0 = t1;
                goto L_2066D60;
            }
            System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.RemoveAt(this.searchItems, (MEM32(this.searchItems + 0x18) - 1));
            t2 = Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.ScoreUnit(this, t1);
            local_8 = t2;
            if ((t2 & 0xff) == 0) goto L_2066D4C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = (this + 0x30);
                x22 = t2;
                x23 = this.bestDestinationUnit;
                goto L_2066CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = (this + 0x30);
            x22 = t2;
            x23 = this.bestDestinationUnit;
            L_2066CF4:
            t3 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t3 & 1) != 0) goto L_2066D24;
            if ((x22 & 0xff) == 0) goto L_2066D4C;
            if (this.bestDestinationUnitScore >= 0) goto L_2066D4C;
            L_2066D24:
            this.bestDestinationUnit = x20;
            IL2CPP_WRITE_BARRIER(x21, x20);
            t4 = System.Nullable<float>.get_Value((sp + 8));
            this.bestDestinationUnitScore = t4;
            L_2066D4C:
            return;
            L_2066D60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2066D68 Offset: 0x2066D68
        private Nullable<float> ScoreUnit(Unit unit)
        {
            if ((*(0x3B0B693) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_2066DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B693) = 1;
            L_2066DC4:
            if (unit == 0) goto L_2066EF8;
            if (MEM8(unit + 0x30) == 0) goto L_2066EDC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_2066DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            L_2066DEC:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_2066EDC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_2066E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x21 = this.faction;
            L_2066E1C:
            t2 = Pixelfactor.IP.Engine.PassengerManager.CanUnitBeDestinationForFaction(x21, unit);
            if ((t2 & 1) == 0) goto L_2066EDC;
            if (this.faction == 0) {
                x0 = t2;
                goto L_2066EF8;
            }
            if (MEM64(unit + 0x20) == 0) {
                x0 = t2;
                goto L_2066EF8;
            }
            t3 = UnityEngine.Random.get_value();
            if (MEM64(unit + 0xE0) == 0) goto L_2066EF8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                f8 = MEM32(MEM64(unit + 0xE0) + 0x2C);
                f9 = ((0 - (MEM32(this.faction + 0x150) * MEM32(MEM64(unit + 0x20) + 0xC0))) + (t3 * *(0x2ADDBE0)));
                goto L_2066E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            f8 = MEM32(MEM64(unit + 0xE0) + 0x2C);
            f9 = ((0 - (MEM32(this.faction + 0x150) * MEM32(MEM64(unit + 0x20) + 0xC0))) + (t3 * *(0x2ADDBE0)));
            L_2066E90:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsShip(unit);
            if ((t4 & 1) == 0) {
                f8 = (f9 + f8);
                x0 = t4;
                x20 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_2066EC0;
            }
            t5 = UnityEngine.Random.get_value();
            f8 = ((f9 + f8) + (t5 * ?));
            x20 = &slot(methodof(System.Nullable<float>..ctor()));
            L_2066EC0:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x20));
            x0 = 0;
            goto L_2066EE4;
            L_2066EDC:
            local_8 = 0;
            x0 = 0;
            L_2066EE4:
            return x0;
            L_2066EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2066EFC Offset: 0x2066EFC
        public Unit get_BestDestinationUnit()
        {
            return this.bestDestinationUnit;
        }

        // RVA: 0x2066F04 Offset: 0x2066F04
        public float get_BestDestinationUnitScore()
        {
            return this;
        }

        // RVA: 0x20669FC Offset: 0x20669FC
        public bool get_HasFinished()
        {
            if ((*(0x3B0B694) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2066A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.get_Count()));
            *(0x3B0B694) = 1;
            L_2066A28:
            if (this.searchItems == 0) goto L_2066A48;
            return (MEM32(this.searchItems + 0x18) == 0 ? 1 : 0);
            L_2066A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2066F0C Offset: 0x2066F0C
        public void .ctor()
        {
            if ((*(0x3B0B695) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>));
                goto L_2066F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>));
            *(0x3B0B695) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>));
            L_2066F4C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2066FA8;
            System.Collections.Generic.List<PassengerManagerDestinationSearch.PassengerManagerDestinationSearchSearchItem>.ctor(x0, 0x14);
            this.searchItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.ScoreControlledSectors = 1;
            this.MaxJumpDistance = *(0x2B43F40);
            System.Object.ctor(this); // tail call
            return;
            L_2066FA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2066FAC Offset: 0x2066FAC
        private static void .cctor()
        {
            if ((*(0x3B0B696) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<Sector>));
                goto L_2066FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
            *(0x3B0B696) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Sector>));
            L_2066FF4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2067044;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch) + 0xB8), x0); // tail call
            return;
            L_2067044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
