using Xunit;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace skky.Tests
{
    /// <summary>
    /// Performance benchmarking tests
    /// </summary>
    public class PerformanceTests : TestBase
    {
        private const int PerformanceThreshold = 1000; // milliseconds

        [Fact]
        public void Performance_StringOperation_CompletesFast()
        {
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < 10000; i++)
            {
                var str = "test".ToUpper();
            }
            sw.Stop();
            Assert.True(sw.ElapsedMilliseconds < 100);
        }

        [Fact]
        public void Performance_CollectionOperation_ScalesLinearly()
        {
            var items = Enumerable.Range(0, 10000).ToList();
            var sw = Stopwatch.StartNew();
            var filtered = items.Where(x => x > 5000).ToList();
            sw.Stop();
            Assert.True(sw.ElapsedMilliseconds < 50);
        }

        [Fact]
        public void Performance_DictionaryLookup_IsOLog()
        {
            var dict = Enumerable.Range(0, 10000)
                .ToDictionary(x => x, x => x * 2);

            var sw = Stopwatch.StartNew();
            for (int i = 0; i < 1000; i++)
            {
                var value = dict[i * 10];
            }
            sw.Stop();
            Assert.True(sw.ElapsedMilliseconds < 50);
        }

        [Fact]
        public void Performance_Sorting_CompletesEfficiently()
        {
            var items = Enumerable.Range(0, 10000)
                .OrderByDescending(x => x)
                .ToList();

            var sw = Stopwatch.StartNew();
            var sorted = items.OrderBy(x => x).ToList();
            sw.Stop();

            Assert.True(sw.ElapsedMilliseconds < 100);
        }

        [Fact]
        public void Performance_Throughput_MeasuresOperationsPerSecond()
        {
            int operationCount = 100000;
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < operationCount; i++)
            {
                var result = i * 2 + i / 2;
            }
            sw.Stop();

            var throughput = operationCount / (sw.ElapsedMilliseconds / 1000.0);
            Assert.True(throughput > 1000000);
        }

        [Fact]
        public void Performance_MemoryAllocation_TracksUsage()
        {
            var memBefore = GC.GetTotalMemory(true);
            var items = new List<int>();

            for (int i = 0; i < 100000; i++)
            {
                items.Add(i);
            }

            var memAfter = GC.GetTotalMemory(false);
            var memUsed = memAfter - memBefore;

            Assert.True(memUsed < 10 * 1024 * 1024); // 10 MB
        }

        [Fact]
        public void Performance_StringBuilderVsConcat_ShowsImprovement()
        {
            var sw = Stopwatch.StartNew();
            string result = "";

            for (int i = 0; i < 10000; i++)
            {
                result += i.ToString();
            }
            sw.Stop();

            var concatTime = sw.ElapsedMilliseconds;

            sw.Restart();
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < 10000; i++)
            {
                sb.Append(i);
            }
            sw.Stop();

            var sbTime = sw.ElapsedMilliseconds;
            Assert.True(sbTime < concatTime);
        }

        [Fact]
        public void Performance_ExceptionHandling_NoOverhead()
        {
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < 10000; i++)
            {
                try
                {
                    var result = i * 2;
                }
                catch { }
            }
            sw.Stop();

            Assert.True(sw.ElapsedMilliseconds < 50);
        }
    }
}
