using System;

using UnityEngine;

namespace SackranyAudio.Preset
{
    [Serializable]
    public struct AudioPreset
    {
        public AudioClip Clip;
        public AudioManager.PlayData Data;
    }
}