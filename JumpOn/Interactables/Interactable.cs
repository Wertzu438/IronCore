using JumpOn.Entities;
using JumpOn.Entities.LivingEntities;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Interactables;

public abstract class Interactable : NonSolidObject
{
    private readonly bool _ignoreHalfCoverage;
    public Interactable(int x, int y, Texture texture, bool ignoreHalfCoverage) : base(x, y, 0, texture)
    {
        _ignoreHalfCoverage = ignoreHalfCoverage;
    }
    public virtual bool IsLivingEntityInteracting(LivingEntity entity) => _ignoreHalfCoverage || EntityCoveringHalf(entity);
    private bool EntityCoveringHalf(LivingEntity entity)
    {
        int overlap =
            Math.Min(entity.X + entity.Width, X + Width) -
            Math.Max(entity.X, X);
        return overlap >= entity.Width / 1.9;
    }
}