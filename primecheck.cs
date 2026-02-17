
int a = 2;
int b = 100;

        while (a <= b)
        {
            bool isPrime = true;

            // Check divisibility from 2 up to sqrt(a)
            for (int i = 2; i <= Math.Sqrt(a); i++)
            {
                if (a % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }

            if (isPrime)
            {
                Console.WriteLine(a);
            }

            a++;
        }
