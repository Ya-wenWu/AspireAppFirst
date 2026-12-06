namespace AspireAppFirst.TaskbarCafe.Game;

public enum CustomerPhase { Walking, Ordering, Waiting, Leaving }

public sealed class Customer
{
    public double X { get; set; }
    public CustomerPhase Phase { get; set; } = CustomerPhase.Walking;
    public double Timer { get; set; }
}

/// <summary>純 C# 遊戲邏輯,與 UI 無關,可單獨測試。</summary>
public sealed class CafeState
{
    public const double CounterX = 260;

    private readonly Random _rng = new();
    private double _spawnIn = 1;

    public List<Customer> Customers { get; } = [];
    public int Coins { get; private set; }
    public string Weather { get; private set; } = "rain";
    private double _weatherIn = 20;

    public void Update(double dt, double sceneWidth)
    {
        _spawnIn -= dt;
        if (_spawnIn <= 0 && Customers.Count < 3)
        {
            Customers.Add(new Customer { X = -20 });
            _spawnIn = 4 + _rng.NextDouble() * 4;
        }

        foreach (var c in Customers)
        {
            switch (c.Phase)
            {
                case CustomerPhase.Walking:
                    c.X += 40 * dt;
                    if (c.X >= CounterX - Customers.IndexOf(c) * 24)
                    {
                        c.Phase = CustomerPhase.Ordering;
                        c.Timer = 1.5;
                    }
                    break;
                case CustomerPhase.Ordering:
                case CustomerPhase.Waiting:
                    c.Timer -= dt;
                    if (c.Timer <= 0)
                    {
                        if (c.Phase == CustomerPhase.Ordering)
                        {
                            c.Phase = CustomerPhase.Waiting;
                            c.Timer = 3;
                        }
                        else
                        {
                            Coins += 5;
                            c.Phase = CustomerPhase.Leaving;
                        }
                    }
                    break;
                case CustomerPhase.Leaving:
                    c.X += 60 * dt;
                    break;
            }
        }

        Customers.RemoveAll(c => c.X > sceneWidth + 20);

        _weatherIn -= dt;
        if (_weatherIn <= 0)
        {
            Weather = Weather == "rain" ? "snow" : "rain";
            _weatherIn = 20;
        }
    }
}
