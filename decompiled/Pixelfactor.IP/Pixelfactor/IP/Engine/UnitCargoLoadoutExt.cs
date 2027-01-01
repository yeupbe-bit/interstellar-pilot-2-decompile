// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1192
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitCargoLoadoutExt : UnitCargoLoadout
    {
        // ---- Fields ----
        public bool AutoApply; // 0x2C
        public Unit Unit; // 0x30

        // ---- Methods ----

        // RVA: 0x1F48BA0 Offset: 0x1F48BA0
        private void Update()
        {
            if ((*(0x3B0AD52) & 1) != 0) {
                x19 = this;
                goto L_1F48BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD52) = 1;
            L_1F48BCC:
            if (this.AutoApply == 0) goto L_1F48C0C;
            Pixelfactor.IP.Engine.UnitCargoLoadout.Apply(this, this.Unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1F48BF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1F48BF8:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_1F48C0C:
            return;
        }

        // RVA: 0x1F48C18 Offset: 0x1F48C18
        public void .ctor()
        {
            this.AutoApply = 1;
            Pixelfactor.IP.Engine.UnitCargoLoadout.ctor(this); // tail call
            return;
        }
    }
}
