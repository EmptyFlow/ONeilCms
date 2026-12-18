namespace WebApplaudDeveloper.Models
{

	public sealed record FolderItemModel
	{

		public required string Name { get; init; } = "";

		public required string Id { get; init; } = "";

		public required long Size { get; init; } = 0;

	}

}
