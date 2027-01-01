// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Dialog
// TypeDefIndex: 2101
// ============================================================================
namespace Pixelfactor.IP.Engine.Dialog
{
    public class AdvDialogMessage : MonoBehaviour
    {
        // ---- Fields ----
        public AdvDialogType DialogType; // 0x18
        public string Message; // 0x20
        private string <SingularVersion>k__BackingField; // 0x28
        private string <PluralVersion>k__BackingField; // 0x30
        private bool <HasSingularPluralVariants>k__BackingField; // 0x38
        public float MinAggression; // 0x3C
        public float MaxAggression; // 0x40
        public float MinGreed; // 0x44
        public float MaxGreed; // 0x48
        public float MinVirtue; // 0x4C
        public float MaxVirtue; // 0x50
        public float MinOpinion; // 0x54
        public float MaxOpinion; // 0x58
        public float MinProperness; // 0x5C
        public float MaxProperness; // 0x60
        public bool ExcludeFreelancer; // 0x64

        // ---- Methods ----

        // RVA: 0x2118074 Offset: 0x2118074
        public string get_SingularVersion()
        {
            return this.<SingularVersion>k__BackingField;
        }

        // RVA: 0x211807C Offset: 0x211807C
        public void set_SingularVersion(string value)
        {
            this.<SingularVersion>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x2118084 Offset: 0x2118084
        public string get_PluralVersion()
        {
            return this.<PluralVersion>k__BackingField;
        }

        // RVA: 0x211808C Offset: 0x211808C
        public void set_PluralVersion(string value)
        {
            this.<PluralVersion>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x2118094 Offset: 0x2118094
        public bool get_HasSingularPluralVariants()
        {
            return this.<HasSingularPluralVariants>k__BackingField;
        }

        // RVA: 0x211809C Offset: 0x211809C
        public void set_HasSingularPluralVariants(bool value)
        {
            this.<HasSingularPluralVariants>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x21179D8 Offset: 0x21179D8
        public void Compile()
        {
            if ((*(0x3B0BD23) & 1) != 0) {
                x19 = this;
                goto L_2117A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT("my" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{me_or_us}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("our" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("me" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("us" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("I" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("We" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{my_or_our}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{I_or_We}" /* string literal */);
            *(0x3B0BD23) = 1;
            L_2117A74:
            if (this.Message == 0) {
                x0 = this.Message;
                goto L_2117B98;
            }
            t1 = System.String.Contains(this.Message, "{" /* string literal */);
            if ((t1 & 1) == 0) goto L_2117B88;
            if (this.Message == 0) {
                x0 = this.Message;
                goto L_2117B98;
            }
            t2 = System.String.Replace(this.Message, "{I_or_We}" /* string literal */, "I" /* string literal */);
            if (t2 == 0) {
                x0 = t2;
                goto L_2117B98;
            }
            t3 = System.String.Replace(t2, "{my_or_our}" /* string literal */, "my" /* string literal */);
            if (t3 == 0) {
                x0 = t3;
                goto L_2117B98;
            }
            t4 = System.String.Replace(t3, "{me_or_us}" /* string literal */, "me" /* string literal */);
            this.<SingularVersion>k__BackingField = t4;
            IL2CPP_WRITE_BARRIER((this + 0x28), t4);
            if (MEM64((this + 0x28) - 0x8) == 0) {
                x0 = MEM64((this + 0x28) - 0x8);
                goto L_2117B98;
            }
            t5 = System.String.Replace(MEM64((this + 0x28) - 0x8), "{I_or_We}" /* string literal */, "We" /* string literal */);
            if (t5 == 0) {
                x0 = t5;
                goto L_2117B98;
            }
            t6 = System.String.Replace(t5, "{my_or_our}" /* string literal */, "our" /* string literal */);
            if (t6 == 0) {
                x0 = t6;
                goto L_2117B98;
            }
            t7 = System.String.Replace(t6, "{me_or_us}" /* string literal */, "us" /* string literal */);
            this.<PluralVersion>k__BackingField = t7;
            IL2CPP_WRITE_BARRIER((this + 0x30), t7);
            MEM8((this + 0x30) + 0x8) = 1;
            L_2117B88:
            return;
            L_2117B98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21180A8 Offset: 0x21180A8
        public void .ctor()
        {
            this.MaxAggression = 0x3f800000;
            this.MaxGreed = 0x3f800000;
            this.MaxOpinion = 0x3f800000;
            this.MaxVirtue = *(0x2B44E08);
            this.MaxProperness = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
