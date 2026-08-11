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


public class SquadronI : ISquadron {
    private GameEventBus gameEventBus;

    //set til gameEventBus
    public SquadronI(GameEventBus gameEventBus) {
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
                
                //finder enemys X værdi og gemmer den i newX
                float newX; 
                switch (i) { 
                    case 0:
                    case 2:
                    case 4:
                    case 6: 
                        newX = 0.4f;
                        break;

                    default:
                        newX = 0.5f;
                        break;
                }

                //finder enemys Y værdi og gemmer den i newY
                float newY; 
                switch (i) { 
                    case 0:
                    case 1:
                        newY = 0.9f;
                        break;

                    case 2:
                    case 3: 
                        newY = 0.8f;
                        break;

                    case 4: 
                    case 5:
                        newY = 0.7f;
                        break;

                    default: 
                        newY = 0.6f;
                        break;
            }

                enemies.AddEntity(new Enemy(
                    new DynamicShape(
                        new Vector2(newX, newY), //position (x, y)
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