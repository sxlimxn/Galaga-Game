namespace Galaga.Squadron;

using System;
using System.Collections.Generic;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Events;
using Galaga;
using Galaga.Hit;
using Galaga.Movement;


public class SquadronW : ISquadron {

    private GameEventBus gameEventBus;

    //set til gameEventBus
    public SquadronW(GameEventBus gameEventBus) {
        this.gameEventBus = gameEventBus;
    }
    private Random rand = new Random();

    EntityContainer<Enemy> ISquadron.CreateEnemies(
        List<Image> enemyStrides,
        List<Image> enragedStrides,
        Func<IMovementStrategy> movement,
        Func<IHitStrategy> hit
        ) {
        var enemies = new EntityContainer<Enemy>();

        for (int i = 0; i < 8; i++) {

            //finder enemys Y værdi og gemmer den i newY
            float newY;
            switch (i) {
                case 0:
                case 7:
                    newY = 0.9f;
                    break;
                case 2:
                case 5:
                    newY = 0.7f;
                    break;
                default:
                    newY = 0.8f;
                    break;
            }

            enemies.AddEntity(new Enemy(
                new DynamicShape(
                    new Vector2((i + 1) * 0.1f, newY), //position (x, y)
                    new Vector2(0.1f, 0.1f)), //extent, størelsen
                new ImageStride(80, enemyStrides),
                gameEventBus,
                movement(),
                hit()
            ));
        }
        return enemies;
    }


}