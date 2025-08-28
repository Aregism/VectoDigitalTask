using VectoTask.Service;

namespace VectoTask.Model.Effects;

public class Resize : Effect
{
    public Resize(string name, object[] parameters) : base(name, parameters)
    {
    }

    public override byte[] Apply(byte[] bytes)
    {
        if (int.TryParse(Parameters[0].ToString(), out var width ) 
            && int.TryParse(Parameters[1].ToString(), out var height))
        {
            var service = new ExternalLibraryService();
            bytes = service.Resize(bytes, width, height);
        }
        return bytes;
    }
}