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
using Galaga.Squadron;



public class SquadronC : ISquadron {
    private GameEventBus gameEventBus;

    private Random rand = new Random();

    //set til gameEventBus
    public SquadronC(GameEventBus gameEventBus) {
        this.gameEventBus = gameEventBus;
    }

    EntityContainer<Enemy> ISquadron.CreateEnemies(
        List<Image> enemyStrides, 
        List<Image> enragedStrides, 
        Func<IMovementStrategy> movement, 
        Func<IHitStrategy> hit
        ) {
            var enemies = new EntityContainer<Enemy>();

            for (int i = 0; i < 8; i++) {
                float newX = 0.1f; //variabel til enemys X værdi
                
                //Finder enemys Y værdi og gemmer den i newY
                float newY; 
                switch (i) { 
                    case 0:
                    case 7:
                        newY = 0.7f;
                        break;

                    case 1:
                    case 6: 
                        newY = 0.8f;
                        break;

                    default:
                        newY = 0.9f;
                        break;
                }

                enemies.AddEntity(new Enemy(
                    new DynamicShape(
                        new Vector2(newX + i * 0.1f, newY), //position (x, y)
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
    