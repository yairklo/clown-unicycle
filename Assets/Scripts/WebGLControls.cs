using System.Runtime.InteropServices;
using UnityEngine;

// Installed by the scene's game controller. Sample before the gameplay scripts,
// including on frames with zero or several physics steps.
[DefaultExecutionOrder(-1000)]
public sealed class WebGLControls : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern int ClownReadKeys();
    [DllImport("__Internal")] private static extern void ClownShowScreen(string screen);

    private GameController1 game;
    private string lastScreen;
    private bool paused;
    private float previousTimeScale;
    private bool previousAudioPause;

    private void Awake()
    {
        game = GetComponent<GameController1>();
    }

    private void Update()
    {
        // Low bytes are held and newly pressed keys, followed by device flags.
        int state = ClownReadKeys();
        VirtualKeys.SetTouchState((state & (1 << 16)) != 0, state & 255, (state >> 8) & 255);
        bool portrait = (state & (1 << 17)) != 0;

        if (game.GameOn && !portrait && VirtualKeys.GetKeyDown(KeyCode.Escape))
            paused = !paused;

        SetSuspended(paused || portrait);
    }

    private void LateUpdate()
    {
        string screen = paused ? "paused" : game.CurrentScreen;
        if (screen == lastScreen)
            return;

        ClownShowScreen(screen);
        lastScreen = screen;
    }

    // Keep an explicit pause across rotation. Leave the checkpoint/death freeze
    // events and rigidbody constraints alone, including during the tutorial.
    private void SetSuspended(bool suspend)
    {
        if (suspend == VirtualKeys.Suspended)
            return;

        if (suspend)
        {
            previousTimeScale = Time.timeScale;
            previousAudioPause = AudioListener.pause;
        }

        VirtualKeys.Suspended = suspend;
        Time.timeScale = suspend ? 0f : previousTimeScale;
        AudioListener.pause = suspend || previousAudioPause;
    }

    private void OnDisable()
    {
        SetSuspended(false);
        VirtualKeys.SetTouchState(false, 0, 0);
    }
#endif
}
