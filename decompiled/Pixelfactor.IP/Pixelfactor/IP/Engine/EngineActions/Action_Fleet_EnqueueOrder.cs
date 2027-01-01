// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2057
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Fleet_EnqueueOrder : EngineAction
    {
        // ---- Fields ----
        public Fleet Fleet; // 0x18
        public FleetOrder Objective; // 0x20

        // ---- Methods ----

        // RVA: 0x2110ECC Offset: 0x2110ECC
        public override ActionType get_Type()
        {
            return 0x4e20;
        }

        // RVA: 0x2110ED4 Offset: 0x2110ED4
        public override void Execute()
        {
            if ((*(0x3B0BCEC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2110F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} Cannot Add objective because group or target is null. Group: {1} Objective {2}" /* string literal */);
            *(0x3B0BCEC) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2110F20:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Fleet;
                goto L_2110F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Fleet;
            L_2110F40:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2110F9C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Objective;
                goto L_2110F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Objective;
            L_2110F68:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2110F9C;
            if (this.Fleet == 0) {
                x0 = this.Fleet;
                goto L_2110FF0;
            }
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(this.Fleet, this.Objective, 1); // tail call
            return;
            L_2110F9C:
            t3 = System.String.Format("{0} Cannot Add objective because group or target is null. Group: {1} Objective {2}" /* string literal */, this, this.Fleet, this.Objective);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                goto L_2110FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            L_2110FD8:
            UnityEngine.Debug.LogWarning(x20, this); // tail call
            return;
            L_2110FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2110FF4 Offset: 0x2110FF4
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIGroupId(writer, this.Fleet);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIObjectiveId(writer, this.Objective); // tail call
            return;
        }

        // RVA: 0x2111034 Offset: 0x2111034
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

        // RVA: 0x2111098 Offset: 0x2111098
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
