using System.IO;
using System.Net.Http;
using System.Text;

namespace skky.web
{
	public static class JsonRequestor
	{
		public static string RequestOrig(string url)
		{
			skky.util.OutboundGuard.Check(url);

			using (var request = new HttpRequestMessage(HttpMethod.Post, url))
				return GetText(request);
		}
		public static string Request(string url, string json)
		{
			skky.util.OutboundGuard.Check(url);

			using (var request = new HttpRequestMessage(HttpMethod.Post, url))
			{
				request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(json ?? string.Empty));
				request.Content.Headers.TryAddWithoutValidation("Content-Type", HttpRequestOptions.CONST_ContentTypeJson);

				return GetText(request);
			}
		}

		private static string GetText(HttpRequestMessage request)
		{
			using (var response = WebClientHelper.Send(request))
			using (var reader = new StreamReader(response.Content.ReadAsStream()))
				return reader.ReadToEnd();
		}
	}
}
