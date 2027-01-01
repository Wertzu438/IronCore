using MCR_Engine.Core;
using MCR_Engine.TextureSystem;

namespace MCR_Engine.ObjectSystem.BaseObjectTypes;

public abstract class GravityObject : MovingObject
{
    private const double DefaultDeceleration = 90, DefaultGravity = 340, MaxGravity = 150;
    private double _beforeReductionVelocityX, _beforeReductionVelocityY;
    private double _objBeneathVelocityX, _objBeneathVelocityY;
    private MovingObject? _objectBeneath;
    protected GravityObject(int x, int y, int layer, Texture texture) : base(x, y, layer, texture, true)
    {
        _beforeReductionVelocityX = _beforeReductionVelocityY = 0;
        _objBeneathVelocityX = _objBeneathVelocityY = 0;
        _objectBeneath = null;   
    }
    protected virtual bool PauseGravity => false;
    private double CombinedVelocityX => _beforeReductionVelocityX + (_objectBeneath is null ? _objBeneathVelocityX : _objectBeneath.GetVelocity().X);
    private double CombinedVelocityY => _beforeReductionVelocityY + (_objectBeneath is null ? _objBeneathVelocityY : _objectBeneath.GetVelocity().Y);
    public override void TickUpdate()
    {
        if (!PauseGravity)
            HandleGravity();
        if (GetDistanceToNextObject(Direction.Down, false, [typeof(MovingObject)]) == 0)
        {
            _objectBeneath = GetNearestObject(Direction.Down, [typeof(MovingObject)]) as MovingObject;
            if (_objectBeneath is not null)
            {
                _objBeneathVelocityX = _objectBeneath.GetVelocity().X;
                _objBeneathVelocityY = _objectBeneath.GetVelocity().Y;
            }
        }
        else _objectBeneath = null;
        MoveAndCheckForCollision(CombinedVelocityX, CombinedVelocityY);
        _beforeReductionVelocityX = VelocityX; 
        _beforeReductionVelocityY = VelocityY;
        (_objBeneathVelocityX, _objBeneathVelocityY) = ApplyDeceleration(_objBeneathVelocityX, _objBeneathVelocityY);
        (VelocityX, VelocityY) = ApplyDeceleration(VelocityX, VelocityY);
    }
    public override (double X, double Y) GetVelocity() => (CombinedVelocityX, CombinedVelocityY);
    protected virtual bool IsFloorBeneath() => GetDistanceToNextObject(Direction.Down, true) is 0;
    private void HandleGravity()
    {
        if (IsFloorBeneath())
        {
            if (VelocityY > 0)
            {
                StopMovingY();
                _beforeReductionVelocityY = 0;
            }
            return;
        }
        AddVelocity(Direction.Down, DefaultGravity, MaxGravity);
    }
    private (double VelocityX, double VelocityY) ApplyDeceleration(double velocityX, double velocityY)
    {
        ArgumentNullException.ThrowIfNull(Objects);
        if (velocityY > 0)
            velocityY = Math.Max(velocityY - DefaultDeceleration * Objects.DeltaTime, 0);
        else if (velocityY < 0)
            velocityY = Math.Min(velocityY + DefaultDeceleration * Objects.DeltaTime, 0);

        bool inAir = !IsFloorBeneath();
        
        if (velocityX > 0)
            velocityX = Math.Max(velocityX - (inAir ? DefaultDeceleration / 3 : DefaultDeceleration) * Objects.DeltaTime, 0);
        else if (velocityX < 0)
            velocityX = Math.Min(velocityX + (inAir ? DefaultDeceleration / 3 : DefaultDeceleration) * Objects.DeltaTime, 0);
        return (velocityX, velocityY);
    }
}