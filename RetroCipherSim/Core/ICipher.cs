namespace RetroCipherSim.Core
{
    public interface ICipher
    {
        string Encode(string text);
        string Decode(string text);
    }
}
