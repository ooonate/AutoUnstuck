using Microsoft.Xna.Framework;               
using StardewModdingAPI;
using StardewValley;

namespace AutoUnstuck
{
	public class ModEntry : Mod
	{
		public override void Entry(IModHelper helper)
		{
			Helper.ConsoleCommands.Add(
				"unstick_move",
				"Silently nudge a player by name (tiny move then back). Usage: unstick_move <playerName>",
				(_, args) =>
				{
					if (!Context.IsWorldReady || !Context.IsMainPlayer)
					{
						Monitor.Log("Host-only and wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwin-game only.", LogLevel.Info);
						return;
					}
					if (args.Length == 0)
					{
						Monitor.Log("Usage: unstick_move <playerName>", LogLevel.Info);
						return;
					}

					var f = FindPlayerByName(string.Join(" ", args));
					if (f is null) return;

					var ok = TrySilentMoveNudge(f);
					Monitor.Log(ok
						? $"[unstick_move] Nudged {f.Name}."
						: $"[unstick_move] Failed to nudge {f.Name}.",
						ok ? LogLevel.Info : LogLevel.Error);
				});

			// give & take 1 Fiber
			Helper.ConsoleCommands.Add(
				"unstick_fiber",
				"Add then immediately remove 1 Fiber from a player (forces inventory sync). Usage: unstick_fiber <playerName>",
				(c, args) =>
				{
					if (!Context.IsWorldReady || !Context.IsMainPlayer)
					{
						Monitor.Log("Host-only and in-game only.", LogLevel.Info);
						return;
					}
					if (args.Length == 0)
					{
						Monitor.Log("Usage: unstick_fiber <playerName>", LogLevel.Info);
						return;
					}

					var f = FindPlayerByName(string.Join(" ", args));
					if (f is null) return;

					var ok = TryFiberNudge(f, out var msg);
					Monitor.Log(msg, ok ? LogLevel.Info : LogLevel.Warn);
				});
		}

		private Farmer? FindPlayerByName(string name)
		{
			var f = Game1.getAllFarmers()
						 .FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

			if (f is null)
				Monitor.Log($"Player '{name}' not found.", LogLevel.Warn);

			return f;
		}

		// set position to +1px then back to original. This should dirty position net fields without visual disruption.
		private bool TrySilentMoveNudge(Character target)
		{
			try
			{
				var original = target.Position;
				target.Position = new Vector2(original.X + 1f, original.Y);
				target.Position = original;
				return true;
			}
			catch (Exception ex)
			{
				Monitor.Log($"Silent move failed for {target.Name}: {ex.Message}", LogLevel.Error);
				return false;
			}
		}

		// give 1 Fiber (QID "(O)771") then immediately remove it.
		private static bool TryFiberNudge(Farmer target, out string message)
		{
			try
			{
				var fiber = ItemRegistry.Create("(O)771", 1); // (O) = Object, 771 = Fiber

				var added = target.addItemToInventoryBool(fiber);
				if (added)
				{
					target.removeItemFromInventory(fiber);
					message = $"[unstick_fiber] Inventory sync nudged {target.Name}.";
					return true;
				}

				message = $"[unstick_fiber] {target.Name}'s inventory is full (no item added).";
				return false;
			}
			catch (Exception ex)
			{
				message = $"[unstick_fiber] Failed for {target.Name}: {ex.Message}";
				return false;
			}
		}
	}
}
