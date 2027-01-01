// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scratchcard.UI
// TypeDefIndex: 971
// ============================================================================
namespace Pixelfactor.IP.Scratchcard.UI
{
    public class ScratchcardPrizeItem : MonoBehaviour
    {
        // ---- Fields ----
        public Text Label; // 0x18
        public SpriteSineColor ActivatedGameObject; // 0x20
        private ScratchcardPrize prize; // 0x28
        public Image Image; // 0x30

        // ---- Methods ----

        // RVA: 0x1ED130C Offset: 0x1ED130C
        public ScratchcardPrize get_Prize()
        {
            return this.prize;
        }

        // RVA: 0x1ED1314 Offset: 0x1ED1314
        public void set_Prize(ScratchcardPrize value)
        {
            this.prize = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1ED131C Offset: 0x1ED131C
        public void Refresh()
        {
            if ((*(0x3B0A89B) & 1) != 0) {
                x19 = this;
                goto L_1ED1348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A89B) = 1;
            L_1ED1348:
            if (this.ActivatedGameObject == 0) {
                x0 = this.ActivatedGameObject;
                goto L_1ED13C8;
            }
            Pixelfactor.IP.UI.SpriteSineColor.Reset(this.ActivatedGameObject);
            if (this.ActivatedGameObject == 0) {
                x0 = this.ActivatedGameObject;
                goto L_1ED13C8;
            }
            UnityEngine.Behaviour.set_enabled(this.ActivatedGameObject, 0);
            if (this.prize == 0) goto L_1ED13C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.Label;
                x20 = MEM32(this.prize + 0x18);
                goto L_1ED1394;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.Label;
            x20 = MEM32(this.prize + 0x18);
            L_1ED1394:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 0);
            if (x19 == 0) {
                x0 = t1;
                goto L_1ED13C8;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1ED13C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED13CC Offset: 0x1ED13CC
        public void HighlightWin()
        {
            if (this.ActivatedGameObject == 0) {
                x0 = this.ActivatedGameObject;
                goto L_1ED13FC;
            }
            Pixelfactor.IP.UI.SpriteSineColor.Reset(this.ActivatedGameObject);
            if (this.ActivatedGameObject == 0) {
                x0 = this.ActivatedGameObject;
                goto L_1ED13FC;
            }
            UnityEngine.Behaviour.set_enabled(this.ActivatedGameObject, 1); // tail call
            return;
            L_1ED13FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED1400 Offset: 0x1ED1400
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
