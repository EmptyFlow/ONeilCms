using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using System.Reflection;
using System.Text.Json;
using WebApplaudDeveloper.Models;

namespace WebApplaudDeveloper.ApplicationApis {

	internal static class AppApis {

		internal static Dictionary<string, string> m_routes = [];

		internal static AppApisInternal? m_internal;

		internal static async Task Initialize(WebApplication app, int port) {
			m_internal = new AppApisInternal();
			await m_internal.Initialize(GlobalConfig.Path, app, port);
		}

		internal static void RegisterRoutes(WebApplication app, bool maskRoutes = false) {
			if (m_internal is null) return;

			app.MapGet("apps", (HttpContext httpContext) => {
				var apps = m_internal.Apps
					.Select(a => new AppDrawerModel { Title = a.Titles.FirstOrDefault().Value ?? "", Identifier = a.Id, Icon = a.Icon })
					.ToList();
				return Results.Json(apps, AppJsonSerializerContext.Default);
			});

			app.MapPost("openApp", (HttpContext httpContext, [FromBody] string app) => {
				var needOpenApp = m_internal.Apps.FirstOrDefault(a => a.Id == app);
				if (needOpenApp is null) return Results.NotFound();

				return Results.Content($"/{needOpenApp.LocalId}/{needOpenApp.StartupPage}", contentType: "text/plain");
			});
			app.MapPost("opendrawer", (HttpContext httpContext) => {
				var defaultApp = m_internal.Apps.FirstOrDefault();
				if (defaultApp is null) return Results.BadRequest();

				return Results.Content($"/{defaultApp.LocalId}/{defaultApp.StartupPage}", contentType: "text/plain");
			});
			app.MapPost("closeapp", (HttpContext httpContext) => {
				var defaultApp = m_internal.Apps.FirstOrDefault();
				if (defaultApp is null) return Results.BadRequest();

				return Results.Content($"/{defaultApp.LocalId}/{defaultApp.StartupPage}", contentType: "text/plain");
			});
		}

		internal static string GetAppLocalId(string appIdentifier) {
			if (m_internal is null) throw new Exception("m_internal is null");

			var app = m_internal.Apps.FirstOrDefault(a => a.Id == appIdentifier);
			if (app is null) return "";

			return app.LocalId;
		}

		internal static string GetAppId(string appLocalId) {
			if (m_internal is null) throw new Exception("m_internal is null");

			var app = m_internal.Apps.FirstOrDefault(a => a.LocalId == appLocalId);
			if (app is null) return "";

			return app.Id;
		}

		internal static AppModel? GetDrawerApp() => m_internal?.Apps.FirstOrDefault();

	}


	internal sealed class AppApisInternal {

		internal string m_appFolder = "";

		internal List<AppModel> m_apps = [];

		internal readonly Dictionary<string, string> m_appsSettings = new Dictionary<string, string>();

		internal AppApisInternal() {
		}

		public string AppFolder => m_appFolder;

		public IEnumerable<AppModel> Apps => m_apps;

		internal async Task Initialize(string globalPath, WebApplication app, int port) {
			if (globalPath is null) throw new ArgumentNullException(nameof(globalPath));
			if (app is null) throw new ArgumentNullException(nameof(app));

			m_appFolder = globalPath;
			var applicationFolders = new DirectoryInfo(m_appFolder).GetDirectories();
			var assembly = Assembly.GetExecutingAssembly();
			var defaultNamespace = assembly.GetName().Name ?? "";
			var stream = assembly.GetManifestResourceStream($"{defaultNamespace}.Files.webapps.js");
			if (stream == null) throw new ArgumentException("WebApps template not found!");

			using var ms = new MemoryStream();
			stream.CopyTo(ms);

			var appApiTemplate = ms.ToArray();

			foreach (var application in applicationFolders) {
				var appName = application.Name;

				var manifestPath = Path.Combine(m_appFolder, appName, "webapp.json");
				if (!File.Exists(manifestPath)) continue;

				var appApi = Path.Combine(m_appFolder, appName, "appapi.js");
				if (File.Exists(appApi)) File.Delete(appApi);
				await File.WriteAllBytesAsync(appApi, appApiTemplate);

				var manifestJson = File.ReadAllText(manifestPath);
				var manifestModel = JsonSerializer.Deserialize(manifestJson, AppJsonSerializerContext.Default.AppManifestModel);
				if (manifestModel is null) continue;

				var appmodel = new AppModel {
					Id = manifestModel.Id,
					LocalId = manifestModel.Id,
					Titles = manifestModel.Titles.ToDictionary(a => a.Key, a => a.Value),
					Developers = manifestModel.Developers.ToArray(),
					Factors = manifestModel.Factors.ToArray(),
					DownloadUrls = manifestModel.DownloadUrls
						.Select(
							a => new AppModelDownload {
								Type = a.Type,
								Url = a.Url
							}
						),
					ManifestUrl = manifestModel.ManifestUrl,
					StartupPage = manifestModel.StartupPage,
					Icon = manifestModel.Icon,
				};
				m_apps.Add(appmodel);

				app.UseStaticFiles(new StaticFileOptions {
					FileProvider = new PhysicalFileProvider(application.FullName),
					RequestPath = $"/applications/{appmodel.LocalId}"
				});
			}

			GlobalLogger.NewLine();
			GlobalLogger.Information("Registered applications:");
			foreach (var webApp in m_apps) {
				GlobalLogger.Success(webApp.Titles.FirstOrDefault().Value);
				GlobalLogger.Information($"http://localhost:{port}/applications/{webApp.LocalId}/{webApp.StartupPage}");
			}
			GlobalLogger.NewLine();
		}

	}

}
