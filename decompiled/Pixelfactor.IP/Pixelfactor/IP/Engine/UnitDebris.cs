// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1212
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitDebris : MonoBehaviour
    {
        // ---- Fields ----
        private EngineASX engine; // 0x18
        public bool Expires; // 0x20
        private double expiryTime; // 0x28
        public UnitClass RelatedUnitClass; // 0x30
        public int ScrapQuantity; // 0x38
        private Unit unit; // 0x40

        // ---- Methods ----

        // RVA: 0x1F5B95C Offset: 0x1F5B95C
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F5B964 Offset: 0x1F5B964
        private void set_Unit(Unit value)
        {
            if ((*(0x3B0AE04) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5B9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE04) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5B9A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x40);
                x21 = this.unit;
                goto L_1F5B9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x40);
            x21 = this.unit;
            L_1F5B9B4:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F5B9E4;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_1F5B9E4:
            return;
        }

        // RVA: 0x1F5B9F4 Offset: 0x1F5B9F4
        public double get_ExpiryTime()
        {
            return this;
        }

        // RVA: 0x1F5B9FC Offset: 0x1F5B9FC
        public void set_ExpiryTime(double value)
        {
            this.expiryTime = f0;
            return;
        }

        // RVA: 0x1F5BA04 Offset: 0x1F5BA04
        public void Init()
        {
            if ((*(0x3B0AE05) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5BA6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Engine null" /* string literal */);
            *(0x3B0AE05) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5BA6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F5BA7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F5BA7C:
            if (*(0x3B067FB) != 0) goto L_1F5BA9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F5BA9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5BAB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5BAB8:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64((this + 0x18));
                goto L_1F5BAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64((this + 0x18));
            L_1F5BAE4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
                goto L_1F5BB2C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Engine null" /* string literal */);
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
                goto L_1F5BB20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Engine null" /* string literal */);
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_1F5BB20:
            UnityEngine.Debug.LogError(MEM64(x20));
            L_1F5BB2C:
            t2 = UnityEngine.Component.GetComponent<object>(this);
            Pixelfactor.IP.Engine.UnitDebris.set_Unit(this, t2);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F5BB90;
            }
            MEM64(this.unit + 0x98) = this;
            IL2CPP_WRITE_BARRIER((this.unit + 0x98), this);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F5BB90;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5BB90;
            }
            this.expiryTime = (MEM64(this.engine + 0x600) + ((int)(MEM32(t3 + 0x3F0))));
            return;
            L_1F5BB90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5BB94 Offset: 0x1F5BB94
        public void Tick()
        {
            if ((*(0x3B0AE06) & 1) != 0) {
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5BBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE06) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5BBDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x40);
                x21 = this.unit;
                goto L_1F5BBF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x40);
            x21 = this.unit;
            L_1F5BBF4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F5BC44;
            if (this.Expires == 0) goto L_1F5BC44;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F5BD38;
            }
            if (MEM64(this.engine + 0x600) <= this.expiryTime) goto L_1F5BC44;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1F5BD38;
            }
            if (MEM8(MEM64(x19) + 0x18) == 0) goto L_1F5BD08;
            t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(x19));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F5BC58;
            }
            L_1F5BC44:
            return;
            L_1F5BC58:
            if (MEM64(x19) == 0) goto L_1F5BD38;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19) + 0x70);
                goto L_1F5BC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x19) + 0x70);
            L_1F5BC74:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_1F5BD08;
            if (MEM64(x19) == 0) {
                x0 = t3;
                goto L_1F5BD38;
            }
            if (MEM64(MEM64(x19) + 0x70) == 0) {
                x0 = t3;
                goto L_1F5BD38;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(MEM64(MEM64(x19) + 0x70) + 0x64);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F5BCB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(MEM64(MEM64(x19) + 0x70) + 0x64);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F5BCB4:
            if (*(0x3B07B16) != 0) goto L_1F5BCD4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F5BCD4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F5BCE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F5BCE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F5BD38;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F5BD38;
            if (f8 <= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x414)) goto L_1F5BC44;
            L_1F5BD08:
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1F5BD38;
            }
            Pixelfactor.IP.Engine.Unit.SafeDestroy(MEM64(x19));
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0); // tail call
            return;
            L_1F5BD38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5BD3C Offset: 0x1F5BD3C
        public void UpdateName()
        {
            if ((*(0x3B0AE07) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F5BD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Ship Debris" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} Debris" /* string literal */);
            *(0x3B0AE07) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F5BD88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.RelatedUnitClass;
                goto L_1F5BD9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.RelatedUnitClass;
            L_1F5BD9C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x20 = this.unit;
                goto L_1F5BDF0;
            }
            if (this.RelatedUnitClass == 0) {
                x0 = this.RelatedUnitClass;
                goto L_1F5BE14;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(this.RelatedUnitClass, 0);
            t3 = System.String.Format("{0} Debris" /* string literal */, t2);
            if (this.unit == 0) {
                x0 = t3;
                goto L_1F5BE14;
            }
            x1 = t3;
            x20 = this.unit;
            goto L_1F5BE00;
            L_1F5BDF0:
            if (x20 == 0) goto L_1F5BE14;
            x1 = "Ship Debris" /* string literal */;
            L_1F5BE00:
            MEM64(x20 + 0xE8) = x1;
            IL2CPP_WRITE_BARRIER((x20 + 0xE8), x1); // tail call
            return;
            L_1F5BE14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5BE18 Offset: 0x1F5BE18
        private void Update()
        {
            Pixelfactor.IP.Engine.UnitDebris.Tick(this); // tail call
            return;
        }

        // RVA: 0x1F5BE1C Offset: 0x1F5BE1C
        public void .ctor()
        {
            this.Expires = 1;
            this.expiryTime = 0x4014000000000000;
            this.ScrapQuantity = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
