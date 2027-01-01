// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios.RandomEvents
// TypeDefIndex: 1008
// ============================================================================
namespace Pixelfactor.IP.Scenarios.RandomEvents
{
    public class NewCargoEvent : RandomUniverseEvent
    {
        // ---- Fields ----
        public int MinCreditsValue; // 0x28
        public int MaxCreditsValue; // 0x2C
        public List<CargoClass> PossibleCargoClasses; // 0x30
        public string MessageText; // 0x38
        public string SubjectText; // 0x40
        public bool UseEngineClasses; // 0x48
        public bool IncludeEquipment; // 0x49
        public bool IncludeTraded; // 0x4A

        // ---- Methods ----

        // RVA: 0x1EE1770 Offset: 0x1EE1770
        public override void Generate(bool silent = False)
        {
            if ((*(0x3B0A91B) & 1) != 0) {
                x19 = this;
                x20 = silent;
                goto L_1EE17FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c.<Generate>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c));
            *(0x3B0A91B) = 1;
            L_1EE17FC:
            Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEvent.Generate(this, 0);
            if (MEM64(this + 0x20) == 0) goto L_1EE1AFC;
            if (MEM64(MEM64(this + 0x20) + 0xE0) == 0) goto L_1EE1AFC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(this + 0x20) + 0xE0) + 0x388);
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1EE1838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(this + 0x20) + 0xE0) + 0x388);
            x27 = &slot(typeof(UnityEngine.Object));
            L_1EE1838:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1EE1AB0;
            t2 = Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.GetRandomCargoClass(this, MEM64(this + 0x20));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t2;
                goto L_1EE1870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t2;
            L_1EE1870:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1EE1AB0;
            t4 = UnityEngine.Random.Range(this.MinCreditsValue, (this.MaxCreditsValue + 1));
            if (x22 == 0) {
                x0 = t4;
                goto L_1EE1AFC;
            }
            if (MEM32(x22 + 0x28) < 1) {
                x0 = t4;
                goto L_1EE1908;
            }
            if (*(0x3B0729D) != 0) {
                f8 = (float)(t4);
                f9 = (float)(MEM32(x22 + 0x28));
                goto L_1EE18CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (float)(t4);
            f9 = (float)(MEM32(x22 + 0x28));
            L_1EE18CC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 / f9);
                x0 = typeof(System.Math);
                goto L_1EE18E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 / f9);
            L_1EE18E8:
            x23 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            goto L_1EE190C;
            L_1EE1908:
            x23 = 1;
            L_1EE190C:
            if (MEM64(this + 0x20) == 0) goto L_1EE1AFC;
            if (MEM64(MEM64(this + 0x20) + 0xE0) == 0) goto L_1EE1AFC;
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c);
                x24 = MEM64(MEM64(MEM64(this + 0x20) + 0xE0) + 0x5A8);
                x28 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c));
                goto L_1EE193C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c));
            x0 = typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c);
            x24 = MEM64(MEM64(MEM64(this + 0x20) + 0xE0) + 0x5A8);
            x28 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c));
            L_1EE193C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x25 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EE19A4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x25 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1EE1960;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x28);
            x25 = &slot(typeof(System.Func<Sector, bool>));
            L_1EE1960:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1EE1AFC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<>c.<Generate>b__8_0()));
            MEM64(MEM64(MEM64(x28) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x28) + 0xB8) + 0x8), x0);
            x25 = x0;
            L_1EE19A4:
            t5 = System.Linq.Enumerable.Where<object>(x24, x25);
            t6 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t5);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = t6;
                goto L_1EE19E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = t6;
            L_1EE19E4:
            t7 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t7 & 1) == 0) goto L_1EE1AB0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EE1A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EE1A10:
            if (*(0x3B07B16) != 0) goto L_1EE1A30;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EE1A30:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1EE1A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1EE1A44:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EE1AFC;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(x24, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4), 0, x3, x4);
            t8 = Pixelfactor.IP.Engine.Unit.CreateCargoItem(x22, x21, x23, x24, 0);
            if (t8 == 0) {
                x0 = t8;
                goto L_1EE1AFC;
            }
            MEM8(t8 + 0x28) = 1;
            Pixelfactor.IP.Engine.Cargo.SetSpawnTime(t8);
            Pixelfactor.IP.Engine.Cargo.SetHealthBasedOnVolume(t8);
            if ((silent & 1) == 0) {
                x21 = t8;
                goto L_1EE1AD0;
            }
            L_1EE1AB0:
            return;
            L_1EE1AD0:
            Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.GenerateMessage(this, MEM64(this + 0x20), MEM64(x21 + 0x40)); // tail call
            return;
            L_1EE1AFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE1B00 Offset: 0x1EE1B00
        private CargoClass GetRandomCargoClass(WorldBase world)
        {
            if ((*(0x3B0A91C) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = this;
                x20 = world;
                goto L_1EE1B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<GetRandomCargoClass>b__9_0()));
            *(0x3B0A91C) = 1;
            L_1EE1B64:
            if (this.UseEngineClasses == 0) goto L_1EE1BF4;
            if (world == 0) goto L_1EE1C0C;
            if (MEM64(world + 0xE0) == 0) goto L_1EE1C0C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoClass, bool>));
            if (x0 == 0) goto L_1EE1C0C;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewCargoEvent.<GetRandomCargoClass>b__9_0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(world + 0xE0) + 0x360), x0);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EE1BFC;
            }
            L_1EE1BD8:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t2); // tail call
            L_1EE1BF4:
            if (this.PossibleCargoClasses != 0) goto L_1EE1BD8;
            x0 = this.PossibleCargoClasses;
            L_1EE1BFC:
            return x0;
            L_1EE1C0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE1C10 Offset: 0x1EE1C10
        private void GenerateMessage(WorldBase world, Unit unit)
        {
            if ((*(0x3B0A91D) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = unit;
                x2 = unit;
                x20 = world;
                x21 = this;
                goto L_1EE1C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("{0} in the {1} sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("# Unknown #" /* string literal */);
            *(0x3B0A91D) = 1;
            L_1EE1C6C:
            if (world == 0) goto L_1EE1D70;
            if (MEM64(world + 0xE0) == 0) goto L_1EE1D70;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(world + 0xE0) + 0x4B0);
                goto L_1EE1C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(world + 0xE0) + 0x4B0);
            L_1EE1C94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EE1D60;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            if (x0 == 0) goto L_1EE1D70;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x30) = this.MessageText;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this.MessageText);
            if (unit == 0) goto L_1EE1D70;
            if (MEM64(unit + 0x20) == 0) goto L_1EE1D70;
            t2 = System.String.Format("{0} in the {1} sector" /* string literal */, this.SubjectText, MEM64(MEM64(unit + 0x20) + 0xB0));
            MEM64(x0 + 0x60) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t2);
            MEM64(x0 + 0x20) = "# Unknown #" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "# Unknown #" /* string literal */);
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(x0, unit);
            if (x20 == 0) goto L_1EE1D70;
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(x20, x0, 1, 0); // tail call
            return;
            L_1EE1D60:
            return;
            L_1EE1D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE1D74 Offset: 0x1EE1D74
        public void .ctor()
        {
            if ((*(0x3B0A91E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
                goto L_1EE1DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT("Jettisoned Cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0A91E) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CargoClass>));
            L_1EE1DD0:
            this.MinCreditsValue = *(0x2B42360);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EE1E64;
            System.Collections.Generic.List<object>.ctor(x0);
            this.PossibleCargoClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            this.MessageText = "Jettisoned Cargo" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x38), "Jettisoned Cargo" /* string literal */);
            this.SubjectText = "" /* string literal */;
            IL2CPP_WRITE_BARRIER((this + 0x40), "" /* string literal */);
            this.UseEngineClasses = 0x101;
            this.IncludeTraded = 1;
            Pixelfactor.IP.Scenarios.RandomEvents.RandomUniverseEvent.ctor(this); // tail call
            return;
            L_1EE1E64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EE1E68 Offset: 0x1EE1E68
        private bool <GetRandomCargoClass>b__9_0(CargoClass e)
        {
            if (e == 0) {
                x0 = this;
                x1 = e;
                goto L_1EE1EBC;
            }
            if (MEM8(e + 0x25) != 0) goto L_1EE1E80;
            if (MEM8(e + 0x49) == 0) goto L_1EE1E8C;
            L_1EE1E80:
            x0 = 0;
            L_1EE1E84:
            return x0;
            L_1EE1E8C:
            if (MEM8(x0 + 0x4A) == 0) goto L_1EE1EA4;
            if (MEM8(e + 0x4A) == 0) goto L_1EE1EA4;
            x0 = 1;
            goto L_1EE1E84;
            L_1EE1EA4:
            if (MEM8(x0 + 0x49) == 0) goto L_1EE1E80;
            x0 = (MEM8(e + 0x48) != 0 ? 1 : 0);
            goto L_1EE1E84;
            L_1EE1EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
