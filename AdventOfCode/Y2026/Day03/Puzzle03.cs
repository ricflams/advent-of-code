using System;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;

namespace AdventOfCode.Y2026.Day03
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "Foggy Forest";
		public override int Year => 2026;
		public override int Day => 3;

		public override void Run()
		{
			Run("test1").Part1(5);
			Run("test2").Part1(30);
			Run("test3").Part2(196);
			Run("test4").Part2(6);
			Run("test5").Part2(6);
			Run("input").Part1(281).Part2(944);
			Run("extra").Part1(267).Part2(893);
		}

		protected override long Part1(string[] input)
		{
			var map = CharMatrix.FromArray(input);
			var (w, h) = map.Dim();
			var N = Math.Min(w, h);

			var sq = 0;
			for (var n = 1; n < N; n++)
			{
				for (var x = 0; x < w-n; x++)
				{
					for (var y = 0; y < h-n; y++)
					{
						if (map[x,y] == '#' && map[x+n,y] == '#' && map[x+n,y+n] == '#' && map[x,y+n] == '#')
							sq++;
					}
				}
			}

			return sq;
		}

		protected override long Part2(string[] input)
		{
			var map = CharMatrix.FromArray(input);
			var (w, h) = map.Dim();
			var N = Math.Min(w, h);

			var sq = 0;
			for (var n = 1; n < N; n++)
			{
				for (var x = 0; x < w-n; x++)
				{
					for (var y = 0; y < h-n; y++)
					{
						for (var rot = 0; rot < n; rot++)
						{
							if (map[x+rot,y] == '#' && map[x+n,y+rot] == '#' && map[x+n-rot,y+n] == '#' && map[x,y+n-rot] == '#')
								sq++;
						}
					}
				}
			}

			return sq;
		}
	}
}
