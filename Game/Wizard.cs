using System;

namespace Game;
    internal class Wizard : Player
    {
        private int spellpower;
        public int Spellpower
        {
            get { return spellpower; }
            set
            {
                if(value < 0 || value > 10)
                    throw new ArgumentOutOfRangeException("spell power must be more than 0 and less than 10");
                spellpower = value;
            }
        }
        public void Castspell(Player p3)
        {
            Console.WriteLine("AbaCadabra");
            p3.Strength -= spellpower;
        }
        public Wizard(string name) : base(name)
        {
            spellpower = 1;
        }
    public override void Attack(Player p2)
    {
        System.Console.WriteLine("Fireball!");
        Castspell(p2);
    }
        
    }

