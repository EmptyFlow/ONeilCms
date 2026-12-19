namespace WebApplaudDeveloper.Models {

	public record FolderRootShortModel {

		public string Identifier { get; init; } = "";

		public string Title { get; init; } = "";

		public IEnumerable<string> Tags { get; init; } = Enumerable.Empty<string>();

		public bool IsAppFolder() => Tags.Any(a => a == "app");

		public bool IsCommonFolder() => Tags.Any(a => a == "common");

	}

}
