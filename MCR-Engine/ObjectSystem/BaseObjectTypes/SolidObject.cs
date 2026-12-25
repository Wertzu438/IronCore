using MCR_Engine.Core;
using MCR_Engine.TextureSystem;

namespace MCR_Engine.ObjectSystem.BaseObjectTypes;

public class SolidObject : GameObject
{
    public SolidObject(int x, int y, int layer, Texture texture, bool visible = true) : base(x, y, texture, layer, true)
    {
        ChangeVisibility(visible);
    }
    public override GameObject? Clone(ObjectSystem.Objects objects) => new SolidObject(X, Y, Layer, Texture, Visible);
}