public class ReverseCaesarCipher
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string ReverseAlphabet = "ZYXWVUTSRQPONMLKJIHGFEDCBA";

    public string Encode(string input)
    {
        return Transform(input);
    }

    public string Decode(string input)
    {
        return Transform(input);
    }

    private string Transform(string input)
    {
        char TransformChar(char c)
        {
            if (char.IsLetter(c))
            {
                bool lower = char.IsLower(c);
                char upper = char.ToUpper(c);

                int index = Alphabet.IndexOf(upper);
                if (index >= 0)
                {
                    char mapped = ReverseAlphabet[index];
                    return lower ? char.ToLower(mapped) : mapped;
                }
            }
            return c;
        }

        return new string(input.Select(TransformChar).ToArray());
    }
}
