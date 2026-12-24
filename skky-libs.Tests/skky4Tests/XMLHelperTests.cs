using skky.util;
using Xunit;

namespace skky.Tests.skky4Tests
{
	public class XMLHelperTests
	{
		public class Item
		{
			public string Name { get; set; }
		}

		[Fact]
		public void Serialize_WritesNoEncoding_SoThatSqlServerAcceptsTheXml()
		{
			string xml = XMLHelper.Serialize(new Item { Name = "Zoë" });

			Assert.StartsWith("<?xml version=\"1.0\"?>", xml);
		}

		[Fact]
		public void Serialize_CanBeReadAgain()
		{
			string xml = XMLHelper.Serialize(new Item { Name = "Zoë & <b>" });

			Assert.Equal("Zoë & <b>", XMLHelper.Deserialize<Item>(xml).Name);
		}
	}
}
