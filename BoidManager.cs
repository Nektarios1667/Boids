using MonoGame.Extended;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Boids;
internal class BoidManager
{
    public List<Boid> Boids { get; private set; } = [];
    public Dictionary<Point, List<Boid>> Cells { get; private set; } = [];
    public Point GridSize { get; private set; } = new ((int) Math.Ceiling((float) Constants.WindowX / Constants.CellSize), (int) Math.Ceiling((float) Constants.WindowY / Constants.CellSize));
    private readonly SpriteBatch Batch;
    public BoidManager(SpriteBatch batch)
    {
        Batch = batch;
    }
    public void Update(float deltaTime)
    {
        foreach (Boid boid in Boids)
            boid.Update(deltaTime * Constants.SimulationSpeed, GetNeighbors(boid));

        UpdateGrid();
    }
    public void Draw()
    {
        for (int b = 0; b < Boids.Count; b++)
        {
            Boid boid = Boids[b];
            Batch.DrawPoint(boid.Position, boid.Color, boid.Size);
            Batch.DrawLine(boid.Position, boid.Position + boid.Velocity / 5, boid.Color, 1);
        }
    }
    public void UpdateGrid()
    {
        Cells.Clear();
        foreach (Boid boid in Boids)
        {
            Point cell = PositionToGridCell(boid.Position);
            if (!Cells.ContainsKey(cell))
                Cells[cell] = [];
            Cells[cell].Add(boid);
        }
    }
    public static Point PositionToGridCell(Vector2 position)
    {
        return new Point((int)(position.X / Constants.CellSize), (int)(position.Y / Constants.CellSize));
    }
    public List<Boid> GetNeighbors(Boid boid)
    {
        List<Boid> neighbors = [];
        Point cell = PositionToGridCell(boid.Position);
        for (int y = -1; y <= 1; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                Point neighborCell = new(cell.X + x, cell.Y + y);
                if (Cells.TryGetValue(neighborCell, out List<Boid>? value))
                {
                    neighbors.AddRange(value);
                }
            }
        }
        neighbors.Remove(boid);
        return neighbors;
    }
}
