using System;
namespace Game
{
    internal class Warrior : Player
    {
        public bool hasSword
        {
            get; private set;
        }
        public bool hasShield
        {
            get; private set;
        }
        public Warrior(string name) : base(name)
        {
            hasShield = true;
            hasSword = true;
        }

        public override void Attack(Player p2)
        {
            if (hasSword)
            {
                System.Console.WriteLine("Swish-Swash!");
                p2.Hp -= 2;
            }
            else
                base.Attack(p2);
        }

    }
}
