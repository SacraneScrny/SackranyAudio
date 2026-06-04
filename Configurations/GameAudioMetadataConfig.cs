using System;

using Sackrany.ConfigSystem;
using Sackrany.ConfigSystem.SackranyConfig;

namespace Sackrany.GameAudio.SackranyAudio.Configurations
{
    [Serializable]
    public class GameAudioMetadataConfig : IConfig
    {
        public float MinDb = -80;
        public float MaxDb = 20;
        public float DbOffset = -20;

        // Имена exposed-параметров микшера (для Mixer.SetFloat)
        public string MasterVolume = "MasterVolume";
        public string GameVolume = "GameVolume";
        public string MusicVolume = "MusicVolume";
        public string UIVolume = "UIVolume";

        // Путь к AudioMixer внутри Resources/ (загрузка без системной сцены)
        public string MixerResourcePath = "Audio/SackranyMixer";

        // Имена групп микшера (для FindMatchingGroups)
        public string MasterGroup = "Master";
        public string GameGroup = "Game";
        public string MusicGroup = "Music";
        public string UIGroup = "UI";
    }
}