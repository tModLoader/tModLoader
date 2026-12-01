using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ReLogic.OS.Android;
using Sdl2 = SDL2.SDL;
using Sdl3 = SDL3.SDL;

namespace Terraria.GameInput;

public enum AndroidTouchPhase
{
	Pressed,
	Moved,
	Released,
	Canceled,
	Reset
}

public readonly record struct AndroidTouchEvent(ulong DeviceId, ulong FingerId, AndroidTouchPhase Phase, Vector2 NormalizedPosition);

public static partial class AndroidInput
{
	private static readonly object touchLock = new();
	private static List<AndroidTouchEvent> pending = new();
	private static List<AndroidTouchEvent> current = new();
	private static uint windowId;
	private static bool useSdl2;
	private static bool acceptingTouches;

	private static readonly Sdl2.SDL_EventFilter sdl2Watch = WatchSdl2;
	private static unsafe readonly Sdl3.SDL_EventFilter sdl3Watch = WatchSdl3;

	public static bool IsAvailable => windowId != 0;
	public static ReadOnlySpan<AndroidTouchEvent> TouchEvents => CollectionsMarshal.AsSpan(current);
	public static bool IsSoftKeyboardShown => IsAvailable && TextInputEXT.IsScreenKeyboardShown();

	public static void ShowSoftKeyboard(Rectangle? inputRectangle = null)
	{
		if (!IsAvailable || IsInBackground || !Main.instance.IsActive)
			return;

		if (inputRectangle is { } bounds)
			TextInputEXT.SetInputRectangle(bounds);

		bool restart = TextInputEXT.IsTextInputActive() && !IsSoftKeyboardShown;
		PlayerInput.WritingText = true;
		Main.instance.HandleIME();
		if (restart)
			TextInputEXT.StopTextInput();
		if (!TextInputEXT.IsTextInputActive())
			TextInputEXT.StartTextInput();
	}

	public static void HideSoftKeyboard()
	{
		if (!IsAvailable)
			return;

		PlayerInput.WritingText = false;
		Main.instance.HandleIME();
	}

	internal static void Initialize(Main game)
	{
		if (IsAvailable || !AndroidEnvironment.IsAndroid)
			return;

		useSdl2 = Environment.GetEnvironmentVariable("FNA_PLATFORM_BACKEND") == "SDL2";
		windowId = useSdl2 ? Sdl2.SDL_GetWindowID(game.Window.Handle) : Sdl3.SDL_GetWindowID(game.Window.Handle);
		if (!IsAvailable)
			return;

		acceptingTouches = game.IsActive;
		if (useSdl2)
			Sdl2.SDL_AddEventWatch(sdl2Watch, IntPtr.Zero);
		else if (!Sdl3.SDL_AddEventWatch(sdl3Watch, IntPtr.Zero)) {
			windowId = 0;
			return;
		}

		InitializeTapEmulation();
		game.Activated += Activate;
		game.Deactivated += Deactivate;
		game.Disposed += Shutdown;
	}

	private static void Activate(object sender, EventArgs args)
	{
		lock (touchLock)
			acceptingTouches = true;
	}

	private static void Deactivate(object sender, EventArgs args)
	{
		lock (touchLock) {
			acceptingTouches = false;
			pending.Clear();
			pending.Add(new(0, 0, AndroidTouchPhase.Reset, default));
		}
		HideSoftKeyboard();
	}

	private static void Shutdown(object sender, EventArgs args)
	{
		var game = (Main)sender;
		game.Activated -= Activate;
		game.Deactivated -= Deactivate;
		game.Disposed -= Shutdown;
		if (useSdl2)
			Sdl2.SDL_DelEventWatch(sdl2Watch, IntPtr.Zero);
		else
			Sdl3.SDL_RemoveEventWatch(sdl3Watch, IntPtr.Zero);

		ResetTouchRouting();
		emulateTaps = false;
		lock (touchLock) {
			windowId = 0;
			acceptingTouches = false;
			pending.Clear();
			current.Clear();
			ResetWindowState();
		}
	}

	internal static void Update()
	{
		if (!IsAvailable)
			return;

		lock (touchLock) {
			(current, pending) = (pending, current);
			pending.Clear();
		}
		UpdateWindowState();
		foreach (var touch in current)
			RouteTouch(touch);
	}

	private static unsafe int WatchSdl2(IntPtr userdata, IntPtr evt)
	{
		var touch = (Sdl2.SDL_TouchFingerEvent*)evt;
		switch (touch->type) {
			case Sdl2.SDL_EventType.SDL_APP_WILLENTERBACKGROUND:
				SetBackground(true);
				break;
			case Sdl2.SDL_EventType.SDL_APP_DIDENTERFOREGROUND:
				SetBackground(false);
				break;
			case Sdl2.SDL_EventType.SDL_KEYDOWN:
				var key = (Sdl2.SDL_KeyboardEvent*)evt;
				if (key->keysym.sym == Sdl2.SDL_Keycode.SDLK_AC_BACK && key->repeat == 0 && (key->windowID == 0 || key->windowID == windowId))
					ReportBackPress();
				break;
		}
		var phase = touch->type switch {
			Sdl2.SDL_EventType.SDL_FINGERDOWN => AndroidTouchPhase.Pressed,
			Sdl2.SDL_EventType.SDL_FINGERMOTION => AndroidTouchPhase.Moved,
			Sdl2.SDL_EventType.SDL_FINGERUP => AndroidTouchPhase.Released,
			_ => (AndroidTouchPhase?)null
		};
		if (phase.HasValue)
			Record(touch->windowID, (ulong)touch->touchId, (ulong)touch->fingerId, phase.Value, touch->x, touch->y);
		return 1;
	}

	private static unsafe bool WatchSdl3(IntPtr userdata, Sdl3.SDL_Event* evt)
	{
		switch ((Sdl3.SDL_EventType)evt->type) {
			case Sdl3.SDL_EventType.SDL_EVENT_WILL_ENTER_BACKGROUND:
				SetBackground(true);
				break;
			case Sdl3.SDL_EventType.SDL_EVENT_DID_ENTER_FOREGROUND:
				SetBackground(false);
				break;
			case Sdl3.SDL_EventType.SDL_EVENT_KEY_DOWN:
				if (evt->key.key == (uint)Sdl3.SDL_Keycode.SDLK_AC_BACK && !evt->key.repeat && (evt->key.windowID == 0 || evt->key.windowID == windowId))
					ReportBackPress();
				break;
		}
		var phase = (Sdl3.SDL_EventType)evt->type switch {
			Sdl3.SDL_EventType.SDL_EVENT_FINGER_DOWN => AndroidTouchPhase.Pressed,
			Sdl3.SDL_EventType.SDL_EVENT_FINGER_MOTION => AndroidTouchPhase.Moved,
			Sdl3.SDL_EventType.SDL_EVENT_FINGER_UP => AndroidTouchPhase.Released,
			Sdl3.SDL_EventType.SDL_EVENT_FINGER_CANCELED => AndroidTouchPhase.Canceled,
			_ => (AndroidTouchPhase?)null
		};
		if (phase.HasValue) {
			ref var touch = ref evt->tfinger;
			Record(touch.windowID, touch.touchID, touch.fingerID, phase.Value, touch.x, touch.y);
		}
		return true;
	}

	private static void Record(uint eventWindowId, ulong device, ulong finger, AndroidTouchPhase phase, float x, float y)
	{
		lock (touchLock) {
			if (!acceptingTouches || IsInBackground || (eventWindowId != 0 && eventWindowId != windowId) || device == ulong.MaxValue)
				return;

			if (pending.Count >= 4096) {
				pending.Clear();
				pending.Add(new(0, 0, AndroidTouchPhase.Reset, default));
			}
			pending.Add(new(device, finger, phase, new Vector2(x, y)));
		}
	}
}
