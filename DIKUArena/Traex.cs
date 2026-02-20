namespace DIKUArena;

using System;

public class Traex : Gladiator {
    public Traex(string name) : base(name, 30, 4, 10, 15, 1) {
    }

    public override void GetExperience() {
        Level += 1;
        Strength += 2;
        MaxHealth += 10;
        Dodge += 5;
        DoubleStrike += 8;
        ResetHealth();
    }
}
