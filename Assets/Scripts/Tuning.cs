namespace LanternHollow
{
    // All game numbers live here. Units: Unity units and seconds. Y points UP.
    // 1 unit = 100 pixels of the original design, so every number is the pixel number divided by 100.
    // With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 0.96 units.
    public static class Tuning
    {
        public const float MoveSpeed = 2.2f;   // units per second
        public const float Gravity = 18f;      // units per second, per second
        public const float JumpSpeed = 5.88f;  // units per second, upwards

        // Platforms (units). Top surface is what Pip can stand on.
        public const float PlatformWidth = 1.28f;   // units
        public const float PlatformHeight = 0.16f;  // units
        public const float Platform1Left = 3.0f;    // units
        public const float Platform1Top = 0.8f;     // units
        public const float Platform2Left = 5.2f;    // units
        public const float Platform2Top = 1.5f;     // units
        public const float Platform3Left = 7.4f;    // units
        public const float Platform3Top = 0.8f;     // units
    }
}
