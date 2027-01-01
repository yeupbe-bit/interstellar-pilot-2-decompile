// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 328
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public interface IScreenNavigationRequest
    {
        // ---- Methods ----

        public abstract Type get_ScreenType();

        public abstract ScreenBase get_ScreenResult();

        public abstract void set_ScreenResult(ScreenBase value);

        public abstract bool get_LoadOnly();

        public abstract void set_LoadOnly(bool value);

        public abstract bool get_IgnoreIfExistingRequest();

        public abstract void set_IgnoreIfExistingRequest(bool value);

        public abstract ReuseScreenMode get_ReuseLoadedExistingScreen();

        public abstract void set_ReuseLoadedExistingScreen(ReuseScreenMode value);
    }
}
