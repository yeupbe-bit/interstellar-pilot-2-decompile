// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2137
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class ComponentBayType : MonoBehaviour
    {
        // ---- Fields ----
        public int UniqueId; // 0x18
        public bool UseCustomBayNames; // 0x1C
        public BayType BayType; // 0x20
        public string FriendlyName; // 0x28
        public bool IgnoreInTradeUI; // 0x30
        public int OrderInTradeUI; // 0x34
        public bool ShowInInfoUI; // 0x38

        // ---- Methods ----

        // RVA: 0x2123B24 Offset: 0x2123B24
        public virtual string GetIconSpriteName()
        {
            if ((*(0x3B0BD9E) & 1) != 0) {
                x19 = this;
                x20 = &slot("{0}Bay" /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.BayType));
                goto L_2123B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.BayType));
            IL2CPP_RUNTIME_CLASS_INIT("{0}Bay" /* string literal */);
            *(0x3B0BD9E) = 1;
            x20 = &slot("{0}Bay" /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.BayType));
            L_2123B70:
            local_c = this.BayType;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0);
            return t1;
        }

        // RVA: 0x2123BA8 Offset: 0x2123BA8
        public void .ctor()
        {
            this.BayType = 6;
            this.OrderInTradeUI = 0x3e8;
            this.ShowInInfoUI = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
