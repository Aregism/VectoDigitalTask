using VectoTask.Model.Effects;

namespace VectoTask.Model;

public class Image
{
    public byte[] Data { get; set; }
    public string ContentType { get; set; }

    public void ApplyEffects(List<Effect> effects)
    {
        foreach (var effect in effects)
        {
            switch (effect)
            {
                case Blur blur:
                    blur.Apply(Data);
                    break;

                case Resize resize:
                    resize.Apply(Data);
                    break;
                case Skew skew:
                    skew.Apply(Data);
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Unsupported effect type: {effect.GetType().Name}");
            }
        }
    }
}