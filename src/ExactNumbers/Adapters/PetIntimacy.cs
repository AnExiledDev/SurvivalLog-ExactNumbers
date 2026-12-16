using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate.Battle.Logic;

namespace ExactNumbers.Adapters;

/// <summary>
/// Reads what the pet's next petting or play adds to Intimacy. PetManager.FillInteractPreview asks
/// PetManager.PreviewActiveIntimacy the same thing when it puts the Intimacy part in a menu button, and
/// AddActiveIntimacy adds that amount. It only reads.
/// </summary>
internal sealed class PetIntimacy
{
    private readonly Action<string> _log;
    private bool _hasReportedFailure;

    public PetIntimacy(Action<string> log)
    {
        _log = log;
    }

    /// <returns>Null when there is no world or pet, the pet would gain nothing, or the read failed.</returns>
    public float? Read()
    {
        try
        {
            var gain = GameSingleton.Existing<BattleLogicWorld>()?._PetManager?.PreviewActiveIntimacy();

            return gain > 0 ? gain : null;
        }
        catch (Exception ex)
        {
            if (!_hasReportedFailure) _log("could not read the pet's Intimacy gain, its chip keeps the game's + mark (reported once): " + ex);

            _hasReportedFailure = true;

            return null;
        }
    }
}
