using System;
using System.Net.Mail;

namespace skky.util
{
	/// <summary>
	/// Lets an application decide which systems this library may contact. Everything here that opens a connection
	/// or sends an email asks first. Without checks everything is allowed.
	/// </summary>
	public static class OutboundGuard
	{
		private sealed class Checks
		{
			public Action<string> Url;
			public Action<SmtpClient, MailMessage> Email;
		}

		private static volatile Checks checks;

		public static bool IsEnabled
		{
			get { return null != checks; }
		}

		/// <summary>
		/// Turns the checks on for the whole process. They cannot be turned off again.
		/// </summary>
		/// <param name="checkUrl">Throws if the address may not be contacted.</param>
		/// <param name="checkEmail">Throws if the email may not be sent.</param>
		public static void Enable(Action<string> checkUrl, Action<SmtpClient, MailMessage> checkEmail)
		{
			if (null == checkUrl)
				throw new ArgumentNullException("checkUrl");
			if (null == checkEmail)
				throw new ArgumentNullException("checkEmail");

			checks = new Checks { Url = checkUrl, Email = checkEmail };
		}

		public static void Check(string url)
		{
			var current = checks;
			if (null != current)
				current.Url(url);
		}

		public static void Check(SmtpClient client, MailMessage msg)
		{
			var current = checks;
			if (null != current)
				current.Email(client, msg);
		}
	}
}
