// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 213
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ScenarioLoaderUI : MonoBehaviour
    {
        // ---- Fields ----
        private ScenarioLoadData queuedLoadData; // 0x18
        public float LoadScenarioDelay; // 0x20
        private float loadScenarioTime; // 0x24
        private ScenarioLoaderUI.LoadingScenarioHandler LoadingScenario; // 0x28
        private AsyncOperation loadOperation; // 0x30

        // ---- Methods ----

        // RVA: 0x1F8ABFC Offset: 0x1F8ABFC
        public void add_LoadingScenario(ScenarioLoaderUI.LoadingScenarioHandler value)
        {
            if ((*(0x3B0B0A6) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F8AC30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler));
            *(0x3B0B0A6) = 1;
            L_1F8AC30:
            x20 = (this + 0x28);
            x21 = this.LoadingScenario;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler));
            L_1F8AC3C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F8AC64;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F8AC90;
            }
            x8 = t1;
            L_1F8AC64:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F8AC3C;
            }
            return;
            L_1F8AC90:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F8B5CC Offset: 0x1F8B5CC
        public void remove_LoadingScenario(ScenarioLoaderUI.LoadingScenarioHandler value)
        {
            if ((*(0x3B0B0A7) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F8B600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler));
            *(0x3B0B0A7) = 1;
            L_1F8B600:
            x20 = (this + 0x28);
            x21 = this.LoadingScenario;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ScenarioLoaderUI.LoadingScenarioHandler));
            L_1F8B60C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F8B634;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F8B660;
            }
            x8 = t1;
            L_1F8B634:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F8B60C;
            }
            return;
            L_1F8B660:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F9B464 Offset: 0x1F9B464
        public void Update()
        {
            if ((*(0x3B0B0A8) & 1) != 0) {
                x19 = this;
                goto L_1F9B494;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0B0A8) = 1;
            L_1F9B494:
            if (this.queuedLoadData == 0) goto L_1F9B510;
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t1 <= this.loadScenarioTime) goto L_1F9B510;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldBase) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldBase);
                x20 = (this + 0x18);
                x21 = MEM64((this + 0x18));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
                goto L_1F9B4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldBase));
            x0 = typeof(Pixelfactor.IP.Engine.WorldBase);
            x20 = (this + 0x18);
            x21 = MEM64((this + 0x18));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1F9B4D4:
            MEM64(MEM64(x0 + 0xB8)) = x21;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x22) + 0xB8), x21);
            Pixelfactor.IP.UI.ScenarioLoaderUI.StartAsyncLoadOperation(this);
            this.queuedLoadData = 0;
            IL2CPP_WRITE_BARRIER(x20, 0); // tail call
            return;
            L_1F9B510:
            return;
        }

        // RVA: 0x1F873B4 Offset: 0x1F873B4
        public bool get_IsLoading()
        {
            if (this.queuedLoadData == 0) {
                x0 = this;
                goto L_1F873C8;
            }
            x8 = 1;
            goto L_1F873E4;
            L_1F873C8:
            if (this.loadOperation == 0) {
                x0 = this.loadOperation;
                goto L_1F873E0;
            }
            t1 = UnityEngine.AsyncOperation.get_isDone(this.loadOperation);
            x0 = t1;
            x8 = (t1 ^ 1);
            goto L_1F873E4;
            L_1F873E0:
            x8 = 0;
            L_1F873E4:
            return (x8 & 1);
        }

        // RVA: 0x1F9B520 Offset: 0x1F9B520
        private void StartAsyncLoadOperation()
        {
            if ((*(0x3B0B0A9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F9B578;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.SceneManagement.SceneManager));
            IL2CPP_RUNTIME_CLASS_INIT("Start async load of new scene \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            *(0x3B0B0A9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F9B578:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F9B588;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F9B588:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F9B5F4;
            }
            if (this.queuedLoadData == 0) {
                x0 = t1;
                goto L_1F9B65C;
            }
            if (MEM64(this.queuedLoadData + 0x18) == 0) {
                x0 = t1;
                goto L_1F9B65C;
            }
            t2 = System.String.Concat("Start async load of new scene \"" /* string literal */, MEM64(MEM64(this.queuedLoadData + 0x18) + 0x80), "\"" /* string literal */);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F9B5E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            L_1F9B5E0:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            L_1F9B5F4:
            if (this.queuedLoadData == 0) goto L_1F9B65C;
            if (MEM64(this.queuedLoadData + 0x18) == 0) goto L_1F9B65C;
            if (MEM32(typeof(UnityEngine.SceneManagement.SceneManager) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.queuedLoadData + 0x18) + 0x80);
                goto L_1F9B620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.SceneManagement.SceneManager));
            x20 = MEM64(MEM64(this.queuedLoadData + 0x18) + 0x80);
            L_1F9B620:
            t3 = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(x20, 0);
            this.loadOperation = t3;
            IL2CPP_WRITE_BARRIER((this + 0x30), t3);
            if (MEM64((this + 0x30)) == 0) {
                x0 = MEM64((this + 0x30));
                goto L_1F9B65C;
            }
            UnityEngine.AsyncOperation.set_allowSceneActivation(MEM64((this + 0x30)), 1); // tail call
            return;
            L_1F9B65C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8A8E0 Offset: 0x1F8A8E0
        public bool TryLoadScenario(EngineSaveGameHeader header)
        {
            if ((*(0x3B0B0AA) & 1) != 0) {
                x1 = header;
                x19 = this;
                x20 = header;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F8A928;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
            *(0x3B0B0AA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8A928:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F8A938;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F8A938:
            if (*(0x3B07B16) != 0) goto L_1F8A958;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F8A958:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F8A96C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F8A96C:
            if (header == 0) goto L_1F8A9F8;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F8A9F8;
            }
            t1 = Pixelfactor.IP.Engine.GameController.GetScenarioInfoById(MEM64(MEM64(x0 + 0xB8) + 0x8), MEM32(header + 0x60));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
            if (x0 == 0) goto L_1F8A9F8;
            Pixelfactor.IP.Engine.ScenarioLoadData.ctor(x0);
            MEM64(x0 + 0x10) = MEM64(header + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(header + 0x20));
            MEM64(x0 + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t1);
            MEM64(x0 + 0x20) = MEM64(header + 0x50);
            IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(header + 0x50));
            return Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(this, x0); // tail call
            L_1F8A9F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9B7FC Offset: 0x1F9B7FC
        public bool TryLoadScenario(ScenarioInfo scenario)
        {
            if ((*(0x3B0B0AB) & 1) != 0) {
                x1 = scenario;
                x19 = this;
                x20 = scenario;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
                goto L_1F9B838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
            *(0x3B0B0AB) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.ScenarioLoadData));
            L_1F9B838:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F9B888;
            Pixelfactor.IP.Engine.ScenarioLoadData.ctor(x0);
            MEM64(x0 + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), 0);
            MEM64(x0 + 0x18) = scenario;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), scenario);
            return Pixelfactor.IP.UI.ScenarioLoaderUI.TryLoadScenario(this, x0); // tail call
            L_1F9B888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9B660 Offset: 0x1F9B660
        public bool TryLoadScenario(ScenarioLoadData loadData)
        {
            if ((*(0x3B0B0AC) & 1) != 0) {
                x0 = this;
                x1 = loadData;
                x19 = this;
                x20 = loadData;
                goto L_1F9B6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("UnitySceneName is not assigned" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unable to LoadScenario. Null ScenarioInfo specified" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Scenario loading Scene: {0} SaveGame: \"{1}\"" /* string literal */);
            *(0x3B0B0AC) = 1;
            L_1F9B6C4:
            if (loadData == 0) goto L_1F9B7F8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(loadData + 0x18);
                goto L_1F9B6E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(loadData + 0x18);
            L_1F9B6E4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F9B7A8;
            }
            if (this.loadOperation == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F9B714;
            }
            t2 = UnityEngine.AsyncOperation.get_isDone(this.loadOperation);
            if ((t2 & 1) == 0) goto L_1F9B7D0;
            x22 = &slot(typeof(UnityEngine.Debug));
            L_1F9B714:
            UnityEngine.Time.set_timeScale(0);
            if (MEM64(loadData + 0x18) == 0) goto L_1F9B7F8;
            t3 = System.String.Format("Scenario loading Scene: {0} SaveGame: \"{1}\"" /* string literal */, MEM64(MEM64(loadData + 0x18) + 0x80), MEM64(loadData + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_1F9B75C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_1F9B75C:
            UnityEngine.Debug.Log(x21);
            if (MEM64(loadData + 0x18) == 0) goto L_1F9B7F8;
            t4 = System.String.IsNullOrEmpty(MEM64(MEM64(loadData + 0x18) + 0x80));
            if ((t4 & 1) == 0) goto L_1F9B7E4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = &slot("UnitySceneName is not assigned" /* string literal */);
                goto L_1F9B798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = &slot("UnitySceneName is not assigned" /* string literal */);
            L_1F9B798:
            UnityEngine.Debug.LogError(MEM64(x19));
            goto L_1F9B7D0;
            L_1F9B7A8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("Unable to LoadScenario. Null ScenarioInfo specified" /* string literal */);
                goto L_1F9B7C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = &slot("Unable to LoadScenario. Null ScenarioInfo specified" /* string literal */);
            L_1F9B7C0:
            UnityEngine.Debug.LogError(MEM64(x20), x19);
            L_1F9B7D0:
            x0 = 0;
            L_1F9B7D4:
            return x0;
            L_1F9B7E4:
            Pixelfactor.IP.UI.ScenarioLoaderUI.QueueSceneLoad(x19, x20);
            x0 = 1;
            goto L_1F9B7D4;
            L_1F9B7F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9B88C Offset: 0x1F9B88C
        private void QueueSceneLoad(ScenarioLoadData loadData)
        {
            if ((*(0x3B0B0AD) & 1) != 0) {
                x1 = loadData;
                x19 = this;
                x20 = loadData;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F9B920;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.SceneManagement.SceneManager));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ScreenNames));
            IL2CPP_RUNTIME_CLASS_INIT("Showing loading screen before new scenario load" /* string literal */);
            *(0x3B0B0AD) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F9B920:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F9B930;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F9B930:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1F9B950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1F9B950:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F9B964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F9B964:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9BCD0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F9B98C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F9B98C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F9BA24;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F9B9B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F9B9B0:
            if (MEM8(x24 + 0xB16) != 0) goto L_1F9B9CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_1F9B9CC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F9B9E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F9B9E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F9BCD0;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0) == 0) goto L_1F9BCD0;
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.ClearAllTracksWithFadeOut(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0), 0);
            L_1F9BA24:
            if (this.LoadingScenario == 0) goto L_1F9BA44;
            t2 = INDIRECT_CALL(MEM64(this.LoadingScenario + 0x18))(MEM64(this.LoadingScenario + 0x40), this, this.queuedLoadData, MEM64(this.LoadingScenario + 0x28), x4, x5, x6, x7);
            L_1F9BA44:
            t3 = UnityEngine.Time.get_realtimeSinceStartup();
            this.queuedLoadData = loadData;
            MEM32((this + 0x18) + 0xC) = (t3 + MEM32((this + 0x18) + 0x8));
            IL2CPP_WRITE_BARRIER((this + 0x18), loadData);
            if (*(0x3B067FC) != 0) {
                x20 = 0x3b06000;
                goto L_1F9BA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = 0x3b06000;
            L_1F9BA88:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1F9BCD0;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1F9BCD0;
            }
            Pixelfactor.IP.UI.HudQuickMsg.ClearMessages(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60));
            if (MEM8(x20 + 0x7FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1F9BACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x20 + 0x7FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1F9BACC:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_1F9BCD0;
            if (MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58);
                goto L_1F9BCD0;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveAllInStack(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)) + 0x58), 0);
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F9BB08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F9BB08:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_1F9BB40;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Showing loading screen before new scenario load" /* string literal */);
                goto L_1F9BB2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Showing loading screen before new scenario load" /* string literal */);
            L_1F9BB2C:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_1F9BB40:
            if (*(0x3B0B12A) != 0) goto L_1F9BB60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
            *(0x3B0B12A) = 1;
            L_1F9BB60:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.LoadingScreenUI) + 0xB8));
                goto L_1F9BB84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.LoadingScreenUI) + 0xB8));
            L_1F9BB84:
            t5 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t5 & 1) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F9BBF0;
            }
            if (MEM32(typeof(Pixelfactor.IP.ScreenNames) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.ScreenNames);
                x19 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F9BBC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.ScreenNames));
            x0 = typeof(Pixelfactor.IP.ScreenNames);
            x19 = &slot(typeof(UnityEngine.SceneManagement.SceneManager));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F9BBC4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1F9BBE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x18);
            L_1F9BBE0:
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(x19, 1);
            L_1F9BBF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F9BC00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F9BC00:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F9BC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F9BC20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9BC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9BC34:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F9BC50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F9BC50:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_1F9BCBC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F9BC74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F9BC74:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1F9BC90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1F9BC90:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F9BCA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F9BCA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F9BCD0;
            }
            Pixelfactor.IP.Engine.EngineASX.set_ActiveSector(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            L_1F9BCBC:
            return;
            L_1F9BCD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F9BCD4 Offset: 0x1F9BCD4
        public void .ctor()
        {
            this.LoadScenarioDelay = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
