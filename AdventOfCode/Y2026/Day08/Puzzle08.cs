using System;
using AdventOfCode.Helpers.Puzzles;

namespace AdventOfCode.Y2026.Day08
{
	internal class Puzzle : Puzzle<string, string>
	{
		public static Puzzle Instance = new();
		public override string Name => "Word Pass";
		public override int Year => 2026;
		public override int Day => 8;

		public override void Run()
		{
			Run("test1").Part1("dceacbed").Part2("edebcaac");
			Run("input").Part1("vtrkcgftvskcvtrk").Part2("trcksvgfttvcksvg");
			Run("extra").Part1("sjgdckfjgdpsdcsj").Part2("");
		}

		protected override string Part1(string[] input)
		{
			return Solve(input, 0);
		}

		protected override string Part2(string[] input)
		{
			return Solve(input, 100000000000000L);
		}

		private static string Solve(string[] input, long extra)
		{
			var seed = input[0].Split(':')[1].Trim();
			var pwstart = long.Parse(input[1].Split(':')[1]) + extra;
			var pwlen = long.Parse(input[2].Split(':')[1]);

			return FindPassword(seed, pwstart, pwlen);			
		}

		private static string FindPassword(string seed, long pwstart, long pwlen)
		{
			var k = (long)seed.Length;

#if false
			// Create blocks of added strings: what such a block span and
			// where it comes from, the origin. Simply start from scratch and
			// calculate and store the blocks.
			var blocks = new List<Block>();
			var added = 0L;
			for (var i = 1; k + added < pwstart+pwlen; i++)
			{
				blocks.Add(new Block
				{
					Span = new Interval<long>(k + added, k + added+i),
					Origin = new Interval<long>(i-1, i-1 + i),
				});
				added += i;
			}

			for (var pos = k; pos < pwstart+pwlen; pos++)
			{
				if (pos == 10000) break; // testing 10K is more than enough proof

				// Find block that contains the pos, then do the reverse calculation
				// of the sum i(i+1)/2 >= m for lowest i, which is floor((sqrt(1+8m)-1) / 2)
				// Then find the exact span's start by inserting the found index i into
				// the real formula i(i+1)/2 plus the seed length k.
				// See https://en.wikipedia.org/wiki/Square_triangular_number
				var block = blocks.First(b => b.Span.Contains(pos));
				var m = pos - k;
				var i = (long)Math.Floor((Math.Sqrt(1 + 8*m) - 1) / 2);
				var spanStart = k + i*(i+1) / 2;
				Debug.Assert(block.Span.Start == spanStart);

				// The index is 1 higher than in the block-math's i above, which starts
				// at 1 not 0, so the above "i-1 + i" becomes "i + i+1" here.
				var originEnd = i + i+1;
				Debug.Assert(block.Origin.End == originEnd);
			}

#endif
			long FindOriginPositionFor(long pos)
			{
				var m = pos - k;
				var i = (long)Math.Floor((Math.Sqrt(1 + 8*m) - 1) / 2);
				var spanStart = k + i*(i+1) / 2;
				var originEnd = i + i+1;

				var offset = pos - spanStart;
				var originPos = originEnd-1 - offset; // end is 1 beyond the last char

				return originPos;
			}

			var password = "";
			for (var i = 0; i < pwlen; i++)
			{
				var pos = pwstart-1 + i; // pwstart counts from 1 and math is 0-base here
				while (pos >= seed.Length)
					pos = FindOriginPositionFor(pos);
				password += seed[(int)pos];
			}
			return password;
		}

#if false
		class Block
		{
			public Interval<long> Span;
			public Interval<long> Origin; // note: reversed
		}
#endif
	}
}
