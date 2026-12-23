using System;
using System.Collections.Generic;

namespace skky.Tests
{
    /// <summary>
    /// Base class for all test suites
    /// Provides common utilities and setup
    /// </summary>
    public abstract class TestBase
    {
        protected static readonly Random Random = new Random();

        /// <summary>
        /// Generate random string for testing
        /// </summary>
        protected string GenerateRandomString(int length = 10)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var result = new char[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = chars[Random.Next(chars.Length)];
            }
            return new string(result);
        }

        /// <summary>
        /// Create test data
        /// </summary>
        protected List<string> CreateTestData(int count = 5)
        {
            var data = new List<string>();
            for (int i = 0; i < count; i++)
            {
                data.Add($"Item{i}");
            }
            return data;
        }
    }
}
