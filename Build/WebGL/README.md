# WebGL build

This folder receives the WebGL build.

Build it from the Unity editor with the menu `Slot Machine > Build WebGL`, or from a
terminal:

```
Unity -batchmode -quit -projectPath . \
  -executeMethod SlotMachine.EditorTools.SlotGameTools.BuildWebGLFromCommandLine
```

The build writes `index.html`, `Build/` and `TemplateData/` here. Serve the folder over
HTTP (for example `python3 -m http.server 8000 --directory Build/WebGL`) and open it in a
browser; browsers will not run a WebGL build from `file://`.
