// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9896
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelHeader : ISavedGameHeader
    {
        // ---- Fields ----
        private Version <SaveVersion>k__BackingField; // 0x10
        private Version <GameVersion>k__BackingField; // 0x18
        private Version <CreatedVersion>k__BackingField; // 0x20
        private bool <IsAutoSave>k__BackingField; // 0x28
        private DateTime <TimeStamp>k__BackingField; // 0x30
        private int <ScenarioInfoId>k__BackingField; // 0x38
        private int <GlobalSaveNumber>k__BackingField; // 0x3C
        private int <SaveNumber>k__BackingField; // 0x40
        private bool <HavePlayer>k__BackingField; // 0x44
        private string <PlayerSectorName>k__BackingField; // 0x48
        private string <PlayerName>k__BackingField; // 0x50
        private long <Credits>k__BackingField; // 0x58
        private long <NetWorth>k__BackingField; // 0x60
        private string <FactionName>k__BackingField; // 0x68
        private bool <Permadeath>k__BackingField; // 0x70
        private DateTime <GameStartDate>k__BackingField; // 0x78
        private double <SecondsElapsed>k__BackingField; // 0x80
        private string <ScenarioTitle>k__BackingField; // 0x88
        private string <ScenarioAuthor>k__BackingField; // 0x90
        private string <ScenarioAuthoringTool>k__BackingField; // 0x98
        private string <ScenarioDescription>k__BackingField; // 0xA0

        // ---- Methods ----

        // RVA: 0x1E5B494 Offset: 0x1E5B494
        public Version get_SaveVersion()
        {
            return this.<SaveVersion>k__BackingField;
        }

        // RVA: 0x1E5B49C Offset: 0x1E5B49C
        public void set_SaveVersion(Version value)
        {
            this.<SaveVersion>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1E5B4A4 Offset: 0x1E5B4A4
        public Version get_GameVersion()
        {
            return this.<GameVersion>k__BackingField;
        }

        // RVA: 0x1E5B4AC Offset: 0x1E5B4AC
        public void set_GameVersion(Version value)
        {
            this.<GameVersion>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5B4B4 Offset: 0x1E5B4B4
        public Version get_CreatedVersion()
        {
            return this.<CreatedVersion>k__BackingField;
        }

        // RVA: 0x1E5B4BC Offset: 0x1E5B4BC
        public void set_CreatedVersion(Version value)
        {
            this.<CreatedVersion>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5B4C4 Offset: 0x1E5B4C4
        public bool get_IsAutoSave()
        {
            return this.<IsAutoSave>k__BackingField;
        }

        // RVA: 0x1E5B4CC Offset: 0x1E5B4CC
        public void set_IsAutoSave(bool value)
        {
            this.<IsAutoSave>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B4D8 Offset: 0x1E5B4D8
        public DateTime get_TimeStamp()
        {
            return this.<TimeStamp>k__BackingField;
        }

        // RVA: 0x1E5B4E0 Offset: 0x1E5B4E0
        public void set_TimeStamp(DateTime value)
        {
            this.<TimeStamp>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B4E8 Offset: 0x1E5B4E8
        public int get_ScenarioInfoId()
        {
            return this.<ScenarioInfoId>k__BackingField;
        }

        // RVA: 0x1E5B4F0 Offset: 0x1E5B4F0
        public void set_ScenarioInfoId(int value)
        {
            this.<ScenarioInfoId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B4F8 Offset: 0x1E5B4F8
        public int get_GlobalSaveNumber()
        {
            return this.<GlobalSaveNumber>k__BackingField;
        }

        // RVA: 0x1E5B500 Offset: 0x1E5B500
        public void set_GlobalSaveNumber(int value)
        {
            this.<GlobalSaveNumber>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B508 Offset: 0x1E5B508
        public int get_SaveNumber()
        {
            return this.<SaveNumber>k__BackingField;
        }

        // RVA: 0x1E5B510 Offset: 0x1E5B510
        public void set_SaveNumber(int value)
        {
            this.<SaveNumber>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B518 Offset: 0x1E5B518
        public bool get_HavePlayer()
        {
            return this.<HavePlayer>k__BackingField;
        }

        // RVA: 0x1E5B520 Offset: 0x1E5B520
        public void set_HavePlayer(bool value)
        {
            this.<HavePlayer>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B52C Offset: 0x1E5B52C
        public string get_PlayerSectorName()
        {
            return this.<PlayerSectorName>k__BackingField;
        }

        // RVA: 0x1E5B534 Offset: 0x1E5B534
        public void set_PlayerSectorName(string value)
        {
            this.<PlayerSectorName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x1E5B53C Offset: 0x1E5B53C
        public string get_PlayerName()
        {
            return this.<PlayerName>k__BackingField;
        }

        // RVA: 0x1E5B544 Offset: 0x1E5B544
        public void set_PlayerName(string value)
        {
            this.<PlayerName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x1E5B54C Offset: 0x1E5B54C
        public long get_Credits()
        {
            return this.<Credits>k__BackingField;
        }

        // RVA: 0x1E5B554 Offset: 0x1E5B554
        public void set_Credits(long value)
        {
            this.<Credits>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B55C Offset: 0x1E5B55C
        public long get_NetWorth()
        {
            return this.<NetWorth>k__BackingField;
        }

        // RVA: 0x1E5B564 Offset: 0x1E5B564
        public void set_NetWorth(long value)
        {
            this.<NetWorth>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B56C Offset: 0x1E5B56C
        public string get_FactionName()
        {
            return this.<FactionName>k__BackingField;
        }

        // RVA: 0x1E5B574 Offset: 0x1E5B574
        public void set_FactionName(string value)
        {
            this.<FactionName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x1E5B57C Offset: 0x1E5B57C
        public bool get_Permadeath()
        {
            return this.<Permadeath>k__BackingField;
        }

        // RVA: 0x1E5B584 Offset: 0x1E5B584
        public void set_Permadeath(bool value)
        {
            this.<Permadeath>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5B590 Offset: 0x1E5B590
        public DateTime get_GameStartDate()
        {
            return this.<GameStartDate>k__BackingField;
        }

        // RVA: 0x1E5B598 Offset: 0x1E5B598
        public void set_GameStartDate(DateTime value)
        {
            this.<GameStartDate>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B5A0 Offset: 0x1E5B5A0
        public double get_SecondsElapsed()
        {
            return this;
        }

        // RVA: 0x1E5B5A8 Offset: 0x1E5B5A8
        public void set_SecondsElapsed(double value)
        {
            this.<SecondsElapsed>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B5B0 Offset: 0x1E5B5B0
        public string get_ScenarioTitle()
        {
            return this.<ScenarioTitle>k__BackingField;
        }

        // RVA: 0x1E5B5B8 Offset: 0x1E5B5B8
        public void set_ScenarioTitle(string value)
        {
            this.<ScenarioTitle>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x88), value); // tail call
            return;
        }

        // RVA: 0x1E5B5C0 Offset: 0x1E5B5C0
        public string get_ScenarioAuthor()
        {
            return this.<ScenarioAuthor>k__BackingField;
        }

        // RVA: 0x1E5B5C8 Offset: 0x1E5B5C8
        public void set_ScenarioAuthor(string value)
        {
            this.<ScenarioAuthor>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x90), value); // tail call
            return;
        }

        // RVA: 0x1E5B5D0 Offset: 0x1E5B5D0
        public string get_ScenarioAuthoringTool()
        {
            return this.<ScenarioAuthoringTool>k__BackingField;
        }

        // RVA: 0x1E5B5D8 Offset: 0x1E5B5D8
        public void set_ScenarioAuthoringTool(string value)
        {
            this.<ScenarioAuthoringTool>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x98), value); // tail call
            return;
        }

        // RVA: 0x1E5B5E0 Offset: 0x1E5B5E0
        public string get_ScenarioDescription()
        {
            return this.<ScenarioDescription>k__BackingField;
        }

        // RVA: 0x1E5B5E8 Offset: 0x1E5B5E8
        public void set_ScenarioDescription(string value)
        {
            this.<ScenarioDescription>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xA0), value); // tail call
            return;
        }

        // RVA: 0x1E5B5F0 Offset: 0x1E5B5F0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
