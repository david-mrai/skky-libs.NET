using System;
using System.Net.Mail;
using skky.util;
using skky.web;
using Xunit;

namespace skky.Tests
{
    /// <summary>
    /// The checks cannot be turned off again, so these only refuse a host that no other test uses.
    /// </summary>
    public class OutboundGuardTests
    {
        private const string BlockedHost = "blocked.invalid";

        private sealed class BlockedException : Exception { }

        public OutboundGuardTests()
        {
            OutboundGuard.Enable(
                url => { if (new Uri(url).Host == BlockedHost) throw new BlockedException(); },
                (client, msg) =>
                {
                    foreach (var address in msg.To)
                        if (address.Host == BlockedHost) throw new BlockedException();
                });
        }

        [Fact]
        public void RefusesWebRequestsBeforeConnecting()
        {
            string url = "http://" + BlockedHost + "/";

            Assert.Throws<BlockedException>(() => JsonRequestor.Request(url, "{}"));
            Assert.Throws<BlockedException>(() => JsonRequestor.RequestOrig(url));
            Assert.Throws<BlockedException>(() => StreamHelper.DownloadFile(url, "unused.tmp"));
        }

        [Fact]
        public void RefusesEmailByRecipient()
        {
            using (var msg = new MailMessage("a@allowed.invalid", "b@" + BlockedHost))
                Assert.Throws<BlockedException>(() => OutboundGuard.Check(new SmtpClient("localhost"), msg));

            using (var msg = new MailMessage("a@allowed.invalid", "b@allowed.invalid"))
                OutboundGuard.Check(new SmtpClient("localhost"), msg);
        }

        [Fact]
        public void NeedsBothChecks()
        {
            Assert.Throws<ArgumentNullException>(() => OutboundGuard.Enable(null, (client, msg) => { }));
            Assert.Throws<ArgumentNullException>(() => OutboundGuard.Enable(url => { }, null));
            Assert.True(OutboundGuard.IsEnabled);
        }
    }
}
