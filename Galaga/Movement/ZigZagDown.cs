namespace Galaga.Movement;

using System;
using Galaga;

public class ZigZagDown : IMovementStrategy {
    private float speed = 0.0003f;
    private float period = 0.045f;
    private float amplitude = 0.05f;

    private float x0;
    private float y0;

    private bool initialized = false;

    public void Move(Enemy enemy) {
        if (!initialized) {
            x0 = enemy.Shape.Position.X;
            y0 = enemy.Shape.Position.Y;
            initialized = true;
        }

        float newY = enemy.Shape.Position.Y - speed;
        float newX = x0 + amplitude * (float) Math.Sin(2 * Math.PI * (y0 - newY) / period);

        enemy.Shape.MoveX(newX - enemy.Shape.Position.X);
        enemy.Shape.MoveY(newY - enemy.Shape.Position.Y);

    }

    public void Scale(float factor) {
        speed *= factor;
    }
}