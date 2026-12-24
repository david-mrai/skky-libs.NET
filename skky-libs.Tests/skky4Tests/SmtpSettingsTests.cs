#if !NET48
using skky.util;
using System;
using System.IO;
using System.Net;
using Xunit;

namespace skky.Tests
{
	public class SmtpSettingsTests
	{
		private const string Smtp = "<smtp from=\"a@example.com\"><network host=\"mail.example.com\" port=\"587\" userName=\"user\" password=\"secret\" /></smtp>";

		[Theory]
		[InlineData(Smtp, null)]
		[InlineData("<smtp configSource=\"Smtp.config\" />", Smtp)]
		public void SettingsComeFromTheConfigFileOrItsConfigSource(string section, string source)
		{
			string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			try
			{
				string file = Path.Combine(directory, "app.config");
				File.WriteAllText(file, "<configuration><system.net><mailSettings>" + section + "</mailSettings></system.net></configuration>");
				if (null != source)
					File.WriteAllText(Path.Combine(directory, "Smtp.config"), source);

				var settings = SmtpSettings.Load(file);
				Assert.Equal("a@example.com", settings.From);
				using (var client = settings.CreateClient())
				{
					Assert.Equal("mail.example.com", client.Host);
					Assert.Equal(587, client.Port);
					Assert.Equal("secret", ((NetworkCredential)client.Credentials).Password);
				}
			}
			finally
			{
				Directory.Delete(directory, true);
			}
		}
	}
}
#endif
