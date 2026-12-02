using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;
using System.ComponentModel;

namespace AdventOfCode.Y2026.Day02.Raw
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "";
		public override int Year => 2026;
		public override int Day => 2;

		public override void Run()
		{
			Run("test1").Part1(16);
			Run("test2").Part1(11);
			Run("test3").Part1(30);
			Run("test4").Part1(35);
			Run("test5").Part2(32);
			Run("test6").Part2(33);
			Run("test7").Part2(55);
			Run("test8").Part2(103);
			Run("input").Part1(3937).Part2(0);
			//Run("extra").Part1(0).Part2(0);
		}

		protected override long Part1(string[] input)
		{
			var program = input[0].ToCharArray();
			var waypoints = "roygbv";

			return Distance(waypoints, program);

			// var dist = 0;
			// var pos = 0;
			// foreach (var ins in program)
			// {
			// 	var nextpos = waypoints.IndexOf(ins);

			// 	if (nextpos <= pos)
			// 	{
			// 		pos -= waypoints.Length;
			// 	}
			// 	dist += nextpos - pos;
			// 	pos = nextpos;
			// }

			// return dist;
		}

		protected override long Part2(string[] input)
		{
			var program = input[0].ToCharArray();
			var waypoints = "roygbv";
			var waypoints2 = "rvbgyo";

			var newprog = waypoints2
				.SelectMany(wp =>
				{
					var n = program.Count(ch => ch == wp);
					return new string(wp, n);
				})
				.ToArray();

			return Distance(waypoints, newprog);
		}

		private static int Distance(string waypoints, char[] program)
		{
			var dist = 0;
			var pos = 0;
			foreach (var ins in program)
			{
				var nextpos = waypoints.IndexOf(ins);

				if (nextpos <= pos)
				{
					pos -= waypoints.Length;
				}
				dist += nextpos - pos;
				pos = nextpos;
			}

			return dist;			
		}
	}
}
