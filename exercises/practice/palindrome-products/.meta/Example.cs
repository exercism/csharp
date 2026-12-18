public static class PalindromeProducts
{
    public static (int, IEnumerable<(int,int)>) Smallest(int minFactor, int maxFactor)
    {
        if (minFactor > maxFactor) throw new ArgumentException();

        var smallestPalindromeProduct = int.MaxValue;
        var smallestPalindromeProductFactors = new List<(int, int)>();

        for (var x = minFactor; x <= maxFactor && x * x <= smallestPalindromeProduct; x++)
        {
            for (var y = x; y <= maxFactor; y++)
            {
                var product = x * y;

                if (product > smallestPalindromeProduct)
                    break;

                if (!IsPalindrome(product))
                    continue;

                if (product < smallestPalindromeProduct)
                    smallestPalindromeProductFactors.Clear();

                smallestPalindromeProductFactors.Add((x, y));
                smallestPalindromeProduct = product;
            }
        }

        if (smallestPalindromeProduct == int.MaxValue) throw new ArgumentException();

        return (smallestPalindromeProduct, smallestPalindromeProductFactors);
    }

    public static (int, IEnumerable<(int,int)>) Largest(int minFactor, int maxFactor)
    {
        if (minFactor > maxFactor) throw new ArgumentException();

        var largestPalindromeProduct = int.MinValue;
        var largestPalindromeProductFactors = new List<(int, int)>();

        for (var y = maxFactor; y >= minFactor && y * y >= largestPalindromeProduct; y--)
        {
            for (var x = y; x >= minFactor; x--)
            {
                var product = x * y;

                if (product < largestPalindromeProduct)
                    break;

                if (!IsPalindrome(product))
                    continue;

                if (product > largestPalindromeProduct)
                    largestPalindromeProductFactors.Clear();

                largestPalindromeProductFactors.Add((x, y));
                largestPalindromeProduct = product;
            }
        }

        if (largestPalindromeProduct == int.MinValue) throw new ArgumentException();

        return (largestPalindromeProduct, largestPalindromeProductFactors.OrderBy(factors => factors.Item1));
    }

    private static bool IsPalindrome(int num)
    {
        var n = num;
        var rev = 0;

        while (num > 0)
        {
            var dig = num % 10;
            rev = rev * 10 + dig;
            num = num / 10;
        }

        return n == rev;
    }
}
