namespace GalagaTests;

using NUnit.Framework;
using System.Collections.Generic;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using Galaga.Movement;
using Galaga.Hit;
using Galaga.Squadron;
using Galaga;

public class TestsISquadron {

    private EntityContainer<Enemy>? enemies;

    private List<Image>? enemyStrides;
    private List<Image>? enragedStrides;

    private ISquadron? squadC;
    private ISquadron? squadI;
    private ISquadron? squadW;

    [SetUp]
    public void TestSetUp() {
        enemies = new EntityContainer<Enemy>();

        enemyStrides = ImageStride.CreateStrides(4, "GalagaTests.Images.BlueMonster.png");

        enragedStrides = ImageStride.CreateStrides(4, "GalagaTests.Images.RedMonster.png");
        
 
        //laver et squad C
        squadC = new SquadFactory(GalagaBus.Instance).GetSquadron(SquadType.C); 

        //laver et squad I
        squadI = new SquadFactory(GalagaBus.Instance).GetSquadron(SquadType.I);

        //laver et squad W
        squadW = new SquadFactory(GalagaBus.Instance).GetSquadron(SquadType.W); 
    
    }
    
    //Hver formation bruger et switch statement, til at tildele positioner. Jeg cheker alle cases, 
    //en gang. Dette gør jeg med alle Squadron
    [Test]
    public void TestC()
    {
        //arrange
        //skaber enemys
        enemies = squadC!.CreateEnemies(
        enemyStrides!,
        enragedStrides!,
        () => new Down(),
        () => new IncreaseSpeedStrategy()
        );

        //Jeg vil teste om den forventede position er enemys egentlige position
        //variabler der gemmer deres position
        var realPos0 = new Vector2();
        var realPos1 = new Vector2();
        var realPos2 = new Vector2();

        //act
        //jeg itererer igennem alle enemys og gemmer position af enemy en, to og tre.
        int x = 0;
        enemies.Iterate(enemy => {
            switch (x)
            {
                case 0: 
                    realPos0 = enemy.Shape.Position;
                    break;
                
                case 1:
                    realPos1 = enemy.Shape.Position;
                    break;
                    
                case 2:
                    realPos2 = enemy.Shape.Position;
                    break;

                default:
                    break;
            }
            
            x++;
        });


        //assert
        //variabel med de forventede positioner
        var pos0 = new Vector2(0.1f, 0.7f);
        var pos1 = new Vector2(0.2f, 0.8f);
        var pos2 = new Vector2(0.3f, 0.9f);
   

        //Jeg cheker at de forventede positioner er ens med de egentlige positioner
        Assert.True(pos0.Equals(realPos0));
        Assert.True(pos1.Equals(realPos1));
        Assert.True(pos2.Equals(realPos2));

    }

    [Test]
    public void TestW()
    {
        //arrange
        //skaber enemys
        enemies = squadW!.CreateEnemies(
        enemyStrides!,
        enragedStrides!,
        () => new Down(),
        () => new IncreaseSpeedStrategy()
        );

        //Jeg vil teste om den forventede position er enemys egentlige position
        //variabler der gemmer deres position
        var realPos0 = new Vector2();
        var realPos1 = new Vector2();
        var realPos2 = new Vector2();

        //act
        //jeg itererer igennem alle enemys og gemmer position af enemy en, to og tre.
        int x = 0;
        enemies.Iterate(enemy =>
        {
            switch (x)
            {
                case 0: 
                    realPos0 = enemy.Shape.Position;
                    break;
                
                case 1:
                    realPos1 = enemy.Shape.Position;
                    break;
                    
                case 2:
                    realPos2 = enemy.Shape.Position;
                    break;

                default:
                    break;
            }
            
            x++;
        });


        //assert
        //variabel med de forventede positioner
        var pos0 = new Vector2(0.1f, 0.9f);
        var pos1 = new Vector2(0.2f, 0.8f);
        var pos2 = new Vector2(0.3f, 0.7f);
   

        //Jeg cheker at de forventede positioner er ens med de egentlige positioner
        Assert.True(pos0.Equals(realPos0));
        Assert.True(pos1.Equals(realPos1));
        Assert.True(pos2.Equals(realPos2));

    }

    [Test]
    public void TestI()
    {
        //arrange
        //skaber enemys
        enemies = squadI!.CreateEnemies(
        enemyStrides!,
        enragedStrides!,
        () => new Down(),
        () => new IncreaseSpeedStrategy()
        );

        //Jeg vil teste om den forventede position er enemys egentlige position
        //variabler der gemmer deres position
        var realPos0 = new Vector2();
        var realPos2 = new Vector2();
        var realPos4 = new Vector2();
        var realPos7 = new Vector2();

        //act
        //jeg itererer igennem alle enemys og gemmer position af enemy en, to og tre.
        int x = 0;
        enemies.Iterate(enemy =>
        {
            switch (x)
            {
                case 0: 
                    realPos0 = enemy.Shape.Position;
                    break;
                    
                case 2:
                    realPos2 = enemy.Shape.Position;
                    break;
                
                case 4:
                    realPos4 = enemy.Shape.Position;
                    break;

                case 7:
                    realPos7 = enemy.Shape.Position;
                    break;

                default:
                    break;
            }
            
            x++;
        });


        //assert
        //variabel med de forventede positioner
        var pos0 = new Vector2(0.4f, 0.9f);
        var pos2 = new Vector2(0.4f, 0.8f);
        var pos4 = new Vector2(0.4f, 0.7f);
        var pos7 = new Vector2(0.5f, 0.6f);


        //Jeg cheker at de forventede positioner er ens med de egentlige positioner
        Assert.True(pos0.Equals(realPos0));
        Assert.True(pos2.Equals(realPos2));
        Assert.True(pos4.Equals(realPos4));
        Assert.True(pos7.Equals(realPos7));
        

    }


}