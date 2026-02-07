using System.Collections.Generic;

namespace PrimeCalculator.Services
{
    public static class PrimeService
    {
        public static List<int> CalculatePrimes(int limit)
        {
            var primes = new List<int>();

            if (limit < 2)
                return primes;

            bool[] sieve = new bool[limit + 1];
            for (int i = 2; i <= limit; i++)
                sieve[i] = true;

            for (int i = 2; i * i <= limit; i++)
            {
                if (sieve[i])
                {
                    for (int j = i * i; j <= limit; j += i)
                        sieve[j] = false;
                }
            }

            for (int i = 2; i <= limit; i++)
            {
                if (sieve[i])
                    primes.Add(i);
            }

            return primes;
        }
    }
}
