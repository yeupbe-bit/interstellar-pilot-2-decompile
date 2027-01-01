// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios.RandomEvents
// TypeDefIndex: 1013
// ============================================================================
namespace Pixelfactor.IP.Scenarios.RandomEvents
{
    public class NewDerilectShipEventUnitClassPopulator : MonoBehaviour
    {
        // ---- Fields ----
        private NewDerilectShip newDerilectShipEvent; // 0x18
        private bool hasInitialised; // 0x20

        // ---- Methods ----

        // RVA: 0x1F00E98 Offset: 0x1F00E98
        private void Awake()
        {
            if ((*(0x3B0AA87) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<NewDerilectShip>()));
                goto L_1F00ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NewDerilectShip>()));
            *(0x3B0AA87) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<NewDerilectShip>()));
            L_1F00ECC:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.newDerilectShipEvent = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x1F00EF0 Offset: 0x1F00EF0
        private void Update()
        {
            if ((*(0x3B0AA88) & 1) != 0) {
                x19 = this;
                goto L_1F00F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AA88) = 1;
            L_1F00F28:
            if (this.hasInitialised != 0) goto L_1F01024;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F00F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F00F48:
            if (*(0x3B07B16) != 0) goto L_1F00F68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F00F68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F00F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F00F84:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F00FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F00FA0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F01024;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.newDerilectShipEvent;
                goto L_1F00FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.newDerilectShipEvent;
            L_1F00FC8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F00FF8;
            t3 = Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.GetUnitClasses(t2);
            if (this.newDerilectShipEvent == 0) {
                x0 = t3;
                goto L_1F01030;
            }
            MEM64(this.newDerilectShipEvent + 0x50) = t3;
            IL2CPP_WRITE_BARRIER((this.newDerilectShipEvent + 0x50), t3);
            L_1F00FF8:
            this.hasInitialised = 1;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F01010;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F01010:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_1F01024:
            return;
            L_1F01030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01034 Offset: 0x1F01034
        public List<UnitClass> GetUnitClasses()
        {
            if ((*(0x3B0AA89) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F010A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c.<GetUnitClasses>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c));
            *(0x3B0AA89) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F010A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F010B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F010B4:
            if (*(0x3B07B16) != 0) goto L_1F010D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F010D4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F010E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F010E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F011B0;
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c);
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
                x22 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c));
                goto L_1F01114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c));
            x0 = typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c);
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
            x22 = &slot(typeof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c));
            L_1F01114:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F0117C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<UnitClass, bool>));
                goto L_1F01138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<UnitClass, bool>));
            L_1F01138:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F011B0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.RandomEvents.NewDerilectShipEventUnitClassPopulator.<>c.<GetUnitClasses>b__4_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1F0117C:
            System.Linq.Enumerable.Where<object>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_1F011B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F011B4 Offset: 0x1F011B4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
