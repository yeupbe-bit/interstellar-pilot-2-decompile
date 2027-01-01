// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1358
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class EngineSaveGameHeader
    {
        // ---- Fields ----
        public long Credits; // 0x10
        public long NetWorth; // 0x18
        public string FullPath; // 0x20
        public long FileSize; // 0x28
        public int GlobalSaveNumber; // 0x30
        public bool IsAutoSave; // 0x34
        public string PilotName; // 0x38
        public string FactionName; // 0x40
        public int SaveNumber; // 0x48
        public Version SaveVersion; // 0x50
        public Version CreatedVersion; // 0x58
        public int ScenarioInfoId; // 0x60
        public string SceneName; // 0x68
        public DateTime TimeStamp; // 0x70
        public bool Permadeath; // 0x78
        public double SecondsElapsed; // 0x80
        public DateTime GameStartDate; // 0x88
        public string ScenarioTitle; // 0x90
        public string ScenarioAuthor; // 0x98
        public string ScenarioAuthoringTool; // 0xA0
        public string ScenarioDescription; // 0xA8

        // ---- Methods ----

        // RVA: 0x1FC16BC Offset: 0x1FC16BC
        public bool get_IsOlderVersion()
        {
            if ((*(0x3B0B23E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                goto L_1FC16F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            *(0x3B0B23E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_1FC16F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x19 = this.SaveVersion;
                goto L_1FC1708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x19 = this.SaveVersion;
            L_1FC1708:
            return System.Version.op_LessThan(x19, MEM64(MEM64(x0 + 0xB8))); // tail call
        }

        // RVA: 0x1FC1724 Offset: 0x1FC1724
        public bool get_IsCurrentVersion()
        {
            if ((*(0x3B0B23F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                goto L_1FC1758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            *(0x3B0B23F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_1FC1758:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x19 = this.SaveVersion;
                goto L_1FC1770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x19 = this.SaveVersion;
            L_1FC1770:
            return System.Version.op_Equality(x19, MEM64(MEM64(x0 + 0xB8))); // tail call
        }

        // RVA: 0x1FC178C Offset: 0x1FC178C
        public bool get_CanBeLoaded()
        {
            if ((*(0x3B0B240) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
                goto L_1FC17C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            *(0x3B0B240) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.EngineIO));
            L_1FC17C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.SaveVersion;
                goto L_1FC17D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.SaveVersion;
            L_1FC17D4:
            return Pixelfactor.IP.Engine.SaveGame.EngineIO.IsSaveVersionCompatible(x19); // tail call
        }

        // RVA: 0x1FC17E8 Offset: 0x1FC17E8
        public void .ctor()
        {
            this.ScenarioInfoId = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
