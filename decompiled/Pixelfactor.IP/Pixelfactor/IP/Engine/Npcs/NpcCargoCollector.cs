// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Npcs
// TypeDefIndex: 1737
// ============================================================================
namespace Pixelfactor.IP.Engine.Npcs
{
    public class NpcCargoCollector
    {
        // ---- Fields ----
        private double nextCheckTime; // 0x10
        private TractorTurretComponent tractorTurretComponent; // 0x18
        public NpcPilot Npc; // 0x20
        private Queue<Cargo> cargoTargetQueue; // 0x28
        private Cargo bestCargoToCollect; // 0x30
        private Nullable<float> bestCargoToCollectScore; // 0x38
        public const float RequiredFreeSpaceUnitsToSearch = 1;

        // ---- Methods ----

        // RVA: 0x2068F14 Offset: 0x2068F14
        public void Update()
        {
            if ((*(0x3B0B6AC) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2068F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Cargo>.get_Count()));
            *(0x3B0B6AC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2068F68:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.bestCargoToCollect;
                goto L_2068F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.bestCargoToCollect;
            L_2068F7C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2068FB4;
            }
            t2 = UnityEngine.Time.get_time();
            if (this.Npc == 0) goto L_2069170;
            if (t2 <= MEM32(this.Npc + 0x90)) goto L_2068FB4;
            Pixelfactor.IP.Engine.Npcs.NpcCargoCollector.FireTurretIfAble(this);
            L_2068FB4:
            if (this.cargoTargetQueue == 0) goto L_2069170;
            if (MEM32(this.cargoTargetQueue + 0x20) < 1) goto L_2068FE0;
            Pixelfactor.IP.Engine.Npcs.NpcCargoCollector.ContinueScoringCache(this); // tail call
            return;
            L_2068FE0:
            t3 = UnityEngine.Time.get_time();
            if (this.nextCheckTime >= 0) goto L_206915C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.tractorTurretComponent;
                goto L_2069010;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.tractorTurretComponent;
            L_2069010:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) goto L_2069048;
            if (this.Npc == 0) {
                x0 = t4;
                goto L_2069170;
            }
            if (MEM64(this.Npc + 0x20) == 0) {
                x0 = t4;
                goto L_2069170;
            }
            MEM64(x20) = MEM64(MEM64(this.Npc + 0x20) + 0x160);
            IL2CPP_WRITE_BARRIER(x20, MEM64(MEM64(this.Npc + 0x20) + 0x160));
            goto L_206905C;
            L_2069048:
            t5 = Pixelfactor.IP.Engine.Npcs.NpcCargoCollector.IsReadyToStartSearching(this);
            if ((t5 & 1) == 0) goto L_206905C;
            Pixelfactor.IP.Engine.Npcs.NpcCargoCollector.PerformScan(this);
            L_206905C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2069074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2069074:
            if (*(0x3B07B16) != 0) goto L_2069094;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2069094:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20690A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20690A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2069170;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2069170;
            if (this.Npc == 0) {
                x0 = this.Npc;
                goto L_2069170;
            }
            t6 = Pixelfactor.IP.Engine.NpcPilot.get_IsInCombat(this.Npc);
            if ((t6 & 1) == 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200);
                goto L_206910C;
            }
            t7 = UnityEngine.Random.get_value();
            if (t7 >= 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200);
                goto L_206910C;
            }
            t8 = UnityEngine.Time.get_time();
            t9 = UnityEngine.Random.Range(0, x1);
            f0 = (t8 + t9);
            goto L_2069154;
            L_206910C:
            t10 = UnityEngine.Time.get_time();
            if (x20 == 0) goto L_2069170;
            if (this.Npc == 0) goto L_2069170;
            if (MEM64(this.Npc + 0xE0) == 0) goto L_2069170;
            f0 = (t10 + (MEM32(x20 + 0x18) + ((MEM32(x20 + 0x1C) - MEM32(x20 + 0x18)) * (MEM32(MEM64(this.Npc + 0xE0) + 0x18) >= 0 ? min(MEM32(MEM64(this.Npc + 0xE0) + 0x18), ?) : 0))));
            L_2069154:
            this.nextCheckTime = ((int)(f0));
            L_206915C:
            return;
            L_2069170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20692D8 Offset: 0x20692D8
        private void ContinueScoringCache()
        {
            if ((*(0x3B0B6AD) & 1) != 0) {
                x19 = this;
                goto L_206932C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Cargo>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Cargo>.get_Count()));
            *(0x3B0B6AD) = 1;
            L_206932C:
            if (this.cargoTargetQueue == 0) {
                x0 = this.cargoTargetQueue;
                goto L_20693D4;
            }
            t1 = System.Collections.Generic.Queue<object>.Dequeue(this.cargoTargetQueue);
            t2 = Pixelfactor.IP.Engine.Npcs.NpcCargoCollector.ScorePotentialTarget(this, t1);
            if ((t2 & 0xff) == 0) {
                x0 = t2;
                goto L_20693A0;
            }
            if (this.bestCargoToCollectScore == 0) {
                x20 = t1;
                x21 = t2;
                goto L_2069388;
            }
            if (MEM32(this + 0x3C) >= 0) {
                x0 = t2;
                goto L_20693A0;
            }
            if ((this.bestCargoToCollectScore & 0xff) == 0) {
                x0 = t2;
                goto L_20693A0;
            }
            x20 = t1;
            x21 = t2;
            L_2069388:
            this.bestCargoToCollect = x20;
            IL2CPP_WRITE_BARRIER((this + 0x30), x20);
            MEM64((this + 0x30) + 0x8) = x21;
            L_20693A0:
            if (this.cargoTargetQueue == 0) goto L_20693D4;
            if (MEM32(this.cargoTargetQueue + 0x20) == 0) goto L_20693C0;
            return;
            L_20693C0:
            Pixelfactor.IP.Engine.Npcs.NpcCargoCollector.FireTurretIfAble(this); // tail call
            return;
            L_20693D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20693D8 Offset: 0x20693D8
        private bool IsReadyToStartSearching()
        {
            if (this.Npc == 0) {
                x0 = this;
                goto L_2069410;
            }
            if (MEM64(this.Npc + 0x20) == 0) goto L_2069410;
            if (MEM64(MEM64(this.Npc + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.Npc + 0x20) + 0xC8);
                goto L_2069410;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(MEM64(MEM64(this.Npc + 0x20) + 0xC8));
            return (t1 >= ? ? 1 : 0);
            L_2069410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20697D4 Offset: 0x20697D4
        private Nullable<float> ScorePotentialTarget(Cargo cargo)
        {
            if ((*(0x3B0B6AE) & 1) != 0) {
                x0 = this;
                x1 = cargo;
                x19 = cargo;
                x20 = this;
                goto L_2069824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6AE) = 1;
            L_2069824:
            if (cargo == 0) goto L_2069A20;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(cargo + 0x18);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2069844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(cargo + 0x18);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2069844:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_2069A04;
            if (MEM8(cargo + 0x28) == 0) goto L_20698FC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = MEM64(cargo + 0x30);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_206987C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = MEM64(cargo + 0x30);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206987C:
            if (*(0x3B067FB) != 0) goto L_206989C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206989C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20698B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20698B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2069A20;
            if (this.Npc == 0) goto L_2069A20;
            if (MEM64(this.Npc + 0xE0) == 0) goto L_2069A20;
            if ((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) - f8) < 0) goto L_2069A04;
            L_20698FC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_206990C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_206990C:
            t2 = UnityEngine.Object.op_Inequality(cargo, 0);
            if ((t2 & 1) == 0) goto L_2069A04;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(cargo + 0x40);
                goto L_2069934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(cargo + 0x40);
            L_2069934:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2069A04;
            if (MEM64(cargo + 0x40) == 0) {
                x0 = t3;
                goto L_2069A20;
            }
            if (MEM8(MEM64(cargo + 0x40) + 0x30) == 0) goto L_2069A04;
            if (MEM32(cargo + 0x38) < 1) goto L_2069A04;
            if (this.Npc == 0) {
                x0 = t3;
                goto L_2069A20;
            }
            if (MEM64(this.Npc + 0x20) == 0) {
                x0 = t3;
                goto L_2069A20;
            }
            if (MEM64(MEM64(this.Npc + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.Npc + 0x20) + 0xC8);
                goto L_2069A20;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(MEM64(MEM64(this.Npc + 0x20) + 0xC8), MEM64(cargo + 0x18));
            if ((MEM32(cargo + 0x38) < t4 ? MEM32(cargo + 0x38) : t4) < 1) goto L_2069A04;
            if (this.Npc == 0) {
                x0 = this.Npc;
                goto L_2069A20;
            }
            t5 = Pixelfactor.IP.Engine.NpcPilot.get_Faction(this.Npc);
            t6 = Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoHelper.CalculateCargoOwnership(cargo, t5);
            if (this.Npc == 0) {
                x0 = t6;
                goto L_2069A20;
            }
            t7 = Pixelfactor.IP.Engine.NpcPilot.ScoreCargoToCollect(this.Npc, MEM64(cargo + 0x40), MEM64(cargo + 0x18), (MEM32(cargo + 0x38) < t4 ? MEM32(cargo + 0x38) : t4), t6);
            if (t7 <= 0) goto L_2069A04;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_2069A0C;
            L_2069A04:
            local_8 = 0;
            x0 = 0;
            L_2069A0C:
            return x0;
            L_2069A20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2069A24 Offset: 0x2069A24
        private void OnFinishedSearching()
        {
            Pixelfactor.IP.Engine.Npcs.NpcCargoCollector.FireTurretIfAble(this); // tail call
            return;
        }

        // RVA: 0x2069174 Offset: 0x2069174
        private void FireTurretIfAble()
        {
            if ((*(0x3B0B6AF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20691A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6AF) = 1;
            L_20691A4:
            if (this.Npc == 0) goto L_20692D4;
            if (MEM64(this.Npc + 0x18) == 0) goto L_20692D4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.bestCargoToCollect;
                x21 = MEM8(MEM64(this.Npc + 0x18) + 0x18);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20691D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.bestCargoToCollect;
            x21 = MEM8(MEM64(this.Npc + 0x18) + 0x18);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20691D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20692C4;
            if (this.bestCargoToCollect == 0) {
                x0 = t1;
                goto L_20692D4;
            }
            if (MEM64(this.bestCargoToCollect + 0x40) == 0) {
                x0 = t1;
                goto L_20692D4;
            }
            if (MEM8(MEM64(this.bestCargoToCollect + 0x40) + 0x30) == 0) goto L_20692C4;
            if (this.Npc == 0) {
                x0 = t1;
                goto L_20692D4;
            }
            if (MEM64(this.Npc + 0x20) == 0) {
                x0 = t1;
                goto L_20692D4;
            }
            if (MEM64(MEM64(this.Npc + 0x20) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.Npc + 0x20) + 0xC8);
                goto L_20692D4;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(MEM64(MEM64(this.Npc + 0x20) + 0xC8), MEM64(this.bestCargoToCollect + 0x18));
            if (t2 < 1) goto L_20692C4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.tractorTurretComponent;
                goto L_2069240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.tractorTurretComponent;
            L_2069240:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20692C4;
            if (x21 == 0) {
                x0 = this.tractorTurretComponent;
                goto L_206929C;
            }
            if (this.tractorTurretComponent == 0) {
                x0 = this.tractorTurretComponent;
                goto L_20692D4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.tractorTurretComponent) + 0x2E8))(this.tractorTurretComponent, MEM64(MEM64(this.tractorTurretComponent) + 0x2F0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_20692C4;
            x0 = t4;
            L_2069274:
            if (this.bestCargoToCollect == 0) goto L_20692D4;
            if (this.tractorTurretComponent == 0) {
                x0 = this.tractorTurretComponent;
                goto L_20692D4;
            }
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(this.tractorTurretComponent, MEM64(this.bestCargoToCollect + 0x40)); // tail call
            L_206929C:
            if (this.bestCargoToCollect == 0) goto L_20692D4;
            if (x0 == 0) goto L_20692D4;
            t5 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x2F8))(x0, MEM64(this.bestCargoToCollect + 0x40), 0, MEM64(MEM64(x0) + 0x300), x4, x5, x6, x7);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_2069274;
            }
            L_20692C4:
            return;
            L_20692D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2069414 Offset: 0x2069414
        private void PerformScan()
        {
            if ((*(0x3B0B6B0) & 1) != 0) {
                x19 = this;
                goto L_2069498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Cargo>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Cargo>.Enqueue()));
            *(0x3B0B6B0) = 1;
            L_2069498:
            if (this.tractorTurretComponent == 0) {
                x0 = this.tractorTurretComponent;
                goto L_20697CC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.tractorTurretComponent) + 0x2E8))(this.tractorTurretComponent, MEM64(MEM64(this.tractorTurretComponent) + 0x2F0), x2, x3, x4, x5, x6, x7);
            this.bestCargoToCollect = 0;
            IL2CPP_WRITE_BARRIER((this + 0x30), 0);
            MEM64((this + 0x30) + 0x8) = 0;
            if (MEM64((this + 0x30) - 0x8) == 0) {
                x0 = MEM64((this + 0x30) - 0x8);
                goto L_20697CC;
            }
            System.Collections.Generic.Queue<object>.Clear(MEM64((this + 0x30) - 0x8));
            if ((t1 & 1) == 0) goto L_20697A4;
            if (*(0x3B0666F) != 0) goto L_2069508;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2069508:
            if (this.Npc == 0) goto L_20697CC;
            if (MEM64(this.Npc + 0x18) == 0) goto L_20697CC;
            if (MEM8(MEM64(this.Npc + 0x18) + 0x18) == 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2069594;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                x20 = MEM64(MEM64(this.Npc + 0x18) + 0xC0);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2069554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            x20 = MEM64(MEM64(this.Npc + 0x18) + 0xC0);
            x23 = &slot(typeof(UnityEngine.Object));
            L_2069554:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2069594;
            if (this.Npc == 0) {
                x0 = t2;
                goto L_20697CC;
            }
            if (MEM64(this.Npc + 0x18) == 0) {
                x0 = t2;
                goto L_20697CC;
            }
            if (MEM64(MEM64(this.Npc + 0x18) + 0xC0) == 0) {
                x0 = MEM64(MEM64(this.Npc + 0x18) + 0xC0);
                goto L_20697CC;
            }
            UnityEngine.Rigidbody.get_velocity(MEM64(MEM64(this.Npc + 0x18) + 0xC0));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_2069594:
            if (this.tractorTurretComponent == 0) {
                x0 = this.tractorTurretComponent;
                goto L_20697CC;
            }
            t3 = UnityEngine.Component.get_transform(this.tractorTurretComponent);
            if (t3 == 0) {
                x0 = t3;
                goto L_20697CC;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (this.tractorTurretComponent == 0) {
                x0 = t4;
                goto L_20697CC;
            }
            if (MEM64(this.tractorTurretComponent + 0x78) == 0) {
                x0 = t4;
                goto L_20697CC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = MEM32(MEM64(this.tractorTurretComponent + 0x78) + 0xE0);
                f14 = f2;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20695F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f11 = f0;
            f12 = f1;
            f13 = MEM32(MEM64(this.tractorTurretComponent + 0x78) + 0xE0);
            f14 = f2;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20695F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_2069610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_2069610:
            if (*(0x3B07B16) != 0) goto L_2069630;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2069630:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2069644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2069644:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20697CC;
            t5 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D0));
            t6 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t5, 2, 0, x4);
            if (t6 < 1) goto L_20697A4;
            x20 = t6;
            x25 = 0;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x27 = &slot(methodof(System.Collections.Generic.Queue<Cargo>.Enqueue()));
            L_20696BC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20696D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20696D0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20697CC;
            if (x25 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_20697D0;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20);
                goto L_20697CC;
            }
            t7 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t7;
                goto L_2069714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t7;
            L_2069714:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_2069798;
            if (x21 == 0) {
                x0 = t8;
                goto L_20697CC;
            }
            if (MEM8(x21 + 0x30) == 0) goto L_2069798;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x80);
                goto L_2069748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21 + 0x80);
            L_2069748:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) goto L_2069798;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xD0);
                goto L_2069770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21 + 0xD0);
            L_2069770:
            t10 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t10 & 1) == 0) goto L_2069798;
            if (this.cargoTargetQueue == 0) {
                x0 = this.cargoTargetQueue;
                goto L_20697CC;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.cargoTargetQueue, MEM64(x21 + 0x80));
            L_2069798:
            if (x20 != (x25 + 1)) {
                x25 = (x25 + 1);
                goto L_20696BC;
            }
            L_20697A4:
            return;
            L_20697CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20697D0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2069A28 Offset: 0x2069A28
        public void .ctor()
        {
            if ((*(0x3B0B6B1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<Cargo>));
                goto L_2069A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Cargo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Cargo>));
            *(0x3B0B6B1) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<Cargo>));
            L_2069A68:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2069AB0;
            System.Collections.Generic.Queue<object>.ctor(x0, 8);
            this.cargoTargetQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2069AB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
