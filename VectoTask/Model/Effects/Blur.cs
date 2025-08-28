using VectoTask.Service;

namespace VectoTask.Model.Effects;

public class Blur : Effect
{
    public Blur(string name, object[] parameters) : base(name, parameters)
    {
    }

    public override byte[] Apply(byte[] bytes)
    {
        if (int.TryParse(Parameters[0].ToString(), out var pixels))
        {
            var service = new ExternalLibraryService();
            bytes = service.Blur(bytes, pixels);
        }
        return bytes;
    }
}