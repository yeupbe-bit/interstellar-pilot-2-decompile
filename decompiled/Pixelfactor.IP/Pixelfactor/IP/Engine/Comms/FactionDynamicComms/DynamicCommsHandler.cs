// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2224
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public class DynamicCommsHandler : ICommsHandler
    {
        // ---- Fields ----
        private bool isEnabled; // 0x10
        private DynamicCommsInitialStage initialStage; // 0x18
        private Faction <OwnerFaction>k__BackingField; // 0x20
        private Person <OwnerPilot>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x21373A8 Offset: 0x21373A8
        public bool get_IsEnabled()
        {
            return this.isEnabled;
        }

        // RVA: 0x21373B0 Offset: 0x21373B0
        public void set_IsEnabled(bool value)
        {
            this.isEnabled = (value & 1);
            return;
        }

        // RVA: 0x21373BC Offset: 0x21373BC
        public Faction get_OwnerFaction()
        {
            return this.<OwnerFaction>k__BackingField;
        }

        // RVA: 0x21373C4 Offset: 0x21373C4
        public void set_OwnerFaction(Faction value)
        {
            this.<OwnerFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x21373CC Offset: 0x21373CC
        public Person get_OwnerPilot()
        {
            return this.<OwnerPilot>k__BackingField;
        }

        // RVA: 0x21373D4 Offset: 0x21373D4
        public void set_OwnerPilot(Person value)
        {
            this.<OwnerPilot>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x21373DC Offset: 0x21373DC
        public ICommsStage GetStage()
        {
            if (this.initialStage == 0) {
                x0 = this.initialStage;
                goto L_2137404;
            }
            MEM64(this.initialStage + 0x10) = this;
            IL2CPP_WRITE_BARRIER((this.initialStage + 0x10), this);
            return this.initialStage;
            L_2137404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2137408 Offset: 0x2137408
        public void Hide()
        {
            return;
        }

        // RVA: 0x213740C Offset: 0x213740C
        public void Show()
        {
            return;
        }

        // RVA: 0x2137410 Offset: 0x2137410
        public void .ctor()
        {
            if ((*(0x3B0BE6F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Stages.DynamicCommsInitialStage));
                goto L_2137444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Stages.DynamicCommsInitialStage));
            *(0x3B0BE6F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Stages.DynamicCommsInitialStage));
            L_2137444:
            this.isEnabled = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2137484;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Stages.DynamicCommsInitialStage.ctor(x0);
            this.initialStage = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2137484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
