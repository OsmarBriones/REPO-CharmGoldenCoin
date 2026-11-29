using CharmGoldenCoin.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmGoldenCoin.Tests
{
	[TestClass]
	public class HeadsOrTailsTextTests
	{
		[TestMethod]
		public void Describe_SaysWhatThePowerDoes()
		{
			Assert.AreEqual(
				"Each hit on you flips a coin: 50% chance to take no damage.",
				HeadsOrTailsText.Describe(50f));
		}
	}
}
