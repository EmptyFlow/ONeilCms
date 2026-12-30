using Microsoft.AspNetCore.Mvc;
using WebApplaudDeveloper.Models;

namespace WebApplaudDeveloper.ApplicationApis {

	public static class FolderApi {

		public static void RegisterRoutes(WebApplication app, string dataRoot) {
			var commonFolder = Path.Combine(dataRoot, "common").Replace("\\", "/");
			var appsFolder = Path.Combine(dataRoot, "apps").Replace("\\", "/");

			if (!Directory.Exists(commonFolder)) Directory.CreateDirectory(commonFolder);
			if (!Directory.Exists(appsFolder)) Directory.CreateDirectory(appsFolder);

			var commonFolderModel = new FolderRootShortModel { Id = "common", Name = "Common Folder", Tags = ["common"] };

			var appFolderModels = new Dictionary<string, FolderRootShortModel>();
			foreach (var appId in AppApis.GetAppIds()) {
				var appPath = Path.Combine(appsFolder, appId);
				if (!Directory.Exists(appPath)) Directory.CreateDirectory(appPath);

				appFolderModels.Add(appId, new FolderRootShortModel { Id = appId, Name = "App Folder", Tags = ["app"] });
			}

			app.MapGet($"folderroots", (HttpContext httpContext, string appId) => {
				var roots = new List<FolderRootShortModel> { commonFolderModel };
				if (!appFolderModels.ContainsKey(appId)) return Results.BadRequest();

				roots.Add(appFolderModels[appId]);

				return Results.Json(roots, AppJsonSerializerContext.Default);
			});
			app.MapGet($"getparentfolder", ([FromQuery] string appId, [FromQuery] string rootId, [FromQuery] string id) => {
				if (string.IsNullOrEmpty(id)) return Results.BadRequest();

				var root = GetFolderRoot(rootId, appId);
				if (root is null) return Results.NotFound();

				var rootPath = root.IsAppFolder() ? Path.Combine(appsFolder, root.Id).Replace("\\", "/") : commonFolder;
				var fullPath = Path.Combine(rootPath, id).Replace("\\", "/");
				if (!Directory.Exists(fullPath)) return Results.Content("null", "application/json");

				var index = fullPath.LastIndexOf('/');
				if (fullPath == rootPath) return Results.Content("null", "application/json");

				var parentFolder = fullPath.Substring(0, index);

				if (parentFolder == rootPath) return Results.Content("null", "application/json");

				return Results.Json(new FolderItemModel { Name = parentFolder.Replace(rootPath, ""), Id = parentFolder, Size = 0 }, AppJsonSerializerContext.Default);
			});
			app.MapGet($"folderitems", (HttpContext httpContext, [FromQuery] string appId, [FromQuery] string rootId, [FromQuery] string? id = default) => {
				var root = GetFolderRoot(rootId, appId);
				if (root is null) return Results.NotFound();

				var rootPath = root.IsAppFolder() ? Path.Combine(appsFolder, root.Id) + "/" : commonFolder + "/";

				//get root common folder
				if (string.IsNullOrEmpty(id)) {
					var directory = new DirectoryInfo(rootPath);
					var files = directory.GetFiles()
						.Select(a => new FolderItemModel { Name = a.Name, Id = a.FullName.Replace("\\", "/").Replace(rootPath, ""), Size = a.Length })
						.ToArray();
					var folders = directory.GetDirectories()
						.Select(a => new FolderItemModel { Name = a.Name, Id = a.FullName.Replace("\\", "/").Replace(rootPath, ""), Size = 0 })
						.ToArray();
					return Results.Json(new FolderItemsModel { Files = files, Folders = folders }, AppJsonSerializerContext.Default);
				}
				else {
					var subPath = Path.Combine(rootPath, id);
					if (!Directory.Exists(subPath)) Results.NotFound();

					var directory = new DirectoryInfo(subPath);
					var files = directory.GetFiles()
						.Select(a => new FolderItemModel { Name = a.Name, Id = a.FullName.Replace("\\", "/").Replace(rootPath, ""), Size = a.Length })
						.ToArray();
					var folders = directory.GetDirectories()
						.Select(a => new FolderItemModel { Name = a.Name, Id = a.FullName.Replace("\\", "/").Replace(rootPath, ""), Size = files.Any() ? files.Sum(b => b.Size) : 0 })
						.ToArray();
					return Results.Json(new FolderItemsModel { Files = files, Folders = folders }, AppJsonSerializerContext.Default);
				}
			});
			app.MapGet($"file", (HttpContext httpContext, [FromQuery] string appId, [FromQuery] string rootId, [FromQuery] string id) => {
				var root = GetFolderRoot(rootId, appId);
				if (root is null) return Results.NotFound();

				var rootPath = root.IsAppFolder() ? Path.Combine(appsFolder, root.Id) + "/" : commonFolder + "/";

				var filePath = Path.Combine(rootPath, id);
				if (!File.Exists(filePath)) return Results.NotFound();

				var mimeType = FolderInitiator.GetMimeTypeForFileExtension(filePath);
				var fileName = Path.GetFileName(filePath);

				var stream = File.OpenRead(filePath);
				return Results.File(stream, contentType: mimeType, enableRangeProcessing: true, fileDownloadName: fileName);
			});
			app.MapPost($"settextcontext", async (HttpContext httpContext, [FromQuery] string appId, [FromQuery] string rootId, [FromQuery] string id, [FromBody] string content, CancellationToken cancellationToken) => {
				var root = GetFolderRoot(rootId, appId);
				if (root is null) return Results.NotFound();

				var rootPath = root.IsAppFolder() ? Path.Combine(appsFolder, root.Id) + "/" : commonFolder + "/";

				var filePath = Path.Combine(rootPath, id);
				if (!File.Exists(filePath)) return Results.NotFound();

				await File.WriteAllTextAsync(filePath, content, cancellationToken);
				return Results.Content("true", contentType: "application/json");
			});
			app.MapPost($"createfile", async (
				HttpContext httpContext,
				[FromQuery] string appId,
				[FromQuery] string rootId,
				[FromQuery] string? id,
				[FromBody] string name,
				CancellationToken cancellationToken) => {
				var root = GetFolderRoot(rootId, appId);
				if (root is null) return Results.NotFound();

				var rootPath = root.IsAppFolder() ? Path.Combine(appsFolder, root.Id) + "/" : commonFolder + "/";

				var filePath = id is not null ? Path.Combine(rootPath, id) : rootPath;
				if (!Directory.Exists(filePath)) return Results.BadRequest();

				var fullPath = Path.Combine(filePath, name);

				await File.WriteAllTextAsync(fullPath, "", cancellationToken);

				return Results.Json(new FolderItemModel { Name = name, Size = 0, Id = fullPath.Replace("\\", "/").Replace(rootPath, "") }, AppJsonSerializerContext.Default);
			});

			FolderRootShortModel? GetFolderRoot(string identifier, string appId) {
				if (commonFolderModel.Id == identifier) return commonFolderModel;

				if (appFolderModels.TryGetValue(appId, out var appFolder)) {
					if (appFolder.Id == identifier) return appFolder;
				}

				return null;
			}
		}

	}

}
