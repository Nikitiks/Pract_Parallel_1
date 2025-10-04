namespace Pract_Parallel_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Завдання 1
            //Створіть додаток, що використовує клас Parallel.У додатку вам необхідно обчислити факторіал числа(для цього використовуйте клас Parallel).
            
            int n = 20;
            object locker = new object();
            Parallel.For(1, n+1, (j) =>
            {
                lock(locker)
                {
                    long res = 1;
                    for (int i = 1; i <= j; i++)
                    {
                        res *= i;
                    }
                    Console.WriteLine($"Number {j} = factorial {res}, Thread id: {Thread.CurrentThread.ManagedThreadId} ");
                }
                
            });

            Console.WriteLine();

            Parallel.For(1, n + 1, Match.Factorial);

            Console.WriteLine("\n\n");
            //Завдання 2
            //Додайте до першого завдання можливість підрахунку кількості цифр у числі та суму всіх цифр числа.Операції повинні виконуватися паралельно.

            Parallel.For(1, n + 1, (j) =>
            {
                lock (locker)
                {
                    long res = 1;
                    for (int i = 1; i <= j; i++)
                    {
                        res *= i;
                    }
                    Console.WriteLine($"Number {j} = factorial {res}, Thread id: {Thread.CurrentThread.ManagedThreadId} ");
                    Console.WriteLine(new string('-', 50));
                }

                lock (locker)
                {
                    string num = j.ToString();
                    int count = num.Length;
                    Console.WriteLine($"Number {j} have count numbers {count}");
                    Console.WriteLine(new string('-', 50));
                }

                lock (locker)
                {
                    int[] arr = j.ToString().Select(ch => int.Parse(ch.ToString())).ToArray();
                    int sum = arr.Sum();
                    Console.WriteLine($"Number {j} have sum numbers {sum}");
                    Console.WriteLine(new string('|', 50)+"\n");
                }
            });

            //Завдання 3
            //Створіть додаток, що використовує клас Parallel і метод Parallel.For.Користувач передає межі діапазону, після чого деяка функція проектує таблицю множення для цього діапазону у файл.Наприклад, якщо передали межі 5 і 8, виведення буде таким:
            //            5 * 1 = 5
            //5 * 2 = 10......... .........
            //5 * 10 = 50
            //6 * 1 = 6
            //6 * 2 = 12.........
            //8 * 10 = 80

            int min = 2;
            int max = 23;
            string path = @"..\..\..\File\Multiple.txt";
            File.WriteAllText(path, "");
            Parallel.For(min, max, (i) =>
            {
                try
                {
                    lock (locker)
                    {
                        for (int m = 1; m <= 10; m++)
                            File.AppendAllText(path, $"{i} * {m} = {i * m}\n");

                        File.AppendAllText(path, new string('-', 20) + "\n");
                    }
                    
                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    
                }
            });
            //Завдання 4
            //Додаток зчитує набір цілих значень з файлу у список.Необхідно порахувати факторіал кожного числа.Для розв'язання задачі використовуйте метод Parallel.ForEach.

            string path1 = @"..\..\..\File\Numbers.txt";

            try
            {

                int[] arr1 = File.ReadAllText(path1).Split().Select(ch => int.Parse(ch.ToString())).ToArray();

                Parallel.ForEach(arr1, Match.Factorial);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("\n\n");
            //Завдання 5
            //Додаток зчитує набір цілих значень з файлу в список.Необхідно порахувати суму всіх чисел, максимум, мінімум.Для розв'язання задачі використовуйте можливості PLINQ.

            try
            {

                int[] arr1 = File.ReadAllText(path1).Split().Select(ch => int.Parse(ch.ToString())).ToArray();

                var maxNum = arr1.AsParallel().Max();
                var minNum = arr1.AsParallel().Min();
                var sum = arr1.AsParallel().Sum();

                Console.WriteLine($@"Max number: {maxNum}
Min number: {minNum}
Sum numbers: {sum}");
                             
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
