using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;
using MathNet.Numerics;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using System.Runtime.CompilerServices;

namespace AdventOfCode.Y2026.Day04.Raw
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "";
		public override int Year => 2026;
		public override int Day => 4;

		public override void Run()
		{
			Run("test1").Part1(16);
			Run("test2").Part2(16);
			Run("input").Part1(8041);//.Part2(0);
			Run("input").Part2(0);
			//Run("extra").Part1(0).Part2(0);


			// 19987 too high
		}

		protected override long Part1(string[] input)
		{
			// foreach (var barcode in input)
			// {
			// 	Console.Write(".");
			// 	var min1 = MinInstructions(barcode);
			// 	var min2 = MinIns(barcode);
			// 	if (min1 != min2)
			// 		Console.WriteLine("################ " + barcode);
			// }
			var result = input.Sum(MinIns);

			return result;
		}


		private int MinIns(string barcode)
		{
			for (var ins = 1;; ins++)
			{
				var pat = barcode[..ins];
				if (AllMatch(pat)) // it will, eventually
					return ins;
			}

			bool AllMatch(string pattern)
			{
				var mask = pattern.ToCharArray();
				for (var bi = 0; bi < barcode.Length; bi++)
				{
					var bc = barcode[bi];
					if (bc == '?')
						continue;
					var pi = bi % mask.Length;
					if (mask[pi] == '?')
					{
						mask[pi] = bc;
					}
					if (bc != mask[pi])
						return false;
				}
				return true;
			}
		}











		private static int MinInstructions(string barcode)
		{
			var codes = "roygbv";

			var min = int.MaxValue;
			FindMin("");
			return min;

			void FindMin(string prog)
			{
				if (prog.Length >= min)
					return;
				if (prog.Length > barcode.Length)
					return;
				if (IsMatch(prog))
				{
					min = prog.Length;
					return;
				}
				foreach (var c in codes)
				{
					FindMin(prog + c);
				}
			}


			bool IsMatch(string program)
			{
				if (program.Length == 0)
					return false;

				var pos = 0;
				foreach (var bc in barcode)
				{
					if (bc != '?' && bc != program[pos])
						return false;
					if (++pos == program.Length)
						pos = 0;
				}
				return true;
			}
		}

		protected override long Part2(string[] input)
		{
			var barcode = String.Concat(input);
			var result = MinIns(barcode);
			// var result = MinInstructions2(barcode);

			return result;
		}

		private static Dictionary<string, bool> _holesMatches = new();

		private static int MinInstructions2(string barcode)
		{
			var codes = "roygbv";

			// var min = int.MaxValue;

			// var program = "";
			// foreach (var bc in barcode)
			// {
			// 	if (bc != '?')
			// 	{
			// 		program += bc;
			// 		continue;
			// 	}
			// 	foreach (var c in codes)
			// 	{
			// 		var trialBarcode = program + c + barcode[(program.Length+1)..];
			// 		var min2 = MinInstructions2(trialBarcode);

			// 	}
			// }

			_holesMatches.Clear();

			var min = int.MaxValue;
			FindMin(0, "");
			return min;

			void FindMin(int barcodepos, string prog)
			{
				if (prog.Length >= min-1)
					return;
				if (prog.Length > barcode.Length)
					return;
				// if (IsMatch(prog))
				// {
				// 	if (prog.Length < min)
				// 		min = prog.Length;
				// 	return;
				// }
				// if (IsMismatch(prog))
				// {
				// 	return;
				// }

				// while (barcodepos < barcode.Length && barcode[barcodepos] != '?')
				// {
				// 	prog += barcode[barcodepos++];
				// 	if (IsMatch(prog))
				// 	{
				// 		if (prog.Length < min)
				// 			min = prog.Length;
				// 		return;
				// 	}
				// }

				var holes = codes
					.Select(c => new { Code = c, Hole = MinMatchingHole(prog + c)})
					
					//.Where(x => x.Hole != int.MaxValue)
					.Where(x => prog.Length+x.Hole < 19987)

					.OrderBy(x => x.Hole)
					.ToList();
				
				if (holes.Any(x => x.Hole == 0))
				{
					var proglen = prog.Length + 1;
					if (proglen < min)
						min = proglen;
					return;
				}

				var minhole = holes.Min(x => x.Hole);
				holes = holes.Where(x => x.Hole == minhole).ToList();

//				var minHole = holes.Min(x => x.Hole);
				var candidates = holes.Select(x => x.Code).ToList();
				foreach (var c in candidates)
				{
					var newprog = prog + c;

					if (min != int.MaxValue)
						continue;
					// if (newprog.Length >= min)
					// 	continue;

					FindMin(barcodepos+1, newprog);
				}
			}

			int MinMatchingHole(string prog)
			{
				var minHole = int.MaxValue;

				if (prog.Length == 0)
					return minHole;

				// Try all start positions
				for (var start = 1 - prog.Length; start <= 0; start++)
				{
					MatchingHoleAt(start);
				}
				return minHole;

				void MatchingHoleAt(int start)
				{
					for (var hole = 0; hole <= minHole; hole++)
					{
						if (start + prog.Length + hole > barcode.Length)
							return;
						if (!AreSubstringMatching(start, prog.Length, hole))
							continue;
						if (!AreHolesMatching(start, prog.Length, hole))
							continue;

						minHole = hole;
						start += prog.Length + hole;
					}
				}

				bool AreSubstringMatching(int start, int progLen, int hole)
				{
					for (var pos = start; pos < barcode.Length; pos += progLen + hole)
					{
						if (!IsSubstringMatchAt(pos))
							return false;
					}
					return true;
				}

				bool IsSubstringMatchAt(int start)
				{
					for (var i = 0; i < prog.Length; i++)
					{
						var bi = start + i;
						if (bi >= 0 && bi < barcode.Length)
						{
							if (barcode[bi] == '?')
								continue;
							if (barcode[bi] != prog[i])
								return false;
						}
					}
					return true;
				}

				bool AreHolesMatching(int start, int progLen, int hole)
				{
					var key = $"{start}-{progLen}-{hole}";
					if (_holesMatches.TryGetValue(key, out var result))
						return result;
					
					result = AreHolesMatchingDo(start, progLen, hole);
					_holesMatches.Add(key, result);
					return result;
				}

				bool AreHolesMatchingDo(int start, int progLen, int hole)
				{
					var pattern = new string('?', hole).ToCharArray();
					for (var holepos = start+progLen; holepos < barcode.Length; holepos += progLen+hole)
					{
						for (var i = 0; i < hole; i++)
						{
							var bi = holepos + i;
							if (bi >= barcode.Length)
								break;
							var bc = barcode[bi];
							if (bc == '?')
								continue;
							if (pattern[i] == '?')
							{
								pattern[i] = bc;
							}
							if (bc != pattern[i])
								return false;
						}
					}
					return true;
				}

			}


			// int MinMatchingHole(string program)
			// {
			// 	for (var hole = 0;; hole++)
			// 	{
			// 		// if (program.Length + hole >= min)
			// 		// 	return hole;
			// 		if (program.Length + hole >= barcode.Length)
			// 			return hole;
			// 		if (CouldBeHoleMatch(hole))
			// 			return hole;
			// 	}

			// 	bool CouldBeHoleMatch(int hole)
			// 	{
			// 		var proglen = program.Length + hole;
			// 		for (var offset = -proglen;; offset += proglen)
			// 		{
			// 			if (offset >= barcode.Length)
			// 				return true;
			// 			if (!IsSubstringMatch(offset, program))
			// 				return false;
			// 		}
			// 	}
				
			// }


			// bool IsMatch(string program)
			// {
			// 	if (program.Length == 0)
			// 		return false;

			// 	var pos = 0;
			// 	foreach (var bc in barcode)
			// 	{
			// 		if (bc != '?' && bc != program[pos])
			// 			return false;
			// 		if (++pos == program.Length)
			// 			pos = 0;
			// 	}
			// 	return true;
			// }


			// bool IsMismatch(string program)
			// {
			// 	for (var i = 0; i < program.Length; i++)
			// 	{
			// 		if (barcode[i] == '?')
			// 			continue;
			// 		if (barcode[i] != program[i])
			// 			return true;
			// 	}
			// 	return false;
			// }


		}

	}
}
