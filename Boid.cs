using MonoGame.Extended;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boids;
internal class Boid
{
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    public int Size { get; set; }
    public Color Color { get; set; }
    public Boid(Vector2 position, Vector2 vel, int size, Color color)
    {
        Position = position;
        Velocity = vel;
        Size = size;
        Color = color;
    }
    public void Update(float deltaTime, List<Boid> neighbors)
    {
        Vector2 separationForce = Vector2.Zero;
        Vector2 wallSeperation = Vector2.Zero;
        Vector2 alignmentSum = Vector2.Zero;
        Vector2 cohesionSum  = Vector2.Zero;
        int alignmentCount = 0;
        int cohesionCount = 0;

        // Walls
        //if (Position.X < Constants.Separation)
        //    wallSeperation.X += Constants.WallSeparationStrength * (Constants.WallSeparation - Position.X) / Constants.WallSeparation;
        //else if (Position.X > Constants.WindowX - Constants.Separation)
        //    wallSeperation.X -= Constants.WallSeparationStrength * (Position.X - (Constants.WindowX - Constants.WallSeparation)) / Constants.WallSeparation;
        //if (Position.Y < Constants.Separation)
        //    wallSeperation.Y += Constants.WallSeparationStrength * (Constants.WallSeparation - Position.Y) / Constants.WallSeparation;
        //else if (Position.Y > Constants.WindowY - Constants.Separation)
        //    wallSeperation.Y -= Constants.WallSeparationStrength * (Position.Y - (Constants.WindowY - Constants.WallSeparation)) / Constants.WallSeparation;

        // Flocking
        foreach (Boid neighbor in neighbors)
        {
            Vector2 direction = neighbor.Position - Position;
            float distance = direction.Length();
            bool sameSpecies = neighbor.Color == Color;
            if (distance <= 0)
                continue;


            // Seperation
            if (distance < Constants.Separation)
                separationForce -= Vector2.Normalize(direction) * ((Constants.Separation - distance) / Constants.Separation) * (sameSpecies ? 1 : 5);

            // Alignment and cohesion
            if (distance < Constants.Alignment && sameSpecies)
            {
                alignmentSum += neighbor.Velocity;
                cohesionSum += neighbor.Position;
                alignmentCount++;
                cohesionCount++;
            }
        }

        // Apply separation
        Velocity += separationForce * Constants.SeparationStrength;
        Velocity += wallSeperation * Constants.WallSeparationStrength;

        // Apply alignment
        if (alignmentCount > 0)
        {
            Vector2 averageVelocity = alignmentSum / alignmentCount;
            Vector2 alignmentForce = averageVelocity - Velocity;
            Velocity += alignmentForce * Constants.SteerStrength;
        }
        // Apply cohesion
        if (cohesionCount > 0)
        {
            Vector2 averagePosition = cohesionSum / cohesionCount;
            Vector2 toCenter = averagePosition - Position;
            Vector2 cohesionForce = toCenter - Velocity;
            Velocity += cohesionForce * Constants.CohesionStrength;
        }

        // Minimum speed
        if (Velocity.LengthSquared() < 0.01f)
            Velocity = new Vector2(1f, 0f); // or random unit vector

        // Desired base speed
        Vector2 forwardForce = Vector2.Normalize(Velocity) * Constants.BaseSpeed;
        Velocity += forwardForce * deltaTime;

        // Move towards mouse
        Vector2 mousePosition = InputManager.MousePosition.ToVector2();
        Vector2 toMouse = mousePosition - Position;
        float dist = toMouse.Length();
        if (dist > 0 && dist < Constants.MouseInteractionSize)
            Velocity += Vector2.Normalize(toMouse) * (Constants.MouseInteractionSize - toMouse.Length()) / Constants.MouseInteractionSize;

        // Random jitter
        Velocity.Rotate(RandomManager.RandomFloatRange(-Constants.Jitter, Constants.Jitter));

        // Update position
        if (Velocity.LengthSquared() > Constants.MaxSpeed * Constants.MaxSpeed)
            Velocity = Vector2.Normalize(Velocity) * Constants.MaxSpeed;
        Position += Velocity * deltaTime;

        // Scroll around screen
        if (Position.X < 0) Position += new Vector2(Constants.WindowX, 0);
        if (Position.X > Constants.WindowX) Position -= new Vector2(Constants.WindowX, 0);
        if (Position.Y < 0) Position += new Vector2(0, Constants.WindowY);
        if (Position.Y > Constants.WindowY) Position -= new Vector2(0, Constants.WindowY);
    }

}
