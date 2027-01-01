// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1344
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PlayerActiveMessage
    {
        // ---- Fields ----
        public bool AllowDelete; // 0x10
        public double EngineTimeStamp; // 0x18
        public string FromText; // 0x20
        public MessageTemplate MessageTemplate; // 0x28
        public string MessageText; // 0x30
        public bool Opened; // 0x38
        public Unit SenderUnit; // 0x40
        public Sector SenderUnitSector; // 0x48
        public Vector3 SenderUnitSectorPosition; // 0x50
        public string SubjectText; // 0x60
        public Unit SubjectUnit; // 0x68
        public Sector SubjectUnitSector; // 0x70
        public Person SenderPerson; // 0x78
        public Vector3 SubjectUnitSectorPosition; // 0x80
        public string ToText; // 0x90
        public int UniqueId; // 0x98
        public const string PlayerEnvVar = "#player#";

        // ---- Methods ----

        // RVA: 0x1FBD92C Offset: 0x1FBD92C
        internal PlayerActiveMessage Clone()
        {
            if ((*(0x3B0B20C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_1FBD960;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            *(0x3B0B20C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_1FBD960:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FBDA70;
            MEM8(x0 + 0x10) = 1;
            System.Object.ctor(x0);
            MEM8(x0 + 0x10) = this.AllowDelete;
            MEM64(x0 + 0x20) = this.FromText;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this.FromText);
            MEM64(x0 + 0x18) = this.EngineTimeStamp;
            MEM64(x0 + 0x28) = this.MessageTemplate;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this.MessageTemplate);
            MEM64(x0 + 0x30) = this.MessageText;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this.MessageText);
            MEM8(x0 + 0x38) = this.Opened;
            MEM64(x0 + 0x40) = this.SenderUnit;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), this.SenderUnit);
            MEM64(x0 + 0x48) = this.SenderUnitSector;
            IL2CPP_WRITE_BARRIER((x0 + 0x48), this.SenderUnitSector);
            MEM32(x0 + 0x58) = MEM32(this + 0x58);
            MEM64(x0 + 0x50) = this.SenderUnitSectorPosition;
            MEM64(x0 + 0x60) = this.SubjectText;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), this.SubjectText);
            MEM64(x0 + 0x68) = this.SubjectUnit;
            IL2CPP_WRITE_BARRIER((x0 + 0x68), this.SubjectUnit);
            MEM64(x0 + 0x70) = this.SubjectUnitSector;
            IL2CPP_WRITE_BARRIER((x0 + 0x70), this.SubjectUnitSector);
            MEM32(x0 + 0x88) = MEM32(this + 0x88);
            MEM64(x0 + 0x80) = this.SubjectUnitSectorPosition;
            MEM64(x0 + 0x78) = this.SenderPerson;
            IL2CPP_WRITE_BARRIER((x0 + 0x78), this.SenderPerson);
            MEM64(x0 + 0x90) = this.ToText;
            IL2CPP_WRITE_BARRIER((x0 + 0x90), this.ToText);
            MEM32(x0 + 0x98) = this.UniqueId;
            return x0;
            L_1FBDA70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBDA84 Offset: 0x1FBDA84
        public void SetSubjectUnitAndPosition(Unit unit)
        {
            if ((*(0x3B0B20D) & 1) != 0) {
                x19 = this;
                x21 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FBDAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B20D) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FBDAC0:
            this.SubjectUnit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x68), unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x68);
                x21 = MEM64((this + 0x68));
                goto L_1FBDAE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x68);
            x21 = MEM64((this + 0x68));
            L_1FBDAE8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FBDB38;
            if (MEM64(x20) == 0) {
                x0 = t1;
                goto L_1FBDB98;
            }
            this.SubjectUnitSector = MEM64(MEM64(x20) + 0x20);
            IL2CPP_WRITE_BARRIER((this + 0x70), MEM64(MEM64(x20) + 0x20));
            if (MEM64((this + 0x70) - 0x8) == 0) {
                x0 = MEM64((this + 0x70) - 0x8);
                goto L_1FBDB98;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64((this + 0x70) - 0x8)) + 0x1B8))(MEM64((this + 0x70) - 0x8), MEM64(MEM64(MEM64((this + 0x70) - 0x8)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            this.SubjectUnitSectorPosition = f0;
            MEM64(this + 0x88) = f1;
            MEM32(this + 0x88) = f2;
            goto L_1FBDB88;
            L_1FBDB38:
            this.SubjectUnitSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x70), 0);
            if (*(0x3B0666F) != 0) goto L_1FBDB68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FBDB68:
            this.SubjectUnitSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x88) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1FBDB88:
            return;
            L_1FBDB98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBDB9C Offset: 0x1FBDB9C
        public void SetSenderUnitAndPosition(Unit unit)
        {
            if ((*(0x3B0B20E) & 1) != 0) {
                x19 = this;
                x21 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FBDBD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B20E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FBDBD8:
            this.SenderUnit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x40), unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x40);
                x21 = MEM64((this + 0x40));
                goto L_1FBDC00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x40);
            x21 = MEM64((this + 0x40));
            L_1FBDC00:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FBDC50;
            if (MEM64(x20) == 0) {
                x0 = t1;
                goto L_1FBDCB0;
            }
            this.SenderUnitSector = MEM64(MEM64(x20) + 0x20);
            IL2CPP_WRITE_BARRIER((this + 0x48), MEM64(MEM64(x20) + 0x20));
            if (MEM64((this + 0x48) - 0x8) == 0) {
                x0 = MEM64((this + 0x48) - 0x8);
                goto L_1FBDCB0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64((this + 0x48) - 0x8)) + 0x1B8))(MEM64((this + 0x48) - 0x8), MEM64(MEM64(MEM64((this + 0x48) - 0x8)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            this.SenderUnitSectorPosition = f0;
            MEM64(this + 0x58) = f1;
            MEM32(this + 0x58) = f2;
            goto L_1FBDCA0;
            L_1FBDC50:
            this.SenderUnitSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x48), 0);
            if (*(0x3B0666F) != 0) goto L_1FBDC80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FBDC80:
            this.SenderUnitSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x58) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1FBDCA0:
            return;
            L_1FBDCB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBDCB4 Offset: 0x1FBDCB4
        public string GetToText()
        {
            if ((*(0x3B0B20F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FBDCE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B20F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FBDCE8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.MessageTemplate;
                goto L_1FBDCFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.MessageTemplate;
            L_1FBDCFC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBDD20;
            if (this.MessageTemplate == 0) {
                x0 = t1;
                goto L_1FBDD34;
            }
            x8 = (this.MessageTemplate + 0x30);
            goto L_1FBDD24;
            L_1FBDD20:
            x8 = (this + 0x90);
            L_1FBDD24:
            return MEM64(x8);
            L_1FBDD34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBDD38 Offset: 0x1FBDD38
        public string GetFromText()
        {
            if ((*(0x3B0B210) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FBDD6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B210) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FBDD6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.MessageTemplate;
                goto L_1FBDD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.MessageTemplate;
            L_1FBDD80:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBDDA4;
            if (this.MessageTemplate == 0) {
                x0 = t1;
                goto L_1FBDDB8;
            }
            x8 = (this.MessageTemplate + 0x18);
            goto L_1FBDDA8;
            L_1FBDDA4:
            x8 = (this + 0x20);
            L_1FBDDA8:
            return MEM64(x8);
            L_1FBDDB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBDDBC Offset: 0x1FBDDBC
        public string GetMessageText()
        {
            if ((*(0x3B0B211) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FBDDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B211) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FBDDF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.MessageTemplate;
                goto L_1FBDE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.MessageTemplate;
            L_1FBDE04:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBDE28;
            if (this.MessageTemplate == 0) {
                x0 = t1;
                goto L_1FBDE3C;
            }
            x8 = (this.MessageTemplate + 0x20);
            goto L_1FBDE2C;
            L_1FBDE28:
            x8 = (this + 0x30);
            L_1FBDE2C:
            return MEM64(x8);
            L_1FBDE3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBDE40 Offset: 0x1FBDE40
        public string GetSubjectText()
        {
            if ((*(0x3B0B212) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FBDE74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B212) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FBDE74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.MessageTemplate;
                goto L_1FBDE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.MessageTemplate;
            L_1FBDE88:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBDEAC;
            if (this.MessageTemplate == 0) {
                x0 = t1;
                goto L_1FBDEC0;
            }
            x8 = (this.MessageTemplate + 0x28);
            goto L_1FBDEB0;
            L_1FBDEAC:
            x8 = (this + 0x60);
            L_1FBDEB0:
            return MEM64(x8);
            L_1FBDEC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBDEC4 Offset: 0x1FBDEC4
        public string GetFriendlyFromText()
        {
            if ((*(0x3B0B213) & 1) != 0) {
                x20 = this;
                goto L_1FBDEFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            *(0x3B0B213) = 1;
            L_1FBDEFC:
            t1 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetFromText(this);
            t2 = System.String.IsNullOrEmpty(t1);
            if ((t2 & 1) == 0) {
                x20 = t1;
                goto L_1FBDFC8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.SenderUnit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FBDF30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.SenderUnit;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FBDF30:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1FBDFBC;
            if (x19 == 0) {
                x0 = t3;
                goto L_1FBDFD8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x88);
                goto L_1FBDF5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x19 + 0x88);
            L_1FBDF5C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FBDFBC;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t4;
                goto L_1FBDFD8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x88) + 0x140);
                goto L_1FBDF8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x19 + 0x88) + 0x140);
            L_1FBDF8C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FBDFBC;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t5;
                goto L_1FBDFD8;
            }
            return Pixelfactor.IP.Engine.PersonExtensions.GetShortNameAndFaction(MEM64(MEM64(x19 + 0x88) + 0x140)); // tail call
            L_1FBDFBC:
            x20 = "Unknown" /* string literal */;
            L_1FBDFC8:
            return x20;
            L_1FBDFD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBDFDC Offset: 0x1FBDFDC
        public string GetFriendlyToText()
        {
            if ((*(0x3B0B214) & 1) != 0) {
                x19 = this;
                goto L_1FBE020;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("#player#" /* string literal */);
            *(0x3B0B214) = 1;
            L_1FBE020:
            t1 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetToText(this);
            t2 = System.String.IsNullOrEmpty(t1);
            if ((t2 & 1) == 0) {
                x19 = t1;
                goto L_1FBE050;
            }
            return "-" /* string literal */;
            L_1FBE050:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBE068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBE068:
            if (*(0x3B067FB) != 0) goto L_1FBE088;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FBE088:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBE09C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBE09C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBE0EC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1FBE0EC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_1FBE0EC;
            }
            t3 = Pixelfactor.IP.Engine.Person.GetNameAndTitleOrFullRank(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48), 0);
            if (x19 == 0) {
                x0 = t3;
                goto L_1FBE0EC;
            }
            return System.String.Replace(x19, "#player#" /* string literal */, t3); // tail call
            L_1FBE0EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBE0F0 Offset: 0x1FBE0F0
        public string GetFriendlySubjectText()
        {
            if ((*(0x3B0B215) & 1) != 0) {
                x19 = this;
                x20 = &slot("[No Subject]" /* string literal */);
                goto L_1FBE124;
            }
            IL2CPP_RUNTIME_CLASS_INIT("[No Subject]" /* string literal */);
            *(0x3B0B215) = 1;
            x20 = &slot("[No Subject]" /* string literal */);
            L_1FBE124:
            t1 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetSubjectText(this);
            t2 = System.String.IsNullOrEmpty(t1);
            return ((t2 & 1) != 0 ? MEM64(x20) : t1);
        }

        // RVA: 0x1FBDA74 Offset: 0x1FBDA74
        public void .ctor()
        {
            this.AllowDelete = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
