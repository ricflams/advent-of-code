using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;

namespace AdventOfCode.Y2026.Day03.Raw
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "";
		public override int Year => 2026;
		public override int Day => 3;

		public override void Run()
		{
			Run("test1").Part1(5);
			Run("test2").Part1(30);
			Run("test3").Part2(196);
			Run("test4").Part2(6);
			Run("test5").Part2(6);
			Run("input").Part1(281).Part2(0);
			//Run("extra").Part1(0).Part2(0);
		}

		protected override long Part1(string[] input)
		{
			var map = CharMap.FromArray(input);
			var (w, h) = map.Size();
			var N = Math.Min(w, h);

			var sq = 0;
			for (var n = 1; n < N; n++)
			{
				for (var x = 0; x < w-n; x++)
				{
					for (var y = 0; y < h-n; y++)
					{
						if (IsSquare(x, y, n))
							sq++;
					}
				}
			}

			return sq;

			bool IsSquare(int x, int y, int n)
			{
				return map[x,y] == '#' && map[x,y+n] == '#' && map[x+n,y] == '#' && map[x+n,y+n] == '#';
			}
		}

		protected override long Part2(string[] input)
		{
			var map = CharMap.FromArray(input);
			var (w, h) = map.Size();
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
							if (IsSquare(x, y, n, rot))
								sq++;
						}
					}
				}
			}

			return sq;

			bool IsSquare(int x, int y, int n, int rot)
			{
				return map[x+rot,y] == '#' && map[x+n,y+rot] == '#' && map[x+n-rot,y+n] == '#' && map[x,y+n-rot] == '#';
			}
		}
	}
}
