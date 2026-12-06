using System.Text.Json.Serialization;

namespace WebApplaudDeveloper.Models {

	internal record AppManifestModelDownload {

		[JsonPropertyName("type")]
		public string Type { get; set; } = "";

		[JsonPropertyName("url")]
		public string Url { get; set; } = "";

	}

	internal record AppManifestModel {

		[JsonPropertyName("identifier")]
		public required string Id { get; init; } = "";

		[JsonPropertyName("appIcon")]
		public string Icon { get; init; } = "";

		[JsonPropertyName("manifestUrl")]
		public string ManifestUrl { get; init; } = "";

		[JsonPropertyName("downloadUrls")]
		public IEnumerable<AppManifestModelDownload> DownloadUrls { get; init; } = Enumerable.Empty<AppManifestModelDownload>();

		[JsonPropertyName("factors")]
		public IEnumerable<string> Factors { get; init; } = Enumerable.Empty<string>();

		[JsonPropertyName("developers")]
		public IEnumerable<string> Developers { get; init; } = Enumerable.Empty<string>();

		[JsonPropertyName("title")]
		public IDictionary<string, string> Titles { get; init; } = new Dictionary<string, string>();

		[JsonPropertyName("startupPage")]
		public string StartupPage { get; set; } = "";

		[JsonPropertyName("shareTypes")]
		public IEnumerable<string> ShareTypes { get; set; } = Enumerable.Empty<string>();

	}

}
