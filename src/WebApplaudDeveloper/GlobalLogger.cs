namespace WebApplaudDeveloper {

	public static class GlobalLogger {

		public static void Information(string message) => Console.WriteLine(message);

		public static void NewLine() => Console.WriteLine();

		public static void Success(string message) {
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine(message);
			Console.ResetColor();
		}

		public static void Error(string message, string? module = default) {
			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine(message);
			Console.ResetColor();
		}

	}

}
