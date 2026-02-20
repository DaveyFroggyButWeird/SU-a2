namespace DIKUArena;

using System;

public class Gladiator {
    private Random rand = new Random();


    private string name;
    public string Name {
        get { return name; }
        private set { name = value; }
    }

    private int maxHealth;
    public int MaxHealth {
        get { return maxHealth; }
        protected set { maxHealth = value; }
    }

    private int level;
    public int Level {
        get { return level; }
        protected set { level = value; }
    }

    private int strength;
    public int Strength {
        get { return strength; }
        protected set { strength = value; }
    }

    // i genuinely dont understand why we need both a field AND a property
    private int dodge;
    public int Dodge {
        get { return dodge; }
        protected set {
            if (value > 60) {
                dodge = 60;
            } else {
                dodge = value;
            }
        }
    }

    private int doubleStrike;
    public int DoubleStrike {
        get { return doubleStrike; }
        protected set {
            if (value > 60) {
                doubleStrike = 60;
            } else {
                doubleStrike = value;
            }
        }
    }

    private int health;
    public int Health {
        get { return health; }
        protected set {
            if (value < 0) {
                health = 0;
            } else if (value > maxHealth) {
                health = maxHealth;
            } else {
                health = value;
            }
        }
    }


    public Gladiator(string name) {
        Name = name;
        MaxHealth = 20;
        Health = 20;
        Strength = 4;
        Dodge = 10;
        DoubleStrike = 10;
        Level = 1;
    }

    protected Gladiator(string name, int maxHealth, int strength,
        int dodge, int doubleStrike, int level) {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Strength = strength;
        Dodge = dodge;
        DoubleStrike = doubleStrike;
        Level = level;
    }

    public bool HasLost() {
        return Health <= 0;
    }

    // todo check if this works right
    public bool LoseHealth(int amount) {
        int roll = rand.Next(101);
        if (Dodge > roll) {
            Console.WriteLine($"{Name} dodged the atack lol");
            return false;
        }

        Health -= amount;
        return true;
    }

    public void Attack(Gladiator opponent) {
        int roll = rand.Next(101);
        int damage = Strength;
        if (DoubleStrike > roll) {
            damage = 2 * Strength;
            Console.WriteLine($"{Name} lands a doubble strike!!");
        }

        Console.WriteLine($"{Name} hits {opponent.Name} for {damage} points of draning.");
        opponent.LoseHealth(damage);
    }


    public virtual void GetExperience() {
        Level += 1;
    }

    public void ResetHealth() {
        Health = MaxHealth;
    }

    public override string ToString() {
        return $"Name: {Name}, Level: {Level}, Helth: {Health}/{MaxHealth}";
    }
}
