// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1420
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class StationDistanceCalculator : MonoBehaviour
    {
        // ---- Fields ----
        public StationDistanceCache StationDistanceCache; // 0x18
        public PathFinder PathFinder; // 0x20
        public float[] waypointDistanceCache; // 0x28
        private List<WorldNavpoint> waypointCache; // 0x30

        // ---- Methods ----

        // RVA: 0x1FE4E64 Offset: 0x1FE4E64
        public Nullable<float> GetDistance(Unit unit1, Unit unit2)
        {
            if ((*(0x3B0B35B) & 1) != 0) {
                x1 = unit1;
                x19 = unit2;
                x2 = unit2;
                x20 = this;
                x21 = unit1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FE4F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("StationDistanceCalculator: Failed to calculate distance from {0} to {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("StationDistanceCalculator: Provided with null unit" /* string literal */);
            *(0x3B0B35B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FE4F0C:
            local_8 = 0;
            local_10 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FE4F20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE4F20:
            t1 = UnityEngine.Object.op_Inequality(unit1, 0);
            if ((t1 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FE4FA4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FE4F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = &slot(typeof(UnityEngine.Debug));
            x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FE4F54:
            t2 = UnityEngine.Object.op_Inequality(unit2, 0);
            if ((t2 & 1) == 0) goto L_1FE4FA4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FE4F78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE4F78:
            t3 = UnityEngine.Object.op_Equality(unit1, unit2);
            if ((t3 & 1) == 0) {
                x22 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1FE4FEC;
            }
            x0 = (sp + 0x18);
            x1 = methodof(System.Nullable<float>..ctor());
            goto L_1FE5028;
            L_1FE4FA4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FE4FB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FE4FB4:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_1FE4FE4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = &slot("StationDistanceCalculator: Provided with null unit" /* string literal */);
                goto L_1FE4FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = &slot("StationDistanceCalculator: Provided with null unit" /* string literal */);
            L_1FE4FD8:
            UnityEngine.Debug.LogError(MEM64(x19));
            L_1FE4FE4:
            local_18 = 0;
            goto L_1FE5030;
            L_1FE4FEC:
            if (this.StationDistanceCache == 0) {
                x0 = this.StationDistanceCache;
                goto L_1FE5164;
            }
            t5 = Pixelfactor.IP.Engine.StationDistanceCache.GetCachedDistance(this.StationDistanceCache, unit1, x19);
            local_10 = t5;
            if ((t5 & 0xff) == 0) {
                x25 = &slot(methodof(System.Nullable<float>.get_Value()));
                goto L_1FE504C;
            }
            System.Nullable<float>.get_Value((sp + 0x10));
            x0 = (sp + 0x18);
            x1 = MEM64(x22);
            L_1FE5028:
            local_18 = 0;
            System.Nullable<float>.ctor(x0, x1);
            L_1FE5030:
            return 0;
            L_1FE504C:
            t6 = Pixelfactor.IP.Engine.StationDistanceCalculator.CalculateDistance(this, unit1, x19);
            local_8 = t6;
            if ((t6 & 0xff) == 0) goto L_1FE5098;
            System.Nullable<float>.get_Value((sp + 8));
            if (this.StationDistanceCache == 0) goto L_1FE5164;
            Pixelfactor.IP.Engine.StationDistanceCache.CacheDistance(this.StationDistanceCache, unit1, x19, x3);
            local_18 = t6;
            goto L_1FE5030;
            L_1FE5098:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FE50A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FE50A8:
            t7 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t7 & 1) == 0) goto L_1FE4FE4;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_1FE5164;
            if (unit1 == 0) {
                x22 = x0;
                goto L_1FE50E8;
            }
            il2cpp_helper_0xB0EA84(unit1);
            if (x0 == 0) goto L_1FE516C;
            x22 = x0;
            L_1FE50E8:
            if (MEM32(x22 + 0x18) == 0) goto L_1FE5168;
            MEM64(x22 + 0x20) = unit1;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), unit1);
            if (x19 == 0) goto L_1FE5118;
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) goto L_1FE516C;
            L_1FE5118:
            if (MEM32(x22 + 0x18) <= 1) goto L_1FE5168;
            MEM64(x22 + 0x28) = x19;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), x19);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = &slot("StationDistanceCalculator: Failed to calculate distance from {0} to {1}" /* string literal */);
                goto L_1FE514C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = &slot("StationDistanceCalculator: Failed to calculate distance from {0} to {1}" /* string literal */);
            L_1FE514C:
            UnityEngine.Debug.LogErrorFormat(x20, MEM64(x21), x22);
            goto L_1FE4FE4;
            L_1FE5164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE5168:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FE516C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1FE5178 Offset: 0x1FE5178
        public Nullable<float> CalculateDistance(Unit unit1, Unit unit2)
        {
            if ((*(0x3B0B35C) & 1) != 0) {
                x1 = unit1;
                x19 = this;
                x2 = unit2;
                x20 = unit2;
                x21 = unit1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FE51C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B35C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FE51C0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FE51D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FE51D0:
            t1 = UnityEngine.Object.op_Equality(unit1, 0);
            if ((t1 & 1) != 0) goto L_1FE5260;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FE51F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FE51F4:
            t2 = UnityEngine.Object.op_Equality(unit2, 0);
            if ((t2 & 1) != 0) goto L_1FE5260;
            if (unit1 == 0) {
                x0 = t2;
                goto L_1FE52EC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(unit1 + 0x20);
                goto L_1FE5220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(unit1 + 0x20);
            L_1FE5220:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) != 0) goto L_1FE5260;
            if (unit2 == 0) {
                x0 = t3;
                goto L_1FE52EC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(unit2 + 0x20);
                goto L_1FE524C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(unit2 + 0x20);
            L_1FE524C:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t4 & 1) == 0) goto L_1FE527C;
            L_1FE5260:
            return 0;
            L_1FE527C:
            t5 = INDIRECT_CALL(MEM64(MEM64(unit1) + 0x1B8))(unit1, MEM64(MEM64(unit1) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(unit2) + 0x1B8))(unit2, MEM64(MEM64(unit2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            return Pixelfactor.IP.Engine.StationDistanceCalculator.CalculateDistance(this, MEM64(unit1 + 0x20), MEM64(unit2 + 0x20), x3, x4); // tail call
            L_1FE52EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE52F0 Offset: 0x1FE52F0
        public Nullable<float> CalculateDistance(Sector startSector, Vector3 startSectorPosition, Sector endSector, Vector3 endSectorPosition)
        {
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            if ((*(0x3B0B35D) & 1) != 0) {
                f10 = f3;
                f11 = f2;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x0 = this;
                x1 = startSector;
                x19 = this;
                x2 = startSectorPosition;
                x20 = startSectorPosition;
                x21 = startSector;
                x3 = endSector;
                x4 = endSectorPosition;
                goto L_1FE5364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B35D) = 1;
            f10 = f3;
            f11 = f2;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            L_1FE5364:
            if (this.waypointCache == 0) goto L_1FE542C;
            MEM32(this.waypointCache + 0x18) = 0;
            MEM32(this.waypointCache + 0x1C) = (MEM32(this.waypointCache + 0x1C) + 1);
            if (MEM32(this.waypointCache + 0x18) < 1) {
                x2 = MEM32(this.waypointCache + 0x18);
                goto L_1FE5390;
            }
            System.Array.Clear(MEM64(this.waypointCache + 0x10), 0, MEM32(this.waypointCache + 0x18));
            L_1FE5390:
            if (this.PathFinder == 0) {
                x0 = this.PathFinder;
                goto L_1FE542C;
            }
            t1 = Pixelfactor.IP.Engine.PathFinder.PathfindIgnoringIntel(this.PathFinder, startSector, startSectorPosition, this.waypointCache, 0, 0, x6);
            if ((t1 & 1) == 0) goto L_1FE5404;
            Pixelfactor.IP.Engine.StationDistanceCalculator.ExtendDistanceCacheAsNeeded(this, this.waypointCache);
            Pixelfactor.IP.Engine.StationDistanceCalculator.CalculateWaypointsDistance(sp, this.waypointCache, this.waypointDistanceCache);
            local_48 = 0;
            System.Nullable<float>.ctor((sp + 0x48), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_1FE540C;
            L_1FE5404:
            local_48 = 0;
            x0 = 0;
            L_1FE540C:
            return x0;
            L_1FE542C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE54C4 Offset: 0x1FE54C4
        public static float CalculateWaypointsDistance(ref Vector3 startSectorPosition, List<WorldNavpoint> waypoints, float[] waypointDistanceCache)
        {
            if ((*(0x3B0B35E) & 1) != 0) {
                x0 = startSectorPosition;
                x1 = waypoints;
                x19 = waypointDistanceCache;
                x2 = waypointDistanceCache;
                x20 = waypoints;
                x21 = startSectorPosition;
                goto L_1FE5534;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B35E) = 1;
            L_1FE5534:
            if (waypoints == 0) goto L_1FE574C;
            if (MEM32(waypoints + 0x18) < 1) goto L_1FE5714;
            f8 = 0;
            x22 = 0;
            x23 = &slot(typeof(System.Math));
            x27 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            x28 = 0x3b06000;
            x8 = MEM32(waypoints + 0x18);
            L_1FE5564:
            if (x22 == 0) goto L_1FE55E0;
            System.Collections.Generic.List<WorldNavpoint>.get_Item(waypoints, x22);
            System.Collections.Generic.List<WorldNavpoint>.get_Item(waypoints, (x22 - 1));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = (x22 - 1);
                goto L_1FE55B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = (x22 - 1);
            L_1FE55B4:
            t1 = UnityEngine.Object.op_Inequality(x25, x26);
            if ((t1 & 1) == 0) goto L_1FE5664;
            if (waypointDistanceCache == 0) {
                x0 = t1;
                goto L_1FE574C;
            }
            if (x22 >= MEM32(waypointDistanceCache + 0x18)) {
                x0 = t1;
                goto L_1FE5750;
            }
            local_b0 = 0;
            x0 = t1;
            goto L_1FE5700;
            L_1FE55E0:
            System.Collections.Generic.List<WorldNavpoint>.get_Item(waypoints, 0);
            if (MEM8(x28 + 0x710) != 0) {
                f10 = MEM32(startSectorPosition + 0x4);
                f11 = MEM32(startSectorPosition + 0x8);
                f9 = MEM32(startSectorPosition);
                goto L_1FE561C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x28 + 0x710) = 1;
            f10 = MEM32(startSectorPosition + 0x4);
            f11 = MEM32(startSectorPosition + 0x8);
            f9 = MEM32(startSectorPosition);
            L_1FE561C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FE562C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FE562C:
            if (waypointDistanceCache == 0) goto L_1FE574C;
            if (MEM32(waypointDistanceCache + 0x18) == 0) goto L_1FE5750;
            MEM32(waypointDistanceCache + 0x20) = sqrt((((f11 - f13) * (f11 - f13)) + (((f9 - f12) * (f9 - f12)) + ((f10 - f14) * (f10 - f14)))));
            f0 = sqrt((((f11 - f13) * (f11 - f13)) + (((f9 - f12) * (f9 - f12)) + ((f10 - f14) * (f10 - f14)))));
            goto L_1FE56FC;
            L_1FE5664:
            System.Collections.Generic.List<WorldNavpoint>.get_Item(waypoints, x24);
            System.Collections.Generic.List<WorldNavpoint>.get_Item(waypoints, x22);
            if (MEM8(x28 + 0x710) != 0) goto L_1FE56B4;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x28 + 0x710) = 1;
            L_1FE56B4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FE56C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FE56C4:
            if (waypointDistanceCache == 0) goto L_1FE574C;
            if (x22 >= MEM32(waypointDistanceCache + 0x18)) goto L_1FE5750;
            local_b0 = sqrt((((f10 - f13) * (f10 - f13)) + (((f9 - f12) * (f9 - f12)) + ((f11 - f14) * (f11 - f14)))));
            f0 = sqrt((((f10 - f13) * (f10 - f13)) + (((f9 - f12) * (f9 - f12)) + ((f11 - f14) * (f11 - f14)))));
            L_1FE56FC:
            f8 = (f8 + f0);
            L_1FE5700:
            if ((x22 + 1) < MEM64(waypoints + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM64(waypoints + 0x18);
                goto L_1FE5564;
            }
            goto L_1FE5718;
            L_1FE5714:
            f8 = 0;
            L_1FE5718:
            return x0;
            L_1FE574C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE5750:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FE5430 Offset: 0x1FE5430
        private void ExtendDistanceCacheAsNeeded(List<WorldNavpoint> waypoints)
        {
            if ((*(0x3B0B35F) & 1) != 0) {
                x0 = this;
                x1 = waypoints;
                x19 = this;
                x20 = waypoints;
                goto L_1FE546C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float[]));
            *(0x3B0B35F) = 1;
            L_1FE546C:
            if (waypoints == 0) goto L_1FE54C0;
            if (this.waypointDistanceCache == 0) goto L_1FE54C0;
            if (MEM32(waypoints + 0x18) <= MEM32(this.waypointDistanceCache + 0x18)) goto L_1FE54B4;
            il2cpp_helper_0xB0E9F0(typeof(float[]));
            MEM64((this + 0x28)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0); // tail call
            return;
            L_1FE54B4:
            return;
            L_1FE54C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE5754 Offset: 0x1FE5754
        public void .ctor()
        {
            if ((*(0x3B0B360) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
                x22 = &slot(typeof(float[]));
                goto L_1FE57AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<WorldNavpoint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float[]));
            *(0x3B0B360) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
            x22 = &slot(typeof(float[]));
            L_1FE57AC:
            il2cpp_helper_0xB0E9F0(MEM64(x22));
            this.waypointDistanceCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FE5814;
            System.Collections.Generic.List<WorldNavpoint>.ctor(x0, 0x32);
            this.waypointCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FE5814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
