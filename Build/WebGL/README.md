# WebGL build

This is the playable build of the project, committed so the repository contains the
deliverable the assignment asks for. It was produced by `Slot Machine > Build WebGL` in
Unity 6 LTS with the WebGL Build Support module.

Serve the folder over HTTP (browsers will not run a WebGL build from `file://`):

```
python3 -m http.server 8000 --directory Build/WebGL
```

then open <http://localhost:8000>. Compression is disabled in the build settings, so any
plain static server works with no extra headers.

To rebuild, use the menu `Slot Machine > Build WebGL`, or from a terminal:

```
Unity -batchmode -quit -projectPath . \
  -executeMethod SlotMachine.EditorTools.SlotGameTools.BuildWebGLFromCommandLine
```

Either route writes `index.html`, `Build/` and `TemplateData/` back into this folder.
