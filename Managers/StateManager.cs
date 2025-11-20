namespace Boids.Managers
{
    public static class StateManager
    {
        public enum GameState
        {
            MainMenu,
            Settings,
            Game,
        }
        public static GameState State { get; set; } = GameState.MainMenu;
    }
}
