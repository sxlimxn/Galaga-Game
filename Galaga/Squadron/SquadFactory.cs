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

public class SquadFactory {

    //fields
    private GameEventBus gameEventBus; 
    
    //set til gameEventBus
    public SquadFactory(GameEventBus gameEventBus) {
        this.gameEventBus = gameEventBus;
    }

    public ISquadron GetSquadron(SquadType type) {
        switch (type){
            case SquadType.C:
                return new SquadronC(gameEventBus);

            case SquadType.I:
                return new SquadronI(gameEventBus);

            case SquadType.W:
            default:
                return new SquadronW(gameEventBus);
                
        }
    }
}