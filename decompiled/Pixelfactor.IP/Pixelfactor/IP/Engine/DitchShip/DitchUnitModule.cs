// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.DitchShip
// TypeDefIndex: 2098
// ============================================================================
namespace Pixelfactor.IP.Engine.DitchShip
{
    public class DitchUnitModule
    {
        // ---- Fields ----
        private Queue<DitchUnitModule.PossibleUnitToDitch> queue; // 0x10
        private DitchUnitSettings settings; // 0x18

        // ---- Methods ----

        // RVA: 0x2116A58 Offset: 0x2116A58
        public void .ctor()
        {
            if ((*(0x3B0BD18) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>));
                goto L_2116AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>));
            *(0x3B0BD18) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>));
            L_2116AA4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2116B5C;
            System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>.ctor(x0, 10);
            this.queue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2116AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2116AFC:
            if (*(0x3B07B16) != 0) goto L_2116B1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2116B1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2116B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2116B30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2116B5C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2116B5C;
            this.settings = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x30);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x30)); // tail call
            return;
            L_2116B5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2116B60 Offset: 0x2116B60
        public bool CouldDitch(Unit unit)
        {
            if ((*(0x3B0BD19) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2116BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BD19) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2116BB4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2116BC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2116BC4:
            if (*(0x3B067FB) != 0) goto L_2116BE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2116BE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2116BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2116BF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2116D98;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_2116D98;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_2116D98;
            }
            if (MEM8(t1 + 0x28) == 0) goto L_2116D84;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2116C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = &slot(typeof(UnityEngine.Object));
            L_2116C38:
            t2 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t2 & 1) != 0) goto L_2116D84;
            if (unit == 0) {
                x0 = t2;
                goto L_2116D98;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x90);
                goto L_2116C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0x90);
            L_2116C64:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) != 0) goto L_2116D84;
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_2116D98;
            }
            t4 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(unit + 0x90));
            if (this.settings == 0) goto L_2116D98;
            if (t4 > MEM32(this.settings + 0x18)) goto L_2116D84;
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t5 != 1) goto L_2116D84;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                goto L_2116CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(unit + 0xA8);
            L_2116CC4:
            t6 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t6 & 1) != 0) goto L_2116D84;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2116CF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2116CF0:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t7;
                goto L_2116D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t7;
            L_2116D14:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t8 & 1) == 0) goto L_2116D84;
            if (x19 == 0) {
                x0 = t8;
                goto L_2116D98;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x88);
                goto L_2116D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x19 + 0x88);
            L_2116D40:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_2116D84;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0x58);
                goto L_2116D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x19 + 0x58);
            L_2116D68:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_2116D84:
            return 0;
            L_2116D98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2116D9C Offset: 0x2116D9C
        public void ConsiderForDitching(Unit unit, Faction damageSourceFaction, Unit damageSourceUnit, DamageDirectType damageDirectType)
        {
            if ((*(0x3B0BD1A) & 1) != 0) {
                x19 = damageDirectType;
                x20 = this;
                x21 = damageSourceUnit;
                x22 = damageSourceFaction;
                x23 = unit;
                goto L_2116DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>.Enqueue()));
            *(0x3B0BD1A) = 1;
            L_2116DE4:
            local_0 = f0;
            local_8 = f0;
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.PossibleUnitToDitch.ctor(sp, unit, damageSourceFaction, damageSourceUnit, damageDirectType);
            if (this.queue == 0) goto L_2116E44;
            local_20 = f0;
            local_28 = f0;
            System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>.Enqueue(this.queue, (sp + 0x20));
            return;
            L_2116E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2116EB4 Offset: 0x2116EB4
        public void Update()
        {
            if ((*(0x3B0BD1B) & 1) != 0) {
                x19 = this;
                goto L_2116F14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BD1B) = 1;
            L_2116F14:
            if (this.queue == 0) {
                x0 = this.queue;
                goto L_2117094;
            }
            if (MEM32(this.queue + 0x20) < 1) goto L_2117078;
            System.Collections.Generic.Queue<DitchUnitModule.PossibleUnitToDitch>.Dequeue(this.queue);
            t1 = Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.CouldDitch(this, x22);
            if ((t1 & 1) == 0) goto L_2117078;
            if (this.settings == 0) {
                x0 = t1;
                goto L_2117094;
            }
            if (x22 == 0) {
                x0 = t1;
                goto L_2117094;
            }
            if (MEM64(x22 + 0x90) == 0) {
                x0 = MEM64(x22 + 0x90);
                goto L_2117094;
            }
            t2 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(x22 + 0x90));
            if (this.settings == 0) goto L_2117094;
            t3 = UnityEngine.Random.get_value();
            if (t3 >= 0) goto L_2117078;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x22);
            if ((t4 & 1) == 0) {
                x20 = 0x3b0b000;
                goto L_2117018;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2116FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = 0x3b0b000;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2116FC0:
            if (*(0x3B07B16) != 0) goto L_2116FE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2116FE0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2116FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2116FF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2117094;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2117094;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x30) == 0) goto L_2117094;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x30) + 0x24) == 0) goto L_2117078;
            L_2117018:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2117030;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2117030:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x22);
            if (t5 == 0) {
                x0 = t5;
                goto L_2117094;
            }
            if (MEM8(t5 + 0xC0) != 0) goto L_2117078;
            if (MEM64(t5 + 0x58) == 0) {
                x0 = t5;
                goto L_2117094;
            }
            if (MEM64(MEM64(t5 + 0x58) + 0xE0) == 0) {
                x0 = t5;
                goto L_2117094;
            }
            if (MEM8(MEM64(MEM64(t5 + 0x58) + 0xE0) + 0x26) == 0) goto L_2117078;
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.DitchUnit(this, x22, x20, x23, x21);
            L_2117078:
            return;
            L_2117094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2117098 Offset: 0x2117098
        public void DitchUnit(Unit unit, Faction damageSourceFaction, Unit damageSourceUnit, DamageDirectType damageDirectType)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                x2 = damageSourceFaction;
                x3 = damageSourceUnit;
                x4 = damageDirectType;
                goto L_211711C;
            }
            t1 = UnityEngine.Random.get_value();
            if (this.settings == 0) goto L_211711C;
            if (t1 >= 0) {
                x0 = unit;
                x1 = damageSourceFaction;
                x19 = damageDirectType;
                x20 = damageSourceUnit;
                x21 = damageSourceFaction;
                x22 = unit;
                x23 = MEM64(unit + 0xA8);
                goto L_21170F0;
            }
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.DitchAndKill(unit, damageSourceFaction);
            x23 = MEM64(unit + 0xA8);
            goto L_21170F4;
            L_21170F0:
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.DitchAndAbandon(x0, x1);
            L_21170F4:
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.PostDitchInternal(unit, damageSourceFaction, damageSourceUnit, damageDirectType, x23); // tail call
            return;
            L_211711C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2117754 Offset: 0x2117754
        public void DitchUnitWithKill(Unit unit, Faction damageSourceFaction, Unit damageSourceUnit, DamageDirectType damageDirectType)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                x2 = damageSourceFaction;
                x3 = damageSourceUnit;
                x4 = damageDirectType;
                goto L_21177A8;
            }
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.DitchAndKill(unit, damageSourceFaction);
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.PostDitchInternal(unit, damageSourceFaction, damageSourceUnit, damageDirectType, MEM64(unit + 0xA8)); // tail call
            return;
            L_21177A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21177AC Offset: 0x21177AC
        public void DitchUnitWithAbandon(Unit unit, Faction damageSourceFaction, Unit damageSourceUnit, DamageDirectType damageDirectType)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                x2 = damageSourceFaction;
                x3 = damageSourceUnit;
                x4 = damageDirectType;
                goto L_2117800;
            }
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.DitchAndAbandon(unit, damageSourceFaction);
            Pixelfactor.IP.Engine.DitchShip.DitchUnitModule.PostDitchInternal(unit, damageSourceFaction, damageSourceUnit, damageDirectType, MEM64(unit + 0xA8)); // tail call
            return;
            L_2117800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211728C Offset: 0x211728C
        private static void DitchAndAbandon(Unit unit, Faction damageSourceFaction)
        {
            if ((*(0x3B0BD1C) & 1) != 0) {
                x1 = damageSourceFaction;
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x21 = damageSourceFaction;
                goto L_21172E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BD1C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21172E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2117300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2117300:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_2117324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_2117324:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2117344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2117344:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2117358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2117358:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21174FC;
            }
            Pixelfactor.IP.Engine.EngineASX.ProcessBounties(MEM64(MEM64(x0 + 0xB8) + 0x10), x20, damageSourceFaction);
            t2 = UnityEngine.Random.get_value();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t2;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2117398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t2;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2117398:
            if (*(0x3B07B16) != 0) goto L_21173B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21173B8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21173CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21173CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21174FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21174FC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_21174FC;
            if (f8 >= 0) goto L_211745C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2117404;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2117404:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2117420;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2117420:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2117434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2117434:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21174FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20);
                goto L_21174FC;
            }
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.BroadcastAbandoningShip(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20), unit, 1, 0);
            L_211745C:
            if (x20 == 0) goto L_21174FC;
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(x20, 0);
            if (unit == 0) goto L_21174FC;
            Pixelfactor.IP.Engine.Unit.set_Faction(unit, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2117494;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2117494:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21174B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21174B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21174C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21174C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21174FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_21174FC;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x178) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x178) + 1);
            return;
            L_21174FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2117120 Offset: 0x2117120
        private static void DitchAndKill(Unit unit, Faction damageSourceFaction)
        {
            if ((*(0x3B0BD1D) & 1) != 0) {
                x1 = damageSourceFaction;
                x19 = unit;
                x20 = damageSourceFaction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2117168;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BD1D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2117168:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2117180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2117180:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t1;
                goto L_21171A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t1;
            L_21171A4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_21171C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_21171C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21171D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21171D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2117288;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyPilotAboutToBeKilled(MEM64(MEM64(x0 + 0xB8) + 0x10), x21, damageSourceFaction);
            if (x21 == 0) goto L_2117288;
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(x21, 0);
            t2 = Pixelfactor.IP.Engine.Person.TryKill(x21);
            if (unit == 0) {
                x0 = t2;
                goto L_2117288;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(unit, 0);
            if (MEM8(x23 + 0x7FB) != 0) goto L_2117244;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2117244:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2117258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2117258:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2117288;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_2117288;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x174) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x174) + 1);
            return;
            L_2117288:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2117500 Offset: 0x2117500
        private static void PostDitchInternal(Unit unit, Faction damageSourceFaction, Unit damageSourceUnit, DamageDirectType damageDirectType, Faction ourFaction)
        {
            if ((*(0x3B0BD1E) & 1) != 0) {
                x1 = damageSourceFaction;
                x19 = unit;
                x2 = damageSourceUnit;
                x20 = damageSourceFaction;
                x21 = damageSourceUnit;
                x22 = damageDirectType;
                x23 = ourFaction;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = damageDirectType;
                x4 = ourFaction;
                goto L_2117564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BD1E) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_2117564:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2117574;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2117574:
            t1 = UnityEngine.Object.op_Inequality(damageSourceUnit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2117690;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2117598;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2117598:
            t2 = UnityEngine.Object.op_Inequality(ourFaction, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2117690;
            }
            if (damageSourceUnit == 0) {
                x0 = t2;
                goto L_2117750;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(damageSourceUnit + 0xA8);
                goto L_21175C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(damageSourceUnit + 0xA8);
            L_21175C4:
            t3 = UnityEngine.Object.op_Inequality(x24, ourFaction);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2117690;
            }
            if (unit == 0) {
                x0 = t3;
                goto L_2117750;
            }
            if (ourFaction == 0) {
                x0 = t3;
                goto L_2117750;
            }
            Pixelfactor.IP.Engine.Factions.Faction.HandleOwnedUnitKilled(ourFaction, unit, MEM64(unit + 0xE0), damageSourceUnit, damageSourceFaction, damageDirectType);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_2117618;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2117618:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(damageSourceUnit);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_211763C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_211763C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_2117694;
            if (x21 == 0) {
                x0 = t5;
                goto L_2117750;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x88);
                goto L_2117668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x88);
            L_2117668:
            t6 = UnityEngine.Object.op_Equality(x22, damageSourceFaction);
            if ((t6 & 1) == 0) goto L_2117694;
            Pixelfactor.IP.Engine.Person.AddKill(x21, unit);
            goto L_2117694;
            L_2117690:
            if (unit == 0) goto L_2117750;
            L_2117694:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_21176A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(unit + 0x88);
            L_21176A8:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_21176D8;
            t8 = UnityEngine.Time.get_time();
            if (MEM64(unit + 0x88) == 0) goto L_2117750;
            MEM32(MEM64(unit + 0x88) + 0x3C) = (t8 + ?);
            L_21176D8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21176F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21176F0:
            if (*(0x3B067FB) != 0) goto L_2117710;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2117710:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2117724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2117724:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2117750;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120);
                goto L_2117750;
            }
            Pixelfactor.IP.Engine.DitchShip.DitchUnitCleanupModule.QueueForCleanup(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120), unit); // tail call
            return;
            L_2117750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
