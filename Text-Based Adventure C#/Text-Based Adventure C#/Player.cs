internal class Player
{
    private string? Name { get; set; }
    private int Health { get; set; }
    private int MaxHealth { get; set; }
    private int Score { get; set; }
    private int Karma { get; set; }
    private List<string> Inventory { get; set; }
    private bool IsAlive => Health > 0;

    public Player(string? name)
    {
        Name = name;
        MaxHealth = 100;
        Health = MaxHealth;
        Score = 0;
        Karma = 0;
        Inventory = new List<string>();
    }

    
    /// Damages the player.
    public void TakeDamage(int amount)
    {
        Health -= amount;

        if (Health < 0)
        {
            Health = 0;
        }
    }

    
    /// Heals the player up to maximum health.
    public void Heal(int amount)
    {
        Health += amount;

        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }

    
    /// Adds score to the player.
    public void AddScore(int amount)
    {
        Score += amount;
    }

    
    /// Changes the player's karma.
    public void ChangeKarma(int amount)
    {
        Karma += amount;
    }

    
    /// Adds an item to the inventory.
    public void AddItem(string item)
    {
        Inventory.Add(item);
    }

    
    /// Checks if the player has an item.
    public bool HasItem(string item)
    {
        return Inventory.Contains(item);
    }

    
    /// Shows the player's current status.
    public void ShowStatus()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Health: {Health}/{MaxHealth}");
        Console.WriteLine($"Score: {Score}");
        Console.WriteLine($"Karma: {Karma}");

        if (Inventory.Count == 0)
        {
            Console.WriteLine("Inventory: Empty");
        }
        else
        {
            Console.WriteLine("Inventory: " + string.Join(", ", Inventory));
        }
    }
}