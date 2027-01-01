// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2308
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public interface IPurchaser
    {
        // ---- Methods ----

        public abstract bool TryGetPriceText(string productId, out string price);

        public abstract void BuyProductID(string productId);

        public abstract IPProduct[] get_Products();

        public abstract void set_Products(IPProduct[] value);

        public abstract bool get_IsInitialised();

        public abstract void add_InitialisationFailed(PurchaserInitialisationFailedHandler value);

        public abstract void remove_InitialisationFailed(PurchaserInitialisationFailedHandler value);

        public abstract void add_PurchaseMade(PurchaseMadeHandler value);

        public abstract void remove_PurchaseMade(PurchaseMadeHandler value);

        public abstract void add_Initialised(PurchaserInitialisedHandler value);

        public abstract void remove_Initialised(PurchaserInitialisedHandler value);

        public abstract void add_PurchasesRestored(PurchasesRestoredHandler value);

        public abstract void remove_PurchasesRestored(PurchasesRestoredHandler value);

        public abstract void Init();

        public abstract void Dispose();

        public abstract void RestorePurchases();

        public abstract Nullable<int> get_InitializationFailureResult();
    }
}
