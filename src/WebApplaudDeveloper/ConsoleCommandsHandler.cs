using FlowCommandLine;
using WebApplaudDeveloper.Models;

namespace WebApplaudDeveloper
{

	public static class ConsoleCommandsHandler
	{

		public static async Task<bool> Handle(string fileVersion)
		{
			if (Environment.GetCommandLineArgs().Length > 1)
			{
				var result = await CommandLine.Console()
					.Application("WebApplaudDeveloper", fileVersion, "Application for developing and testing WebApps.", "(c) 2026 Roman Vladimirov. All rights reserved.", "webapplauddeveloper")
					.AddAsyncCommand(
						"run",
						async (StartupOptionsModel parameters) =>
						{
							Console.WriteLine("Run in developing mode");
							Console.WriteLine("Application path: " + parameters.AppsPath);
							Console.WriteLine("Content path: " + parameters.DataPath);
							GlobalConfig.SetupPath(parameters.AppsPath);
							GlobalConfig.SetupDataPath(parameters.DataPath);

							if (GlobalConfig.IsCorrectPaths()) {
								GlobalLogger.Success("Paths is correct");
							} else {
								GlobalLogger.Error("Paths is not correct!");
							}
						},
						"Run Developer Mode",
						[
							FlowCommandParameter.CreateRequired("ap", "appspath", "Application Path"),
							FlowCommandParameter.CreateRequired("dp", "datapath", "Data Path")
						]
					)
					.RunCommandAsync();
				return !result.CommandHandled || result.Failed;
			}

			return false;
		}

	}
}
