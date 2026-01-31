using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("Демонстрация паттерна Singleton с подсчётом обращений");

        
        RequestCounter counter = RequestCounter.Instance;
        counter.SetAppName("APP");

        Task[] tasks = new Task[10];

        for (int i = 0; i < 10; i++)
        {
            int threadNumber = i;
            tasks[i] = Task.Run(() =>
            {
                
                RequestCounter instance = RequestCounter.Instance;

                
                Thread.Sleep(new Random().Next(50, 200));

                
                instance.IncrementRequest();

                Console.WriteLine($"Поток {threadNumber}: {instance.GetAppInfo()}");
            });
        }

        
        Task.WaitAll(tasks);

        Console.WriteLine("Результаты");
        string finalInfo = counter.GetAppInfo();
        Console.WriteLine($"Финальная статистика: {finalInfo}");
        Console.WriteLine("Проверка единственности экземпляра");
        RequestCounter anotherInstance = RequestCounter.Instance;
        Console.WriteLine($"Сравнение экземпляров: {object.ReferenceEquals(counter, anotherInstance)}");
        Console.WriteLine($"Счётчик всё тот же: {anotherInstance.GetRequestCount()}");
        Console.WriteLine();
        Console.ReadKey();
    }
}