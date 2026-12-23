using System.IO;
using Xunit;
using skky.util;

namespace skky.Tests.skky4Tests
{
    /// <summary>
    /// Results that must be the same on .NET Framework and .NET 10, such as stored password hashes
    /// </summary>
    public class FrameworkParityTests
    {
        // MD5 of "caf\u00e9" in Windows-1252, the ANSI code page of Western systems.
        private const string AnsiHash = "961f50f6282239d09e48f812c1ca7276";

        [Fact]
        public void EncryptPasswordMD5Ascii_UsesAnsiCodePage()
        {
            Assert.Equal(AnsiHash, util.Security.EncryptPasswordMD5Ascii("caf\u00e9"));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1252)]
        public void Encode_SupportsWindowsCodePages(int codePage)
        {
            Assert.Equal(new byte[] { 0x63, 0x61, 0x66, 0xE9 }, "caf\u00e9".Encode(codePage));
        }

        [Fact]
        public void GetString_ReadsWindowsCodePage()
        {
            using (var stream = new MemoryStream(new byte[] { 0x63, 0x61, 0x66, 0xE9 }))
                Assert.Equal("caf\u00e9", StreamHelper.GetString(stream, 1252));
        }

        [Fact]
        public void EncryptString_RoundTrips()
        {
            string encrypted = util.Security.EncryptString("caf\u00e9", "passphrase");

            Assert.Equal("caf\u00e9", util.Security.DecryptString(encrypted, "passphrase"));
        }
    }
}
