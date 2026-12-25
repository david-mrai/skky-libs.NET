using System.IO;
using System.Linq;
using System.Linq.Expressions;
using Xunit;
using skky.util;

namespace skky.Tests.skky4Tests
{
    /// <summary>
    /// Results that must be the same on .NET Framework and .NET 11, such as stored password hashes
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

        // The expected values of the next two tests were computed on .NET Framework.
        [Fact]
        public void Hashes_StayTheSame()
        {
            const string text = "caf\u00e9 1";

            Assert.Equal("A8-42-9C-E5-8F-18-DD-1A-CF-8F-82-C3-2E-34-9E-F3", text.HashString());
            Assert.True(text.CompareHashString("caf\u00e9 1"));
            Assert.False(text.CompareHashString("caf\u00e9 2"));
            Assert.Equal("vxX9O25HEOt2OlOgCLYQJamDN4Y=", util.Security.HashPassword(text));
            Assert.Equal("qEKc5Y8Y3RrPj4LDLjSe8w==", util.Security.HashPasswordMD5(text));
            Assert.Equal("DB-20-2F-45-B0-09-09-B3-AE-0C-9F-E3-93-A4-D2-4F", util.Security.EncryptPasswordMD5AsciiWithDashes(text));
            Assert.Equal("c5a88277ce9fe3177f733ec85cbea23c", skky.Types.SkkyRepository.CreateMD5(text));
        }

        [Fact]
        public void EncryptedText_StaysTheSame()
        {
            Assert.Equal("q/pvwIn7c/4=", util.Security.EncryptString("caf\u00e9 1", "passphrase"));
            Assert.Equal("caf\u00e9 1", util.Security.DecryptString("q/pvwIn7c/4=", "passphrase"));
            Assert.Equal("oBvOtscjIYdqnY6tdGVLpg==", Westwind.Tools.wwEncrypt.EncryptString("hello world", "passphrase"));
            Assert.Equal("hello world", Westwind.Tools.wwEncrypt.DecryptString("oBvOtscjIYdqnY6tdGVLpg==", "passphrase"));
        }

        // Grid searches. string.Contains has more overloads on .NET 11.
        [Theory]
        [InlineData("cn", "Pi one,Pi two")]
        [InlineData("nc", "Fan")]
        [InlineData("in", "Pi one,Pi two")]
        [InlineData("ni", "Fan")]
        public void Lambda_FindsTextInsideStrings(string operation, string expected)
        {
            var rows = new[] { new { name = "Pi one" }, new { name = "Fan" }, new { name = "Pi two" } }.AsQueryable();
            var parameter = Expression.Parameter(rows.ElementType, "p");
            var condition = rows.Lambda(parameter, "name", "Pi", operation);
            var where = Expression.Call(typeof(Queryable), "Where", new[] { rows.ElementType }, rows.Expression, Expression.Lambda(condition, parameter));

            Assert.Equal(expected, string.Join(",", rows.Provider.CreateQuery<dynamic>(where).AsEnumerable().Select(x => (string)x.name)));
        }
    }
}
