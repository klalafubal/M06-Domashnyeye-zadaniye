//ну это опять практика короче
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Observer;
public interface IObserver
{
    Task UpdateAsync(string stockSymbol, decimal newPrice);
}

public interface ISubject
{
    void Subscribe(string stockSymbol, IObserver observer);
    void Unsubscribe(string stockSymbol, IObserver observer);
    Task NotifyAsync(string stockSymbol);
}

public class StockExchange : ISubject
{
    private readonly ConcurrentDictionary<string, decimal> _stocks = new();
    //ключ - тикер акции
    private readonly ConcurrentDictionary<string, List<IObserver>> _subscribers = new();

    public void SetStockPrice(string stockSymbol, decimal newPrice)
    {
        _stocks[stockSymbol] = newPrice;
        Console.WriteLine($"\nБиржа: Акция {stockSymbol} = {newPrice} кромер");
        _ = NotifyAsync(stockSymbol); //асинхронный вызов без блокировки
    }

    public void Subscribe(string stockSymbol, IObserver observer)
    {
        var list = _subscribers.GetOrAdd(stockSymbol, _ => new List<IObserver>());
        lock (list) // безопасная подписка
        {
            if (!list.Contains(observer))
            {
                list.Add(observer);
                Console.WriteLine($"{observer.GetType().Name} подписался на {stockSymbol}");
            }
            else { Console.WriteLine($"{observer.GetType().Name} снова подписался на {stockSymbol}"); }
        }
    }

    public void Unsubscribe(string stockSymbol, IObserver observer)
    {
        if (_subscribers.TryGetValue(stockSymbol, out var list))
        {
            lock (list)
            {
                list.Remove(observer);
                Console.WriteLine($"{observer.GetType().Name} отписался от {stockSymbol}");
            }
        }
        else { Console.WriteLine($"{stockSymbol} не существует"); }
    }

    public async Task NotifyAsync(string stockSymbol)
    {
        if (_subscribers.TryGetValue(stockSymbol, out var list) && _stocks.TryGetValue(stockSymbol, out var price))
        {
            List<IObserver> observersCopy;
            lock (list)
            {
                observersCopy = new List<IObserver>(list);
            }

            var tasks = new List<Task>();
            foreach (var observer in observersCopy)
            {
                tasks.Add(observer.UpdateAsync(stockSymbol, price));
            }
            await Task.WhenAll(tasks);
        }
    }
}

//Наблюдатели
public class Trader : IObserver
{
    private readonly string _name;

    public Trader(string name) => _name = name;

    public Task UpdateAsync(string stockSymbol, decimal newPrice)
    {
        Console.WriteLine($"Трейдер {_name} получил уведомление: {stockSymbol} теперь стоит {newPrice} кромер");
        return Task.CompletedTask;
    }
}

public class TradingBot : IObserver
{
    private readonly string _botId;
    private readonly decimal _buyThreshold;
    private readonly decimal _sellThreshold;

    public TradingBot(string botId, decimal buyThreshold, decimal sellThreshold)
    {
        _botId = botId;
        _buyThreshold = buyThreshold;
        _sellThreshold = sellThreshold;
    }

    public Task UpdateAsync(string stockSymbol, decimal newPrice)
    {
        if (newPrice < _buyThreshold)
        {
            Console.WriteLine($"Робот {_botId} [ДЕЙСТВИЕ]: ПОКУПКА {stockSymbol} по цене {newPrice} кромер (ниже порога {_buyThreshold} кромер)");
        }
        else if (newPrice > _sellThreshold)
        {
            Console.WriteLine($"Робот {_botId} [ДЕЙСТВИЕ]: ПРОДАЖА {stockSymbol} по цене {newPrice} кромер (выше порога {_sellThreshold} кромер)");
        }
        return Task.CompletedTask;
    }
}

// Клиентский код
public class ProgramObserver
{
    public static async Task Main()
    {
        Console.WriteLine("=== Система биржевых торгов ===");

        var exchange = new StockExchange();

        var trader1 = new Trader("Земенхусолдзеворлдович");
        var trader2 = new Trader("Продовец говна");
        var robot1 = new TradingBot("Спамтон", buyThreshold: 150m, sellThreshold: 200m);

        exchange.Subscribe("GOVN", trader1);
        exchange.Subscribe("GOVN", robot1);
        exchange.Subscribe("ULVZ", trader2); // акии Уральского ликеро водочный завода
        exchange.Subscribe("ULVZ", robot1);

        exchange.SetStockPrice("AAPL", 180m);
        await Task.Delay(500); //имитация

        exchange.SetStockPrice("AAPL", 210m);
        await Task.Delay(500);

        exchange.SetStockPrice("TSLA", 140m);
        await Task.Delay(500);

        //дизлайк отписка
        exchange.Unsubscribe("AAPL", trader1);
        exchange.SetStockPrice("AAPL", 190m);
    }
}