using AdventOfCode.Helpers.Puzzles;
using System;
using System.Diagnostics;

namespace AdventOfCode
{
	public class Program
	{
		static void Main(string[] _)
		{
			//AdventOfCode.Helpers.PuzzleDay.GeneratePuzzles.Generate(2024); return;

			var runner = new PuzzleRunner();

			runner.Options.RunOnly((test, year, day) =>
				false
			// || (year, day) == (2019, 18)
			// || (year, day) == (2016, 13)
			// || (year, day) == (2021, 12)
			// || (year, day) == (2022, 16)
			// || (year, day) == (2017, 12)
			//|| year == 2021 && day == 12
			//|| year == 2017 && day == 12
			//|| year == 2022 && day == 16


			//|| year == 2018
			// || (year, day) == (2023, 16)
			// || (year, day) == (2023, 17)
			//|| test == "extra" && year == 2020

				//|| year==2025
			|| (year, day) == (2025, 9)

			//				|| !(year == 2019 && day == 18)// || year == 2023 && day == 22)

			//|| (year, day) == (2015, 9)
			//|| (year, day) == (2016, 13)
			//|| (year, day) == (2016, 24)
			//|| (year, day) == (2017, 12)
			//|| (year, day) == (2019, 18)
			//|| (year, day) == (2019, 20)
			//|| (year, day) == (2021, 12)
			//|| (year, day) == (2022, 16)

			//|| (year, day) == (2015, 19)
			//|| (year, day) == (2017, 25)
			//|| (year, day) == (2018, 16)
			//|| (year, day) == (2018, 24)
			//|| (year, day) == (2020, 4)
			//|| (year, day) == (2020, 6)
			//|| (year, day) == (2020, 16)
			//|| (year, day) == (2020, 19)
			//|| (year, day) == (2020, 20)
			//|| (year, day) == (2020, 22)
			//|| (year, day) == (2021, 4)
			//|| (year, day) == (2021, 13)
			//|| (year, day) == (2021, 19)
			//|| (year, day) == (2022, 1)
			//|| (year, day) == (2022, 5)
			//|| (year, day) == (2022, 11)
			//|| (year, day) == (2022, 13)
			//|| (year, day) == (2023, 5)
			//|| (year, day) == (2023, 13)
			//|| (year, day) == (2023, 19)
			//|| (year, day) == (2024, 5)
			//|| (year, day) == (2024, 13)
			//|| (year, day) == (2024, 15)
			//|| (year, day) == (2024, 24)


			);

			//runner.Options.OnlyRunForInputs = true;
			var iterations = 3;
			//iterations = 1000;

			if (iterations == 1)
			{
				runner.Options.Iterations = 1;
				var sw = Stopwatch.StartNew();
				runner.RunAll();
				Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
			}
			else
			{
				Console.WriteLine($"Running {iterations} iterations...");
				//runner.Options..OnlyRunForInputs = true;
				runner.Options.Silent = true;
				runner.Options.Iterations = 1;
				runner.RunAll();
				runner.Options.Silent = false;
				runner.Options.Iterations = iterations;
				var sw = Stopwatch.StartNew();
				runner.RunAll();
				var elapsedMsec = 1000.0 * sw.ElapsedTicks / Stopwatch.Frequency;
				Console.WriteLine($"Elapsed: {elapsedMsec / iterations:F2} ms");
			}

			//if (Debugger.IsAttached)
			//{
			//	Console.Write("Press any key to close ");
			//	Console.ReadKey();
			//}
		}
	}
}
