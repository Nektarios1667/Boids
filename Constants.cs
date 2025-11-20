namespace Boids
{
    public static class Constants
    {
        // Window
        public const int WindowX = 1920;
        public const int WindowY = 1080;
        public const bool Fullscreen = false;
        public const bool VSync = true;
        public const bool FixedTimeStep = false;
        public const bool ShowMouse = true;

        // Sim
        public const int CellSize = 50;
        
        public const int Separation = 25;
        public const int WallSeparation = 150;
        public const int Alignment = 50;
        
        public const float SteerStrength = 0.08f;
        public const float SeparationStrength = 0.7f;
        public const float WallSeparationStrength = 2f;
        public const float CohesionStrength = 0.03f;

        public const float MouseInteractionSize = 50;
        
        public const float MaxSpeed = 100f;
        public const float BaseSpeed = 50f;

        // Monogame
        public const string ContentRoot = "Content";
    }
}
