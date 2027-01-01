// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.FleetOrders
// TypeDefIndex: 9984
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.FleetOrders
{
    public class ModelFleetOrderCollection
    {
        // ---- Fields ----
        private List<ModelFleetOrder> <Orders>k__BackingField; // 0x10
        private List<ModelFleetOrder> <QueuedOrders>k__BackingField; // 0x18
        private ModelActiveFleetOrder <CurrentOrder>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E5F3E0 Offset: 0x1E5F3E0
        public List<ModelFleetOrder> get_Orders()
        {
            return this.<Orders>k__BackingField;
        }

        // RVA: 0x1E5F3E8 Offset: 0x1E5F3E8
        public void set_Orders(List<ModelFleetOrder> value)
        {
            this.<Orders>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5F3F0 Offset: 0x1E5F3F0
        public List<ModelFleetOrder> get_QueuedOrders()
        {
            return this.<QueuedOrders>k__BackingField;
        }

        // RVA: 0x1E5F3F8 Offset: 0x1E5F3F8
        public void set_QueuedOrders(List<ModelFleetOrder> value)
        {
            this.<QueuedOrders>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5F400 Offset: 0x1E5F400
        public ModelActiveFleetOrder get_CurrentOrder()
        {
            return this.<CurrentOrder>k__BackingField;
        }

        // RVA: 0x1E5F408 Offset: 0x1E5F408
        public void set_CurrentOrder(ModelActiveFleetOrder value)
        {
            this.<CurrentOrder>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5ADA4 Offset: 0x1E5ADA4
        public void .ctor()
        {
            if ((*(0x3B0A3CA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ModelFleetOrder>));
                goto L_1E5ADE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelFleetOrder>));
            *(0x3B0A3CA) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ModelFleetOrder>));
            L_1E5ADE8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5AE58;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Orders>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E5AE58;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<QueuedOrders>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1E5AE58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
