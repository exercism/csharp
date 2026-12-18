public static class Alphametics
{
    public static IDictionary<char, int> Solve(string equation)
    {
        var weights = new Dictionary<char, long>();
        var leadingLetters = new HashSet<char>();

        var sides = equation.Split(" == ");
        AddWeights(sides[0], 1);
        AddWeights(sides[1], -1);

        var letters = weights.Keys.OrderByDescending(letter => Math.Abs(weights[letter])).ToArray();
        var letterWeights = letters.Select(letter => weights[letter]).ToArray();
        var remainingMaximum = new long[letters.Length + 1];
        for (var i = letters.Length - 1; i >= 0; i--)
            remainingMaximum[i] = remainingMaximum[i + 1] + Math.Abs(letterWeights[i]) * 9;

        var digits = new int[letters.Length];
        var used = new bool[10];

        if (!TryAssign(0, 0))
            throw new ArgumentException("The puzzle has no solution");

        return letters.Zip(digits).ToDictionary(pair => pair.First, pair => pair.Second);

        void AddWeights(string side, long sign)
        {
            foreach (var operand in side.Split(" + "))
            {
                leadingLetters.Add(operand[0]);

                var weight = sign;
                for (var i = operand.Length - 1; i >= 0; i--)
                {
                    weights[operand[i]] = weights.GetValueOrDefault(operand[i]) + weight;
                    weight *= 10;
                }
            }
        }

        bool TryAssign(int index, long sum)
        {
            if (index == letters.Length)
                return sum == 0;

            if (Math.Abs(sum) > remainingMaximum[index])
                return false;

            for (var digit = leadingLetters.Contains(letters[index]) ? 1 : 0; digit <= 9; digit++)
            {
                if (used[digit])
                    continue;

                used[digit] = true;
                digits[index] = digit;

                if (TryAssign(index + 1, sum + letterWeights[index] * digit))
                    return true;

                used[digit] = false;
            }

            return false;
        }
    }
}
