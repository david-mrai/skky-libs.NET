using System;
using skky.Types;
using Xunit;

namespace skky.Tests
{
    public class ReturnStatusTests
    {
        [Fact]
        public void Constructor_KeepsCodeAndMessage()
        {
            foreach (var rs in new[] { new ReturnStatus(-5, "failed"), new ReturnStatusWithoutObject(-5, "failed") })
            {
                Assert.Equal(-5, rs.code);
                Assert.Equal(new[] { "failed" }, rs.err);
                Assert.True(rs.HasErrors());
            }
        }

        [Fact]
        public void AddExceptionErrorMessage_WithoutStatus_ReturnsErrorCode()
        {
            Assert.Equal(-1, ReturnStatus.AddExceptionErrorMessage(null, new Exception("failed")).code);
        }
    }
}
