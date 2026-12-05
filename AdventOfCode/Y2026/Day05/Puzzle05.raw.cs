using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;
using System.Formats.Asn1;

namespace AdventOfCode.Y2026.Day05.Raw
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "";
		public override int Year => 2026;
		public override int Day => 5;

		public override void Run()
		{
			Run("test1").Part1(4268).Part2(35332647);
			Run("input").Part1(23815).Part2(38437889);
			//Run("extra").Part1(0).Part2(0);
		}

		protected override long Part1(string[] input)
		{
			// Eg: [1->9] [*7] [oct] [0->9] [3] [bksp] [*9] [/2] [6]
			var ops = input[0].SplitSpace().Select(x => x.Trim(['[', ']'])).ToList();

			var numbers = new HashSet<int>();
			Press(3, 0);

			var result = numbers.Sum();
			return result;

			void Seen(int remains, int n)
			{
			 	numbers.Add(n);
				Press(remains - 1, n);
			}

			void Press(int remains, int num)
			{
				if (remains == 0)
					return;
				
				foreach (var op in ops)
				{
					if (op == "oct")
					{
						Seen(remains, Octal(num));
					}
					else if (op == "bksp")
					{
						Seen(remains, num / 10);
					}
					else if (op[0] == '*')
					{
						var num2 = int.Parse(op[1..]);
						Seen(remains, num*num2);
					}
					else if (op[0] == '/')
					{
						var num2 = int.Parse(op[1..]);
						Seen(remains, num/num2);
					}
					else if (op.IndexOf('>') > 0)
					{
						var idx = op.IndexOf("->");
						var a = int.Parse(op[..idx]).ToString();
						var b = int.Parse(op[(idx+2)..]).ToString();
						var num2 = int.Parse(num.ToString().Replace(a, b));
						Seen(remains, num2);
					}
					else
					{
						var num2 = int.Parse(op);
						Seen(remains, num*10 + num2);
					}
				}
			}

			int Octal(int n)
			{
				var oct = Convert.ToString(n, 8);
				return int.Parse(oct);
			}
		}

		protected override long Part2(string[] input)
		{
		// Eg: [1->9] [*7] [oct] [0->9] [3] [bksp] [*9] [/2] [6]
			var ops = input[0].SplitSpace().Select(x => x.Trim(['[', ']'])).ToList();

			var numbers = new HashSet<int>();
			Press(3, 0);

			var result = numbers.Sum();
			return result;

			void Seen(int remains, int n)
			{
				if (numbers.Contains(n))
					return;

				if (n >= 10000)
					return;

			 	numbers.Add(n);
				Press(remains - 1, n);
			}

			void Press(int remains, int num)
			{
				// if (remains == 0)
				// 	return;
				
				foreach (var op in ops)
				{
					if (op == "oct")
					{
						Seen(remains, Octal(num));
					}
					else if (op == "bksp")
					{
						Seen(remains, num / 10);
					}
					else if (op[0] == '*')
					{
						var num2 = int.Parse(op[1..]);
						Seen(remains, num*num2);
					}
					else if (op[0] == '/')
					{
						var num2 = int.Parse(op[1..]);
						Seen(remains, num/num2);
					}
					else if (op.IndexOf('>') > 0)
					{
						var idx = op.IndexOf("->");
						var a = int.Parse(op[..idx]).ToString();
						var b = int.Parse(op[(idx+2)..]).ToString();
						var num2 = int.Parse(num.ToString().Replace(a, b));
						Seen(remains, num2);
					}
					else
					{
						var num2 = int.Parse(op);
						Seen(remains, num*10 + num2);
					}
				}
			}

			int Octal(int n)
			{
				var oct = Convert.ToString(n, 8);
				return int.Parse(oct);
			}
		}
	}
}
