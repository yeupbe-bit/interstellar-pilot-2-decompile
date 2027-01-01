// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1869
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class SearchForHostileTargetOperation : UnitSearchOperation
    {
        // ---- Fields ----
        private Fleet <LocalFleet>k__BackingField; // 0xA8
        private float fleetMaxSpeed; // 0xB0
        private float fleetCombatRating; // 0xB4
        private float <CombatRatingFuzziness>k__BackingField; // 0xB8
        public const float MaxFuzziness = 0.2;
        public const float LowCombatProbabilityThreshold = 0.75;

        // ---- Methods ----

        // RVA: 0x208F424 Offset: 0x208F424
        public Fleet get_LocalFleet()
        {
            return this.<LocalFleet>k__BackingField;
        }

        // RVA: 0x208F42C Offset: 0x208F42C
        public void set_LocalFleet(Fleet value)
        {
            this.<LocalFleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x208F434 Offset: 0x208F434
        public float get_CombatRatingFuzziness()
        {
            return this;
        }

        // RVA: 0x208F43C Offset: 0x208F43C
        public void set_CombatRatingFuzziness(float value)
        {
            this.<CombatRatingFuzziness>k__BackingField = f0;
            return;
        }

        // RVA: 0x208F444 Offset: 0x208F444
        public void .ctor()
        {
            this.<CombatRatingFuzziness>k__BackingField = 0x3f800000;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.ctor(this);
            MEM8(this + 0xA0) = 1;
            return;
        }

        // RVA: 0x208F468 Offset: 0x208F468
        public override void Initialise(Sector startSector, Sector homeSector, Vector3 startPosition, Faction faction, int maxJumpDistance)
        {
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.Initialise(this, startSector, homeSector, startPosition, faction, maxJumpDistance);
            if (this.<LocalFleet>k__BackingField == 0) goto L_208F528;
            this.fleetCombatRating = MEM32(this.<LocalFleet>k__BackingField + 0x178);
            this.fleetMaxSpeed = MEM32(this.<LocalFleet>k__BackingField + 0x150);
            if (this.<CombatRatingFuzziness>k__BackingField <= 0) goto L_208F514;
            t1 = UnityEngine.Random.get_value();
            this.fleetCombatRating = (MEM32(this.<LocalFleet>k__BackingField + 0x178) * (t1 >= 0 ? (((min(t1, ?) * *(0x2ADDBE0)) + *(0x2B433BC)) + ?) : *(0x2B42320)));
            t2 = UnityEngine.Random.get_value();
            this.fleetMaxSpeed = (this.fleetMaxSpeed * (t2 >= 0 ? (((min(t2, ?) * *(0x2ADDBE0)) + *(0x2B433BC)) + ?) : *(0x2B42320)));
            L_208F514:
            return;
            L_208F528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208F620 Offset: 0x208F620
        protected override void QueueUnitsInSector(Sector sector)
        {
            if ((*(0x3B0B83A) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_208F69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
            *(0x3B0B83A) = 1;
            L_208F69C:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (MEM64(this + 0x88) == 0) goto L_208F8A4;
            if (MEM64(MEM64(this + 0x88) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this + 0x88) + 0xA0);
                goto L_208F8A4;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostileStations(MEM64(MEM64(this + 0x88) + 0xA0), sector);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x25 = &slot(typeof(UnityEngine.Object));
                x26 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                goto L_208F7A8;
            }
            if (sector == 0) {
                x0 = t1;
                x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x25 = &slot(typeof(UnityEngine.Object));
                x26 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                goto L_208F8A4;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t2 == 0) {
                x0 = t2;
                x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x25 = &slot(typeof(UnityEngine.Object));
                x26 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
                x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                goto L_208F7A8;
            }
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            local_20 = local_0;
            local_30 = local_10;
            x0 = t3;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            L_208F720:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_208F79C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_208F744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b0b000;
            L_208F744:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_208F720;
            }
            if (MEM64(this + 0x88) == 0) {
                x0 = MEM64(this + 0x88);
                goto L_208F8A8;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(this + 0x88), x21);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_208F720;
            }
            local_18 = x21;
            IL2CPP_WRITE_BARRIER((sp + 0x18), x21);
            if (MEM64(this + 0x28) == 0) {
                x22 = MEM64(this + 0x28);
                goto L_208F8B0;
            }
            System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue(MEM64(this + 0x28), x21);
            x22 = MEM64(this + 0x28);
            goto L_208F720;
            L_208F79C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_208F7A8:
            if (MEM64(this + 0x88) == 0) goto L_208F8A4;
            if (MEM64(MEM64(this + 0x88) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this + 0x88) + 0xA0);
                goto L_208F8A4;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostileShips(MEM64(MEM64(this + 0x88) + 0xA0), sector, 0);
            if ((t7 & 1) == 0) goto L_208F888;
            if (sector == 0) {
                x0 = t7;
                goto L_208F8A4;
            }
            t8 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 1);
            if (t8 == 0) goto L_208F888;
            t9 = System.Collections.Generic.HashSet<object>.GetEnumerator(t8);
            local_20 = local_0;
            local_30 = local_10;
            x0 = t9;
            L_208F800:
            t10 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_208F87C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_208F824;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_208F824:
            t11 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_208F800;
            }
            if (MEM64(this + 0x88) == 0) {
                x0 = MEM64(this + 0x88);
                goto L_208F8AC;
            }
            t12 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(this + 0x88), sector);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_208F800;
            }
            local_18 = sector;
            IL2CPP_WRITE_BARRIER((sp + 0x18), sector);
            if (MEM64(this + 0x28) == 0) goto L_208F8B4;
            System.Collections.Generic.Queue<UnitSearchOperationItem>.Enqueue(MEM64(this + 0x28), sector);
            goto L_208F800;
            L_208F87C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_208F888:
            return;
            L_208F8A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208F8A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208F8AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208F8B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_208F8B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_208F8F0;
            L_208F8F0:
            if (x1 != 1) {
                x21 = x0;
                goto L_208F924;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_208F888;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x21 = x0;
            L_208F924:
            x19 = 0;
            goto L_208F930;
            L_208F930:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_208F998;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x21 = x0;
                goto L_208F97C;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t15) == 0) {
                x22 = MEM64(t15);
                goto L_208F7A8;
            }
            il2cpp_helper_0xAF5570(MEM64(t15));
            x21 = x0;
            L_208F97C:
            x22 = 0;
            goto L_208F988;
            L_208F988:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_208F9A0;
            L_208F998:
            _Unwind_Resume(x21);
            L_208F9A0:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x208F9AC Offset: 0x208F9AC
        protected override Nullable<float> ScoreUnit(Unit unit, float distance)
        {
        }

        // RVA: 0x208F9B0 Offset: 0x208F9B0
        private Nullable<float> ScoreHostileTargetForAttack(Unit unit, float distance)
        {
            if ((*(0x3B0B83B) & 1) != 0) {
                f8 = f0;
                x19 = this;
                x2 = distance;
                x20 = unit;
                goto L_208F9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B83B) = 1;
            f8 = f0;
            L_208F9EC:
            t1 = Pixelfactor.IP.Engine.AICombatProbabilityCalculator.GetUnitOrFleetCombatRating(unit);
            t2 = Pixelfactor.IP.Engine.AICombatProbabilityCalculator.GetSimpleFleetProbabilityAgainstRating(0, x1);
            if (t2 >= 0) {
                f0 = t2;
                goto L_208FA24;
            }
            local_8 = 0;
            x0 = 0;
            goto L_208FB20;
            L_208FA24:
            if (f0 >= 0) {
                f9 = ?;
                goto L_208FA4C;
            }
            if (unit != 0) {
                f9 = (((? - f0) * ?) + ?);
                goto L_208FA84;
            }
            goto L_208FB34;
            L_208FA4C:
            if (f0 <= ?) goto L_208FA80;
            f9 = (((f0 + ?) * 0x3d800000) >= 0 ? (? - min(((f0 + ?) * 0x3d800000), ?)) : ?);
            L_208FA80:
            if (unit == 0) goto L_208FB34;
            L_208FA84:
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 != 1) {
                x0 = t3;
                goto L_208FAE0;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_208FB34;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CurrentMaxSpeed(MEM64(unit + 0x88));
            if (this.fleetMaxSpeed <= 0) goto L_208FAE0;
            if (t4 <= this.fleetMaxSpeed) goto L_208FAE0;
            f9 = (f9 - (((t4 / this.fleetMaxSpeed) + ?) >= 0 ? min(((t4 / this.fleetMaxSpeed) + ?), ?) : 0));
            L_208FAE0:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            L_208FB20:
            return x0;
            L_208FB34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
