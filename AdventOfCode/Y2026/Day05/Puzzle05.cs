using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;

namespace AdventOfCode.Y2026.Day05
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "Rhythmic Factory";
		public override int Year => 2026;
		public override int Day => 5;

		public override void Run()
		{
			Run("test1").Part1(4268).Part2(35332647);
			Run("input").Part1(23815).Part2(38437889);
			Run("extra").Part1(23141).Part2(40354128);
		}

		protected override long Part1(string[] input)
		{
			// Eg: [1->9] [*7] [oct] [0->9] [3] [bksp] [*9] [/2] [6]
			var ops = input[0].SplitSpace().Select(x => x.Trim(['[', ']'])).ToArray();

			var numbers = new HashSet<int>();
			Press(3, 0);
			return numbers.Sum();

			void Press(int remains, int num)
			{
				if (remains == 0)
					return;

				foreach (var v in DoTheMath(ops, num))
				{
					numbers.Add(v);
					Press(remains - 1, v);
				}
			}
		}

		protected override long Part2(string[] input)
		{
			var ops = input[0].SplitSpace().Select(x => x.Trim(['[', ']'])).ToArray();

			var numbers = new HashSet<int>();
			Press(0);
			return numbers.Sum();

			void Press(int num)
			{
				foreach (var v in DoTheMath(ops, num))
				{
					if (numbers.Contains(v)) // With unlimited presses it's okay to skip seen numbers
						continue;
					if (v >= 10000)
						continue;
				 	numbers.Add(v);
					Press(v);
				}
			}			
		}

		private static IEnumerable<int> DoTheMath(string[] ops, int num)
		{
			foreach (var op in ops)
			{
				if (op == "oct")
				{
					yield return int.Parse(Convert.ToString(num, 8));
				}
				else if (op == "bksp")
				{
					yield return num / 10;
				}
				else if (op[0] == '*')
				{
					yield return num * int.Parse(op[1..]);
				}
				else if (op[0] == '/')
				{
					yield return num / int.Parse(op[1..]);
				}
				else if (op.IndexOf('>') > 0)
				{
					var idx = op.IndexOf("->");
					var a = int.Parse(op[..idx]).ToString();
					var b = int.Parse(op[(idx+2)..]).ToString();
					yield return int.Parse(num.ToString().Replace(a, b));
				}
				else
				{
					yield return num*10 + int.Parse(op);
				}
			}			
		}
	}
}
