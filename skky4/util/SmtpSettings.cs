using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Xml.Linq;

namespace skky.util
{
	/// <summary>
	/// Reads system.net/mailSettings/smtp from the application config file, which SmtpClient no longer does on .NET 10.
	/// </summary>
	public class SmtpSettings
	{
		public string From { get; private set; }

		private XElement smtp;

		public static SmtpSettings Load()
		{
			return Load(ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath);
		}

		public static SmtpSettings Load(string configFile)
		{
			var smtp = XDocument.Load(configFile).Root?.Element("system.net")?.Element("mailSettings")?.Element("smtp");
			if (null == smtp)
				throw new ConfigurationErrorsException("No system.net/mailSettings/smtp section found in " + configFile + ".");

			// The section can be in a file of its own, next to the config file.
			var source = (string)smtp.Attribute("configSource");
			if (!string.IsNullOrEmpty(source))
				smtp = XDocument.Load(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(configFile)), source)).Root;

			return new SmtpSettings { smtp = smtp, From = (string)smtp.Attribute("from") };
		}

		public SmtpClient CreateClient()
		{
			var client = new SmtpClient();

			var deliveryMethod = (string)smtp.Attribute("deliveryMethod");
			if (null != deliveryMethod)
				client.DeliveryMethod = (SmtpDeliveryMethod)Enum.Parse(typeof(SmtpDeliveryMethod), deliveryMethod, true);

			var pickup = (string)smtp.Element("specifiedPickupDirectory")?.Attribute("pickupDirectoryLocation");
			if (null != pickup)
				client.PickupDirectoryLocation = pickup;

			var network = smtp.Element("network");
			if (null != network)
			{
				client.Host = (string)network.Attribute("host");
				client.Port = (int?)network.Attribute("port") ?? 25;
				client.EnableSsl = (bool?)network.Attribute("enableSsl") ?? false;

				var userName = (string)network.Attribute("userName");
				if ((bool?)network.Attribute("defaultCredentials") ?? false)
					client.UseDefaultCredentials = true;
				else if (!string.IsNullOrEmpty(userName))
					client.Credentials = new NetworkCredential(userName, (string)network.Attribute("password"), (string)network.Attribute("clientDomain"));
			}

			return client;
		}
	}
}
