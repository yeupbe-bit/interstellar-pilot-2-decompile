// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2222
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public interface ICommsStageOption
    {
        // ---- Methods ----

        public abstract string get_OptionText();

        public abstract int get_NumberTimesSelected();

        public abstract void set_NumberTimesSelected(int value);

        public abstract void Select(ICommsController commsController);

        public abstract ICommsStageOptionGroup get_OptionGroup();

        public abstract void set_OptionGroup(ICommsStageOptionGroup value);
    }
}
