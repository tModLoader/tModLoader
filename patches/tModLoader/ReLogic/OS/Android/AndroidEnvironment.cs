using System;
using System.IO;
using System.Runtime.InteropServices;
using Sdl2 = SDL2.SDL;

namespace ReLogic.OS.Android;

public static class AndroidEnvironment
{
	public static bool IsAndroid { get; } = OperatingSystem.IsAndroid() ||
		(OperatingSystem.IsLinux() && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANDROID_ROOT")));

	internal static bool UseSdl2 => Environment.GetEnvironmentVariable("FNA_PLATFORM_BACKEND") == "SDL2";

	public static string FilesDirectory {
		get {
			if (!IsAndroid)
				throw new PlatformNotSupportedException();

			string path = UseSdl2 ? Sdl2.SDL_AndroidGetInternalStoragePath() : Marshal.PtrToStringUTF8(SDL_GetAndroidInternalStoragePath());
			return RequireAbsolutePath(path);
		}
	}

	public static string CacheDirectory {
		get {
			if (!IsAndroid)
				throw new PlatformNotSupportedException();

			if (!UseSdl2)
				return RequireAbsolutePath(Marshal.PtrToStringUTF8(SDL_GetAndroidCachePath()));

			string path = Environment.GetEnvironmentVariable("TMPDIR");
			if (!string.IsNullOrEmpty(path) && Path.IsPathFullyQualified(path) && Directory.Exists(path))
				return path;

			return Directory.CreateDirectory(Path.Combine(FilesDirectory, "cache")).FullName;
		}
	}

	public static bool TryShowToast(string message, bool longDuration = false)
	{
		if (!IsAndroid || string.IsNullOrEmpty(message))
			return false;

		int duration = longDuration ? 1 : 0;
		return UseSdl2 ? Sdl2.SDL_AndroidShowToast(message, duration, -1, 0, 0) == 0 : SDL_ShowAndroidToast(message, duration, -1, 0, 0);
	}

	private static string RequireAbsolutePath(string path) => !string.IsNullOrEmpty(path) && Path.IsPathFullyQualified(path)
		? path : throw new IOException("SDL could not resolve the Android application directory.");

	[DllImport("SDL3", CallingConvention = CallingConvention.Cdecl)]
	private static extern IntPtr SDL_GetAndroidInternalStoragePath();

	[DllImport("SDL3", CallingConvention = CallingConvention.Cdecl)]
	private static extern IntPtr SDL_GetAndroidCachePath();

	[DllImport("SDL3", CallingConvention = CallingConvention.Cdecl)]
	[return: MarshalAs(UnmanagedType.I1)]
	private static extern bool SDL_ShowAndroidToast([MarshalAs(UnmanagedType.LPUTF8Str)] string message, int duration, int gravity, int xOffset, int yOffset);
}
