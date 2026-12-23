# Sounds

The six sound effects live in `Assets/Resources/Sounds`, not here, and that is deliberate.

The game loads audio by path at runtime (`Resources.Load<AudioClip>("Sounds/reel_stop")` in
`Audio/AudioManager.cs`), which is how it stays free of serialized GUID references to the
audio files - the same reason the art is loaded from `Resources/Art`. Anything loaded that
way has to sit under a `Resources` folder.

This folder exists so the project structure matches the one the assignment asks for, and so
nobody has to wonder where the audio went. The files themselves:

- `Assets/Resources/Sounds/click.wav`
- `Assets/Resources/Sounds/lever.wav`
- `Assets/Resources/Sounds/reel_spin.wav`
- `Assets/Resources/Sounds/reel_stop.wav`
- `Assets/Resources/Sounds/win.wav`
- `Assets/Resources/Sounds/jackpot.wav`

They are synthesised, not sourced: the supplied art pack contained no audio.
