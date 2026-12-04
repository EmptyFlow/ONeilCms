namespace WebApplaudDeveloper.Models {

	public record ShareModel {

		public string ShareType { get; init; } = "";

		public string Content { get; init; } = "";

		public IEnumerable<string> Attachments { get; init; } = Enumerable.Empty<string>();

	}

}
