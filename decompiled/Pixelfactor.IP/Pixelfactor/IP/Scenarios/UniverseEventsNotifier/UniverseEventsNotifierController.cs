// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios.UniverseEventsNotifier
// TypeDefIndex: 1004
// ============================================================================
namespace Pixelfactor.IP.Scenarios.UniverseEventsNotifier
{
    public class UniverseEventsNotifierController : MonoBehaviour
    {
        // ---- Fields ----
        public float CooldownTimeBeforeHostileNotifactions; // 0x18
        private EngineASX engine; // 0x20
        private List<UniverseEventsNotifierController.AttackInfo> recentlyAttackedPlayerUnits; // 0x28
        private Dictionary<int, float> lastTimeSatellitePickedUpHostile; // 0x30
        private Dictionary<int, float> lastTimePlayerFleetSentNotifications; // 0x38
        private Dictionary<int, float> lastTimeHostileUnitDetected; // 0x40
        private float lastTimeScannedByOther; // 0x48
        public float TimeBetweenScannedNotifications; // 0x4C
        private const float AttackEventTimeout = 240;
        public float TimeBetweenSatelliteNotifications; // 0x50
        public float TimeBetweenPlayerFleetNotifications; // 0x54
        public float TimeBetweenHostileTargetNotifications; // 0x58
        public string DefaultFromText; // 0x60
        private static string[] controllingFactionPissedMessages; // 0x0

        // ---- Methods ----

        // RVA: 0x1EDAA8C Offset: 0x1EDAA8C
        private void Update()
        {
            if ((*(0x3B0A8EE) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EDAB00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.UnitAttackedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.Engine_UnitAttacked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.Engine_UnitKilled()));
            *(0x3B0A8EE) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EDAB00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.engine;
                goto L_1EDAB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x20);
            x21 = this.engine;
            L_1EDAB18:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) != 0) goto L_1EDAC44;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EDAB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EDAB48:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EDAC44;
            if (MEM32(x0 + 0xE0) != 0) goto L_1EDAB60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1EDAB60:
            if (*(0x3B067FB) != 0) goto L_1EDAB80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EDAB80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler));
                goto L_1EDAB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler));
            L_1EDAB9C:
            MEM64(x20) = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER(x20, MEM64(MEM64(x0 + 0xB8) + 0x10));
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EDAC54;
            Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.Engine_UnitKilled()));
            if (MEM64(x20) == 0) goto L_1EDAC54;
            Pixelfactor.IP.Engine.EngineASX.add_UnitKilled(MEM64(x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineASX.UnitAttackedHandler));
            if (x0 == 0) goto L_1EDAC54;
            Pixelfactor.IP.Engine.EngineASX.UnitAttackedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.Engine_UnitAttacked()));
            if (MEM64(x20) == 0) goto L_1EDAC54;
            Pixelfactor.IP.Engine.EngineASX.add_UnitAttacked(MEM64(x20), x0); // tail call
            return;
            L_1EDAC44:
            return;
            L_1EDAC54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDAC58 Offset: 0x1EDAC58
        private void OnDestroy()
        {
            if ((*(0x3B0A8EF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EDACC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.UnitAttackedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.Engine_UnitAttacked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.Engine_UnitKilled()));
            *(0x3B0A8EF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EDACC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1EDACD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.engine;
            L_1EDACD4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EDAD84;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler));
            if (x0 == 0) goto L_1EDAD94;
            Pixelfactor.IP.Engine.EngineASX.UnitKilledHandler.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.Engine_UnitKilled()));
            if (this.engine == 0) goto L_1EDAD94;
            Pixelfactor.IP.Engine.EngineASX.remove_UnitKilled(this.engine, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineASX.UnitAttackedHandler));
            if (x0 == 0) goto L_1EDAD94;
            Pixelfactor.IP.Engine.EngineASX.UnitAttackedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.Engine_UnitAttacked()));
            if (this.engine == 0) goto L_1EDAD94;
            Pixelfactor.IP.Engine.EngineASX.remove_UnitAttacked(this.engine, x0); // tail call
            return;
            L_1EDAD84:
            return;
            L_1EDAD94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDAD98 Offset: 0x1EDAD98
        public void Engine_UnitConstructed(EngineASX engine, Unit unit)
        {
            if ((*(0x3B0A8F0) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = this;
                x2 = unit;
                x20 = unit;
                goto L_1EDADC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8F0) = 1;
            L_1EDADC8:
            if (this.engine == 0) goto L_1EDAE58;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.engine + 0x4B0);
                goto L_1EDADEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.engine + 0x4B0);
            L_1EDADEC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EDAE4C;
            if (unit == 0) {
                x0 = t1;
                goto L_1EDAE58;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t2 & 1) == 0) goto L_1EDAE4C;
            t3 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.CreatePropertyConstructedMessaged(this, unit);
            if (this.engine == 0) {
                x0 = t3;
                goto L_1EDAE58;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t3;
                goto L_1EDAE58;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t3, 1, 0); // tail call
            return;
            L_1EDAE4C:
            return;
            L_1EDAE58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDAF84 Offset: 0x1EDAF84
        private void Engine_UnitAttacked(EngineASX engine, Unit unit, Sector sector, Unit attackingUnit, Faction attackerFaction)
        {
            if ((*(0x3B0A8F1) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = unit;
                x2 = unit;
                x20 = this;
                x21 = attackerFaction;
                x22 = attackingUnit;
                x23 = sector;
                x3 = sector;
                x4 = attackingUnit;
                x5 = attackerFaction;
                goto L_1EDAFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A8F1) = 1;
            L_1EDAFF4:
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            if (this.engine == 0) goto L_1EDB484;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = MEM64(this.engine + 0x4B0);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1EDB024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = MEM64(this.engine + 0x4B0);
            x26 = &slot(typeof(UnityEngine.Object));
            L_1EDB024:
            t1 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t1 & 1) == 0) goto L_1EDB45C;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1EDB484;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(this.engine);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t2;
                goto L_1EDB060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t2;
            L_1EDB060:
            t3 = UnityEngine.Object.op_Inequality(attackerFaction, x24);
            if ((t3 & 1) == 0) goto L_1EDB45C;
            if (this.engine == 0) {
                x0 = t3;
                goto L_1EDB484;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(this.engine + 0x678);
                goto L_1EDB090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(this.engine + 0x678);
            L_1EDB090:
            t4 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EDB10C;
            }
            if (this.engine == 0) {
                x0 = t4;
                goto L_1EDB484;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = MEM64(this.engine + 0x678);
                goto L_1EDB484;
            }
            t5 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(this.engine + 0x678));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t5;
                goto L_1EDB0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t5;
            L_1EDB0D4:
            t6 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1EDB10C;
            }
            if (this.engine == 0) {
                x0 = t6;
                goto L_1EDB484;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = MEM64(this.engine + 0x678);
                goto L_1EDB484;
            }
            t7 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(this.engine + 0x678));
            if (t7 == 0) {
                x0 = t7;
                goto L_1EDB484;
            }
            if (MEM8(t7 + 0x26) == 0) goto L_1EDB45C;
            x0 = t7;
            L_1EDB10C:
            if (unit == 0) goto L_1EDB484;
            t8 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(unit);
            if ((t8 & 1) != 0) goto L_1EDB45C;
            t9 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t9 & 1) == 0) goto L_1EDB45C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1EDB148;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDB148:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t10 & 1) == 0) goto L_1EDB45C;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1EDB484;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t11;
                goto L_1EDB180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t11;
            L_1EDB180:
            t12 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t12 & 1) != 0) goto L_1EDB45C;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1EDB484;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t13 == 0) {
                x0 = t13;
                goto L_1EDB484;
            }
            t14 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(t13, 0);
            if (this.engine == 0) {
                x0 = t14;
                goto L_1EDB484;
            }
            t15 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t14;
                x25 = t15;
                goto L_1EDB1E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t14;
            x25 = t15;
            L_1EDB1E4:
            t16 = UnityEngine.Object.op_Equality(x25, 0);
            if ((t16 & 1) != 0) goto L_1EDB304;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1EDB484;
            }
            t17 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t17 == 0) {
                x0 = t17;
                goto L_1EDB484;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x25 = MEM64(unit + 0x20);
                x26 = MEM64(t17 + 0x20);
                goto L_1EDB228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x25 = MEM64(unit + 0x20);
            x26 = MEM64(t17 + 0x20);
            L_1EDB228:
            t18 = UnityEngine.Object.op_Inequality(x25, x26);
            if ((t18 & 1) != 0) goto L_1EDB304;
            if ((x24 & 1) != 0) goto L_1EDB45C;
            t19 = UnityEngine.Component.get_transform(unit);
            if (t19 == 0) {
                x0 = t19;
                goto L_1EDB484;
            }
            UnityEngine.Transform.get_position(t19);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1EDB484;
            }
            t20 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t20 == 0) {
                x0 = t20;
                goto L_1EDB484;
            }
            t21 = UnityEngine.Component.get_transform(t20);
            if (t21 == 0) {
                x0 = t21;
                goto L_1EDB484;
            }
            UnityEngine.Transform.get_position(t21);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1EDB2B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1EDB2B8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_1EDB2DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_1EDB2DC:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) <= *(0x2B4232C)) goto L_1EDB45C;
            L_1EDB304:
            t22 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.HasRecentlyNotifiedAboutUnit(this, unit);
            if ((t22 & 1) != 0) goto L_1EDB45C;
            t23 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.CreatePropertyUnderAttackEventMessage(this, unit, sector, attackingUnit, attackerFaction);
            if (this.engine == 0) {
                x0 = t23;
                goto L_1EDB484;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t23;
                goto L_1EDB484;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t23, 1, 1);
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            t24 = UnityEngine.Component.get_transform(unit);
            if (t24 == 0) {
                x0 = t24;
                goto L_1EDB484;
            }
            t25 = UnityEngine.Transform.get_position(t24);
            local_48 = f0;
            local_50 = f1;
            local_50 = f2;
            local_40 = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER(((sp + 0x30) + 0x10), MEM64(unit + 0x20));
            t26 = UnityEngine.Time.get_time();
            local_38 = t26;
            local_30 = unit;
            IL2CPP_WRITE_BARRIER((sp + 0x30), unit);
            local_0 = unit;
            local_8 = t26;
            local_20 = f2;
            if (this.recentlyAttackedPlayerUnits == 0) goto L_1EDB484;
            local_60 = unit;
            local_68 = t26;
            local_80 = f2;
            MEM32(this.recentlyAttackedPlayerUnits + 0x1C) = (MEM32(this.recentlyAttackedPlayerUnits + 0x1C) + 1);
            if (MEM64(this.recentlyAttackedPlayerUnits + 0x10) == 0) goto L_1EDB484;
            if (MEM64(this.recentlyAttackedPlayerUnits + 0x18) >= MEM32(MEM64(this.recentlyAttackedPlayerUnits + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.Add());
                x20 = this.recentlyAttackedPlayerUnits;
                goto L_1EDB434;
            }
            MEM32(this.recentlyAttackedPlayerUnits + 0x18) = (MEM64(this.recentlyAttackedPlayerUnits + 0x18) + 1);
            MEM64((MEM64(this.recentlyAttackedPlayerUnits + 0x10) + (MEM64(this.recentlyAttackedPlayerUnits + 0x18) * 0x28)) + 0x40) = f2;
            MEM64((MEM64(this.recentlyAttackedPlayerUnits + 0x10) + (MEM64(this.recentlyAttackedPlayerUnits + 0x18) * 0x28)) + 0x20) = unit;
            MEM64((MEM64(this.recentlyAttackedPlayerUnits + 0x10) + (MEM64(this.recentlyAttackedPlayerUnits + 0x18) * 0x28)) + 0x28) = t26;
            IL2CPP_WRITE_BARRIER(((MEM64(this.recentlyAttackedPlayerUnits + 0x10) + (MEM64(this.recentlyAttackedPlayerUnits + 0x18) * 0x28)) + 0x20), 0);
            goto L_1EDB45C;
            L_1EDB434:
            local_90 = unit;
            local_98 = t26;
            local_b0 = f2;
            System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.AddWithResize(x20, (sp + 0x90));
            L_1EDB45C:
            return;
            L_1EDB484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDB488 Offset: 0x1EDB488
        private bool HasRecentlyNotifiedAboutUnit(Unit unit)
        {
            if ((*(0x3B0A8F2) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1EDB4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8F2) = 1;
            L_1EDB4FC:
            if (this.recentlyAttackedPlayerUnits == 0) {
                x0 = this.recentlyAttackedPlayerUnits;
                goto L_1EDB648;
            }
            x0 = this.recentlyAttackedPlayerUnits;
            x21 = 0;
            x22 = &slot(typeof(System.Math));
            x25 = &slot(methodof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.get_Item()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.RemoveAt()));
            x28 = 0x43700000;
            L_1EDB530:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1EDB64C;
            System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.get_Item(x0, x21);
            t1 = UnityEngine.Time.get_time();
            if ((f8 + x28) <= t1) goto L_1EDB624;
            if (unit == 0) goto L_1EDB648;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(unit + 0x20);
                goto L_1EDB58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(unit + 0x20);
            L_1EDB58C:
            t2 = UnityEngine.Object.op_Equality(x23, x24);
            if ((t2 & 1) == 0) goto L_1EDB63C;
            t3 = UnityEngine.Component.get_transform(unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EDB648;
            }
            UnityEngine.Transform.get_position(t3);
            if (local_b710 != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1EDB5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            local_b710 = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1EDB5DC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f11 = (f11 - f8);
                f8 = (f12 - f10);
                f9 = (f13 - f9);
                goto L_1EDB5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f11 = (f11 - f8);
            f8 = (f12 - f10);
            f9 = (f13 - f9);
            L_1EDB5F8:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_1EDB63C;
            goto L_1EDB67C;
            L_1EDB624:
            if (this.recentlyAttackedPlayerUnits == 0) {
                x0 = this.recentlyAttackedPlayerUnits;
                goto L_1EDB648;
            }
            System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.RemoveAt(this.recentlyAttackedPlayerUnits, x21);
            x21 = (x21 - 1);
            L_1EDB63C:
            if (this.recentlyAttackedPlayerUnits != 0) {
                x0 = this.recentlyAttackedPlayerUnits;
                x21 = (x21 + 1);
                goto L_1EDB530;
            }
            x0 = this.recentlyAttackedPlayerUnits;
            L_1EDB648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDB64C:
            x0 = 0;
            L_1EDB650:
            return x0;
            L_1EDB67C:
            x0 = 1;
            goto L_1EDB650;
        }

        // RVA: 0x1EDB688 Offset: 0x1EDB688
        private void Engine_UnitKilled(EngineASX engine, Unit unit, Sector sector, Unit attackingUnit, Faction attackerFaction)
        {
            if ((*(0x3B0A8F3) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = attackerFaction;
                x2 = unit;
                x20 = attackingUnit;
                x21 = this;
                x22 = sector;
                x23 = unit;
                x24 = engine;
                x3 = sector;
                x4 = attackingUnit;
                x5 = attackerFaction;
                goto L_1EDB6E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A8F3) = 1;
            L_1EDB6E0:
            if (this.engine == 0) goto L_1EDB808;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x25 = MEM64(this.engine + 0x4B0);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1EDB704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x25 = MEM64(this.engine + 0x4B0);
            x26 = &slot(typeof(UnityEngine.Object));
            L_1EDB704:
            t1 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t1 & 1) == 0) goto L_1EDB7F0;
            if (engine == 0) {
                x0 = t1;
                goto L_1EDB808;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(engine);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t2;
                goto L_1EDB740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t2;
            L_1EDB740:
            t3 = UnityEngine.Object.op_Inequality(attackerFaction, x24);
            if ((t3 & 1) == 0) goto L_1EDB7F0;
            if (unit == 0) {
                x0 = t3;
                goto L_1EDB808;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(unit);
            if ((t4 & 1) != 0) goto L_1EDB7F0;
            t5 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t5 & 1) == 0) goto L_1EDB7F0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1EDB790;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDB790:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t6 & 1) == 0) goto L_1EDB7F0;
            t7 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.CreatePropertyDestroyedEventMessage(this, unit, sector, attackingUnit, attackerFaction);
            if (this.engine == 0) {
                x0 = t7;
                goto L_1EDB808;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t7;
                goto L_1EDB808;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t7, 1, 1); // tail call
            return;
            L_1EDB7F0:
            return;
            L_1EDB808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDAE5C Offset: 0x1EDAE5C
        private PlayerActiveMessage CreatePropertyConstructedMessaged(Unit unit)
        {
            if ((*(0x3B0A8F4) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_1EDAEB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("{0} Constructed in {1} sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Construction of {0} has finished." /* string literal */);
            *(0x3B0A8F4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1EDAEB0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EDAF80;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (unit == 0) goto L_1EDAF80;
            t1 = Pixelfactor.IP.Engine.UnitComponentHolderExtensions.GetClassAndName(MEM64(unit + 0x88), 1);
            if (MEM64(unit + 0x20) == 0) {
                x0 = t1;
                goto L_1EDAF80;
            }
            t2 = System.String.Format("{0} Constructed in {1} sector" /* string literal */, t1, MEM64(MEM64(unit + 0x20) + 0xB0));
            MEM64(x0 + 0x60) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t2);
            t3 = Pixelfactor.IP.Engine.UnitComponentHolderExtensions.GetClassAndName(MEM64(unit + 0x88), 0);
            t4 = System.String.Format("Construction of {0} has finished." /* string literal */, t3);
            MEM64(x0 + 0x30) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t4);
            MEM64(x0 + 0x20) = this.DefaultFromText;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this.DefaultFromText);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x0, unit);
            return x0;
            L_1EDAF80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDB684 Offset: 0x1EDB684
        private PlayerActiveMessage CreatePropertyUnderAttackMessage(Unit unit, Sector sector, Unit attackingUnit, Faction attackingFaction)
        {
            return Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.CreatePropertyUnderAttackEventMessage(this, unit, sector, attackingUnit, attackingFaction); // tail call
        }

        // RVA: 0x1EDB80C Offset: 0x1EDB80C
        private PlayerActiveMessage CreatePropertyDestroyedMessage(Unit unit, Sector sector, Unit attackingUnit, Faction attackingFaction)
        {
            return Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.CreatePropertyDestroyedEventMessage(this, unit, sector, attackingUnit, attackingFaction); // tail call
        }

        // RVA: 0x1EDBCFC Offset: 0x1EDBCFC
        private PlayerActiveMessage CreatePropertyDestroyedEventMessage(Unit unit, Sector sector, Unit attackingUnit, Faction attackingFaction)
        {
            if ((*(0x3B0A8F5) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x2 = sector;
                x20 = this;
                x22 = sector;
                x23 = attackingFaction;
                x24 = attackingUnit;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x3 = attackingUnit;
                x4 = attackingFaction;
                goto L_1EDBDDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT("\" was destroyed in the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Owned " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector by " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" destroyed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Your " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" \"" /* string literal */);
            *(0x3B0A8F5) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDBDDC:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = &slot(" destroyed" /* string literal */);
                x25 = &slot("Owned " /* string literal */);
                goto L_1EDBDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = &slot(" destroyed" /* string literal */);
            x25 = &slot("Owned " /* string literal */);
            L_1EDBDFC:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 1);
            t2 = System.String.Concat(MEM64(x25), t1, MEM64(x21));
            if (sector == 0) {
                x0 = t2;
                goto L_1EDC1E4;
            }
            t3 = Pixelfactor.IP.Engine.Sector.get_IsActive(sector);
            if ((t3 & 1) != 0) {
                x0 = t3;
                x21 = t2;
                x25 = &slot(typeof(string[]));
                goto L_1EDBE70;
            }
            t4 = System.String.Concat(t2, " in " /* string literal */, MEM64(sector + 0xB0), " sector" /* string literal */);
            x0 = t4;
            x21 = t4;
            x25 = &slot(typeof(string[]));
            L_1EDBE70:
            t5 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetForeignUnitDescription(x0, attackingUnit, attackingFaction, 0);
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            if (x0 == 0) goto L_1EDC1E4;
            if ("Your " /* string literal */ == 0) {
                x1 = "Your " /* string literal */;
                x23 = x0;
                x24 = t5;
                goto L_1EDBED0;
            }
            il2cpp_helper_0xB0EA84("Your " /* string literal */);
            if (x0 == 0) goto L_1EDC1D8;
            x1 = "Your " /* string literal */;
            x23 = x0;
            x24 = t5;
            x8 = "Your " /* string literal */;
            goto L_1EDBED4;
            L_1EDBED0:
            x8 = 0;
            L_1EDBED4:
            if (MEM32(x23 + 0x18) == 0) goto L_1EDC1D4;
            MEM64(x23 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x1);
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController) + 0xE0) != 0) goto L_1EDBF00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            L_1EDBF00:
            t6 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetContextString(unit);
            if (t6 == 0) {
                x0 = t6;
                x25 = t6;
                goto L_1EDBF24;
            }
            il2cpp_helper_0xB0EA84(t6);
            if (x0 == 0) goto L_1EDC1D8;
            x25 = t6;
            L_1EDBF24:
            if (MEM32(x23 + 0x18) <= 1) goto L_1EDC1D4;
            MEM64(x23 + 0x28) = x25;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x25);
            if (" \"" /* string literal */ == 0) {
                x1 = " \"" /* string literal */;
                goto L_1EDBF74;
            }
            il2cpp_helper_0xB0EA84(" \"" /* string literal */);
            if (x0 == 0) goto L_1EDC1D8;
            x1 = " \"" /* string literal */;
            x8 = " \"" /* string literal */;
            goto L_1EDBF78;
            L_1EDBF74:
            x8 = 0;
            L_1EDBF78:
            if (MEM32(x23 + 0x18) <= 2) goto L_1EDC1D4;
            MEM64(x23 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1EDBFA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1EDBFA0:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            if (t7 == 0) {
                x0 = t7;
                x25 = t7;
                goto L_1EDBFCC;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_1EDC1D8;
            x25 = t7;
            L_1EDBFCC:
            if (MEM32(x23 + 0x18) <= 3) goto L_1EDC1D4;
            MEM64(x23 + 0x38) = x25;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x25);
            if ("\" was destroyed in the " /* string literal */ == 0) {
                x1 = "\" was destroyed in the " /* string literal */;
                goto L_1EDC01C;
            }
            il2cpp_helper_0xB0EA84("\" was destroyed in the " /* string literal */);
            if (x0 == 0) goto L_1EDC1D8;
            x1 = "\" was destroyed in the " /* string literal */;
            x8 = "\" was destroyed in the " /* string literal */;
            goto L_1EDC020;
            L_1EDC01C:
            x8 = 0;
            L_1EDC020:
            if (MEM32(x23 + 0x18) <= 4) goto L_1EDC1D4;
            MEM64(x23 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x1);
            if (MEM64(sector + 0xB0) == 0) {
                x22 = MEM64(sector + 0xB0);
                goto L_1EDC054;
            }
            il2cpp_helper_0xB0EA84(MEM64(sector + 0xB0));
            if (x0 == 0) goto L_1EDC1D8;
            x22 = MEM64(sector + 0xB0);
            L_1EDC054:
            if (MEM32(x23 + 0x18) <= 5) goto L_1EDC1D4;
            MEM64(x23 + 0x48) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x48), x22);
            if (" sector by " /* string literal */ == 0) {
                x1 = " sector by " /* string literal */;
                goto L_1EDC0A4;
            }
            il2cpp_helper_0xB0EA84(" sector by " /* string literal */);
            if (x0 == 0) goto L_1EDC1D8;
            x1 = " sector by " /* string literal */;
            x8 = " sector by " /* string literal */;
            goto L_1EDC0A8;
            L_1EDC0A4:
            x8 = 0;
            L_1EDC0A8:
            if (MEM32(x23 + 0x18) <= 6) goto L_1EDC1D4;
            MEM64(x23 + 0x50) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x50), x1);
            if (x24 == 0) goto L_1EDC0D8;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 == 0) goto L_1EDC1D8;
            L_1EDC0D8:
            if (MEM32(x23 + 0x18) <= 7) goto L_1EDC1D4;
            MEM64(x23 + 0x58) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x58), x24);
            if ("." /* string literal */ == 0) {
                x1 = "." /* string literal */;
                goto L_1EDC128;
            }
            il2cpp_helper_0xB0EA84("." /* string literal */);
            if (x0 == 0) goto L_1EDC1D8;
            x1 = "." /* string literal */;
            x8 = "." /* string literal */;
            goto L_1EDC12C;
            L_1EDC128:
            x8 = 0;
            L_1EDC12C:
            if (MEM32(x23 + 0x18) <= 8) goto L_1EDC1D4;
            MEM64(x23 + 0x60) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x60), x1);
            t8 = System.String.Concat(x23);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EDC1E4;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x60) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), x21);
            MEM64(x0 + 0x30) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t8);
            MEM64(x0 + 0x20) = this.DefaultFromText;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this.DefaultFromText);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x0, unit);
            return x0;
            L_1EDC1D4:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EDC1D8:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1EDC1E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDC5DC Offset: 0x1EDC5DC
        private string GetShortForeignUnitDescription(Unit unit, Faction faction)
        {
            if ((*(0x3B0A8F6) & 1) != 0) {
                x1 = unit;
                x19 = faction;
                x2 = faction;
                x20 = unit;
                x22 = &slot(typeof(string));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1EDC678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("an unknown pilot" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("an unknown ship" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B0A8F6) = 1;
            x22 = &slot(typeof(string));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1EDC678:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_1EDC694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_1EDC694:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1EDC730;
            if (unit == 0) {
                x0 = t1;
                goto L_1EDC830;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 1) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1EDC740;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1EDC6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDC6D8:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(unit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t3;
                goto L_1EDC6FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t3;
            L_1EDC6FC:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x8 = &slot("an unknown pilot" /* string literal */);
                goto L_1EDC748;
            }
            if (x22 == 0) {
                x0 = t4;
                goto L_1EDC830;
            }
            x8 = (MEM8(x22 + 0xC0) == 0 ? (x22 + 0xd0) : &slot("an unknown pilot" /* string literal */));
            goto L_1EDC748;
            L_1EDC730:
            x21 = "an unknown ship" /* string literal */;
            goto L_1EDC7D0;
            L_1EDC740:
            x8 = &slot("an unknown pilot" /* string literal */);
            L_1EDC748:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x8);
                x24 = &slot(", in " /* string literal */);
                goto L_1EDC764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x8);
            x24 = &slot(", in " /* string literal */);
            L_1EDC764:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 1);
            t6 = System.String.Concat(x21, x22, MEM64(x24), t5);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t6;
                x22 = MEM64(unit + 0xA8);
                goto L_1EDC7A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t6;
            x22 = MEM64(unit + 0xA8);
            L_1EDC7A8:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_1EDC7D0;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1EDC830;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(unit + 0xA8));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1EDC7E8;
            }
            L_1EDC7D0:
            return x21;
            L_1EDC7E8:
            if (faction == 0) goto L_1EDC830;
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(faction);
            return System.String.Concat(x21, " (" /* string literal */, t9, ")" /* string literal */); // tail call
            L_1EDC830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDC1E8 Offset: 0x1EDC1E8
        private string GetForeignUnitDescription(Unit unit, Faction faction, bool shortName)
        {
            if ((*(0x3B0A8F7) & 1) != 0) {
                x1 = unit;
                x19 = faction;
                x2 = faction;
                x20 = shortName;
                x21 = unit;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = shortName;
                goto L_1EDC29C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("vessels belonging to the faction \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("an unknown pilot" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", pilotting " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" of the faction \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("an unknown vessel" /* string literal */);
            *(0x3B0A8F7) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1EDC29C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1EDC2AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1EDC2AC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x24 = &slot("\"" /* string literal */);
                goto L_1EDC408;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_1EDC540;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 1) {
                x22 = MEM64(MEM64(typeof(string) + 0xB8));
                x23 = MEM64(MEM64(typeof(string) + 0xB8));
                x24 = &slot("\"" /* string literal */);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1EDC360;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = MEM64(MEM64(typeof(string) + 0xB8));
                x24 = &slot("\"" /* string literal */);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1EDC310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = MEM64(MEM64(typeof(string) + 0xB8));
            x24 = &slot("\"" /* string literal */);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDC310:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(unit);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t3;
                goto L_1EDC334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t3;
            L_1EDC334:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_1EDC354;
            if (x23 == 0) {
                x0 = t4;
                goto L_1EDC540;
            }
            if (MEM8(x23 + 0xC0) == 0) goto L_1EDC520;
            L_1EDC354:
            x23 = "an unknown pilot" /* string literal */;
            L_1EDC360:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x26 = &slot(", pilotting " /* string literal */);
                goto L_1EDC378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x26 = &slot(", pilotting " /* string literal */);
            L_1EDC378:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, (shortName & 1));
            t6 = System.String.Concat(x22, x23, MEM64(x26), t5);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t6;
                x23 = MEM64(unit + 0xA8);
                goto L_1EDC3BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t6;
            x23 = MEM64(unit + 0xA8);
            L_1EDC3BC:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) goto L_1EDC488;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1EDC540;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(unit + 0xA8));
            if ((t8 & 1) != 0) goto L_1EDC488;
            if (faction == 0) {
                x0 = t8;
                goto L_1EDC540;
            }
            if ((shortName & 1) == 0) {
                x0 = faction;
                x1 = 0;
                x21 = " of the faction \"" /* string literal */;
                goto L_1EDC4F0;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(faction);
            x0 = t9;
            x21 = " of the faction \"" /* string literal */;
            goto L_1EDC4F4;
            L_1EDC408:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1EDC418;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1EDC418:
            t10 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t10 & 1) == 0) goto L_1EDC47C;
            if (faction == 0) {
                x0 = t10;
                goto L_1EDC540;
            }
            t11 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            if ((t11 & 1) == 0) goto L_1EDC4A4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) goto L_1EDC458;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_1EDC458:
            return Pixelfactor.IP.Engine.FactionExtensions.GetDescriptiveFactionNameIncludingPilotName(faction, (shortName & 1)); // tail call
            L_1EDC47C:
            x22 = "an unknown vessel" /* string literal */;
            L_1EDC488:
            return x22;
            L_1EDC4A4:
            if ((shortName & 1) == 0) {
                x0 = faction;
                x1 = 0;
                x21 = "vessels belonging to the faction \"" /* string literal */;
                goto L_1EDC4C4;
            }
            t12 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(faction);
            x0 = t12;
            x21 = "vessels belonging to the faction \"" /* string literal */;
            goto L_1EDC4C8;
            L_1EDC4C4:
            t13 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x0);
            x0 = t13;
            L_1EDC4C8:
            return System.String.Concat(x21, x0, MEM64(x24)); // tail call
            L_1EDC4F0:
            t14 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x0);
            x0 = t14;
            L_1EDC4F4:
            return System.String.Concat(x22, x21, x0, MEM64(x24)); // tail call
            L_1EDC520:
            if ((shortName & 1) == 0) {
                x0 = x23;
                x1 = 0;
                goto L_1EDC534;
            }
            t15 = Pixelfactor.IP.Engine.Person.get_ShortNameWithShortRank(x23);
            x0 = t15;
            goto L_1EDC538;
            L_1EDC534:
            t16 = Pixelfactor.IP.Engine.Person.get_FullNameWithFullRank(x0);
            x0 = t16;
            L_1EDC538:
            x23 = x0;
            goto L_1EDC360;
            L_1EDC540:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDB810 Offset: 0x1EDB810
        private PlayerActiveMessage CreatePropertyUnderAttackEventMessage(Unit unit, Sector sector, Unit attackingUnit, Faction attackingFaction)
        {
            if ((*(0x3B0A8F8) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x2 = sector;
                x20 = this;
                x22 = sector;
                x23 = attackingFaction;
                x24 = attackingUnit;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x3 = attackingUnit;
                x4 = attackingFaction;
                goto L_1EDB8F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT(" under attack" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Owned " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector by " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\" is under attack in the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Your " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" \"" /* string literal */);
            *(0x3B0A8F8) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDB8F0:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = &slot(" under attack" /* string literal */);
                x25 = &slot("Owned " /* string literal */);
                goto L_1EDB910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = &slot(" under attack" /* string literal */);
            x25 = &slot("Owned " /* string literal */);
            L_1EDB910:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 1);
            t2 = System.String.Concat(MEM64(x25), t1, MEM64(x21));
            if (sector == 0) {
                x0 = t2;
                goto L_1EDBCF8;
            }
            t3 = Pixelfactor.IP.Engine.Sector.get_IsActive(sector);
            if ((t3 & 1) != 0) {
                x0 = t3;
                x21 = t2;
                x25 = &slot(typeof(string[]));
                goto L_1EDB984;
            }
            t4 = System.String.Concat(t2, " in " /* string literal */, MEM64(sector + 0xB0), " sector" /* string literal */);
            x0 = t4;
            x21 = t4;
            x25 = &slot(typeof(string[]));
            L_1EDB984:
            t5 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetForeignUnitDescription(x0, attackingUnit, attackingFaction, 0);
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            if (x0 == 0) goto L_1EDBCF8;
            if ("Your " /* string literal */ == 0) {
                x1 = "Your " /* string literal */;
                x23 = x0;
                x24 = t5;
                goto L_1EDB9E4;
            }
            il2cpp_helper_0xB0EA84("Your " /* string literal */);
            if (x0 == 0) goto L_1EDBCEC;
            x1 = "Your " /* string literal */;
            x23 = x0;
            x24 = t5;
            x8 = "Your " /* string literal */;
            goto L_1EDB9E8;
            L_1EDB9E4:
            x8 = 0;
            L_1EDB9E8:
            if (MEM32(x23 + 0x18) == 0) goto L_1EDBCE8;
            MEM64(x23 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x1);
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController) + 0xE0) != 0) goto L_1EDBA14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            L_1EDBA14:
            t6 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetContextString(unit);
            if (t6 == 0) {
                x0 = t6;
                x25 = t6;
                goto L_1EDBA38;
            }
            il2cpp_helper_0xB0EA84(t6);
            if (x0 == 0) goto L_1EDBCEC;
            x25 = t6;
            L_1EDBA38:
            if (MEM32(x23 + 0x18) <= 1) goto L_1EDBCE8;
            MEM64(x23 + 0x28) = x25;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x25);
            if (" \"" /* string literal */ == 0) {
                x1 = " \"" /* string literal */;
                goto L_1EDBA88;
            }
            il2cpp_helper_0xB0EA84(" \"" /* string literal */);
            if (x0 == 0) goto L_1EDBCEC;
            x1 = " \"" /* string literal */;
            x8 = " \"" /* string literal */;
            goto L_1EDBA8C;
            L_1EDBA88:
            x8 = 0;
            L_1EDBA8C:
            if (MEM32(x23 + 0x18) <= 2) goto L_1EDBCE8;
            MEM64(x23 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1EDBAB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1EDBAB4:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            if (t7 == 0) {
                x0 = t7;
                x25 = t7;
                goto L_1EDBAE0;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_1EDBCEC;
            x25 = t7;
            L_1EDBAE0:
            if (MEM32(x23 + 0x18) <= 3) goto L_1EDBCE8;
            MEM64(x23 + 0x38) = x25;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x25);
            if ("\" is under attack in the " /* string literal */ == 0) {
                x1 = "\" is under attack in the " /* string literal */;
                goto L_1EDBB30;
            }
            il2cpp_helper_0xB0EA84("\" is under attack in the " /* string literal */);
            if (x0 == 0) goto L_1EDBCEC;
            x1 = "\" is under attack in the " /* string literal */;
            x8 = "\" is under attack in the " /* string literal */;
            goto L_1EDBB34;
            L_1EDBB30:
            x8 = 0;
            L_1EDBB34:
            if (MEM32(x23 + 0x18) <= 4) goto L_1EDBCE8;
            MEM64(x23 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x1);
            if (MEM64(sector + 0xB0) == 0) {
                x22 = MEM64(sector + 0xB0);
                goto L_1EDBB68;
            }
            il2cpp_helper_0xB0EA84(MEM64(sector + 0xB0));
            if (x0 == 0) goto L_1EDBCEC;
            x22 = MEM64(sector + 0xB0);
            L_1EDBB68:
            if (MEM32(x23 + 0x18) <= 5) goto L_1EDBCE8;
            MEM64(x23 + 0x48) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x48), x22);
            if (" sector by " /* string literal */ == 0) {
                x1 = " sector by " /* string literal */;
                goto L_1EDBBB8;
            }
            il2cpp_helper_0xB0EA84(" sector by " /* string literal */);
            if (x0 == 0) goto L_1EDBCEC;
            x1 = " sector by " /* string literal */;
            x8 = " sector by " /* string literal */;
            goto L_1EDBBBC;
            L_1EDBBB8:
            x8 = 0;
            L_1EDBBBC:
            if (MEM32(x23 + 0x18) <= 6) goto L_1EDBCE8;
            MEM64(x23 + 0x50) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x50), x1);
            if (x24 == 0) goto L_1EDBBEC;
            il2cpp_helper_0xB0EA84(x24);
            if (x0 == 0) goto L_1EDBCEC;
            L_1EDBBEC:
            if (MEM32(x23 + 0x18) <= 7) goto L_1EDBCE8;
            MEM64(x23 + 0x58) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x58), x24);
            if ("." /* string literal */ == 0) {
                x1 = "." /* string literal */;
                goto L_1EDBC3C;
            }
            il2cpp_helper_0xB0EA84("." /* string literal */);
            if (x0 == 0) goto L_1EDBCEC;
            x1 = "." /* string literal */;
            x8 = "." /* string literal */;
            goto L_1EDBC40;
            L_1EDBC3C:
            x8 = 0;
            L_1EDBC40:
            if (MEM32(x23 + 0x18) <= 8) goto L_1EDBCE8;
            MEM64(x23 + 0x60) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x60), x1);
            t8 = System.String.Concat(x23);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EDBCF8;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x30) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t8);
            MEM64(x0 + 0x60) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), x21);
            MEM64(x0 + 0x20) = this.DefaultFromText;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this.DefaultFromText);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x0, unit);
            return x0;
            L_1EDBCE8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EDBCEC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1EDBCF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDC544 Offset: 0x1EDC544
        private static string GetContextString(Unit unit)
        {
            if ((*(0x3B0A8F9) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1EDC594;
            }
            IL2CPP_RUNTIME_CLASS_INIT("ship" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("station" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("property" /* string literal */);
            *(0x3B0A8F9) = 1;
            L_1EDC594:
            if (unit == 0) goto L_1EDC5D8;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if ((t1 - 1) > 3) goto L_1EDC5C0;
            x8 = MEM64(0x371d258[(t1 - 1)]);
            goto L_1EDC5C8;
            L_1EDC5C0:
            x8 = &slot("property" /* string literal */);
            L_1EDC5C8:
            return MEM64(x8);
            L_1EDC5D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDC834 Offset: 0x1EDC834
        public static PlayerActiveMessage CreatePlayerFleetInvalidOrderMessage(ActiveFleetOrder order, string messageFromOrder)
        {
            if ((*(0x3B0A8FA) & 1) != 0) {
                x19 = order;
                x20 = messageFromOrder;
                x22 = &slot(typeof(string));
                goto L_1EDC8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT(" cancelled order: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" could not complete the order" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" - " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            *(0x3B0A8FA) = 1;
            x22 = &slot(typeof(string));
            L_1EDC8E0:
            t1 = System.String.IsNullOrWhiteSpace(messageFromOrder);
            if ((t1 & 1) != 0) {
                x0 = t1;
                x21 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_1EDC918;
            }
            t2 = System.String.Concat(" - " /* string literal */, messageFromOrder);
            x0 = t2;
            x21 = t2;
            L_1EDC918:
            if (order == 0) goto L_1EDCC0C;
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController) + 0xE0) != 0) {
                x20 = MEM64(order + 0x38);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_1EDC940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            x20 = MEM64(order + 0x38);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1EDC940:
            t3 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFleetName(x20);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EDCC0C;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            t4 = Pixelfactor.IP.Engine.Core.FleetExtensions.GetLeaderPilot(MEM64(order + 0x38));
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = x0;
                x22 = t3;
                x23 = t4;
                x24 = &slot(typeof(string[]));
                x25 = &slot(" cancelled order: " /* string literal */);
                goto L_1EDC9A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = x0;
            x22 = t3;
            x23 = t4;
            x24 = &slot(typeof(string[]));
            x25 = &slot(" cancelled order: " /* string literal */);
            L_1EDC9A4:
            t5 = Pixelfactor.IP.UnitNamer.GetPilotNameShipAndFleet(x23);
            MEM64(x20 + 0x20) = t5;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), t5);
            t6 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerToTextFromFactionNpc();
            MEM64(x20 + 0x90) = t6;
            IL2CPP_WRITE_BARRIER((x20 + 0x90), t6);
            t7 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFleetOrderDescription(order);
            t8 = System.String.Concat(x22, MEM64(x25), t7);
            MEM64(x20 + 0x60) = t8;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t8);
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            t9 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerAddressText();
            if (x0 == 0) {
                x0 = t9;
                goto L_1EDCC0C;
            }
            if (t9 == 0) {
                x0 = t9;
                x22 = x0;
                x23 = t9;
                goto L_1EDCA34;
            }
            il2cpp_helper_0xB0EA84(t9);
            if (x0 == 0) goto L_1EDCC10;
            x22 = x0;
            x23 = t9;
            L_1EDCA34:
            if (MEM32(x22 + 0x18) == 0) goto L_1EDCC08;
            MEM64(x22 + 0x20) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x23);
            if (", " /* string literal */ == 0) {
                x1 = ", " /* string literal */;
                goto L_1EDCA80;
            }
            il2cpp_helper_0xB0EA84(", " /* string literal */);
            if (x0 == 0) goto L_1EDCC10;
            x1 = ", " /* string literal */;
            x8 = ", " /* string literal */;
            goto L_1EDCA84;
            L_1EDCA80:
            x8 = 0;
            L_1EDCA84:
            if (MEM32(x22 + 0x18) <= 1) goto L_1EDCC08;
            MEM64(x22 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), x1);
            t10 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFleet_I_Or_We(MEM64(order + 0x38), 0);
            if (t10 == 0) {
                x0 = t10;
                x23 = t10;
                goto L_1EDCAC4;
            }
            il2cpp_helper_0xB0EA84(t10);
            if (x0 == 0) goto L_1EDCC10;
            x23 = t10;
            L_1EDCAC4:
            if (MEM32(x22 + 0x18) <= 2) goto L_1EDCC08;
            MEM64(x22 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x23);
            if (" could not complete the order" /* string literal */ == 0) {
                x1 = " could not complete the order" /* string literal */;
                goto L_1EDCB14;
            }
            il2cpp_helper_0xB0EA84(" could not complete the order" /* string literal */);
            if (x0 == 0) goto L_1EDCC10;
            x1 = " could not complete the order" /* string literal */;
            x8 = " could not complete the order" /* string literal */;
            goto L_1EDCB18;
            L_1EDCB14:
            x8 = 0;
            L_1EDCB18:
            if (MEM32(x22 + 0x18) <= 3) goto L_1EDCC08;
            MEM64(x22 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x22 + 0x38), x1);
            if (x21 == 0) goto L_1EDCB48;
            il2cpp_helper_0xB0EA84(x21);
            if (x0 == 0) goto L_1EDCC10;
            L_1EDCB48:
            if (MEM32(x22 + 0x18) <= 4) goto L_1EDCC08;
            MEM64(x22 + 0x40) = x21;
            IL2CPP_WRITE_BARRIER((x22 + 0x40), x21);
            if ("." /* string literal */ == 0) {
                x1 = "." /* string literal */;
                goto L_1EDCB98;
            }
            il2cpp_helper_0xB0EA84("." /* string literal */);
            if (x0 == 0) goto L_1EDCC10;
            x1 = "." /* string literal */;
            x8 = "." /* string literal */;
            goto L_1EDCB9C;
            L_1EDCB98:
            x8 = 0;
            L_1EDCB9C:
            if (MEM32(x22 + 0x18) <= 5) goto L_1EDCC08;
            MEM64(x22 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x22 + 0x48), x1);
            t11 = System.String.Concat(x22);
            MEM64(x20 + 0x30) = t11;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), t11);
            if (MEM64(order + 0x38) == 0) {
                x0 = MEM64(order + 0x38);
                goto L_1EDCC0C;
            }
            t12 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(MEM64(order + 0x38));
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSenderUnitAndPosition(x20, t12);
            return x20;
            L_1EDCC08:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EDCC0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDCC10:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EDCC7C Offset: 0x1EDCC7C
        private static string GetPlayerToTextFromFactionNpc()
        {
            if ((*(0x3B0A8FB) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
                goto L_1EDCCB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT(", #player#" /* string literal */);
            *(0x3B0A8FB) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            L_1EDCCB8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x19 = &slot(", #player#" /* string literal */);
                goto L_1EDCCD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = &slot(", #player#" /* string literal */);
            L_1EDCCD0:
            Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerAddressText();
            return System.String.Concat(x0, MEM64(x19)); // tail call
        }

        // RVA: 0x1EDCC1C Offset: 0x1EDCC1C
        private static string GetFleetName(Fleet fleet)
        {
            if ((*(0x3B0A8FC) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                goto L_1EDCC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Fleet" /* string literal */);
            *(0x3B0A8FC) = 1;
            L_1EDCC48:
            if (fleet == 0) goto L_1EDCC78;
            t1 = System.String.IsNullOrEmpty(MEM64(fleet + 0x88));
            return MEM64(((t1 & 1) != 0 ? &slot("Fleet" /* string literal */) : (fleet + 0x88)));
            L_1EDCC78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDCD6C Offset: 0x1EDCD6C
        private static string GetPlayerAddressText()
        {
            if ((*(0x3B0A8FD) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EDCDA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A8FD) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EDCDA8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EDCDB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EDCDB8:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1EDCDD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1EDCDD8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EDCDEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EDCDEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EDCEE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1EDCEE8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) goto L_1EDCEE8;
            t1 = System.String.IsNullOrWhiteSpace(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x18));
            if ((t1 & 1) == 0) goto L_1EDCE78;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EDCE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EDCE30:
            if (*(0x3B07B16) != 0) goto L_1EDCE50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EDCE50:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EDCE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EDCE64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EDCEE8;
            x8 = (MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x50);
            goto L_1EDCED8;
            L_1EDCE78:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EDCE88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EDCE88:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1EDCEA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_1EDCEA4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EDCEB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EDCEB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EDCEE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1EDCEE8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) goto L_1EDCEE8;
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) + 0x18);
            L_1EDCED8:
            return MEM64(x8);
            L_1EDCEE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDCEEC Offset: 0x1EDCEEC
        private static string GetFleet_I_Or_We(Fleet fleet, bool titleCase)
        {
            if ((*(0x3B0A8FE) & 1) != 0) {
                x0 = fleet;
                x1 = titleCase;
                x19 = titleCase;
                x20 = fleet;
                goto L_1EDCF38;
            }
            IL2CPP_RUNTIME_CLASS_INIT("we" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("I" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("We" /* string literal */);
            *(0x3B0A8FE) = 1;
            L_1EDCF38:
            if (fleet == 0) goto L_1EDCF84;
            t1 = Pixelfactor.IP.Engine.Fleet.get_PilotCount(fleet);
            return MEM64((t1 > 1 ? ((titleCase & 1) != 0 ? &slot("We" /* string literal */) : &slot("we" /* string literal */)) : &slot("I" /* string literal */)));
            L_1EDCF84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDCF88 Offset: 0x1EDCF88
        private static string GetFaction_I_Or_We(Faction faction, bool titleCase)
        {
            if ((*(0x3B0A8FF) & 1) != 0) {
                x1 = titleCase;
                x19 = titleCase;
                x20 = faction;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EDCFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("we" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("I" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("We" /* string literal */);
            *(0x3B0A8FF) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EDCFE8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EDCFF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EDCFF8:
            t1 = UnityEngine.Object.op_Equality(faction, 0);
            if ((t1 & 1) != 0) goto L_1EDD02C;
            if (faction == 0) {
                x0 = t1;
                goto L_1EDD058;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(faction);
            if ((t2 & 1) == 0) goto L_1EDD02C;
            x8 = &slot("I" /* string literal */);
            goto L_1EDD044;
            L_1EDD02C:
            x8 = ((titleCase & 1) != 0 ? &slot("We" /* string literal */) : &slot("we" /* string literal */));
            L_1EDD044:
            return MEM64(x8);
            L_1EDD058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDD05C Offset: 0x1EDD05C
        private static string GetFleet_Weve_Or_Ive(Fleet fleet, bool titleCase)
        {
            if ((*(0x3B0A900) & 1) != 0) {
                x0 = fleet;
                x1 = titleCase;
                x19 = titleCase;
                x20 = fleet;
                goto L_1EDD0A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("We've" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("we've" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("I've" /* string literal */);
            *(0x3B0A900) = 1;
            L_1EDD0A8:
            if (fleet == 0) goto L_1EDD0F4;
            t1 = Pixelfactor.IP.Engine.Fleet.get_PilotCount(fleet);
            return MEM64((t1 > 1 ? ((titleCase & 1) != 0 ? &slot("We've" /* string literal */) : &slot("we've" /* string literal */)) : &slot("I've" /* string literal */)));
            L_1EDD0F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDCCE8 Offset: 0x1EDCCE8
        private static string GetFleetOrderDescription(ActiveFleetOrder order)
        {
            if ((*(0x3B0A901) & 1) != 0) {
                x0 = order;
                x19 = order;
                goto L_1EDCD14;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            *(0x3B0A901) = 1;
            L_1EDCD14:
            if (order == 0) goto L_1EDCD68;
            if (MEM64(order + 0x38) == 0) goto L_1EDCD68;
            if (MEM64(order + 0x40) == 0) {
                x0 = MEM64(order + 0x40);
                goto L_1EDCD68;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(order + 0x40)) + 0x1B8))(MEM64(order + 0x40), MEM64(MEM64(order + 0x38) + 0x148), 0, MEM64(MEM64(MEM64(order + 0x40)) + 0x1C0), x4, x5, x6, x7);
            t2 = System.String.IsNullOrWhiteSpace(t1);
            return ((t2 & 1) != 0 ? "Unknown" /* string literal */ : t1);
            L_1EDCD68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDD0F8 Offset: 0x1EDD0F8
        public static PlayerActiveMessage CreatePlayerFleetCompletedOrderMessage(ActiveFleetOrder order)
        {
            if ((*(0x3B0A902) & 1) != 0) {
                x0 = order;
                x19 = order;
                goto L_1EDD168;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT(" completed order: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" have completed the order and await further instruction." /* string literal */);
            *(0x3B0A902) = 1;
            L_1EDD168:
            if (order == 0) goto L_1EDD2D0;
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController) + 0xE0) != 0) {
                x20 = MEM64(order + 0x38);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_1EDD190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            x20 = MEM64(order + 0x38);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1EDD190:
            t1 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFleetName(x20);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EDD2D0;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            t2 = Pixelfactor.IP.Engine.Core.FleetExtensions.GetLeaderPilot(MEM64(order + 0x38));
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = x0;
                x21 = t1;
                x22 = t2;
                x23 = &slot(", " /* string literal */);
                x24 = &slot(" have completed the order and await further instruction." /* string literal */);
                x25 = &slot(" completed order: " /* string literal */);
                goto L_1EDD1FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = x0;
            x21 = t1;
            x22 = t2;
            x23 = &slot(", " /* string literal */);
            x24 = &slot(" have completed the order and await further instruction." /* string literal */);
            x25 = &slot(" completed order: " /* string literal */);
            L_1EDD1FC:
            t3 = Pixelfactor.IP.UnitNamer.GetPilotNameShipAndFleet(x22);
            MEM64(x20 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), t3);
            t4 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerToTextFromFactionNpc();
            MEM64(x20 + 0x90) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x90), t4);
            t5 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFleetOrderDescription(order);
            t6 = System.String.Concat(x21, MEM64(x25), t5);
            MEM64(x20 + 0x60) = t6;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t6);
            t7 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerAddressText();
            t8 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFleet_I_Or_We(MEM64(order + 0x38), 0);
            t9 = System.String.Concat(t7, MEM64(x23), t8, MEM64(x24));
            MEM64(x20 + 0x30) = t9;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), t9);
            if (MEM64(order + 0x38) == 0) {
                x0 = MEM64(order + 0x38);
                goto L_1EDD2D0;
            }
            t10 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(MEM64(order + 0x38));
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSenderUnitAndPosition(x20, t10);
            return x20;
            L_1EDD2D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDD2D4 Offset: 0x1EDD2D4
        public void OnPlayerSatelliteScannedNewHostile(Unit scanner, Unit scanned)
        {
            if ((*(0x3B0A903) & 1) != 0) {
                x1 = scanner;
                x19 = this;
                x2 = scanned;
                x20 = scanned;
                x21 = scanner;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EDD330;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A903) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EDD330:
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EDD344;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EDD344:
            if (*(0x3B067FB) != 0) goto L_1EDD364;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EDD364:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EDD378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EDD378:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EDD4C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1EDD4C8;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_TimeSinceInitialization(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 <= this.CooldownTimeBeforeHostileNotifactions) goto L_1EDD4B4;
            if (scanned == 0) goto L_1EDD4C8;
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(scanned);
            if (t2 != 1) goto L_1EDD4B4;
            if (scanner == 0) {
                x0 = t2;
                goto L_1EDD4C8;
            }
            if (this.lastTimeSatellitePickedUpHostile == 0) {
                x0 = this.lastTimeSatellitePickedUpHostile;
                goto L_1EDD4C8;
            }
            t3 = System.Collections.Generic.Dictionary<int, float>.TryGetValue(this.lastTimeSatellitePickedUpHostile, MEM32(scanner + 0xD8), (sp + 12));
            if ((t3 & 1) == 0) {
                x22 = &slot(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
                goto L_1EDD3FC;
            }
            t4 = UnityEngine.Time.get_time();
            if (t4 <= (local_c + this.TimeBetweenSatelliteNotifications)) goto L_1EDD4B4;
            x22 = &slot(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
            L_1EDD3FC:
            if (this.lastTimeHostileUnitDetected == 0) {
                x0 = this.lastTimeHostileUnitDetected;
                goto L_1EDD4C8;
            }
            t5 = System.Collections.Generic.Dictionary<int, float>.TryGetValue(this.lastTimeHostileUnitDetected, MEM32(scanned + 0xD8), (sp + 8));
            if ((t5 & 1) == 0) goto L_1EDD434;
            t6 = UnityEngine.Time.get_time();
            if (t6 <= (0 + this.TimeBetweenHostileTargetNotifications)) goto L_1EDD4B4;
            L_1EDD434:
            UnityEngine.Time.get_time();
            if (this.lastTimeSatellitePickedUpHostile == 0) goto L_1EDD4C8;
            System.Collections.Generic.Dictionary<int, float>.set_Item(this.lastTimeSatellitePickedUpHostile, MEM32(scanner + 0xD8), methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            UnityEngine.Time.get_time();
            if (this.lastTimeHostileUnitDetected == 0) goto L_1EDD4C8;
            System.Collections.Generic.Dictionary<int, float>.set_Item(this.lastTimeHostileUnitDetected, MEM32(scanned + 0xD8), methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            t7 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.CreatePlayerSatelliteScannedNewHostileMessage(x0, scanner, scanned);
            if (this.engine == 0) {
                x0 = t7;
                x1 = t7;
                goto L_1EDD4CC;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t7;
                goto L_1EDD4D0;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t7, 1, 0);
            L_1EDD4B4:
            return;
            L_1EDD4C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDD4CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDD4D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EDD4DC;
            L_1EDD4DC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EDD540;
            }
            t8 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t8;
                goto L_1EDD518;
            }
            __cxa_end_catch(x0);
            goto L_1EDD4B4;
            L_1EDD518:
            t9 = __cxa_allocate_exception(8);
            MEM64(t9) = MEM64(x19);
            t10 = __cxa_throw(t9);
            __cxa_end_catch(t10);
            x19 = t10;
            L_1EDD540:
            t11 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t11);
        }

        // RVA: 0x1EDD844 Offset: 0x1EDD844
        public void OnPlayerFleetScannedNewHostile(Unit scanner, Unit scanned)
        {
            if ((*(0x3B0A904) & 1) != 0) {
                x1 = scanner;
                x19 = this;
                x2 = scanned;
                x20 = scanned;
                x21 = scanner;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1EDD8AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A904) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDD8AC:
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EDD8C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EDD8C0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(scanned);
            if ((t1 & 1) == 0) goto L_1EDDA44;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EDD8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EDD8E8:
            if (*(0x3B067FB) != 0) goto L_1EDD908;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EDD908:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EDD91C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EDD91C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EDDA58;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1EDDA58;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_TimeSinceInitialization(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t2 <= this.CooldownTimeBeforeHostileNotifactions) goto L_1EDDA44;
            if (scanner == 0) goto L_1EDDA58;
            if (this.lastTimePlayerFleetSentNotifications == 0) {
                x0 = this.lastTimePlayerFleetSentNotifications;
                goto L_1EDDA58;
            }
            t3 = System.Collections.Generic.Dictionary<int, float>.TryGetValue(this.lastTimePlayerFleetSentNotifications, MEM32(scanner + 0xD8), (sp + 12));
            if ((t3 & 1) == 0) {
                x0 = t3;
                x22 = &slot(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
                goto L_1EDD988;
            }
            t4 = UnityEngine.Time.get_time();
            if (t4 <= (local_c + this.TimeBetweenPlayerFleetNotifications)) goto L_1EDDA44;
            x22 = &slot(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
            L_1EDD988:
            if (scanned == 0) goto L_1EDDA58;
            if (this.lastTimeHostileUnitDetected == 0) {
                x0 = this.lastTimeHostileUnitDetected;
                goto L_1EDDA58;
            }
            t5 = System.Collections.Generic.Dictionary<int, float>.TryGetValue(this.lastTimeHostileUnitDetected, MEM32(scanned + 0xD8), (sp + 8));
            if ((t5 & 1) == 0) goto L_1EDD9C4;
            t6 = UnityEngine.Time.get_time();
            if (t6 <= (0 + this.TimeBetweenHostileTargetNotifications)) goto L_1EDDA44;
            L_1EDD9C4:
            UnityEngine.Time.get_time();
            if (this.lastTimePlayerFleetSentNotifications == 0) goto L_1EDDA58;
            System.Collections.Generic.Dictionary<int, float>.set_Item(this.lastTimePlayerFleetSentNotifications, MEM32(scanner + 0xD8), methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            UnityEngine.Time.get_time();
            if (this.lastTimeHostileUnitDetected == 0) goto L_1EDDA58;
            System.Collections.Generic.Dictionary<int, float>.set_Item(this.lastTimeHostileUnitDetected, MEM32(scanned + 0xD8), methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            t7 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.CreatePlayerFleetScannedNewHostileMessage(x0, scanner, scanned);
            if (this.engine == 0) {
                x0 = t7;
                x1 = t7;
                goto L_1EDDA5C;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t7;
                goto L_1EDDA60;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t7, 1, 0);
            L_1EDDA44:
            return;
            L_1EDDA58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDDA5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDDA60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EDDA6C;
            L_1EDDA6C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EDDAD0;
            }
            t8 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t8;
                goto L_1EDDAA8;
            }
            __cxa_end_catch(x0);
            goto L_1EDDA44;
            L_1EDDAA8:
            t9 = __cxa_allocate_exception(8);
            MEM64(t9) = MEM64(x19);
            t10 = __cxa_throw(t9);
            __cxa_end_catch(t10);
            x19 = t10;
            L_1EDDAD0:
            t11 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t11);
        }

        // RVA: 0x1EDE0A8 Offset: 0x1EDE0A8
        public void OnPlayerFleetScannedAbandonedShipOrStation(Unit scanner, Unit scanned)
        {
            if ((*(0x3B0A905) & 1) != 0) {
                x0 = this;
                x1 = scanner;
                x19 = this;
                x2 = scanned;
                x20 = scanned;
                x21 = scanner;
                goto L_1EDE0F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            *(0x3B0A905) = 1;
            L_1EDE0F0:
            local_c = 0;
            if (scanner == 0) goto L_1EDE1A8;
            if (this.lastTimePlayerFleetSentNotifications == 0) {
                x0 = this.lastTimePlayerFleetSentNotifications;
                goto L_1EDE1A8;
            }
            t1 = System.Collections.Generic.Dictionary<int, float>.TryGetValue(this.lastTimePlayerFleetSentNotifications, MEM32(scanner + 0xD8), (sp + 12));
            if ((t1 & 1) == 0) goto L_1EDE138;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= (0 + this.TimeBetweenPlayerFleetNotifications)) goto L_1EDE194;
            L_1EDE138:
            UnityEngine.Time.get_time();
            if (this.lastTimePlayerFleetSentNotifications == 0) goto L_1EDE1A8;
            System.Collections.Generic.Dictionary<int, float>.set_Item(this.lastTimePlayerFleetSentNotifications, MEM32(scanner + 0xD8), methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            t3 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.CreatePlayerFleetScannedAbandonedShipStationMessage(x0, scanner, scanned);
            if (this.engine == 0) {
                x0 = t3;
                x1 = t3;
                goto L_1EDE1AC;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t3;
                goto L_1EDE1B0;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t3, 1, 0);
            L_1EDE194:
            return;
            L_1EDE1A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDE1AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDE1B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EDE1BC;
            L_1EDE1BC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EDE220;
            }
            t4 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t4;
                goto L_1EDE1F8;
            }
            __cxa_end_catch(x0);
            goto L_1EDE194;
            L_1EDE1F8:
            t5 = __cxa_allocate_exception(8);
            MEM64(t5) = MEM64(x19);
            t6 = __cxa_throw(t5);
            __cxa_end_catch(t6);
            x19 = t6;
            L_1EDE220:
            t7 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t7);
        }

        // RVA: 0x1EDE884 Offset: 0x1EDE884
        public void OnPlayerFleetScannedAbandonedCargo(Unit scanner, Unit scanned)
        {
            if ((*(0x3B0A906) & 1) != 0) {
                x0 = this;
                x1 = scanner;
                x19 = this;
                x2 = scanned;
                x20 = scanned;
                x21 = scanner;
                goto L_1EDE8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            *(0x3B0A906) = 1;
            L_1EDE8CC:
            local_c = 0;
            if (scanner == 0) goto L_1EDE984;
            if (this.lastTimePlayerFleetSentNotifications == 0) {
                x0 = this.lastTimePlayerFleetSentNotifications;
                goto L_1EDE984;
            }
            t1 = System.Collections.Generic.Dictionary<int, float>.TryGetValue(this.lastTimePlayerFleetSentNotifications, MEM32(scanner + 0xD8), (sp + 12));
            if ((t1 & 1) == 0) goto L_1EDE914;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= (0 + this.TimeBetweenPlayerFleetNotifications)) goto L_1EDE970;
            L_1EDE914:
            UnityEngine.Time.get_time();
            if (this.lastTimePlayerFleetSentNotifications == 0) goto L_1EDE984;
            System.Collections.Generic.Dictionary<int, float>.set_Item(this.lastTimePlayerFleetSentNotifications, MEM32(scanner + 0xD8), methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            t3 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.CreatePlayerFleetScannedAbandonedCargoMessage(x0, scanner, scanned);
            if (this.engine == 0) {
                x0 = t3;
                x1 = t3;
                goto L_1EDE988;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t3;
                goto L_1EDE98C;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t3, 1, 0);
            L_1EDE970:
            return;
            L_1EDE984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDE988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDE98C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EDE998;
            L_1EDE998:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EDE9FC;
            }
            t4 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t4;
                goto L_1EDE9D4;
            }
            __cxa_end_catch(x0);
            goto L_1EDE970;
            L_1EDE9D4:
            t5 = __cxa_allocate_exception(8);
            MEM64(t5) = MEM64(x19);
            t6 = __cxa_throw(t5);
            __cxa_end_catch(t6);
            x19 = t6;
            L_1EDE9FC:
            t7 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t7);
        }

        // RVA: 0x1EDD54C Offset: 0x1EDD54C
        private PlayerActiveMessage CreatePlayerSatelliteScannedNewHostileMessage(Unit scanner, Unit scanned)
        {
            if ((*(0x3B0A907) & 1) != 0) {
                x1 = scanner;
                x19 = scanner;
                x2 = scanned;
                x20 = scanned;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_1EDD5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Hostile ship was detected." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" detected hostile " /* string literal */);
            *(0x3B0A907) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1EDD5D4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EDD834;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = x0;
                x22 = &slot(typeof(string[]));
                x23 = &slot("#player#" /* string literal */);
                goto L_1EDD614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = x0;
            x22 = &slot(typeof(string[]));
            x23 = &slot("#player#" /* string literal */);
            L_1EDD614:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(scanner, 0);
            MEM64(x21 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t1);
            MEM64(x21 + 0x90) = MEM64(x23);
            IL2CPP_WRITE_BARRIER((x21 + 0x90), MEM64(x23));
            il2cpp_helper_0xB0E9F0(MEM64(x22));
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(scanner, 1);
            if (x0 == 0) {
                x0 = t2;
                goto L_1EDD834;
            }
            if (t2 == 0) {
                x0 = t2;
                x22 = x0;
                x23 = t2;
                goto L_1EDD684;
            }
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_1EDD838;
            x22 = x0;
            x23 = t2;
            L_1EDD684:
            if (MEM32(x22 + 0x18) == 0) goto L_1EDD830;
            MEM64(x22 + 0x20) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x23);
            if (" detected hostile " /* string literal */ == 0) {
                x1 = " detected hostile " /* string literal */;
                goto L_1EDD6D0;
            }
            il2cpp_helper_0xB0EA84(" detected hostile " /* string literal */);
            if (x0 == 0) goto L_1EDD838;
            x1 = " detected hostile " /* string literal */;
            x8 = " detected hostile " /* string literal */;
            goto L_1EDD6D4;
            L_1EDD6D0:
            x8 = 0;
            L_1EDD6D4:
            if (MEM32(x22 + 0x18) <= 1) goto L_1EDD830;
            MEM64(x22 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), x1);
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameAndFactionShortName(scanned);
            if (t3 == 0) {
                x0 = t3;
                x23 = t3;
                goto L_1EDD714;
            }
            il2cpp_helper_0xB0EA84(t3);
            if (x0 == 0) goto L_1EDD838;
            x23 = t3;
            L_1EDD714:
            if (MEM32(x22 + 0x18) <= 2) goto L_1EDD830;
            MEM64(x22 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x23);
            if (" in " /* string literal */ == 0) {
                x1 = " in " /* string literal */;
                goto L_1EDD764;
            }
            il2cpp_helper_0xB0EA84(" in " /* string literal */);
            if (x0 == 0) goto L_1EDD838;
            x1 = " in " /* string literal */;
            x8 = " in " /* string literal */;
            goto L_1EDD768;
            L_1EDD764:
            x8 = 0;
            L_1EDD768:
            if (MEM32(x22 + 0x18) <= 3) goto L_1EDD830;
            MEM64(x22 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x22 + 0x38), x1);
            if (scanner == 0) goto L_1EDD834;
            if (MEM64(scanner + 0x20) == 0) goto L_1EDD834;
            if (MEM64(MEM64(scanner + 0x20) + 0xB0) == 0) {
                x23 = MEM64(MEM64(scanner + 0x20) + 0xB0);
                goto L_1EDD7A8;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(scanner + 0x20) + 0xB0));
            if (x0 == 0) goto L_1EDD838;
            x23 = MEM64(MEM64(scanner + 0x20) + 0xB0);
            L_1EDD7A8:
            if (MEM32(x22 + 0x18) <= 4) goto L_1EDD830;
            MEM64(x22 + 0x40) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x40), x23);
            t4 = System.String.Concat(x22);
            MEM64(x21 + 0x60) = t4;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t4);
            MEM64(x21 + 0x30) = "Hostile ship was detected." /* string literal */;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), "Hostile ship was detected." /* string literal */);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x21, scanned);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSenderUnitAndPosition(x21, scanner);
            return x21;
            L_1EDD830:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EDD834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDD838:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EDDADC Offset: 0x1EDDADC
        private PlayerActiveMessage CreatePlayerFleetScannedNewHostileMessage(Unit scanner, Unit scanned)
        {
            if ((*(0x3B0A908) & 1) != 0) {
                x1 = scanner;
                x19 = scanner;
                x2 = scanned;
                x20 = scanned;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1EDDBB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT("ship" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("station" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" detected a new hostile " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" detected hostile " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            *(0x3B0A908) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDDBB4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1EDDBC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1EDDBC4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(scanner);
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(scanner);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EDE098;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(t1 + 0x168);
                x23 = t1;
                x24 = t2;
                goto L_1EDDC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(t1 + 0x168);
            x23 = t1;
            x24 = t2;
            L_1EDDC04:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EDDC24;
            }
            if (MEM64(x23 + 0x168) == 0) {
                x0 = t3;
                goto L_1EDE098;
            }
            x0 = t3;
            x24 = MEM64(MEM64(x23 + 0x168) + 0x58);
            L_1EDDC24:
            if (scanned == 0) goto L_1EDE098;
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(scanned);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EDE098;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = x0;
                x22 = MEM64((t4 == 1 ? &slot("ship" /* string literal */) : &slot("station" /* string literal */)));
                x25 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
                goto L_1EDDC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = x0;
            x22 = MEM64((t4 == 1 ? &slot("ship" /* string literal */) : &slot("station" /* string literal */)));
            x25 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            L_1EDDC90:
            t5 = Pixelfactor.IP.UnitNamer.GetPilotNameShipAndFleet(x24);
            MEM64(x21 + 0x20) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t5);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x27 = &slot(typeof(string[]));
                goto L_1EDDCC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x27 = &slot(typeof(string[]));
            L_1EDDCC4:
            t6 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerToTextFromFactionNpc();
            MEM64(x21 + 0x90) = t6;
            IL2CPP_WRITE_BARRIER((x21 + 0x90), t6);
            il2cpp_helper_0xB0E9F0(MEM64(x27));
            t7 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(x23, 1);
            if (x0 == 0) {
                x0 = t7;
                goto L_1EDE098;
            }
            if (t7 == 0) {
                x0 = t7;
                x24 = x0;
                x25 = t7;
                goto L_1EDDD18;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_1EDE09C;
            x24 = x0;
            x25 = t7;
            L_1EDDD18:
            if (MEM32(x24 + 0x18) == 0) goto L_1EDE094;
            MEM64(x24 + 0x20) = x25;
            IL2CPP_WRITE_BARRIER((x24 + 0x20), x25);
            if (" detected hostile " /* string literal */ == 0) {
                x1 = " detected hostile " /* string literal */;
                goto L_1EDDD64;
            }
            il2cpp_helper_0xB0EA84(" detected hostile " /* string literal */);
            if (x0 == 0) goto L_1EDE09C;
            x1 = " detected hostile " /* string literal */;
            x8 = " detected hostile " /* string literal */;
            goto L_1EDDD68;
            L_1EDDD64:
            x8 = 0;
            L_1EDDD68:
            if (MEM32(x24 + 0x18) <= 1) goto L_1EDE094;
            MEM64(x24 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x28), x1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1EDDD90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1EDDD90:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameAndFactionShortName(scanned);
            if (t8 == 0) {
                x0 = t8;
                x25 = t8;
                goto L_1EDDDB8;
            }
            il2cpp_helper_0xB0EA84(t8);
            if (x0 == 0) goto L_1EDE09C;
            x25 = t8;
            L_1EDDDB8:
            if (MEM32(x24 + 0x18) <= 2) goto L_1EDE094;
            MEM64(x24 + 0x30) = x25;
            IL2CPP_WRITE_BARRIER((x24 + 0x30), x25);
            if (" in " /* string literal */ == 0) {
                x1 = " in " /* string literal */;
                goto L_1EDDE08;
            }
            il2cpp_helper_0xB0EA84(" in " /* string literal */);
            if (x0 == 0) goto L_1EDE09C;
            x1 = " in " /* string literal */;
            x8 = " in " /* string literal */;
            goto L_1EDDE0C;
            L_1EDDE08:
            x8 = 0;
            L_1EDDE0C:
            if (MEM32(x24 + 0x18) <= 3) goto L_1EDE094;
            MEM64(x24 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x38), x1);
            if (scanner == 0) goto L_1EDE098;
            if (MEM64(scanner + 0x20) == 0) goto L_1EDE098;
            if (MEM64(MEM64(scanner + 0x20) + 0xB0) == 0) {
                x25 = MEM64(MEM64(scanner + 0x20) + 0xB0);
                goto L_1EDDE4C;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(scanner + 0x20) + 0xB0));
            if (x0 == 0) goto L_1EDE09C;
            x25 = MEM64(MEM64(scanner + 0x20) + 0xB0);
            L_1EDDE4C:
            if (MEM32(x24 + 0x18) <= 4) goto L_1EDE094;
            MEM64(x24 + 0x40) = x25;
            IL2CPP_WRITE_BARRIER((x24 + 0x40), x25);
            t9 = System.String.Concat(x24);
            MEM64(x21 + 0x60) = t9;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t9);
            il2cpp_helper_0xB0E9F0(MEM64(x27));
            t10 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerAddressText();
            if (x0 == 0) {
                x0 = t10;
                goto L_1EDE098;
            }
            if (t10 == 0) {
                x0 = t10;
                x24 = x0;
                x25 = t10;
                goto L_1EDDEB8;
            }
            il2cpp_helper_0xB0EA84(t10);
            if (x0 == 0) goto L_1EDE09C;
            x24 = x0;
            x25 = t10;
            L_1EDDEB8:
            if (MEM32(x24 + 0x18) == 0) goto L_1EDE094;
            MEM64(x24 + 0x20) = x25;
            IL2CPP_WRITE_BARRIER((x24 + 0x20), x25);
            if (", " /* string literal */ == 0) {
                x1 = ", " /* string literal */;
                goto L_1EDDF04;
            }
            il2cpp_helper_0xB0EA84(", " /* string literal */);
            if (x0 == 0) goto L_1EDE09C;
            x1 = ", " /* string literal */;
            x8 = ", " /* string literal */;
            goto L_1EDDF08;
            L_1EDDF04:
            x8 = 0;
            L_1EDDF08:
            if (MEM32(x24 + 0x18) <= 1) goto L_1EDE094;
            MEM64(x24 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x28), x1);
            t11 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFleet_Weve_Or_Ive(x23, 1);
            if (t11 == 0) {
                x0 = t11;
                x23 = t11;
                goto L_1EDDF48;
            }
            il2cpp_helper_0xB0EA84(t11);
            if (x0 == 0) goto L_1EDE09C;
            x23 = t11;
            L_1EDDF48:
            if (MEM32(x24 + 0x18) <= 2) goto L_1EDE094;
            MEM64(x24 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x24 + 0x30), x23);
            if (" detected a new hostile " /* string literal */ == 0) {
                x1 = " detected a new hostile " /* string literal */;
                goto L_1EDDF98;
            }
            il2cpp_helper_0xB0EA84(" detected a new hostile " /* string literal */);
            if (x0 == 0) goto L_1EDE09C;
            x1 = " detected a new hostile " /* string literal */;
            x8 = " detected a new hostile " /* string literal */;
            goto L_1EDDF9C;
            L_1EDDF98:
            x8 = 0;
            L_1EDDF9C:
            if (MEM32(x24 + 0x18) <= 3) goto L_1EDE094;
            MEM64(x24 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x38), x1);
            if (x22 == 0) goto L_1EDDFCC;
            il2cpp_helper_0xB0EA84(x22);
            if (x0 == 0) goto L_1EDE09C;
            L_1EDDFCC:
            if (MEM32(x24 + 0x18) <= 4) goto L_1EDE094;
            MEM64(x24 + 0x40) = x22;
            IL2CPP_WRITE_BARRIER((x24 + 0x40), x22);
            if ("." /* string literal */ == 0) {
                x1 = "." /* string literal */;
                goto L_1EDE01C;
            }
            il2cpp_helper_0xB0EA84("." /* string literal */);
            if (x0 == 0) goto L_1EDE09C;
            x1 = "." /* string literal */;
            x8 = "." /* string literal */;
            goto L_1EDE020;
            L_1EDE01C:
            x8 = 0;
            L_1EDE020:
            if (MEM32(x24 + 0x18) <= 5) goto L_1EDE094;
            MEM64(x24 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x48), x1);
            t12 = System.String.Concat(x24);
            MEM64(x21 + 0x30) = t12;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t12);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x21, scanned);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSenderUnitAndPosition(x21, scanner);
            return x21;
            L_1EDE094:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EDE098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDE09C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EDE22C Offset: 0x1EDE22C
        private PlayerActiveMessage CreatePlayerFleetScannedAbandonedShipStationMessage(Unit scanner, Unit scanned)
        {
            if ((*(0x3B0A909) & 1) != 0) {
                x1 = scanner;
                x19 = scanner;
                x2 = scanned;
                x20 = scanned;
                x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1EDE304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT("ship" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" detected abandoned " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("station" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in the " /* string literal */);
            *(0x3B0A909) = 1;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDE304:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1EDE314;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1EDE314:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(scanner);
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(scanner);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EDE874;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(t1 + 0x168);
                x23 = t1;
                x24 = t2;
                goto L_1EDE354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(t1 + 0x168);
            x23 = t1;
            x24 = t2;
            L_1EDE354:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EDE374;
            }
            if (MEM64(x23 + 0x168) == 0) {
                x0 = t3;
                goto L_1EDE874;
            }
            x0 = t3;
            x24 = MEM64(MEM64(x23 + 0x168) + 0x58);
            L_1EDE374:
            if (scanned == 0) goto L_1EDE874;
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(scanned);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EDE874;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = x0;
                x22 = MEM64((t4 == 1 ? &slot("ship" /* string literal */) : &slot("station" /* string literal */)));
                x25 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
                goto L_1EDE3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = x0;
            x22 = MEM64((t4 == 1 ? &slot("ship" /* string literal */) : &slot("station" /* string literal */)));
            x25 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            L_1EDE3E0:
            t5 = Pixelfactor.IP.UnitNamer.GetPilotNameShipAndFleet(x24);
            MEM64(x21 + 0x20) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t5);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x28 = &slot(typeof(string[]));
                goto L_1EDE414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x28 = &slot(typeof(string[]));
            L_1EDE414:
            t6 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerToTextFromFactionNpc();
            MEM64(x21 + 0x90) = t6;
            IL2CPP_WRITE_BARRIER((x21 + 0x90), t6);
            il2cpp_helper_0xB0E9F0(MEM64(x28));
            t7 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(x23, 1);
            if (x0 == 0) {
                x0 = t7;
                goto L_1EDE874;
            }
            if (t7 == 0) {
                x0 = t7;
                x24 = x0;
                x25 = t7;
                goto L_1EDE468;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_1EDE878;
            x24 = x0;
            x25 = t7;
            L_1EDE468:
            if (MEM32(x24 + 0x18) == 0) goto L_1EDE870;
            MEM64(x24 + 0x20) = x25;
            IL2CPP_WRITE_BARRIER((x24 + 0x20), x25);
            if (" detected abandoned " /* string literal */ == 0) {
                x1 = " detected abandoned " /* string literal */;
                x26 = &slot(" detected abandoned " /* string literal */);
                goto L_1EDE4B4;
            }
            il2cpp_helper_0xB0EA84(" detected abandoned " /* string literal */);
            if (x0 == 0) goto L_1EDE878;
            x1 = " detected abandoned " /* string literal */;
            x26 = &slot(" detected abandoned " /* string literal */);
            x8 = " detected abandoned " /* string literal */;
            goto L_1EDE4B8;
            L_1EDE4B4:
            x8 = 0;
            L_1EDE4B8:
            if (MEM32(x24 + 0x18) <= 1) goto L_1EDE870;
            MEM64(x24 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x28), x1);
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1EDE4E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1EDE4E0:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(scanned, 0);
            if (t8 == 0) {
                x0 = t8;
                x25 = t8;
                goto L_1EDE50C;
            }
            il2cpp_helper_0xB0EA84(t8);
            if (x0 == 0) goto L_1EDE878;
            x25 = t8;
            L_1EDE50C:
            if (MEM32(x24 + 0x18) <= 2) goto L_1EDE870;
            MEM64(x24 + 0x30) = x25;
            IL2CPP_WRITE_BARRIER((x24 + 0x30), x25);
            if (" in " /* string literal */ == 0) {
                x1 = " in " /* string literal */;
                goto L_1EDE55C;
            }
            il2cpp_helper_0xB0EA84(" in " /* string literal */);
            if (x0 == 0) goto L_1EDE878;
            x1 = " in " /* string literal */;
            x8 = " in " /* string literal */;
            goto L_1EDE560;
            L_1EDE55C:
            x8 = 0;
            L_1EDE560:
            if (MEM32(x24 + 0x18) <= 3) goto L_1EDE870;
            MEM64(x24 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x38), x1);
            if (scanner == 0) goto L_1EDE874;
            if (MEM64(scanner + 0x20) == 0) goto L_1EDE874;
            if (MEM64(MEM64(scanner + 0x20) + 0xB0) == 0) {
                x25 = MEM64(MEM64(scanner + 0x20) + 0xB0);
                goto L_1EDE5A0;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(scanner + 0x20) + 0xB0));
            if (x0 == 0) goto L_1EDE878;
            x25 = MEM64(MEM64(scanner + 0x20) + 0xB0);
            L_1EDE5A0:
            if (MEM32(x24 + 0x18) <= 4) goto L_1EDE870;
            MEM64(x24 + 0x40) = x25;
            IL2CPP_WRITE_BARRIER((x24 + 0x40), x25);
            t9 = System.String.Concat(x24);
            MEM64(x21 + 0x60) = t9;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t9);
            il2cpp_helper_0xB0E9F0(MEM64(x28));
            t10 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerAddressText();
            if (x0 == 0) {
                x0 = t10;
                goto L_1EDE874;
            }
            if (t10 == 0) {
                x0 = t10;
                x24 = x0;
                x25 = t10;
                goto L_1EDE60C;
            }
            il2cpp_helper_0xB0EA84(t10);
            if (x0 == 0) goto L_1EDE878;
            x24 = x0;
            x25 = t10;
            L_1EDE60C:
            if (MEM32(x24 + 0x18) == 0) goto L_1EDE870;
            MEM64(x24 + 0x20) = x25;
            IL2CPP_WRITE_BARRIER((x24 + 0x20), x25);
            if (", " /* string literal */ == 0) {
                x1 = ", " /* string literal */;
                goto L_1EDE658;
            }
            il2cpp_helper_0xB0EA84(", " /* string literal */);
            if (x0 == 0) goto L_1EDE878;
            x1 = ", " /* string literal */;
            x8 = ", " /* string literal */;
            goto L_1EDE65C;
            L_1EDE658:
            x8 = 0;
            L_1EDE65C:
            if (MEM32(x24 + 0x18) <= 1) goto L_1EDE870;
            MEM64(x24 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x28), x1);
            t11 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFleet_Weve_Or_Ive(x23, 0);
            if (t11 == 0) {
                x0 = t11;
                x23 = t11;
                goto L_1EDE69C;
            }
            il2cpp_helper_0xB0EA84(t11);
            if (x0 == 0) goto L_1EDE878;
            x23 = t11;
            L_1EDE69C:
            if (MEM32(x24 + 0x18) <= 2) goto L_1EDE870;
            MEM64(x24 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x24 + 0x30), x23);
            if (MEM64(x26) == 0) {
                x1 = MEM64(x26);
                goto L_1EDE6E4;
            }
            il2cpp_helper_0xB0EA84(MEM64(x26));
            if (x0 == 0) goto L_1EDE878;
            x1 = MEM64(x26);
            x8 = MEM64(x26);
            goto L_1EDE6E8;
            L_1EDE6E4:
            x8 = 0;
            L_1EDE6E8:
            if (MEM32(x24 + 0x18) <= 3) goto L_1EDE870;
            MEM64(x24 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x38), x1);
            if (x22 == 0) goto L_1EDE718;
            il2cpp_helper_0xB0EA84(x22);
            if (x0 == 0) goto L_1EDE878;
            L_1EDE718:
            if (MEM32(x24 + 0x18) <= 4) goto L_1EDE870;
            MEM64(x24 + 0x40) = x22;
            IL2CPP_WRITE_BARRIER((x24 + 0x40), x22);
            if (" in the " /* string literal */ == 0) {
                x1 = " in the " /* string literal */;
                goto L_1EDE768;
            }
            il2cpp_helper_0xB0EA84(" in the " /* string literal */);
            if (x0 == 0) goto L_1EDE878;
            x1 = " in the " /* string literal */;
            x8 = " in the " /* string literal */;
            goto L_1EDE76C;
            L_1EDE768:
            x8 = 0;
            L_1EDE76C:
            if (MEM32(x24 + 0x18) <= 5) goto L_1EDE870;
            MEM64(x24 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x48), x1);
            if (MEM64(scanner + 0x20) == 0) goto L_1EDE874;
            if (MEM64(MEM64(scanner + 0x20) + 0xB0) == 0) {
                x22 = MEM64(MEM64(scanner + 0x20) + 0xB0);
                goto L_1EDE7A8;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(scanner + 0x20) + 0xB0));
            if (x0 == 0) goto L_1EDE878;
            x22 = MEM64(MEM64(scanner + 0x20) + 0xB0);
            L_1EDE7A8:
            if (MEM32(x24 + 0x18) <= 6) goto L_1EDE870;
            MEM64(x24 + 0x50) = x22;
            IL2CPP_WRITE_BARRIER((x24 + 0x50), x22);
            if (" sector." /* string literal */ == 0) {
                x1 = " sector." /* string literal */;
                goto L_1EDE7F8;
            }
            il2cpp_helper_0xB0EA84(" sector." /* string literal */);
            if (x0 == 0) goto L_1EDE878;
            x1 = " sector." /* string literal */;
            x8 = " sector." /* string literal */;
            goto L_1EDE7FC;
            L_1EDE7F8:
            x8 = 0;
            L_1EDE7FC:
            if (MEM32(x24 + 0x18) <= 7) goto L_1EDE870;
            MEM64(x24 + 0x58) = x8;
            IL2CPP_WRITE_BARRIER((x24 + 0x58), x1);
            t12 = System.String.Concat(x24);
            MEM64(x21 + 0x30) = t12;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t12);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x21, scanned);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSenderUnitAndPosition(x21, scanner);
            return x21;
            L_1EDE870:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EDE874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDE878:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EDEA08 Offset: 0x1EDEA08
        private PlayerActiveMessage CreatePlayerFleetScannedAbandonedCargoMessage(Unit scanner, Unit scanned)
        {
            if ((*(0x3B0A90A) & 1) != 0) {
                x1 = scanner;
                x19 = scanner;
                x2 = scanned;
                x20 = scanned;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1EDEAC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT(" detected abandoned " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" detected abandoned cargo in the " /* string literal */);
            *(0x3B0A90A) = 1;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EDEAC4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1EDEAD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1EDEAD4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(scanner);
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(scanner);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EDEF88;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(t1 + 0x168);
                x22 = t1;
                x23 = t2;
                goto L_1EDEB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(t1 + 0x168);
            x22 = t1;
            x23 = t2;
            L_1EDEB14:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1EDEB34;
            if (MEM64(x22 + 0x168) == 0) {
                x0 = t3;
                goto L_1EDEF88;
            }
            x23 = MEM64(MEM64(x22 + 0x168) + 0x58);
            L_1EDEB34:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EDEF88;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
                goto L_1EDEB74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = x0;
            x24 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            L_1EDEB74:
            t4 = Pixelfactor.IP.UnitNamer.GetPilotNameShipAndFleet(x23);
            MEM64(x21 + 0x20) = t4;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t4);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x26 = &slot(typeof(string[]));
                goto L_1EDEBA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x26 = &slot(typeof(string[]));
            L_1EDEBA8:
            t5 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerToTextFromFactionNpc();
            MEM64(x21 + 0x90) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x90), t5);
            il2cpp_helper_0xB0E9F0(MEM64(x26));
            t6 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(x22, 1);
            if (x0 == 0) {
                x0 = t6;
                goto L_1EDEF88;
            }
            if (t6 == 0) {
                x0 = t6;
                x23 = x0;
                x24 = t6;
                goto L_1EDEBFC;
            }
            il2cpp_helper_0xB0EA84(t6);
            if (x0 == 0) goto L_1EDEF8C;
            x23 = x0;
            x24 = t6;
            L_1EDEBFC:
            if (MEM32(x23 + 0x18) == 0) goto L_1EDEF84;
            MEM64(x23 + 0x20) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x24);
            if (" detected abandoned " /* string literal */ == 0) {
                x1 = " detected abandoned " /* string literal */;
                goto L_1EDEC48;
            }
            il2cpp_helper_0xB0EA84(" detected abandoned " /* string literal */);
            if (x0 == 0) goto L_1EDEF8C;
            x1 = " detected abandoned " /* string literal */;
            x8 = " detected abandoned " /* string literal */;
            goto L_1EDEC4C;
            L_1EDEC48:
            x8 = 0;
            L_1EDEC4C:
            if (MEM32(x23 + 0x18) <= 1) goto L_1EDEF84;
            MEM64(x23 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1EDEC74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1EDEC74:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(scanned, 0);
            if (t7 == 0) {
                x0 = t7;
                x24 = t7;
                goto L_1EDECA0;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_1EDEF8C;
            x24 = t7;
            L_1EDECA0:
            if (MEM32(x23 + 0x18) <= 2) goto L_1EDEF84;
            MEM64(x23 + 0x30) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x24);
            if (" in " /* string literal */ == 0) {
                x1 = " in " /* string literal */;
                goto L_1EDECF0;
            }
            il2cpp_helper_0xB0EA84(" in " /* string literal */);
            if (x0 == 0) goto L_1EDEF8C;
            x1 = " in " /* string literal */;
            x8 = " in " /* string literal */;
            goto L_1EDECF4;
            L_1EDECF0:
            x8 = 0;
            L_1EDECF4:
            if (MEM32(x23 + 0x18) <= 3) goto L_1EDEF84;
            MEM64(x23 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x1);
            if (scanner == 0) goto L_1EDEF88;
            if (MEM64(scanner + 0x20) == 0) goto L_1EDEF88;
            if (MEM64(MEM64(scanner + 0x20) + 0xB0) == 0) {
                x24 = MEM64(MEM64(scanner + 0x20) + 0xB0);
                goto L_1EDED34;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(scanner + 0x20) + 0xB0));
            if (x0 == 0) goto L_1EDEF8C;
            x24 = MEM64(MEM64(scanner + 0x20) + 0xB0);
            L_1EDED34:
            if (MEM32(x23 + 0x18) <= 4) goto L_1EDEF84;
            MEM64(x23 + 0x40) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x24);
            t8 = System.String.Concat(x23);
            MEM64(x21 + 0x60) = t8;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t8);
            il2cpp_helper_0xB0E9F0(MEM64(x26));
            t9 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetPlayerAddressText();
            if (x0 == 0) {
                x0 = t9;
                goto L_1EDEF88;
            }
            if (t9 == 0) {
                x0 = t9;
                x23 = x0;
                x24 = t9;
                goto L_1EDEDA0;
            }
            il2cpp_helper_0xB0EA84(t9);
            if (x0 == 0) goto L_1EDEF8C;
            x23 = x0;
            x24 = t9;
            L_1EDEDA0:
            if (MEM32(x23 + 0x18) == 0) goto L_1EDEF84;
            MEM64(x23 + 0x20) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x24);
            if (", " /* string literal */ == 0) {
                x1 = ", " /* string literal */;
                goto L_1EDEDEC;
            }
            il2cpp_helper_0xB0EA84(", " /* string literal */);
            if (x0 == 0) goto L_1EDEF8C;
            x1 = ", " /* string literal */;
            x8 = ", " /* string literal */;
            goto L_1EDEDF0;
            L_1EDEDEC:
            x8 = 0;
            L_1EDEDF0:
            if (MEM32(x23 + 0x18) <= 1) goto L_1EDEF84;
            MEM64(x23 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x1);
            t10 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFleet_Weve_Or_Ive(x22, 0);
            if (t10 == 0) {
                x0 = t10;
                x22 = t10;
                goto L_1EDEE30;
            }
            il2cpp_helper_0xB0EA84(t10);
            if (x0 == 0) goto L_1EDEF8C;
            x22 = t10;
            L_1EDEE30:
            if (MEM32(x23 + 0x18) <= 2) goto L_1EDEF84;
            MEM64(x23 + 0x30) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x22);
            if (" detected abandoned cargo in the " /* string literal */ == 0) {
                x1 = " detected abandoned cargo in the " /* string literal */;
                goto L_1EDEE80;
            }
            il2cpp_helper_0xB0EA84(" detected abandoned cargo in the " /* string literal */);
            if (x0 == 0) goto L_1EDEF8C;
            x1 = " detected abandoned cargo in the " /* string literal */;
            x8 = " detected abandoned cargo in the " /* string literal */;
            goto L_1EDEE84;
            L_1EDEE80:
            x8 = 0;
            L_1EDEE84:
            if (MEM32(x23 + 0x18) <= 3) goto L_1EDEF84;
            MEM64(x23 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x1);
            if (MEM64(scanner + 0x20) == 0) goto L_1EDEF88;
            if (MEM64(MEM64(scanner + 0x20) + 0xB0) == 0) {
                x22 = MEM64(MEM64(scanner + 0x20) + 0xB0);
                goto L_1EDEEC0;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(scanner + 0x20) + 0xB0));
            if (x0 == 0) goto L_1EDEF8C;
            x22 = MEM64(MEM64(scanner + 0x20) + 0xB0);
            L_1EDEEC0:
            if (MEM32(x23 + 0x18) <= 4) goto L_1EDEF84;
            MEM64(x23 + 0x40) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x22);
            if (" sector." /* string literal */ == 0) {
                x1 = " sector." /* string literal */;
                goto L_1EDEF10;
            }
            il2cpp_helper_0xB0EA84(" sector." /* string literal */);
            if (x0 == 0) goto L_1EDEF8C;
            x1 = " sector." /* string literal */;
            x8 = " sector." /* string literal */;
            goto L_1EDEF14;
            L_1EDEF10:
            x8 = 0;
            L_1EDEF14:
            if (MEM32(x23 + 0x18) <= 5) goto L_1EDEF84;
            MEM64(x23 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x48), x1);
            t11 = System.String.Concat(x23);
            MEM64(x21 + 0x30) = t11;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t11);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x21, scanned);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSenderUnitAndPosition(x21, scanner);
            return x21;
            L_1EDEF84:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EDEF88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDEF8C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EDEF98 Offset: 0x1EDEF98
        public void NotifyPlayerScannedByOther(Unit scanner)
        {
            if ((*(0x3B0A90B) & 1) != 0) {
                x1 = scanner;
                x19 = this;
                x20 = scanner;
                goto L_1EDEFCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Ship scanned by " /* string literal */);
            *(0x3B0A90B) = 1;
            L_1EDEFCC:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastTimeScannedByOther + this.TimeBetweenScannedNotifications)) goto L_1EDF074;
            if (*(0x3B067FC) != 0) goto L_1EDF004;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EDF004:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EDF084;
            if (scanner == 0) goto L_1EDF084;
            t2 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetShortForeignUnitDescription(x0, scanner, MEM64(scanner + 0xA8));
            t3 = System.String.Concat("Ship scanned by " /* string literal */, t2);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = t3;
                goto L_1EDF084;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), t3, 0, 0);
            t4 = UnityEngine.Time.get_time();
            this.lastTimeScannedByOther = t4;
            L_1EDF074:
            return;
            L_1EDF084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDF088 Offset: 0x1EDF088
        public PlayerActiveMessage GenerateFactionGainedControlOfSectorMessage(Sector sector, Faction owner)
        {
            if ((*(0x3B0A90C) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = owner;
                x20 = owner;
                goto L_1EDF120;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(" sector." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" has gained control of the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" now under control" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("You now have control of the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Computer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" takes control of the " /* string literal */);
            *(0x3B0A90C) = 1;
            L_1EDF120:
            if (owner == 0) goto L_1EDF27C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(owner);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EDF27C;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x20) = "Computer" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Computer" /* string literal */);
            MEM64(x0 + 0x90) = "#player#" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), "#player#" /* string literal */);
            if ((t1 & 1) == 0) {
                x21 = x0;
                x23 = &slot(" sector" /* string literal */);
                goto L_1EDF1E0;
            }
            if (sector == 0) goto L_1EDF27C;
            t2 = System.String.Concat("You now have control of the " /* string literal */, MEM64(sector + 0xB0), " sector" /* string literal */);
            MEM64(x0 + 0x60) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t2);
            t3 = System.String.Concat(MEM64(sector + 0xB0), " now under control" /* string literal */);
            x0 = t3;
            x21 = x0;
            goto L_1EDF24C;
            L_1EDF1E0:
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(x20);
            if (sector == 0) {
                x0 = t4;
                goto L_1EDF27C;
            }
            t5 = System.String.Concat(t4, " takes control of the " /* string literal */, MEM64(sector + 0xB0), MEM64(x23));
            MEM64(x21 + 0x60) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t5);
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x20);
            t7 = System.String.Concat(t6, " has gained control of the " /* string literal */, MEM64(sector + 0xB0), " sector." /* string literal */);
            x0 = t7;
            L_1EDF24C:
            MEM64(x21 + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x0);
            MEM8(x21 + 0x10) = 1;
            return x21;
            L_1EDF27C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDF280 Offset: 0x1EDF280
        public PlayerActiveMessage GenerateFactionLostControlOfSectorMessage(Sector sector, Faction previousOwner)
        {
            if ((*(0x3B0A90D) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = previousOwner;
                x20 = previousOwner;
                goto L_1EDF31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("You have lost control of the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Lost control of the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Computer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" has lost control of the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" loses control of the " /* string literal */);
            *(0x3B0A90D) = 1;
            L_1EDF31C:
            if (previousOwner == 0) goto L_1EDF480;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(previousOwner);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EDF480;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x20) = "Computer" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Computer" /* string literal */);
            MEM64(x0 + 0x90) = "#player#" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), "#player#" /* string literal */);
            if ((t1 & 1) == 0) {
                x21 = x0;
                x23 = &slot(" sector." /* string literal */);
                x24 = &slot(" sector" /* string literal */);
                goto L_1EDF3E8;
            }
            if (sector == 0) goto L_1EDF480;
            t2 = System.String.Concat("Lost control of the " /* string literal */, MEM64(sector + 0xB0), " sector" /* string literal */);
            MEM64(x0 + 0x60) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t2);
            t3 = System.String.Concat("You have lost control of the " /* string literal */, MEM64(sector + 0xB0), " sector." /* string literal */);
            x0 = t3;
            x21 = x0;
            goto L_1EDF44C;
            L_1EDF3E8:
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(x20);
            if (sector == 0) {
                x0 = t4;
                goto L_1EDF480;
            }
            t5 = System.String.Concat(t4, " loses control of the " /* string literal */, MEM64(sector + 0xB0), MEM64(x24));
            MEM64(x21 + 0x60) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t5);
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x20);
            t7 = System.String.Concat(t6, " has lost control of the " /* string literal */, MEM64(sector + 0xB0), MEM64(x23));
            x0 = t7;
            L_1EDF44C:
            MEM64(x21 + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x0);
            MEM8(x21 + 0x10) = 1;
            return x21;
            L_1EDF480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDF484 Offset: 0x1EDF484
        public PlayerActiveMessage GenerateFactionCapturesSectorMessage(Sector sector, Faction newOwner, Faction previousOwner)
        {
            if ((*(0x3B0A90E) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = newOwner;
                x2 = newOwner;
                x21 = sector;
                x22 = previousOwner;
                x3 = previousOwner;
                goto L_1EDF548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(" sector has been lost. The sector was captured by " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Lost control of the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector. The sector was captured by " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Computer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" takes control of the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" has lost control of the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Control of the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector from " /* string literal */);
            *(0x3B0A90E) = 1;
            L_1EDF548:
            if (newOwner == 0) goto L_1EDF9A8;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(newOwner);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1EDF57C;
            }
            return Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GenerateFactionGainedControlOfSectorMessage(t1, sector, newOwner); // tail call
            L_1EDF57C:
            if (previousOwner == 0) goto L_1EDF9A8;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(previousOwner);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EDF9A8;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x20) = "Computer" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Computer" /* string literal */);
            MEM64(x0 + 0x90) = "#player#" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), "#player#" /* string literal */);
            if ((t2 & 1) == 0) {
                x20 = x0;
                goto L_1EDF660;
            }
            if (sector == 0) goto L_1EDF9A8;
            t3 = System.String.Concat("Lost control of the " /* string literal */, MEM64(sector + 0xB0), " sector" /* string literal */);
            MEM64(x0 + 0x60) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t3);
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(newOwner);
            t5 = System.String.Concat("Control of the " /* string literal */, MEM64(sector + 0xB0), " sector has been lost. The sector was captured by " /* string literal */, t4);
            x0 = t5;
            x20 = x0;
            goto L_1EDF974;
            L_1EDF660:
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(newOwner);
            if (x0 == 0) {
                x0 = t6;
                goto L_1EDF9A8;
            }
            if (t6 == 0) {
                x0 = t6;
                x23 = x0;
                x24 = t6;
                x25 = &slot(typeof(string[]));
                goto L_1EDF6A4;
            }
            il2cpp_helper_0xB0EA84(t6);
            if (x0 == 0) goto L_1EDF9B0;
            x23 = x0;
            x24 = t6;
            x25 = &slot(typeof(string[]));
            L_1EDF6A4:
            if (MEM32(x23 + 0x18) == 0) goto L_1EDF9AC;
            MEM64(x23 + 0x20) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x24);
            if (" takes control of the " /* string literal */ == 0) {
                x1 = " takes control of the " /* string literal */;
                goto L_1EDF6F0;
            }
            il2cpp_helper_0xB0EA84(" takes control of the " /* string literal */);
            if (x0 == 0) goto L_1EDF9B0;
            x1 = " takes control of the " /* string literal */;
            x8 = " takes control of the " /* string literal */;
            goto L_1EDF6F4;
            L_1EDF6F0:
            x8 = 0;
            L_1EDF6F4:
            if (MEM32(x23 + 0x18) <= 1) goto L_1EDF9AC;
            MEM64(x23 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x1);
            if (x21 == 0) goto L_1EDF9A8;
            if (MEM64(x21 + 0xB0) == 0) {
                x24 = MEM64(x21 + 0xB0);
                goto L_1EDF72C;
            }
            il2cpp_helper_0xB0EA84(MEM64(x21 + 0xB0));
            if (x0 == 0) goto L_1EDF9B0;
            x24 = MEM64(x21 + 0xB0);
            L_1EDF72C:
            if (MEM32(x23 + 0x18) <= 2) goto L_1EDF9AC;
            MEM64(x23 + 0x30) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x24);
            if (" sector from " /* string literal */ == 0) {
                x1 = " sector from " /* string literal */;
                goto L_1EDF77C;
            }
            il2cpp_helper_0xB0EA84(" sector from " /* string literal */);
            if (x0 == 0) goto L_1EDF9B0;
            x1 = " sector from " /* string literal */;
            x8 = " sector from " /* string literal */;
            goto L_1EDF780;
            L_1EDF77C:
            x8 = 0;
            L_1EDF780:
            if (MEM32(x23 + 0x18) <= 3) goto L_1EDF9AC;
            MEM64(x23 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x1);
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(x22);
            if (t7 == 0) {
                x0 = t7;
                x24 = t7;
                goto L_1EDF7C0;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_1EDF9B0;
            x24 = t7;
            L_1EDF7C0:
            if (MEM32(x23 + 0x18) <= 4) goto L_1EDF9AC;
            MEM64(x23 + 0x40) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x24);
            t8 = System.String.Concat(x23);
            MEM64(x20 + 0x60) = t8;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t8);
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x22);
            if (x0 == 0) {
                x0 = t9;
                goto L_1EDF9A8;
            }
            if (t9 == 0) {
                x0 = t9;
                x22 = t9;
                x23 = x0;
                goto L_1EDF834;
            }
            il2cpp_helper_0xB0EA84(t9);
            if (x0 == 0) goto L_1EDF9B0;
            x22 = t9;
            x23 = x0;
            L_1EDF834:
            if (MEM32(x23 + 0x18) == 0) goto L_1EDF9AC;
            MEM64(x23 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x22);
            if (" has lost control of the " /* string literal */ == 0) {
                x1 = " has lost control of the " /* string literal */;
                goto L_1EDF880;
            }
            il2cpp_helper_0xB0EA84(" has lost control of the " /* string literal */);
            if (x0 == 0) goto L_1EDF9B0;
            x1 = " has lost control of the " /* string literal */;
            x8 = " has lost control of the " /* string literal */;
            goto L_1EDF884;
            L_1EDF880:
            x8 = 0;
            L_1EDF884:
            if (MEM32(x23 + 0x18) <= 1) goto L_1EDF9AC;
            MEM64(x23 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x1);
            if (MEM64(x21 + 0xB0) == 0) {
                x21 = MEM64(x21 + 0xB0);
                goto L_1EDF8B8;
            }
            il2cpp_helper_0xB0EA84(MEM64(x21 + 0xB0));
            if (x0 == 0) goto L_1EDF9B0;
            x21 = MEM64(x21 + 0xB0);
            L_1EDF8B8:
            if (MEM32(x23 + 0x18) <= 2) goto L_1EDF9AC;
            MEM64(x23 + 0x30) = x21;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x21);
            if (" sector. The sector was captured by " /* string literal */ == 0) {
                x1 = " sector. The sector was captured by " /* string literal */;
                goto L_1EDF908;
            }
            il2cpp_helper_0xB0EA84(" sector. The sector was captured by " /* string literal */);
            if (x0 == 0) goto L_1EDF9B0;
            x1 = " sector. The sector was captured by " /* string literal */;
            x8 = " sector. The sector was captured by " /* string literal */;
            goto L_1EDF90C;
            L_1EDF908:
            x8 = 0;
            L_1EDF90C:
            if (MEM32(x23 + 0x18) <= 3) goto L_1EDF9AC;
            MEM64(x23 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x1);
            t10 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(newOwner);
            if (t10 == 0) {
                x0 = t10;
                x19 = t10;
                goto L_1EDF94C;
            }
            il2cpp_helper_0xB0EA84(t10);
            if (x0 == 0) goto L_1EDF9B0;
            x19 = t10;
            L_1EDF94C:
            if (MEM32(x23 + 0x18) <= 4) goto L_1EDF9AC;
            MEM64(x23 + 0x40) = x19;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x19);
            t11 = System.String.Concat(x23);
            x0 = t11;
            L_1EDF974:
            MEM64(x20 + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x0);
            MEM8(x20 + 0x10) = 1;
            return x20;
            L_1EDF9A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDF9AC:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EDF9B0:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EDF9BC Offset: 0x1EDF9BC
        public void OnFactionPissedAtPlayerForAttackingCivilians(Faction pissedFaction, Faction attackedFaction, Sector attackSector)
        {
            t1 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GenerateFactionPissedAtPlayerForAttackingCivilians(this, pissedFaction, attackedFaction, attackSector);
            if (this.engine == 0) {
                x0 = t1;
                goto L_1EDF9F0;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t1;
                goto L_1EDF9F0;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t1, 1, 1); // tail call
            return;
            L_1EDF9F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDF9F4 Offset: 0x1EDF9F4
        public PlayerActiveMessage GenerateFactionPissedAtPlayerForAttackingCivilians(Faction pissedFaction, Faction attackedFaction, Sector attackSector)
        {
            if ((*(0x3B0A90F) & 1) != 0) {
                x1 = pissedFaction;
                x19 = pissedFaction;
                x2 = attackedFaction;
                x20 = &slot("Cease attacks" /* string literal */);
                x21 = attackedFaction;
                x22 = attackSector;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = attackSector;
                goto L_1EDFAC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT("Cease attacks" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" property" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("targets" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{TargetProperty}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("property of " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in the " /* string literal */);
            *(0x3B0A90F) = 1;
            x20 = &slot("Cease attacks" /* string literal */);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1EDFAC8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x20);
                goto L_1EDFADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x20);
            L_1EDFADC:
            t1 = UnityEngine.Object.op_Inequality(attackSector, 0);
            if ((t1 & 1) == 0) goto L_1EDFB20;
            if (attackSector == 0) {
                x0 = t1;
                goto L_1EDFCC4;
            }
            t2 = System.String.Concat(x20, " in the " /* string literal */, MEM64(attackSector + 0xB0), " sector" /* string literal */);
            x20 = t2;
            L_1EDFB20:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = "targets" /* string literal */;
                goto L_1EDFB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = "targets" /* string literal */;
            L_1EDFB3C:
            t3 = UnityEngine.Object.op_Inequality(attackedFaction, 0);
            if ((t3 & 1) == 0) goto L_1EDFBD4;
            if (attackedFaction == 0) {
                x0 = t3;
                goto L_1EDFCC4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(attackedFaction);
            if ((t4 & 1) == 0) goto L_1EDFB78;
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(attackedFaction, 0);
            x0 = t5;
            goto L_1EDFBD0;
            L_1EDFB78:
            t6 = UnityEngine.Random.get_value();
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(attackedFaction, 0);
            if (t6 >= 0) {
                x2 = t7;
                goto L_1EDFBB8;
            }
            x0 = t7;
            x1 = " property" /* string literal */;
            goto L_1EDFBC8;
            L_1EDFBB8:
            x0 = "property of " /* string literal */;
            x1 = x2;
            L_1EDFBC8:
            t8 = System.String.Concat(x0, x1);
            x0 = t8;
            L_1EDFBD0:
            x22 = x0;
            L_1EDFBD4:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EDFCC4;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (pissedFaction == 0) goto L_1EDFCC4;
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(pissedFaction, 0);
            MEM64(x0 + 0x20) = t9;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t9);
            MEM64(x0 + 0x90) = "#player#" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), "#player#" /* string literal */);
            MEM64(x0 + 0x60) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), x20);
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController);
                x21 = x0;
                x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
                goto L_1EDFC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            x0 = typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController);
            x21 = x0;
            x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            L_1EDFC64:
            t10 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(x0 + 0xB8)));
            if (t10 == 0) {
                x0 = t10;
                goto L_1EDFCC4;
            }
            t11 = System.String.Replace(t10, "{TargetProperty}" /* string literal */, x22);
            MEM64(x21 + 0x30) = t11;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t11);
            MEM8(x21 + 0x10) = 1;
            return x21;
            L_1EDFCC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDFCC8 Offset: 0x1EDFCC8
        internal void OnPlayerReceivedBroadcastForLaunchedAttack(Broadcast broadcast)
        {
            if ((*(0x3B0A910) & 1) != 0) {
                x0 = this;
                x1 = broadcast;
                x19 = this;
                x20 = broadcast;
                goto L_1EDFCF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A910) = 1;
            L_1EDFCF8:
            if (broadcast == 0) goto L_1EDFD84;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(broadcast + 0x30);
                goto L_1EDFD18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(broadcast + 0x30);
            L_1EDFD18:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_1EDFD78;
            if (MEM64(broadcast + 0x20) == 0) {
                x0 = MEM64(broadcast + 0x20);
                goto L_1EDFD84;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(broadcast + 0x20));
            if (t2 != 1) goto L_1EDFD78;
            t3 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GeneratePlayerMessageForBroadcastForLaunchedAttack(t2, broadcast);
            if (this.engine == 0) {
                x0 = t3;
                goto L_1EDFD84;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t3;
                goto L_1EDFD84;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t3, 1, 0); // tail call
            return;
            L_1EDFD78:
            return;
            L_1EDFD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDFD88 Offset: 0x1EDFD88
        private PlayerActiveMessage GeneratePlayerMessageForBroadcastForLaunchedAttack(Broadcast broadcast)
        {
            if ((*(0x3B0A911) & 1) != 0) {
                x0 = this;
                x1 = broadcast;
                x19 = broadcast;
                goto L_1EDFE44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(" aboard the \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" attacking " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("I am moving to attack " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\". " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector. Any friendly assistance would be appreciated." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" targets in the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("This is " /* string literal */);
            *(0x3B0A911) = 1;
            L_1EDFE44:
            if (broadcast == 0) goto L_1EE0478;
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (MEM64(broadcast + 0x28) == 0) goto L_1EE0478;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(broadcast + 0x28));
            if (x0 == 0) {
                x0 = t1;
                goto L_1EE0478;
            }
            if (t1 == 0) {
                x0 = t1;
                x20 = MEM64(broadcast + 0x30);
                x21 = x0;
                x22 = t1;
                x25 = &slot(typeof(string[]));
                goto L_1EDFE98;
            }
            il2cpp_helper_0xB0EA84(t1);
            if (x0 == 0) goto L_1EE0480;
            x20 = MEM64(broadcast + 0x30);
            x21 = x0;
            x22 = t1;
            x25 = &slot(typeof(string[]));
            L_1EDFE98:
            if (MEM32(x21 + 0x18) == 0) goto L_1EE047C;
            MEM64(x21 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x22);
            if (" attacking " /* string literal */ == 0) {
                x1 = " attacking " /* string literal */;
                goto L_1EDFEE4;
            }
            il2cpp_helper_0xB0EA84(" attacking " /* string literal */);
            if (x0 == 0) goto L_1EE0480;
            x1 = " attacking " /* string literal */;
            x8 = " attacking " /* string literal */;
            goto L_1EDFEE8;
            L_1EDFEE4:
            x8 = 0;
            L_1EDFEE8:
            if (MEM32(x21 + 0x18) <= 1) goto L_1EE047C;
            MEM64(x21 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x1);
            if (MEM64(broadcast + 0x68) == 0) {
                x0 = MEM64(broadcast + 0x68);
                goto L_1EE0478;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(broadcast + 0x68));
            if (t2 == 0) {
                x0 = t2;
                x22 = t2;
                goto L_1EDFF2C;
            }
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_1EE0480;
            x22 = t2;
            L_1EDFF2C:
            if (MEM32(x21 + 0x18) <= 2) goto L_1EE047C;
            MEM64(x21 + 0x30) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x22);
            if (" in " /* string literal */ == 0) {
                x1 = " in " /* string literal */;
                goto L_1EDFF7C;
            }
            il2cpp_helper_0xB0EA84(" in " /* string literal */);
            if (x0 == 0) goto L_1EE0480;
            x1 = " in " /* string literal */;
            x8 = " in " /* string literal */;
            goto L_1EDFF80;
            L_1EDFF7C:
            x8 = 0;
            L_1EDFF80:
            if (MEM32(x21 + 0x18) <= 3) goto L_1EE047C;
            MEM64(x21 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), x1);
            if (MEM64(broadcast + 0x70) == 0) goto L_1EE0478;
            if (MEM64(MEM64(broadcast + 0x70) + 0x20) == 0) goto L_1EE0478;
            if (MEM64(MEM64(MEM64(broadcast + 0x70) + 0x20) + 0xB0) == 0) {
                x22 = MEM64(MEM64(MEM64(broadcast + 0x70) + 0x20) + 0xB0);
                goto L_1EDFFC4;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(broadcast + 0x70) + 0x20) + 0xB0));
            if (x0 == 0) goto L_1EE0480;
            x22 = MEM64(MEM64(MEM64(broadcast + 0x70) + 0x20) + 0xB0);
            L_1EDFFC4:
            if (MEM32(x21 + 0x18) <= 4) goto L_1EE047C;
            MEM64(x21 + 0x40) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), x22);
            t3 = System.String.Concat(x21);
            il2cpp_helper_0xB0EBB0(typeof(System.Text.StringBuilder));
            if (x0 == 0) goto L_1EE0478;
            System.Text.StringBuilder.ctor(x0);
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            if (x0 == 0) goto L_1EE0478;
            if ("This is " /* string literal */ == 0) {
                x1 = "This is " /* string literal */;
                x21 = x0;
                x22 = t3;
                x23 = x0;
                goto L_1EE005C;
            }
            il2cpp_helper_0xB0EA84("This is " /* string literal */);
            if (x0 == 0) goto L_1EE0480;
            x1 = "This is " /* string literal */;
            x21 = x0;
            x22 = t3;
            x23 = x0;
            x8 = "This is " /* string literal */;
            goto L_1EE0060;
            L_1EE005C:
            x8 = 0;
            L_1EE0060:
            if (MEM32(x23 + 0x18) == 0) goto L_1EE047C;
            MEM64(x23 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x1);
            if (x20 == 0) goto L_1EE0478;
            t4 = Pixelfactor.IP.Engine.Person.get_FullNameWithFullRank(x20);
            if (t4 == 0) {
                x0 = t4;
                x24 = t4;
                goto L_1EE00A0;
            }
            il2cpp_helper_0xB0EA84(t4);
            if (x0 == 0) goto L_1EE0480;
            x24 = t4;
            L_1EE00A0:
            if (MEM32(x23 + 0x18) <= 1) goto L_1EE047C;
            MEM64(x23 + 0x28) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x24);
            if (" aboard the \"" /* string literal */ == 0) {
                x1 = " aboard the \"" /* string literal */;
                goto L_1EE00F0;
            }
            il2cpp_helper_0xB0EA84(" aboard the \"" /* string literal */);
            if (x0 == 0) goto L_1EE0480;
            x1 = " aboard the \"" /* string literal */;
            x8 = " aboard the \"" /* string literal */;
            goto L_1EE00F4;
            L_1EE00F0:
            x8 = 0;
            L_1EE00F4:
            if (MEM32(x23 + 0x18) <= 2) goto L_1EE047C;
            MEM64(x23 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x1);
            if (MEM64(broadcast + 0x20) == 0) goto L_1EE0478;
            if (MEM64(MEM64(broadcast + 0x20) + 0x88) == 0) goto L_1EE0478;
            if (MEM64(MEM64(MEM64(broadcast + 0x20) + 0x88) + 0x168) == 0) {
                x24 = MEM64(MEM64(MEM64(broadcast + 0x20) + 0x88) + 0x168);
                goto L_1EE0138;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(broadcast + 0x20) + 0x88) + 0x168));
            if (x0 == 0) goto L_1EE0480;
            x24 = MEM64(MEM64(MEM64(broadcast + 0x20) + 0x88) + 0x168);
            L_1EE0138:
            if (MEM32(x23 + 0x18) <= 3) goto L_1EE047C;
            MEM64(x23 + 0x38) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x24);
            if ("\". " /* string literal */ == 0) {
                x1 = "\". " /* string literal */;
                goto L_1EE0188;
            }
            il2cpp_helper_0xB0EA84("\". " /* string literal */);
            if (x0 == 0) goto L_1EE0480;
            x1 = "\". " /* string literal */;
            x8 = "\". " /* string literal */;
            goto L_1EE018C;
            L_1EE0188:
            x8 = 0;
            L_1EE018C:
            if (MEM32(x23 + 0x18) <= 4) goto L_1EE047C;
            MEM64(x23 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x1);
            t5 = System.String.Concat(x23);
            System.Text.StringBuilder.Append(x21, t5);
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            if (x0 == 0) goto L_1EE0478;
            if ("I am moving to attack " /* string literal */ == 0) {
                x1 = "I am moving to attack " /* string literal */;
                x23 = x0;
                goto L_1EE0208;
            }
            il2cpp_helper_0xB0EA84("I am moving to attack " /* string literal */);
            if (x0 == 0) goto L_1EE0480;
            x1 = "I am moving to attack " /* string literal */;
            x23 = x0;
            x8 = "I am moving to attack " /* string literal */;
            goto L_1EE020C;
            L_1EE0208:
            x8 = 0;
            L_1EE020C:
            if (MEM32(x23 + 0x18) == 0) goto L_1EE047C;
            MEM64(x23 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x1);
            if (MEM64(broadcast + 0x68) == 0) {
                x0 = MEM64(broadcast + 0x68);
                goto L_1EE0478;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(broadcast + 0x68));
            if (t6 == 0) {
                x0 = t6;
                x24 = t6;
                goto L_1EE024C;
            }
            il2cpp_helper_0xB0EA84(t6);
            if (x0 == 0) goto L_1EE0480;
            x24 = t6;
            L_1EE024C:
            if (MEM32(x23 + 0x18) <= 1) goto L_1EE047C;
            MEM64(x23 + 0x28) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x24);
            if (" targets in the " /* string literal */ == 0) {
                x1 = " targets in the " /* string literal */;
                goto L_1EE029C;
            }
            il2cpp_helper_0xB0EA84(" targets in the " /* string literal */);
            if (x0 == 0) goto L_1EE0480;
            x1 = " targets in the " /* string literal */;
            x8 = " targets in the " /* string literal */;
            goto L_1EE02A0;
            L_1EE029C:
            x8 = 0;
            L_1EE02A0:
            if (MEM32(x23 + 0x18) <= 2) goto L_1EE047C;
            MEM64(x23 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x1);
            if (MEM64(broadcast + 0x70) == 0) goto L_1EE0478;
            if (MEM64(MEM64(broadcast + 0x70) + 0x20) == 0) goto L_1EE0478;
            if (MEM64(MEM64(MEM64(broadcast + 0x70) + 0x20) + 0xB0) == 0) {
                x24 = MEM64(MEM64(MEM64(broadcast + 0x70) + 0x20) + 0xB0);
                goto L_1EE02E4;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(broadcast + 0x70) + 0x20) + 0xB0));
            if (x0 == 0) goto L_1EE0480;
            x24 = MEM64(MEM64(MEM64(broadcast + 0x70) + 0x20) + 0xB0);
            L_1EE02E4:
            if (MEM32(x23 + 0x18) <= 3) goto L_1EE047C;
            MEM64(x23 + 0x38) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x24);
            if (" sector. Any friendly assistance would be appreciated." /* string literal */ == 0) {
                x1 = " sector. Any friendly assistance would be appreciated." /* string literal */;
                goto L_1EE0334;
            }
            il2cpp_helper_0xB0EA84(" sector. Any friendly assistance would be appreciated." /* string literal */);
            if (x0 == 0) goto L_1EE0480;
            x1 = " sector. Any friendly assistance would be appreciated." /* string literal */;
            x8 = " sector. Any friendly assistance would be appreciated." /* string literal */;
            goto L_1EE0338;
            L_1EE0334:
            x8 = 0;
            L_1EE0338:
            if (MEM32(x23 + 0x18) <= 4) goto L_1EE047C;
            MEM64(x23 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x1);
            t7 = System.String.Concat(x23);
            System.Text.StringBuilder.Append(x21, t7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EE0478;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x23 = x0;
                x24 = MEM64(broadcast + 0x20);
                x25 = MEM64(x20 + 0x88);
                goto L_1EE03AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x23 = x0;
            x24 = MEM64(broadcast + 0x20);
            x25 = MEM64(x20 + 0x88);
            L_1EE03AC:
            t8 = Pixelfactor.IP.UnitNamer.GetPilotNameShipAndFaction(x20, x24, x25);
            MEM64(x23 + 0x20) = t8;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), t8);
            MEM64(x23 + 0x60) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x60), x22);
            MEM64(x23 + 0x40) = MEM64(broadcast + 0x20);
            IL2CPP_WRITE_BARRIER((x23 + 0x40), MEM64(broadcast + 0x20));
            MEM64(x23 + 0x68) = MEM64(broadcast + 0x70);
            IL2CPP_WRITE_BARRIER((x23 + 0x68), MEM64(broadcast + 0x70));
            if (MEM64(broadcast + 0x70) == 0) goto L_1EE0478;
            MEM64(x23 + 0x70) = MEM64(MEM64(broadcast + 0x70) + 0x20);
            IL2CPP_WRITE_BARRIER((x23 + 0x70), MEM64(MEM64(broadcast + 0x70) + 0x20));
            if (MEM64(broadcast + 0x70) == 0) {
                x0 = MEM64(broadcast + 0x70);
                goto L_1EE0478;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(broadcast + 0x70)) + 0x1B8))(MEM64(broadcast + 0x70), MEM64(MEM64(MEM64(broadcast + 0x70)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64(x23 + 0x80) = f0;
            MEM64(x23 + 0x88) = f1;
            MEM32(x23 + 0x88) = f2;
            t10 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x168))(x21, MEM64(MEM64(x21) + 0x170), x2, x3, x4, x5, x6, x7);
            MEM64(x23 + 0x30) = t10;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), t10);
            MEM8(x23 + 0x10) = 1;
            return x23;
            L_1EE0478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EE047C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EE0480:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EE048C Offset: 0x1EE048C
        internal void OnPlayerReceivedBroadcastForAbandonedShip(Broadcast broadcast)
        {
            if ((*(0x3B0A912) & 1) != 0) {
                x0 = this;
                x1 = broadcast;
                x19 = this;
                x20 = broadcast;
                goto L_1EE04BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A912) = 1;
            L_1EE04BC:
            if (broadcast == 0) goto L_1EE056C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(broadcast + 0x30);
                goto L_1EE04DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(broadcast + 0x30);
            L_1EE04DC:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_1EE0560;
            if (MEM64(broadcast + 0x20) == 0) {
                x0 = MEM64(broadcast + 0x20);
                goto L_1EE056C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(broadcast + 0x20));
            if (t2 != 1) goto L_1EE0560;
            if (MEM64(broadcast + 0x20) == 0) {
                x0 = t2;
                goto L_1EE056C;
            }
            if (MEM64(MEM64(broadcast + 0x20) + 0x90) == 0) {
                x0 = MEM64(MEM64(broadcast + 0x20) + 0x90);
                goto L_1EE056C;
            }
            t3 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(MEM64(broadcast + 0x20) + 0x90));
            if (t3 > ?) goto L_1EE0560;
            t4 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GeneratePlayerMessageForBroadcastForAbandonedShip(x0, broadcast);
            if (this.engine == 0) {
                x0 = t4;
                goto L_1EE056C;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                x1 = t4;
                goto L_1EE056C;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), t4, 1, 0); // tail call
            return;
            L_1EE0560:
            return;
            L_1EE056C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE0570 Offset: 0x1EE0570
        internal PlayerActiveMessage GeneratePlayerMessageForBroadcastForAbandonedShip(Broadcast broadcast)
        {
            if ((*(0x3B0A913) & 1) != 0) {
                x0 = this;
                x1 = broadcast;
                x19 = broadcast;
                goto L_1EE0634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("\". Ship heavily damaged. Crew abandoning..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" aboard the \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Abandoning " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Received critical hull damage. Abandoning ship..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\". " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("This is " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("My vessel is heavily damaged and have decided to abandon the ship." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("This is the \"" /* string literal */);
            *(0x3B0A913) = 1;
            L_1EE0634:
            if (broadcast == 0) goto L_1EE09DC;
            if (MEM64(broadcast + 0x20) == 0) {
                x0 = MEM64(broadcast + 0x20);
                goto L_1EE09DC;
            }
            t1 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(MEM64(broadcast + 0x20), 1);
            if (MEM64(broadcast + 0x20) == 0) {
                x0 = t1;
                goto L_1EE09DC;
            }
            if (MEM64(MEM64(broadcast + 0x20) + 0x20) == 0) {
                x0 = t1;
                goto L_1EE09DC;
            }
            t2 = System.String.Concat("Abandoning " /* string literal */, t1, " in " /* string literal */, MEM64(MEM64(MEM64(broadcast + 0x20) + 0x20) + 0xB0));
            il2cpp_helper_0xB0EBB0(typeof(System.Text.StringBuilder));
            if (x0 == 0) goto L_1EE09DC;
            System.Text.StringBuilder.ctor(x0);
            t3 = UnityEngine.Random.Range(0, 3);
            if (t3 == 1) {
                x20 = x0;
                x21 = MEM64(broadcast + 0x30);
                x22 = t2;
                goto L_1EE070C;
            }
            if (t3 != 2) {
                x20 = x0;
                x21 = MEM64(broadcast + 0x30);
                x22 = t2;
                goto L_1EE071C;
            }
            if (MEM64(broadcast + 0x20) == 0) {
                x0 = t3;
                goto L_1EE09DC;
            }
            if (MEM64(MEM64(broadcast + 0x20) + 0x88) == 0) {
                x0 = t3;
                goto L_1EE09DC;
            }
            t4 = System.String.Concat("This is the \"" /* string literal */, MEM64(MEM64(MEM64(broadcast + 0x20) + 0x88) + 0x168), "\". Ship heavily damaged. Crew abandoning..." /* string literal */);
            x1 = t4;
            x20 = x0;
            x21 = MEM64(broadcast + 0x30);
            x22 = t2;
            goto L_1EE08DC;
            L_1EE070C:
            x1 = "Received critical hull damage. Abandoning ship..." /* string literal */;
            goto L_1EE08DC;
            L_1EE071C:
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_1EE09DC;
            if ("This is " /* string literal */ == 0) {
                x1 = "This is " /* string literal */;
                x23 = x0;
                goto L_1EE076C;
            }
            il2cpp_helper_0xB0EA84("This is " /* string literal */);
            if (x0 == 0) goto L_1EE09E4;
            x1 = "This is " /* string literal */;
            x23 = x0;
            x8 = "This is " /* string literal */;
            goto L_1EE0770;
            L_1EE076C:
            x8 = 0;
            L_1EE0770:
            if (MEM32(x23 + 0x18) == 0) goto L_1EE09E0;
            MEM64(x23 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x1);
            if (x21 == 0) goto L_1EE09DC;
            t5 = Pixelfactor.IP.Engine.Person.get_FullNameWithFullRank(x21);
            if (t5 == 0) {
                x0 = t5;
                x24 = t5;
                goto L_1EE07B0;
            }
            il2cpp_helper_0xB0EA84(t5);
            if (x0 == 0) goto L_1EE09E4;
            x24 = t5;
            L_1EE07B0:
            if (MEM32(x23 + 0x18) <= 1) goto L_1EE09E0;
            MEM64(x23 + 0x28) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x24);
            if (" aboard the \"" /* string literal */ == 0) {
                x1 = " aboard the \"" /* string literal */;
                goto L_1EE0800;
            }
            il2cpp_helper_0xB0EA84(" aboard the \"" /* string literal */);
            if (x0 == 0) goto L_1EE09E4;
            x1 = " aboard the \"" /* string literal */;
            x8 = " aboard the \"" /* string literal */;
            goto L_1EE0804;
            L_1EE0800:
            x8 = 0;
            L_1EE0804:
            if (MEM32(x23 + 0x18) <= 2) goto L_1EE09E0;
            MEM64(x23 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x1);
            if (MEM64(broadcast + 0x20) == 0) goto L_1EE09DC;
            if (MEM64(MEM64(broadcast + 0x20) + 0x88) == 0) goto L_1EE09DC;
            if (MEM64(MEM64(MEM64(broadcast + 0x20) + 0x88) + 0x168) == 0) {
                x24 = MEM64(MEM64(MEM64(broadcast + 0x20) + 0x88) + 0x168);
                goto L_1EE0848;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(broadcast + 0x20) + 0x88) + 0x168));
            if (x0 == 0) goto L_1EE09E4;
            x24 = MEM64(MEM64(MEM64(broadcast + 0x20) + 0x88) + 0x168);
            L_1EE0848:
            if (MEM32(x23 + 0x18) <= 3) goto L_1EE09E0;
            MEM64(x23 + 0x38) = x24;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), x24);
            if ("\". " /* string literal */ == 0) {
                x1 = "\". " /* string literal */;
                goto L_1EE0898;
            }
            il2cpp_helper_0xB0EA84("\". " /* string literal */);
            if (x0 == 0) goto L_1EE09E4;
            x1 = "\". " /* string literal */;
            x8 = "\". " /* string literal */;
            goto L_1EE089C;
            L_1EE0898:
            x8 = 0;
            L_1EE089C:
            if (MEM32(x23 + 0x18) <= 4) goto L_1EE09E0;
            MEM64(x23 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x23 + 0x40), x1);
            t6 = System.String.Concat(x23);
            System.Text.StringBuilder.Append(x20, t6);
            x1 = "My vessel is heavily damaged and have decided to abandon the ship." /* string literal */;
            L_1EE08DC:
            System.Text.StringBuilder.Append(x20, x1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EE09DC;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x23 = x0;
                x24 = MEM64(broadcast + 0x28);
                x25 = MEM64(broadcast + 0x20);
                goto L_1EE0924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x23 = x0;
            x24 = MEM64(broadcast + 0x28);
            x25 = MEM64(broadcast + 0x20);
            L_1EE0924:
            t7 = Pixelfactor.IP.UnitNamer.GetPilotNameShipAndFaction(x21, x25, x24);
            MEM64(x23 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), t7);
            MEM64(x23 + 0x60) = x22;
            IL2CPP_WRITE_BARRIER((x23 + 0x60), x22);
            MEM64(x23 + 0x40) = MEM64(broadcast + 0x20);
            IL2CPP_WRITE_BARRIER((x23 + 0x40), MEM64(broadcast + 0x20));
            if (MEM64(broadcast + 0x20) == 0) goto L_1EE09DC;
            MEM64(x23 + 0x48) = MEM64(MEM64(broadcast + 0x20) + 0x20);
            IL2CPP_WRITE_BARRIER((x23 + 0x48), MEM64(MEM64(broadcast + 0x20) + 0x20));
            if (MEM64(broadcast + 0x20) == 0) {
                x0 = MEM64(broadcast + 0x20);
                goto L_1EE09DC;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(broadcast + 0x20)) + 0x1B8))(MEM64(broadcast + 0x20), MEM64(MEM64(MEM64(broadcast + 0x20)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64(x23 + 0x50) = f0;
            MEM64(x23 + 0x58) = f1;
            MEM32(x23 + 0x58) = f2;
            t9 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x168))(x20, MEM64(MEM64(x20) + 0x170), x2, x3, x4, x5, x6, x7);
            MEM64(x23 + 0x30) = t9;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), t9);
            MEM8(x23 + 0x10) = 1;
            return x23;
            L_1EE09DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EE09E0:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EE09E4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EE09F0 Offset: 0x1EE09F0
        public void SendPlayerNotificationForNewStation(Unit unit)
        {
            if ((*(0x3B0A914) & 1) != 0) {
                x1 = unit;
                x20 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_1EE0A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT(" have completed construction of a new " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector. The coordinates of the station have been added to your database." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" constructs new " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in the " /* string literal */);
            *(0x3B0A914) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1EE0A80:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EE0DC4;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (unit == 0) goto L_1EE0DC4;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1EE0DC4;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(unit + 0xA8));
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1EE0DC4;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(unit + 0xA8));
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t2;
                goto L_1EE0DC4;
            }
            t3 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(unit + 0xE0), 0);
            t4 = System.String.Concat(t2, " constructs new " /* string literal */, t3);
            MEM64(x0 + 0x60) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t4);
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController) + 0xE0) != 0) {
                x19 = x0;
                x21 = x0;
                x22 = MEM64(unit + 0xA8);
                goto L_1EE0B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            x19 = x0;
            x21 = x0;
            x22 = MEM64(unit + 0xA8);
            L_1EE0B4C:
            t5 = Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.GetFaction_I_Or_We(x22, 1);
            if (x21 == 0) {
                x0 = t5;
                goto L_1EE0DC4;
            }
            if (t5 == 0) {
                x0 = t5;
                x22 = t5;
                goto L_1EE0B78;
            }
            il2cpp_helper_0xB0EA84(t5);
            if (x0 == 0) goto L_1EE0DCC;
            x22 = t5;
            L_1EE0B78:
            if (MEM32(x21 + 0x18) == 0) goto L_1EE0DC8;
            MEM64(x21 + 0x20) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x22);
            if (" have completed construction of a new " /* string literal */ == 0) {
                x1 = " have completed construction of a new " /* string literal */;
                goto L_1EE0BC4;
            }
            il2cpp_helper_0xB0EA84(" have completed construction of a new " /* string literal */);
            if (x0 == 0) goto L_1EE0DCC;
            x1 = " have completed construction of a new " /* string literal */;
            x8 = " have completed construction of a new " /* string literal */;
            goto L_1EE0BC8;
            L_1EE0BC4:
            x8 = 0;
            L_1EE0BC8:
            if (MEM32(x21 + 0x18) <= 1) goto L_1EE0DC8;
            MEM64(x21 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x1);
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_1EE0DC4;
            }
            t6 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(unit + 0xE0), 0);
            if (t6 == 0) {
                x0 = t6;
                x22 = t6;
                goto L_1EE0C10;
            }
            il2cpp_helper_0xB0EA84(t6);
            if (x0 == 0) goto L_1EE0DCC;
            x22 = t6;
            L_1EE0C10:
            if (MEM32(x21 + 0x18) <= 2) goto L_1EE0DC8;
            MEM64(x21 + 0x30) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x22);
            if (" in the " /* string literal */ == 0) {
                x1 = " in the " /* string literal */;
                goto L_1EE0C60;
            }
            il2cpp_helper_0xB0EA84(" in the " /* string literal */);
            if (x0 == 0) goto L_1EE0DCC;
            x1 = " in the " /* string literal */;
            x8 = " in the " /* string literal */;
            goto L_1EE0C64;
            L_1EE0C60:
            x8 = 0;
            L_1EE0C64:
            if (MEM32(x21 + 0x18) <= 3) goto L_1EE0DC8;
            MEM64(x21 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), x1);
            if (MEM64(unit + 0x20) == 0) goto L_1EE0DC4;
            if (MEM64(MEM64(unit + 0x20) + 0xB0) == 0) {
                x22 = MEM64(MEM64(unit + 0x20) + 0xB0);
                goto L_1EE0CA0;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(unit + 0x20) + 0xB0));
            if (x0 == 0) goto L_1EE0DCC;
            x22 = MEM64(MEM64(unit + 0x20) + 0xB0);
            L_1EE0CA0:
            if (MEM32(x21 + 0x18) <= 4) goto L_1EE0DC8;
            MEM64(x21 + 0x40) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), x22);
            if (" sector. The coordinates of the station have been added to your database." /* string literal */ == 0) {
                x1 = " sector. The coordinates of the station have been added to your database." /* string literal */;
                goto L_1EE0CF0;
            }
            il2cpp_helper_0xB0EA84(" sector. The coordinates of the station have been added to your database." /* string literal */);
            if (x0 == 0) goto L_1EE0DCC;
            x1 = " sector. The coordinates of the station have been added to your database." /* string literal */;
            x8 = " sector. The coordinates of the station have been added to your database." /* string literal */;
            goto L_1EE0CF4;
            L_1EE0CF0:
            x8 = 0;
            L_1EE0CF4:
            if (MEM32(x21 + 0x18) <= 5) goto L_1EE0DC8;
            MEM64(x21 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), x1);
            t7 = System.String.Concat(x21);
            MEM64(x19 + 0x30) = t7;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), t7);
            MEM8(x19 + 0x10) = 1;
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x19, unit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EE0D58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EE0D58:
            if (*(0x3B067FB) != 0) goto L_1EE0D78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EE0D78:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EE0D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EE0D8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EE0DC4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1EE0DC4;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), x19, 1, 0); // tail call
            return;
            L_1EE0DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EE0DC8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EE0DCC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EE0DD8 Offset: 0x1EE0DD8
        public void SendDistressCallToLocalPlayer(Unit attackedUnit, Faction attackedFaction, Unit attackingUnit, Faction sourceFaction)
        {
            if ((*(0x3B0A915) & 1) != 0) {
                x1 = attackedUnit;
                x19 = this;
                x2 = attackedFaction;
                x20 = attackedUnit;
                x21 = attackedFaction;
                x22 = sourceFaction;
                x23 = attackingUnit;
                x25 = &slot(typeof(System.Text.StringBuilder));
                x3 = attackingUnit;
                x4 = sourceFaction;
                goto L_1EE0F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT(" a bounty hunter" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" belonging to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" pirates" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("To all friendly pilots. I am under attack in the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" by" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("hostile targets" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ships" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" gang" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(". Please send immediate help." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("the " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Distress Call in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("hostile ships" /* string literal */);
            *(0x3B0A915) = 1;
            x25 = &slot(typeof(System.Text.StringBuilder));
            L_1EE0F04:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1EE1220;
            System.Text.StringBuilder.ctor(x0);
            t1 = System.Text.StringBuilder.Append(x0, "To all friendly pilots. I am under attack in the " /* string literal */);
            if (attackedUnit == 0) {
                x0 = t1;
                goto L_1EE1220;
            }
            if (MEM64(attackedUnit + 0x20) == 0) {
                x0 = t1;
                goto L_1EE1220;
            }
            System.Text.StringBuilder.Append(x0, MEM64(MEM64(attackedUnit + 0x20) + 0xB0));
            System.Text.StringBuilder.Append(x0, " sector" /* string literal */);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = x0;
                goto L_1EE0F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = x0;
            L_1EE0F80:
            t2 = UnityEngine.Object.op_Inequality(sourceFaction, 0);
            if ((t2 & 1) == 0) goto L_1EE10D4;
            t3 = System.Text.StringBuilder.Append(x24, " by" /* string literal */);
            if (sourceFaction == 0) {
                x0 = t3;
                goto L_1EE1220;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(sourceFaction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x25 = &slot(" " /* string literal */);
                x26 = &slot("hostile targets" /* string literal */);
                goto L_1EE0FF8;
            }
            if (MEM32(sourceFaction + 0x1B4) == 0x800) goto L_1EE1084;
            if (MEM32(sourceFaction + 0x1B4) == 0x40) goto L_1EE1084;
            if (MEM32(sourceFaction + 0x1B4) != 8) {
                x0 = t4;
                x25 = &slot(" " /* string literal */);
                x26 = &slot("hostile targets" /* string literal */);
                goto L_1EE1094;
            }
            x8 = &slot(" a bounty hunter" /* string literal */);
            goto L_1EE108C;
            L_1EE0FF8:
            if (attackingUnit == 0) goto L_1EE1220;
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(attackingUnit);
            t6 = System.String.Concat(MEM64(x25), MEM64((t5 == 1 ? &slot("ships" /* string literal */) : x26)), " belonging to " /* string literal */);
            System.Text.StringBuilder.Append(x24, t6);
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(sourceFaction);
            if (MEM32(sourceFaction + 0x1B4) != 0x800) {
                x1 = t7;
                goto L_1EE10C8;
            }
            t8 = System.String.Concat("the " /* string literal */, t7, " gang" /* string literal */);
            x0 = t8;
            goto L_1EE10C4;
            L_1EE1084:
            x8 = &slot(" pirates" /* string literal */);
            L_1EE108C:
            x1 = MEM64(x8);
            goto L_1EE10C8;
            L_1EE1094:
            if (x23 == 0) goto L_1EE1220;
            t9 = Pixelfactor.IP.Engine.Unit.get_UnitType(x23);
            t10 = System.String.Concat(MEM64(x25), MEM64((t9 == 1 ? &slot("hostile ships" /* string literal */) : x26)));
            x0 = t10;
            L_1EE10C4:
            x1 = x0;
            L_1EE10C8:
            System.Text.StringBuilder.Append(x24, x1);
            L_1EE10D4:
            System.Text.StringBuilder.Append(x24, ". Please send immediate help." /* string literal */);
            t11 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x168))(x24, MEM64(MEM64(x24) + 0x170), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EE1220;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            if (MEM64(attackedUnit + 0x20) == 0) goto L_1EE1220;
            t12 = System.String.Concat("Distress Call in " /* string literal */, MEM64(MEM64(attackedUnit + 0x20) + 0xB0));
            MEM64(x0 + 0x60) = t12;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t12);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = x0;
                x23 = t11;
                x24 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_1EE1174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = x0;
            x23 = t11;
            x24 = &slot(typeof(Pixelfactor.IP.UnitNamer));
            L_1EE1174:
            t13 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(attackedUnit);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x24 = t13;
                goto L_1EE1198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x24 = t13;
            L_1EE1198:
            t14 = Pixelfactor.IP.UnitNamer.GetPilotNameShipAndFaction(x24, attackedUnit, attackedFaction);
            MEM64(x22 + 0x20) = t14;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), t14);
            MEM64(x22 + 0x30) = x23;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x23);
            MEM8(x22 + 0x10) = 1;
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSenderUnitAndPosition(x22, attackedUnit);
            if (this.engine == 0) goto L_1EE1220;
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1EE1220;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(this.engine + 0x4B0), x22, 1, 0); // tail call
            return;
            L_1EE1220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE1224 Offset: 0x1EE1224
        public void .ctor()
        {
            if ((*(0x3B0A916) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>));
                goto L_1EE128C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>));
            IL2CPP_RUNTIME_CLASS_INIT("Computer" /* string literal */);
            *(0x3B0A916) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>));
            L_1EE128C:
            this.CooldownTimeBeforeHostileNotifactions = 0x41a00000;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EE139C;
            System.Collections.Generic.List<UniverseEventsNotifierController.AttackInfo>.ctor(x0);
            this.recentlyAttackedPlayerUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, float>));
            if (x0 == 0) goto L_1EE139C;
            System.Collections.Generic.Dictionary<int, float>.ctor(x0, 10);
            this.lastTimeSatellitePickedUpHostile = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, float>));
            if (x0 == 0) goto L_1EE139C;
            System.Collections.Generic.Dictionary<int, float>.ctor(x0, 10);
            this.lastTimePlayerFleetSentNotifications = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, float>));
            if (x0 == 0) goto L_1EE139C;
            System.Collections.Generic.Dictionary<int, float>.ctor(x0, 0x64);
            this.lastTimeHostileUnitDetected = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            this.TimeBetweenHostileTargetNotifications = 0x42f00000;
            this.lastTimeScannedByOther = *(0x2B423D0);
            this.DefaultFromText = "Computer" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x60), "Computer" /* string literal */);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1EE139C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE13A0 Offset: 0x1EE13A0
        private static void .cctor()
        {
            if ((*(0x3B0A917) & 1) != 0) {
                x20 = &slot(typeof(string[]));
                goto L_1EE1400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController));
            IL2CPP_RUNTIME_CLASS_INIT("Your attack against {TargetProperty} in our sector is not authorized. Stop immediately or face the consequences." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Your attacks against {TargetProperty} in our sector must stop immediately. You will not receive this warning again." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cease all your attacks against {TargetProperty} in our sector immediately." /* string literal */);
            *(0x3B0A917) = 1;
            x20 = &slot(typeof(string[]));
            L_1EE1400:
            il2cpp_helper_0xB0E9F0(MEM64(x20));
            if (x0 == 0) goto L_1EE153C;
            if ("Your attack against {TargetProperty} in our sector is not authorized. Stop immediately or face the consequences." /* string literal */ == 0) {
                x1 = "Your attack against {TargetProperty} in our sector is not authorized. Stop immediately or face the consequences." /* string literal */;
                x19 = x0;
                goto L_1EE1448;
            }
            il2cpp_helper_0xB0EA84("Your attack against {TargetProperty} in our sector is not authorized. Stop immediately or face the consequences." /* string literal */);
            if (x0 == 0) goto L_1EE1530;
            x1 = "Your attack against {TargetProperty} in our sector is not authorized. Stop immediately or face the consequences." /* string literal */;
            x19 = x0;
            x8 = "Your attack against {TargetProperty} in our sector is not authorized. Stop immediately or face the consequences." /* string literal */;
            goto L_1EE144C;
            L_1EE1448:
            x8 = 0;
            L_1EE144C:
            if (MEM32(x19 + 0x18) == 0) goto L_1EE152C;
            MEM64(x19 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x1);
            if ("Cease all your attacks against {TargetProperty} in our sector immediately." /* string literal */ == 0) {
                x1 = "Cease all your attacks against {TargetProperty} in our sector immediately." /* string literal */;
                goto L_1EE1494;
            }
            il2cpp_helper_0xB0EA84("Cease all your attacks against {TargetProperty} in our sector immediately." /* string literal */);
            if (x0 == 0) goto L_1EE1530;
            x1 = "Cease all your attacks against {TargetProperty} in our sector immediately." /* string literal */;
            x8 = "Cease all your attacks against {TargetProperty} in our sector immediately." /* string literal */;
            goto L_1EE1498;
            L_1EE1494:
            x8 = 0;
            L_1EE1498:
            if (MEM32(x19 + 0x18) <= 1) goto L_1EE152C;
            MEM64(x19 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x1);
            if ("Your attacks against {TargetProperty} in our sector must stop immediately. You will not receive this warning again." /* string literal */ == 0) {
                x1 = "Your attacks against {TargetProperty} in our sector must stop immediately. You will not receive this warning again." /* string literal */;
                goto L_1EE14E4;
            }
            il2cpp_helper_0xB0EA84("Your attacks against {TargetProperty} in our sector must stop immediately. You will not receive this warning again." /* string literal */);
            if (x0 == 0) goto L_1EE1530;
            x1 = "Your attacks against {TargetProperty} in our sector must stop immediately. You will not receive this warning again." /* string literal */;
            x8 = "Your attacks against {TargetProperty} in our sector must stop immediately. You will not receive this warning again." /* string literal */;
            goto L_1EE14E8;
            L_1EE14E4:
            x8 = 0;
            L_1EE14E8:
            if (MEM32(x19 + 0x18) <= 2) goto L_1EE152C;
            MEM64(x19 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x1);
            MEM64(MEM64(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController) + 0xB8)) = x19;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController) + 0xB8), x19); // tail call
            return;
            L_1EE152C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EE1530:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1EE153C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
