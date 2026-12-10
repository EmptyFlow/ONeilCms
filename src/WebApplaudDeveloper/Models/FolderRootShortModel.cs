namespace WebApplaudDeveloper.Models {

	public record FolderRootShortModel {

		public string Identifier { get; init; } = "";

		public string Title { get; init; } = "";

		public IEnumerable<string> Tags { get; init; } = Enumerable.Empty<string>();

	}

}
