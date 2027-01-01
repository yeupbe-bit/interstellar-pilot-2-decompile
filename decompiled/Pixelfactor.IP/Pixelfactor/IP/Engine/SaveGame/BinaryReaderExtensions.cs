// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1686
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public static class BinaryReaderExtensions
    {
        // ---- Methods ----

        // RVA: 0x2027438 Offset: 0x2027438
        public static Nullable<Vector3> ReadNullableVector3(BinaryReader reader)
        {
            if ((*(0x3B0B51C) & 1) != 0) {
                x0 = reader;
                x19 = reader;
                goto L_2027468;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            *(0x3B0B51C) = 1;
            L_2027468:
            if (reader == 0) goto L_20274BC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_20274A4;
            Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadVector3(reader);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            goto L_20274A8;
            L_20274A4:
            local_0 = 0;
            local_8 = 0;
            L_20274A8:
            return 0;
            L_20274BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202752C Offset: 0x202752C
        public static void SetActiveObjectiveAndResetTargetPosition(Fleet group, ActiveFleetOrder o)
        {
            if ((*(0x3B0B51D) & 1) != 0) {
                x0 = group;
                x1 = o;
                x19 = group;
                x20 = o;
                goto L_202755C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B51D) = 1;
            L_202755C:
            if (group == 0) goto L_20275C4;
            Pixelfactor.IP.Engine.Fleet.set_ActiveOrder(group, o);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(group + 0x110);
                goto L_202758C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(group + 0x110);
            L_202758C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20275B8;
            if (MEM64(group + 0x110) == 0) {
                x0 = MEM64(group + 0x110);
                goto L_20275C4;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(MEM64(group + 0x110)); // tail call
            return;
            L_20275B8:
            return;
            L_20275C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20275C8 Offset: 0x20275C8
        public static Version ReadVersion(BinaryReader reader)
        {
            if ((*(0x3B0B51E) & 1) != 0) {
                x0 = reader;
                x19 = reader;
                goto L_20275F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Version));
            *(0x3B0B51E) = 1;
            L_20275F8:
            if (reader == 0) goto L_2027688;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Version));
            if (x0 == 0) goto L_2027688;
            System.Version.ctor(x0, t1, t2, t3);
            return x0;
            L_2027688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202768C Offset: 0x202768C
        public static Quaternion ReadQuaternion(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = reader;
                goto L_2027718;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            return t4;
            L_2027718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20274C0 Offset: 0x20274C0
        public static Vector3 ReadVector3(BinaryReader reader)
        {
            if (reader == 0) {
                x0 = reader;
                goto L_2027528;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            return t3;
            L_2027528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202771C Offset: 0x202771C
        public static Color ReadColorFromVector3(BinaryReader reader)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadVector3(reader);
            return t1;
        }

        // RVA: 0x2027730 Offset: 0x2027730
        public static PassengerGroup ReadPassengerGroupFromId(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0B51F) & 1) != 0) {
                x0 = reader;
                x1 = engine;
                x19 = engine;
                x20 = reader;
                goto L_202777C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("Passenger Group ID {0} does not exist" /* string literal */);
            *(0x3B0B51F) = 1;
            L_202777C:
            if (reader == 0) goto L_2027828;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_2027814;
            if (engine == 0) {
                x0 = t1;
                goto L_2027828;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetPassengerGroupByid(engine, t1);
            if (t2 != 0) {
                x0 = t2;
                goto L_2027818;
            }
            local_c = t1;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("Passenger Group ID {0} does not exist" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t3;
                goto L_2027808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t3;
            L_2027808:
            UnityEngine.Debug.LogError(x19);
            L_2027814:
            x0 = 0;
            L_2027818:
            return x0;
            L_2027828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202782C Offset: 0x202782C
        public static Sector ReadSectorFromId(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0B520) & 1) != 0) {
                x0 = reader;
                x1 = engine;
                x19 = engine;
                x20 = reader;
                goto L_2027884;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Scene ID {0} does not exist" /* string literal */);
            *(0x3B0B520) = 1;
            L_2027884:
            if (reader == 0) goto L_2027968;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_2027950;
            if (engine == 0) {
                x0 = t1;
                goto L_2027968;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(engine, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                x20 = t1;
                goto L_20278D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            x20 = t1;
            L_20278D8:
            t3 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t3 & 1) == 0) goto L_2027954;
            local_c = x20;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("Scene ID {0} does not exist" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t4;
                goto L_2027940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t4;
            L_2027940:
            UnityEngine.Debug.LogError(x20);
            goto L_2027954;
            L_2027950:
            x19 = 0;
            L_2027954:
            return x19;
            L_2027968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022FE0 Offset: 0x2022FE0
        public static Unit ReadUnitFromId(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0B521) & 1) != 0) {
                x0 = reader;
                x1 = engine;
                x19 = engine;
                x20 = reader;
                goto L_2023038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unit ID {0} does not exist" /* string literal */);
            *(0x3B0B521) = 1;
            L_2023038:
            if (reader == 0) goto L_202311C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_2023104;
            if (engine == 0) {
                x0 = t1;
                goto L_202311C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(engine, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                x20 = t1;
                goto L_202308C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            x20 = t1;
            L_202308C:
            t3 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t3 & 1) == 0) goto L_2023108;
            local_c = x20;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("Unit ID {0} does not exist" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t4;
                goto L_20230F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t4;
            L_20230F4:
            UnityEngine.Debug.LogError(x20);
            goto L_2023108;
            L_2023104:
            x19 = 0;
            L_2023108:
            return x19;
            L_202311C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202796C Offset: 0x202796C
        public static DamageType ReadDamageType(BinaryReader reader)
        {
            if ((*(0x3B0B522) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
                goto L_20279A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DamageType));
            *(0x3B0B522) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.DamageType));
            L_20279A0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2027A14;
            Pixelfactor.IP.Engine.DamageType.ctor(x0);
            if (reader == 0) goto L_2027A14;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = f0;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x14) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x18) = t3;
            return x0;
            L_2027A14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027A18 Offset: 0x2027A18
        public static AIPatrolPath ReadPatrolPathFromId(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0B523) & 1) != 0) {
                x0 = reader;
                x1 = engine;
                x19 = engine;
                x20 = reader;
                goto L_2027A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("PatrolPath ID {0} does not exist" /* string literal */);
            *(0x3B0B523) = 1;
            L_2027A70:
            if (reader == 0) goto L_2027B54;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_2027B3C;
            if (engine == 0) {
                x0 = t1;
                goto L_2027B54;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetPatrolPathByid(engine, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                x20 = t1;
                goto L_2027AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            x20 = t1;
            L_2027AC4:
            t3 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t3 & 1) == 0) goto L_2027B40;
            local_c = x20;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("PatrolPath ID {0} does not exist" /* string literal */, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t4;
                goto L_2027B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t4;
            L_2027B2C:
            UnityEngine.Debug.LogError(x20);
            goto L_2027B40;
            L_2027B3C:
            x19 = 0;
            L_2027B40:
            return x19;
            L_2027B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027B58 Offset: 0x2027B58
        public static Person ReadPilotFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027B8C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027B8C;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetPersonById(engine, t1); // tail call
            L_2027B8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027B90 Offset: 0x2027B90
        public static void WriteMessageDataId(BinaryWriter writer, MessageTemplate message)
        {
            if ((*(0x3B0B524) & 1) != 0) {
                x1 = message;
                x19 = writer;
                x20 = message;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2027BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B524) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2027BCC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2027BDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2027BDC:
            t1 = UnityEngine.Object.op_Inequality(message, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2027C04;
            }
            if (message == 0) {
                x0 = t1;
                goto L_2027C2C;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2027C2C;
            }
            x8 = MEM64(writer);
            goto L_2027C10;
            L_2027C04:
            if (writer == 0) goto L_2027C2C;
            x8 = MEM64(writer);
            L_2027C10:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2027C2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027C30 Offset: 0x2027C30
        public static MessageTemplate ReadMessageDataFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027C68;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027C68;
            }
            if (MEM64(engine + 0x678) == 0) {
                x0 = MEM64(engine + 0x678);
                x1 = t1;
                goto L_2027C68;
            }
            return Pixelfactor.IP.Engine.WorldBase.GetMessageDataById(MEM64(engine + 0x678), t1); // tail call
            L_2027C68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027C6C Offset: 0x2027C6C
        public static CargoTrader ReadUnitTraderFromId(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0B525) & 1) != 0) {
                x0 = reader;
                x1 = engine;
                x19 = engine;
                x20 = reader;
                goto L_2027CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B525) = 1;
            L_2027CA8:
            if (reader == 0) goto L_2027D38;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027D38;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(engine, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_2027CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_2027CF4:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_2027D28;
            if (x19 == 0) {
                x0 = t3;
                goto L_2027D38;
            }
            return UnityEngine.Component.GetComponent<object>(x19); // tail call
            L_2027D28:
            return 0;
            L_2027D38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027D3C Offset: 0x2027D3C
        public static UnitClass ReadUnitClass(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027D70;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027D70;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetUnitClassById(engine, t1); // tail call
            L_2027D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027D74 Offset: 0x2027D74
        public static DialogStage ReadDialogStageFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027DBC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_2027DB0;
            if (engine == 0) {
                x0 = t1;
                goto L_2027DBC;
            }
            if (MEM64(engine + 0x678) == 0) {
                x0 = MEM64(engine + 0x678);
                x1 = t1;
                goto L_2027DBC;
            }
            return Pixelfactor.IP.Engine.WorldBase.GetDialogStageById(MEM64(engine + 0x678), t1); // tail call
            L_2027DB0:
            return 0;
            L_2027DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027DC0 Offset: 0x2027DC0
        public static DialogBase ReadDialogFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027E08;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (((t1 >> 31) & 1) != 0) goto L_2027DFC;
            if (engine == 0) {
                x0 = t1;
                goto L_2027E08;
            }
            if (MEM64(engine + 0x678) == 0) {
                x0 = MEM64(engine + 0x678);
                x1 = t1;
                goto L_2027E08;
            }
            return Pixelfactor.IP.Engine.WorldBase.GetDialogById(MEM64(engine + 0x678), t1); // tail call
            L_2027DFC:
            return 0;
            L_2027E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027E0C Offset: 0x2027E0C
        public static CargoClass ReadCargoClassFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027E40;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027E40;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetCargoClassById(engine, t1); // tail call
            L_2027E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027E44 Offset: 0x2027E44
        public static ComponentClass ReadComponentClassFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027E78;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027E78;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetComponentClassById(engine, t1); // tail call
            L_2027E78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027E7C Offset: 0x2027E7C
        public static Faction ReadFactionFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027EB0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027EB0;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetFactionByid(engine, t1); // tail call
            L_2027EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027EB4 Offset: 0x2027EB4
        public static MissionData ReadMissionDataFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027EE8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027EE8;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetMissionDataById(engine, t1); // tail call
            L_2027EE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022B84 Offset: 0x2022B84
        public static Fleet ReadFleetFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2022BB8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2022BB8;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetFleetByid(engine, t1); // tail call
            L_2022BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027EEC Offset: 0x2027EEC
        public static FleetOrder ReadAIObjectiveFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027F20;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027F20;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetFleetOrderById(engine, t1); // tail call
            L_2027F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027F24 Offset: 0x2027F24
        public static Mission ReadMissionFromId(BinaryReader reader, EngineASX engine)
        {
            if (reader == 0) {
                x0 = reader;
                x1 = engine;
                goto L_2027F58;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (engine == 0) {
                x0 = t1;
                goto L_2027F58;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetMissionById(engine, t1); // tail call
            L_2027F58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2027F5C Offset: 0x2027F5C
        public static Type ReadSystemType(BinaryReader reader)
        {
            if ((*(0x3B0B526) & 1) != 0) {
                x0 = reader;
                x19 = reader;
                goto L_2027FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadSystemType()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Type.GetType()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            *(0x3B0B526) = 1;
            L_2027FA4:
            if (reader == 0) goto L_2028008;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(methodof(Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadSystemType()));
                x21 = &slot(methodof(System.Type.GetType()));
                goto L_2027FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x19 = t1;
            x20 = &slot(methodof(Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadSystemType()));
            x21 = &slot(methodof(System.Type.GetType()));
            L_2027FEC:
            il2cpp_helper_0xB0ECD8(x19); // tail call
            return x0;
            L_2028008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T ReadComponentFromName<T>(BinaryReader reader) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: BinaryReaderExtensions.ReadComponentFromName<object>
        // RVA: 0xCFD548 Offset: 0xCFD548
        public static T ReadComponentFromName<T>(BinaryReader reader)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x0 = reader;
                x19 = x1;
                x20 = reader;
                goto L_CFD568;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_CFD568:
            if (reader == 0) goto L_CFD594;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            return Pixelfactor.IP.UnityObjectHelper.FindComponent<object>(t1); // tail call
            L_CFD594:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
