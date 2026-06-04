# Sackrany.Audio

Воспроизведение звука через пул `AudioSource` с маршрутизацией в группы `AudioMixer`.

```csharp
clip.Forget();                                   // быстро проиграть и забыть
AudioManager.Play(clip, position, playData);     // с параметрами
clip.Prepare().Volume(0.5f).Group(AudioManager.AudioGroup.UI).Play();
```

**Микшер захардкожен:** `GameAudioMixer` лениво грузит единственный `SackranyMixer`
из `Resources/Audio/SackranyMixer`. Путь, имена групп (`Master`/`Game`/`Music`/`UI`)
и exposed-параметров (`MasterVolume`/…) зашиты в коде — настраивать нечего. Просто
положи `SackranyMixer.mixer` в `Resources/Audio/`. Если миксер не найден — звук играет
без него (с предупреждением).

**Конфиги:** `GameAudioConfig` (громкости, динамический), `GameAudioMetadataConfig`
(`MinDb`/`MaxDb`/`DbOffset` для перевода громкости в дБ).

**Зависимости:** `Sackrany.Config`. **Editor:** нет.
