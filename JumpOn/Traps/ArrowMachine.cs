using JumpOn.Core;
using JumpOn.Entities;
using JumpOn.Entities.LivingEntities;
using JumpOn.Entities.OtherEntities;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;
using SolidObject = MCR_Engine.ObjectSystem.BaseObjectTypes.SolidObject;

namespace JumpOn.Traps;

public class ArrowMachine : Trap
{
    private const double EntityDamage = 1.9, ArrowSpeed = 30;
    private const string TextureName = "arrowDevice";
    private readonly Clock _clock;
    private readonly List<Arrow> _arrows;
    private readonly Direction _direction;
    private readonly double _arrowOffset;
    private int _lastMsShot;
    public ArrowMachine(int x, int y, Direction direction, double arrowOffset, TextureManager textures, Clock clock) : 
        base(x, y, GetTexture(textures, direction), true)
    {
        _direction = direction;
        _arrowOffset = arrowOffset;
        _clock = clock;
        _lastMsShot = 0;
        _arrows = [];
    }
    protected override double Damage => EntityDamage;
    private int ArrowStartX => (ShootRight ? X + Width : X - Width);
    private int ArrowStartY => Y;
    private bool ShootRight => _direction is Direction.Right;
    public override GameObject? Clone(Objects objects) => new ArrowMachine(X, Y, _direction, _arrowOffset, Texture.Manager, _clock);
    public override void TickUpdate()
    {
        foreach (Arrow arrow in _arrows)
        {
            if (arrow.Visible && arrow.OnScene() && arrow.GetDistanceToNextObject(_direction, false, [typeof(SolidObject), typeof(DecorationObject), typeof(Box), typeof(Scene)]) > 0)
                continue;
            arrow.StopMovingX(); arrow.StopMovingY();
            arrow.ChangeVisibility(false);
        }
        if (_lastMsShot < _clock.PassedMilliSeconds - _arrowOffset)
        {
            _lastMsShot = _clock.PassedMilliSeconds;
            ShootArrow();
        }
        base.TickUpdate();
    }
    protected override bool IsSomeoneInTrap(out Entity? entity)
    {
        foreach (Arrow arrow in _arrows)
        {
            if (!arrow.Visible || !arrow.IsExactCollision(out GameObject? sprite, [typeof(Player)]))
                continue;
            arrow.ChangeVisibility(false);
            entity = sprite as Entity;
            return true;
        }
        entity = null;
        return false;
    }
    private void ShootArrow()
    {
        for (int i = 0; i < _arrows.Count; i++)
        {
            if (_arrows[i].Move)
                continue;
            _arrows[i].X = ArrowStartX; _arrows[i].Y = ArrowStartY;
            _arrows[i].ChangeVisibility(true);
            _arrows[i].SetNewVelocity(_direction, ArrowSpeed);
            return;
        }
        Arrow arrow = new Arrow(ArrowStartX, ArrowStartY, Texture.Manager, _direction);
        arrow.ChangeVisibility(true);
        arrow.SetNewVelocity(_direction, ArrowSpeed);
        _arrows.Add((Arrow)Objects.Add(arrow));
    }
    private static Texture GetTexture(TextureManager textures, Direction direction) => new Texture(TextureName, textures, mirror: direction == Direction.Left);
}