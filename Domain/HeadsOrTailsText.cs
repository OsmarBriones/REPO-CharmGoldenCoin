using System.Globalization;

namespace CharmGoldenCoin.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class HeadsOrTailsText
	{
		internal static string Describe(float headsChancePercent)
		{
			return $"Each hit on you flips a coin: {Number(headsChancePercent)}% chance to take no damage.";
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
