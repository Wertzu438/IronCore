using JumpOn.Core;
using MCR_Engine.Core;
using MCR_Engine.InputSystem;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;

namespace JumpOn.Entities.LivingEntities;

public class Player : LivingEntity
{
    public enum PlayerAction
    {
        StandRight, StandLeft, Hang, Climb, WalkLeft, WalkRight
    }
    public const double MaxHealth = 5;
    private const string StandingTextureName = "playerStand";
    private static readonly string[] WalkingTextureName = ["playerWalk_1", "playerWalk_2"];
    private static readonly string[] ClimbingTextureName = ["playerLadder_1", "playerLadder_2"];
    private static readonly string[] HangingTextureName = ["playerBar_1", "playerBar_2"];
    private readonly Key[] _movementKeys;
    private (int LastCoordinateChanged, int Index) _textureInfo;
    private PlayerAction _action;
    private PlayerData _data;
    public Player(int x, int y, TextureManager textures, Input input, Clock clock) : base(x, y, 5, clock, new Texture("playerStand", textures))
    {
        _movementKeys = [input.Get("A"), input.Get("D"), input.Get("Space"), input.Get("W"), input.Get("S")];
        _action = PlayerAction.StandRight;
        _textureInfo = (0, 0);
        _data = new PlayerData();
    }
    public PlayerData GameData => _data;
    protected override double WalkingSpeed => 40;
    protected override double ClimbingSpeed => 20;
    protected override double HangingSpeed => 20;
    protected override bool IsInteractingWithInteractable => (_action is PlayerAction.Climb or PlayerAction.Hang);
    public override void TickUpdate()
    {
        if (!Alive)
        {
            Texture.ChangeTexture("deadEntity");
            StopMovingX(); StopMovingY();
            PauseGravity = false;
            return;
        }
        PauseGravity = IsInteractingWithInteractable;
        if (GetFallDamage(out double fallDamage))
            Damage(fallDamage, true, true);
        _action = GetAction(GetDirection());
        if (Jump())
            SetNewVelocity(Direction.Up, 100);
        (string name, bool mirror) = GetNewTextureInfo();
        Texture.ChangeTexture(name, mirror: mirror);
        if (!OnScene(Direction.Right)) 
            SetBackInScene();
        base.TickUpdate();
    }
    public override bool Damage(double damage, bool critical, bool flash)
    {
        if (!base.Damage(damage, critical, flash))
            return false;
        _data.AddTakenDamage(damage);
        return true;
    }
    public override void Heal(double heal)
    {
        base.Heal(heal);
        if (heal >= 100)
            return;
        _data.AddHealedDamage(heal);
    }
    public void SetLastFloorY(int y) => LastFloorY = y;
    protected override bool GetFallDamage(out double fallDamage)
    {
        if (!base.GetFallDamage(out fallDamage))
            return false;
        _data.AddTakenFallDamage(fallDamage);
        return true;
    }
    public override GameObject? Clone(Objects objects) => null;
    public void AddRespawn() => _data.AddRespawn();
    private Direction GetDirection()
    {
        if (_movementKeys[0].Pressed)
            return Direction.Left;
        if (_movementKeys[1].Pressed)
            return Direction.Right;
        if (_movementKeys[3].Pressed)
            return Direction.Up;
        if (_movementKeys[4].Pressed)
            return Direction.Down;
        return Direction.None;
    }
    private PlayerAction GetAction(Direction direction)
    {
        PlayerAction action;
        if (Hang(direction))
        {
            action = PlayerAction.Hang;
        }
        else if (Climb(direction))
        {
            action = PlayerAction.Climb;
        }
        else if (Walk(direction))
        {
            action = direction is Direction.Left ? PlayerAction.WalkLeft : PlayerAction.WalkRight;
        }
        else if ((_action is PlayerAction.WalkLeft or PlayerAction.WalkRight && !Move) || (_action is PlayerAction.Hang or PlayerAction.Climb))
        {
            action = (_action is PlayerAction.WalkLeft ? PlayerAction.StandLeft : PlayerAction.StandRight);
        }
        else return _action;
        return action;
    }
    private (string Name, bool mirror) GetNewTextureInfo()
    {
        if (_action is PlayerAction.StandLeft)
            return (StandingTextureName, false);
        if (_action is PlayerAction.StandRight)
            return (StandingTextureName, true);
        if (_action is PlayerAction.WalkLeft)
            return (WalkingTextureName[SetTextureIndex(WalkingTextureName.Length, X)], false);
        if (_action is PlayerAction.WalkRight)
            return (WalkingTextureName[SetTextureIndex(WalkingTextureName.Length, X)], true);
        if (_action is PlayerAction.Climb)
            return (ClimbingTextureName[SetTextureIndex(ClimbingTextureName.Length, Y)], false);
        if (_action is PlayerAction.Hang)
            return (HangingTextureName[SetTextureIndex(HangingTextureName.Length, X)], false);
        throw new NotImplementedException();
    }
    private void SetBackInScene()
    {
        if (X < 0)
        {
            X = 0;
        }
        else X -= 2;
        StopMovingX();
    }
    private int SetTextureIndex(int textureCount, int coordinate)
    {
        if (!ChangeTexture(coordinate))
            return _textureInfo.Index;
        return _textureInfo.Index = (_textureInfo.Index + 1 >= textureCount ? 0 : _textureInfo.Index + 1);
    }
    private bool ChangeTexture(int coordinate)
    {
        if (coordinate % 5 != 0 || _textureInfo.LastCoordinateChanged == coordinate)
            return false;
        _textureInfo.LastCoordinateChanged = coordinate;
        return true;
    }
    private bool Jump() => (Input.IsOnePressed([_movementKeys[2]]) && IsFloorBeneath()) && !IsInteractingWithInteractable && VelocityY >= 0;
}