// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1714
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public class SaveGameWriterParams
    {
        // ---- Fields ----
        private int <SaveGameCount>k__BackingField; // 0x10
        private bool <IsAutoSave>k__BackingField; // 0x14

        // ---- Methods ----

        // RVA: 0x20635C4 Offset: 0x20635C4
        public int get_SaveGameCount()
        {
            return this.<SaveGameCount>k__BackingField;
        }

        // RVA: 0x20635CC Offset: 0x20635CC
        public void set_SaveGameCount(int value)
        {
            this.<SaveGameCount>k__BackingField = value;
            return;
        }

        // RVA: 0x20635D4 Offset: 0x20635D4
        public bool get_IsAutoSave()
        {
            return this.<IsAutoSave>k__BackingField;
        }

        // RVA: 0x20635DC Offset: 0x20635DC
        public void set_IsAutoSave(bool value)
        {
            this.<IsAutoSave>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x20635E8 Offset: 0x20635E8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
