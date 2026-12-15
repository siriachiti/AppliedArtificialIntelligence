namespace LanternHollow
{
    // All game numbers live here. Units: Unity units and seconds.
    public static class Tuning
    {
        // Kept for the starter smoke test. Will be replaced by the game's own values.
        public const float Gravity = 18f;   // units per second, per second

        // Customer patience.
        public const float MaxPatience = 120f;              // seconds
        public const float PatienceLostPerSecond = 1f;      // patience per second
        public const float PatienceLostPerMistake = 15f;    // patience per mistake
        public const float ImpatientThreshold = 30f;        // below this → Impatient

        // Play button feedback.
        public const float PlayFlashSeconds = 0.3f;

        // Vinyl restoration defect counts.
        public const int DustCount = 5;
        public const int CrackCount = 2;
        public const int ScratchCount = 3;
        public const int TurntableActionCount = 1;

        // Turntable victory animation timings (view-only; no logic impact).
        public const float TurntableSpinSeconds = 2f;
        public const float VinylSpinDegreesPerSecond = 120f;
    }
}