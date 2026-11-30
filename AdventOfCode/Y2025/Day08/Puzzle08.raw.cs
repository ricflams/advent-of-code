using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text;
using AdventOfCode.Helpers;
using AdventOfCode.Helpers.Puzzles;
using AdventOfCode.Helpers.String;

namespace AdventOfCode.Y2025.Day08.Raw
{
	internal class Puzzle : PuzzleWithParameter<int, long, long>
	{
		public static Puzzle Instance = new();
		public override string Name => "";
		public override int Year => 2025;
		public override int Day => 8;

		public override void Run()
		{
			Run("test1").WithParameter(10).Part1(40).Part2(25272);
			//Run("test2").Part1(0).Part2(0);

			// 73533190 too low

			Run("input").WithParameter(1000).Part1(84968).Part2(0);
			Run("extra").Part1(79560).Part2(31182420);
		}

		protected override long Part1(string[] input)
		{
			var wires = PuzzleParameter;
			var boxes = input.Select(Point3D.Parse).ToArray();

			var n = boxes.Length;
			var dists = new double[n, n];
			var closest = new List<(double Dist, int A, int B)>();
			for (var i = 0; i < n; i++)
			{
				for (var j = i + 1; j < n; j++)
				{
					var dist = dists[i, j] = dists[j, i] = boxes[i].EuclidianDistanceTo(boxes[j]);
					closest.Add((dist, i, j));
				}
			}
			closest.Sort((a,b) => a.Dist.CompareTo(b.Dist));

			var graph = new Graph<int>();

			foreach (var pair in closest.Take(wires))
			{
				var (a, b, dist) = (pair.A, pair.B, pair.Dist);
				graph.AddNodes(a, b, 1);
			}

			var sets = new List<Graph<int>.Node[]>();
			while (graph.Nodes.Count > 0)
			{
				var n0 = graph.Nodes.First();
				var nodes = graph.NodesReachableFrom(n0).ToArray();
				sets.Add(nodes);
				graph.Reduce(node => nodes.Contains(node));
			}

			var result = sets.Select(x => x.Length).OrderByDescending(x => x).Take(3).Prod();


			//graph.WriteAsGraphwiz();

			//var sets = graph.MaximumClique();

			//var size = 1;
			//for (var i = 0; i < 3; i++)
			//{
			//	var set = graph.MaximumClique();
			//	size *= set.Count();
			//	foreach (var pair in set)
			//		pair.RemoveEdge();
			//}

			return result;
		}

		protected override long Part2(string[] input)
		{
			var wires = PuzzleParameter;
			var boxes = input.Select(Point3D.Parse).ToArray();

			var n = boxes.Length;
			var dists = new double[n, n];
			var closest = new List<(double Dist, int A, int B)>();
			for (var i = 0; i < n; i++)
			{
				for (var j = i + 1; j < n; j++)
				{
					var dist = dists[i, j] = dists[j, i] = boxes[i].EuclidianDistanceTo(boxes[j]);
					closest.Add((dist, i, j));
				}
			}
			closest.Sort((a, b) => a.Dist.CompareTo(b.Dist));

			var graph = new Graph<int>();

			var seen = new HashSet<int>();
			var allseen = false;

			foreach (var pair in closest)
			{
				var (a, b, dist) = (pair.A, pair.B, pair.Dist);
				var (an, bn) = graph.AddNodes(a, b, 1);

				//graph.WriteAsGraphwiz();
				//Console.Write('.');

				//Console.WriteLine($"{a} {b} {dist} {(long)boxes[a].X * (long)boxes[b].X}");

				if (!allseen)
				{
					seen.Add(a);
					seen.Add(b);
					allseen = seen.Count == n;
				}

				if (allseen)
				{
					Console.Write('.');
					if (graph.NodesReachableFrom(an).Count() == n)
						return (long)boxes[a].X * (long)boxes[b].X;
				}
			}

			throw new Exception();

		}
	}
}
