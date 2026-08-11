namespace GalagaTests;

using NUnit.Framework;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using Galaga.States;


[TestFixture]
public class StateMachineTesting {
    private StateMachine stateMachine = null!;
    private IGameState activeState = null!;
    private WindowArgs windowArgs;
    public IGameState ActiveState {
        get { return activeState; }
        set { activeState = value; }
        }

    [SetUp]
    public void InitiateStateMachine() {
        stateMachine = new StateMachine(windowArgs);
    }

    //siden at spillet starter i MainMenu 
    [Test]
    public void TestInitialState() {
        windowArgs = new WindowArgs();
        Assert.That(stateMachine!.ActiveState, Is.InstanceOf<MainMenu>());
    }
    [Test]
    public void TestEventGameRunning() {

        //arrange
        //spilelt laves i SetUp

        //act 
        //new game bliver valgt, som sætter state til GameRunning
        stateMachine.ActiveState.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        
        //assert
        //checker at spillet state er GameRunning
        Assert.That(stateMachine!.ActiveState, Is.InstanceOf<GameRunning>());

    }

    [Test]
    public void TestEventGamePaused() {

        //arrange
        //spillet laves i SetUp

        //act 
        //new game bliver valgt, MainMenu -> GameRunning
        stateMachine.ActiveState.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);

        //trykket på escape GameRunning -> GamePaused
        stateMachine.ActiveState.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);
        
        //assert
        //checker at spillet state er GamePaused
        Assert.That(stateMachine!.ActiveState, Is.InstanceOf<GamePaused>());

    }

    //Tester at spillet kan gå fra GamePaused til MainMenu
    [Test]
    public void TestEventMainMenu() {

        //arrange
        //spillet laves i SetUp
        //new game bliver valgt, MainMenu -> GameRunning
        stateMachine.ActiveState.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);

        //trykket på escape GameRunning -> GamePaused
        stateMachine.ActiveState.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);

        //act 
        //trykket på Down for at kunne vælge Main Menu
        stateMachine.ActiveState.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Down);

        //trykket på Enter så GamePaused -> MainMenu
        stateMachine.ActiveState.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        
        //assert
        //checker at spillet state er MainMenu
        Assert.That(stateMachine!.ActiveState, Is.InstanceOf<MainMenu>());

    }
    }