using JumpOn.Entities;
using JumpOn.Entities.LivingEntities;
using JumpOn.Entities.OtherEntities;
using JumpOn.Interactables;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;
using SolidObject = MCR_Engine.ObjectSystem.BaseObjectTypes.SolidObject;

namespace JumpOn.Traps;

public class LaserDevice : Trap
{
    private const double EntityDamage = 3;
    private const string LaserDeviceTextureName = "laserDevice", RayTextureName = "laserPart";
    private readonly Ray _ray;
    private readonly Clock _clock;
    private readonly int _onMs, _offMs;
    private int _lastMsChanged;
    public LaserDevice(int x, int y, int onMs, int offMs, Textures textures, Clock clock) : base(x, y, CreateTexture(textures), false)
    {
        _ray = new Ray(RayX, RayY, textures, 1);
        _clock = clock;
        _onMs = onMs;
        _offMs = offMs;
        _lastMsChanged = clock.PassedMilliSeconds + 2;
    }
    protected override double Damage => EntityDamage;
    private int RayX => X + (Width / 2);
    private int RayY => Y + Height;
    private int RayHeight => GetDistanceToNextObject(Direction.Down, false, [typeof(SolidObject), typeof(Ladder), typeof(Box), typeof(Scene)]);
    public override GameObject? Clone(Objects objects) => new LaserDevice(X, Y, _onMs, _offMs, Texture.Manager, _clock);
    public override void TickUpdate()
    {
        ArgumentNullException.ThrowIfNull(Objects);
        if (!Objects.Contains(_ray))
            Objects.Add(_ray);
        _ray.UpdateTexture(RayHeight);
        if (_lastMsChanged < _clock.PassedMilliSeconds - GetTime())
        {
            _lastMsChanged = _clock.PassedMilliSeconds;
            _ray.ChangeVisibility();
        }
        base.TickUpdate();
    }
    protected override bool IsSomeoneInTrap(out Entity? entity)
    {
        entity = null;
        if (_ray.Visible && _ray.IsExactCollision(out GameObject? sprite, [typeof(Player)]))
            entity = sprite as Entity;
        else return false;
        return true;
    }
    private int GetTime() => _ray.Visible ? _onMs : _offMs;
    private static Texture CreateTexture(Textures textures) => new Texture(LaserDeviceTextureName, textures); 
}