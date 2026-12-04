using System.Text.Json.Serialization;
using WebApplaudDeveloper.ApplicationApis;
using WebApplaudDeveloper.Models;

namespace WebApplaudDeveloper {

	[JsonSerializable(typeof(FolderItemsModel))]
	[JsonSerializable(typeof(AppManifestModel))]
	[JsonSerializable(typeof(List<AppDrawerModel>))]
	[JsonSerializable(typeof(string))]
	[JsonSerializable(typeof(bool))]
	[JsonSerializable(typeof(ShareContent))]
	[JsonSerializable(typeof(ShareModel))]
	[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
	internal partial class AppJsonSerializerContext : JsonSerializerContext
	{
	}

}
