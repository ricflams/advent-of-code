using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;
using System.Data;

namespace AdventOfCode.Y2025.Day09
{
	internal class Puzzle : Puzzle<long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "";
		public override int Year => 2025;
		public override int Day => 9;

		public override void Run()
		{
			Run("test1").Part1(50).Part2(24);
			//Run("test2").Part1(0).Part2(0);

			// 111479604 too low
			// 1473338783 too low
			// 1473551379
			// 2843965396 too high
			Run("input").Part1(4777409595).Part2(1473551379);

			Run("extra").Part1(4756718172).Part2(1665679194);
		}

		protected override long Part1(string[] input)
		{
			//var map = CharMap.FromArray(input);
			var corners = input.Select(Point.Parse).ToArray();

			//			var corners = map.AllPointsWhere(c => c == '#').ToArray();

			var max = 0L;
			for (var i = 0; i < corners.Length; i++)
			{
				for (var j = i + 1; j < corners.Length; j++)
				{
					var w = Math.Abs(corners[i].X - corners[j].X) + 1;
					var h = Math.Abs(corners[i].Y - corners[j].Y) + 1;
					var area = (long)w * (long)h;
					if (area > max)
						max = area;
				}
			}

			return max;
		}

		protected override long Part2(string[] input)
		{
			//var map = CharMap.FromArray(input);
			var corners = input.Select(Point.Parse).ToArray();

			//var updowns = corners.GroupBy(p => p.X).ToDictionary(x => x.First().X, x => IntervalFrom(x.Select(p => p.Y)));
			//var flats = corners.GroupBy(p => p.Y).ToDictionary(x => x.First().Y, x => IntervalFrom(x.Select(p => p.X)));

			var updowns = corners.GroupBy(p => p.X).SelectMany(g => g.OrderBy(p => p.Y).Chunk(2).Select(a => (a[0].X, Y: new Interval<int>(a[0].Y, a[1].Y)))).ToArray();
			var flats = corners.GroupBy(p => p.Y).SelectMany(g => g.OrderBy(p => p.X).Chunk(2).Select(a => (a[0].Y, X: new Interval<int>(a[0].X, a[1].X)))).ToArray();

			//var xcorners = new Dictionary<int, List<Point>>();
			//var ycorners = new Dictionary<int, List<Point>>();
			//foreach (var c in corners)
			//{
			//	if (!xcorners.TryGetValue(c.Y, out var f))
			//		xcorners[c.Y] = f = new List<Point>();
			//	f.Add(c);
			//	if (!ycorners.TryGetValue(c.X, out var u))
			//		ycorners[c.X] = u = new List<Point>();
			//	u.Add(c);
			//}

			//var updowns = xcorners
			//	.ToDictionary(k => k.Key, k => k.Value.OrderBy(a => a.X).Chunk(2).Select(a => new Interval<int>(a[0].X, a[1].X)).ToArray());
			//var flats = ycorners
			//	.ToDictionary(k => k.Key, k => k.Value.OrderBy(a => a.Y).Chunk(2).Select(a => new Interval<int>(a[0].Y, a[1].Y)).ToArray());

			//static Interval<int> IntervalFrom(IEnumerable<int> coords)
			//{
			//	var arr = coords.ToArray();
			//	Debug.Assert(arr.Length == 2);
			//	var (a, b) = (arr[0], arr[1]);
			//	return Interval<int>.Unordered(a, b);
			//}

			//foreach (var xx in updowns)
			//{
			//	var x = xx.Key;
			//	var y1 = xx.Value.Start;
			//	var y2 = xx.Value.End;
			//	Console.WriteLine($"x = {x} \\{{ {y1} <= y <= {y2} \\}}");
			//}
			//foreach (var yy in flats)
			//{
			//	var y = yy.Key;
			//	var x1 = yy.Value.Start;
			//	var x2 = yy.Value.End;
			//	Console.WriteLine($"y = {y} \\{{ {x1} <= x <= {x2} \\}}");
			//}

			//}
			var max = 0L;

			//foreach (var xx in xcorners.OrderBy(x => x.Key).Take(xcorners.Count - 1))
			//{
			//	var x = xx.Key;
			//	var y1 = xx.Value[0];
			//	var y2 = xx.Value[1];
			//	var h = y2 - y1 + 1;

			//	if (x == ycorners[y1][1])
			//		continue;
			//	if (x == ycorners[y2][1])
			//		continue;
			//	Debug.Assert(x == ycorners[y1][0]);
			//	Debug.Assert(x == ycorners[y2][0]);

			//	var x1 = ycorners[y1][1];
			//	var x2 = ycorners[y2][1];

			//	var maxx = Math.Max(x1, x2);
			//	var w = maxx - x + 1;

			//	var area = (long)w * (long)h;
			//	if (area > max)
			//		max = area;
			//}


			//foreach (var p0 in ycorners)
			//{
			//	var a1 = MaxArea(p0.Value[0], p0.Key);
			//	var a2 = MaxArea(p0.Value[1], p0.Key);
			//	var area = Math.Max(a1, a2);
			//	if (area > max)
			//		max = area;
			//}

			//bool IsTopLeftCorner(Point p)
			//{
			//	return flats[p.Y][0] == p.X && updowns[p.X][0] == p.Y;
			//}

			//bool IsBottomRightCorner(Point p)
			//{
			//	return flats[p.Y][1] == p.X && updowns[p.X][1] == p.Y;
			//}

			//bool IsTopRightCorner(Point p)
			//{
			//	return flats[p.Y][0] == p.X && updowns[p.X][1] == p.Y;
			//}

			//bool IsBottomLeftCorner(Point p)
			//{
			//	return flats[p.Y][0] == p.X && updowns[p.X][1] == p.Y;
			//}

			//var toplefts = corners
			//	.Where(IsBottomRightCorner)
			//	.ToArray();
			//var botrights = corners
			//	.Where(IsTopLeftCorner)
			//	.ToArray();
			//var toprights = corners
			//	.Where(IsBottomLeftCorner)
			//	.ToArray();
			//var botlefts = corners
			//	.Where(IsTopRightCorner)
			//	.ToArray();

			//foreach (var flat in flats.OrderBy(x => x.Key))
			//{
			//	//var area
			//}

			//Console.WriteLine();

			//corners = corners.OrderBy(p => p.X + p.Y).ToArray();

			//for (var i = 0; i < flats.Length; i++)
			//{
			//	var p1 = flats[i];
			//	//for (var j = i + 1; j < corners.Length; j++)
			//	for (var j = i + 1; j < flats.Length; j++)
			//	//for (var j = corners.Length; j-- > i; )
			//	{
			//		var p2 = flats[j];
			//		Check(p1.Y, p1.X.Start);
			//		Check(p1.Y, p1.X.Start, p1.X.End, p2.X.Start, p2.X.End);
			//	}
			//}

			for (var i = 0; i < corners.Length; i++)
			{
				var p1 = corners[i];
				//for (var j = i + 1; j < corners.Length; j++)
				for (var j = i+1; j < corners.Length; j++)
				//for (var j = corners.Length; j-- > i; )
				{
					var p2 = corners[j];

					
					var area = (Math.Abs(p1.X - p2.X) + 1) * (Math.Abs(p1.Y - p2.Y)	 + 1);

					if (area <= max)
						continue;

					//if (p1.X == p2.X || p1.Y == p2.Y)
					//	continue;


					var flat = Interval<int>.Unordered(p1.X, p2.X).Shrink(1);
					var updown = Interval<int>.Unordered(p1.Y, p2.Y).Shrink(1);

					//var xx = flats.Any(f => updown.Contains(f.Y) && flat.Overlaps(f.X));
					//var yy = updowns.Any(u => flat.Contains(u.X) && updown.Overlaps(u.Y));
					//var xx2 = flats.Any(f => updown.Contains(f.Y) && flat.Overlaps(f.X));
					//var yy2 = updowns.Any(u => flat.Contains(u.X) && updown.Overlaps(u.Y));


					if (flats.Any(f => flat.Overlaps(f.X) && updown.Contains(f.Y)))
						continue;
					if (updowns.Any(u => updown.Overlaps(u.Y) && flat.Contains(u.X)))
						continue;

//					if (area > max)
					{
						max = area;
						Console.WriteLine(max);

						//Console.WriteLine($"y = {updown.Start} \\{{ {flat.Start} <= x <= {flat.End} \\}}");
						//Console.WriteLine($"y = {updown.End} \\{{ {flat.Start} <= x <= {flat.End} \\}}");
						//Console.WriteLine($"x = {flat.Start} \\{{ {updown.Start} <= y <= {updown.End} \\}}");
						//Console.WriteLine($"x = {flat.End} \\{{ {updown.Start} <= y <= {updown.End} \\}}");

					}
					//if (area > max)
					//	max = area;
				}
			}

			//bool IsObstructed(Point p1, Point p2)
			//{
			//	return false;
			//}


			//foreach (var topleft in toplefts)
			//{
			//	foreach (var botright in botrights.Where(x => x.Y > topleft.Y))
			//	{
			//		if (topleft.Y < 50147 && botright.Y > 50147)
			//			continue;

			//		var w = botright.X - topleft.X + 1;
			//		var h = botright.Y - topleft.Y + 1;
			//		var area = (long)w * (long)h;
			//		if (area > max)
			//		{
			//			max = area;
			//			Console.WriteLine(max);

			//			Console.WriteLine($"y = {botright.Y} \\{{ {topleft.X} <= x <= {botright.X} \\}}");
			//			Console.WriteLine($"y = {topleft.Y} \\{{ {topleft.X} <= x <= {botright.X} \\}}");
			//			Console.WriteLine($"x = {botright.X} \\{{ {topleft.Y} <= y <= {botright.Y} \\}}");
			//			Console.WriteLine($"x = {topleft.X} \\{{ {topleft.Y} <= y <= {botright.Y} \\}}");

			//		}
			//	}
			//}
			//Console.WriteLine("--");
			//foreach (var topright in toprights)
			//{
			//	foreach (var botleft in botlefts.Where(x => x.Y > topright.Y))
			//	{
			//		if (topright.Y < 50147 && botleft.Y > 50147)
			//			continue;

			//		var w = botleft.X - topright.X + 1;
			//		var h = botleft.Y - topright.Y + 1;
			//		var area = (long)w * (long)h;
			//		if (area > max)
			//		{
			//			max = area;
			//			Console.WriteLine(max);
			//		}
			//	}
			//}


			//foreach (var yy in xcorners.OrderBy(x => x.Key))
			//{
			//	var y = yy.Key;
			//	var x1 = yy.Value[0];
			//	var x2 = yy.Value[1];
			//	var w = x2 - x1 + 1;

			//	var y1 = ycorners[x1][1];
			//	var y2 = ycorners[x2][1];

			//	var miny = Math.Max(y1, y2);
			//	var h = miny - y + 1;

			//	var area = (long)w * (long)h;
			//	if (area > max)
			//		max = area;
			//}



			//Console.WriteLine($"({xx.Key},{xx.Value[0]}),({xx.Key},{xx.Value[1]})");
			//foreach (var yy in ycorners)
			//	Console.WriteLine($"({yy.Value[0]},{yy.Key}),({yy.Value[1]},{yy.Key})");

			//			var corners = map.AllPointsWhere(c => c == '#').ToArray();

			return max;
		}
	}
}
