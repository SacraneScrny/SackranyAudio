using System;

using Sackrany.ConfigSystem;
using Sackrany.ConfigSystem.SackranyConfig;

namespace SackranyAudio.Configurations
{
    [Serializable]
    public class GameAudioMetadataConfig : IConfig
    {
        public float MinDb = -80;
        public float MaxDb = 20;
        public float DbOffset = -20;
    }
}
