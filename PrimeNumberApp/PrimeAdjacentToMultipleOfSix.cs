using System;
using System.Threading.Tasks;

class PrimeAdjacentToMultipleOfSix
{
    static void Main()
    {
        long maxLimit = 1000000000;
        bool counterexampleFound = false;
        long counterexample = 0;
        object lockObj = new object();

        Console.WriteLine($"Checking all primes up to {maxLimit:N0} using parallel processing...");
        Console.WriteLine($"Number of processors: {Environment.ProcessorCount}");
        var startTime = DateTime.Now;

        // Parallel processing with chunk-based approach
        int partitionCount = Environment.ProcessorCount * 4; // More partitions for better load balancing
        long chunkSize = maxLimit / partitionCount;

        Parallel.For(0, partitionCount, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, partition =>
        {
            if (counterexampleFound) return;

            long rangeStart = 7 + (partition * chunkSize);
            long rangeEnd = partition == partitionCount - 1 ? maxLimit : rangeStart + chunkSize;

            for (long num = rangeStart; num <= rangeEnd && !counterexampleFound; num++)
            {
                if (IsPrime(num))
                {
                    if (!IsAdjacentToMultipleOfSix(num))
                    {
                        lock (lockObj)
                        {
                            if (!counterexampleFound)
                            {
                                counterexampleFound = true;
                                counterexample = num;
                            }
                        }
                        return;
                    }
                }
            }
        });

        var endTime = DateTime.Now;
        var elapsed = endTime - startTime;

        if (counterexampleFound)
        {
            Console.WriteLine($"Counterexample found: {counterexample} is prime but not adjacent to a multiple of 6.");
        }
        else
        {
            Console.WriteLine($"✓ The theory holds for all primes up to {maxLimit:N0}");
        }

        Console.WriteLine($"Time elapsed: {elapsed.TotalSeconds:F2} seconds");
    }

    static bool IsPrime(long n)
    {
        if (n <= 1) return false;
        if (n == 2 || n == 3) return true;
        if (n % 2 == 0 || n % 3 == 0) return false;

        long limit = (long)Math.Sqrt(n);
        for (long i = 5; i <= limit; i += 6)
        {
            if (n % i == 0 || n % (i + 2) == 0)
                return false;
        }
        return true;
    }

    static bool IsAdjacentToMultipleOfSix(long n)
    {
        return (n + 1) % 6 == 0 || (n - 1) % 6 == 0;
    }
}
