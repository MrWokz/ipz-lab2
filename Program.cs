// Лабораторна робота №2. Основи мови C#: типи даних, змінні та оператори.
Console.OutputEncoding = System.Text.Encoding.UTF8;
// Консольний варіант: Debug.Log() з Unity замінено на Console.WriteLine().

// ---------- Основне завдання: DataTypes ----------
var data = new DataTypes();
data.Start();

Console.WriteLine();

// ---------- Самостійна робота: EnemyStats ----------
var orc = new EnemyStats { enemyName = "Orc", attackPower = 25, health = 120, speed = 3.5f };
orc.Start();

// ==================== Класи ====================

/// <summary>Змінні різних типів, арифметика, логічні перевірки, об'єднання рядків.</summary>
class DataTypes
{
    // У Unity ці поля були б public і редагувалися в Inspector.
    public int health = 100;
    public float speed = 4.5f;
    public bool isAlive = true;
    public string playerName = "Hero";
    public char rank = 'A';
    public double score = 1234.56;
    public long bigNumber = 9_000_000_000L;

    public void Start()
    {
        Console.WriteLine("=== Типи даних ===");
        Console.WriteLine("Health: " + health);
        Console.WriteLine("Speed: " + speed);
        Console.WriteLine("IsAlive: " + isAlive);
        Console.WriteLine("Name: " + playerName);
        Console.WriteLine("Rank: " + rank);
        Console.WriteLine("Score: " + score);
        Console.WriteLine("BigNumber: " + bigNumber);

        Console.WriteLine();
        Console.WriteLine("=== Арифметичні оператори ===");
        int a = 17, b = 5;
        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} * {b} = {a * b}");
        Console.WriteLine($"{a} / {b} = {a / b} (цілочисельне ділення)");
        Console.WriteLine($"{a} / {(float)b} = {a / (float)b} (дробове ділення)");
        Console.WriteLine($"{a} % {b} = {a % b} (остача)");

        Console.WriteLine();
        Console.WriteLine("=== Логічні та порівняльні оператори ===");
        bool healthPositive = health > 0;
        Console.WriteLine("Чи здоров'я більше 0? " + healthPositive);
        Console.WriteLine("health >= 100 && isAlive: " + (health >= 100 && isAlive));
        Console.WriteLine("health < 50 || speed > 4: " + (health < 50 || speed > 4));
        Console.WriteLine("!isAlive: " + !isAlive);
        Console.WriteLine("health != 100: " + (health != 100));

        Console.WriteLine();
        Console.WriteLine("=== Об'єднання рядків ===");
        string message = playerName + " has " + health + " HP and moves at speed " + speed;
        Console.WriteLine(message);

        // Зміна значень (у Unity це робиться в Inspector) і повторна перевірка.
        health = 0;
        isAlive = health > 0;
        Console.WriteLine();
        Console.WriteLine($"Після зміни health = {health}: isAlive = {isAlive}");
    }
}

/// <summary>Самостійна робота: дані ворога та розрахунок шкоди.</summary>
class EnemyStats
{
    public string enemyName = "";
    public int attackPower;
    public int health;
    public float speed;

    public void Start()
    {
        Console.WriteLine("=== EnemyStats ===");
        Console.WriteLine($"Enemy {enemyName}: HP={health}, attack={attackPower}, speed={speed}");

        int playerArmor = 5;
        int critMultiplier = 2;
        int baseDamage = attackPower - playerArmor;          // віднімання
        int critDamage = baseDamage * critMultiplier;          // множення
        float perSecond = attackPower / 2.5f;                  // ділення (удар раз на 2.5 с)
        int hitsToKill = (int)Math.Ceiling(100.0 / baseDamage); // скільки ударів до смерті гравця з 100 HP

        Console.WriteLine($"Enemy {enemyName} deals {attackPower} damage");
        Console.WriteLine($"Шкода з урахуванням броні гравця ({playerArmor}): {baseDamage}");
        Console.WriteLine($"Критична шкода (x{critMultiplier}): {critDamage}");
        Console.WriteLine($"Шкода за секунду: {perSecond}");
        Console.WriteLine($"Ударів до перемоги над гравцем (100 HP): {hitsToKill}");
        Console.WriteLine(health > 0 ? "Стан: ворог живий" : "Стан: ворог переможений");
    }
}
