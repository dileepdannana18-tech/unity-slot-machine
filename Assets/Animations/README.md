# Animations

This folder is intentionally empty of animation clips.

All motion is code driven, in `Assets/Scripts/Animation` and the view classes:

- `Easing.cs` - the easing curves (quad, cubic, back, bounce, damped wobble)
- `Tween.cs` - coroutine tweens and the pulse used for winning symbols
- `Reels/ReelView.cs` - the reel speed curve, four turns per spin, the damped settle wobble
- `Presentation/CabinetView.cs` - the two-frame lever pull and the jackpot cabinet shake

Doing it in code keeps the timing curves readable and tunable in one place rather than
spread across clip assets.
