using ExactNumbers.Core;
using Xunit;

namespace ExactNumbers.Tests;

public class ChipLabelsTests
{
    private const string Minus = "\u2212";

    private static Modifiers Ratios(params (Stat Stat, bool IsGain, float Ratio)[] ratios) =>
        new(ratios.ToDictionary(ratio => new RatioKey(ratio.Stat, ratio.IsGain), ratio => ratio.Ratio));

    [Fact]
    public void Without_modifiers_each_chip_shows_its_listed_number_marked_as_an_estimate()
    {
        var labels = ChipLabels.For("Satiety:-12;Morale:+4", Modifiers.None);

        Assert.Equal(new[]
        {
            new ChipLabel(ChipKind.Cost, Minus + Minus, "~" + Minus + "12", Texts.EstimateTitle.En),
            new ChipLabel(ChipKind.Gain, "+", "~+4", Texts.EstimateTitle.En),
        }, labels);
    }

    [Fact]
    public void A_number_made_from_the_preview_is_never_shown_without_the_estimate_mark()
    {
        var modifiers = Ratios((Stat.Satiety, false, 0.25f), (Stat.Stamina, false, 0f));

        var shown = ChipLabels.For("Satiety:-12;Stamina:-20;Morale:+4;MaxVitality:+10", modifiers)!.Where(label => label.Shown != null).ToList();

        Assert.Equal(3, shown.Count);
        Assert.All(shown, label => Assert.StartsWith(ChipLabels.EstimateMark, label.Shown));
        Assert.All(shown, label => Assert.StartsWith(Texts.EstimateTitle.En, label.Title));
    }

    [Fact]
    public void A_decrease_is_scaled_by_the_cost_ratio_and_keeps_its_listed_number_in_the_hover_text()
    {
        var modifiers = Ratios((Stat.Satiety, false, 0.25f), (Stat.Satiety, true, 1f));

        var label = Assert.Single(ChipLabels.For("Satiety:-12", modifiers)!);

        Assert.Equal(new ChipLabel(ChipKind.Cost, Minus + Minus, "~" + Minus + "15", Texts.EstimateTitle.En + " Before your modifiers, the game lists " + Minus + "12."), label);
    }

    [Fact]
    public void An_increase_is_scaled_by_the_gain_ratio()
    {
        var modifiers = Ratios((Stat.Morale, true, 0.5f), (Stat.Morale, false, 3f));

        var label = Assert.Single(ChipLabels.For("Morale:+4", modifiers)!);

        Assert.Equal("~+6", label.Shown);
        Assert.EndsWith("the game lists +4.", label.Title);
    }

    [Fact]
    public void A_ratio_of_one_stat_does_not_touch_another_stat()
    {
        var modifiers = Ratios((Stat.Stamina, false, 1f));

        var label = Assert.Single(ChipLabels.For("Satiety:-12", modifiers)!);

        Assert.Equal("~" + Minus + "12", label.Shown);
    }

    [Fact]
    public void A_zero_ratio_names_no_listed_number_because_nothing_changed()
    {
        var modifiers = Ratios((Stat.Satiety, false, 0f));

        var label = Assert.Single(ChipLabels.For("Satiety:-12", modifiers)!);

        Assert.Equal("~" + Minus + "12", label.Shown);
        Assert.Equal(Texts.EstimateTitle.En, label.Title);
    }

    [Fact]
    public void Cap_chips_are_left_as_the_page_draws_them()
    {
        var modifiers = Ratios((Stat.Vitality, true, 1f));

        var label = Assert.Single(ChipLabels.For("MaxVitality:+10", modifiers)!);

        Assert.Equal(new ChipLabel(ChipKind.Cap, "+10", null, null), label);
    }

    [Fact]
    public void A_preview_that_cannot_be_matched_gives_no_labels()
    {
        Assert.Null(ChipLabels.For("Satiety:-99999999999", Modifiers.None));
    }

    /// <summary>The preview always says Intimacy:+1; the real gain is the fraction the game works out for the menu.</summary>
    [Fact]
    public void An_intimacy_chip_shows_the_pets_real_gain_with_no_estimate_mark()
    {
        var labels = ChipLabels.For("Morale:+3;Intimacy:+1;Stamina:-5", Modifiers.None, intimacy: 0.36f)!;

        Assert.Equal(new ChipLabel(ChipKind.Gain, "+", "+0.36", null), labels[1]);
        Assert.Equal("~+3", labels[0].Shown);
        Assert.Equal("~" + Minus + "5", labels[2].Shown);
    }

    [Fact]
    public void An_intimacy_chip_with_no_reading_is_left_as_the_page_draws_it()
    {
        var label = ChipLabels.For("Morale:+3;Intimacy:+1", Modifiers.None)![1];

        Assert.Equal(new ChipLabel(ChipKind.Gain, "+", null, null), label);
    }

    /// <summary>The +1 in the preview is a stand in, so it is never shown as a number.</summary>
    [Fact]
    public void An_intimacy_chip_never_shows_the_previews_placeholder()
    {
        var label = ChipLabels.For("Intimacy:+1", Modifiers.None, intimacy: 0f)![0];

        Assert.Null(label.Shown);
    }
}
