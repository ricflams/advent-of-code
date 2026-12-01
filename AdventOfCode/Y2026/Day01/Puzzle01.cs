using System;
using System.Linq;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;

namespace AdventOfCode.Y2026.Day01
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "Dusty Shed";
		public override int Year => 2026;
		public override int Day => 1;

		public override void Run()
		{
			Run("test1").Part1(186276).Part2(193050);
			Run("input").Part1(65837772).Part2(49776384);
			Run("extra").Part1(71020800).Part2(31507434);
		}

		protected override long Part1(string[] input)
		{
			var n = input
				.Select(long.Parse)
				.GroupBy(x => x)
				.OrderByDescending(x => x.Count())
				.Select(x => x.Key)
				.Take(3)
				.Prod();

			return n;
		}

		protected override long Part2(string[] input)
		{
			var n = input
				.Select(long.Parse)
				.GroupBy(x => x)
				.OrderBy(x => x.Count())
				.Select(x => x.Key)
				.Take(3)
				.Prod();

			return n;
		}
	}
}
