using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SlotMachine.Audio;
using SlotMachine.Core;
using SlotMachine.Presentation;

namespace SlotMachine
{
    /// <summary>
    /// Entry point. Wires the model, the screen and the audio together, and makes sure
    /// the scene has the camera, canvas and event system the UI needs.
    ///
    /// The scene ships with this component on a "GameRoot" object. The static hook below
    /// is a safety net: if the scene reference is ever lost (a missing script, a fresh
    /// empty scene), the game still boots and builds itself.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        private static GameBootstrap _instance;

        private SlotMachineScreen _screen;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrapExists()
        {
            if (_instance != null) return;
            var host = new GameObject("SlotMachineBootstrap");
            host.AddComponent<GameBootstrap>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;

            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;

            EnsureCamera();
            EnsureEventSystem();

            var canvas = CreateCanvas();
            var audio = new AudioManager(gameObject);
            var random = new CryptoRandomSource();
            var model = new SlotGameModel(random, GameSettings.StartingCredits);

            Debug.Log($"[SlotMachine] Session started. RNG seed {random.Seed}, " +
                      $"centre line RTP {Paytable.CentreLineRtp():P2}");

            _screen = new SlotMachineScreen(model);
            _screen.Build(canvas.transform, audio);
        }

        private void Update()
        {
            _screen?.Tick();
        }

        private static void EnsureCamera()
        {
            if (Camera.allCamerasCount > 0) return;

            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            go.tag = "MainCamera";
            var camera = go.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.04f, 0.12f);
            camera.orthographic = true;
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;

            var go = new GameObject("EventSystem", typeof(EventSystem));

            // Prefer the Input System module when that package is present, otherwise use
            // the legacy module. Whichever the project is configured for, clicks work.
            Type inputSystemModule = Type.GetType(
                "UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModule != null)
            {
                go.AddComponent(inputSystemModule);
            }
            else
            {
                go.AddComponent<StandaloneInputModule>();
            }
        }

        private static Canvas CreateCanvas()
        {
            var go = new GameObject("SlotMachineCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = UITheme.ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }
    }
}
