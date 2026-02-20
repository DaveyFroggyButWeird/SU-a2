namespace DIKUArena;

using System;

public class Samnite : Gladiator {
    public Samnite(string name) : base(name, 20, 6, 5, 10, 1) {
    }

    public override void GetExperience() {
        Level += 1;
        Strength += 3;
        MaxHealth += 15;

        Dodge += 2;
        DoubleStrike += 5;
        ResetHealth();
    }
}
