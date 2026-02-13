namespace DIKUArena;

using System.Collections.Generic;
using System;

class Program {
    static void Main(string[] args) {
        Gladiator samnite = new Samnite("Boris");
        Gladiator traex = new Traex("Oleks");
        Gladiator retiarii = new Retiarii("Professor Boss");

        Arena arena = new Arena();


        Gladiator winner1 = arena.Battle(samnite, traex);
        Console.WriteLine($"the winner was: {winner1.Name}");

        // i should probably add a tournament here too but whatever
        Gladiator winner2 = arena.Battle(winner1, retiarii);
        Console.WriteLine($"and the final winnr is: {winner2.Name}");
    }
}
