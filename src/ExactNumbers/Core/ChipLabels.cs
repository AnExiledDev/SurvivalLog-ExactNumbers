using System;
using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Kit;

namespace ExactNumbers.Core;

/// <summary>The page's chip classes: a stat going up, a stat going down, or a change to a stat's maximum.</summary>
public enum ChipKind
{
    Gain,
    Cost,
    Cap,
}

/// <summary>
/// What one chip should say. Vanilla is what the page drew there, so the page script can check it is looking at the
/// chip this label was made for. Shown is the replacement, or null to leave the chip as it is (caps already show their
/// number). Title is the chip's hover text, or null for none.
/// </summary>
public sealed record ChipLabel(ChipKind Kind, string Vanilla, string? Shown, string? Title);

public static class ChipLabels
{
    /// <summary>
    /// Put in front of every number made from the game's preview line. The preview is designer text, not what the action
    /// applies, so a number made from it is an estimate and is never shown as if it were exact.
    /// </summary>
    public const string EstimateMark = "~";

    /// <summary>A pet's Intimacy moves by as little as a few hundredths (Config_Pet: curve 0.1 times tier rate 0.6).</summary>
    public const int IntimacyDecimals = 2;

    /// <param name="site">The furniture function the chips belong to, when known.</param>
    /// <param name="measured">What was measured; a chip with a usable measurement shows it instead of the estimate.</param>
    /// <param name="isChinese">Whether the game is in Simplified Chinese; the chip's words and hover text follow it.</param>
    /// <param name="intimacy">What the pet's next petting or play adds to Intimacy, as the game works it out; null when unknown.</param>
    /// <returns>One label per chip the page draws for this preview, in page order; null when the preview cannot be matched.</returns>
    public static IReadOnlyList<ChipLabel>? For(
        string? raw,
        Modifiers modifiers,
        MeasureSite? site = null,
        MeasureStore? measured = null,
        bool isChinese = false,
        float? intimacy = null)
    {
        var parts = PreviewText.Parse(raw);

        return parts?.Select(part => Label(part, modifiers, RecordFor(part, site, measured), isChinese, intimacy)).ToList();
    }

    public static string KindName(ChipKind kind) => kind switch
    {
        ChipKind.Gain => "gain",
        ChipKind.Cost => "cost",
        ChipKind.Cap => "cap",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "unknown chip kind"),
    };

    /// <summary>The text that says, in the hover, how many uses a measured number comes from.</summary>
    public static string MeasuredTitle(MeasureRecord record, bool isChinese) =>
        (record.Kind == MeasureKind.PerHour ? Texts.MeasuredPerHour : Texts.MeasuredPerUse).Say(isChinese, record.Count);

    private static MeasureRecord? RecordFor(PreviewPart part, MeasureSite? site, MeasureStore? measured)
    {
        if (part.IsCap || site is not { IsKnown: true } known || measured == null) return null;

        return measured.Find(new MeasureKey(known, part.Stat));
    }

    private static ChipLabel Label(PreviewPart part, Modifiers modifiers, MeasureRecord? record, bool isChinese, float? intimacy)
    {
        var gameText = PreviewText.VanillaText(part);

        if (part.IsCap) return new ChipLabel(ChipKind.Cap, gameText, null, null);

        var kind = part.IsGain ? ChipKind.Gain : ChipKind.Cost;

        if (part.Stat == Stat.Intimacy) return Intimacy(kind, gameText, part, intimacy);

        var ratio = modifiers.RatioFor(part.Stat, part.IsGain);

        if (record != null && IsShowable(record, part)) return Measured(kind, gameText, record, ratio, isChinese);

        var estimate = Estimate(kind, gameText, part, ratio, isChinese);

        return record is { IsFillTo: true } ? estimate with { Title = Sentences(isChinese, estimate.Title, Texts.FillToNote.Pick(isChinese)) } : estimate;
    }

    /// <summary>
    /// The game draws Intimacy as a bare + since a pet gets a fraction of a point at a time (SelectMenu.html:511-513), and
    /// the preview always says 1 (PetManager.PreviewAttrIntimacy). The real amount is the one the game works out for the
    /// menu (PetManager.PreviewActiveIntimacy, called from FillInteractPreview), which is exactly what AddActiveIntimacy
    /// then adds, so it is shown without the estimate mark. Without it the chip stays as the game drew it.
    /// </summary>
    private static ChipLabel Intimacy(ChipKind kind, string gameText, PreviewPart part, float? intimacy) =>
        part.IsGain && intimacy is { } gain && gain > 0
            ? new ChipLabel(kind, gameText, AmountText.Format(gain, IntimacyDecimals), null)
            : new ChipLabel(kind, gameText, null, null);

    /// <summary>
    /// A fill-to function has no single amount, so it keeps the estimate. So does a measurement whose direction disagrees
    /// with the chip's: the page drew that chip as a gain or a cost, and the number in it must not say the opposite.
    /// </summary>
    private static bool IsShowable(MeasureRecord record, PreviewPart part) =>
        !record.IsFillTo && Math.Sign(record.Low) == Math.Sign(part.Amount) && Math.Sign(record.High) == Math.Sign(part.Amount);

    private static ChipLabel Estimate(ChipKind kind, string gameText, PreviewPart part, float? ratio, bool isChinese)
    {
        var listed = AmountText.Format(part.Amount);
        var estimateTitle = Texts.EstimateTitle.Pick(isChinese);

        if (ratio is not { } known) return new ChipLabel(kind, gameText, EstimateMark + listed, estimateTitle);

        var scaled = AmountText.Format(CostRatio.Apply(known, part.Amount));
        var title = scaled == listed ? estimateTitle : Sentences(isChinese, estimateTitle, Texts.ListedBeforeModifiers.Say(isChinese, listed));

        return new ChipLabel(kind, gameText, EstimateMark + scaled, title);
    }

    /// <summary>
    /// A measured number is exact, so it carries no estimate mark. It is stored before the character's ratio and scaled by
    /// the ratio the character has now, the way the game scales every change it makes.
    /// </summary>
    private static ChipLabel Measured(ChipKind kind, string gameText, MeasureRecord record, float? ratio, bool isChinese)
    {
        var unscaled = PerKind(record, Amounts(record, 0f, isChinese), isChinese);
        var shown = ratio is { } known ? PerKind(record, Amounts(record, known, isChinese), isChinese) : unscaled;
        var title = shown == unscaled ? MeasuredTitle(record, isChinese) : Sentences(isChinese, MeasuredTitle(record, isChinese), Texts.BeforeModifiers.Say(isChinese, unscaled));

        return new ChipLabel(kind, gameText, shown, title);
    }

    /// <summary>One number for a fixed amount; "smaller to larger" for an amount that varied between uses.</summary>
    private static string Amounts(MeasureRecord record, float ratio, bool isChinese)
    {
        if (!record.Varies) return AmountText.Format(CostRatio.Apply(ratio, (record.Low + record.High) / 2));

        var low = CostRatio.Apply(ratio, record.Low);
        var high = CostRatio.Apply(ratio, record.High);
        var (near, far) = Math.Abs(low) <= Math.Abs(high) ? (low, high) : (high, low);

        return Texts.Range.Say(isChinese, AmountText.Format(near), AmountText.Format(far));
    }

    /// <summary>A per-hour amount says so; a total for one use stands alone.</summary>
    private static string PerKind(MeasureRecord record, string amounts, bool isChinese) =>
        record.Kind == MeasureKind.PerHour ? Texts.PerHour.Say(isChinese, amounts) : amounts;

    private static string Sentences(bool isChinese, params string?[] sentences) => JoinTexts.Sentences(isChinese, sentences.Select(sentence => sentence ?? ""));
}
