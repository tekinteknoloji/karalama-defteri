using System.Security.Cryptography;

namespace KaralamaDefteri;

public static class PasswordGenerator
{
    private static readonly string[] Sets = ["ABCDEFGHIJKLMNOPQRSTUVWXYZ", "abcdefghijklmnopqrstuvwxyz", "0123456789", "!@#$%&*+-_=?"];

    public static string Generate(int length, bool upper, bool lower, bool digits, bool symbols, bool excludeSimilar)
    {
        if (length is < 8 or > 64) throw new ArgumentOutOfRangeException(nameof(length));
        bool[] enabled = [upper, lower, digits, symbols];
        var sets = Sets.Where((_, i) => enabled[i])
            .Select(s => excludeSimilar ? new string(s.Where(c => !"0O1Il".Contains(c)).ToArray()) : s).ToArray();
        if (sets.Length == 0) throw new ArgumentException("En az bir karakter türü seçin.");
        var alphabet = string.Concat(sets);
        // Accept only complete samples so each valid password has equal probability.
        while (true)
        {
            var password = RandomNumberGenerator.GetString(alphabet, length);
            if (sets.All(set => password.Any(c => set.Contains(c)))) return password;
        }
    }
}
