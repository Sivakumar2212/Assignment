```csharp
using System;
using System.Collections.Generic;

namespace SimplePatterns
{
    // 1. Behavioral - Observer (News updates)
    interface ISubscriber { void Update(string news); }
    class Subscriber : ISubscriber
    {
        string name;
        public Subscriber(string n) { name = n; }
        public void Update(string news) => Console.WriteLine($"{name} got news: {news}");
    }
    class NewsAgency
    {
        List<ISubscriber> subs = new();
        public void Add(ISubscriber s) => subs.Add(s);
        public void Notify(string news)
        {
            foreach (var s in subs) s.Update(news);
        }
    }

    // 2. Behavioral - Strategy (Payment)
    interface IPayment { void Pay(int amount); }
    class CardPayment : IPayment { public void Pay(int amt) => Console.WriteLine($"Paid {amt} by Card"); }
    class UpiPayment : IPayment { public void Pay(int amt) => Console.WriteLine($"Paid {amt} by UPI"); }
    class Shop
    {
        IPayment payment;
        public Shop(IPayment p) { payment = p; }
        public void Checkout(int amt) => payment.Pay(amt);
    }

    // 3. Creational - Singleton (Logger)
    class Logger
    {
        private static Logger instance = new Logger();
        private Logger() { }
        public static Logger Instance => instance;
        public void Log(string msg) => Console.WriteLine("Log: " + msg);
    }

    // 4. Creational - Factory (Shape creator)
    interface IShape { void Draw(); }
    class Circle : IShape { public void Draw() => Console.WriteLine("Drawing Circle"); }
    class Square : IShape { public void Draw() => Console.WriteLine("Drawing Square"); }
    class ShapeFactory
    {
        public IShape GetShape(string type)
        {
            if (type == "circle") return new Circle();
            else return new Square();
        }
    }

    // 5. Structural - Adapter (Charger)
    interface IUsb { void Charge(); }
    class UsbCharger : IUsb { public void Charge() => Console.WriteLine("USB charging"); }
    class TypeC { public void ChargeTypeC() => Console.WriteLine("Type-C charging"); }
    class TypeCAdapter : IUsb
    {
        TypeC charger = new TypeC();
        public void Charge() => charger.ChargeTypeC();
    }

    // 6. Structural - Decorator (Coffee)
    interface ICoffee { string Get(); }
    class SimpleCoffee : ICoffee { public string Get() => "Coffee"; }
    class MilkDecorator : ICoffee
    {
        ICoffee coffee;
        public MilkDecorator(ICoffee c) { coffee = c; }
        public string Get() => coffee.Get() + " + Milk";
    }

    class Program
    {
        static void Main()
        {
            // Observer
            var agency = new NewsAgency();
            agency.Add(new Subscriber("Alice"));
            agency.Add(new Subscriber("Bob"));
            agency.Notify("Breaking News!");

            // Strategy
            new Shop(new CardPayment()).Checkout(500);
            new Shop(new UpiPayment()).Checkout(300);

            // Singleton
            Logger.Instance.Log("Hello World");

            // Factory
            var factory = new ShapeFactory();
            factory.GetShape("circle").Draw();

            // Adapter
            IUsb charger = new TypeCAdapter();
            charger.Charge();

            // Decorator
            ICoffee coffee = new MilkDecorator(new SimpleCoffee());
            Console.WriteLine(coffee.Get());
        }
    }
}
```
