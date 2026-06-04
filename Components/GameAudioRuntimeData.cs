using Sackrany.ConfigSystem;
using Sackrany.ConfigSystem.SackranyConfig;
using Sackrany.GameAudio.SackranyAudio.Configurations;
using Sackrany.Utils;
using Sackrany.Utils.SackranyUtils;

using UnityEngine;
using UnityEngine.Audio;

namespace Sackrany.GameAudio.SackranyAudio.Components
{
    public class GameAudioRuntimeData : AManager<GameAudioRuntimeData>
    {
        public AudioMixer Mixer { get; private set; }

        AudioMixerGroup _master;
        AudioMixerGroup _game;
        AudioMixerGroup _music;
        AudioMixerGroup _ui;

        protected override void OnInitialize()
        {
            var meta = ConfigGet<GameAudioMetadataConfig>.Value;

            Mixer = Resources.Load<AudioMixer>(meta.MixerResourcePath);
            if (Mixer == null)
            {
                Debug.LogWarning(
                    $"[GameAudio] AudioMixer не найден в Resources/{meta.MixerResourcePath}. " +
                    "Звук будет играть без микшера. Положи .mixer в папку Resources или поправь MixerResourcePath.");
                return;
            }

            _master = FindGroup(meta.MasterGroup);
            _game   = FindGroup(meta.GameGroup);
            _music  = FindGroup(meta.MusicGroup);
            _ui     = FindGroup(meta.UIGroup);
        }

        AudioMixerGroup FindGroup(string groupName)
        {
            var groups = Mixer.FindMatchingGroups(groupName);
            return groups != null && groups.Length > 0 ? groups[0] : null;
        }

        public static AudioMixerGroup GetMixerGroup(AudioManager.AudioGroup group = default)
            => group switch
            {
                AudioManager.AudioGroup.Game  => Instance._game,
                AudioManager.AudioGroup.Music => Instance._music,
                AudioManager.AudioGroup.UI    => Instance._ui,
                _ => Instance._master
            };
    }
}
