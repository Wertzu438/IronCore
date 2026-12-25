using MCR_Engine.Core;
using MCR_Engine.TextureSystem;

namespace MCR_Engine.ObjectSystem.BaseObjectTypes;

public class NonSolidObject : GameObject
{
    public NonSolidObject(int x, int y, int layer, Texture texture, bool visible = true) : base(x, y, texture, layer, false)
    {
        ChangeVisibility(visible);
    }
    public override GameObject? Clone(ObjectSystem.Objects objects) => new NonSolidObject(X, Y, Layer, Texture, Visible);
}