namespace WebApplaudDeveloper {

	public static class GlobalConfig {

		private static string m_path = "";

		private static string m_dataPath = "";

		public static string Path => m_path;

		public static string DataPath => m_dataPath;

		public static void SetupPath(string path) => m_path = path.Replace('\\', '/');

		public static void SetupDataPath(string path) => m_dataPath = path.Replace('\\', '/');

		public static bool IsCorrectPaths() => Directory.Exists(m_path) && Directory.Exists(m_dataPath);

	}

}
