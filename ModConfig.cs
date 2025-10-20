namespace AutoUnstuck
{
	public class ModConfig
	{
		/// <summary>How many update ticks the player must be perfectly stationary (while still interacting) to count as stuck.</summary>
		public int TicksStationaryThreshold { get; set; } = 30; // ~0.5s @60fps

		/// <summary>Cooldown between auto-fixes per player (in ticks). 600 ≈ 10s.</summary>
		public int CooldownTicksPerPlayer { get; set; } = 600;

		/// <summary>Log auto-fixes to SMAPI console (Trace).</summary>
		public bool LogFixes { get; set; } = true;

		/// <summary>Enable/disable the auto-fixer.</summary>
		public bool Enable { get; set; } = true;

		/// <summary>Choose which nudges to try, in order.</summary>
		public bool UseInventoryNudge { get; set; } = true;
		public bool UseBuffPulse { get; set; } = true;
		public bool UseZeroMoveNudge { get; set; } = true;

		/// <summary>Optional: Only auto-fix these player names (case-insensitive). Leave empty to allow all.</summary>
		public string[] WhitelistNames { get; set; } = new string[0];
	}
}
