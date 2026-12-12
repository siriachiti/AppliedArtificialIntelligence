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
    }
}