using Terraria.Utilities;
using static Terraria.Utilities.FileUtilities;
using Files = Terraria.Utilities.FileUtilities;

public class FileUtilitiesTest
{
	void CopyFiles(string src, string dst, bool overwrite) {
		FileUtilities.Copy(src, dst, false);
		FileUtilities.CopyExtended(src, dst, false, true);
		Files.CopyExtended(src, dst, cloud: false, overwriteAlways: false);
		CopyExtended(src, dst, false, overwrite);
		FileUtilities.CopyExtended(overwriteAlways: ShouldOverwrite(), source: src, destination: dst, cloud: false);
	}

	void MoveFiles(string src, string dst, bool overwrite) {
		FileUtilities.Move(src, dst, false);
#if COMPILE_ERROR
		FileUtilities.Move(src, dst, false, true)/* tModPorter Note: Move now overwrites the destination and bypasses the recycle bin. Review the removed options. */;
		Files.Move(src, dst, false, overwrite, true)/* tModPorter Note: Move now overwrites the destination and bypasses the recycle bin. Review the removed options. */;
		Move(src, dst, false, forceDeleteSourceFile: false)/* tModPorter Note: Move now overwrites the destination and bypasses the recycle bin. Review the removed options. */;
		FileUtilities.Move(overwrite: false, source: src, destination: dst, cloud: false)/* tModPorter Note: Move now overwrites the destination and bypasses the recycle bin. Review the removed options. */;
#endif
	}

	void Unrelated(string src, string dst) {
		Other.Copy(src, dst, false, true);
		Other.Move(src, dst, false, true);
	}

	static class Other
	{
		public static void Copy(string src, string dst, bool cloud, bool overwrite) { }
		public static void Move(string src, string dst, bool cloud, bool overwrite) { }
	}

	bool ShouldOverwrite() => true;
}
