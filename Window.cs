namespace Boids
{
    public class Window : Game
    {
        // Devices and managers
        private GraphicsDeviceManager graphics;
        private SpriteBatch batch;
        private GameManager gameManager;
        private PlayerManager playerManager;
        private BoidManager boidManager;

        // Fonts
        private SpriteFont arial;

        // Delta
        private float deltaTime;

        // Readonlys 
        private readonly Vector2 debugTextPosition = new(50, 50);
        public Window()
        {
            graphics = new GraphicsDeviceManager(this)
            {
                PreferredBackBufferWidth = Constants.WindowX,
                PreferredBackBufferHeight = Constants.WindowY,
                SynchronizeWithVerticalRetrace = Constants.VSync,
                IsFullScreen = Constants.Fullscreen,
            };
            IsFixedTimeStep = Constants.FixedTimeStep;
            IsMouseVisible = Constants.ShowMouse;
            Content.RootDirectory = Constants.ContentRoot;
        }

        protected override void Initialize()
        {
            // Managers
            playerManager = new();
            gameManager = new();
            TextureManager.Init(Content);

            // Base
            base.Initialize();
        }

        protected override void LoadContent()
        {
            // Devices
            batch = new SpriteBatch(GraphicsDevice);
            boidManager = new(batch);

            // Fill boids
            for (int i = 0; i < 2000; i++)
            {
                Vector2 loc = new(RandomManager.RandomIntRange(0, Constants.WindowX), RandomManager.RandomIntRange(0, Constants.WindowY));
                Vector2 vel = RandomManager.RandomUnitVec2() * 100;

                float rand = RandomManager.RandomFloat();
                if (rand < 0.4f)
                    boidManager.Boids.Add(new(loc, vel, 2, Color.Red));
                else if (rand < 0.6f)
                    boidManager.Boids.Add(new(loc, vel, 3, Color.Green));
                else if (rand < 0.8f)
                    boidManager.Boids.Add(new(loc, vel, 3, Color.Blue));
                else if (rand < 0.9f)
                    boidManager.Boids.Add(new(loc, vel, 4, Color.Yellow));
                else
                    boidManager.Boids.Add(new(loc, vel, 6, Color.Purple));
            }

            // Fonts
            arial = Content.Load<SpriteFont>("Fonts/Arial");

            // 

        }

        protected override void Update(GameTime gameTime)
        {
            // Delta Time
            deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Input
            InputManager.Update();

            // Exit
            if (InputManager.KeyDown(KeyBinds.Exit)) Exit();

            // Add boid
            if (InputManager.KeyPressed(Keys.D1))
                boidManager.Boids.Add(new(InputManager.MousePosition.ToVector2(), RandomManager.RandomUnitVec2() * 100, 2, Color.Red));
            if (InputManager.KeyPressed(Keys.D2))
                boidManager.Boids.Add(new(InputManager.MousePosition.ToVector2(), RandomManager.RandomUnitVec2() * 100, 3, Color.Green));
            if (InputManager.KeyPressed(Keys.D3))
                boidManager.Boids.Add(new(InputManager.MousePosition.ToVector2(), RandomManager.RandomUnitVec2() * 100, 3, Color.Blue));
            if (InputManager.KeyPressed(Keys.D4))
                boidManager.Boids.Add(new(InputManager.MousePosition.ToVector2(), RandomManager.RandomUnitVec2() * 100, 4, Color.Yellow));
            if (InputManager.KeyPressed(Keys.D5))
                boidManager.Boids.Add(new(InputManager.MousePosition.ToVector2(), RandomManager.RandomUnitVec2() * 100, 6, Color.Purple));

            // Managers
            TimerManager.Update(gameManager);
            gameManager.Update(deltaTime);
            playerManager.Update(gameManager);
            boidManager.Update(deltaTime);

            // Base
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            // Clear
            GraphicsDevice.Clear(Color.Black);

            // Start
            batch.Begin();

            // Managers
            playerManager.Draw(gameManager);
            boidManager.Draw();

            // Debug info
            string debugInfo = $"FPS: {(deltaTime != 0 ? (1 / deltaTime) : 0)}";
            batch.DrawString(arial, debugInfo, debugTextPosition, Color.White);

            // Base
            batch.End();
            base.Draw(gameTime);
        }
    }
}