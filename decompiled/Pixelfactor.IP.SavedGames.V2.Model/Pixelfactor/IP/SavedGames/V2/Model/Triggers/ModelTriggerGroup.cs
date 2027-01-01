// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Triggers
// TypeDefIndex: 9935
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Triggers
{
    public class ModelTriggerGroup
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private float <EvaluateFrequency>k__BackingField; // 0x14
        private bool <FireAndDisable>k__BackingField; // 0x18
        private bool <IsActive>k__BackingField; // 0x19
        private double <NextEvaluationTime>k__BackingField; // 0x20
        private int <FireCount>k__BackingField; // 0x28
        private int <MaxFireCount>k__BackingField; // 0x2C
        private TriggerMaxFiredAction <MaxFiredAction>k__BackingField; // 0x30
        private List<ModelTrigger> <Triggers>k__BackingField; // 0x38
        private List<ModelAction> <Actions>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5D044 Offset: 0x1E5D044
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5D04C Offset: 0x1E5D04C
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D054 Offset: 0x1E5D054
        public float get_EvaluateFrequency()
        {
            return this;
        }

        // RVA: 0x1E5D05C Offset: 0x1E5D05C
        public void set_EvaluateFrequency(float value)
        {
            this.<EvaluateFrequency>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5D064 Offset: 0x1E5D064
        public bool get_FireAndDisable()
        {
            return this.<FireAndDisable>k__BackingField;
        }

        // RVA: 0x1E5D06C Offset: 0x1E5D06C
        public void set_FireAndDisable(bool value)
        {
            this.<FireAndDisable>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5D078 Offset: 0x1E5D078
        public bool get_IsActive()
        {
            return this.<IsActive>k__BackingField;
        }

        // RVA: 0x1E5D080 Offset: 0x1E5D080
        public void set_IsActive(bool value)
        {
            this.<IsActive>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5D08C Offset: 0x1E5D08C
        public double get_NextEvaluationTime()
        {
            return this;
        }

        // RVA: 0x1E5D094 Offset: 0x1E5D094
        public void set_NextEvaluationTime(double value)
        {
            this.<NextEvaluationTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5D09C Offset: 0x1E5D09C
        public int get_FireCount()
        {
            return this.<FireCount>k__BackingField;
        }

        // RVA: 0x1E5D0A4 Offset: 0x1E5D0A4
        public void set_FireCount(int value)
        {
            this.<FireCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D0AC Offset: 0x1E5D0AC
        public int get_MaxFireCount()
        {
            return this.<MaxFireCount>k__BackingField;
        }

        // RVA: 0x1E5D0B4 Offset: 0x1E5D0B4
        public void set_MaxFireCount(int value)
        {
            this.<MaxFireCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D0BC Offset: 0x1E5D0BC
        public TriggerMaxFiredAction get_MaxFiredAction()
        {
            return this.<MaxFiredAction>k__BackingField;
        }

        // RVA: 0x1E5D0C4 Offset: 0x1E5D0C4
        public void set_MaxFiredAction(TriggerMaxFiredAction value)
        {
            this.<MaxFiredAction>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5D0CC Offset: 0x1E5D0CC
        public List<ModelTrigger> get_Triggers()
        {
            return this.<Triggers>k__BackingField;
        }

        // RVA: 0x1E5D0D4 Offset: 0x1E5D0D4
        public void set_Triggers(List<ModelTrigger> value)
        {
            this.<Triggers>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5D0DC Offset: 0x1E5D0DC
        public List<ModelAction> get_Actions()
        {
            return this.<Actions>k__BackingField;
        }

        // RVA: 0x1E5D0E4 Offset: 0x1E5D0E4
        public void set_Actions(List<ModelAction> value)
        {
            this.<Actions>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5D0EC Offset: 0x1E5D0EC
        public void .ctor()
        {
            if ((*(0x3B0A3C2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ModelTrigger>));
                goto L_1E5D144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelAction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelTrigger>));
            *(0x3B0A3C2) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ModelTrigger>));
            L_1E5D144:
            this.<EvaluateFrequency>k__BackingField = 0x3f800000;
            this.<FireAndDisable>k__BackingField = 0x101;
            this.<MaxFiredAction>k__BackingField = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E5D1D8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Triggers>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelAction>));
            if (x0 == 0) goto L_1E5D1D8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Actions>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5D1D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
