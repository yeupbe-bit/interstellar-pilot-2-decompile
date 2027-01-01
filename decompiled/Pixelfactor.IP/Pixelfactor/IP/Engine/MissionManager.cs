// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1319
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class MissionManager : MonoBehaviour
    {
        // ---- Fields ----
        private Faction currentCheckFaction; // 0x18
        private Dictionary<MissionManagerMissionType, MissionGenerator> missionSpecGenerators; // 0x20
        public MissionManagerWeighting[] MissionTypes; // 0x28
        private float nextUpdateTime; // 0x30
        private int numMissionsGenerated; // 0x34
        public int UnitMinPreferredMissionCount; // 0x38
        public int UnitMaxPreferredMissionCount; // 0x3C

        // ---- Methods ----

        // RVA: 0x1FAB4E8 Offset: 0x1FAB4E8
        public void RegenerateAllMissionSpecs()
        {
            if ((*(0x3B0B177) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_1FAB5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<MissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B177) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_1FAB5D8:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FAB82C;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FAB61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FAB61C:
            if (*(0x3B067FB) != 0) goto L_1FAB63C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FAB63C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FAB650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FAB650:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FAB82C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_Jobs(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FAB82C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            local_30 = local_0;
            local_40 = local_10;
            x0 = t3;
            x23 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionSpec>.MoveNext()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1FAB6D4:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FAB7B4;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = &slot(methodof(System.Linq.Enumerable.ToList<MissionSpec>()));
                goto L_1FAB6F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = &slot(methodof(System.Linq.Enumerable.ToList<MissionSpec>()));
            L_1FAB6F8:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FAB6D4;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_1FAB824;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x50);
                goto L_1FAB724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = MEM64(x21 + 0x50);
            L_1FAB724:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_1FAB7A4;
            t7 = System.Collections.Generic.List<object>.Contains(x20, MEM64(x21 + 0x50));
            if ((t7 & 1) != 0) goto L_1FAB7A4;
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t7;
                x1 = MEM64(x21 + 0x50);
                goto L_1FAB828;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x1 = MEM64(x21 + 0x50);
                x9 = MEM64(x23);
                goto L_1FAB790;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = MEM64(x21 + 0x50);
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), MEM64(x21 + 0x50));
            goto L_1FAB7A4;
            L_1FAB790:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            L_1FAB7A4:
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SafeDestroy(x21);
            goto L_1FAB6D4;
            L_1FAB7B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1FAB7C0:
            t8 = System.Collections.Generic.List<object>.GetEnumerator(x20);
            x0 = t8;
            L_1FAB7D0:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1FAB7F0;
            }
            Pixelfactor.IP.Engine.MissionManager.ReplenishUnitMissions(this, 0);
            goto L_1FAB7D0;
            L_1FAB7F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_1FAB804:
            return;
            L_1FAB824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAB828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAB82C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAB858;
            L_1FAB858:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FAB88C;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t10) == 0) goto L_1FAB7C0;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x21 = x0;
            L_1FAB88C:
            x22 = 0;
            goto L_1FAB898;
            L_1FAB898:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x22 == 0) goto L_1FAB910;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_1FAB8EC;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t12) == 0) goto L_1FAB804;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x21 = x0;
            L_1FAB8EC:
            x19 = 0;
            goto L_1FAB8F8;
            L_1FAB8F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x19 != 0) goto L_1FAB918;
            L_1FAB910:
            _Unwind_Resume(x21);
            L_1FAB918:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FAB924 Offset: 0x1FAB924
        public void ReplenishUnitMissions(Unit missionLocationUnit)
        {
            if ((*(0x3B0B178) & 1) != 0) {
                x0 = this;
                x1 = missionLocationUnit;
                x19 = this;
                x20 = missionLocationUnit;
                goto L_1FAB9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("MissionManager doesn't have any mission types defined" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot replenish missions at {0}. Unit faction is null or invalid" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Giving up trying to create missions at unit: " /* string literal */);
            *(0x3B0B178) = 1;
            L_1FAB9B0:
            if (missionLocationUnit == 0) goto L_1FABCCC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(missionLocationUnit + 0xA8);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1FAB9D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(missionLocationUnit + 0xA8);
            x25 = &slot(typeof(UnityEngine.Object));
            L_1FAB9D0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FABBD8;
            }
            if (MEM64(missionLocationUnit + 0xA8) == 0) {
                x0 = MEM64(missionLocationUnit + 0xA8);
                goto L_1FABCCC;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(MEM64(missionLocationUnit + 0xA8));
            if ((t2 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FABBD8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FABA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(UnityEngine.Debug));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FABA18:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1FABA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1FABA38:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FABA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FABA4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FABCCC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                goto L_1FABA78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            L_1FABA78:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FABAEC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FABA9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FABA9C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FABAB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FABAB8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FABACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FABACC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FABCCC;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1FABCCC;
            }
            Pixelfactor.IP.Engine.Factions.Faction.UpdateNetWorth(t5);
            L_1FABAEC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FABAFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FABAFC:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FABB18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FABB18:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FABB2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FABB2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FABCCC;
            }
            Pixelfactor.IP.Engine.EngineASX.DestroyInvalidJobsAtUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), missionLocationUnit);
            if (this.MissionTypes == 0) goto L_1FABCCC;
            if (MEM64(this.MissionTypes + 0x18) == 0) goto L_1FABC94;
            t6 = Pixelfactor.IP.Engine.MissionManager.GetPreferredMissionCount(this, missionLocationUnit);
            x0 = t6;
            x21 = t6;
            x23 = &slot("Giving up trying to create missions at unit: " /* string literal */);
            x24 = 0x15;
            L_1FABB70:
            t7 = Pixelfactor.IP.Engine.MissionManager.GetUnitMissionSpecCount(x0, missionLocationUnit);
            if (t7 >= x21) goto L_1FABC80;
            t8 = Pixelfactor.IP.Engine.MissionManager.GenerateRandomMissionSpec(this, missionLocationUnit);
            if (t7 != x21) {
                x0 = t8;
                x24 = (x24 - 1);
                goto L_1FABB70;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(missionLocationUnit) + 0x168))(missionLocationUnit, MEM64(MEM64(missionLocationUnit) + 0x170), x2, x3, x4, x5, x6, x7);
            t10 = System.String.Concat(MEM64(x23), t9);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t10;
                goto L_1FABBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t10;
            L_1FABBD0:
            goto L_1FABCB0;
            L_1FABBD8:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1FABBF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1FABBF0:
            t11 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t11 & 1) == 0) goto L_1FABC80;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_1FABCCC;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_1FABCD0;
            if (MEM32(x0 + 0x18) == 0) goto L_1FABCDC;
            MEM64(x0 + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = x0;
                x23 = &slot("Cannot replenish missions at {0}. Unit faction is null or invalid" /* string literal */);
                goto L_1FABC5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = x0;
            x23 = &slot("Cannot replenish missions at {0}. Unit faction is null or invalid" /* string literal */);
            L_1FABC5C:
            UnityEngine.Debug.LogWarningFormat(this, MEM64(x23), x21); // tail call
            return;
            L_1FABC80:
            return;
            L_1FABC94:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("MissionManager doesn't have any mission types defined" /* string literal */);
                goto L_1FABCAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = &slot("MissionManager doesn't have any mission types defined" /* string literal */);
            L_1FABCAC:
            L_1FABCB0:
            UnityEngine.Debug.LogWarning(MEM64(x20), this); // tail call
            return;
            L_1FABCCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FABCD0:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1FABCDC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FAC05C Offset: 0x1FAC05C
        private void Awake()
        {
            if ((*(0x3B0B179) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<MissionGenerator>()));
                goto L_1FAC0A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<MissionGenerator>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<MissionManagerMissionType, MissionGenerator>.set_Item()));
            *(0x3B0B179) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<MissionGenerator>()));
            L_1FAC0A4:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FAC134;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1FAC120;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<MissionManagerMissionType, MissionGenerator>.set_Item()));
            x8 = MEM32(t1 + 0x18);
            L_1FAC0D0:
            if (x23 >= x8) goto L_1FAC138;
            if (MEM64((x20 + x23) + 0x20) == 0) goto L_1FAC134;
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64((x20 + x23) + 0x20)) + 0x178))(MEM64((x20 + x23) + 0x20), MEM64(MEM64(MEM64((x20 + x23) + 0x20)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.missionSpecGenerators == 0) {
                x0 = t2;
                goto L_1FAC134;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.set_Item(this.missionSpecGenerators, t2, MEM64((x20 + x23) + 0x20));
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1FAC0D0;
            }
            L_1FAC120:
            return;
            L_1FAC134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAC138:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FABCE0 Offset: 0x1FABCE0
        private int GetPreferredMissionCount(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_1FABD18;
            }
            if (MEM64(unit + 0xE0) == 0) goto L_1FABD18;
            if (MEM8(MEM64(unit + 0xE0) + 0x95) == 0) goto L_1FABD0C;
            return UnityEngine.Random.Range(this.UnitMinPreferredMissionCount, this.UnitMaxPreferredMissionCount); // tail call
            L_1FABD0C:
            return 0;
            L_1FABD18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FABD1C Offset: 0x1FABD1C
        private MissionSpec GenerateRandomMissionSpec(Unit unit)
        {
            if ((*(0x3B0B17A) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1FABD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<MissionManagerWeighting>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unit faction is null" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("MissionManager has mission types but couldn't find one" /* string literal */);
            *(0x3B0B17A) = 1;
            L_1FABD90:
            if (unit == 0) goto L_1FABFA4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FABDB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FABDB0:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_1FABDF8;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Unit faction is null" /* string literal */);
                goto L_1FABDE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Unit faction is null" /* string literal */);
            L_1FABDE4:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            goto L_1FABF8C;
            L_1FABDF8:
            if (this.MissionTypes == 0) {
                x0 = this.MissionTypes;
                goto L_1FABFA4;
            }
            if (MEM64(this.MissionTypes + 0x18) == 0) goto L_1FABF8C;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<object>(this.MissionTypes, -1);
            if (t2 == 0) goto L_1FABF64;
            t3 = Pixelfactor.IP.Engine.MissionManager.GenerateMissionSpecFromType(this, MEM32(t2 + 0x10), x20, MEM64(x20 + 0xA8));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_1FABE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_1FABE4C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = 0;
                goto L_1FABF90;
            }
            if (x21 == 0) {
                x0 = 0;
                goto L_1FABFA4;
            }
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.Init(x21);
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetUnit(x21, x20, 0);
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetFaction(x21, MEM64(x20 + 0xA8), 0);
            t5 = UnityEngine.Random.get_value();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t5;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FABEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t5;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FABEC4:
            if (*(0x3B07B16) != 0) goto L_1FABEE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FABEE4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FABEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FABEF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FABFA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FABFA4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_1FABFA4;
            t6 = powf(f8, MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x30));
            t7 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x198))(x21, MEM64(MEM64(x21) + 0x1A0), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x44) = t7;
            t8 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x188))(x21, MEM64(MEM64(x21) + 0x190), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x40) = t8;
            this.numMissionsGenerated = (this.numMissionsGenerated + 1);
            x0 = x21;
            goto L_1FABF90;
            L_1FABF64:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = &slot("MissionManager has mission types but couldn't find one" /* string literal */);
                goto L_1FABF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = &slot("MissionManager has mission types but couldn't find one" /* string literal */);
            L_1FABF7C:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            L_1FABF8C:
            x0 = 0;
            L_1FABF90:
            return x0;
            L_1FABFA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAC13C Offset: 0x1FAC13C
        private MissionSpec GenerateMissionSpecFromType(MissionManagerMissionType missionType, Unit missionLocationUnit, Faction missionLocationFaction)
        {
            if ((*(0x3B0B17B) & 1) != 0) {
                x1 = missionType;
                x19 = this;
                x2 = missionLocationUnit;
                x20 = missionLocationFaction;
                x21 = missionType;
                x22 = missionLocationUnit;
                x3 = missionLocationFaction;
                goto L_1FAC1CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<MissionManagerMissionType, MissionGenerator>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionManagerMissionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("MissionManager has a generator for {0} but no mission was generated. Faction={1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("MissionManager doesn't have a generator capable of creating a " /* string literal */);
            *(0x3B0B17B) = 1;
            L_1FAC1CC:
            local_18 = 0;
            if (this.missionSpecGenerators == 0) {
                x0 = this.missionSpecGenerators;
                goto L_1FAC3A8;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.missionSpecGenerators, missionType, (sp + 0x18));
            if ((t1 & 1) == 0) {
                x24 = &slot(typeof(UnityEngine.Debug));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.MissionManagerMissionType));
                goto L_1FAC324;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FAC3A8;
            }
            t2 = INDIRECT_CALL(MEM64(*(0x0) + 0x198))(0, missionLocationUnit, missionLocationFaction, MEM64(*(0x0) + 0x1A0), x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1FAC384;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = 0x3b0b000;
                x24 = &slot(typeof(UnityEngine.Debug));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.MissionManagerMissionType));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FAC240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = 0x3b0b000;
            x24 = &slot(typeof(UnityEngine.Debug));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.MissionManagerMissionType));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FAC240:
            if (*(0x3B067FB) != 0) goto L_1FAC260;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FAC260:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1FAC274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1FAC274:
            if (x23 == 0) goto L_1FAC3A8;
            t3 = Pixelfactor.IP.Engine.MissionGenerators.MissionGenerator.GenerateMissionSpec(x23, missionLocationUnit, missionLocationFaction, MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t3;
                goto L_1FAC2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t3;
            L_1FAC2B4:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t4 & 1) == 0) goto L_1FAC388;
            local_0 = missionType;
            il2cpp_helper_0xB0EA88(MEM64(x25));
            t5 = System.String.Format("MissionManager has a generator for {0} but no mission was generated. Faction={1}" /* string literal */, x0, missionLocationFaction);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t5;
                goto L_1FAC310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t5;
            L_1FAC310:
            UnityEngine.Debug.LogWarning(x20, this);
            goto L_1FAC388;
            L_1FAC324:
            local_0 = MEM64(x25);
            local_8 = -1;
            local_10 = missionType;
            t6 = System.Enum.ToString(sp);
            t7 = System.String.Concat("MissionManager doesn't have a generator capable of creating a " /* string literal */, t6);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t7;
                goto L_1FAC374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t7;
            L_1FAC374:
            UnityEngine.Debug.LogWarning(x20, this);
            L_1FAC384:
            x22 = 0;
            L_1FAC388:
            return x22;
            L_1FAC3A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAC3AC Offset: 0x1FAC3AC
        private bool UnitNeedsNewMissions(Unit unit)
        {
            t1 = Pixelfactor.IP.Engine.MissionManager.GetUnitMissionSpecCount(this, unit);
            return (t1 < this.UnitMaxPreferredMissionCount ? 1 : 0);
        }

        // RVA: 0x1FABFA8 Offset: 0x1FABFA8
        private int GetUnitMissionSpecCount(Unit unit)
        {
            if ((*(0x3B0B17C) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FABFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.get_Count()));
            *(0x3B0B17C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FABFE8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FABFF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FABFF8:
            if (*(0x3B067FB) != 0) goto L_1FAC018;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FAC018:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FAC02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FAC02C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FAC058;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetJobsAtUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FAC04C;
            }
            x0 = MEM32(t1 + 0x18);
            L_1FAC04C:
            return x0;
            L_1FAC058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAC3CC Offset: 0x1FAC3CC
        private void Update()
        {
            if ((*(0x3B0B17D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FAC424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetNextItem<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B17D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FAC424:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FAC438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FAC438:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FAC5A4;
            if (MEM32(x0 + 0xE0) != 0) goto L_1FAC450;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FAC450:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FAC470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FAC470:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FAC484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FAC484:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FAC5B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1FAC5B0;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) != 1) goto L_1FAC5A4;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextUpdateTime) goto L_1FAC5A4;
            t2 = UnityEngine.Time.get_time();
            this.nextUpdateTime = (t2 + ?);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FAC4DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FAC4DC:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1FAC4F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1FAC4F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FAC50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FAC50C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FAC5B0;
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetNextItem<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458), 1, this.currentCheckFaction);
            MEM64((this + 0x18)) = t3;
            IL2CPP_WRITE_BARRIER((this + 0x18), t3);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = (this + 0x18);
                x20 = MEM64((this + 0x18));
                goto L_1FAC560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = (this + 0x18);
            x20 = MEM64((this + 0x18));
            L_1FAC560:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FAC5A4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x19 = MEM64(x19);
                goto L_1FAC590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x19 = MEM64(x19);
            L_1FAC590:
            Pixelfactor.IP.Engine.FactionExtensions.DestroyInvalidMissionSpecs(x19); // tail call
            return;
            L_1FAC5A4:
            return;
            L_1FAC5B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAC5B4 Offset: 0x1FAC5B4
        public void .ctor()
        {
            if ((*(0x3B0B17E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<MissionManagerMissionType, MissionGenerator>));
                goto L_1FAC5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<MissionManagerMissionType, MissionGenerator>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<MissionManagerMissionType, MissionGenerator>));
            *(0x3B0B17E) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<MissionManagerMissionType, MissionGenerator>));
            L_1FAC5F4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FAC644;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.missionSpecGenerators = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.UnitMinPreferredMissionCount = *(0x2B42DC0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FAC644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
