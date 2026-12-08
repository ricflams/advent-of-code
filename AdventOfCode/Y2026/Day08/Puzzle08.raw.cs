using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;

namespace AdventOfCode.Y2026.Day08.Raw
{
	internal class Puzzle : Puzzle<string, string>
	{
		public static Puzzle Instance = new();
		public override string Name => "";
		public override int Year => 2026;
		public override int Day => 8;

		public override void Run()
		{
			Run("test1").Part1("dceacbed").Part2("edebcaac");
			//Run("test2").Part1(0).Part2(0);
			Run("input").Part1("vtrkcgftvskcvtrk").Part2("trcksvgfttvcksvg");
			//Run("extra").Part1(0).Part2(0);
		}

		protected override string Part1(string[] input)
		{
			var seed = input[0].Split(':')[1].Trim();
			var pwstart = int.Parse(input[1].Split(':')[1]);
			var pwlen = int.Parse(input[2].Split(':')[1]);

			var pw = seed;
			for (var i = 1; pw.Length < pwstart+pwlen; i++)
			{
				var part = pw.Substring(i-1, i);
				var rev = new string(part.Reverse().ToArray());
				pw += rev;
			}

			var password = pw.Substring(pwstart-1, pwlen);

			// var a = "";
			// foreach (var c in pw)
			// 	a += c == seed[0] ? 'x' : ' ';
			// Console.WriteLine(a);

			password = FindPassword(seed, pwstart, pwlen);

			return password;
		}

		protected override string Part2(string[] input)
		{
			var seed = input[0].Split(':')[1].Trim();
			var pwstart = long.Parse(input[1].Split(':')[1]) + 100000000000000L;
			var pwlen = long.Parse(input[2].Split(':')[1]);

			return FindPassword(seed, pwstart, pwlen);
		}

		class Block
		{
			public Interval<long> Span;
			public Interval<long> Origin; // note: reversed
		}

		private static string FindPassword(string seed, long pwstart, long pwlen)
		{
			var blocks = new List<Block>();

			var length = (long)seed.Length;
			var count = 0L;
			for (var i = 1; length < pwstart+pwlen-seed.Length; i++)
			{
				blocks.Add(new Block
				{
					Span = new Interval<long>(length, length+i),
					Origin = new Interval<long>(i-1, i+i-1),
				});

				length += i;
				count = i;
			}
			// var check = count*(count+1)/2;
			// Debug.Assert(length == check);

			// var N = (long)Math.Ceiling(Math.Sqrt(2*(pwstart+pwlen-seed.Length)));
			// Debug.Assert(count == N);

			var password = "";
			for (var i = 0; i < pwlen; i++)
			{
				password += FindPasswordChar(pwstart + i  -1 /* ??? */);
			}
			return password;

			char FindPasswordChar(long pos)
			{
				while (pos >= seed.Length)
				{
					//var block = (long)Math.Sqrt(2*(pos-seed.Length));
					var block = blocks.First(b => b.Span.Contains(pos));
					var offset = pos - block.Span.Start;
					pos = block.Origin.End - 1 - offset;
				}
				return seed[(int)pos];
			}
		}
	}
}
