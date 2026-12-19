namespace Nikki.Reflection.Interface
{
	/// <summary>
	/// A manager that can tell what it could not read at all when the file was loaded.
	/// </summary>
	public interface ILoadWarning
	{
		/// <summary>
		/// What could not be read at all when the file was loaded, or null when everything was read.
		/// </summary>
		string LoadWarning { get; }
	}
}
