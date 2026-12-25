using System;
using skky.Types;
using skky.util;
using Xunit;

namespace skky.Tests.skky4Tests
{
    public class DateTests
    {
        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 1)]
        [InlineData(3, 1)]
        [InlineData(4, 4)]
        [InlineData(5, 4)]
        [InlineData(6, 4)]
        [InlineData(7, 7)]
        [InlineData(8, 7)]
        [InlineData(9, 7)]
        [InlineData(10, 10)]
        [InlineData(11, 10)]
        [InlineData(12, 10)]
        public void QuarterRangesStartAtTheQuarter(int month, int quarterMonth)
        {
            // The last moment of the month, so that a shorter month before it is also tested.
            var now = new DateTime(2026, month, 1).AddMonths(1).AddSeconds(-1);
            var quarter = new DateTime(2026, quarterMonth, 1);

            Assert.Equal(quarter, DateTimeHelper.FirstDayOfQuarter(now));

            var toDate = Quarters("todate", 1);
            Assert.Equal(quarter, toDate.GetStartDateTimeWithNull(now));
            Assert.Equal(now.Date, toDate.GetEndDateTimeWithNull(now));
            Assert.Equal(quarter.AddMonths(-3), Quarters("todate", 2).GetStartDateTimeWithNull(now));

            var previous = Quarters("previous", 1);
            Assert.Equal(quarter.AddMonths(-3), previous.GetStartDateTimeWithNull(now));
            Assert.Equal(quarter, previous.GetEndDateTimeWithNull(now));
            Assert.Equal(quarter.AddMonths(-12), Quarters("previous", 4).GetStartDateTimeWithNull(now));
        }

        [Theory]
        [InlineData(0, "")]
        [InlineData(250, "250ms")]
        [InlineData(5_000, "5s 0ms")]
        [InlineData(65_000, "1m 5s 0ms")]
        [InlineData(3_900_000, "1h 5m 0s 0ms")]
        [InlineData(7_200_000, "2h 0m 0s 0ms")]
        [InlineData(93_784_005, "26h 3m 4s 5ms")]
        public void TimeDifferenceKeepsTheHours(int milliseconds, string expected)
        {
            var start = new DateTime(2026, 1, 1);

            Assert.Equal(expected, DateTimeHelper.TimeDifferenceMessage(start, start.AddMilliseconds(milliseconds)));
        }

        [Fact]
        public void PhoneNumbersCompareByValue()
        {
            var empty = new PhoneNumber();
            var other = new PhoneNumber { NpaCode = 212 };

            Assert.True(empty == new PhoneNumber());
            Assert.True(empty != other);
            Assert.False(empty.Equals(null));
        }

        private static DateSettings Quarters(string timeFrame, int count)
        {
            return new DateSettings { TimeConfigOption = 1, TimeFrame = timeFrame, TimePeriod = "quarters", NumberOfPeriods = count };
        }
    }
}
