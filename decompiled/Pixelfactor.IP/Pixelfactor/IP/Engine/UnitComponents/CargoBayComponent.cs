// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2132
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class CargoBayComponent : MonoBehaviour
    {
        // ---- Fields ----
        private float lastChangedTime; // 0x18
        private Dictionary<CargoClass, int> cargos; // 0x20
        private UnitComponentHolder componentHolder; // 0x28
        private float load; // 0x30
        private float equpmentLoad; // 0x34
        private float tradableCargoLoad; // 0x38
        private float tradableCargoValue; // 0x3C
        private CargoBayComponent.CargoAddRemoveHandler CargoAddRemove; // 0x40

        // ---- Methods ----

        // RVA: 0x211E938 Offset: 0x211E938
        public float get_LastChangedTime()
        {
            return this;
        }

        // RVA: 0x211E940 Offset: 0x211E940
        public void set_LastChangedTime(float value)
        {
            this.lastChangedTime = f0;
            return;
        }

        // RVA: 0x211E948 Offset: 0x211E948
        public void add_CargoAddRemove(CargoBayComponent.CargoAddRemoveHandler value)
        {
            if ((*(0x3B0BD61) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_211E97C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            *(0x3B0BD61) = 1;
            L_211E97C:
            x20 = (this + 0x40);
            x21 = this.CargoAddRemove;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            L_211E988:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_211E9B0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_211E9DC;
            }
            x8 = t1;
            L_211E9B0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_211E988;
            }
            return;
            L_211E9DC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x211E9E4 Offset: 0x211E9E4
        public void remove_CargoAddRemove(CargoBayComponent.CargoAddRemoveHandler value)
        {
            if ((*(0x3B0BD62) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_211EA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            *(0x3B0BD62) = 1;
            L_211EA18:
            x20 = (this + 0x40);
            x21 = this.CargoAddRemove;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CargoAddRemoveHandler));
            L_211EA24:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_211EA4C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_211EA78;
            }
            x8 = t1;
            L_211EA4C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_211EA24;
            }
            return;
            L_211EA78:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x211EA80 Offset: 0x211EA80
        public float get_TradableCargoValue()
        {
            return this;
        }

        // RVA: 0x211EA88 Offset: 0x211EA88
        public float get_TradableCargoLoad()
        {
            return this;
        }

        // RVA: 0x211EA90 Offset: 0x211EA90
        public float get_EquipmentLoad()
        {
            return this;
        }

        // RVA: 0x211EA98 Offset: 0x211EA98
        public float get_EquipmentLoad01()
        {
            if (this.componentHolder == 0) {
                x0 = this;
                goto L_211EAB8;
            }
            return this;
            L_211EAB8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211EAD8 Offset: 0x211EAD8
        public float get_FreeSpace()
        {
            if (this.componentHolder == 0) {
                x0 = this;
                goto L_211EB00;
            }
            return this;
            L_211EB00:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211EB04 Offset: 0x211EB04
        public float get_FreeSpacePercentage()
        {
            if (this.componentHolder == 0) {
                x0 = this;
                goto L_211EB30;
            }
            return this;
            L_211EB30:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211EB34 Offset: 0x211EB34
        public IEnumerable<KeyValuePair<CargoClass, int>> get_Cargos()
        {
            if ((*(0x3B0BD63) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27));
                goto L_211EB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27));
            *(0x3B0BD63) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<get_Cargos>d__27));
            L_211EB68:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_211EBB4;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x28) = t1;
            MEM64(x0 + 0x30) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this);
            return x0;
            L_211EBB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EBEC Offset: 0x211EBEC
        public IEnumerable<CargoClass> get_CargoClasses()
        {
            if ((*(0x3B0BD64) & 1) != 0) {
                x19 = this;
                goto L_211EC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.get_Keys()));
            *(0x3B0BD64) = 1;
            L_211EC18:
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211EC38;
            }
            return System.Collections.Generic.Dictionary<object, int>.get_Keys(this.cargos); // tail call
            L_211EC38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EC3C Offset: 0x211EC3C
        public float get_UsagePercent()
        {
            if (this.componentHolder == 0) {
                x0 = this;
                goto L_211EC5C;
            }
            return this;
            L_211EC5C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211EC60 Offset: 0x211EC60
        public float get_Usage()
        {
            return this;
        }

        // RVA: 0x211EC68 Offset: 0x211EC68
        public int get_DistintCount()
        {
            if ((*(0x3B0BD65) & 1) != 0) {
                x19 = this;
                goto L_211EC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.get_Count()));
            *(0x3B0BD65) = 1;
            L_211EC94:
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211ECB4;
            }
            return System.Collections.Generic.Dictionary<object, int>.get_Count(this.cargos); // tail call
            L_211ECB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211ECB8 Offset: 0x211ECB8
        public bool get_IsEmpty()
        {
            if ((*(0x3B0BD66) & 1) != 0) {
                x19 = this;
                goto L_211ECE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.get_Count()));
            *(0x3B0BD66) = 1;
            L_211ECE4:
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211ED10;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.get_Count(this.cargos);
            return (t1 == 0 ? 1 : 0);
            L_211ED10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EABC Offset: 0x211EABC
        public float get_Capacity()
        {
            if (this.componentHolder == 0) {
                x0 = this;
                goto L_211EAD4;
            }
            return this;
            L_211EAD4:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211ED14 Offset: 0x211ED14
        public UnitComponentHolder get_UnitComponents()
        {
            return this.componentHolder;
        }

        // RVA: 0x211ED1C Offset: 0x211ED1C
        public void set_UnitComponents(UnitComponentHolder value)
        {
            this.componentHolder = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x211ED24 Offset: 0x211ED24
        public Unit get_Unit()
        {
            if ((*(0x3B0BD67) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_211ED58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD67) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_211ED58:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.componentHolder;
                goto L_211ED6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.componentHolder;
            L_211ED6C:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_211ED90;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_211ED9C;
            }
            x0 = MEM64(x19 + 0x188);
            L_211ED90:
            return x0;
            L_211ED9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EDA0 Offset: 0x211EDA0
        public bool get_IsFull()
        {
            if (this.componentHolder == 0) {
                x0 = this;
                goto L_211EDD0;
            }
            return (max((MEM32(this.componentHolder + 0xD0) - this.load), 0) == 0 ? 1 : 0);
            L_211EDD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EDD4 Offset: 0x211EDD4
        public bool get_IsOverloaded()
        {
            if (this.componentHolder == 0) {
                x0 = this;
                goto L_211EDF8;
            }
            return (this.load > MEM32(this.componentHolder + 0xD0) ? 1 : 0);
            L_211EDF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EDFC Offset: 0x211EDFC
        public float get_Load()
        {
            return this;
        }

        // RVA: 0x211EE04 Offset: 0x211EE04
        public bool CanChangeCargo(float additionalVolume)
        {
            if ((this.load + f0) >= 0) {
                f1 = (this.load + f0);
                x0 = this;
                x1 = additionalVolume;
                goto L_211EE20;
            }
            x0 = 0;
            goto L_211EE40;
            L_211EE20:
            if (MEM64(x0 + 0x28) == 0) goto L_211EE48;
            x0 = ((f0 < 0 ? 1 : 0) | (f1 <= MEM32(MEM64(x0 + 0x28) + 0xD0) ? 1 : 0));
            L_211EE40:
            return x0;
            L_211EE48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EE4C Offset: 0x211EE4C
        public bool CanChangeCargo(CargoClass cargoType, int quantityChange)
        {
            if (((quantityChange >> 31) & 1) != 0) {
                x1 = cargoType;
                x19 = quantityChange;
                x2 = quantityChange;
                x20 = cargoType;
                x21 = this;
                goto L_211EEB0;
            }
            if (this.componentHolder == 0) {
                x0 = this;
                goto L_211EF10;
            }
            if (cargoType == 0) goto L_211EF10;
            goto L_211EEFC;
            L_211EEB0:
            if (*(0x3B09D98) != 0) goto L_211EED0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            L_211EED0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_211EEE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_211EEE8:
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(this, cargoType);
            L_211EEFC:
            return (t1 >= (-quantityChange) ? 1 : 0);
            L_211EF10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EF30 Offset: 0x211EF30
        public int GetFreeSpaceFor(CargoClass cargoClass)
        {
            if (cargoClass == 0) {
                x0 = this;
                x1 = cargoClass;
                goto L_211EF90;
            }
            if (MEM32(cargoClass + 0x64) <= 0) goto L_211EF84;
            if (this.componentHolder == 0) goto L_211EF90;
            x0 = (((max((MEM32(this.componentHolder + 0xD0) - this.load), 0) / MEM32(cargoClass + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((max((MEM32(this.componentHolder + 0xD0) - this.load), 0) / MEM32(cargoClass + 0x64))))) & ~ ((max((MEM32(this.componentHolder + 0xD0) - this.load), 0) / MEM32(cargoClass + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((max((MEM32(this.componentHolder + 0xD0) - this.load), 0) / MEM32(cargoClass + 0x64))))));
            goto L_211EF88;
            L_211EF84:
            x0 = 0x7fffffff;
            L_211EF88:
            return x0;
            L_211EF90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EF94 Offset: 0x211EF94
        public int GetFreeSpaceFor(CargoClass cargoClass, float cargoCapactyMultiplier)
        {
            if (cargoClass == 0) {
                x0 = this;
                x1 = cargoClass;
                x2 = cargoCapactyMultiplier;
                goto L_211EFF0;
            }
            if (MEM32(cargoClass + 0x64) <= 0) goto L_211EFE4;
            if (this.componentHolder == 0) goto L_211EFF0;
            x0 = (((((MEM32(this.componentHolder + 0xD0) * f0) - this.load) / MEM32(cargoClass + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((((MEM32(this.componentHolder + 0xD0) * f0) - this.load) / MEM32(cargoClass + 0x64))))) & ~ ((((MEM32(this.componentHolder + 0xD0) * f0) - this.load) / MEM32(cargoClass + 0x64)) == 0x7f800000 ? -0x80000000 : ((int)((((MEM32(this.componentHolder + 0xD0) * f0) - this.load) / MEM32(cargoClass + 0x64))))));
            goto L_211EFE8;
            L_211EFE4:
            x0 = 0x7fffffff;
            L_211EFE8:
            return x0;
            L_211EFF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211EFF4 Offset: 0x211EFF4
        public bool AddToCargoIfFits(CargoClass cargoType, int amount)
        {
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(this, cargoType, amount, 0); // tail call
        }

        // RVA: 0x211EFFC Offset: 0x211EFFC
        public bool AddToCargoIfFits(CargoBayItem cargoBayItem)
        {
            if (cargoBayItem == 0) {
                x0 = this;
                x1 = cargoBayItem;
                goto L_211F01C;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(this, MEM64(cargoBayItem + 0x10), MEM32(cargoBayItem + 0x18), 0); // tail call
            L_211F01C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211B1F4 Offset: 0x211B1F4
        public bool AddToCargo(CargoClass cargoType, int delta, bool ignoreCapacity)
        {
            if ((*(0x3B0BD68) & 1) != 0) {
                x1 = cargoType;
                x19 = this;
                x2 = delta;
                x20 = cargoType;
                x21 = delta;
                x22 = ignoreCapacity;
                x3 = ignoreCapacity;
                goto L_211B288;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("Failed to cargo of unit {0}. Usage would exceed available space" /* string literal */);
            *(0x3B0BD68) = 1;
            L_211B288:
            local_c = 0;
            if (delta == 0) goto L_211B528;
            local_c = 0;
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211B540;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.TryGetValue(this.cargos, cargoType, (sp + 12));
            if (((delta >> 31) & 1) == 0) {
                x0 = t1;
                x23 = 0x3b0b000;
                goto L_211B300;
            }
            if (*(0x3B09D98) != 0) {
                x23 = 0x3b0b000;
                goto L_211B2DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            x23 = 0x3b0b000;
            L_211B2DC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_211B2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_211B2F4:
            x21 = (x23 >= (-delta) ? delta : -x23);
            L_211B300:
            if (cargoType == 0) goto L_211B540;
            if ((MEM32(cargoType + 0x64) * (float)(x21)) <= 0) {
                f0 = (MEM32(cargoType + 0x64) * (float)(x21));
                goto L_211B340;
            }
            if (this.componentHolder == 0) goto L_211B540;
            f0 = (MEM32(cargoType + 0x64) * (float)(x21));
            x8 = ((MEM32(cargoType + 0x64) * (float)(x21)) <= max((MEM32(this.componentHolder + 0xD0) - this.load), 0) ? 1 : 0);
            goto L_211B344;
            L_211B340:
            x8 = 1;
            L_211B344:
            if ((x8 | (ignoreCapacity & 1)) == 0) goto L_211B404;
            MEM32((this + 0x30)) = (f0 + this.load);
            if (MEM8(cargoType + 0x48) == 0) {
                f1 = (f0 + this.load);
                x22 = (this + 0x30);
                goto L_211B374;
            }
            this.equpmentLoad = (f0 + this.equpmentLoad);
            f1 = (f0 + this.load);
            x22 = (this + 0x30);
            L_211B374:
            if (MEM8(cargoType + 0x4A) == 0) goto L_211B398;
            this.tradableCargoLoad = ((f0 * (float)(MEM32(cargoType + 0x28))) + this.tradableCargoLoad);
            L_211B398:
            if (this.equpmentLoad >= 0) goto L_211B3A8;
            this.equpmentLoad = 0;
            L_211B3A8:
            if (this.tradableCargoLoad >= 0) goto L_211B3B8;
            this.tradableCargoLoad = 0;
            L_211B3B8:
            if (this.tradableCargoValue >= 0) goto L_211B3C8;
            this.tradableCargoValue = 0;
            L_211B3C8:
            if (f1 >= 0) goto L_211B3D4;
            MEM32(x22) = 0;
            L_211B3D4:
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211B540;
            }
            if ((x21 + x23) <= 0) {
                x0 = this.cargos;
                goto L_211B4BC;
            }
            System.Collections.Generic.Dictionary<object, int>.set_Item(this.cargos, cargoType, (x21 + x23));
            x21 = (x21 + x23);
            goto L_211B4F4;
            L_211B404:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_211B41C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_211B41C:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_211B4B4;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (x0 == 0) {
                x0 = t3;
                goto L_211B540;
            }
            if (t3 == 0) {
                x0 = t3;
                x20 = x0;
                x21 = t3;
                goto L_211B468;
            }
            il2cpp_helper_0xB0EA84(t3);
            if (x0 == 0) goto L_211B548;
            x20 = x0;
            x21 = t3;
            L_211B468:
            if (MEM32(x20 + 0x18) == 0) goto L_211B544;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("Failed to cargo of unit {0}. Usage would exceed available space" /* string literal */);
                goto L_211B4A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("Failed to cargo of unit {0}. Usage would exceed available space" /* string literal */);
            L_211B4A0:
            UnityEngine.Debug.LogWarningFormat(this, MEM64(x22), x20);
            L_211B4B4:
            x0 = 0;
            goto L_211B52C;
            L_211B4BC:
            System.Collections.Generic.Dictionary<object, int>.Remove(x0, x20);
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211B540;
            }
            t4 = System.Collections.Generic.Dictionary<object, int>.get_Count(this.cargos);
            if (t4 != 0) {
                x21 = 0;
                goto L_211B4F4;
            }
            MEM64(x22) = 0;
            MEM64(x22 + 0x8) = 0;
            x21 = 0;
            L_211B4F4:
            if (this.CargoAddRemove == 0) goto L_211B51C;
            t5 = INDIRECT_CALL(MEM64(this.CargoAddRemove + 0x18))(MEM64(this.CargoAddRemove + 0x40), this, x20, (x21 - 0), MEM64(this.CargoAddRemove + 0x28), x5, x6, x7);
            L_211B51C:
            t6 = UnityEngine.Time.get_time();
            this.lastChangedTime = t6;
            L_211B528:
            x0 = 1;
            L_211B52C:
            return x0;
            L_211B540:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211B544:
            il2cpp_helper_0xB0EBC8(x0);
            L_211B548:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x211F028 Offset: 0x211F028
        public bool HasCargo()
        {
            if ((*(0x3B0BD69) & 1) != 0) {
                x19 = this;
                goto L_211F054;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.get_Count()));
            *(0x3B0BD69) = 1;
            L_211F054:
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211F080;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.get_Count(this.cargos);
            return (t1 > 0 ? 1 : 0);
            L_211F080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211F084 Offset: 0x211F084
        public bool HasCargo(CargoClass cargoType)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(this, cargoType);
            return (t1 > 0 ? 1 : 0);
        }

        // RVA: 0x211EF14 Offset: 0x211EF14
        public bool HasCargo(CargoClass cargoType, int amount)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(this, cargoType);
            return (t1 >= amount ? 1 : 0);
        }

        // RVA: 0x211F09C Offset: 0x211F09C
        public int GetCountOf(CargoClass cargoType)
        {
            if ((*(0x3B0BD6A) & 1) != 0) {
                x1 = cargoType;
                x19 = cargoType;
                x20 = this;
                goto L_211F0D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.TryGetValue()));
            *(0x3B0BD6A) = 1;
            L_211F0D0:
            local_c = 0;
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211F110;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.TryGetValue(this.cargos, cargoType, (sp + 12));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_211F110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211F114 Offset: 0x211F114
        public float GetVolumeOf(CargoClass cargoType)
        {
            if ((*(0x3B0BD6B) & 1) != 0) {
                x1 = cargoType;
                x19 = cargoType;
                x20 = this;
                goto L_211F148;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.TryGetValue()));
            *(0x3B0BD6B) = 1;
            L_211F148:
            local_c = 0;
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211F198;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.TryGetValue(this.cargos, cargoType, (sp + 12));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_211F188;
            }
            if (cargoType == 0) {
                x0 = t1;
                goto L_211F198;
            }
            x0 = t1;
            L_211F188:
            return x0;
            L_211F198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211F19C Offset: 0x211F19C
        public float GetNormalizedCapacity()
        {
            if (this.componentHolder == 0) {
                x0 = this;
                goto L_211F1BC;
            }
            return this;
            L_211F1BC:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x211F1C0 Offset: 0x211F1C0
        public void RemoveCargoType(CargoClass cargoType)
        {
        }

        // RVA: 0x211F1C8 Offset: 0x211F1C8
        public void SetCount(CargoClass cargoType, int count)
        {
            if ((*(0x3B0BD6C) & 1) != 0) {
                x1 = cargoType;
                x19 = cargoType;
                x2 = count;
                x20 = count;
                x21 = this;
                goto L_211F200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.TryGetValue()));
            *(0x3B0BD6C) = 1;
            L_211F200:
            local_c = 0;
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211F24C;
            }
            System.Collections.Generic.Dictionary<object, int>.TryGetValue(this.cargos, cargoType, (sp + 12));
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(this, cargoType, (count - 0), 0);
            return;
            L_211F24C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211F250 Offset: 0x211F250
        public CargoBayItem[] GetCargoItems()
        {
            if ((*(0x3B0BD6D) & 1) != 0) {
                x19 = this;
                goto L_211F2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            *(0x3B0BD6D) = 1;
            L_211F2EC:
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211F440;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.get_Count(this.cargos);
            il2cpp_helper_0xB0E9F0(typeof(Pixelfactor.IP.Engine.CargoBayItem[]));
            if (this.cargos == 0) goto L_211F440;
            t2 = System.Collections.Generic.Dictionary<object, int>.GetEnumerator(this.cargos);
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            x0 = t2;
            x19 = x0;
            x22 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            x25 = 0;
            L_211F37C:
            t3 = System.Collections.Generic.Dictionary.Enumerator<object, int>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_211F3FC;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_211F428;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            MEM64(x0 + 0x10) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x21);
            MEM32(x0 + 0x18) = x26;
            if (x19 == 0) goto L_211F42C;
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_211F430;
            if (x25 >= MEM32(x19 + 0x18)) goto L_211F43C;
            MEM64((x19 + x25) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((x19 + x25) + 0x20), x0);
            x25 = (x25 + 1);
            goto L_211F37C;
            L_211F3FC:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((sp + 0x30));
            L_211F408:
            return x19;
            L_211F428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211F42C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211F430:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_211F43C:
            il2cpp_helper_0xB0EBC8(x0);
            L_211F440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211F458;
            L_211F458:
            if (x1 != 1) goto L_211F484;
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((sp + 0x30));
            if (MEM64(t4) == 0) goto L_211F408;
            il2cpp_helper_0xAF5570(MEM64(t4));
            L_211F484:
            x19 = x0;
            x20 = 0;
            goto L_211F494;
            L_211F494:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_211F4AC;
            _Unwind_Resume(x19);
            L_211F4AC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x211F4B8 Offset: 0x211F4B8
        public IEnumerable<KeyValuePair<CargoClass, int>> GetCargos()
        {
            return this.cargos;
        }

        // RVA: 0x211F4C0 Offset: 0x211F4C0
        public int CalculateCargoValue()
        {
            if ((*(0x3B0BD6E) & 1) != 0) {
                x19 = this;
                goto L_211F52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            *(0x3B0BD6E) = 1;
            L_211F52C:
            local_20 = 0;
            local_0 = f0;
            local_8 = f0;
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211F5BC;
            }
            System.Collections.Generic.Dictionary<object, int>.GetEnumerator(this.cargos);
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.MoveNext()));
            L_211F568:
            t1 = System.Collections.Generic.Dictionary.Enumerator<object, int>.MoveNext(sp);
            if ((t1 & 1) == 0) goto L_211F598;
            if (local_10 == 0) {
                x0 = t1;
                goto L_211F5B8;
            }
            if (MEM8(local_10 + 0x25) != 0) goto L_211F568;
            x19 = (x19 + (MEM32(local_10 + 0x28) * local_18));
            goto L_211F568;
            L_211F598:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            L_211F5A4:
            return x19;
            L_211F5B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211F5BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211F5C4:
            if (x1 != 1) {
                x21 = x0;
                goto L_211F600;
            }
            t2 = __cxa_begin_catch(x0);
            __cxa_end_catch(t2);
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (MEM64(t2) == 0) goto L_211F5A4;
            il2cpp_helper_0xAF5570(MEM64(t2));
            x21 = x0;
            L_211F600:
            x20 = 0;
            goto L_211F60C;
            L_211F60C:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (x20 != 0) goto L_211F62C;
            _Unwind_Resume(x21);
            L_211F62C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x211F638 Offset: 0x211F638
        public int CalculateCargoValueExcludingEquipment()
        {
            if ((*(0x3B0BD6F) & 1) != 0) {
                x19 = this;
                goto L_211F6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            *(0x3B0BD6F) = 1;
            L_211F6A4:
            local_20 = 0;
            local_0 = f0;
            local_8 = f0;
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211F73C;
            }
            System.Collections.Generic.Dictionary<object, int>.GetEnumerator(this.cargos);
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.MoveNext()));
            L_211F6E0:
            t1 = System.Collections.Generic.Dictionary.Enumerator<object, int>.MoveNext(sp);
            if ((t1 & 1) == 0) goto L_211F718;
            if (local_10 == 0) {
                x0 = t1;
                goto L_211F738;
            }
            if (MEM8(local_10 + 0x25) != 0) goto L_211F6E0;
            if (MEM8(local_10 + 0x48) != 0) goto L_211F6E0;
            x19 = (x19 + (MEM32(local_10 + 0x28) * local_18));
            goto L_211F6E0;
            L_211F718:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            L_211F724:
            return x19;
            L_211F738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211F73C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211F744:
            if (x1 != 1) {
                x21 = x0;
                goto L_211F780;
            }
            t2 = __cxa_begin_catch(x0);
            __cxa_end_catch(t2);
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (MEM64(t2) == 0) goto L_211F724;
            il2cpp_helper_0xAF5570(MEM64(t2));
            x21 = x0;
            L_211F780:
            x20 = 0;
            goto L_211F78C;
            L_211F78C:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (x20 != 0) goto L_211F7AC;
            _Unwind_Resume(x21);
            L_211F7AC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x211F7B8 Offset: 0x211F7B8
        public void RemoveAllCargo()
        {
            if ((*(0x3B0BD70) & 1) != 0) {
                x19 = this;
                goto L_211F7E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.Clear()));
            *(0x3B0BD70) = 1;
            L_211F7E4:
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211F80C;
            }
            System.Collections.Generic.Dictionary<object, int>.Clear(this.cargos);
            this.load = 0;
            this.tradableCargoLoad = 0;
            return;
            L_211F80C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211F020 Offset: 0x211F020
        private void ClearCounts()
        {
            this.load = 0;
            this.tradableCargoLoad = 0;
            return;
        }

        // RVA: 0x211F810 Offset: 0x211F810
        public void RemoveAllEquipment()
        {
            if ((*(0x3B0BD71) & 1) != 0) {
                x19 = this;
                goto L_211F87C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.get_Keys()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c.<RemoveAllEquipment>b__72_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c));
            *(0x3B0BD71) = 1;
            L_211F87C:
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_211F9A8;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.get_Keys(this.cargos);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c);
                goto L_211F8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c));
            x20 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c);
            L_211F8B8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_211F924;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<CargoClass, bool>));
                goto L_211F8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<CargoClass, bool>));
            x8 = MEM64(x23);
            L_211F8E0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_211F9A8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.<>c.<RemoveAllEquipment>b__72_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_211F924:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            t3 = System.Linq.Enumerable.ToArray<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_211F9A8;
            }
            if (MEM64(t3 + 0x18) < 1) goto L_211F994;
            x0 = t3;
            x20 = t3;
            x21 = 0;
            x22 = (t3 + 0x20);
            x8 = (MEM64(t3 + 0x18) & 0xffffffff);
            L_211F96C:
            if (x21 >= x8) goto L_211F9A4;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.SetCount(this, MEM64(x22[x21]), 0);
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_211F96C;
            }
            L_211F994:
            return;
            L_211F9A4:
            il2cpp_helper_0xB0EBC8(x0);
            L_211F9A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211F9AC Offset: 0x211F9AC
        public void EjectCargo(CargoClass cargoClass, int quantity, bool playAudio = True)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(this, cargoClass);
            if ((t1 < quantity ? t1 : quantity) < 1) {
                x19 = this;
                x20 = playAudio;
                goto L_211FA18;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(this, cargoClass, (-(t1 < quantity ? t1 : quantity)), 0);
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_211FA60;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDocked(t2);
            if ((t3 & 1) != 0) goto L_211FA18;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CreateEjectedCargoItem(this, cargoClass, (t1 < quantity ? t1 : quantity));
            L_211FA18:
            if ((playAudio & 1) == 0) goto L_211FA50;
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_211FA60;
            }
            if (MEM8(t4 + 0x18) == 0) goto L_211FA50;
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_211FA60;
            }
            Pixelfactor.IP.Engine.Unit.PlayEjectCargoAudioSource(t5); // tail call
            return;
            L_211FA50:
            return;
            L_211FA60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211FDA4 Offset: 0x211FDA4
        public void GiveMinCargo(CargoClass cargoClass, int minAmount)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(this, cargoClass);
            if ((minAmount - t1) < 1) goto L_211FDE0;
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(this, cargoClass, (minAmount - t1), 1); // tail call
            L_211FDE0:
            return;
        }

        // RVA: 0x211FA64 Offset: 0x211FA64
        private Cargo CreateEjectedCargoItem(CargoClass cargoClass, int quantity)
        {
            if ((*(0x3B0BD72) & 1) != 0) {
                x1 = cargoClass;
                x19 = this;
                x2 = quantity;
                x20 = quantity;
                x21 = cargoClass;
                goto L_211FABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD72) = 1;
            L_211FABC:
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_211FDA0;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (*(0x3B080F3) != 0) {
                x0 = t2;
                x22 = t2;
                goto L_211FAF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            x22 = t2;
            L_211FAF4:
            if (x22 == 0) goto L_211FDA0;
            UnityEngine.Transform.TransformDirection(x22, 0);
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_211FDA0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x1B8))(t3, MEM64(MEM64(t3) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_211FDA0;
            }
            if (MEM8(t5 + 0xB1) == 0) {
                f10 = f1;
                f12 = f2;
                f13 = f0;
                f14 = f1;
                f15 = f2;
                f9 = f0;
                goto L_211FC2C;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_211FDA0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = f1;
                f12 = f2;
                f13 = f0;
                f14 = f1;
                f15 = f2;
                f9 = f0;
                x22 = MEM64(t6 + 0x70);
                goto L_211FB8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = f1;
            f12 = f2;
            f13 = f0;
            f14 = f1;
            f15 = f2;
            f9 = f0;
            x22 = MEM64(t6 + 0x70);
            L_211FB8C:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_211FC2C;
            t8 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_211FDA0;
            }
            if (MEM64(t8 + 0x70) == 0) {
                x0 = t8;
                goto L_211FDA0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(MEM64(t8 + 0x70) + 0x64);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_211FBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(MEM64(t8 + 0x70) + 0x64);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_211FBD0:
            if (*(0x3B07B16) != 0) goto L_211FBF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_211FBF0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_211FC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_211FC04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_211FDA0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_211FDA0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_211FDA0;
            if (f8 < 0) goto L_211FD94;
            L_211FC2C:
            t9 = UnityEngine.Random.Range(0, x1);
            f11 = ?;
            f14 = (f14 + t9);
            x22 = 1;
            L_211FC48:
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t10 == 0) {
                x0 = t10;
                goto L_211FDA0;
            }
            local_0 = f15;
            local_8 = f14;
            local_8 = f13;
            local_10 = f12;
            if (MEM64(t10 + 0xE0) == 0) {
                x0 = MEM64(t10 + 0xE0);
                goto L_211FDA0;
            }
            t11 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t10 + 0xE0));
            Pixelfactor.Maths.RandomXZDirection();
            t12 = UnityEngine.Random.get_value();
            t13 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t13 == 0) {
                x0 = t13;
                goto L_211FDA0;
            }
            t14 = Pixelfactor.IP.Engine.Unit.CreateCargoItem(t13, cargoClass, quantity, 0);
            if (t14 == 0) {
                x0 = t14;
                goto L_211FDA0;
            }
            t15 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t15 == 0) {
                x0 = t15;
                goto L_211FDA0;
            }
            if (MEM64(t14 + 0x40) == 0) {
                x0 = t15;
                goto L_211FDA0;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(MEM64(t14 + 0x40), MEM64(t15 + 0xA8));
            if ((x22 & 1) != 0) {
                x20 = t14;
                goto L_211FD54;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.ApplyForcesIfActive(this, t14, x2);
            x20 = t14;
            L_211FD54:
            Pixelfactor.IP.Engine.Cargo.SetSpawnTime(x20);
            Pixelfactor.IP.Engine.Cargo.SetHealthBasedOnVolume(x20);
            return x20;
            L_211FD94:
            f11 = ?;
            x22 = 0;
            goto L_211FC48;
            L_211FDA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211FDEC Offset: 0x211FDEC
        private void ApplyForcesIfActive(Cargo cargo, Vector3 worldBack)
        {
            if ((*(0x3B0BD73) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = cargo;
                x19 = this;
                x2 = worldBack;
                x20 = cargo;
                goto L_211FE40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Rigidbody>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD73) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_211FE40:
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_211FF50;
            }
            if (MEM8(t1 + 0xB1) == 0) goto L_211FF38;
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_211FF50;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(t2 + 0x70);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_211FE80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(t2 + 0x70);
            x22 = &slot(typeof(UnityEngine.Object));
            L_211FE80:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_211FF38;
            if (cargo == 0) {
                x0 = t3;
                goto L_211FF50;
            }
            t4 = UnityEngine.Component.get_gameObject(cargo);
            if (t4 == 0) {
                x0 = t4;
                goto L_211FF50;
            }
            t5 = UnityEngine.GameObject.GetComponent<object>(t4);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_211FED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_211FED0:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_211FF38;
            if (this.componentHolder == 0) {
                x0 = t6;
                goto L_211FF50;
            }
            if (MEM64(this.componentHolder + 0xF8) == 0) {
                x0 = MEM64(this.componentHolder + 0xF8);
                goto L_211FF50;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this.componentHolder + 0xF8));
            if (t7 == 0) {
                x0 = t7;
                goto L_211FF50;
            }
            if (x20 == 0) {
                x0 = t7;
                goto L_211FF50;
            }
            UnityEngine.Rigidbody.AddForce(x20, 0, 0); // tail call
            return;
            L_211FF38:
            return;
            L_211FF50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211FF54 Offset: 0x211FF54
        public bool HasTradableCargos()
        {
            if ((*(0x3B0BD74) & 1) != 0) {
                x19 = this;
                goto L_211FFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            *(0x3B0BD74) = 1;
            L_211FFC0:
            local_20 = 0;
            local_0 = f0;
            local_8 = f0;
            if (this.cargos == 0) {
                x0 = this.cargos;
                goto L_2120064;
            }
            System.Collections.Generic.Dictionary<object, int>.GetEnumerator(this.cargos);
            x19 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<CargoClass, int>.MoveNext()));
            L_211FFF8:
            t1 = System.Collections.Generic.Dictionary.Enumerator<object, int>.MoveNext(sp);
            if ((t1 & 1) == 0) goto L_2120030;
            if (local_10 == 0) {
                x0 = t1;
                goto L_2120060;
            }
            if (MEM8(local_10 + 0x4A) == 0) goto L_211FFF8;
            if (local_18 < 1) goto L_211FFF8;
            x20 = 1;
            x21 = 4;
            goto L_2120038;
            L_2120030:
            x20 = 0;
            x21 = 5;
            L_2120038:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            L_2120044:
            return ((x21 == 4 ? 1 : 0) & x20);
            L_2120060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2120064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212006C:
            if (x1 != 1) {
                x20 = x0;
                goto L_21200AC;
            }
            t2 = __cxa_begin_catch(x0);
            __cxa_end_catch(t2);
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (MEM64(t2) != 0) {
                x19 = MEM64(t2);
                goto L_21200B4;
            }
            x20 = 0;
            x21 = 0;
            goto L_2120044;
            L_21200AC:
            x19 = 0;
            goto L_21200C0;
            L_21200B4:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_21200C0:
            System.Collections.Generic.Dictionary.Enumerator<object, int>.Dispose(sp);
            if (x19 != 0) goto L_21200E0;
            _Unwind_Resume(x20);
            L_21200E0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21200EC Offset: 0x21200EC
        public void .ctor()
        {
            if ((*(0x3B0BD75) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<CargoClass, int>));
                goto L_212012C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<CargoClass, int>));
            *(0x3B0BD75) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<CargoClass, int>));
            L_212012C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2120174;
            System.Collections.Generic.Dictionary<object, int>.ctor(x0, 10);
            this.cargos = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2120174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
