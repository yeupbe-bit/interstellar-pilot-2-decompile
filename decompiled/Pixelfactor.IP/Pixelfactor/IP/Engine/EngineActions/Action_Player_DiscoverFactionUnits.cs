// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2075
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Player_DiscoverFactionUnits : EngineAction
    {
        // ---- Fields ----
        public List<Faction> Factions; // 0x18

        // ---- Methods ----

        // RVA: 0x2112BD4 Offset: 0x2112BD4
        public override ActionType get_Type()
        {
            return 0x283c;
        }

        // RVA: 0x2112BDC Offset: 0x2112BDC
        public override void Execute()
        {
            if ((*(0x3B0BCFC) & 1) != 0) {
                x19 = this;
                goto L_2112C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCFC) = 1;
            L_2112C60:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2112E98;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x4B0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2112CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x4B0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2112CA4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2112E7C;
            if (this.Factions == 0) {
                x0 = t2;
                goto L_2112E98;
            }
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x8 = this.Factions;
            L_2112CE4:
            if (x20 >= MEM32(x8 + 0x18)) goto L_2112E7C;
            t3 = System.Collections.Generic.List<object>.get_Item(x8, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_2112D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_2112D18:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2112DEC;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_2112E98;
            }
            if (MEM64(x21 + 0x1F8) == 0) {
                x0 = MEM64(x21 + 0x1F8);
                goto L_2112E98;
            }
            t5 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(x21 + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_2112D54:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2112DE0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2112D78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2112D78:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2112D54;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_2112DFC;
            }
            t8 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(x21);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2112D54;
            }
            t9 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_2112E04;
            }
            if (MEM64(t9 + 0x4B0) == 0) {
                x0 = MEM64(t9 + 0x4B0);
                goto L_2112E0C;
            }
            t10 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t9 + 0x4B0));
            if (t10 == 0) {
                x0 = t10;
                goto L_2112E14;
            }
            if (MEM64(t10 + 0xA0) == 0) {
                x0 = MEM64(t10 + 0xA0);
                goto L_2112E1C;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t10 + 0xA0), x21, 1);
            x0 = t11;
            goto L_2112D54;
            L_2112DE0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_2112DEC:
            if (this.Factions != 0) {
                x20 = (x20 + 1);
                x8 = this.Factions;
                goto L_2112CE4;
            }
            goto L_2112E98;
            L_2112DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2112E98;
            L_2112E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2112E98;
            L_2112E0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2112E98;
            L_2112E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2112E98;
            L_2112E1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2112E98;
            L_2112E7C:
            return;
            L_2112E98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = x0;
            x21 = 0;
            goto L_2112EAC;
            L_2112EAC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2112EC4;
            _Unwind_Resume(x19);
            L_2112EC4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2112ED0 Offset: 0x2112ED0
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if ((*(0x3B0BCFD) & 1) != 0) {
                x19 = writer;
                x20 = this;
                x21 = engine;
                goto L_2112F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            *(0x3B0BCFD) = 1;
            L_2112F14:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            if (this.Factions == 0) goto L_2112F94;
            if (writer == 0) goto L_2112F94;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(this.Factions + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (this.Factions == 0) {
                x0 = this.Factions;
                goto L_2112F94;
            }
            x0 = this.Factions;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            L_2112F60:
            if (x21 >= MEM32(x0 + 0x18)) goto L_2112F98;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteFactionId(writer, t2);
            if (this.Factions != 0) {
                x0 = this.Factions;
                x21 = (x21 + 1);
                goto L_2112F60;
            }
            x0 = this.Factions;
            L_2112F94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2112F98:
            return;
        }

        // RVA: 0x2112FA8 Offset: 0x2112FA8
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0BCFE) & 1) != 0) {
                x19 = engine;
                x20 = reader;
                x21 = this;
                goto L_2112FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Add()));
            *(0x3B0BCFE) = 1;
            L_2112FE4:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            if (reader == 0) goto L_21130B0;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_211309C;
            x22 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<Faction>.Add()));
            L_2113024:
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFactionFromId(reader, engine);
            if (this.Factions == 0) {
                x0 = t2;
                goto L_21130B0;
            }
            MEM32(this.Factions + 0x1C) = (MEM32(this.Factions + 0x1C) + 1);
            if (MEM64(this.Factions + 0x10) == 0) {
                x0 = t2;
                goto L_21130B0;
            }
            if (MEM64(this.Factions + 0x18) >= MEM32(MEM64(this.Factions + 0x10) + 0x18)) {
                x1 = t2;
                x23 = this.Factions;
                x9 = MEM64(x24);
                goto L_2113080;
            }
            MEM32(this.Factions + 0x18) = (MEM64(this.Factions + 0x18) + 1);
            MEM64((MEM64(this.Factions + 0x10) + MEM64(this.Factions + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(this.Factions + 0x10) + MEM64(this.Factions + 0x18)) + 0x20), t2);
            goto L_2113094;
            L_2113080:
            System.Collections.Generic.List<object>.AddWithResize(x23, x1);
            L_2113094:
            if (MEM64(this.Factions + 0x18) != MEM32(MEM64(this.Factions + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_2113024;
            }
            L_211309C:
            return;
            L_21130B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21130B4 Offset: 0x21130B4
        public void .ctor()
        {
            if ((*(0x3B0BCFF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_21130F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0BCFF) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_21130F4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2113138;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Factions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
            L_2113138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
