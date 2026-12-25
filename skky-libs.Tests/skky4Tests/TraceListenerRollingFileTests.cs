using System;
using System.IO;
using skky.util;
using Xunit;

namespace skky.Tests
{
	public class TraceListenerRollingFileTests : IDisposable
	{
		private readonly string root = Path.Combine(Path.GetTempPath(), "skky-log-" + Guid.NewGuid().ToString("N"));

		public TraceListenerRollingFileTests()
		{
			Directory.CreateDirectory(root);
		}

		public void Dispose()
		{
			Directory.Delete(root, true);
		}

		private static void Log(string pattern, string message)
		{
			using (var listener = new TraceListenerRollingFile(pattern))
			{
				listener.WriteLine(message);
				listener.Close();
			}
		}

		[Theory]
		[InlineData("")]
		[InlineData(@"missing\deeper")]
		public void WritesToTheFolder_WhetherItExistsOrNot(string folder)
		{
			string directory = Path.Combine(root, folder);

			Log(Path.Combine(directory, "Test_{yyyyMMdd_HH}.log"), "a message");

			string file = Assert.Single(Directory.GetFiles(directory, "Test_*.log"));
			Assert.Contains("a message", File.ReadAllText(file));
		}

		[Fact]
		public void DoesNotThrow_WhenTheFolderCannotBeCreated()
		{
			// A file is in the way.
			string blocker = Path.Combine(root, "blocker");
			File.WriteAllText(blocker, "not a folder");

			Log(Path.Combine(blocker, "sub", "Test_{yyyyMMdd_HH}.log"), "a message");

			Assert.Equal("not a folder", File.ReadAllText(blocker));
			Assert.Single(Directory.GetFileSystemEntries(root));
		}
	}
}
