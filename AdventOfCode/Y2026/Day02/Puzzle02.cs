using System;
using System.Linq;
using AdventOfCode.Helpers.Puzzles;

namespace AdventOfCode.Y2026.Day02
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "Fulminating Farmland";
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
			Run("input").Part1(3937).Part2(6397);
			Run("extra").Part1(3701).Part2(6091);
		}

		protected override long Part1(string[] input)
		{
			var program = input[0].ToCharArray();
			var waypoints = "roygbv";

			return Distance(waypoints, program);
		}

		protected override long Part2(string[] input)
		{
			var program = input[0].ToCharArray();
			var waypoints = "roygbv";

			// Construct "worst-case" program that starts at Red (r) and always have to jump
			// al waypoints of the same color, in backwards order ie oygbv -> vbgyo
			var newprog = "rvbgyo"
				.SelectMany(wp => new string(wp, program.Count(ch => ch == wp)))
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
