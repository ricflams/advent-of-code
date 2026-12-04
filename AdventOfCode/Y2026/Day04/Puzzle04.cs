using System.Linq;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;

namespace AdventOfCode.Y2026.Day04
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "Perilous Pier";
		public override int Year => 2026;
		public override int Day => 4;

		public override void Run()
		{
			Run("test1").Part1(16);
			Run("test2").Part2(16);
			Run("input").Part1(8041).Part2(1601);
			Run("extra").Part1(8041).Part2(1601); // how rare
		}

		protected override long Part1(string[] input)
		{
			return input.Sum(MinimumInstructions);
		}

		protected override long Part2(string[] input)
		{
			return MinimumInstructions(string.Concat(input));
		}

		private int MinimumInstructions(string barcode)
		{
			// Check every length of instructions to find the first (shortest)
			// that match throughout the string.
			// One key insight is that if pattern abxyz matches then so does xyzab
			// so there's no need for special considerations about the start of the
			// string: just start matching right from the beginning of the barcode.
			for (var ins = 1;; ins++)
			{
				var pattern = barcode[..ins];
				if (AllMatch(pattern)) // it will, eventually
					return ins;
			}

			bool AllMatch(string pattern)
			{
				// Keep a mask of allowed characters in this pattern
				// '?' matches anything but when a concrete character is seen
				// then it replaces that wildcard. And two concrete characters
				// must of course match, otherwise the pattern is no good.
				var mask = pattern.ToCharArray();
				for (var bi = 0; bi < barcode.Length; bi++)
				{
					var bc = barcode[bi];
					if (bc == '?')
						continue;
					var pi = bi % mask.Length;
					if (mask[pi] == '?')
					{
						mask[pi] = bc;
					}
					if (bc != mask[pi])
						return false;
				}
				return true;
			}
		}
	}
}
