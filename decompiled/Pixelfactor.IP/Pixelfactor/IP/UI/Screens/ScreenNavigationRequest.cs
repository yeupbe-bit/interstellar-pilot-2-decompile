// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 351
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class ScreenNavigationRequest<T> : IScreenNavigationRequest
    {
        // ---- Fields ----
        private bool loadOnly; // 0x0
        private bool ignoreIfExisingRequest; // 0x0
        private ScreenBase <ScreenResult>k__BackingField; // 0x0
        private ReuseScreenMode <ReuseLoadedExistingScreen>k__BackingField; // 0x0

        // ---- Methods ----

        public Type get_ScreenType() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.get_ScreenType
        // RVA: 0x189002C Offset: 0x189002C
        public Type get_ScreenType()
        {
            if ((*(0x3B07AE7) & 1) != 0) {
                x19 = x1;
                x20 = &slot(typeof(System.Type));
                goto L_1890060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            *(0x3B07AE7) = 1;
            x19 = x1;
            x20 = &slot(typeof(System.Type));
            L_1890060:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
                goto L_189007C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            L_189007C:
            return System.Type.GetTypeFromHandle(x19); // tail call
        }

        public T get_ResultConcrete() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.get_ResultConcrete
        // RVA: 0x1890090 Offset: 0x1890090
        public T get_ResultConcrete()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
                x19 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x10);
                x20 = MEM64(this + 0x18);
                goto L_18900BC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x10));
            x19 = x0;
            x20 = MEM64(this + 0x18);
            L_18900BC:
            if (x20 == 0) goto L_18900DC;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 != 0) goto L_18900E0;
            il2cpp_helper_0xB0EE7C(x20);
            L_18900DC:
            x0 = 0;
            L_18900E0:
            return x0;
        }

        public ScreenBase get_ScreenResult() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.get_ScreenResult
        // RVA: 0x18900EC Offset: 0x18900EC
        public ScreenBase get_ScreenResult()
        {
            return MEM64(this + 0x18);
        }

        public void set_ScreenResult(ScreenBase value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.set_ScreenResult
        // RVA: 0x18900F4 Offset: 0x18900F4
        public void set_ScreenResult(ScreenBase value)
        {
            MEM64(this + 0x18) = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        public bool get_LoadOnly() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.get_LoadOnly
        // RVA: 0x18900FC Offset: 0x18900FC
        public bool get_LoadOnly()
        {
            return MEM8(this + 0x10);
        }

        public void set_LoadOnly(bool value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.set_LoadOnly
        // RVA: 0x1890104 Offset: 0x1890104
        public void set_LoadOnly(bool value)
        {
            MEM8(this + 0x10) = (value & 1);
            return;
        }

        public bool get_IgnoreIfExistingRequest() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.get_IgnoreIfExistingRequest
        // RVA: 0x1890110 Offset: 0x1890110
        public bool get_IgnoreIfExistingRequest()
        {
            return MEM8(this + 0x11);
        }

        public void set_IgnoreIfExistingRequest(bool value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.set_IgnoreIfExistingRequest
        // RVA: 0x1890118 Offset: 0x1890118
        public void set_IgnoreIfExistingRequest(bool value)
        {
            MEM8(this + 0x11) = (value & 1);
            return;
        }

        public ReuseScreenMode get_ReuseLoadedExistingScreen() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.get_ReuseLoadedExistingScreen
        // RVA: 0x1890124 Offset: 0x1890124
        public ReuseScreenMode get_ReuseLoadedExistingScreen()
        {
            return MEM32(this + 0x20);
        }

        public void set_ReuseLoadedExistingScreen(ReuseScreenMode value) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>.set_ReuseLoadedExistingScreen
        // RVA: 0x189012C Offset: 0x189012C
        public void set_ReuseLoadedExistingScreen(ReuseScreenMode value)
        {
            MEM32(this + 0x20) = value;
            return;
        }

        public void .ctor() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ScreenNavigationRequest<object>..ctor
        // RVA: 0x1890134 Offset: 0x1890134
        public void .ctor()
        {
            MEM8(this + 0x11) = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
