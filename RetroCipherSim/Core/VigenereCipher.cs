namespace RetroCipherSim.Core
{
    public class VigenereCipher : ICipher
    {
        private readonly string _key;
        public VigenereCipher(string key) => _key = key.ToUpper();

        public string Encode(string text) => Process(text, true);
        public string Decode(string text) => Process(text, false);

        private string Process(string text, bool encode)
        {
            text = text.ToUpper();
            char[] output = new char[text.Length];
            int keyIndex = 0;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (char.IsLetter(c))
                {
                    int shift = _key[keyIndex] - 'A';
                    if (!encode) shift = -shift;

                    int pos = (c - 'A' + shift) % 26;
                    if (pos < 0) pos += 26;

                    output[i] = (char)('A' + pos);
                    keyIndex = (keyIndex + 1) % _key.Length;
                }
                else
                {
                    output[i] = c;
                }
            }
            return new string(output);
        }
    }
}
