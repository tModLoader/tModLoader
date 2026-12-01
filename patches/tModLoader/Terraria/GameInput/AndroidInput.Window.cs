using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using Sdl3 = SDL3.SDL;

namespace Terraria.GameInput;

partial class AndroidInput
{
	private static bool pendingBack;
	private static bool backAvailable;
	private static bool keyboardWasVisible;
	private static Point layoutSize;
	private static Rectangle reportedSafeArea;
	private static Rectangle? reportedKeyboard;
	private static volatile bool inBackground;

	public static bool IsInBackground => inBackground;
	public static bool SoftKeyboardDismissedThisUpdate { get; private set; }
	private static Vector2 ScreenSize => new(TouchPanel.DisplayWidth, TouchPanel.DisplayHeight);

	public static Vector2 ToScreen(Vector2 normalizedPosition) => normalizedPosition * ScreenSize;
	public static Vector2 ToUI(Vector2 normalizedPosition) => Vector2.Transform(ToScreen(normalizedPosition), Matrix.Invert(Main.UIScaleMatrix));
	public static Vector2 ToWorld(Vector2 normalizedPosition) => Main.screenPosition + Vector2.Transform(ToScreen(normalizedPosition), Matrix.Invert(Main.GameViewMatrix.TransformationMatrix));

	public static void ReportBackPress()
	{
		lock (touchLock) {
			if (IsAvailable && acceptingTouches && !inBackground)
				pendingBack = true;
		}
	}

	public static bool TryConsumeBackPress()
	{
		bool available = backAvailable;
		backAvailable = false;
		return available;
	}

	private static void SetBackground(bool background)
	{
		lock (touchLock) {
			inBackground = background;
			if (background) {
				pendingBack = false;
				RequestTouchReset();
			}
		}
	}

	private static void UpdateWindowState()
	{
		bool back;
		lock (touchLock) {
			back = pendingBack && acceptingTouches && !inBackground;
			pendingBack = false;
		}
		bool shown = IsSoftKeyboardShown;
		SoftKeyboardDismissedThisUpdate = keyboardWasVisible && !shown;
		backAvailable = back && !shown && !SoftKeyboardDismissedThisUpdate;
		if (back && shown)
			HideSoftKeyboard();
		keyboardWasVisible = shown;
	}

	public static void ReportWindowLayout(Point windowSize, Rectangle safeArea, Rectangle? keyboardBounds)
	{
		lock (touchLock) {
			layoutSize = windowSize;
			reportedSafeArea = safeArea;
			reportedKeyboard = keyboardBounds;
		}
	}

	public static Rectangle SafeArea {
		get {
			lock (touchLock) {
				if (IsAvailable && layoutSize.X > 0 && layoutSize.Y > 0)
					return ToScreenRectangle(reportedSafeArea, layoutSize);
			}
			if (IsAvailable && !useSdl2 && Sdl3.SDL_GetWindowSafeArea(TextInputEXT.WindowHandle, out var safe) &&
				Sdl3.SDL_GetWindowSize(TextInputEXT.WindowHandle, out int w, out int h) && w > 0 && h > 0)
				return ToScreenRectangle(new Rectangle(safe.x, safe.y, safe.w, safe.h), new Point(w, h));

			return new Rectangle(0, 0, TouchPanel.DisplayWidth, TouchPanel.DisplayHeight);
		}
	}

	public static Rectangle? KeyboardBounds {
		get {
			lock (touchLock) {
				if (IsAvailable && layoutSize.X > 0 && layoutSize.Y > 0 && reportedKeyboard is { } bounds)
					return ToScreenRectangle(bounds, layoutSize);
				return null;
			}
		}
	}

	private static Rectangle ToScreenRectangle(Rectangle bounds, Point size)
	{
		bounds = Rectangle.Intersect(bounds, new Rectangle(0, 0, size.X, size.Y));
		Vector2 scale = ScreenSize / new Vector2(size.X, size.Y);
		int x = (int)MathF.Round(bounds.Left * scale.X);
		int y = (int)MathF.Round(bounds.Top * scale.Y);
		return new Rectangle(x, y, (int)MathF.Round(bounds.Right * scale.X) - x, (int)MathF.Round(bounds.Bottom * scale.Y) - y);
	}

	private static void ResetWindowState()
	{
		layoutSize = default;
		reportedKeyboard = null;
		pendingBack = backAvailable = keyboardWasVisible = SoftKeyboardDismissedThisUpdate = inBackground = false;
	}
}
