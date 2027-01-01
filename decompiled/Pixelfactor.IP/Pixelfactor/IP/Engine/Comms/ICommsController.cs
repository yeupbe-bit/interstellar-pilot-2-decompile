// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2218
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public interface ICommsController
    {
        // ---- Methods ----

        public abstract void ChangeStage(ICommsStage newStage);

        public abstract void Dismiss();

        public abstract ICommsStage get_CommsStage();

        public abstract ICommsStageOptionGroup get_OptionGroupFilter();

        public abstract void set_OptionGroupFilter(ICommsStageOptionGroup value);

        public abstract ICommsHandler get_CommsHandler();

        public abstract int get_NumStagesShownFromCommsHandler();

        public abstract void RefreshStageOptions();

        public abstract void GoToHandlerDefaultStage();
    }
}
