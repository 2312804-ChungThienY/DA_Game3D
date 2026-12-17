using System.Collections.Generic;
using UnityEngine.InputSystem.Controls;
using UnityEngine;
using UnityEngine.InputSystem;

// Nơi duy nhất đọc input. Dùng bộ action dùng chung của dự án (PlayerControls).
[DefaultExecutionOrder(-300)]
public class InputReader : MonoBehaviour
{
    private InputActionMap gameplay;
    private InputActionMap ui;
    private InputAction cameraZoom;

    public InputAction Move { get; private set; }
    public InputAction Look { get; private set; }
    public InputAction Jump { get; private set; }
    public InputAction Sprint { get; private set; }
    public InputAction Dodge { get; private set; }
    public InputAction Attack { get; private set; }
    public InputAction ToggleLantern { get; private set; }
    public InputAction Focus { get; private set; }
    public InputAction Interact { get; private set; }
    public InputAction UsePotion { get; private set; }
    public InputAction LockOn { get; private set; }
    public InputAction Inventory { get; private set; }
    public InputAction Journal { get; private set; }
    public InputAction Pause { get; private set; }
    public InputAction DebugLoad { get; private set; }
    public InputAction UICancel { get; private set; }

    public bool IsReady => gameplay != null && ui != null;
    // Cờ riêng: bảng UI có thể bật lẻ một action (ví dụ I để đóng túi) mà gameplay vẫn coi là tắt.
    public bool GameplayEnabled { get; private set; }

    private readonly HashSet<InputAction> blocked = new HashSet<InputAction>();
    private int suppressLookThroughFrame;
    private bool pendingFocusReset;
    public int Revision { get; private set; }
#if UNITY_EDITOR
    // Bàn phím ảo của chế độ tự chơi (PlaytestBot.Showcase): chỉ có trong Editor. Khi bật, phím và chuột thật
    // không lái An, và mất focus cửa sổ cũng không làm An đứng lại.
    public sealed class VirtualPad
    {
        public Vector2 Move;
        public readonly HashSet<string> Held = new HashSet<string>();
        private readonly Dictionary<string, int> pressed = new Dictionary<string, int>();
        public void Press(string action) => pressed[action] = Time.frameCount + 1;
        public bool WasPressed(string action) => pressed.TryGetValue(action, out int frame) && frame == Time.frameCount;
    }
    public static VirtualPad AutoPlay;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetAutoPlay() => AutoPlay = null;
    public static bool HasFocus => AutoPlay != null || Application.isFocused;
    public bool GameplayActive => GameplayEnabled && HasFocus && (AutoPlay != null || !pendingFocusReset);
#else
    public static bool HasFocus => Application.isFocused;
    public bool GameplayActive => GameplayEnabled && Application.isFocused && !pendingFocusReset;
#endif
    private bool Released(InputAction action)
    {
        foreach (var control in action.controls)
            if (control is ButtonControl button && button.isPressed) return false;
        return true;
    }
    private void BlockHeldButtons()
    {
        blocked.Clear();
        if (gameplay == null) return;
        foreach (var action in gameplay.actions)
            if (action.type == InputActionType.Button && !Released(action)) blocked.Add(action);
    }
    public bool IsHeld(InputAction action)
    {
        if (!GameplayActive || action == null || !action.enabled) return false;
#if UNITY_EDITOR
        if (AutoPlay != null) return AutoPlay.Held.Contains(action.name);
#endif
        if (blocked.Contains(action))
        {
            if (Released(action)) blocked.Remove(action);
            return false;
        }
        return action.IsPressed();
    }
    public bool WasPressed(InputAction action)
    {
        if (!GameplayActive || action == null || !action.enabled) return false;
#if UNITY_EDITOR
        if (AutoPlay != null) return AutoPlay.WasPressed(action.name);
#endif
        return !blocked.Contains(action) && action.WasPressedThisFrame();
    }
    private void Update()
    {
        if(pendingFocusReset){pendingFocusReset=false;BlockHeldButtons();}
        if (blocked.Count > 0) blocked.RemoveWhere(Released);
    }
    private void OnApplicationFocus(bool focused)
    {
        Revision++;
        suppressLookThroughFrame = Time.frameCount + 1;
        // Focus callbacks can arrive while Input System is rebuilding bindings or
        // disposing its state on Editor shutdown. Resolve controls in Update.
        pendingFocusReset=true;
    }
#if UNITY_EDITOR
    private static bool RealMouse => AutoPlay == null;
    public Vector2 MoveValue => !GameplayActive ? Vector2.zero : AutoPlay != null ? AutoPlay.Move : Move.ReadValue<Vector2>();
#else
    private const bool RealMouse = true;
    public Vector2 MoveValue => GameplayActive ? Move.ReadValue<Vector2>() : Vector2.zero;
#endif
    public Vector2 LookValue => RealMouse && GameplayActive && Time.frameCount > suppressLookThroughFrame
        ? Look.ReadValue<Vector2>() : Vector2.zero;
    public float CameraZoomValue => RealMouse && GameplayActive && Time.frameCount > suppressLookThroughFrame
        ? cameraZoom.ReadValue<float>() : 0f;

    private void Awake()
    {
        InputActionAsset asset = InputSystem.actions;
        if (asset == null)
        {
            Debug.LogError("InputReader: chưa đặt PlayerControls làm bộ action dùng chung.", this);
            enabled = false;
            return;
        }

        gameplay = asset.FindActionMap("Gameplay", false);
        ui = asset.FindActionMap("UI", false);
        if (gameplay == null || ui == null)
        {
            Debug.LogError($"InputReader: {asset.name} thiếu map Gameplay hoặc UI.", this);
            gameplay = null;
            ui = null;
            enabled = false;
            return;
        }

        Move = gameplay.FindAction("Move", true);
        Look = gameplay.FindAction("Look", true);
        cameraZoom = gameplay.FindAction("CameraZoom", true);
        Jump = gameplay.FindAction("Jump", true);
        Sprint = gameplay.FindAction("Sprint", true);
        Dodge = gameplay.FindAction("Dodge", true);
        Attack = gameplay.FindAction("Attack", true);
        ToggleLantern = gameplay.FindAction("ToggleLantern", true);
        Focus = gameplay.FindAction("Focus", true);
        Interact = gameplay.FindAction("Interact", true);
        UsePotion = gameplay.FindAction("UsePotion", true);
        LockOn = gameplay.FindAction("LockOn", true);
        Inventory = gameplay.FindAction("Inventory", true);
        Journal = gameplay.FindAction("Journal", true);
        Pause = gameplay.FindAction("Pause", true);
        DebugLoad = gameplay.FindAction("DebugLoad", true);
        UICancel = ui.FindAction("Cancel", true);

        // UI luôn bật để menu nhận chuột; Gameplay chỉ bật khi phiên đang chơi.
        ui.Enable();
        gameplay.Disable();
    }

    // Tắt map sẽ xóa giá trị đang giữ (Move, Focus, Attack...).
    public void SetGameplayEnabled(bool on)
    {
        if (gameplay == null) return;

        if (GameplayEnabled == on) return;
        Revision++;
        suppressLookThroughFrame = Time.frameCount + 1;
        BlockHeldButtons();
        GameplayEnabled = on;
        if (on) gameplay.Enable();
        else gameplay.Disable();
    }
}
