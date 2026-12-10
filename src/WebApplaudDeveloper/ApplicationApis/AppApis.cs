using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text;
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

		internal static string ApplicationUrl(AppModel application) => $"/applications/{application.LocalId}/{application.StartupPage}";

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

				return Results.Content(ApplicationUrl(needOpenApp), contentType: "text/plain");
			});
			app.MapPost("opendrawer", (HttpContext httpContext) => {
				var defaultApp = m_internal.Apps.FirstOrDefault();
				if (defaultApp is null) return Results.BadRequest();

				return Results.Content(ApplicationUrl(defaultApp), contentType: "text/plain");
			});
			app.MapPost("closeapp", (HttpContext httpContext, string appId) => {
				var defaultApp = m_internal.Apps.FirstOrDefault();
				if (defaultApp is null) return Results.BadRequest();

				m_internal.CloseApp(appId);

				return Results.Content(ApplicationUrl(defaultApp), contentType: "text/plain");
			});

			//Key value routes
			app.MapGet("getkeyvalue", (HttpContext httpContext, [FromQuery] string key, [FromQuery] string appId) => {
				return Results.Json(m_internal.GetKeyValue(key, appId), AppJsonSerializerContext.Default);
			});
			app.MapPost("setkeyvalue", (HttpContext httpContext, [FromQuery] string key, [FromQuery] string appId, [FromBody] string value) => {
				try {
					m_internal.SetKeyValue(key, appId, value);
					return Results.Json(true, AppJsonSerializerContext.Default);
				}
				catch (Exception exception) {
					GlobalLogger.Error(exception.Message);
					return Results.Json(false, AppJsonSerializerContext.Default);
				}
			});
			app.MapDelete("removekeyvalue", (HttpContext httpContext, [FromQuery] string key, [FromQuery] string appId) => {
				try {
					return Results.Json(m_internal.DeleteKeyValue(key, appId), AppJsonSerializerContext.Default);
				}
				catch (Exception exception) {
					GlobalLogger.Error(exception.Message);
					return Results.Json(false, AppJsonSerializerContext.Default);
				}
			});
			app.MapPost("runsharedata", (HttpContext httpContext, [FromBody] ShareModel model) => {
				try {
					var needOpenApp = m_internal.Apps.FirstOrDefault(a => a.ShareTypes.Any(b => b == model.ShareType));
					if (needOpenApp is null) return Results.NotFound();

					var id = m_internal.AddShareData(model.ShareType, model.Content, model.Attachments, needOpenApp.Id);
					var host = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
					return Results.Json(host + ApplicationUrl(needOpenApp) + "?shareid=" + id, AppJsonSerializerContext.Default);
				}
				catch (Exception exception) {
					GlobalLogger.Error(exception.Message);
					return Results.InternalServerError();
				}
			});
			app.MapDelete("getsharedata", (HttpContext httpContext, [FromQuery] string id, [FromQuery] string appId) => {
				try {
					return Results.Json(m_internal.GetShareData(id, appId), AppJsonSerializerContext.Default);
				}
				catch (Exception exception) {
					GlobalLogger.Error(exception.Message);
					return Results.Json(false, AppJsonSerializerContext.Default);
				}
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

		internal static IEnumerable<string> GetAppIds() {
			if (m_internal is null) throw new Exception("m_internal is null");

			return m_internal.Apps.Select(a => a.LocalId);
		}

		internal static AppModel? GetDrawerApp() => m_internal?.Apps.FirstOrDefault();

	}


	internal sealed class AppApisInternal {

		internal string m_appFolder = "";

		internal List<AppModel> m_apps = [];

		internal readonly ConcurrentDictionary<string, DeveloperApplicationContext> m_appsContexts = new ConcurrentDictionary<string, DeveloperApplicationContext>();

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

			var appApiTemplate = Encoding.UTF8.GetString(ms.ToArray());

			foreach (var application in applicationFolders) {
				var appName = application.Name;

				var manifestPath = Path.Combine(m_appFolder, appName, "webapp.json");
				if (!File.Exists(manifestPath)) continue;


				var manifestJson = File.ReadAllText(manifestPath);
				var manifestModel = JsonSerializer.Deserialize(manifestJson, AppJsonSerializerContext.Default.AppManifestModel);
				if (manifestModel is null) continue;

				var appApi = Path.Combine(m_appFolder, appName, "appapi.js");
				if (File.Exists(appApi)) File.Delete(appApi);
				await File.WriteAllTextAsync(appApi, appApiTemplate.Replace("const appIdentifier = '';", $"const appIdentifier = '{manifestModel.Id}';"));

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
					ShareTypes = manifestModel.ShareTypes.ToArray(),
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

		internal void LazyLoadApplicationContext(string appId) {
			if (!m_appsContexts.ContainsKey(appId)) {
				m_appsContexts[appId] = new DeveloperApplicationContext();
				//TODO: read from disk saved data
			}
		}

		internal string GetKeyValue(string key, string appId) {
			LazyLoadApplicationContext(appId);

			if (m_appsContexts.TryGetValue(appId, out var context)) {
				if (context.KeyValue.TryGetValue(key, out var item)) {
					return item;
				}
			}

			return "";
		}

		internal void SetKeyValue(string key, string appId, string value) {
			LazyLoadApplicationContext(appId);

			if (m_appsContexts.TryGetValue(appId, out var context)) {
				context.KeyValue[key] = value;
			}
		}

		internal bool DeleteKeyValue(string key, string appId) {
			LazyLoadApplicationContext(appId);

			if (m_appsContexts.TryGetValue(appId, out var context)) {
				return context.KeyValue.Remove(key, out _);
			}

			return true;
		}

		internal ShareContent? GetShareData(string key, string appId) {
			LazyLoadApplicationContext(appId);

			if (m_appsContexts.TryGetValue(appId, out var context)) {
				if (context.Shares.TryGetValue(key, out var share)) {
					return share;
				}
			}

			return null;
		}

		internal string AddShareData(string shareType, string content, IEnumerable<string> attachments, string appId) {
			LazyLoadApplicationContext(appId);

			var id = Guid.NewGuid().ToString();
			if (m_appsContexts.TryGetValue(appId, out var context)) {
				context.Shares.Add(id, new ShareContent(content, attachments));
			}

			return id;
		}

		internal void CloseApp(string appId) {
			if (m_appsContexts.ContainsKey(appId)) {
				m_appsContexts.Remove(appId, out _);
			}
		}

	}

}
