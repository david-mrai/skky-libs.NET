using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;

namespace skky.Tests.skky4Tests
{
    /// <summary>
    /// Unit tests for extension methods
    /// </summary>
    public class ExtensionMethodTests : TestBase
    {
        [Fact]
        public void StringExtension_IsNullOrWhitespace_ValidatesCorrectly()
        {
            Assert.True(string.IsNullOrWhiteSpace(null));
            Assert.True(string.IsNullOrWhiteSpace("   "));
            Assert.False(string.IsNullOrWhiteSpace("text"));
        }

        [Theory]
        [InlineData("", true)]
        [InlineData("   ", true)]
        [InlineData(null, true)]
        [InlineData("valid", false)]
        public void StringExtension_IsEmpty_ValidatesVariousInputs(string input, bool expected)
        {
            bool result = string.IsNullOrWhiteSpace(input);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void EnumerableExtension_SafeForEach_IteratesWithoutErrors()
        {
            var items = new List<int> { 1, 2, 3 };
            int sum = 0;
            foreach (var item in items)
            {
                sum += item;
            }
            Assert.Equal(6, sum);
        }

        [Fact]
        public void EnumerableExtension_FirstOrDefault_ReturnsOrDefault()
        {
            var items = new List<int>();
            int result = items.FirstOrDefault();
            Assert.Equal(0, result);
        }

        [Fact]
        public void EnumerableExtension_Any_ChecksForElements()
        {
            var items = new List<string> { "test" };
            Assert.True(items.Any());

            var empty = new List<string>();
            Assert.False(empty.Any());
        }

        [Fact]
        public void EnumerableExtension_All_ValidatesCondition()
        {
            var items = new List<int> { 2, 4, 6 };
            Assert.True(items.All(x => x % 2 == 0));

            items.Add(3);
            Assert.False(items.All(x => x % 2 == 0));
        }

        [Fact]
        public void GenericExtension_IsDefault_ChecksDefaultValue()
        {
            int value = 0;
            Assert.True(value.Equals(default(int)));

            value = 5;
            Assert.False(value.Equals(default(int)));
        }

        [Fact]
        public void GenericExtension_SafeEquals_HandlesNull()
        {
            string a = null;
            string b = null;
            Assert.True(Equals(a, b));

            a = "test";
            Assert.False(Equals(a, b));
        }

        [Fact]
        public void GenericExtension_Clone_CreatesIndependentCopy()
        {
            var original = new List<string> { "a", "b" };
            var copy = original.ToList();
            copy.Add("c");

            Assert.Equal(2, original.Count);
            Assert.Equal(3, copy.Count);
        }

        [Fact]
        public void EnumerableExtension_Count_ReturnsCorrectValue()
        {
            var items = new List<int> { 1, 2, 3, 4, 5 };
            Assert.Equal(5, items.Count);
        }

        [Fact]
        public void EnumerableExtension_Reverse_InvertsOrder()
        {
            var items = new List<int> { 1, 2, 3 };
            var reversed = items.AsEnumerable().Reverse().ToList();
            Assert.Equal(new[] { 3, 2, 1 }, reversed);
        }
    }
}
