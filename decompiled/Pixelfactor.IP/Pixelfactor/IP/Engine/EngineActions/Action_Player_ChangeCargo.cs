// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2073
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Player_ChangeCargo : EngineAction
    {
        // ---- Fields ----
        public CargoClass CargoClass; // 0x18
        public bool IgnoreCapacity; // 0x20
        public int Quantity; // 0x24

        // ---- Methods ----

        // RVA: 0x2112AEC Offset: 0x2112AEC
        public override ActionType get_Type()
        {
            return 0x2774;
        }

        // RVA: 0x2112AF4 Offset: 0x2112AF4
        public override void Execute()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            t2 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_2112B60;
            }
            if (MEM64(t2 + 0x4B0) == 0) {
                x0 = t2;
                goto L_2112B60;
            }
            if (MEM64(MEM64(t2 + 0x4B0) + 0x48) == 0) {
                x0 = t2;
                goto L_2112B60;
            }
            if (t1 == 0) {
                x0 = t2;
                goto L_2112B60;
            }
            Pixelfactor.IP.Engine.EngineASX.TransferToPlayerCargoWithMsg(t1, MEM64(MEM64(MEM64(t2 + 0x4B0) + 0x48) + 0x68), this.CargoClass, this.Quantity, this.IgnoreCapacity); // tail call
            return;
            L_2112B60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2112B64 Offset: 0x2112B64
        public void .ctor()
        {
            this.IgnoreCapacity = 1;
            this.Quantity = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
