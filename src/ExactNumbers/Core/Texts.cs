using ExiledToolkit.Kit;

namespace ExactNumbers.Core;

/// <summary>
/// Every text the mod puts on screen: the numbers in a chip and the chip's hover text. A hover text is whole sentences,
/// joined with JoinTexts, which puts a space between them in English and none in Chinese. Log lines stay English, so a
/// bug report reads the same whatever the player's language.
/// </summary>
public static class Texts
{
    /// <summary>An amount that varied between uses: {0} is the one nearer zero, {1} the other.</summary>
    public static readonly Phrase Range = new("{0} to {1}", "{0} 至 {1}");

    public static readonly Phrase PerHour = new("{0}/h", "{0}/小时");

    public static readonly Phrase EstimateTitle = new(
        "~ means this is the game's estimate.",
        "~ 表示这是游戏的预估值。");

    public static readonly Phrase FillToNote = new(
        "This action tops the stat up to a set level, so how much it adds depends on where the stat starts.",
        "此动作会把该属性补到一定数值，实际增加多少取决于开始时的数值。");

    public static readonly Phrase ListedBeforeModifiers = new("Before your modifiers, the game lists {0}.", "计入角色倍率前，游戏列出的是 {0}。");

    public static readonly Counted MeasuredPerHour = new(
        new("Measured over {0} use, shown per in-game hour.", "根据 {0} 次使用实测，按游戏内每小时计算。"),
        new("Measured over {0} uses, shown per in-game hour.", "根据 {0} 次使用实测，按游戏内每小时计算。"));

    public static readonly Counted MeasuredPerUse = new(
        new("Measured over {0} use, shown as the total for one use.", "根据 {0} 次使用实测，为每次使用的总量。"),
        new("Measured over {0} uses, shown as the total for one use.", "根据 {0} 次使用实测，为每次使用的总量。"));

    public static readonly Phrase BeforeModifiers = new("Before your modifiers, it is {0}.", "计入角色倍率前为 {0}。");
}
