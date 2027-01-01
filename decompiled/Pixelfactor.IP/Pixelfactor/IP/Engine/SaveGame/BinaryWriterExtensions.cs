// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1687
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public static class BinaryWriterExtensions
    {
        // ---- Methods ----

        // RVA: 0x202800C Offset: 0x202800C
        public static void WriteNullableVector3(BinaryWriter writer, Nullable<Vector3> vector)
        {
            local_0 = vector;
            local_8 = x2;
            if ((*(0x3B0B527) & 1) != 0) {
                x0 = writer;
                x1 = vector;
                x19 = writer;
                x20 = vector;
                x21 = 0x3b0b000;
                goto L_2028050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            *(0x3B0B527) = 1;
            x21 = 0x3b0b000;
            L_2028050:
            if (writer == 0) goto L_20280A0;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, ((vector & 0xff) != 0 ? 1 : 0), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if ((vector & 0xff) == 0) goto L_2028090;
            System.Nullable<Vector3>.get_Value(sp);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.Write(writer, x1);
            L_2028090:
            return;
            L_20280A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2028108 Offset: 0x2028108
        public static void WriteVersion(BinaryWriter writer, Version version)
        {
            if (version == 0) {
                x0 = writer;
                x1 = version;
                goto L_2028170;
            }
            if (writer == 0) goto L_2028170;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(version + 0x10), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(version + 0x14), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_2028170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20280A4 Offset: 0x20280A4
        public static void Write(BinaryWriter writer, Vector3 v)
        {
            if (writer == 0) {
                x0 = writer;
                x1 = v;
                goto L_2028104;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_2028104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2028174 Offset: 0x2028174
        public static void Write(BinaryWriter writer, Quaternion v)
        {
            if (writer == 0) {
                x0 = writer;
                x1 = v;
                goto L_20281F8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x2B8); // indirect jump / switch
            L_20281F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20281FC Offset: 0x20281FC
        public static void WriteSceneId(BinaryWriter writer, Sector scene)
        {
            if ((*(0x3B0B528) & 1) != 0) {
                x1 = scene;
                x19 = writer;
                x20 = scene;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2028238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B528) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2028238:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2028248;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2028248:
            t1 = UnityEngine.Object.op_Inequality(scene, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2028270;
            }
            if (scene == 0) {
                x0 = t1;
                goto L_2028298;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2028298;
            }
            x8 = MEM64(writer);
            goto L_202827C;
            L_2028270:
            if (writer == 0) goto L_2028298;
            x8 = MEM64(writer);
            L_202827C:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2028298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022F18 Offset: 0x2022F18
        public static void WriteUnitId(BinaryWriter writer, Unit unit)
        {
            if ((*(0x3B0B529) & 1) != 0) {
                x1 = unit;
                x19 = writer;
                x20 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2022F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B529) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2022F54:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2022F64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2022F64:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2022F8C;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_2022FB4;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2022FB4;
            }
            x8 = MEM64(writer);
            goto L_2022F98;
            L_2022F8C:
            if (writer == 0) goto L_2022FB4;
            x8 = MEM64(writer);
            L_2022F98:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2022FB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202829C Offset: 0x202829C
        public static void WriteDamageType(BinaryWriter writer, DamageType damage)
        {
            if (damage == 0) {
                x0 = writer;
                x1 = damage;
                goto L_2028304;
            }
            if (writer == 0) goto L_2028304;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            goto MEM64(MEM64(writer) + 0x278); // indirect jump / switch
            L_2028304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2028308 Offset: 0x2028308
        public static void WriteUniqueId(BinaryWriter writer, IUnique obj)
        {
            if ((*(0x3B0B52A) & 1) != 0) {
                x0 = writer;
                x1 = obj;
                x19 = writer;
                x20 = obj;
                goto L_2028338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.IUnique));
            *(0x3B0B52A) = 1;
            L_2028338:
            if (obj == 0) goto L_2028384;
            if (MEM16(MEM64(obj) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.IUnique);
                goto L_2028374;
            }
            x1 = typeof(Pixelfactor.IP.Engine.IUnique);
            x10 = (MEM64(MEM64(obj) + 0xB0) + 8);
            x8 = MEM64(obj);
            x9 = MEM16(MEM64(obj) + 0x12A);
            L_202835C:
            if (MEM64(x10 - 0x8) == x1) goto L_2028394;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202835C;
            }
            L_2028374:
            il2cpp_helper_0xB00148(obj);
            goto L_20283A0;
            L_2028384:
            if (writer == 0) goto L_20283D0;
            x8 = MEM64(writer);
            goto L_20283B8;
            L_2028394:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20283A0:
            t1 = INDIRECT_CALL(MEM64(x0))(obj, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_20283D0;
            }
            x8 = MEM64(writer);
            L_20283B8:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_20283D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20283D4 Offset: 0x20283D4
        public static void WritePassengerGroupId(BinaryWriter writer, PassengerGroup passengerGroup)
        {
            if (passengerGroup == 0) {
                x0 = writer;
                x1 = passengerGroup;
                goto L_20283EC;
            }
            if (writer == 0) goto L_2028408;
            x8 = MEM64(writer);
            goto L_20283F8;
            L_20283EC:
            if (writer == 0) goto L_2028408;
            x8 = MEM64(writer);
            L_20283F8:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2028408:
            IL2CPP_THROW_NULL_REFERENCE(writer);
        }

        // RVA: 0x202840C Offset: 0x202840C
        public static void WritePilotId(BinaryWriter writer, Person pilot)
        {
            if ((*(0x3B0B52B) & 1) != 0) {
                x1 = pilot;
                x19 = writer;
                x20 = pilot;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2028448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B52B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2028448:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2028458;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2028458:
            t1 = UnityEngine.Object.op_Inequality(pilot, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2028480;
            }
            if (pilot == 0) {
                x0 = t1;
                goto L_20284A8;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_20284A8;
            }
            x8 = MEM64(writer);
            goto L_202848C;
            L_2028480:
            if (writer == 0) goto L_20284A8;
            x8 = MEM64(writer);
            L_202848C:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_20284A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20284AC Offset: 0x20284AC
        public static void WritePatrolPathId(BinaryWriter writer, AIPatrolPath patrolPath)
        {
            if ((*(0x3B0B52C) & 1) != 0) {
                x1 = patrolPath;
                x19 = writer;
                x20 = patrolPath;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20284E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B52C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20284E8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20284F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20284F8:
            t1 = UnityEngine.Object.op_Inequality(patrolPath, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2028520;
            }
            if (patrolPath == 0) {
                x0 = t1;
                goto L_2028548;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2028548;
            }
            x8 = MEM64(writer);
            goto L_202852C;
            L_2028520:
            if (writer == 0) goto L_2028548;
            x8 = MEM64(writer);
            L_202852C:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2028548:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202854C Offset: 0x202854C
        public static void WriteUnitTraderId(BinaryWriter writer, CargoTrader unitTrader)
        {
            if ((*(0x3B0B52D) & 1) != 0) {
                x1 = unitTrader;
                x19 = writer;
                x20 = unitTrader;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2028588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B52D) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2028588:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2028598;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2028598:
            t1 = UnityEngine.Object.op_Inequality(unitTrader, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20285D0;
            }
            if (unitTrader == 0) {
                x0 = t1;
                goto L_20285F8;
            }
            t2 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(unitTrader);
            if (t2 == 0) {
                x0 = t2;
                goto L_20285F8;
            }
            if (writer == 0) {
                x0 = t2;
                goto L_20285F8;
            }
            x8 = MEM64(writer);
            goto L_20285DC;
            L_20285D0:
            if (writer == 0) goto L_20285F8;
            x8 = MEM64(writer);
            L_20285DC:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_20285F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20285FC Offset: 0x20285FC
        public static void WriteUnitClassId(BinaryWriter writer, UnitClass unitClass)
        {
            if ((*(0x3B0B52E) & 1) != 0) {
                x1 = unitClass;
                x19 = writer;
                x20 = unitClass;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2028638;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B52E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2028638:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2028648;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2028648:
            t1 = UnityEngine.Object.op_Inequality(unitClass, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2028670;
            }
            if (unitClass == 0) {
                x0 = t1;
                goto L_2028698;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2028698;
            }
            x8 = MEM64(writer);
            goto L_202867C;
            L_2028670:
            if (writer == 0) goto L_2028698;
            x8 = MEM64(writer);
            L_202867C:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2028698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202869C Offset: 0x202869C
        public static void WriteDialogStageId(BinaryWriter writer, DialogStage dialogStage)
        {
            if ((*(0x3B0B52F) & 1) != 0) {
                x1 = dialogStage;
                x19 = writer;
                x20 = dialogStage;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20286D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B52F) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20286D8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20286E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20286E8:
            t1 = UnityEngine.Object.op_Inequality(dialogStage, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2028710;
            }
            if (dialogStage == 0) {
                x0 = t1;
                goto L_2028738;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2028738;
            }
            x8 = MEM64(writer);
            goto L_202871C;
            L_2028710:
            if (writer == 0) goto L_2028738;
            x8 = MEM64(writer);
            L_202871C:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2028738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202873C Offset: 0x202873C
        public static void WriteDialogId(BinaryWriter writer, DialogBase dialog)
        {
            if ((*(0x3B0B530) & 1) != 0) {
                x1 = dialog;
                x19 = writer;
                x20 = dialog;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2028778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B530) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2028778:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2028788;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2028788:
            t1 = UnityEngine.Object.op_Inequality(dialog, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20287B0;
            }
            if (dialog == 0) {
                x0 = t1;
                goto L_20287D8;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_20287D8;
            }
            x8 = MEM64(writer);
            goto L_20287BC;
            L_20287B0:
            if (writer == 0) goto L_20287D8;
            x8 = MEM64(writer);
            L_20287BC:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_20287D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20287DC Offset: 0x20287DC
        public static void WriteCargoClassId(BinaryWriter writer, CargoClass cargoClass)
        {
            if ((*(0x3B0B531) & 1) != 0) {
                x1 = cargoClass;
                x19 = writer;
                x20 = cargoClass;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2028818;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B531) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2028818:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2028828;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2028828:
            t1 = UnityEngine.Object.op_Inequality(cargoClass, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2028850;
            }
            if (cargoClass == 0) {
                x0 = t1;
                goto L_2028878;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2028878;
            }
            x8 = MEM64(writer);
            goto L_202885C;
            L_2028850:
            if (writer == 0) goto L_2028878;
            x8 = MEM64(writer);
            L_202885C:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2028878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202887C Offset: 0x202887C
        public static void WriteComponentClassId(BinaryWriter writer, ComponentClass c)
        {
            if ((*(0x3B0B532) & 1) != 0) {
                x1 = c;
                x19 = writer;
                x20 = c;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20288B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B532) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20288B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20288C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20288C8:
            t1 = UnityEngine.Object.op_Inequality(c, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20288F0;
            }
            if (c == 0) {
                x0 = t1;
                goto L_2028918;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2028918;
            }
            x8 = MEM64(writer);
            goto L_20288FC;
            L_20288F0:
            if (writer == 0) goto L_2028918;
            x8 = MEM64(writer);
            L_20288FC:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2028918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202891C Offset: 0x202891C
        public static void WriteFactionId(BinaryWriter writer, Faction faction)
        {
            if ((*(0x3B0B533) & 1) != 0) {
                x1 = faction;
                x19 = writer;
                x20 = faction;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2028958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B533) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2028958:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2028968;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2028968:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2028990;
            }
            if (faction == 0) {
                x0 = t1;
                goto L_20289B8;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_20289B8;
            }
            x8 = MEM64(writer);
            goto L_202899C;
            L_2028990:
            if (writer == 0) goto L_20289B8;
            x8 = MEM64(writer);
            L_202899C:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_20289B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022ABC Offset: 0x2022ABC
        public static void WriteAIGroupId(BinaryWriter writer, Fleet group)
        {
            if ((*(0x3B0B534) & 1) != 0) {
                x1 = group;
                x19 = writer;
                x20 = group;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2022AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B534) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2022AF8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2022B08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2022B08:
            t1 = UnityEngine.Object.op_Inequality(group, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2022B30;
            }
            if (group == 0) {
                x0 = t1;
                goto L_2022B58;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2022B58;
            }
            x8 = MEM64(writer);
            goto L_2022B3C;
            L_2022B30:
            if (writer == 0) goto L_2022B58;
            x8 = MEM64(writer);
            L_2022B3C:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2022B58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20289BC Offset: 0x20289BC
        public static void WriteAIObjectiveId(BinaryWriter writer, FleetOrder objective)
        {
            if ((*(0x3B0B535) & 1) != 0) {
                x1 = objective;
                x19 = writer;
                x20 = objective;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20289F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B535) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20289F8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2028A08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2028A08:
            t1 = UnityEngine.Object.op_Inequality(objective, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2028A30;
            }
            if (objective == 0) {
                x0 = t1;
                goto L_2028A58;
            }
            if (writer == 0) {
                x0 = t1;
                goto L_2028A58;
            }
            x8 = MEM64(writer);
            goto L_2028A3C;
            L_2028A30:
            if (writer == 0) goto L_2028A58;
            x8 = MEM64(writer);
            L_2028A3C:
            goto MEM64(x8 + 0x278); // indirect jump / switch
            L_2028A58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2028A5C Offset: 0x2028A5C
        public static void WriteSystemType(BinaryWriter writer, Type type)
        {
            if (type == 0) {
                x0 = writer;
                x1 = type;
                goto L_2028AA0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(type) + 0x2D8))(type, MEM64(MEM64(type) + 0x2E0), x2, x3, x4, x5, x6, x7);
            if (writer == 0) {
                x0 = t1;
                goto L_2028AA0;
            }
            goto MEM64(MEM64(writer) + 0x2C8); // indirect jump / switch
            L_2028AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2028AA4 Offset: 0x2028AA4
        public static void WriteObjectName(BinaryWriter writer, Object g)
        {
            if ((*(0x3B0B536) & 1) != 0) {
                x1 = g;
                x19 = writer;
                x20 = g;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2028AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0B536) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2028AEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2028AFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2028AFC:
            t1 = UnityEngine.Object.op_Inequality(g, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2028B38;
            }
            if (g == 0) {
                x0 = t1;
                goto L_2028B70;
            }
            t2 = UnityEngine.Object.get_name(g);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteStringOrEmpty(writer, t2); // tail call
            return;
            L_2028B38:
            if (writer == 0) goto L_2028B70;
            goto MEM64(MEM64(writer) + 0x2C8); // indirect jump / switch
            L_2028B70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2028B74 Offset: 0x2028B74
        public static void WriteStringOrEmpty(BinaryWriter writer, string str)
        {
            if ((*(0x3B0B537) & 1) != 0) {
                x0 = writer;
                x1 = str;
                x19 = writer;
                x20 = str;
                goto L_2028BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0B537) = 1;
            L_2028BA4:
            if (str == 0) goto L_2028BC4;
            if (writer == 0) goto L_2028BF8;
            goto L_2028BEC;
            L_2028BC4:
            if (writer == 0) goto L_2028BF8;
            L_2028BEC:
            goto MEM64(MEM64(writer) + 0x2C8); // indirect jump / switch
            L_2028BF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
