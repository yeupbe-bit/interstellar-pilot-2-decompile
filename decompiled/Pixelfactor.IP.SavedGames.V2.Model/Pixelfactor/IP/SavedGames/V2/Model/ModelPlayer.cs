// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9902
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPlayer
    {
        // ---- Fields ----
        private List<ModelUnit> <VisitedUnits>k__BackingField; // 0x10
        private List<ModelPlayerMessage> <Messages>k__BackingField; // 0x18
        private List<ModelPlayerDelayedMessage> <DelayedMessages>k__BackingField; // 0x20
        private ModelMission <ActiveJob>k__BackingField; // 0x28
        private ModelPlayerWaypoint <CustomWaypoint>k__BackingField; // 0x30
        private ModelPerson <Person>k__BackingField; // 0x38
        private ModelPlayerStats <Stats>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5B91C Offset: 0x1E5B91C
        public List<ModelUnit> get_VisitedUnits()
        {
            return this.<VisitedUnits>k__BackingField;
        }

        // RVA: 0x1E5B924 Offset: 0x1E5B924
        public void set_VisitedUnits(List<ModelUnit> value)
        {
            this.<VisitedUnits>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5B92C Offset: 0x1E5B92C
        public List<ModelPlayerMessage> get_Messages()
        {
            return this.<Messages>k__BackingField;
        }

        // RVA: 0x1E5B934 Offset: 0x1E5B934
        public void set_Messages(List<ModelPlayerMessage> value)
        {
            this.<Messages>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5B93C Offset: 0x1E5B93C
        public List<ModelPlayerDelayedMessage> get_DelayedMessages()
        {
            return this.<DelayedMessages>k__BackingField;
        }

        // RVA: 0x1E5B944 Offset: 0x1E5B944
        public void set_DelayedMessages(List<ModelPlayerDelayedMessage> value)
        {
            this.<DelayedMessages>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5B94C Offset: 0x1E5B94C
        public ModelMission get_ActiveJob()
        {
            return this.<ActiveJob>k__BackingField;
        }

        // RVA: 0x1E5B954 Offset: 0x1E5B954
        public void set_ActiveJob(ModelMission value)
        {
            this.<ActiveJob>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5B95C Offset: 0x1E5B95C
        public ModelPlayerWaypoint get_CustomWaypoint()
        {
            return this.<CustomWaypoint>k__BackingField;
        }

        // RVA: 0x1E5B964 Offset: 0x1E5B964
        public void set_CustomWaypoint(ModelPlayerWaypoint value)
        {
            this.<CustomWaypoint>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5B96C Offset: 0x1E5B96C
        public ModelPerson get_Person()
        {
            return this.<Person>k__BackingField;
        }

        // RVA: 0x1E5B974 Offset: 0x1E5B974
        public void set_Person(ModelPerson value)
        {
            this.<Person>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x1E5B97C Offset: 0x1E5B97C
        public ModelFaction get_Faction()
        {
            if (this.<Person>k__BackingField == 0) goto L_1E5B98C;
            return MEM64(this.<Person>k__BackingField + 0x50);
            L_1E5B98C:
            return 0;
        }

        // RVA: 0x1E5B994 Offset: 0x1E5B994
        public ModelPlayerStats get_Stats()
        {
            return this.<Stats>k__BackingField;
        }

        // RVA: 0x1E5B99C Offset: 0x1E5B99C
        public void set_Stats(ModelPlayerStats value)
        {
            this.<Stats>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5B9A4 Offset: 0x1E5B9A4
        public void .ctor()
        {
            if ((*(0x3B0A3BC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelUnit>));
                goto L_1E5BA20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerDelayedMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPlayerMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelPlayerDelayedMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerStats));
            *(0x3B0A3BC) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelUnit>));
            L_1E5BA20:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5BB00;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<VisitedUnits>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelPlayerMessage>));
            if (x0 == 0) goto L_1E5BB00;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Messages>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelPlayerDelayedMessage>));
            if (x0 == 0) goto L_1E5BB00;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<DelayedMessages>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerStats));
            if (x0 == 0) goto L_1E5BB00;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerStats.ctor(x0);
            this.<Stats>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5BB00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
