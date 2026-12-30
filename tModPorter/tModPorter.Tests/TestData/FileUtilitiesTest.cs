using Terraria.Utilities;
using static Terraria.Utilities.FileUtilities;
using Files = Terraria.Utilities.FileUtilities;

public class FileUtilitiesTest
{
	void CopyFiles(string src, string dst, bool overwrite) {
		FileUtilities.Copy(src, dst, false);
		FileUtilities.Copy(src, dst, false, true);
		Files.Copy(src, dst, cloud: false, overwrite: false);
		Copy(src, dst, false, overwrite);
		FileUtilities.Copy(overwrite: ShouldOverwrite(), source: src, destination: dst, cloud: false);
	}

	void MoveFiles(string src, string dst, bool overwrite) {
		FileUtilities.Move(src, dst, false);
		FileUtilities.Move(src, dst, false, true);
		Files.Move(src, dst, false, overwrite, true);
		Move(src, dst, false, forceDeleteSourceFile: false);
		FileUtilities.Move(overwrite: false, source: src, destination: dst, cloud: false);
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
