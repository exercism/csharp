public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        // Substituting c = sum - a - b into a² + b² = c² gives b = sum * (sum - 2a) / (2 * (sum - a))
        for (var a = 1; a < sum / 3; a++)
        {
            var numerator = sum * (sum - 2 * a);
            var denominator = 2 * (sum - a);

            if (numerator % denominator != 0)
                continue;

            var b = numerator / denominator;
            if (b > a)
                yield return (a, b, sum - a - b);
        }
    }
}
