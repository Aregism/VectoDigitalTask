using VectoTask.Service;

namespace VectoTask.Model.Effects;

public abstract class Effect
{
    public string Name { get; set; }
    public object[] Parameters { get; set; }

    public abstract byte[] Apply(byte[] bytes);

    protected Effect(string name, object[] parameters)
    {
        Name = name;
        Parameters = parameters;
        AddToGlobalEffects(this);
    }

    private void AddToGlobalEffects(Effect effect)
    {
        EffectsService.SaveEffect(effect);
    }
}