using skky.util;
using Xunit;

namespace skky.Tests
{
	public class ParserTests
	{
		[Theory]
		[InlineData("John Smith", "John", "Smith")]
		[InlineData("John Smith Jr", "John", "Smith Jr")]
		[InlineData("Dr. John Q. Smith, III", "Dr. John Q.", "Smith III")]
		public void ParseName_KeepsTheSuffix(string name, string first, string last)
		{
			var result = Parser.ParseName(name);

			Assert.Equal(first, result.stringValue);
			Assert.Equal(last, result.string2Value);
		}
	}
}
