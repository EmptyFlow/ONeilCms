using System.Collections.Concurrent;
using System.Security;

namespace WebApplaudDeveloper.ApplicationApis {

	/// <summary>
	/// Class contains data for runned application
	/// </summary>
	internal class DeveloperApplicationContext {

		/// <summary>
		/// Key value.
		/// </summary>
		internal ConcurrentDictionary<string, string> KeyValue { get; set; } = new ConcurrentDictionary<string, string>();

		/// <summary>
		/// Secrets.
		/// </summary>
		internal Dictionary<string, SecureString> Secrets { get; set; } = new Dictionary<string, SecureString>();

		/// <summary>
		/// Share contents.
		/// </summary>
		internal Dictionary<string, ShareContent> Shares { get; set; } = new Dictionary<string, ShareContent>();

	}

	internal record ShareContent(string Content, IEnumerable<string> Attachments);

}
