namespace DIKUArena;

using System;
using System.Collections.Generic;

public class Arena {
    public Arena() {
    }

    public Gladiator Battle(Gladiator g1, Gladiator g2) {
        Console.WriteLine("fight til death!!");
        int round = 1;
        Gladiator current = g1;
        Gladiator inactive = g2;

        while (!g1.HasLost() && !g2.HasLost()) {
            Console.WriteLine("ROUND: {0}", round);
            current.Attack(inactive);

            Gladiator temp = current;
            current = inactive;
            inactive = temp;
            round++;

        }

        Gladiator winner;
        if (g1.HasLost()) {
            winner = g2;
        } else {
            winner = g1;
        }

        Console.WriteLine("the winnner is: {0}", winner);
        winner.GetExperience();
        return winner;
    }

    // this took me like an hour to get right I dont even know how i wanna kms ngl
    public Gladiator RunTournament(List<Gladiator> players) {

        List<Gladiator> contestants = new List<Gladiator>(players);

        while (contestants.Count > 1) {
            List<Gladiator> winners = new List<Gladiator>();

            while (contestants.Count >= 2) {
                Gladiator first = contestants[0];
                contestants.RemoveAt(0);
                Gladiator second = contestants[0];
                contestants.RemoveAt(0);

                Gladiator winner = Battle(first, second);
                winners.Add(winner);
            }

            if (contestants.Count == 1) {
                winners.Add(contestants[0]);
            }

            contestants = winners;
        }

        return contestants[0];
    }
}
