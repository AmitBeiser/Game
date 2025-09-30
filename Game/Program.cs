using Game;
Player[] players = new Player[5];
players[0] = new Wizard("amit");
players[1] = new Warrior("ori");
players[2] = new Player("ido");
players[3] = new Wizard("gal");
players[4] = new Player("noah");
for (int i = 0; i < players.Length; i++)
{
    if (players[i] is Warrior)
        for (int j = 0; j < players.Length; i++)
        {
            if (players[j] is Wizard)
                players[i].Attack(players[j]);
        }
    else if (players[i] is Wizard)
        ((Wizard)players[i]).Spellpower += 4;
}