// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2221
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public interface ICommsStage
    {
        // ---- Methods ----

        public abstract ICommsMessage get_Message();

        public abstract ICommsHandler get_Handler();

        public abstract IEnumerable<ICommsStageOption> GetOptions();

        public abstract void SetVisible(bool visible);

        public abstract void Show(ICommsController commsController);

        public abstract void Finish(ICommsController commsController);
    }
}
