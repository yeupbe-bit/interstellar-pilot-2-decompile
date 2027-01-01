// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2058
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Fleet_SetOrder : EngineAction
    {
        // ---- Fields ----
        public Fleet Fleet; // 0x18
        public FleetOrder Objective; // 0x20

        // ---- Methods ----

        // RVA: 0x21110A0 Offset: 0x21110A0
        public override ActionType get_Type()
        {
            return 0x4ee8;
        }

        // RVA: 0x21110A8 Offset: 0x21110A8
        public override void Execute()
        {
            if ((*(0x3B0BCED) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21110F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} Cannot set objective because group or target is null. Group: {1} Objective {2}" /* string literal */);
            *(0x3B0BCED) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21110F4:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Fleet;
                goto L_2111114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Fleet;
            L_2111114:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2111198;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Objective;
                goto L_211113C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Objective;
            L_211113C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2111198;
            if (this.Objective == 0) {
                x0 = this.Objective;
                goto L_21111EC;
            }
            t3 = Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.CreateActiveFleetOrder(this.Objective);
            if (this.Fleet == 0) {
                x0 = t3;
                goto L_21111EC;
            }
            Pixelfactor.IP.Engine.Fleet.set_ActiveOrder(this.Fleet, t3);
            if (this.Fleet == 0) goto L_21111EC;
            if (MEM64(this.Fleet + 0x110) == 0) {
                x0 = MEM64(this.Fleet + 0x110);
                goto L_21111EC;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.Init(MEM64(this.Fleet + 0x110)); // tail call
            return;
            L_2111198:
            t4 = System.String.Format("{0} Cannot set objective because group or target is null. Group: {1} Objective {2}" /* string literal */, this, this.Fleet, this.Objective);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t4;
                goto L_21111D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t4;
            L_21111D4:
            UnityEngine.Debug.LogWarning(x20, this); // tail call
            return;
            L_21111EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21111F0 Offset: 0x21111F0
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIGroupId(writer, this.Fleet);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIObjectiveId(writer, this.Objective); // tail call
            return;
        }

        // RVA: 0x2111230 Offset: 0x2111230
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFleetFromId(reader, engine);
            this.Fleet = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadAIObjectiveFromId(reader, engine);
            this.Objective = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2); // tail call
            return;
        }

        // RVA: 0x2111294 Offset: 0x2111294
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
