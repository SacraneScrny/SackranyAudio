using SackranyAudio.Components;

namespace SackranyAudio.Preset
{
    public static class AudioPresetExtensions
    {
        public static RuntimeAudioComponent Prepare(this AudioPreset preset)
        {
            return preset.Clip.Prepare().Setup(preset.Data);
        }
    }
}