namespace Galaga.Hit;

using System.Numerics;
using System.Runtime.CompilerServices;
using Galaga.Movement;



// Strategy 1: Increase speed when hit
public class IncreaseSpeedStrategy : IHitStrategy {
    public void Hit(Enemy enemy) {
        // Enemy is hit > Reduce Points
        // If hitpoints <= 0 enemy dies - else increase speed

        // Reduce enemy health
        enemy.LoseHitPoint();

        // Check if enemy shoyld die
        if (enemy.GetHitPoints() <= 0) {
            enemy.Die();
            return;
        } else {
            enemy.MovementStrategy.Scale(1.5f);
        }
    }
}