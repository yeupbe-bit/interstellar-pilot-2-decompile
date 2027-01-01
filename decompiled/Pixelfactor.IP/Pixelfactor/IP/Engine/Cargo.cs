// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1166
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Cargo : MonoBehaviour
    {
        // ---- Fields ----
        private CargoClass cargoClass; // 0x18
        private EngineASX engine; // 0x20
        public bool Expires; // 0x28
        private double spawnTime; // 0x30
        public int Quantity; // 0x38
        private Unit unit; // 0x40

        // ---- Methods ----

        // RVA: 0x1F37398 Offset: 0x1F37398
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F373A0 Offset: 0x1F373A0
        private void set_Unit(Unit value)
        {
            if ((*(0x3B0AC93) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F373DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC93) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F373DC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x40);
                x21 = this.unit;
                goto L_1F373F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x40);
            x21 = this.unit;
            L_1F373F0:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F37420;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_1F37420:
            return;
        }

        // RVA: 0x1F37430 Offset: 0x1F37430
        public CargoClass get_CargoClass()
        {
            return this.cargoClass;
        }

        // RVA: 0x1F37438 Offset: 0x1F37438
        public void set_CargoClass(CargoClass value)
        {
            this.cargoClass = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1F37440 Offset: 0x1F37440
        public double get_SpawnTime()
        {
            return this;
        }

        // RVA: 0x1F37448 Offset: 0x1F37448
        public void set_SpawnTime(double value)
        {
            this.spawnTime = f0;
            return;
        }

        // RVA: 0x1F37450 Offset: 0x1F37450
        public int get_CreditsValue()
        {
            if ((*(0x3B0AC94) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F37484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC94) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F37484:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1F37498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.cargoClass;
            L_1F37498:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F374B4;
            }
            x0 = 0;
            goto L_1F374C8;
            L_1F374B4:
            if (this.cargoClass == 0) goto L_1F374D4;
            x0 = (MEM32(this.cargoClass + 0x28) * this.Quantity);
            L_1F374C8:
            return x0;
            L_1F374D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F366F4 Offset: 0x1F366F4
        public void SetHealthBasedOnVolume()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1F36718;
            }
            t1 = Pixelfactor.IP.Engine.Cargo.GetHealthBasedOnVolume(this);
            if (MEM64(this.unit + 0x90) == 0) goto L_1F36718;
            MEM32(MEM64(this.unit + 0x90) + 0x38) = t1;
            return;
            L_1F36718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F374D8 Offset: 0x1F374D8
        public float GetHealthBasedOnVolume()
        {
            if ((*(0x3B0AC95) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = this;
                goto L_1F37514;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC95) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F37514:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F37524;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F37524:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1F37544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1F37544:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F37558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F37558:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F37650;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F37650;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F37650;
            t1 = Pixelfactor.IP.Engine.Cargo.get_Volume(this);
            if (MEM8(x21 + 0xB16) != 0) {
                f8 = t1;
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x60);
                goto L_1F375A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            f8 = t1;
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x60);
            L_1F375A0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F375B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F375B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F37650;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F37650;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F37650;
            if (MEM8(x21 + 0xB16) != 0) {
                f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x64);
                goto L_1F375F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x64);
            x0 = MEM64(x19);
            L_1F375F0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F37600;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1F37600:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F37650;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F37650;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F37650;
            return x0;
            L_1F37650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37654 Offset: 0x1F37654
        public float get_Volume()
        {
            if ((*(0x3B0AC96) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F37688;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC96) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F37688:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1F3769C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.cargoClass;
            L_1F3769C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_1F376CC;
            }
            if (this.cargoClass == 0) {
                x0 = t1;
                goto L_1F376D8;
            }
            x0 = t1;
            L_1F376CC:
            return x0;
            L_1F376D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F376DC Offset: 0x1F376DC
        public void Init(Unit unit)
        {
            if ((*(0x3B0AC97) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3773C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Engine null" /* string literal */);
            *(0x3B0AC97) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3773C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F3774C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F3774C:
            if (*(0x3B067FB) != 0) goto L_1F3776C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F3776C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F37788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F37788:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64((this + 0x20));
                goto L_1F377B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64((this + 0x20));
            L_1F377B4:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F377F4;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("Engine null" /* string literal */);
                goto L_1F377E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("Engine null" /* string literal */);
            L_1F377E8:
            UnityEngine.Debug.LogError(MEM64(x21));
            L_1F377F4:
            this.unit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x40), unit); // tail call
            return;
        }

        // RVA: 0x1F36658 Offset: 0x1F36658
        public void SetSpawnTime()
        {
            if ((*(0x3B0AC98) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F3668C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AC98) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F3668C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F3669C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F3669C:
            if (*(0x3B067FB) != 0) goto L_1F366BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F366BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F366D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F366D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F366F0;
            this.spawnTime = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            return;
            L_1F366F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37810 Offset: 0x1F37810
        private float GetLifetime()
        {
            if ((*(0x3B0AC99) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F37844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC99) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F37844:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1F37858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.cargoClass;
            L_1F37858:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F378A0;
            if (this.cargoClass == 0) {
                x0 = t1;
                goto L_1F378D0;
            }
            if (MEM8(this.cargoClass + 0x24) == 0) goto L_1F378A0;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F378D0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F378D0;
            }
            if (MEM64(t2 + 0xA0) == 0) {
                x0 = t2;
                goto L_1F378D0;
            }
            x0 = t2;
            x8 = (MEM64(t2 + 0xA0) + 0x54);
            goto L_1F378C0;
            L_1F378A0:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F378D0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F378D0;
            }
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = t3;
                goto L_1F378D0;
            }
            x0 = t3;
            x8 = (MEM64(t3 + 0xA0) + 0x50);
            L_1F378C0:
            return x0;
            L_1F378D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F378D4 Offset: 0x1F378D4
        public void UpdateExpiry()
        {
            if ((*(0x3B0AC9A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F37924;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC9A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F37924:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F37938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1F37938:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F37994;
            if (this.Expires == 0) goto L_1F37994;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F37AD8;
            }
            t2 = Pixelfactor.IP.Engine.Cargo.GetLifetime(this);
            if (MEM64(this.engine + 0x600) <= (this.spawnTime + ((int)(t2)))) goto L_1F37994;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F37AD8;
            }
            if (MEM8(this.unit + 0x18) == 0) goto L_1F37A54;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this.unit);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F379A4;
            }
            L_1F37994:
            return;
            L_1F379A4:
            if (this.unit == 0) goto L_1F37AD8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x70);
                goto L_1F379C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unit + 0x70);
            L_1F379C0:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) goto L_1F37A54;
            if (this.unit == 0) {
                x0 = t4;
                goto L_1F37AD8;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = t4;
                goto L_1F37AD8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(MEM64(this.unit + 0x70) + 0x64);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F37A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(MEM64(this.unit + 0x70) + 0x64);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F37A00:
            if (*(0x3B07B16) != 0) goto L_1F37A20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F37A20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F37A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F37A34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F37AD8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F37AD8;
            if (f8 <= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x414)) goto L_1F37994;
            L_1F37A54:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F37A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F37A6C:
            if (*(0x3B067FB) != 0) goto L_1F37A8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F37A8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F37AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F37AA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F37AD8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1F37AD8;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xC8) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xC8) + 1);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F37AD8;
            }
            Pixelfactor.IP.Engine.Unit.SafeDestroy(this.unit); // tail call
            return;
            L_1F37AD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37CDC Offset: 0x1F37CDC
        public int Collect(CargoBayComponent target)
        {
            if ((*(0x3B0AC9B) & 1) != 0) {
                x1 = target;
                x19 = this;
                x20 = target;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F37D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC9B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F37D18:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F37D28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F37D28:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) goto L_1F37DC0;
            if (this.Quantity < 1) goto L_1F37DC0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.cargoClass;
                goto L_1F37D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.cargoClass;
            L_1F37D5C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F37DC0;
            if (target == 0) {
                x0 = t2;
                goto L_1F37DD8;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(target, this.cargoClass);
            if ((this.Quantity < t3 ? this.Quantity : t3) < 1) {
                x21 = (this.Quantity < t3 ? this.Quantity : t3);
                goto L_1F37DC4;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(target, this.cargoClass, (this.Quantity < t3 ? this.Quantity : t3), 1);
            this.Quantity = (this.Quantity - (this.Quantity < t3 ? this.Quantity : t3));
            x21 = (this.Quantity < t3 ? this.Quantity : t3);
            goto L_1F37DC4;
            L_1F37DC0:
            x21 = 0;
            L_1F37DC4:
            return x21;
            L_1F37DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37DDC Offset: 0x1F37DDC
        public int CollectAndDestroyIfEmpty(CargoBayComponent target)
        {
            t1 = Pixelfactor.IP.Engine.Cargo.Collect(this, target);
            Pixelfactor.IP.Engine.Cargo.DestroyIfEmpty(this);
            return t1;
        }

        // RVA: 0x1F37E08 Offset: 0x1F37E08
        public void DestroyIfEmpty()
        {
            if ((*(0x3B0AC9C) & 1) != 0) {
                x19 = this;
                goto L_1F37E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC9C) = 1;
            L_1F37E34:
            if (this.Quantity < 1) goto L_1F37E70;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1F37E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.cargoClass;
            L_1F37E5C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F37E84;
            L_1F37E70:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F37E90;
            }
            Pixelfactor.IP.Engine.Unit.SafeDestroy(this.unit); // tail call
            return;
            L_1F37E84:
            return;
            L_1F37E90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37E94 Offset: 0x1F37E94
        public string GetFriendlyName(bool useShortName = True)
        {
            if ((*(0x3B0AC9D) & 1) != 0) {
                x1 = useShortName;
                x19 = this;
                x20 = useShortName;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F37EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1})" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo" /* string literal */);
            *(0x3B0AC9D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F37EF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.cargoClass;
                goto L_1F37F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.cargoClass;
            L_1F37F08:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F37F94;
            if (this.Quantity < 1) goto L_1F37F94;
            if (this.cargoClass == 0) {
                x0 = t1;
                goto L_1F37FB0;
            }
            if ((useShortName & 1) == 0) {
                x21 = MEM64(this.cargoClass + 0x30);
                goto L_1F37F54;
            }
            t2 = System.String.IsNullOrEmpty(MEM64(this.cargoClass + 0x38));
            if ((t2 & 1) != 0) {
                x21 = MEM64(this.cargoClass + 0x30);
                goto L_1F37F54;
            }
            if (this.cargoClass == 0) {
                x0 = t2;
                goto L_1F37FB0;
            }
            x21 = MEM64(this.cargoClass + 0x38);
            L_1F37F54:
            local_c = this.Quantity;
            il2cpp_helper_0xB0EA88(typeof(int));
            t3 = System.String.Format("{0} ({1})" /* string literal */, x21, x0);
            x0 = t3;
            goto L_1F37FA0;
            L_1F37F94:
            x0 = "Cargo" /* string literal */;
            L_1F37FA0:
            return x0;
            L_1F37FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37FB4 Offset: 0x1F37FB4
        public void AutoNameGameObject()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.Engine.Cargo.GetEditorName(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F37FF0;
            }
            UnityEngine.Object.set_name(t1, t2); // tail call
            return;
            L_1F37FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37FF4 Offset: 0x1F37FF4
        public string GetEditorName()
        {
            if ((*(0x3B0AC9E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3805C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cargo_{0}_{1}_{2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("NoClass" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Abandoned" /* string literal */);
            *(0x3B0AC9E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3805C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.cargoClass;
                goto L_1F38070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.cargoClass;
            L_1F38070:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F38094;
            }
            if (this.cargoClass == 0) {
                x0 = t1;
                goto L_1F3814C;
            }
            x0 = t1;
            x8 = (this.cargoClass + 0x30);
            goto L_1F3809C;
            L_1F38094:
            x8 = &slot("NoClass" /* string literal */);
            L_1F3809C:
            if (this.unit == 0) goto L_1F3814C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x8);
                x21 = MEM64(this.unit + 0xA8);
                goto L_1F380BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x8);
            x21 = MEM64(this.unit + 0xA8);
            L_1F380BC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F380F0;
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F3814C;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = MEM64(this.unit + 0xA8);
                goto L_1F3814C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(this.unit + 0xA8));
            x21 = t3;
            goto L_1F380FC;
            L_1F380F0:
            x21 = "Abandoned" /* string literal */;
            L_1F380FC:
            local_c = this.Quantity;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("Cargo_{0}_{1}_{2}" /* string literal */, x20, x0, x21);
            return t4;
            L_1F3814C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F38150 Offset: 0x1F38150
        public void .ctor()
        {
            this.Expires = 1;
            this.Quantity = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
