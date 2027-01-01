// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2177
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class UnitCaptureModule
    {
        // ---- Fields ----
        private Queue<PossibleUnitToCapture> captureQueue; // 0x10

        // ---- Methods ----

        // RVA: 0x2130D30 Offset: 0x2130D30
        public void Update()
        {
            if ((*(0x3B0BE20) & 1) != 0) {
                x19 = this;
                goto L_2130D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<PossibleUnitToCapture>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<PossibleUnitToCapture>.get_Count()));
            *(0x3B0BE20) = 1;
            L_2130D84:
            if (this.captureQueue == 0) {
                x0 = this.captureQueue;
                goto L_2130EB4;
            }
            if (MEM32(this.captureQueue + 0x20) < 1) goto L_2130E98;
            System.Collections.Generic.Queue<PossibleUnitToCapture>.Dequeue(this.captureQueue);
            t1 = Pixelfactor.IP.Engine.Core.UnitCaptureModule.CanUnitBeCapturedBy(this, 0x3b0b000);
            if ((t1 & 1) == 0) goto L_2130E98;
            t2 = UnityEngine.Random.get_value();
            if (this == 0) goto L_2130EB4;
            if (MEM64(this + 0xE0) == 0) goto L_2130EB4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = MEM32(MEM64(this + 0xE0) + 0x1C);
                f8 = t2;
                x20 = 0x3b0b000;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2130DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = MEM32(MEM64(this + 0xE0) + 0x1C);
            f8 = t2;
            x20 = 0x3b0b000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2130DFC:
            if (*(0x3B07B16) != 0) goto L_2130E1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2130E1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2130E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2130E30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2130EB4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2130EB4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_2130EB4;
            if (f8 >= 0) goto L_2130E98;
            if (x20 == 0) goto L_2130EB4;
            t3 = Pixelfactor.IP.Engine.Factions.Faction.RequestCapture(x20, this);
            if ((t3 & 1) == 0) goto L_2130E98;
            Pixelfactor.IP.Engine.Factions.Faction.CaptureUnit(x20, this, 0);
            L_2130E98:
            return;
            L_2130EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213109C Offset: 0x213109C
        public void ConsiderForCapture(Unit unit, Faction sourceFaction, float baseDamage)
        {
            if ((*(0x3B0BE21) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = sourceFaction;
                x20 = sourceFaction;
                x21 = this;
                x3 = baseDamage;
                goto L_21310F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<PossibleUnitToCapture>.Enqueue()));
            *(0x3B0BE21) = 1;
            f8 = f0;
            L_21310F8:
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            if (unit == 0) goto L_2131228;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x88);
                goto L_2131120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0x88);
            L_2131120:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) != 0) goto L_2131210;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_2131228;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f9 = MEM64(MEM64(unit + 0x88) + 0x60);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2131158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f9 = MEM64(MEM64(unit + 0x88) + 0x60);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2131158:
            if (*(0x3B067FB) != 0) goto L_2131178;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2131178:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_213118C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_213118C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2131228;
            if (f9 > MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600)) goto L_2131210;
            local_20 = 0;
            local_28 = sourceFaction;
            local_18 = 0;
            IL2CPP_WRITE_BARRIER(((sp + 0x18) + 0x10), sourceFaction);
            local_20 = f8;
            local_18 = unit;
            IL2CPP_WRITE_BARRIER((sp + 0x18), unit);
            local_0 = unit;
            local_10 = sourceFaction;
            if (this.captureQueue == 0) goto L_2131228;
            local_30 = unit;
            local_40 = sourceFaction;
            System.Collections.Generic.Queue<PossibleUnitToCapture>.Enqueue(this.captureQueue, (sp + 0x30));
            L_2131210:
            return;
            L_2131228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2130EB8 Offset: 0x2130EB8
        public static bool CanUnitBeCapturedBy(Unit unit, Faction faction)
        {
            if ((*(0x3B0BE22) & 1) != 0) {
                x1 = faction;
                x19 = unit;
                x20 = faction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2130F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BE22) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2130F0C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2130F1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2130F1C:
            if (*(0x3B067FB) != 0) goto L_2130F3C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2130F3C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2130F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2130F50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2131098;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2131098;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_2131098;
            }
            if (MEM8(t1 + 0x27) == 0) goto L_213106C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2130F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = &slot(typeof(UnityEngine.Object));
            L_2130F90:
            t2 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t2 & 1) != 0) goto L_213106C;
            if (unit == 0) {
                x0 = t2;
                goto L_2131098;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(unit);
            if ((t3 & 1) != 0) goto L_213106C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2130FD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2130FD0:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(unit);
            if ((t4 & 1) != 0) goto L_213106C;
            t5 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(unit);
            if ((t5 & 1) != 0) goto L_213106C;
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_2131098;
            }
            t6 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(unit + 0x90));
            if (t6 > ?) goto L_213106C;
            t7 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t7 != 2) goto L_213106C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2131030;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2131030:
            t8 = UnityEngine.Object.op_Equality(faction, 0);
            if ((t8 & 1) != 0) goto L_213106C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_2131058;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(unit + 0xA8);
            L_2131058:
            t9 = UnityEngine.Object.op_Equality(x21, faction);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2131080;
            }
            L_213106C:
            x0 = 0;
            L_2131070:
            return x0;
            L_2131080:
            if (MEM64(unit + 0xE0) == 0) goto L_2131098;
            x0 = (MEM32(MEM64(unit + 0xE0) + 0x1C) > 0 ? 1 : 0);
            goto L_2131070;
            L_2131098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213122C Offset: 0x213122C
        public void .ctor()
        {
            if ((*(0x3B0BE23) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<PossibleUnitToCapture>));
                goto L_213126C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<PossibleUnitToCapture>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<PossibleUnitToCapture>));
            *(0x3B0BE23) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<PossibleUnitToCapture>));
            L_213126C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21312B4;
            System.Collections.Generic.Queue<PossibleUnitToCapture>.ctor(x0, 10);
            this.captureQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_21312B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
