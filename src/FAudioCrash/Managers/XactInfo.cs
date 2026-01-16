using Microsoft.Xna.Framework.Audio;

namespace FAudioCrash.Managers;

public readonly struct XactInfo
{
    public XactInfo(AudioEngine engine, int id)
    {
        AudioEngine = engine;
        Id = id;
        WaveBanks = [];
        SoundBanks = [];
    }

    public readonly AudioEngine AudioEngine { get; }

    public readonly List<WaveBank> WaveBanks { get; }

    public readonly Dictionary<string, SoundBank> SoundBanks { get; }
    
    public readonly int Id { get; }
}
