// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 352
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class ScreenNavigationRequestSimple : IScreenNavigationRequest
    {
        // ---- Fields ----
        private bool <IgnoreIfExistingRequest>k__BackingField; // 0x10
        private bool <LoadOnly>k__BackingField; // 0x11
        private ScreenBase <ScreenResult>k__BackingField; // 0x18
        private Type <ScreenType>k__BackingField; // 0x20
        private ReuseScreenMode <ReuseLoadedExistingScreen>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x2170D10 Offset: 0x2170D10
        public bool get_IgnoreIfExistingRequest()
        {
            return this.<IgnoreIfExistingRequest>k__BackingField;
        }

        // RVA: 0x2170D18 Offset: 0x2170D18
        public void set_IgnoreIfExistingRequest(bool value)
        {
            this.<IgnoreIfExistingRequest>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x2170D24 Offset: 0x2170D24
        public bool get_LoadOnly()
        {
            return this.<LoadOnly>k__BackingField;
        }

        // RVA: 0x2170D2C Offset: 0x2170D2C
        public void set_LoadOnly(bool value)
        {
            this.<LoadOnly>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x2170D38 Offset: 0x2170D38
        public ScreenBase get_ScreenResult()
        {
            return this.<ScreenResult>k__BackingField;
        }

        // RVA: 0x2170D40 Offset: 0x2170D40
        public void set_ScreenResult(ScreenBase value)
        {
            this.<ScreenResult>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2170D48 Offset: 0x2170D48
        public Type get_ScreenType()
        {
            return this.<ScreenType>k__BackingField;
        }

        // RVA: 0x2170D50 Offset: 0x2170D50
        public void set_ScreenType(Type value)
        {
            this.<ScreenType>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2170D58 Offset: 0x2170D58
        public ReuseScreenMode get_ReuseLoadedExistingScreen()
        {
            return this.<ReuseLoadedExistingScreen>k__BackingField;
        }

        // RVA: 0x2170D60 Offset: 0x2170D60
        public void set_ReuseLoadedExistingScreen(ReuseScreenMode value)
        {
            this.<ReuseLoadedExistingScreen>k__BackingField = value;
            return;
        }

        // RVA: 0x2170D68 Offset: 0x2170D68
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
