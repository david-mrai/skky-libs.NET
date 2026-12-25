using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using skky.web;
using Xunit;

namespace skky.Tests
{
    public class JsonRequestorTests
    {
        /// <summary>
        /// Calls Request against a server on this computer that answers with the status and what it received.
        /// </summary>
        private static string Request(string json, HttpStatusCode status)
        {
            return Call(url => JsonRequestor.Request(url, json), status);
        }

        private static string Call(Func<string, string> call, HttpStatusCode status)
        {
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            string url = "http://localhost:" + ((IPEndPoint)probe.LocalEndpoint).Port + "/";
            probe.Stop();

            using (var server = new HttpListener())
            {
                server.Prefixes.Add(url);
                server.Start();
                var answer = Task.Run(() =>
                {
                    var context = server.GetContext();
                    string body = new StreamReader(context.Request.InputStream).ReadToEnd();
                    context.Response.StatusCode = (int)status;
                    using (var writer = new StreamWriter(context.Response.OutputStream))
                        writer.Write(context.Request.HttpMethod + " " + context.Request.ContentType + " " + body);
                });

                string text = call(url);
                Assert.True(answer.Wait(TimeSpan.FromSeconds(10)));

                return text;
            }
        }

        [Fact]
        public void Request_ReturnsTheResponse()
        {
            Assert.Equal("POST application/json {\"name\":\"Zoë\"}", Request("{\"name\":\"Zoë\"}", HttpStatusCode.OK));
        }

        [Fact]
        public void Request_ReportsServerErrors()
        {
            Assert.Throws<WebException>(() => Request("{}", HttpStatusCode.InternalServerError));
        }

        [Fact]
        public void RequestOrig_PostsWithoutContent()
        {
            Assert.Equal("POST  ", Call(JsonRequestor.RequestOrig, HttpStatusCode.OK));
        }

        [Fact]
        public void DownloadFile_SavesTheResponse()
        {
            string path = Path.GetTempFileName();
            try
            {
                Func<string, string> download = url =>
                {
                    skky.util.StreamHelper.DownloadFile(url, path);
                    return File.ReadAllText(path);
                };

                Assert.Equal("GET  ", Call(download, HttpStatusCode.OK));
                Assert.Throws<WebException>(() => Call(download, HttpStatusCode.NotFound));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
