// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1061
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class EngineMusicPlayerController : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<string, int> trackPlayCounts; // 0x18

        // ---- Methods ----

        // RVA: 0x1F07944 Offset: 0x1F07944
        private void Update()
        {
            if ((*(0x3B0AACC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F07994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AACC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F07994:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F079A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F079A8:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F07BCC;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F079C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F079C0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F079E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F079E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F079F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F079F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F07BDC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1F07BDC;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) == 1) goto L_1F07A6C;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F07A20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F07A20:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1F07A3C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1F07A3C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F07A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F07A50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F07BDC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1F07BDC;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) != 0) goto L_1F07BCC;
            L_1F07A6C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F07A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F07A84:
            if (*(0x3B07B16) != 0) goto L_1F07AA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F07AA4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F07AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F07AB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F07BDC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0);
                goto L_1F07AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2F0);
            L_1F07AE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F07BCC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F07B04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F07B04:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1F07B20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1F07B20:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F07B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F07B34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F07BDC;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x56C) == 0) goto L_1F07B5C;
            Pixelfactor.IP.Engine.EngineMusicPlayerController.PlayWhenInCombat(x20); // tail call
            return;
            L_1F07B5C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F07B68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F07B68:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1F07B84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1F07B84:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F07B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F07B98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F07BDC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1F07BDC;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x13C) == 0) goto L_1F07BCC;
            Pixelfactor.IP.Engine.EngineMusicPlayerController.PlayScenarioMusic(this, x20); // tail call
            return;
            L_1F07BCC:
            return;
            L_1F07BDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F07DBC Offset: 0x1F07DBC
        private void PlayScenarioMusic(SimpleMusicPlayer musicPlayer)
        {
            if ((*(0x3B0AACD) & 1) != 0) {
                x1 = musicPlayer;
                x19 = musicPlayer;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F07E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineMusic.JukeboxTrack));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineMusic.SectorTrack));
            *(0x3B0AACD) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F07E38:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F07E48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F07E48:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1F07E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1F07E68:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F07E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F07E7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F081F4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F07EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F07EA4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F07F90;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F07EC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F07EC8:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F07EE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1F07EE4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F07EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F07EF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F081F4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
                goto L_1F07F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0);
            L_1F07F18:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F07F90;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F07F3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F07F3C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F07F58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1F07F58:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F07F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F07F6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F081F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) goto L_1F081F4;
            t3 = System.String.IsNullOrEmpty(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x20));
            if ((t3 & 1) == 0) goto L_1F08080;
            x0 = t3;
            L_1F07F90:
            if (musicPlayer == 0) goto L_1F081F4;
            if (MEM64(musicPlayer + 0x30) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineMusic.JukeboxTrack));
                goto L_1F07FDC;
            }
            if (MEM64(MEM64(musicPlayer + 0x30) + 0x18) == 0) {
                x8 = MEM64(musicPlayer + 0x30);
                goto L_1F08120;
            }
            if (MEM8(MEM64(MEM64(MEM64(musicPlayer + 0x30) + 0x18)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.EngineMusic.JukeboxTrack) + 0x12C)) {
                x8 = MEM64(musicPlayer + 0x30);
                goto L_1F08120;
            }
            if (MEM64((MEM64(MEM64(MEM64(MEM64(musicPlayer + 0x30) + 0x18)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineMusic.JukeboxTrack) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.EngineMusic.JukeboxTrack)) {
                x8 = MEM64(musicPlayer + 0x30);
                goto L_1F08120;
            }
            goto L_1F0813C;
            L_1F07FDC:
            if (MEM64(musicPlayer + 0x38) == 0) goto L_1F081F4;
            if (MEM32(MEM64(musicPlayer + 0x38) + 0x18) != 0) goto L_1F0813C;
            t4 = Pixelfactor.IP.Engine.EngineMusicPlayerController.GetRandomJukeboxTrackToPlay(this);
            if (t4 == 0) goto L_1F0813C;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F081F4;
            Pixelfactor.IP.Engine.EngineMusic.JukeboxTrack.ctor(x0);
            MEM64(x0 + 0x10) = t4;
            MEM32((x0 + 0x10) + 0x8) = 0;
            MEM8((x0 + 0x10) + 0xC) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            Pixelfactor.IP.Engine.EngineMusicPlayerController.RecordRecordPlay(this, t4);
            if (MEM64(musicPlayer + 0x38) == 0) goto L_1F081F4;
            MEM32(MEM64(musicPlayer + 0x38) + 0x18) = 0;
            MEM32(MEM64(musicPlayer + 0x38) + 0x1C) = (MEM32(MEM64(musicPlayer + 0x38) + 0x1C) + 1);
            if (MEM32(MEM64(musicPlayer + 0x38) + 0x18) < 1) {
                x21 = x0;
                goto L_1F08064;
            }
            System.Array.Clear(MEM64(MEM64(musicPlayer + 0x38) + 0x10), 0, MEM32(MEM64(musicPlayer + 0x38) + 0x18));
            x21 = x0;
            L_1F08064:
            L_1F0806C:
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.EnqueueTrack(musicPlayer, x21); // tail call
            return;
            L_1F08080:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F08090;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F08090:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F080AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1F080AC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F080C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F080C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F081F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) == 0) goto L_1F081F4;
            if (musicPlayer == 0) goto L_1F081F4;
            if (MEM64(musicPlayer + 0x30) == 0) {
                x10 = &slot(typeof(Pixelfactor.IP.Engine.EngineMusic.SectorTrack));
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x20);
                goto L_1F08150;
            }
            if (MEM64(MEM64(musicPlayer + 0x30) + 0x18) == 0) {
                x8 = MEM64(musicPlayer + 0x30);
                goto L_1F08120;
            }
            if (MEM8(MEM64(MEM64(MEM64(musicPlayer + 0x30) + 0x18)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.EngineMusic.SectorTrack) + 0x12C)) {
                x8 = MEM64(musicPlayer + 0x30);
                goto L_1F08120;
            }
            if (MEM64((MEM64(MEM64(MEM64(MEM64(musicPlayer + 0x30) + 0x18)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineMusic.SectorTrack) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineMusic.SectorTrack)) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2D0) + 0x20);
                x9 = MEM64(MEM64(musicPlayer + 0x30) + 0x18);
                goto L_1F081D4;
            }
            x8 = MEM64(musicPlayer + 0x30);
            L_1F08120:
            if (MEM32(x8 + 0x20) != 0) goto L_1F0813C;
            MEM32(x8 + 0x20) = 1;
            t5 = UnityEngine.Time.get_realtimeSinceStartup();
            MEM32(musicPlayer + 0x1C) = t5;
            L_1F0813C:
            return;
            L_1F08150:
            if (MEM64(musicPlayer + 0x38) == 0) goto L_1F081F4;
            if (MEM32(MEM64(musicPlayer + 0x38) + 0x18) != 0) goto L_1F0813C;
            il2cpp_helper_0xB0EBB0(MEM64(x10));
            if (x0 == 0) goto L_1F081F4;
            Pixelfactor.IP.Engine.EngineMusic.SectorTrack.ctor(x0);
            MEM64(x0 + 0x10) = x21;
            MEM32((x0 + 0x10) + 0x8) = 0;
            MEM8((x0 + 0x10) + 0xC) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x21);
            Pixelfactor.IP.Engine.EngineMusicPlayerController.RecordRecordPlay(this, x21);
            if (MEM64(musicPlayer + 0x38) == 0) goto L_1F081F4;
            MEM32(MEM64(musicPlayer + 0x38) + 0x18) = 0;
            MEM32(MEM64(musicPlayer + 0x38) + 0x1C) = (MEM32(MEM64(musicPlayer + 0x38) + 0x1C) + 1);
            if (MEM32(MEM64(musicPlayer + 0x38) + 0x18) < 1) {
                x22 = x0;
                goto L_1F081C8;
            }
            System.Array.Clear(MEM64(MEM64(musicPlayer + 0x38) + 0x10), 0, MEM32(MEM64(musicPlayer + 0x38) + 0x18));
            x22 = x0;
            L_1F081C8:
            goto L_1F0806C;
            L_1F081D4:
            t6 = System.String.op_Inequality(MEM64(x9 + 0x10), x21);
            if ((t6 & 1) == 0) goto L_1F0813C;
            if (MEM64(musicPlayer + 0x30) != 0) {
                x8 = MEM64(musicPlayer + 0x30);
                goto L_1F08120;
            }
            goto L_1F0813C;
            L_1F081F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F07BE0 Offset: 0x1F07BE0
        private static void PlayWhenInCombat(SimpleMusicPlayer musicPlayer)
        {
            if ((*(0x3B0AACE) & 1) != 0) {
                x0 = musicPlayer;
                x19 = musicPlayer;
                goto L_1F07C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineMusic.CombatTrack));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.get_Count()));
            *(0x3B0AACE) = 1;
            L_1F07C40:
            if (musicPlayer == 0) goto L_1F07DB8;
            if (MEM64(musicPlayer + 0x30) == 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineMusic.CombatTrack));
                goto L_1F07CA8;
            }
            if (MEM64(MEM64(musicPlayer + 0x30) + 0x18) == 0) {
                x8 = MEM64(musicPlayer + 0x30);
                goto L_1F07C88;
            }
            if (MEM8(MEM64(MEM64(MEM64(musicPlayer + 0x30) + 0x18)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.EngineMusic.CombatTrack) + 0x12C)) {
                x8 = MEM64(musicPlayer + 0x30);
                goto L_1F07C88;
            }
            if (MEM64((MEM64(MEM64(MEM64(MEM64(musicPlayer + 0x30) + 0x18)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineMusic.CombatTrack) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineMusic.CombatTrack)) goto L_1F07D34;
            x8 = MEM64(musicPlayer + 0x30);
            L_1F07C88:
            if (MEM32(x8 + 0x20) != 0) goto L_1F07D34;
            MEM32(x8 + 0x20) = 1;
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            MEM32(musicPlayer + 0x1C) = t1;
            goto L_1F07D34;
            L_1F07CA8:
            if (MEM64(musicPlayer + 0x38) == 0) goto L_1F07DB8;
            if (MEM32(MEM64(musicPlayer + 0x38) + 0x18) != 0) goto L_1F07D34;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F07CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F07CD0:
            if (*(0x3B067FB) != 0) goto L_1F07CF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F07CF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F07D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F07D04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F07DB8;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3A8));
            t3 = System.String.IsNullOrEmpty(t2);
            if ((t3 & 1) == 0) {
                x21 = t2;
                goto L_1F07D44;
            }
            L_1F07D34:
            return;
            L_1F07D44:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F07DB8;
            Pixelfactor.IP.Engine.EngineMusic.CombatTrack.ctor(x0);
            MEM64(x0 + 0x10) = x21;
            MEM32((x0 + 0x10) + 0x8) = 0;
            MEM8((x0 + 0x10) + 0xC) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x21);
            if (MEM64(musicPlayer + 0x38) == 0) goto L_1F07DB8;
            MEM32(MEM64(musicPlayer + 0x38) + 0x18) = 0;
            MEM32(MEM64(musicPlayer + 0x38) + 0x1C) = (MEM32(MEM64(musicPlayer + 0x38) + 0x1C) + 1);
            if (MEM32(MEM64(musicPlayer + 0x38) + 0x18) < 1) {
                x20 = x0;
                goto L_1F07DA0;
            }
            System.Array.Clear(MEM64(MEM64(musicPlayer + 0x38) + 0x10), 0, MEM32(MEM64(musicPlayer + 0x38) + 0x18));
            x20 = x0;
            L_1F07DA0:
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.EnqueueTrack(musicPlayer, x20); // tail call
            return;
            L_1F07DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F082A8 Offset: 0x1F082A8
        private string GetRandomJukeboxTrackToPlay()
        {
            if ((*(0x3B0AACF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F0838C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<<>f__AnonymousType0<string, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<GetRandomJukeboxTrackToPlay>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Min<<>f__AnonymousType0<string, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, <>f__AnonymousType0<string, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<<>f__AnonymousType0<string, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<<>f__AnonymousType0<string, int>>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, <>f__AnonymousType0<string, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<<>f__AnonymousType0<string, int>, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<<>f__AnonymousType0<string, int>, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c.<GetRandomJukeboxTrackToPlay>b__4_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c__DisplayClass4_0.<GetRandomJukeboxTrackToPlay>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c__DisplayClass4_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(<>f__AnonymousType0<string, int>.get_TrackName()));
            *(0x3B0AACF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0838C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F0839C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F0839C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F083BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F083BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F083D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F083D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F085DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3B0) == 0) goto L_1F085DC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3B0) + 0x18) == 0) goto L_1F085C4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c__DisplayClass4_0));
            if (x0 == 0) goto L_1F085DC;
            System.Object.ctor(x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = x0;
                goto L_1F0841C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = x0;
            L_1F0841C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1F08438;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1F08438:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0844C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0844C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F085DC;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<string, <>f__AnonymousType0<string, int>>));
            if (x0 == 0) goto L_1F085DC;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<GetRandomJukeboxTrackToPlay>b__4_0()));
            t1 = System.Linq.Enumerable.Select<object, object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3B0), x0);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c) + 0xE0) != 0) {
                x19 = t2;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c);
                goto L_1F084D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c));
            x19 = t2;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c);
            L_1F084D8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1F08544;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<<>f__AnonymousType0<string, int>, int>));
                goto L_1F08500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<<>f__AnonymousType0<string, int>, int>));
            x8 = MEM64(x23);
            L_1F08500:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F085DC;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c.<GetRandomJukeboxTrackToPlay>b__4_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1F08544:
            t3 = System.Linq.Enumerable.Min<object>(x19, x21);
            MEM32(x20 + 0x10) = t3;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<<>f__AnonymousType0<string, int>, bool>));
            if (x0 == 0) goto L_1F085DC;
            System.Func<object, bool>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.EngineMusicPlayerController.<>c__DisplayClass4_0.<GetRandomJukeboxTrackToPlay>b__2()));
            t4 = System.Linq.Enumerable.Where<object>(x19, x0);
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F085DC;
            }
            x0 = MEM64(t5 + 0x10);
            goto L_1F085C8;
            L_1F085C4:
            x0 = 0;
            L_1F085C8:
            return x0;
            L_1F085DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F085E8 Offset: 0x1F085E8
        private int GetPlaycountOfTrack(string musicTrack)
        {
            if ((*(0x3B0AAD0) & 1) != 0) {
                x1 = musicTrack;
                x19 = musicTrack;
                x20 = this;
                goto L_1F0861C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, int>.TryGetValue()));
            *(0x3B0AAD0) = 1;
            L_1F0861C:
            local_c = 0;
            if (this.trackPlayCounts == 0) {
                x0 = this.trackPlayCounts;
                goto L_1F0865C;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.TryGetValue(this.trackPlayCounts, musicTrack, (sp + 12));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1F0865C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F081F8 Offset: 0x1F081F8
        private void RecordRecordPlay(string musicTrack)
        {
            if ((*(0x3B0AAD1) & 1) != 0) {
                x1 = musicTrack;
                x19 = musicTrack;
                x20 = this;
                goto L_1F08238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, int>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, int>.set_Item()));
            *(0x3B0AAD1) = 1;
            L_1F08238:
            local_c = 0;
            if (this.trackPlayCounts == 0) {
                x0 = this.trackPlayCounts;
                goto L_1F082A4;
            }
            t1 = System.Collections.Generic.Dictionary<object, int>.TryGetValue(this.trackPlayCounts, musicTrack, (sp + 12));
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.trackPlayCounts;
                goto L_1F08274;
            }
            if (this.trackPlayCounts == 0) {
                x0 = t1;
                goto L_1F082A4;
            }
            x2 = 1;
            x8 = this.trackPlayCounts;
            goto L_1F0827C;
            L_1F08274:
            if (x8 == 0) goto L_1F082A4;
            x2 = 1;
            L_1F0827C:
            System.Collections.Generic.Dictionary<object, int>.set_Item(x8, musicTrack, x2);
            return;
            L_1F082A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F08660 Offset: 0x1F08660
        public void .ctor()
        {
            if ((*(0x3B0AAD2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<string, int>));
                goto L_1F086A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<string, int>));
            *(0x3B0AAD2) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<string, int>));
            L_1F086A0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F086E4;
            System.Collections.Generic.Dictionary<object, int>.ctor(x0);
            this.trackPlayCounts = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F086E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F086E8 Offset: 0x1F086E8
        private <>f__AnonymousType0<string, int> <GetRandomJukeboxTrackToPlay>b__4_0(string e)
        {
            if ((*(0x3B0AAD3) & 1) != 0) {
                x19 = e;
                x20 = this;
                x21 = &slot(typeof(<>f__AnonymousType0<string, int>));
                goto L_1F08730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(<>f__AnonymousType0<string, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(<>f__AnonymousType0<string, int>));
            *(0x3B0AAD3) = 1;
            x21 = &slot(typeof(<>f__AnonymousType0<string, int>));
            L_1F08730:
            t1 = Pixelfactor.IP.Engine.EngineMusicPlayerController.GetPlaycountOfTrack(this, e);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F08780;
            <>f__AnonymousType0<object, int>.ctor(x0, e, t1);
            return x0;
            L_1F08780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
