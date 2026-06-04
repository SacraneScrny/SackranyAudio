# Sackrany.Audio

Воспроизведение звука через пул `AudioSource` с маршрутизацией в группы `AudioMixer`.

```csharp
clip.Forget();                                   // быстро проиграть и забыть
AudioManager.Play(clip, position, playData);     // с параметрами
clip.Prepare().Volume(0.5f).Group(AudioManager.AudioGroup.UI).Play();
```

**Настройка микшера (важно, системной сцены больше нет):**
`GameAudioRuntimeData` грузит `AudioMixer` из `Resources` по пути `MixerResourcePath`
из `GameAudioMetadataConfig` (по умолчанию `Audio/SackranyMixer`) и резолвит группы по
именам (`Master`/`Game`/`Music`/`UI`). Положи `.mixer` в любую папку `Resources/Audio/`
или поправь путь и имена групп в конфиге. Если миксер не найден — звук играет без него
(с предупреждением).

**Конфиги:** `GameAudioConfig` (громкости, динамический), `GameAudioMetadataConfig`
(имена параметров/групп, путь к микшеру).

**Зависимости:** `Sackrany.Utils`, `Sackrany.Config`. **Editor:** нет.
