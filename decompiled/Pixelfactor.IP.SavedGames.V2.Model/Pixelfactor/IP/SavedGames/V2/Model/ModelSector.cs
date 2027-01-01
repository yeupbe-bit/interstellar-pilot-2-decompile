// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9911
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelSector
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private string <Name>k__BackingField; // 0x18
        private Vec3 <MapPosition>k__BackingField; // 0x20
        private string <Description>k__BackingField; // 0x30
        private float <GateDistanceMultiplier>k__BackingField; // 0x38
        private int <RandomSeed>k__BackingField; // 0x3C
        private Vec3 <BackgroundRotation>k__BackingField; // 0x40
        private Vec3 <DirectionLightRotation>k__BackingField; // 0x4C
        private Vec3 <DirectionLightColor>k__BackingField; // 0x58
        private float <DirectionLightIntensity>k__BackingField; // 0x64
        private Vec3 <AmbientLightColor>k__BackingField; // 0x68
        private double <LastTimeChangedControl>k__BackingField; // 0x78
        private float <LightDirectionFudge>k__BackingField; // 0x80
        private ModelSectorAppearance <CustomAppearance>k__BackingField; // 0x88

        // ---- Methods ----

        // RVA: 0x1E5BF6C Offset: 0x1E5BF6C
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5BF74 Offset: 0x1E5BF74
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5BF7C Offset: 0x1E5BF7C
        public string get_Name()
        {
            return this.<Name>k__BackingField;
        }

        // RVA: 0x1E5BF84 Offset: 0x1E5BF84
        public void set_Name(string value)
        {
            this.<Name>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5BF8C Offset: 0x1E5BF8C
        public Vec3 get_MapPosition()
        {
            return this;
        }

        // RVA: 0x1E5BF98 Offset: 0x1E5BF98
        public void set_MapPosition(Vec3 value)
        {
            this.<MapPosition>k__BackingField = f0;
            MEM64(this + 0x28) = f1;
            MEM32(this + 0x28) = f2;
            return;
        }

        // RVA: 0x1E5BFA4 Offset: 0x1E5BFA4
        public string get_Description()
        {
            return this.<Description>k__BackingField;
        }

        // RVA: 0x1E5BFAC Offset: 0x1E5BFAC
        public void set_Description(string value)
        {
            this.<Description>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1E5BFB4 Offset: 0x1E5BFB4
        public float get_GateDistanceMultiplier()
        {
            return this;
        }

        // RVA: 0x1E5BFBC Offset: 0x1E5BFBC
        public void set_GateDistanceMultiplier(float value)
        {
            this.<GateDistanceMultiplier>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5BFC4 Offset: 0x1E5BFC4
        public int get_RandomSeed()
        {
            return this.<RandomSeed>k__BackingField;
        }

        // RVA: 0x1E5BFCC Offset: 0x1E5BFCC
        public void set_RandomSeed(int value)
        {
            this.<RandomSeed>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5BFD4 Offset: 0x1E5BFD4
        public Vec3 get_BackgroundRotation()
        {
            return this;
        }

        // RVA: 0x1E5BFE0 Offset: 0x1E5BFE0
        public void set_BackgroundRotation(Vec3 value)
        {
            this.<BackgroundRotation>k__BackingField = f0;
            MEM64(this + 0x48) = f1;
            MEM32(this + 0x48) = f2;
            return;
        }

        // RVA: 0x1E5BFEC Offset: 0x1E5BFEC
        public Vec3 get_DirectionLightRotation()
        {
            return this;
        }

        // RVA: 0x1E5BFF8 Offset: 0x1E5BFF8
        public void set_DirectionLightRotation(Vec3 value)
        {
            this.<DirectionLightRotation>k__BackingField = f0;
            MEM64(this + 0x54) = f1;
            MEM32(this + 0x54) = f2;
            return;
        }

        // RVA: 0x1E5C004 Offset: 0x1E5C004
        public Vec3 get_DirectionLightColor()
        {
            return this;
        }

        // RVA: 0x1E5C010 Offset: 0x1E5C010
        public void set_DirectionLightColor(Vec3 value)
        {
            this.<DirectionLightColor>k__BackingField = f0;
            MEM64(this + 0x60) = f1;
            MEM32(this + 0x60) = f2;
            return;
        }

        // RVA: 0x1E5C01C Offset: 0x1E5C01C
        public float get_DirectionLightIntensity()
        {
            return this;
        }

        // RVA: 0x1E5C024 Offset: 0x1E5C024
        public void set_DirectionLightIntensity(float value)
        {
            this.<DirectionLightIntensity>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C02C Offset: 0x1E5C02C
        public Vec3 get_AmbientLightColor()
        {
            return this;
        }

        // RVA: 0x1E5C038 Offset: 0x1E5C038
        public void set_AmbientLightColor(Vec3 value)
        {
            this.<AmbientLightColor>k__BackingField = f0;
            MEM64(this + 0x70) = f1;
            MEM32(this + 0x70) = f2;
            return;
        }

        // RVA: 0x1E5C044 Offset: 0x1E5C044
        public double get_LastTimeChangedControl()
        {
            return this;
        }

        // RVA: 0x1E5C04C Offset: 0x1E5C04C
        public void set_LastTimeChangedControl(double value)
        {
            this.<LastTimeChangedControl>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C054 Offset: 0x1E5C054
        public float get_LightDirectionFudge()
        {
            return this;
        }

        // RVA: 0x1E5C05C Offset: 0x1E5C05C
        public void set_LightDirectionFudge(float value)
        {
            this.<LightDirectionFudge>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C064 Offset: 0x1E5C064
        public ModelSectorAppearance get_CustomAppearance()
        {
            return this.<CustomAppearance>k__BackingField;
        }

        // RVA: 0x1E5C06C Offset: 0x1E5C06C
        public void set_CustomAppearance(ModelSectorAppearance value)
        {
            this.<CustomAppearance>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x88), value); // tail call
            return;
        }

        // RVA: 0x1E5C074 Offset: 0x1E5C074
        public void .ctor()
        {
            this.<DirectionLightIntensity>k__BackingField = 0x3f5e;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
