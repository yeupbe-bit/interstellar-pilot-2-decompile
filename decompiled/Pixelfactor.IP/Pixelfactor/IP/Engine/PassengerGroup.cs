// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1338
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PassengerGroup : IUnique
    {
        // ---- Fields ----
        private Nullable<int> cachedRevenue; // 0x10
        private Unit currentUnit; // 0x18
        private Unit destination; // 0x20
        private EngineASX engine; // 0x28
        public double ExpiryTime; // 0x30
        private bool hasInit; // 0x38
        private int passengerCount; // 0x3C
        private Unit source; // 0x40
        private int uniqueId; // 0x48

        // ---- Methods ----

        // RVA: 0x1FBB2F8 Offset: 0x1FBB2F8
        public int get_UniqueId()
        {
            return this.uniqueId;
        }

        // RVA: 0x1FBB300 Offset: 0x1FBB300
        public void set_UniqueId(int value)
        {
            this.uniqueId = value;
            return;
        }

        // RVA: 0x1FBB308 Offset: 0x1FBB308
        public bool get_IsValid()
        {
            if ((*(0x3B0B1F3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FBB33C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1F3) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FBB33C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1FBB350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.engine;
            L_1FBB350:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBB3DC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1FBB378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnit;
            L_1FBB378:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FBB3DC;
            if (this.currentUnit == 0) {
                x0 = t2;
                goto L_1FBB3EC;
            }
            if (MEM8(this.currentUnit + 0x30) == 0) goto L_1FBB3DC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.destination;
                goto L_1FBB3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.destination;
            L_1FBB3B0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FBB3DC;
            if (this.destination == 0) {
                x0 = t3;
                goto L_1FBB3EC;
            }
            x0 = (MEM8(this.destination + 0x30) != 0 ? 1 : 0);
            goto L_1FBB3E0;
            L_1FBB3DC:
            x0 = 0;
            L_1FBB3E0:
            return x0;
            L_1FBB3EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBB3F0 Offset: 0x1FBB3F0
        public Unit get_CurrentUnit()
        {
            return this.currentUnit;
        }

        // RVA: 0x1FBB3F8 Offset: 0x1FBB3F8
        public void set_CurrentUnit(Unit value)
        {
        }

        // RVA: 0x1FBB3FC Offset: 0x1FBB3FC
        private void SetCurrentUnit(Unit value)
        {
            if ((*(0x3B0B1F4) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FBB450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot place a pilot on a unit without UnitComponentHolder component" /* string literal */);
            *(0x3B0B1F4) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FBB450:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x22 = this.currentUnit;
                goto L_1FBB468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x18);
            x22 = this.currentUnit;
            L_1FBB468:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1FBB5A4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FBB48C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FBB48C:
            t2 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t2 & 1) == 0) goto L_1FBB504;
            if (value == 0) {
                x0 = t2;
                goto L_1FBB5B4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(value + 0x88);
                goto L_1FBB4B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(value + 0x88);
            L_1FBB4B8:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) == 0) goto L_1FBB504;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot place a pilot on a unit without UnitComponentHolder component" /* string literal */);
                goto L_1FBB4EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot place a pilot on a unit without UnitComponentHolder component" /* string literal */);
            L_1FBB4EC:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_1FBB504:
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1FBB528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_1FBB528:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1FBB554;
            if (x22 == 0) {
                x0 = t4;
                goto L_1FBB5B4;
            }
            if (MEM64(x22 + 0x88) == 0) {
                x0 = MEM64(x22 + 0x88);
                goto L_1FBB5B4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RemovePassengerGroup(MEM64(x22 + 0x88), x19);
            L_1FBB554:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1FBB568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1FBB568:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1FBB5A4;
            if (MEM64(x20) == 0) {
                x0 = t5;
                goto L_1FBB5B4;
            }
            if (MEM64(MEM64(x20) + 0x88) == 0) {
                x0 = MEM64(MEM64(x20) + 0x88);
                goto L_1FBB5B4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddPassengerGroup(MEM64(MEM64(x20) + 0x88), x19); // tail call
            return;
            L_1FBB5A4:
            return;
            L_1FBB5B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBB5B8 Offset: 0x1FBB5B8
        public Unit get_Destination()
        {
            return this.destination;
        }

        // RVA: 0x1FBB5C0 Offset: 0x1FBB5C0
        public void set_Destination(Unit value)
        {
            this.destination = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1FBB5C8 Offset: 0x1FBB5C8
        public Unit get_Source()
        {
            return this.source;
        }

        // RVA: 0x1FBB5D0 Offset: 0x1FBB5D0
        public void set_Source(Unit value)
        {
            this.source = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x1FBB5D8 Offset: 0x1FBB5D8
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1FBB5E0 Offset: 0x1FBB5E0
        private void set_Engine(EngineASX value)
        {
            if ((*(0x3B0B1F5) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FBB61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1F5) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FBB61C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x22 = this.engine;
                goto L_1FBB634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x28);
            x22 = this.engine;
            L_1FBB634:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1FBB6F8;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1FBB66C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_1FBB66C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1FBB694;
            if (x22 == 0) {
                x0 = t2;
                goto L_1FBB708;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterPassengerGroup(x22, this);
            L_1FBB694:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1FBB6A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1FBB6A8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FBB6F8;
            if (((this.uniqueId >> 31) & 1) == 0) goto L_1FBB6D8;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FBB708;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniquePassengerGroupId(MEM64(x20));
            this.uniqueId = t4;
            L_1FBB6D8:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FBB708;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterPassengerGroup(MEM64(x20), this); // tail call
            return;
            L_1FBB6F8:
            return;
            L_1FBB708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBB70C Offset: 0x1FBB70C
        public int get_PassengerCount()
        {
            return this.passengerCount;
        }

        // RVA: 0x1FBB714 Offset: 0x1FBB714
        public void set_PassengerCount(int value)
        {
            this.passengerCount = value;
            return;
        }

        // RVA: 0x1FBB71C Offset: 0x1FBB71C
        public bool get_IsWaitingForPickup()
        {
            if ((*(0x3B0B1F6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FBB750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1F6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FBB750:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.destination;
                goto L_1FBB764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.destination;
            L_1FBB764:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBB7D0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.source;
                goto L_1FBB78C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.source;
            L_1FBB78C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FBB7D0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.currentUnit;
                x20 = this.source;
                goto L_1FBB7B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.currentUnit;
            x20 = this.source;
            L_1FBB7B8:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_1FBB7D0:
            return 0;
        }

        // RVA: 0x1FBB7E0 Offset: 0x1FBB7E0
        public bool get_WaitTimeExpired()
        {
            if ((*(0x3B0B1F7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBB814;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B1F7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBB814:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FBB824;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FBB824:
            if (*(0x3B067FB) != 0) goto L_1FBB844;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FBB844:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBB858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBB858:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBB880;
            return (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) > this.ExpiryTime ? 1 : 0);
            L_1FBB880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBB884 Offset: 0x1FBB884
        public void Init()
        {
            if ((*(0x3B0B1F8) & 1) != 0) {
                x19 = this;
                goto L_1FBB8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B1F8) = 1;
            L_1FBB8B0:
            if (this.hasInit == 0) goto L_1FBB8C4;
            return;
            L_1FBB8C4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBB8DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBB8DC:
            if (*(0x3B067FB) != 0) goto L_1FBB8FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FBB8FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBB910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBB910:
            Pixelfactor.IP.Engine.PassengerGroup.set_Engine(this, MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
        }

        // RVA: 0x1FBB928 Offset: 0x1FBB928
        public void DeliverPassengers()
        {
            this.destination = 0;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0);
            Pixelfactor.IP.Engine.PassengerGroup.SetCurrentUnit(this, 0);
            Pixelfactor.IP.Engine.PassengerGroup.set_Engine(this, 0); // tail call
            return;
        }

        // RVA: 0x1FBB978 Offset: 0x1FBB978
        public Nullable<int> GetCachedRevenueOrCalculate()
        {
            if ((*(0x3B0B1F9) & 1) != 0) {
                x19 = this;
                goto L_1FBB9A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            *(0x3B0B1F9) = 1;
            L_1FBB9A4:
            if (this.cachedRevenue == 0) goto L_1FBB9BC;
            return this.cachedRevenue;
            L_1FBB9BC:
        }

        // RVA: 0x1FBB9CC Offset: 0x1FBB9CC
        public Nullable<int> CalculateRevenue()
        {
            if ((*(0x3B0B1FA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FBBA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Cannot determine revenue. Source scene is null" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Cannot determine revenue. Source is null" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Cannot determine revenue. Destination scene is null" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Cannot determine revenue. Destination is null" /* string literal */);
            *(0x3B0B1FA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FBBA68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FBBA78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FBBA78:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_1FBBBB0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.source;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FBBAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.source;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FBBAA0:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FBBAC8;
            }
            x21 = &slot(typeof(UnityEngine.Debug));
            x8 = &slot("{0}: Cannot determine revenue. Source is null" /* string literal */);
            goto L_1FBBB70;
            L_1FBBAC8:
            if (this.source == 0) goto L_1FBBC64;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.source + 0x20);
                goto L_1FBBAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.source + 0x20);
            L_1FBBAE4:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FBBB04;
            x8 = &slot("{0}: Cannot determine revenue. Source scene is null" /* string literal */);
            goto L_1FBBB70;
            L_1FBBB04:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.destination;
                goto L_1FBBB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.destination;
            L_1FBBB18:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FBBB38;
            }
            x8 = &slot("{0}: Cannot determine revenue. Destination is null" /* string literal */);
            goto L_1FBBB70;
            L_1FBBB38:
            if (this.destination == 0) goto L_1FBBC64;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.destination + 0x20);
                goto L_1FBBB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.destination + 0x20);
            L_1FBBB54:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FBBBB0;
            x8 = &slot("{0}: Cannot determine revenue. Destination scene is null" /* string literal */);
            L_1FBBB70:
            t6 = System.String.Format(MEM64(x8), this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t6;
                goto L_1FBBB98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t6;
            L_1FBBB98:
            UnityEngine.Debug.LogError(x19);
            local_8 = 0;
            x0 = 0;
            goto L_1FBBC50;
            L_1FBBBB0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM32(x19 + 0x3C);
                x20 = MEM64(x19 + 0x20);
                x21 = MEM64(x19 + 0x40);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FBBBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM32(x19 + 0x3C);
            x20 = MEM64(x19 + 0x20);
            x21 = MEM64(x19 + 0x40);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FBBBD4:
            if (*(0x3B07B16) != 0) goto L_1FBBBF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FBBBF4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FBBC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FBBC08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBBC64;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FBBC64;
            t7 = Pixelfactor.IP.Engine.PassengerFareCalculator.CalculateFare(x21, x20, x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x178));
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t7);
            x0 = 0;
            L_1FBBC50:
            return x0;
            L_1FBBC64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBB958 Offset: 0x1FBB958
        public void SafeDestroy()
        {
            Pixelfactor.IP.Engine.PassengerGroup.SetCurrentUnit(this, 0);
            Pixelfactor.IP.Engine.PassengerGroup.set_Engine(this, 0); // tail call
            return;
        }

        // RVA: 0x1FBBC68 Offset: 0x1FBBC68
        public Nullable<int> get_CachedRevenue()
        {
            return this.cachedRevenue;
        }

        // RVA: 0x1FBBC70 Offset: 0x1FBBC70
        public void set_CachedRevenue(Nullable<int> value)
        {
            this.cachedRevenue = value;
            return;
        }

        // RVA: 0x1FBBC78 Offset: 0x1FBBC78
        public void CacheRevenue()
        {
            t1 = Pixelfactor.IP.Engine.PassengerGroup.CalculateRevenue(this);
            this.cachedRevenue = t1;
            return;
        }

        // RVA: 0x1FBBC90 Offset: 0x1FBBC90
        public override string ToString()
        {
            if ((*(0x3B0B1FB) & 1) != 0) {
                x19 = this;
                x21 = &slot("PassengerGroup({0})_{1}" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_1FBBCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("PassengerGroup({0})_{1}" /* string literal */);
            *(0x3B0B1FB) = 1;
            x21 = &slot("PassengerGroup({0})_{1}" /* string literal */);
            x22 = &slot(typeof(int));
            L_1FBBCDC:
            local_c = this.passengerCount;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            local_8 = this.uniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t1 = System.String.Format(MEM64(x21), x0, x0);
            return t1;
        }

        // RVA: 0x1FBBD30 Offset: 0x1FBBD30
        public void .ctor()
        {
            this.uniqueId = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
