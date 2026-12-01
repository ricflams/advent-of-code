using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;

namespace AdventOfCode.Y2026.Day01.Raw
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "";
		public override int Year => 2026;
		public override int Day => 1;

		public override void Run()
		{
			Run("test1").Part1(0).Part2(0);
			//Run("test2").Part1(0).Part2(0);
			Run("input").Part1(0).Part2(0);
			//Run("extra").Part1(0).Part2(0);
		}

		protected override long Part1(string[] input)
		{
			var n = input.Select(long.Parse).GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).Take(3).Prod();


			return n;
		}

		protected override long Part2(string[] input)
		{
			var n = input.Select(long.Parse).GroupBy(x => x).OrderBy(x => x.Count()).Select(x => x.Key).Take(3).Prod();

			return n;
		}
	}
}
