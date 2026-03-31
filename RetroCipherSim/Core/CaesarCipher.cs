namespace RetroCipherSim.Core
{
    public class CaesarCipher : ICipher
    {
        private readonly int _key;
        public CaesarCipher(int key) => _key = key;

        public string Encode(string text) => Shift(text, _key);
        public string Decode(string text) => Shift(text, -_key);

        private static string Shift(string input, int key)
        {
            char[] buffer = input.ToUpper().ToCharArray();
            for (int i = 0; i < buffer.Length; i++)
            {
                char c = buffer[i];
                if (char.IsLetter(c))
                {
                    int offset = ((c - 'A') + key) % 26;
                    if (offset < 0) offset += 26;
                    buffer[i] = (char)('A' + offset);
                }
            }
            return new string(buffer);
        }
    }
}
