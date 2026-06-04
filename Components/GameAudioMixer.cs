using UnityEngine;
using UnityEngine.Audio;

namespace SackranyAudio.Components
{
    public static class GameAudioMixer
    {
        const string ResourcePath = "Audio/SackranyMixer";

        public const string MasterVolume = "MasterVolume";
        public const string GameVolume = "GameVolume";
        public const string MusicVolume = "MusicVolume";
        public const string UIVolume = "UIVolume";

        const string MasterGroup = "Master";
        const string GameGroup = "Game";
        const string MusicGroup = "Music";
        const string UIGroup = "UI";

        static bool _loaded;
        static AudioMixer _mixer;
        static AudioMixerGroup _master;
        static AudioMixerGroup _game;
        static AudioMixerGroup _music;
        static AudioMixerGroup _ui;

        public static AudioMixer Mixer
        {
            get
            {
                EnsureLoaded();
                return _mixer;
            }
        }

        public static AudioMixerGroup GetMixerGroup(AudioManager.AudioGroup group = default)
        {
            EnsureLoaded();
            return group switch
            {
                AudioManager.AudioGroup.Game  => _game,
                AudioManager.AudioGroup.Music => _music,
                AudioManager.AudioGroup.UI    => _ui,
                _ => _master
            };
        }

        static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;

            _mixer = Resources.Load<AudioMixer>(ResourcePath);
            if (_mixer == null)
            {
                Debug.LogWarning(
                    $"[GameAudio] AudioMixer not found at Resources/{ResourcePath}. " +
                    "Audio will play without a mixer.");
                return;
            }

            _master = FindGroup(MasterGroup);
            _game   = FindGroup(GameGroup);
            _music  = FindGroup(MusicGroup);
            _ui     = FindGroup(UIGroup);
        }

        static AudioMixerGroup FindGroup(string groupName)
        {
            var groups = _mixer.FindMatchingGroups(groupName);
            return groups != null && groups.Length > 0 ? groups[0] : null;
        }
    }
}
