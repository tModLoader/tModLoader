using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria.ModLoader;
using Sdl2 = SDL2.SDL;
using Sdl3 = SDL3.SDL;

namespace Terraria.GameInput;

partial class AndroidInput
{
	private static readonly Dictionary<(ulong, ulong), ModSystem> owners = new();
	private static readonly HashSet<(ulong, ulong)> unclaimed = new();
	private static readonly Queue<Vector2> taps = new();
	private static (ulong, ulong)? tapFinger;
	private static Vector2 tapStart;
	private static Vector2? cursor;
	private static Point lastMouse;
	private static bool releaseMouse;
	private static bool emulateTaps;

	private static void InitializeTapEmulation()
	{
		if (AppContext.TryGetSwitch("Terraria.Android.HostEmulatesMouse", out bool hostEmulatesMouse) && hostEmulatesMouse)
			return;

		emulateTaps = useSdl2
			? Sdl2.SDL_SetHintWithPriority(Sdl2.SDL_HINT_TOUCH_MOUSE_EVENTS, "0", Sdl2.SDL_HintPriority.SDL_HINT_OVERRIDE) == Sdl2.SDL_bool.SDL_TRUE
			: Sdl3.SDL_SetHintWithPriority(Sdl3.SDL_HINT_TOUCH_MOUSE_EVENTS, "0", Sdl3.SDL_HintPriority.SDL_HINT_OVERRIDE);
	}

	internal static void RequestTouchReset()
	{
		lock (touchLock) {
			if (!IsAvailable)
				return;
			pending.Clear();
			pending.Add(new(0, 0, AndroidTouchPhase.Reset, default));
		}
	}

	private static void ResetTouchRouting()
	{
		owners.Clear();
		unclaimed.Clear();
		taps.Clear();
		tapFinger = null;
		cursor = null;
		releaseMouse = false;
	}

	private static void RouteTouch(AndroidTouchEvent touch)
	{
		if (touch.Phase == AndroidTouchPhase.Reset) {
			ResetTouchRouting();
			SystemLoader.DispatchAndroidTouch(touch);
			return;
		}

		var id = (touch.DeviceId, touch.FingerId);
		if (touch.Phase == AndroidTouchPhase.Pressed) {
			if (SystemLoader.DispatchAndroidTouch(touch) is { } owner) {
				owners[id] = owner;
				return;
			}
			if (emulateTaps) {
				unclaimed.Add(id);
				tapFinger = unclaimed.Count == 1 ? id : null;
				tapStart = touch.NormalizedPosition;
			}
			return;
		}

		bool ended = touch.Phase is AndroidTouchPhase.Released or AndroidTouchPhase.Canceled;
		if (owners.TryGetValue(id, out var capturedBy)) {
			if (ended)
				owners.Remove(id);
			capturedBy.HandleAndroidTouch(touch);
			return;
		}

		if (tapFinger == id) {
			Vector2 movement = ToScreen(touch.NormalizedPosition - tapStart);
			float slop = Math.Max(4f, Math.Min(ScreenSize.X, ScreenSize.Y) * 0.012f);
			if (movement.LengthSquared() > slop * slop)
				tapFinger = null;
			else if (touch.Phase == AndroidTouchPhase.Released && taps.Count < 32)
				taps.Enqueue(touch.NormalizedPosition);
		}

		if (ended) {
			unclaimed.Remove(id);
			if (tapFinger == id)
				tapFinger = null;
		}
	}

	internal static MouseState ApplyTapToMouse(MouseState mouse)
	{
		if (!emulateTaps || !IsAvailable)
			return mouse;

		var physical = new Point(mouse.X, mouse.Y);
		if (physical != lastMouse || mouse.LeftButton == ButtonState.Pressed || mouse.RightButton == ButtonState.Pressed)
			cursor = null;
		lastMouse = physical;

		bool press = false;
		if (releaseMouse)
			releaseMouse = false;
		else if (mouse.LeftButton == ButtonState.Released && taps.TryDequeue(out var tap)) {
			cursor = tap;
			press = releaseMouse = true;
		}

		if (cursor is not { } position)
			return mouse;

		Vector2 pixel = Vector2.Clamp(ToScreen(position), Vector2.Zero, Vector2.Max(Vector2.Zero, ScreenSize - Vector2.One));
		return new MouseState((int)pixel.X, (int)pixel.Y, mouse.ScrollWheelValue, press ? ButtonState.Pressed : mouse.LeftButton,
			mouse.MiddleButton, mouse.RightButton, mouse.XButton1, mouse.XButton2);
	}
}
