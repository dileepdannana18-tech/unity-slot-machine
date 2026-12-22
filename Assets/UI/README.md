# UI

The UI is authored in code, not as uGUI assets.

- `Presentation/HudView.cs` - title, credits / bet / last-win panel, bet and exit buttons
- `Presentation/CabinetView.cs` - cabinet art, reel windows, payline, lever
- `Presentation/DialogViews.cs` - win popup and exit confirmation
- `Presentation/UIFactory.cs` - the shared builders (rect, image, text, 4-state button)
- `Presentation/UITheme.cs` - colours, font sizes and the 1920x1080 reference resolution

The supplied button sheets are 4-state (normal, hover, pressed, disabled) and the yes/no
sheet is a 2x3 grid; both are sliced at runtime by `SpriteLibrary.LoadFrame`.
