namespace Galaga;

using System.Collections.Generic;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using System.Numerics;
using System;
using Galaga.Hit;
using Galaga.Movement;


public class Enemy : Entity {

    private GameEventBus gameEventBus;
    private int hitPoints;
    private Vector2 direction = new Vector2(0.0f, -0.01f);
    public IMovementStrategy MovementStrategy { get; set; }
    public IHitStrategy HitStrategy { get; set; }

    public Enemy(
        DynamicShape shape,
        IBaseImage image,
        GameEventBus gameEventBus,
        IMovementStrategy movementStrategy,
        IHitStrategy hitStrategy
    ) : base(shape, image) {
        this.gameEventBus = gameEventBus;
        MovementStrategy = movementStrategy;
        HitStrategy = hitStrategy;
        hitPoints = 3;
    }

    public void Hit() {
        HitStrategy.Hit(this);
    }

    public void LoseHitPoint() {
        if (hitPoints > 0) {
            hitPoints--;
        }
    }

    public int GetHitPoints() {
        return hitPoints;
        }
    
    public void NoHit() {
        
    }
    
    public void Die() {
        DeleteEntity();
    }

    public void Move() {
        MovementStrategy.Move(this);
    }
}