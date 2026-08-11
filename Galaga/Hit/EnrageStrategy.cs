using System.Collections.Generic;
using DIKUArcade.Graphics;
using Galaga;
using Galaga.Movement;

namespace Galaga.Hit;


// Strategy 3: Enrage enemy below health threshold
public class EnrageStrategy : IHitStrategy {

    private bool isEnraged;

    public void Enrage(Enemy enemy) {
        if (isEnraged) {
            return;
        }
        isEnraged = true;

        // Increase movement speed
        enemy.MovementStrategy.Scale(1.5f);

        // Change enemy appearance to red
        List<Image> redImages =
            ImageStride.CreateStrides(2, "Galaga.Assets.Images.RedMonster.png");

        enemy.Image = new ImageStride(80, redImages);
    }

    public void Hit(Enemy enemy) {

        // Reduce enemy health
        enemy.LoseHitPoint();

        // Check if enemy should die
        if (enemy.GetHitPoints() <= 0) {
            enemy.Die();
            return;
        }
        else if (enemy.GetHitPoints() == 1) {
            Enrage(enemy);
        }
    }
}