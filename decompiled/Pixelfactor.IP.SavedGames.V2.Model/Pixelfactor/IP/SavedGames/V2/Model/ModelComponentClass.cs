// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9861
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public enum ModelComponentClass
    {
        // ---- Fields ----
        public int value__; // 0x0
        public const ModelComponentClass None = -1;
        public const ModelComponentClass Capacitor_100 = 11005;
        public const ModelComponentClass Capacitor_1050 = 10000;
        public const ModelComponentClass Capacitor_1200 = 10001;
        public const ModelComponentClass Capacitor_12000 = 10002;
        public const ModelComponentClass Capacitor_1350 = 10003;
        public const ModelComponentClass Capacitor_150 = 11030;
        public const ModelComponentClass Capacitor_1500 = 10004;
        public const ModelComponentClass Capacitor_1800 = 10005;
        public const ModelComponentClass Capacitor_200 = 11020;
        public const ModelComponentClass Capacitor_2100 = 10006;
        public const ModelComponentClass Capacitor_2400 = 10007;
        public const ModelComponentClass Capacitor_300 = 11000;
        public const ModelComponentClass Capacitor_3000 = 10008;
        public const ModelComponentClass Capacitor_4500 = 10009;
        public const ModelComponentClass Capacitor_500 = 10010;
        public const ModelComponentClass Capacitor_600 = 10011;
        public const ModelComponentClass Capacitor_6000 = 10012;
        public const ModelComponentClass Capacitor_750 = 10013;
        public const ModelComponentClass Capacitor_900 = 10014;
        public const ModelComponentClass Capacitor_9000 = 10015;
        public const ModelComponentClass Large_Cloak_Mk_I = 30307;
        public const ModelComponentClass Med_Cloak_Mk_I = 30305;
        public const ModelComponentClass Sml_Cloak_Mk_I = 30300;
        public const ModelComponentClass Sml_Cloak_Mk_Ii = 30200;
        public const ModelComponentClass Sml_Cloak_Mk_Iii = 30000;
        public const ModelComponentClass Sml_Cloak_Mk_Iv = 30100;
        public const ModelComponentClass Engine_Battleship_40 = 40000;
        public const ModelComponentClass Engine_Battleship_50 = 40001;
        public const ModelComponentClass Engine_Battleship_60 = 40002;
        public const ModelComponentClass Engine_Cruiser_20 = 40003;
        public const ModelComponentClass Engine_Cruiser_30 = 40004;
        public const ModelComponentClass Engine_Cruiser_35 = 40005;
        public const ModelComponentClass Engine_Cruiser_40 = 40006;
        public const ModelComponentClass Engine_Destroyer_28 = 40007;
        public const ModelComponentClass Engine_Destroyer_32 = 40008;
        public const ModelComponentClass Engine_Destroyer_36 = 40009;
        public const ModelComponentClass Engine_Destroyer_40 = 40010;
        public const ModelComponentClass Engine_Destroyer_48 = 40011;
        public const ModelComponentClass Engine_Fighter_10 = 40012;
        public const ModelComponentClass Engine_Fighter_12 = 40513;
        public const ModelComponentClass Engine_Fighter_14 = 40013;
        public const ModelComponentClass Engine_Fighter_15 = 40014;
        public const ModelComponentClass Engine_Fighter_16 = 40015;
        public const ModelComponentClass Engine_Fighter_4 = 40016;
        public const ModelComponentClass Engine_Frigate_10 = 40017;
        public const ModelComponentClass Engine_Frigate_12 = 40018;
        public const ModelComponentClass Engine_Frigate_15 = 40019;
        public const ModelComponentClass Engine_Frigate_16 = 40020;
        public const ModelComponentClass Engine_Scout_2 = 41000;
        public const ModelComponentClass Engine_Scout_4 = 41050;
        public const ModelComponentClass Engine_Scout_6 = 41070;
        public const ModelComponentClass Engine_Scout_8 = 41090;
        public const ModelComponentClass Hyperdrive = 0;
        public const ModelComponentClass LargePassengerModule = 90030;
        public const ModelComponentClass MediumPassengerModule = 90020;
        public const ModelComponentClass MicroPassengerModule = 90001;
        public const ModelComponentClass SmallPassengerModule = 90010;
        public const ModelComponentClass Pwr_Generator_10 = 50000;
        public const ModelComponentClass Pwr_Generator_100 = 50012;
        public const ModelComponentClass Pwr_Generator_12 = 51250;
        public const ModelComponentClass Pwr_Generator_120 = 50013;
        public const ModelComponentClass Pwr_Generator_1200 = 50023;
        public const ModelComponentClass Pwr_Generator_140 = 50014;
        public const ModelComponentClass Pwr_Generator_1400 = 50024;
        public const ModelComponentClass Pwr_Generator_15 = 50001;
        public const ModelComponentClass Pwr_Generator_160 = 50015;
        public const ModelComponentClass Pwr_Generator_1600 = 50025;
        public const ModelComponentClass Pwr_Generator_17 = 50002;
        public const ModelComponentClass Pwr_Generator_20 = 50003;
        public const ModelComponentClass Pwr_Generator_200 = 50016;
        public const ModelComponentClass Pwr_Generator_24 = 50004;
        public const ModelComponentClass Pwr_Generator_240 = 50017;
        public const ModelComponentClass Pwr_Generator_2400 = 50026;
        public const ModelComponentClass Pwr_Generator_280 = 50018;
        public const ModelComponentClass Pwr_Generator_30 = 50005;
        public const ModelComponentClass Pwr_Generator_3200 = 50027;
        public const ModelComponentClass Pwr_Generator_35 = 52020;
        public const ModelComponentClass Pwr_Generator_40 = 50006;
        public const ModelComponentClass Pwr_Generator_400 = 50019;
        public const ModelComponentClass Pwr_Generator_4000 = 50028;
        public const ModelComponentClass Pwr_Generator_48 = 50007;
        public const ModelComponentClass Pwr_Generator_5 = 51000;
        public const ModelComponentClass Pwr_Generator_52 = 50008;
        public const ModelComponentClass Pwr_Generator_60 = 50009;
        public const ModelComponentClass Pwr_Generator_600 = 50020;
        public const ModelComponentClass Pwr_Generator_7_5 = 51100;
        public const ModelComponentClass Pwr_Generator_70 = 50010;
        public const ModelComponentClass Pwr_Generator_80 = 50011;
        public const ModelComponentClass Pwr_Generator_800 = 50021;
        public const ModelComponentClass Pwr_Generator_960 = 50022;
        public const ModelComponentClass Shield_100 = 60000;
        public const ModelComponentClass Shield_1000 = 60001;
        public const ModelComponentClass Shield_1250 = 60002;
        public const ModelComponentClass Shield_150 = 60003;
        public const ModelComponentClass Shield_1500 = 60004;
        public const ModelComponentClass Shield_175 = 60005;
        public const ModelComponentClass Shield_1750 = 60006;
        public const ModelComponentClass Shield_200 = 60007;
        public const ModelComponentClass Shield_2000 = 60008;
        public const ModelComponentClass Shield_25 = 61200;
        public const ModelComponentClass Shield_250 = 60009;
        public const ModelComponentClass Shield_2500 = 60010;
        public const ModelComponentClass Shield_275 = 60011;
        public const ModelComponentClass Shield_300 = 60012;
        public const ModelComponentClass Shield_350 = 60013;
        public const ModelComponentClass Shield_4000 = 60014;
        public const ModelComponentClass Shield_450 = 60015;
        public const ModelComponentClass Shield_50 = 61000;
        public const ModelComponentClass Shield_500 = 60016;
        public const ModelComponentClass Shield_650 = 60017;
        public const ModelComponentClass Shield_75 = 61100;
        public const ModelComponentClass Shield_750 = 60018;
        public const ModelComponentClass Shield_850 = 60019;
        public const ModelComponentClass Adv_Launcher = 70000;
        public const ModelComponentClass Artillery_128Mm = 70804;
        public const ModelComponentClass Artillery_72Mm = 70802;
        public const ModelComponentClass Artillery_95Mm = 70803;
        public const ModelComponentClass Autocannon_45Mm = 70801;
        public const ModelComponentClass Countermeasure_1 = 72000;
        public const ModelComponentClass Countermeasure_2 = 7205;
        public const ModelComponentClass Laser_I = 70100;
        public const ModelComponentClass Laser_Ii = 70200;
        public const ModelComponentClass Laser_Iii = 70300;
        public const ModelComponentClass Laser_Iv = 70400;
        public const ModelComponentClass Laser_Mining_1 = 70500;
        public const ModelComponentClass Laser_Mining_2 = 70550;
        public const ModelComponentClass Laser_V = 70600;
        public const ModelComponentClass Mine_Mk1 = 70700;
        public const ModelComponentClass Photon_Burst_1 = 70800;
        public const ModelComponentClass Photon_Burst_2 = 70900;
        public const ModelComponentClass Photon_Burst_3 = 71000;
        public const ModelComponentClass Plasma_Pulse_1 = 71200;
        public const ModelComponentClass Plasma_Pulse_2 = 71300;
        public const ModelComponentClass Plasma_Pulse_3 = 71400;
        public const ModelComponentClass Small_Launcher = 71500;
        public const ModelComponentClass Test_Launcher = 71505;
        public const ModelComponentClass Tractor_Mk1 = 71600;
        public const ModelComponentClass Sentinel = 70820;

    }
}
