using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_Belyaev_C#
{
    internal class Player
    {
        private int health = 100;

        public void TakeDamage(int damage)
        {
            if(damage > 0)
            {
                health -= damage;
                Console.WriteLine($"песрнаж получил урона:" +
                    $"{damage}. Осталось здоровья: {health}.");
            }
        }
        public int GetHealth() { return health; }
    }
}
