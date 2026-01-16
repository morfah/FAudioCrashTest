using FAudioCrash.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Serilog;

namespace FAudioCrash.Managers
{
    public sealed class AudioManager : IDisposable
    {
        private readonly ContentManager _contentManager;
        private bool _disposed;

        public AudioManager(ContentManager contentManager)
        {
            _contentManager = contentManager;
            Xacts = [];
        }

        public AudioManager LoadXact(string xactFile, string[] waveBankFiles, string[] soundBankFiles, TimeSpan lookAHead, int id)
        {
            var xactInfo = new XactInfo(new AudioEngine(xactFile, lookAHead, null), id);
            foreach (var waveBank in waveBankFiles)
            {
                xactInfo.WaveBanks.Add(new WaveBank(xactInfo.AudioEngine, waveBank));
            }

            foreach (var soundBank in soundBankFiles)
            {
                xactInfo.SoundBanks.Add(soundBank, new SoundBank(xactInfo.AudioEngine, soundBank));
            }

            Xacts.Add(xactFile, xactInfo);
            
            Log.Logger.Information("Loading XACT file {XactFile}.", xactFile);
            return this;
        }

        public Dictionary<string, XactInfo> Xacts { get; }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                foreach (var xact in Xacts)
                {
                    xact.Value.AudioEngine.Dispose();
                    foreach (var waveBank in xact.Value.WaveBanks)
                    {
                        waveBank.Dispose();
                    }
                    foreach (var soundBank in xact.Value.SoundBanks)
                    {
                        soundBank.Value.Dispose();
                    }
                }
            }

            _contentManager.Dispose();
            _disposed = true;
        }

        public void Update(GameTime gameTime, GameState gameState)
        {
            foreach (var xact in Xacts)
            {
                xact.Value.AudioEngine.Update();
            }
        }
    }
}
