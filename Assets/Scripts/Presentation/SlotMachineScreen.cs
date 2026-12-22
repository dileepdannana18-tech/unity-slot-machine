using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Animation;
using SlotMachine.Audio;
using SlotMachine.Core;

namespace SlotMachine.Presentation
{
    /// <summary>
    /// The screen: builds the canvas hierarchy, owns the model and runs the spin flow.
    /// All the rules live in <see cref="SlotGameModel"/>; this class only turns a spin
    /// result into animation, sound and text.
    /// </summary>
    public sealed class SlotMachineScreen
    {
        private const float ReelOneDuration = 1.05f;
        private const float ReelTwoDuration = 1.35f;
        private const float ReelThreeDuration = 1.65f;
        private const float ReelTurns = 4f;

        private readonly SlotGameModel _model;
        private readonly SpriteLibrary _library = new SpriteLibrary();
        private readonly Dictionary<SymbolId, Sprite> _symbolSprites = new Dictionary<SymbolId, Sprite>();

        private AudioManager _audio;
        private CabinetView _cabinet;
        private HudView _hud;
        private WinPopupView _winPopup;
        private ConfirmDialogView _exitDialog;
        private bool _isSpinning;
        private bool _legacyInputAvailable = true;

        public SlotMachineScreen(SlotGameModel model)
        {
            _model = model;
        }

        public void Build(Transform canvasRoot, AudioManager audio)
        {
            _audio = audio;

            foreach (var symbol in Paytable.All)
            {
                _symbolSprites[symbol.Id] = _library.Load(symbol.SpriteResourcePath);
            }

            var background = UIFactory.CreateImage("Background", canvasRoot, _library.Load("Art/background"));
            UIFactory.Stretch(background.rectTransform);

            var strips = new ReelStrip[GameSettings.ReelCount];
            for (int i = 0; i < strips.Length; i++) strips[i] = _model.StripFor(i);

            _cabinet = new CabinetView(canvasRoot, _library, strips, SymbolFor);
            _cabinet.SetPosition(-260f, -20f);
            _cabinet.LeverPulled += TrySpin;

            _hud = new HudView(canvasRoot, _library);
            _hud.BetDownRequested += () => AdjustBet(-1);
            _hud.BetUpRequested += () => AdjustBet(1);
            _hud.ExitRequested += ShowExitDialog;

            _winPopup = new WinPopupView(canvasRoot, _library);
            _exitDialog = new ConfirmDialogView(canvasRoot, _library);

            for (int i = 0; i < _cabinet.Reels.Length; i++)
            {
                _cabinet.Reels[i].SetInstant(0);
            }

            RefreshHud();
            _hud.SetMessage("Press SPIN to play", UITheme.TextPrimary);
        }

        private Sprite SymbolFor(SymbolId id) => _symbolSprites[id];

        /// <summary>Called every frame by the bootstrap for keyboard shortcuts.</summary>
        public void Tick()
        {
            if (!_legacyInputAvailable) return;
            try
            {
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                {
                    TrySpin();
                }
                else if (Input.GetKeyDown(KeyCode.M))
                {
                    _audio.ToggleMute();
                }
                else if (Input.GetKeyDown(KeyCode.Escape) && !_isSpinning)
                {
                    ShowExitDialog();
                }
                else if (Input.GetKeyDown(KeyCode.LeftArrow) && !_isSpinning)
                {
                    AdjustBet(-1);
                }
                else if (Input.GetKeyDown(KeyCode.RightArrow) && !_isSpinning)
                {
                    AdjustBet(1);
                }
            }
            catch (System.InvalidOperationException)
            {
                // The project is set to the new Input System package, which disables
                // UnityEngine.Input. The UI buttons still work, so just stop asking.
                _legacyInputAvailable = false;
                Debug.LogWarning("[SlotMachine] Legacy Input disabled; use the on-screen controls.");
            }
        }

        private void AdjustBet(int direction)
        {
            if (_isSpinning || _winPopup.IsOpen || _exitDialog.IsOpen) return;
            _model.Wallet.AdjustBet(direction);
            _audio.Play("click", 0.6f);
            RefreshHud();
            _hud.SetMessage($"Bet set to {_model.Wallet.CurrentBet}", UITheme.TextPrimary);
        }

        private void ShowExitDialog()
        {
            if (_isSpinning) return;
            _audio.Play("click", 0.6f);
            _exitDialog.Show("Leave the machine?");
        }

        /// <summary>Entry point for a spin, from the lever button or the space bar.</summary>
        public void TrySpin()
        {
            if (_isSpinning || _winPopup.IsOpen || _exitDialog.IsOpen) return;

            if (!_model.CanSpin)
            {
                // Demo friendly: top the player up rather than leaving a dead screen.
                _model.Wallet.AddWinnings(GameSettings.StartingCredits);
                _hud.SetMessage($"Out of credits - {GameSettings.StartingCredits} added", UITheme.TextGold);
                RefreshHud();
                return;
            }

            _isSpinning = true;
            CoroutineHost.Instance.Run(SpinCycle());
        }

        private IEnumerator SpinCycle()
        {
            while (true)
            {
                yield return SpinOnce();

                if (_model.FreeSpinsRemaining > 0)
                {
                    yield return new WaitForSeconds(0.6f);
                    continue;
                }
                break;
            }

            _isSpinning = false;
            RefreshHud();
        }

        private IEnumerator SpinOnce()
        {
            SpinResult result = _model.Spin();
            if (result == null)
            {
                _hud.SetMessage("Not enough credits for that bet", UITheme.TextLose);
                yield break;
            }

            RefreshHud();
            _hud.SetLastWin(0);
            _hud.SetMessage(result.IsFreeSpin ? "FREE SPIN!" : "Good luck...", UITheme.TextPrimary);

            // Pull the lever and send the reels off together; they stop one after another.
            yield return _cabinet.PlayLeverPull(() =>
            {
                _audio.Play("lever", 0.9f);
                _audio.StartLoop("reel_spin");
            });

            var reelRoutines = new Coroutine[GameSettings.ReelCount];
            for (int reel = 0; reel < GameSettings.ReelCount; reel++)
            {
                reelRoutines[reel] = CoroutineHost.Instance.Run(
                    SpinReel(reel, result.TopStops[reel], DurationFor(reel)));
            }

            foreach (var routine in reelRoutines)
            {
                yield return routine;
            }

            _audio.StopLoop();
            yield return PresentResult(result);
        }

        private IEnumerator SpinReel(int reelIndex, int topStop, float duration)
        {
            yield return _cabinet.Reels[reelIndex].Spin(topStop, duration, ReelTurns);
            _audio.Play("reel_stop", 0.7f);
        }

        private static float DurationFor(int reelIndex)
        {
            switch (reelIndex)
            {
                case 0: return ReelOneDuration;
                case 1: return ReelTwoDuration;
                default: return ReelThreeDuration;
            }
        }

        private IEnumerator PresentResult(SpinResult result)
        {
            bool won = result.Win.IsWin;

            for (int reel = 0; reel < _cabinet.Reels.Length; reel++)
            {
                _cabinet.Reels[reel].SetHighlight(won);
            }

            if (!won)
            {
                _hud.SetMessage("No win - spin again", UITheme.TextMuted);
                yield break;
            }

            _hud.SetLastWin(result.Win.Payout);
            RefreshHud();

            string symbolName = Paytable.Get(result.Win.Symbol).DisplayName;
            string detail = $"{symbolName} x3  -  {result.Win.Multiplier}x bet";
            _hud.SetMessage($"WIN {result.Win.Payout}  ({detail})", UITheme.TextWin);

            if (result.Win.IsJackpot)
            {
                _audio.Play("jackpot");
                CoroutineHost.Instance.Run(_cabinet.PlayCelebration());
            }
            else
            {
                _audio.Play("win");
            }

            for (int reel = 0; reel < _cabinet.Reels.Length; reel++)
            {
                _cabinet.Reels[reel].PlayWinPulse(0.6f);
            }

            if (result.FreeSpinsAwarded > 0)
            {
                _hud.SetMessage($"THREE BELLS - {result.FreeSpinsAwarded} FREE SPINS", UITheme.TextGold);
                RefreshHud();
            }

            _winPopup.Show(
                result.Win.IsJackpot ? "JACKPOT!" : "WIN",
                result.Win.Payout,
                detail);

            yield return WaitForPopupToClose(2.4f);
        }

        private IEnumerator WaitForPopupToClose(float timeout)
        {
            float elapsed = 0f;
            while (_winPopup.IsOpen && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            _winPopup.Hide();
        }

        private void RefreshHud()
        {
            _hud.SetCredits(_model.Wallet.Credits);
            _hud.SetBet(_model.Wallet.CurrentBet);
            _hud.SetFreeSpins(_model.FreeSpinsRemaining);
        }
    }
}
