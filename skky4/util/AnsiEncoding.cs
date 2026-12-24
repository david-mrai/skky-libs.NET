using System.Text;

namespace skky.util
{
	/// <summary>
	/// Gets encodings by code page the way .NET Framework does. On .NET 11, Encoding.Default is always UTF-8
	/// and the Windows code pages are unknown until their provider is registered.
	/// </summary>
	internal static class AnsiEncoding
	{
#if NET
		static AnsiEncoding()
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
		}
#endif

		/// <summary>
		/// The ANSI code page of the system, which is what Encoding.Default is on .NET Framework.
		/// </summary>
		public static Encoding Default
		{
			get { return Get(0); }
		}

		public static Encoding Get(int codePage)
		{
			return Encoding.GetEncoding(codePage);
		}
	}
}
