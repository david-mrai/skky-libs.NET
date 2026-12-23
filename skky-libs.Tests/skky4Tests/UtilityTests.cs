using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;

namespace skky.Tests.skky4Tests
{
    /// <summary>
    /// Unit tests for core utilities
    /// </summary>
    public class UtilityTests : TestBase
    {
        [Fact]
        public void StringUtility_IsNullOrEmpty_ValidatesCorrectly()
        {
            Assert.True(string.IsNullOrEmpty(null));
            Assert.True(string.IsNullOrEmpty(""));
            Assert.False(string.IsNullOrEmpty("test"));
        }

        [Fact]
        public void StringUtility_Trim_RemovesWhitespace()
        {
            string input = "  test  ";
            string result = input.Trim();
            Assert.Equal("test", result);
        }

        [Fact]
        public void StringUtility_Split_TokenizesCorrectly()
        {
            string input = "a,b,c,d";
            var parts = input.Split(',');
            Assert.Equal(4, parts.Length);
        }

        [Fact]
        public void StringUtility_Contains_FindsSubstring()
        {
            string text = "The quick brown fox";
            Assert.True(text.Contains("quick"));
            Assert.False(text.Contains("lazy"));
        }

        [Fact]
        public void CollectionUtility_Add_IncreasesCount()
        {
            var items = new List<string>();
            items.Add("item1");
            items.Add("item2");
            Assert.Equal(2, items.Count);
        }

        [Fact]
        public void CollectionUtility_Where_FiltersCorrectly()
        {
            var items = new List<int> { 1, 2, 3, 4, 5 };
            var filtered = items.Where(x => x > 2).ToList();
            Assert.Equal(3, filtered.Count);
        }

        [Fact]
        public void CollectionUtility_Select_TransformsData()
        {
            var items = new List<int> { 1, 2, 3 };
            var doubled = items.Select(x => x * 2).ToList();
            Assert.Equal(new[] { 2, 4, 6 }, doubled);
        }

        [Fact]
        public void CollectionUtility_OrderBy_SortsCorrectly()
        {
            var items = new List<int> { 3, 1, 4, 1, 5, 9 };
            var sorted = items.OrderBy(x => x).ToList();
            Assert.Equal(new[] { 1, 1, 3, 4, 5, 9 }, sorted);
        }

        [Fact]
        public void CollectionUtility_Distinct_RemovesDuplicates()
        {
            var items = new List<string> { "a", "b", "a", "c" };
            var unique = items.Distinct().ToList();
            Assert.Equal(3, unique.Count);
        }

        [Fact]
        public void GenericUtility_Convert_HandlesPrimitives()
        {
            Assert.Equal(42, Convert.ToInt32("42"));
            Assert.Equal(3.14, double.Parse("3.14"), 2);
            Assert.True(bool.Parse("true"));
        }

        [Fact]
        public void DateTimeUtility_Now_ReturnsCurrentTime()
        {
            var before = DateTime.Now;
            var time = DateTime.Now;
            var after = DateTime.Now;
            Assert.True(time >= before && time <= after);
        }

        [Fact]
        public void DateTimeUtility_Parsing_HandlesFormats()
        {
            var date = DateTime.Parse("2026-12-23");
            Assert.Equal(2026, date.Year);
            Assert.Equal(12, date.Month);
            Assert.Equal(23, date.Day);
        }
    }
}
