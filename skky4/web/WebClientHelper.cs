using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace skky.web
{
	/// <summary>
	/// Sends web requests the way HttpWebRequest did: no cookies, a limit of 100 seconds, and a WebException if it fails.
	/// The caller checks the address with OutboundGuard first.
	/// </summary>
	internal static class WebClientHelper
	{
		private static readonly HttpClient client = CreateClient(false);
		private static readonly HttpClient clientWithCredentials = CreateClient(true);

		private static HttpClient CreateClient(bool useDefaultCredentials)
		{
			var handler = new SocketsHttpHandler
			{
				UseCookies = false,
				// Notice address changes. Without this, a connection can stay open as long as the program runs.
				PooledConnectionLifetime = TimeSpan.FromMinutes(5),
			};
			if (useDefaultCredentials)
				handler.Credentials = CredentialCache.DefaultCredentials;

			return new HttpClient(handler);
		}

		public static HttpResponseMessage Send(HttpRequestMessage request, bool useDefaultCredentials = false)
		{
			HttpResponseMessage response = null;
			try
			{
				response = (useDefaultCredentials ? clientWithCredentials : client).Send(request, HttpCompletionOption.ResponseHeadersRead);

				return response.EnsureSuccessStatusCode();
			}
			catch (HttpRequestException ex)
			{
				response?.Dispose();
				throw new WebException(ex.Message, ex);
			}
			catch (TaskCanceledException ex)
			{
				throw new WebException(ex.Message, ex, WebExceptionStatus.Timeout, null);
			}
		}
	}
}
