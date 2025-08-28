using VectoTask.Service;

namespace VectoTask.Model.Effects;

public class Skew : Effect
{
    public Skew(string name, object[] parameters) : base(name, parameters)
    {
    }

    public override byte[] Apply(byte[] bytes)
    {
        if (int.TryParse(Parameters[0].ToString(), out var degrees)){
            
            var service = new ExternalLibraryService();
            bytes = service.Skew(bytes, degrees);
        }
        return bytes;
        
    }
}