using System.IO;
using System.Net;

namespace skky.web
{
	public static class JsonRequestor
	{
		public static string RequestOrig(string url)
		{
			skky.util.OutboundGuard.Check(url);

			var request = WebRequest.Create(url);
			//request.ContentType = "application/json; charset=utf-8";
			request.Method = WebRequestMethods.Http.Post;
			//request.Accept = "application/json";

			string text;
			var response = (HttpWebResponse)request.GetResponse();

			using (var sr = new StreamReader(response.GetResponseStream()))
			{
				text = sr.ReadToEnd();
			}

			return text;
		}
		public static string Request(string url, string json)
		{
			skky.util.OutboundGuard.Check(url);

			var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			httpWebRequest.ContentType = HttpRequestOptions.CONST_ContentTypeJson;
			httpWebRequest.Method = HttpRequestOptions.CONST_Post;

			using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
				streamWriter.Write(json);

			using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
			using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
				return streamReader.ReadToEnd();
		}
	}
}
