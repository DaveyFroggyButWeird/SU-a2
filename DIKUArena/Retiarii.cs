namespace DIKUArena;

using System;

public class Retiarii : Gladiator {
    // why does this guy have less health than everyone else lol
    public Retiarii(string name) : base(name, 15, 4, 15, 10, 1) {
    }

    public override void GetExperience() {
        Level += 1;
        Strength += 2;
        MaxHealth += 5;
        Dodge += 8;
        DoubleStrike += 5;
        ResetHealth();
    }
}
