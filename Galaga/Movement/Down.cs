namespace Galaga.Movement;

using Galaga;

public class Down : IMovementStrategy {

    private float speed = 0.0005f;

    public void Move(Enemy enemy) {
        enemy.Shape.MoveY(-speed);
    }

    public void Scale(float factor) {
        //if formation changes, movement does too
        speed *= factor;
    }
}
