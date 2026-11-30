using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;
using System.Net.NetworkInformation;

namespace AdventOfCode.Y2025.Day11.Raw
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "";
		public override int Year => 2025;
		public override int Day => 11;

		public override void Run()
		{
			Run("test1").Part1(5);
			Run("test2").Part2(2);
			Run("input").Part1(772).Part2(423227545768872);
			Run("extra").Part1(746).Part2(370500293582760);
		}

		protected override long Part1(string[] input)
		{
			var devs = input
				.Select(line =>
				{
					var parts = line.Split(':').ToArray();
					var dev = parts[0];
					var outputs = parts[1].SplitSpace();
					return (dev, outputs);
				})
				.ToDictionary(x => x.dev, x => x.outputs);

			var n = CountPaths("you");

			return n;

			long CountPaths(string dev)
			{
				if (dev == "out")
					return 1;
				return devs[dev].Select(CountPaths).Sum();
			}


		}





		protected override long Part2(string[] input)
		{
			var devs = input
				.Select(line =>
				{
					var parts = line.Split(':').ToArray();
					var dev = parts[0];
					var outputs = parts[1].SplitSpace();
					return (dev, outputs);
				})
				.ToDictionary(x => x.dev, x => x.outputs);

			var memo = new Dictionary<string, long>();

			var n = CountPaths("svr", false, false);

			return n;

			long CountPaths(string dev, bool seenFft, bool seenDac)
			{
				var key = $"{dev}-{(seenFft ? 1 : 0)}{(seenDac ? 1 : 0)}";
				if (memo.TryGetValue(key, out var len))
					return len;

				if (dev == "out")
					return seenFft && seenDac ? 1 : 0;
				if (dev == "fft")
					seenFft = true;
				if (dev == "dac")
					seenDac = true;

				len = devs[dev].Select(d => CountPaths(d, seenFft, seenDac)).Sum();
				memo[key] = len;
				return len;
			}
		}
	}
}
