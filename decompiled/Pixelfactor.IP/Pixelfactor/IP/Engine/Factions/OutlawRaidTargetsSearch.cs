// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2020
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class OutlawRaidTargetsSearch
    {
        // ---- Fields ----
        private Fleet <Fleet>k__BackingField; // 0x10
        private FactionAIOutlaw <OutlawModule>k__BackingField; // 0x18
        private float <TotalSearchScore>k__BackingField; // 0x20
        private Nullable<OutlawRaidTargetsSearchItem> <BestTarget>k__BackingField; // 0x28
        private Queue<Unit> targetSearchQueue; // 0x38
        private Faction faction; // 0x40
        private float bestScore; // 0x48

        // ---- Methods ----

        // RVA: 0x2107D28 Offset: 0x2107D28
        public Fleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x2107D30 Offset: 0x2107D30
        private void set_Fleet(Fleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2107D38 Offset: 0x2107D38
        public FactionAIOutlaw get_OutlawModule()
        {
            return this.<OutlawModule>k__BackingField;
        }

        // RVA: 0x2107D40 Offset: 0x2107D40
        private void set_OutlawModule(FactionAIOutlaw value)
        {
            this.<OutlawModule>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2107D48 Offset: 0x2107D48
        public float get_TotalSearchScore()
        {
            return this;
        }

        // RVA: 0x2107D50 Offset: 0x2107D50
        private void set_TotalSearchScore(float value)
        {
            this.<TotalSearchScore>k__BackingField = f0;
            return;
        }

        // RVA: 0x2107D58 Offset: 0x2107D58
        public Nullable<OutlawRaidTargetsSearchItem> get_BestTarget()
        {
            return this.<BestTarget>k__BackingField;
        }

        // RVA: 0x2107D64 Offset: 0x2107D64
        public void set_BestTarget(Nullable<OutlawRaidTargetsSearchItem> value)
        {
            MEM64(this + 0x30) = x2;
            MEM64((this + 0x30) - 0x8) = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), 0); // tail call
            return;
        }

        // RVA: 0x2107D74 Offset: 0x2107D74
        public static OutlawRaidTargetsSearch Initialize(FactionAIOutlaw outlawModule, Fleet fleet)
        {
            if ((*(0x3B0BCA3) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = outlawModule;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch));
                goto L_2107DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch));
            *(0x3B0BCA3) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch));
            L_2107DB0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2107E28;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = fleet;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), fleet);
            if (fleet == 0) goto L_2107E28;
            MEM64(x0 + 0x40) = MEM64(fleet + 0x148);
            IL2CPP_WRITE_BARRIER((x0 + 0x40), MEM64(fleet + 0x148));
            MEM64(x0 + 0x18) = outlawModule;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), outlawModule);
            Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch.Init(x0);
            MEM32(x0 + 0x20) = (MEM32(x0 + 0x20) + MEM32(fleet + 0x178));
            return x0;
            L_2107E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2107E34 Offset: 0x2107E34
        private void Init()
        {
            if ((*(0x3B0BCA4) & 1) != 0) {
                x19 = this;
                goto L_2107EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Unit>));
            *(0x3B0BCA4) = 1;
            L_2107EC0:
            if (this.<Fleet>k__BackingField == 0) {
                x0 = this.<Fleet>k__BackingField;
                goto L_21080FC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.<Fleet>k__BackingField) + 0x1B8))(this.<Fleet>k__BackingField, MEM64(MEM64(this.<Fleet>k__BackingField) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this.<Fleet>k__BackingField + 0x20) == 0) {
                x0 = t1;
                goto L_21080FC;
            }
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(MEM64(this.<Fleet>k__BackingField + 0x20), 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2107F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2107F18:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_2107F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_2107F34:
            if (*(0x3B07B16) != 0) goto L_2107F54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2107F54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2107F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2107F68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21080FC;
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2BC));
            t3 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t2, 2, 0, x4);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<Unit>));
            if (x0 == 0) goto L_21080FC;
            System.Collections.Generic.Queue<object>.ctor(x0, (t3 << 1));
            this.targetSearchQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            if (t3 < 1) goto L_21080D8;
            x20 = t3;
            x21 = (this + 0x38);
            x26 = 0;
            x27 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_2108014:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_2108028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_2108028:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_21080FC;
            if (x26 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_2108100;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x26) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x26) + 0x20);
                goto L_21080FC;
            }
            t4 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x26) + 0x20));
            if (t4 == 0) {
                x0 = t4;
                goto L_21080FC;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = t4;
                x23 = MEM64(t4 + 0xA8);
                goto L_2108070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = t4;
            x23 = MEM64(t4 + 0xA8);
            L_2108070:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) goto L_21080CC;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = t5;
                goto L_21080FC;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA8);
                x24 = MEM64(this.<Fleet>k__BackingField + 0x148);
                goto L_21080A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = MEM64(x22 + 0xA8);
            x24 = MEM64(this.<Fleet>k__BackingField + 0x148);
            L_21080A4:
            t6 = UnityEngine.Object.op_Inequality(x23, x24);
            if ((t6 & 1) == 0) goto L_21080CC;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_21080FC;
            }
            System.Collections.Generic.Queue<object>.Enqueue(MEM64(x21), x22);
            L_21080CC:
            if (x20 != (x26 + 1)) {
                x26 = (x26 + 1);
                goto L_2108014;
            }
            L_21080D8:
            return;
            L_21080FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2108100:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2108104 Offset: 0x2108104
        public void ProcessSearch()
        {
            if ((*(0x3B0BCA5) & 1) != 0) {
                x19 = this;
                goto L_2108148;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.get_Count()));
            *(0x3B0BCA5) = 1;
            L_2108148:
            if (this.targetSearchQueue == 0) {
                x0 = this.targetSearchQueue;
                goto L_21081D0;
            }
            if (MEM32(this.targetSearchQueue + 0x20) < 1) goto L_21081C4;
            t1 = System.Collections.Generic.Queue<object>.Dequeue(this.targetSearchQueue);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_210818C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_210818C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21081C4;
            if (x20 == 0) {
                x0 = t2;
                goto L_21081D0;
            }
            if (MEM8(x20 + 0x30) == 0) goto L_21081C4;
            Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch.ConsiderUnitForAttack(this, x20, this.<Fleet>k__BackingField); // tail call
            return;
            L_21081C4:
            return;
            L_21081D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2108824 Offset: 0x2108824
        public bool get_IsSearching()
        {
            if ((*(0x3B0BCA6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2108850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.get_Count()));
            *(0x3B0BCA6) = 1;
            L_2108850:
            if (this.targetSearchQueue == 0) goto L_2108870;
            return (MEM32(this.targetSearchQueue + 0x20) > 0 ? 1 : 0);
            L_2108870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21081D4 Offset: 0x21081D4
        private void ConsiderUnitForAttack(Unit detected, Fleet ourFleet)
        {
            if ((*(0x3B0BCA7) & 1) != 0) {
                x0 = this;
                x1 = detected;
                x19 = this;
                x2 = ourFleet;
                x20 = detected;
                x21 = ourFleet;
                goto L_2108270;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<OutlawRaidTargetsSearchItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<OutlawRaidTargetsSearchItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BCA7) = 1;
            L_2108270:
            local_18 = 0;
            if (detected == 0) goto L_2108820;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(detected + 0xA8);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2108294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(detected + 0xA8);
            x26 = &slot(typeof(UnityEngine.Object));
            L_2108294:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) != 0) goto L_21087F4;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(detected + 0xA8);
                x23 = this.faction;
                goto L_21082C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(detected + 0xA8);
            x23 = this.faction;
            L_21082C0:
            t2 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t2 & 1) != 0) goto L_21087F4;
            if (ourFleet == 0) {
                x0 = t2;
                goto L_2108820;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(ourFleet);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t3;
                goto L_21082FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t3;
            L_21082FC:
            t4 = UnityEngine.Object.op_Equality(detected, x22);
            if ((t4 & 1) != 0) goto L_21087F4;
            if (this.faction == 0) {
                x0 = t4;
                goto L_2108820;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_2108820;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredUsingDefaultDiscoveryAge(MEM64(this.faction + 0xA0), detected);
            if ((t5 & 1) == 0) goto L_21087F4;
            t6 = Pixelfactor.IP.Engine.Unit.get_IsDocked(detected);
            if ((t6 & 1) != 0) goto L_21087F4;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_2108820;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetEffectiveOpinionOrNull(this.faction, MEM64(detected + 0xA8));
            if ((t7 >> 32) >= 0) {
                f10 = (t7 >> 32);
                f9 = ?;
                goto L_2108388;
            }
            t8 = Pixelfactor.IP.Engine.Unit.get_CombatRating(detected);
            this.<TotalSearchScore>k__BackingField = (this.<TotalSearchScore>k__BackingField - t8);
            f10 = (t7 >> 32);
            f9 = ?;
            goto L_2108390;
            L_2108388:
            if (f10 > f9) goto L_21087F4;
            L_2108390:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21083A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21083A8:
            if (*(0x3B07B16) != 0) {
                x27 = 0x3b07000;
                goto L_21083C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x27 = 0x3b07000;
            L_21083C8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_21083DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_21083DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2108820;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2108820;
            t9 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(detected);
            if (t9 == 0) {
                x0 = t9;
                goto L_2108820;
            }
            if (this.<Fleet>k__BackingField == 0) {
                x0 = this.<Fleet>k__BackingField;
                goto L_2108820;
            }
            t10 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this.<Fleet>k__BackingField);
            if (this.<OutlawModule>k__BackingField == 0) {
                x0 = t10;
                goto L_2108820;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionAIOutlaw.TryConsiderUnitForAttack(this.<OutlawModule>k__BackingField, t10, detected);
            if ((t11 & 1) == 0) goto L_21087F4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                f11 = MEM32(t9 + 0x3C);
                x24 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x90);
                goto L_2108454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            f11 = MEM32(t9 + 0x3C);
            x24 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x90);
            L_2108454:
            t12 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottedByPlayer(detected);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_2108530;
            }
            if (this.<Fleet>k__BackingField == 0) {
                x0 = this.<Fleet>k__BackingField;
                goto L_2108820;
            }
            t13 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this.<Fleet>k__BackingField);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t13;
                goto L_210848C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t13;
            L_210848C:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_2108530;
            }
            if (this.<Fleet>k__BackingField == 0) {
                x0 = t14;
                goto L_2108820;
            }
            if (MEM8(this.<Fleet>k__BackingField + 0x160) != 0) {
                x0 = t14;
                goto L_2108530;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21084C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21084C8:
            if (*(0x3B067FB) != 0) goto L_21084E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21084E8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21084FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21084FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2108820;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = this.<Fleet>k__BackingField;
                goto L_2108820;
            }
            t15 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this.<Fleet>k__BackingField);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x160) == 0) {
                x0 = t15;
                goto L_2108820;
            }
            Pixelfactor.IP.Scenarios.UniverseEventsNotifier.UniverseEventsNotifierController.NotifyPlayerScannedByOther(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x160), t15);
            L_2108530:
            if (x24 == 0) goto L_2108820;
            if (f11 < 0) goto L_21087F4;
            if (this.faction == 0) goto L_2108820;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(detected + 0x20);
                x23 = MEM64(this.faction + 0x70);
                goto L_2108560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(detected + 0x20);
            x23 = MEM64(this.faction + 0x70);
            L_2108560:
            t16 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t16 & 1) == 0) goto L_21086C4;
            t17 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(detected);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t17;
                goto L_2108598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t17;
            L_2108598:
            if (MEM8(x27 + 0xB16) != 0) goto L_21085B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_21085B4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_21085C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_21085C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2108820;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x170) == 0) goto L_2108820;
            if (x22 == 0) goto L_2108820;
            t18 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetVolumeOf(x22, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x170) + 0x50));
            t19 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(detected);
            if (t19 == 0) {
                x0 = t19;
                goto L_2108820;
            }
            t20 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(t19);
            if ((t18 / t20) > *(0x2ADDD88)) goto L_21087F4;
            t21 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(detected);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f12 = *(0x2ADDD88);
                x22 = t21;
                goto L_2108644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f12 = *(0x2ADDD88);
            x22 = t21;
            L_2108644:
            if (MEM8(x27 + 0xB16) != 0) goto L_2108660;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_2108660:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_2108674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_2108674:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2108820;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x170) == 0) goto L_2108820;
            if (x22 == 0) goto L_2108820;
            t22 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetVolumeOf(x22, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x170) + 0x58));
            t23 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(detected);
            if (t23 == 0) {
                x0 = t23;
                goto L_2108820;
            }
            t24 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(t23);
            if ((t22 / t24) > f12) goto L_21087F4;
            L_21086C4:
            t25 = Pixelfactor.IP.Engine.Unit.get_UnitType(detected);
            this.<TotalSearchScore>k__BackingField = (this.<TotalSearchScore>k__BackingField + (MEM32(x24 + 0x20) * ((f11 / MEM32(x24[(t25 == 2 ? 0x34 : 0x30)])) >= 0 ? min((f11 / MEM32(x24[(t25 == 2 ? 0x34 : 0x30)])), ?) : 0)));
            t26 = Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch.AddScoreBasedOnTargetFaction(t25, MEM64(detected + 0xA8));
            t27 = UnityEngine.Random.get_value();
            if (MEM64(detected + 0xA8) == 0) goto L_2108820;
            if (MEM32(MEM64(detected + 0xA8) + 0x150) >= 0) {
                f8 = ((MEM32(x24 + 0x3C) + (t26 + (((MEM32(x24 + 0x20) * ((f11 / MEM32(x24[(t25 == 2 ? 0x34 : 0x30)])) >= 0 ? min((f11 / MEM32(x24[(t25 == 2 ? 0x34 : 0x30)])), ?) : 0)) - (MEM32(x24 + 0x1C) * f10)) / (MEM32(x24 + 0x20) + MEM32(x24 + 0x1C))))) + (t27 * MEM32(x24 + 0x40)));
                goto L_2108780;
            }
            f8 = (((MEM32(x24 + 0x3C) + (t26 + (((MEM32(x24 + 0x20) * ((f11 / MEM32(x24[(t25 == 2 ? 0x34 : 0x30)])) >= 0 ? min((f11 / MEM32(x24[(t25 == 2 ? 0x34 : 0x30)])), ?) : 0)) - (MEM32(x24 + 0x1C) * f10)) / (MEM32(x24 + 0x20) + MEM32(x24 + 0x1C))))) + (t27 * MEM32(x24 + 0x40))) + (((f9 - MEM32(MEM64(detected + 0xA8) + 0x150)) * ?) * *(0x2ADDD84)));
            L_2108780:
            if (f8 < 0) goto L_21087F4;
            t28 = Pixelfactor.IP.Engine.Factions.OutlawRaidTargetsSearch.IsTargetBelowCombatRatingForAttack(this, ourFleet, detected);
            if ((t28 & 1) == 0) goto L_21087F4;
            if (this.<BestTarget>k__BackingField == 0) {
                x0 = t28;
                goto L_21087B0;
            }
            if (f8 <= this.bestScore) goto L_21087F4;
            x0 = t28;
            L_21087B0:
            local_18 = detected;
            IL2CPP_WRITE_BARRIER((sp + 0x18), detected);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<OutlawRaidTargetsSearchItem>.ctor(sp, detected);
            this.<BestTarget>k__BackingField = 0;
            IL2CPP_WRITE_BARRIER((this + 0x30), 0);
            this.bestScore = f8;
            L_21087F4:
            return;
            L_2108820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2108874 Offset: 0x2108874
        private float AddScoreBasedOnTargetFaction(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_21088C0;
            }
            if (MEM32(faction + 0x1B4) <= 0x80) {
                x8 = MEM32(faction + 0x1B4);
                goto L_21088A4;
            }
            if (MEM32(faction + 0x1B4) == 0x800) goto L_21088B8;
            if (MEM32(faction + 0x1B4) == 2) goto L_21088B8;
            goto L_21088B4;
            L_21088A4:
            if (x8 == 0x40) goto L_21088B8;
            if (x8 == 0x80) goto L_21088B8;
            L_21088B4:
            L_21088B8:
            return this;
            L_21088C0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x21088C4 Offset: 0x21088C4
        private bool IsTargetBelowCombatRatingForAttack(Fleet ourFleet, Unit target)
        {
            if ((*(0x3B0BCA8) & 1) != 0) {
                x0 = this;
                x1 = ourFleet;
                x19 = this;
                x2 = target;
                x20 = target;
                x21 = ourFleet;
                goto L_210890C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BCA8) = 1;
            L_210890C:
            if (ourFleet == 0) goto L_21089FC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                f9 = MEM32(ourFleet + 0x178);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2108934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            f9 = MEM32(ourFleet + 0x178);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2108934:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(target);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_2108958;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_2108958:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2108978;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_21089FC;
            }
            f0 = MEM32(x21 + 0x178);
            x0 = t2;
            goto L_21089A8;
            L_2108978:
            if (target == 0) goto L_21089FC;
            t3 = Pixelfactor.IP.Engine.Unit.get_CombatRating(target);
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(target);
            f0 = (t4 == 2 ? (t3 * ?) : t3);
            x0 = t4;
            L_21089A8:
            if (f0 <= 0) goto L_21089DC;
            if (this.faction == 0) goto L_21089FC;
            if ((f9 / f0) < 0) goto L_21089E4;
            L_21089DC:
            x0 = 1;
            goto L_21089E8;
            L_21089E4:
            x0 = 0;
            L_21089E8:
            return x0;
            L_21089FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2107E2C Offset: 0x2107E2C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
