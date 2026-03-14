using SpaceBattle.AI;
using SpaceBattle.Combat;
using SpaceBattle.Entities;
using SpaceBattle.Grid;
using SpaceBattle.Rendering;

namespace SpaceBattle.States;

public class BattleState : IGameState
{
    private readonly Core.Game _game;
    public BattleGrid Grid { get; private set; } = null!;
    public CombatResolver Resolver { get; private set; } = null!;
    public AiController AiController { get; private set; } = null!;
    public List<string> CombatLog { get; } = new();
    public int Round { get; private set; }

    public BattleState(Core.Game game) => _game = game;

    public void Enter()
    {
        Grid = new BattleGrid(20, 20);
        Resolver = new CombatResolver(Grid);
        AiController = new AiController();
        Round = 1;
        SpawnFleets();
        _game.PushState(new PlayerTurnState(_game, this));
    }

    public void Update(float dt) { }
    public void Draw(Renderer renderer) { }
    public void Exit() { }

    public void OnPlayerTurnComplete()
    {
        if (CheckVictory()) return;
        _game.PushState(new AiTurnState(_game, this));
    }

    public void OnAiTurnComplete()
    {
        Round++;
        if (CheckVictory()) return;
        ResetShipsForNewTurn(Team.Player);
        _game.PushState(new PlayerTurnState(_game, this));
    }

    public void ResetShipsForNewTurn(Team team)
    {
        foreach (var ship in Grid.GetShips(team))
            ship.ResetForNewTurn();
    }

    public bool CheckVictory()
    {
        bool playerDead = !Grid.GetShips(Team.Player).Any(s => s.IsAlive);
        bool aiDead = !Grid.GetShips(Team.AI).Any(s => s.IsAlive);
        if (playerDead || aiDead)
        {
            string msg = aiDead ? "Victory! Enemy fleet destroyed." : "Defeat! Your fleet was destroyed.";
            _game.ChangeState(new VictoryState(_game, msg));
            return true;
        }
        return false;
    }

    public void AddLog(string message)
    {
        CombatLog.Insert(0, message);
        if (CombatLog.Count > 8) CombatLog.RemoveAt(CombatLog.Count - 1);
    }

    private void SpawnFleets()
    {
        // Player fleet — left side
        PlaceShip(new Ship(ShipClass.Battleship, Team.Player, "ISS Titan"),    2, 10);
        PlaceShip(new Ship(ShipClass.Cruiser,    Team.Player, "ISS Eagle"),    2,  7);
        PlaceShip(new Ship(ShipClass.Cruiser,    Team.Player, "ISS Hawk"),     2, 13);
        PlaceShip(new Ship(ShipClass.Frigate,    Team.Player, "ISS Swift"),    1,  5);
        PlaceShip(new Ship(ShipClass.Frigate,    Team.Player, "ISS Arrow"),    1, 15);

        // AI fleet — right side
        PlaceShip(new Ship(ShipClass.Battleship, Team.AI, "Xar Dreadnought"), 17, 10);
        PlaceShip(new Ship(ShipClass.Cruiser,    Team.AI, "Xar Ravager"),     17,  7);
        PlaceShip(new Ship(ShipClass.Cruiser,    Team.AI, "Xar Stalker"),     17, 13);
        PlaceShip(new Ship(ShipClass.Frigate,    Team.AI, "Xar Dart"),        18,  5);
        PlaceShip(new Ship(ShipClass.Frigate,    Team.AI, "Xar Sliver"),      18, 15);

        // Face ships toward center
        foreach (var s in Grid.GetShips(Team.Player)) { s.Facing = ShipFacing.E; s.ResetForNewTurn(); }
        foreach (var s in Grid.GetShips(Team.AI))     { s.Facing = ShipFacing.W; s.ResetForNewTurn(); }
    }

    private void PlaceShip(Ship ship, int x, int y)
    {
        Grid.PlaceShip(ship, new SFML.System.Vector2i(x, y));
    }
}
