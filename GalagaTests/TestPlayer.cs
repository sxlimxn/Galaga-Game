namespace GalagaTests;

using NUnit.Framework;
using Galaga;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Input;

public class TestsPlayer {
    public Player TestPlayer = null!;
    public Player TestPlayer2 = null!;

    [SetUp]
    public void Setup() {
        TestPlayer = new Player(
            new DynamicShape(new Vector2(0.45f, 0.1f), new Vector2(0.1f, 0.1f)),
            new Image("GalagaTests.Images.Player.png"));
        TestPlayer2 = new Player(
            new DynamicShape(new Vector2(0.99f, 0.1f), new Vector2(0.1f, 0.1f)),
            new NoImage());
    }

    [Test]
    public void MoveLeftProperty_SetAndGet_Works() {
        TestPlayer2.MoveLeft = -0.01f;
        Assert.That(TestPlayer2.MoveLeft, Is.EqualTo(-0.01f));
    }

    [Test]
    public void MoveRightProperty_SetAndGet_Works() {
        TestPlayer2.MoveRight = 0.01f;
        Assert.That(TestPlayer2.MoveRight, Is.EqualTo(0.01f));
    }

    [Test]
    public void SetMoveLeftTrue_MovesPlayerLeft() {
        float x0 = TestPlayer2.Shape.Position.X;

        TestPlayer2.SetMoveLeft(true);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.X, Is.LessThan(x0));
    }

    [Test]
    public void SetMoveUpTrue_MovesPlayerUp() {
        float y0 = TestPlayer2.Shape.Position.Y;

        TestPlayer2.SetMoveUp(true);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.Y, Is.GreaterThan(y0));
    }

    [Test]
    public void SetMoveDownTrue_MovesPlayerDown() {
        TestPlayer2.Shape.Position = new Vector2(TestPlayer2.Shape.Position.X, 0.3f);
        float y0 = TestPlayer2.Shape.Position.Y;

        TestPlayer2.SetMoveDown(true);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.Y, Is.LessThan(y0));
    }

    [Test]
    public void SetMoveRightTrue_MovesPlayerRight() {
        TestPlayer2.Shape.Position = new Vector2(0.45f, TestPlayer2.Shape.Position.Y);
        float x0 = TestPlayer2.Shape.Position.X;

        TestPlayer2.SetMoveRight(true);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.X, Is.GreaterThan(x0));
    }

    [Test]
    public void SetMoveLeftFalse_StopsMovement() {
        TestPlayer2.SetMoveLeft(true);
        TestPlayer2.Move();

        float x0 = TestPlayer2.Shape.Position.X;

        TestPlayer2.SetMoveLeft(false);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.X, Is.EqualTo(x0));
    }

    [Test]
    public void Move_StopsAtBottomBoundary() {
        TestPlayer2.Shape.Position = new Vector2(TestPlayer2.Shape.Position.X, 0.0f);

        TestPlayer2.SetMoveDown(true);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.Y, Is.EqualTo(0.0f));
    }

    [Test]
    public void Move_StopsAtTopBoundary() {
        TestPlayer2.Shape.Position = new Vector2(TestPlayer2.Shape.Position.X, 0.5f);

        TestPlayer2.SetMoveUp(true);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.Y, Is.EqualTo(0.5f));
    }

    [Test]
    public void Move_StopsAtLeftBoundary() {
        TestPlayer2.Shape.Position = new Vector2(0.0f, TestPlayer2.Shape.Position.Y);

        TestPlayer2.SetMoveLeft(true);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.X, Is.EqualTo(0.0f));
    }

    [Test]
    public void Move_StopsAtRightBoundary() {
        float maxX = 1.0f - TestPlayer2.Shape.Extent.X;
        TestPlayer2.Shape.Position = new Vector2(maxX, TestPlayer2.Shape.Position.Y);

        TestPlayer2.SetMoveRight(true);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.X, Is.EqualTo(maxX));
    }

    [Test]
    public void KeyHandler_KeyPressLeft_StartsMovement() {
        float x0 = TestPlayer2.Shape.Position.X;

        TestPlayer2.KeyHandler(KeyboardAction.KeyPress, KeyboardKey.Left);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.X, Is.LessThan(x0));
    }

    [Test]
    public void KeyHandler_KeyReleaseLeft_StopsMovement() {
        TestPlayer2.KeyHandler(KeyboardAction.KeyPress, KeyboardKey.Left);
        TestPlayer2.Move();

        float x0 = TestPlayer2.Shape.Position.X;

        TestPlayer2.KeyHandler(KeyboardAction.KeyRelease, KeyboardKey.Left);
        TestPlayer2.Move();

        Assert.That(TestPlayer2.Shape.Position.X, Is.EqualTo(x0));
    }
}