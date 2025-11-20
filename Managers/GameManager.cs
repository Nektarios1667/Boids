namespace Boids.Managers
{
    public class GameManager
    {
        public float deltaTime { get; private set; }
        public float totalTime { get; private set; }
        public GameManager()
        {
            deltaTime = 0;
            totalTime = 0;
        }
        public void Update(float deltaTime)
        {
            this.deltaTime = deltaTime;
            totalTime += deltaTime;
        }
    }
}
