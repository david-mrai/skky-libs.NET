using System.Linq;
using skky.Security;
using Xunit;

namespace skky.Tests
{
	public class PasswordGeneratorTests
	{
		private const string LettersAndDigits = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
		private const string Symbols = "`~!@#$%^&*()-_=+[]{}\\|;:'\",<.>/?";

		// With this many passwords, a missing character or length cannot be chance.
		private const int Count = 2000;

		[Fact]
		public void Default_UsesAllLettersAndDigitsButNoSymbols()
		{
			var used = Enumerable.Range(0, Count).SelectMany(i => PasswordGenerator.GeneratePassword()).Distinct();

			Assert.Equal(LettersAndDigits.OrderBy(c => c), used.OrderBy(c => c));
		}

		[Fact]
		public void WithSymbols_UsesEveryCharacter()
		{
			var generator = new PasswordGenerator { ExcludeSymbols = false };
			var used = Enumerable.Range(0, Count).SelectMany(i => generator.Generate()).Distinct();

			Assert.Equal((LettersAndDigits + Symbols).OrderBy(c => c), used.OrderBy(c => c));
		}

		[Fact]
		public void Length_IncludesMinimumAndMaximum()
		{
			var lengths = Enumerable.Range(0, Count).Select(i => PasswordGenerator.GeneratePassword().Length).Distinct();

			Assert.Equal(new[] { 8, 9, 10 }, lengths.OrderBy(l => l));
		}
	}
}
