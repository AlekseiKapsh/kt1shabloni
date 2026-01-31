using System;
using System.Threading;
public sealed class RequestCounter
{
    
    private static RequestCounter _instance = null;
    private static readonly object _lock = new object();
    private int _requestCount = 0;
    private string _appName = "MyApplication";

    
    private RequestCounter()
    {
        Console.WriteLine("RequestCounter инициализирован");
        
    }

    public static RequestCounter Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new RequestCounter();
                    }
                }
            }
            return _instance;
        }
    }
    public void IncrementRequest()
    {
        Interlocked.Increment(ref _requestCount);
        Console.WriteLine($"Запрос #{_requestCount} обработан");
    }

    public int GetRequestCount()
    {
        return _requestCount;
    }

    public void SetAppName(string name)
    {
        _appName = name;
    }

    public string GetAppInfo()
    {
        return $"Приложение: {_appName}, Всего запросов: {_requestCount}";
    }
    public void ResetCounter()
    {
        _requestCount = 0;
        Console.WriteLine("Счётчик сброшен");
    }
}