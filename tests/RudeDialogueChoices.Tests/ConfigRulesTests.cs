using System.Collections.Generic;
using System.Linq;
using RudeDialogueChoices;
using Xunit;

public class ConfigRulesTests
{
    [Theory]
    [InlineData(-0.5, 0.0)]
    [InlineData(0.0, 0.0)]
    [InlineData(0.42, 0.42)]
    [InlineData(1.0, 1.0)]
    [InlineData(1.5, 1.0)]
    [InlineData(double.NaN, 0.0)]
    public void NormalizeClampsChanceToAsk(double input, double expected)
    {
        var config = new ModConfig { ChanceToAsk = input };
        config.Normalize();
        Assert.Equal(expected, config.ChanceToAsk);
    }

    [Fact]
    public void NormalizeFillsNullExclusionsAndRemovesDuplicateNames()
    {
        var config = new ModConfig { ExcludedNpcs = null! };
        config.Normalize();
        Assert.NotNull(config.ExcludedNpcs);
        Assert.Empty(config.ExcludedNpcs);
        Assert.True(ReplyRules.ShouldAsk(config, "Krobus", 0.0));

        config.ExcludedNpcs = new List<string> { " Krobus ", "krobus", "", "  ", "Leo", "LEO" };
        config.Normalize();
        Assert.Equal(new[] { "Krobus", "Leo" }, config.ExcludedNpcs);
        Assert.False(ReplyRules.ShouldAsk(config, "krobus", 0.0));
    }

    [Theory]
    [InlineData(null, new string[0])]
    [InlineData("", new string[0])]
    [InlineData("Krobus", new[] { "Krobus" })]
    [InlineData(" Krobus , Leo ,krobus ", new[] { "Krobus", "Leo" })]
    [InlineData(",,,", new string[0])]
    public void ParseSplitsTrimsAndDeduplicates(string? text, string[] expected)
    {
        Assert.Equal(expected, ConfigList.Parse(text));
    }

    [Fact]
    public void FormatRoundTripsThroughParse()
    {
        var names = new List<string> { "Krobus", "Leo" };
        string formatted = ConfigList.Format(names);
        Assert.Equal("Krobus, Leo", formatted);
        Assert.Equal(names, ConfigList.Parse(formatted));
        Assert.Equal("", ConfigList.Format(null));
    }
}
