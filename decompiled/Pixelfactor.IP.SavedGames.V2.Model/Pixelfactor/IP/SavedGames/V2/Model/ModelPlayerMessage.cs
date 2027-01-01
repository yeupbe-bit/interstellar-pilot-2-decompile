// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9906
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPlayerMessage
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private double <EngineTimeStamp>k__BackingField; // 0x18
        private bool <AllowDelete>k__BackingField; // 0x20
        private bool <Opened>k__BackingField; // 0x21
        private ModelUnit <SenderUnit>k__BackingField; // 0x28
        private ModelUnit <SubjectUnit>k__BackingField; // 0x30
        private int <MessageTemplateId>k__BackingField; // 0x38
        private string <ToText>k__BackingField; // 0x40
        private string <FromText>k__BackingField; // 0x48
        private string <MessageText>k__BackingField; // 0x50
        private string <SubjectText>k__BackingField; // 0x58
        private ModelSector <SenderUnitSector>k__BackingField; // 0x60
        private Vec3 <SenderUnitSectorPosition>k__BackingField; // 0x68
        private ModelSector <SubjectUnitSector>k__BackingField; // 0x78
        private Vec3 <SubjectUnitSectorPosition>k__BackingField; // 0x80
        private ModelPerson <SenderPerson>k__BackingField; // 0x90

        // ---- Methods ----

        // RVA: 0x1E5BC80 Offset: 0x1E5BC80
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5BC88 Offset: 0x1E5BC88
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5BC90 Offset: 0x1E5BC90
        public double get_EngineTimeStamp()
        {
            return this;
        }

        // RVA: 0x1E5BC98 Offset: 0x1E5BC98
        public void set_EngineTimeStamp(double value)
        {
            this.<EngineTimeStamp>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5BCA0 Offset: 0x1E5BCA0
        public bool get_AllowDelete()
        {
            return this.<AllowDelete>k__BackingField;
        }

        // RVA: 0x1E5BCA8 Offset: 0x1E5BCA8
        public void set_AllowDelete(bool value)
        {
            this.<AllowDelete>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BCB4 Offset: 0x1E5BCB4
        public bool get_Opened()
        {
            return this.<Opened>k__BackingField;
        }

        // RVA: 0x1E5BCBC Offset: 0x1E5BCBC
        public void set_Opened(bool value)
        {
            this.<Opened>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BCC8 Offset: 0x1E5BCC8
        public ModelUnit get_SenderUnit()
        {
            return this.<SenderUnit>k__BackingField;
        }

        // RVA: 0x1E5BCD0 Offset: 0x1E5BCD0
        public void set_SenderUnit(ModelUnit value)
        {
            this.<SenderUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5BCD8 Offset: 0x1E5BCD8
        public ModelUnit get_SubjectUnit()
        {
            return this.<SubjectUnit>k__BackingField;
        }

        // RVA: 0x1E5BCE0 Offset: 0x1E5BCE0
        public void set_SubjectUnit(ModelUnit value)
        {
            this.<SubjectUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5BCE8 Offset: 0x1E5BCE8
        public int get_MessageTemplateId()
        {
            return this.<MessageTemplateId>k__BackingField;
        }

        // RVA: 0x1E5BCF0 Offset: 0x1E5BCF0
        public void set_MessageTemplateId(int value)
        {
            this.<MessageTemplateId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5BCF8 Offset: 0x1E5BCF8
        public string get_ToText()
        {
            return this.<ToText>k__BackingField;
        }

        // RVA: 0x1E5BD00 Offset: 0x1E5BD00
        public void set_ToText(string value)
        {
            this.<ToText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1E5BD08 Offset: 0x1E5BD08
        public string get_FromText()
        {
            return this.<FromText>k__BackingField;
        }

        // RVA: 0x1E5BD10 Offset: 0x1E5BD10
        public void set_FromText(string value)
        {
            this.<FromText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5BD18 Offset: 0x1E5BD18
        public string get_MessageText()
        {
            return this.<MessageText>k__BackingField;
        }

        // RVA: 0x1E5BD20 Offset: 0x1E5BD20
        public void set_MessageText(string value)
        {
            this.<MessageText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5BD28 Offset: 0x1E5BD28
        public string get_SubjectText()
        {
            return this.<SubjectText>k__BackingField;
        }

        // RVA: 0x1E5BD30 Offset: 0x1E5BD30
        public void set_SubjectText(string value)
        {
            this.<SubjectText>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x1E5BD38 Offset: 0x1E5BD38
        public ModelSector get_SenderUnitSector()
        {
            return this.<SenderUnitSector>k__BackingField;
        }

        // RVA: 0x1E5BD40 Offset: 0x1E5BD40
        public void set_SenderUnitSector(ModelSector value)
        {
            this.<SenderUnitSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x1E5BD48 Offset: 0x1E5BD48
        public Vec3 get_SenderUnitSectorPosition()
        {
            return this;
        }

        // RVA: 0x1E5BD54 Offset: 0x1E5BD54
        public void set_SenderUnitSectorPosition(Vec3 value)
        {
            this.<SenderUnitSectorPosition>k__BackingField = f0;
            MEM64(this + 0x70) = f1;
            MEM32(this + 0x70) = f2;
            return;
        }

        // RVA: 0x1E5BD60 Offset: 0x1E5BD60
        public ModelSector get_SubjectUnitSector()
        {
            return this.<SubjectUnitSector>k__BackingField;
        }

        // RVA: 0x1E5BD68 Offset: 0x1E5BD68
        public void set_SubjectUnitSector(ModelSector value)
        {
            this.<SubjectUnitSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x78), value); // tail call
            return;
        }

        // RVA: 0x1E5BD70 Offset: 0x1E5BD70
        public Vec3 get_SubjectUnitSectorPosition()
        {
            return this;
        }

        // RVA: 0x1E5BD7C Offset: 0x1E5BD7C
        public void set_SubjectUnitSectorPosition(Vec3 value)
        {
            this.<SubjectUnitSectorPosition>k__BackingField = f0;
            MEM64(this + 0x88) = f1;
            MEM32(this + 0x88) = f2;
            return;
        }

        // RVA: 0x1E5BD88 Offset: 0x1E5BD88
        public ModelPerson get_SenderPerson()
        {
            return this.<SenderPerson>k__BackingField;
        }

        // RVA: 0x1E5BD90 Offset: 0x1E5BD90
        public void set_SenderPerson(ModelPerson value)
        {
            this.<SenderPerson>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x90), value); // tail call
            return;
        }

        // RVA: 0x1E5BD98 Offset: 0x1E5BD98
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
