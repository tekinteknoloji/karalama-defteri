using Xunit;

namespace KaralamaDefteri.Tests;

public class PasswordGeneratorTests
{
    [Fact]
    public void AllCombinationsRespectSelectedSets()
    {
        foreach (var n in new[]{8,20,64})
        for (int mask=1; mask<16; mask++)
        {
            bool Has(int bit) => (mask & bit) != 0;
            var value = PasswordGenerator.Generate(n, Has(1), Has(2), Has(4), Has(8), true);
            Assert.Equal(n, value.Length);
            Assert.Equal(Has(1), value.Any(char.IsUpper));
            Assert.Equal(Has(2), value.Any(char.IsLower));
            Assert.Equal(Has(4), value.Any(char.IsDigit));
            Assert.Equal(Has(8), value.Any(c => !char.IsLetterOrDigit(c)));
            Assert.DoesNotContain(value, c => "0O1Il".Contains(c));
        }
        Assert.Throws<ArgumentException>(() => PasswordGenerator.Generate(20,false,false,false,false,false));
        Assert.Throws<ArgumentOutOfRangeException>(() => PasswordGenerator.Generate(7,true,true,true,true,false));
    }
}
