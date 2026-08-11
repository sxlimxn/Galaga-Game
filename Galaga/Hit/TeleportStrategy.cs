using System;
using System.Numerics;
using DIKUArcade;
using DIKUArcade.Entities;

namespace Galaga.Hit;

// Strategy 2: Teleport enemy when hit
public class TeleportStrategy : IHitStrategy {

    private static readonly Random rand = new Random();

    public void Teleport(Enemy enemy) {
        float minX = 0.0f;
        float maxX = 1.0f - enemy.Shape.Extent.X;

        float minY = 1.0f / 3.0f;
        float maxY = 1.0f - enemy.Shape.Extent.Y;

        float newX = minX + (float) rand.NextDouble() * (maxX - minX);
        float newY = minY + (float) rand.NextDouble() * (maxY - minY);

        enemy.Shape.Position = new Vector2(newX, newY);
    }

    public void Hit(Enemy enemy) {
        // Enemy is hit > reduce points
        // if hitpoints <= 0 enemy dies

        // Reduce enemy health
        enemy.LoseHitPoint();

        // Check if enemy should die
        if (enemy.GetHitPoints() <= 0) {
            enemy.Die();
            return;
        } else {
            Teleport(enemy);
        }
    }
}