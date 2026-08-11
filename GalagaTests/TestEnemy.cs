namespace GalagaTests;

using Galaga.Hit;
using NUnit.Framework;
using Galaga;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Events;
using NUnit.Framework.Internal;
using Galaga.Movement;

public class TestEnemy {

    public Enemy TestEnemy1 = null!;
    public GameEventBus Bus = null!;
    public IHitStrategy HitStrategy = null!;
    [SetUp]
    public void Setup() {

        Bus = new GameEventBus();

        TestEnemy1 = new Enemy(
            new DynamicShape(new Vector2(0.1f, 0.9f), new Vector2(0.5f, 0.5f)),
            new NoImage(),
            Bus,
            new Down(),
            HitStrategy
        );
    }

    [Test]
    public void DiesWhenAlive() {
        TestEnemy1.Die();

        Assert.That(TestEnemy1.IsDeleted(), Is.True);
    }

    [Test]
    public void DieCalledWhileDeleted() {
        TestEnemy1.Die();
        TestEnemy1.Die();

        Assert.That(TestEnemy1.IsDeleted(), Is.True);
    }
}