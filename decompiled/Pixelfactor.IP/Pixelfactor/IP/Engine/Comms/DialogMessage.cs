// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2213
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public class DialogMessage : MonoBehaviour, ICommsMessage
    {
        // ---- Fields ----
        public int UniqueId; // 0x18
        public string Text; // 0x20
        public int TimesConfirmed; // 0x28
        public bool AllowShow; // 0x2C

        // ---- Methods ----

        // RVA: 0x213657C Offset: 0x213657C
        public string get_MessageText()
        {
            return this.Text;
        }

        // RVA: 0x2136584 Offset: 0x2136584
        public virtual void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if (writer == 0) {
                x0 = this;
                x1 = writer;
                x2 = engine;
                goto L_21365AC;
            }
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_21365AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21365B0 Offset: 0x21365B0
        public virtual void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = this;
                x1 = reader;
                x2 = engine;
                goto L_21365E0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), engine, x3, x4, x5, x6, x7);
            this.TimesConfirmed = t1;
            return;
            L_21365E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21365E4 Offset: 0x21365E4
        public void Confirm()
        {
            this.TimesConfirmed = (this.TimesConfirmed + 1);
            return;
        }

        // RVA: 0x21365F4 Offset: 0x21365F4
        public void AutoNameGameObject()
        {
            if ((*(0x3B0BE5F) & 1) != 0) {
                x19 = this;
                x20 = &slot("DialogMessage_" /* string literal */);
                goto L_2136628;
            }
            IL2CPP_RUNTIME_CLASS_INIT("DialogMessage_" /* string literal */);
            *(0x3B0BE5F) = 1;
            x20 = &slot("DialogMessage_" /* string literal */);
            L_2136628:
            if (this.Text == 0) {
                x20 = MEM64(x20);
                goto L_2136658;
            }
            t1 = System.String.Substring(this.Text, 0, (MEM32(this.Text + 0x10) < 5 ? MEM32(this.Text + 0x10) : 5));
            x1 = t1;
            x20 = MEM64(x20);
            goto L_213665C;
            L_2136658:
            x1 = 0;
            L_213665C:
            t2 = System.String.Concat(x20, x1);
            UnityEngine.Object.set_name(this, t2); // tail call
            return;
        }

        // RVA: 0x2136680 Offset: 0x2136680
        public void .ctor()
        {
            this.UniqueId = -1;
            this.AllowShow = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
