using System.Security;

namespace WebApplaud.ApplicationApis {

	/// <summary>
	/// Class contains data for runned application
	/// </summary>
	internal class ApplicationContext {

		/// <summary>
		/// Key value.
		/// </summary>
		internal Dictionary<string, string> KeyValue { get; set; } = new Dictionary<string, string>();

		/// <summary>
		/// Secrets.
		/// </summary>
		internal Dictionary<string, SecureString> Secrets { get; set; } = new Dictionary<string, SecureString>();

	}

}
