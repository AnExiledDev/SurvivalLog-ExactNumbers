using System.Reflection;
using ExactNumbers.Core;
using ExiledToolkit.Kit;
using Xunit;

namespace ExactNumbers.Tests;

/// <summary>Every word the mod puts on screen exists in both of the game's languages and follows the game's choice.</summary>
public class TextsTests
{
    [Fact]
    public void Every_line_has_both_languages_and_matching_slots()
    {
        var problems = TextsCheck.Problems(new[] { typeof(Texts) });

        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    [Fact]
    public void Every_line_is_plain_text_in_english_and_chinese_in_chinese()
    {
        var phrases = typeof(Texts).GetFields(BindingFlags.Public | BindingFlags.Static)
            .SelectMany(field => field.GetValue(null) switch
            {
                Phrase phrase => new[] { phrase },
                Counted counted => new[] { counted.One, counted.Many },
                _ => Array.Empty<Phrase>(),
            })
            .ToList();

        Assert.NotEmpty(phrases);
        Assert.All(phrases, phrase =>
        {
            Assert.Matches("^[ -~]+$", phrase.En);
            Assert.Matches(@"\p{IsCJKUnifiedIdeographs}", phrase.Zh);
        });
    }

    [Fact]
    public void A_count_reads_right_in_either_language()
    {
        Assert.Equal("Measured over 1 use, shown as the total for one use.", Texts.MeasuredPerUse.Say(false, 1));
        Assert.Equal("Measured over 1,200 uses, shown per in-game hour.", Texts.MeasuredPerHour.Say(false, 1200));
        Assert.Equal("根据 3 次使用实测，为每次使用的总量。", Texts.MeasuredPerUse.Say(true, 3));
    }
}
