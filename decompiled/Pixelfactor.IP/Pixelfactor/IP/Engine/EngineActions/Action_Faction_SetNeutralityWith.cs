// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2053
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Faction_SetNeutralityWith : EngineAction
    {
        // ---- Fields ----
        public Neutrality Neutrality; // 0x18
        public bool PermanentPeace; // 0x1C
        public bool PermanentWar; // 0x1D
        public Faction SourceFaction; // 0x20
        public List<Faction> TargetFactions; // 0x28
        public bool TwoWay; // 0x30

        // ---- Methods ----

        // RVA: 0x211065C Offset: 0x211065C
        public override ActionType get_Type()
        {
            return 0x9ca4;
        }

        // RVA: 0x2110664 Offset: 0x2110664
        public override void Execute()
        {
            if ((*(0x3B0BCE6) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21106B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCE6) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21106B4:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.SourceFaction;
                goto L_21106D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.SourceFaction;
            L_21106D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21107B8;
            if (this.TargetFactions == 0) goto L_21107B8;
            x0 = this.TargetFactions;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            L_21106FC:
            if (x20 >= MEM32(x0 + 0x18)) goto L_21107B8;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                goto L_211072C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            L_211072C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_21107A8;
            if (this.SourceFaction == 0) {
                x0 = this.SourceFaction;
                goto L_21107B4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(this.SourceFaction, x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_21107B4;
            }
            MEM32(t4 + 0x18) = this.Neutrality;
            MEM8(t4 + 0x20) = this.PermanentPeace;
            MEM8(t4 + 0x21) = this.PermanentWar;
            if (this.TwoWay == 0) goto L_21107A8;
            if (x21 == 0) {
                x0 = t4;
                goto L_21107B4;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x21, this.SourceFaction);
            if (t5 == 0) {
                x0 = t5;
                goto L_21107B4;
            }
            MEM32(t5 + 0x18) = this.Neutrality;
            MEM8(t5 + 0x20) = this.PermanentPeace;
            MEM8(t5 + 0x21) = this.PermanentWar;
            L_21107A8:
            if (this.TargetFactions != 0) {
                x0 = this.TargetFactions;
                x20 = (x20 + 1);
                goto L_21106FC;
            }
            x0 = this.TargetFactions;
            L_21107B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21107B8:
            return;
        }

        // RVA: 0x21107C8 Offset: 0x21107C8
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if ((*(0x3B0BCE7) & 1) != 0) {
                x19 = writer;
                x20 = this;
                x21 = engine;
                goto L_211080C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            *(0x3B0BCE7) = 1;
            L_211080C:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteFactionId(writer, this.SourceFaction);
            if (this.TargetFactions == 0) goto L_211089C;
            if (writer == 0) goto L_211089C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(this.TargetFactions + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (this.TargetFactions == 0) {
                x0 = this.TargetFactions;
                goto L_211089C;
            }
            x0 = this.TargetFactions;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            L_2110868:
            if (x21 >= MEM32(x0 + 0x18)) goto L_21108A0;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteFactionId(writer, t2);
            if (this.TargetFactions != 0) {
                x0 = this.TargetFactions;
                x21 = (x21 + 1);
                goto L_2110868;
            }
            x0 = this.TargetFactions;
            L_211089C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21108A0:
            return;
        }

        // RVA: 0x21108B0 Offset: 0x21108B0
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0BCE8) & 1) != 0) {
                x19 = engine;
                x20 = reader;
                x21 = this;
                goto L_21108F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCE8) = 1;
            L_21108F8:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFactionFromId(reader, engine);
            this.SourceFaction = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (reader == 0) goto L_2110A1C;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 < 1) goto L_2110A08;
            x22 = t2;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<Faction>.Add()));
            L_2110960:
            t3 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFactionFromId(reader, engine);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t3;
                goto L_2110988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t3;
            L_2110988:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_2110A00;
            if (this.TargetFactions == 0) {
                x0 = this.TargetFactions;
                goto L_2110A1C;
            }
            MEM32(this.TargetFactions + 0x1C) = (MEM32(this.TargetFactions + 0x1C) + 1);
            if (MEM64(this.TargetFactions + 0x10) == 0) {
                x0 = this.TargetFactions;
                goto L_2110A1C;
            }
            if (MEM64(this.TargetFactions + 0x18) >= MEM32(MEM64(this.TargetFactions + 0x10) + 0x18)) {
                x0 = this.TargetFactions;
                x9 = MEM64(x25);
                goto L_21109EC;
            }
            MEM32(this.TargetFactions + 0x18) = (MEM64(this.TargetFactions + 0x18) + 1);
            MEM64((MEM64(this.TargetFactions + 0x10) + MEM64(this.TargetFactions + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(this.TargetFactions + 0x10) + MEM64(this.TargetFactions + 0x18)) + 0x20), x23);
            goto L_2110A00;
            L_21109EC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_2110A00:
            if (MEM64(this.TargetFactions + 0x18) != MEM32(MEM64(this.TargetFactions + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_2110960;
            }
            L_2110A08:
            return;
            L_2110A1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2110A20 Offset: 0x2110A20
        public void .ctor()
        {
            this.TwoWay = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
