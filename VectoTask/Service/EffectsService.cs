using VectoTask.Model.Effects;

namespace VectoTask.Service;

// DB imitation
public class EffectsService
{
    private static HashSet<Effect> ALL_EFFECTS = new();

    public static void SaveEffect(Effect effect)
    {
        ALL_EFFECTS.Add(effect);
    }
    
    public static void DeleteEffect(string name)
    {
        ALL_EFFECTS.RemoveWhere(e => e.Name.Equals(name));
    }
    
    public static HashSet<Effect> GetAllEffects()
    {
        return ALL_EFFECTS;
    }
}