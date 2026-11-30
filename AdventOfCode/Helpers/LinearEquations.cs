using System;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

namespace AdventOfCode.Helpers
{
	public class LinearEquations<T> where T : INumber<T>
	{
		public T[,] Matrix { get; init; }
		public T[] Result { get; init; }

		private readonly int _width;
		private readonly int _height;

		public LinearEquations(T[,] matrix, T[] result)
		{
			Matrix = matrix;
			Result = result;

			(_width, _height) = (Matrix.Width(), Matrix.Height());
		}

		public LinearEquations<T> GetNormalized()
		{
			var m = new T[_width, _height];
			for (var x = 0; x < _width; x++)
			{
				for (var y = 0; y < _height; y++)
					m[x, y] = Matrix[x, y];
			}
			var result = Result.ToArray();

			var (w, h) = (m.Width(), m.Height());

			var row = 0;
			for (var col = 0; col < w && row < h; col++)
			{
				// Find a pivot row, ie a row where the factor is non-zero.
				// Pick the one with the smallest factor, even though that's not necessary.
				var pivotRow = -1;
				for (var y = row; y < h; y++)
				{
					// Also ensure that all factors in this column will be positive, by
					// negating all of them (including the result) if this factor is negative.
					if (m[col, y] < T.Zero)
					{
						for (var x = col; x < w; x++)
							m[x, y] *= -T.One;
						result[y] *= -T.One;
					}

					// Remember the best (smallest) pivot-row, which must have a positive value
					if (m[col, y] > T.Zero && (pivotRow < 0 || m[col, y] < m[col, pivotRow]))
					{
						pivotRow = y;
					}
				}

				// This column has no pivot value at all. This will happen if all the
				// factors (from row and down) are all 0. Move on to the next column.
				if (pivotRow < 0)
				{
					continue;
				}

				// if the best pivot-row is further down (ie not at the top, at row) then
				// swap it with row so it's at top. That's how we get the proper RREF.
				if (pivotRow > row)
				{
					// Swap rows row and pivotRow
					// From here on, pivotRow is no longer used
					for (var x = col; x < w; x++)
						(m[x, row], m[x, pivotRow]) = (m[x, pivotRow], m[x, row]);
					(result[row], result[pivotRow]) = (result[pivotRow], result[row]);
				}

				// Subtract thiss row from all other rows so that only this row has
				// a non-zero value in this column. That's how the diagonal is made.
				// In order to properly subtract this row's values we must use a bit
				// of math to keep on operating on integers and care for situations
				// where the factor of this row, called f1, doesn't divide into the
				// other row's factor, f2, so it could be simply subtracted. Instead
				// we scale the entire other row by f1 and subtract f2 x row.
				// Those row-operations are perfectly legit and is the way to end up
				// with 0 in the pivot-column. Eg:
				//
				//    [2 3 4] <-- row R1
				//    [7 8 9] <-- row R2; we want to subtract R1 from this
				//
				//    f1=2 (we want to keep) and f2=7 (should become 0)
				//    [7 8 9]
				// == [7 8 9] multiplied by 2 minus R1 multiplied by 7
				// == [7*2-2*7 8*2-3*7 9*2-4*7]   where C = C*2 - Cr*7
				// == [0 -5 -10]
				// =>
				//    [2   3   4]
				//    [0  -5 -10] <-- now with R1 subtracted
				var f1 = m[col, row];
				for (var y = 0; y < h; y++)
				{
					if (y == row) // don't subtract the row itself, oc course
						continue;
					var f2 = m[col, y];
					for (var x = 0; x < w; x++)
					{
						m[x, y] = m[x, y] * f1 - m[x, row] * f2;
					}
					result[y] = result[y] * f1 - result[row] * f2;
				}

				// Move to next row
				row++;
			}

			return new LinearEquations<T>(m, result);
		}

		public bool TryGetFirstNonzeroColumn(int row, out int col)
		{
			for (var x = 0; x < _width; x++)
			{
				if (Matrix[x, row] != T.Zero)
				{
					col = x;
					return true;
				}
			}
			col = -1;
			return false;
		}

		public bool[] GetFreeVariables()
		{
			var freeVariables = Enumerable.Repeat(true, _width).ToArray();
			for (var row = 0; row < _height; row++)
			{
				if (TryGetFirstNonzeroColumn(row, out var col))
					freeVariables[col] = false;
			}
			return freeVariables;
		}


		public T[] GetFreeVariablesUpperBounds(bool[] free)
		{
			var bounds = new T[_width];
			for (var x = 0; x < _width; x++)
			{
				if (!free[x])
					continue;

				var lowest = T.Zero;
				for (var y = 0; y < _height; y++)
				{
					var c = Matrix[x, y];
					if (c <= T.Zero)
						continue;

					//if (result[y] % c != 0)
					//	continue;

					var bound = Result[y] / c;
					if (lowest == T.Zero || bound < lowest)
						lowest = bound;
				}

				if (lowest == T.Zero)
					throw new Exception("can't happen");

				bounds[x] = lowest;

				//bounds[x] = 200;

			}

			return bounds;
		}

		public bool IsSolvedFor(T[] input)
		{
			for (var y = 0; y < _height; y++)
			{
				var sum = T.Zero;
				for (var x = 0; x < _width; x++)
				{
					sum += Matrix[x, y] * input[x];
				}
				if (sum != Result[y])
					return false;
			}
			return true;
		}

		public void ConsoleWrite(T[] input = null)
		{
			Debug.Assert(input == null || input.Length == _width);

			if (input != null)
			{
				for (var i = 0; i < _width; i++)
				{
					Console.Write($"{input[i],4}");
				}
				Console.WriteLine();
			}

			for (var y = 0; y < _height; y++)
			{
				for (var x = 0; x < _width; x++)
				{
					Console.Write($"{Matrix[x, y],4}");
				}
				Console.Write($" = {Result[y],4}");
				Console.WriteLine();
			}
		}
	}
}
