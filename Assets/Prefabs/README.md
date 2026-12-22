# Prefabs

This folder is intentionally empty of prefabs.

Every widget in the game (cabinet, reel windows, HUD panel, buttons, dialogs) is built at
runtime by `Assets/Scripts/Presentation` from the art in `Assets/Resources/Art`. Keeping the
UI in code means the layout, anchoring and styling live in one reviewable place and there
are no scene or prefab assets to merge or to break when art is re-imported.

If you want to move a widget to a prefab later, `UIFactory` is the single place that builds
them, so a prefab swap is local to that call site.
