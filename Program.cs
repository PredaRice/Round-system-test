using System.Linq.Expressions;

namespace Round_system_test
{
    internal class Program
    {
        static int damageAmount = 5;
        static int currentHealth = 30;
        static int blockedDamage = 2;
        static int specialAttack = 12;
        static bool blocking = false;
        static int playerHp = 20;
        static void Main(string[] args)
        {
            while (playerHp > 0 && currentHealth > 0)
            {
                Block();
                Attack();
                SpecialAttack();
            }

            if (playerHp > 0)
            {
                Console.WriteLine("\n Player has won!");
            }
            else if (currentHealth  > 0)
            {  
               Console.WriteLine("\n Player has won (2)!"); 
            }

            static void Block()
            {
                Console.WriteLine("\n Player turn:");

                if (blocking == true)
                {
                    Console.WriteLine("\ndragonName will block the incoming attack. Attack is reduced.");
                    currentHealth -= blockedDamage;
                    Console.WriteLine("\ndragonName's current health is: " + (currentHealth) + " hp.");
                }
                else
                {
                    Console.WriteLine("\ndragonName failed to block. dragonName is not attacking");
                    Console.WriteLine("\ndragonName's current health is: " + (currentHealth) + " hp.");
                }
                Console.WriteLine("-------------------------------------------------------------------------------------------");

            }

            static void Attack()
            {
                Console.WriteLine("\n Player turn:");

                if (blocking == true)
                {
                    Console.WriteLine("\ndragonName failed to attack. dragonName is blocking, dragonName will recieve reduced damage.");
                    currentHealth -= blockedDamage;
                    Console.WriteLine("\ndragonName's current health is: " + (currentHealth) + " hp.");

                }
                else
                {
                    Console.WriteLine("\ndragonName attacks dragonName! dragonName takes damageAmount and is now on currentHealth.");
                    currentHealth -= damageAmount;
                    Console.WriteLine("\ndragonName's current health is: " + (currentHealth) + " hp.");
                }
                Console.WriteLine("-------------------------------------------------------------------------------------------");
            }

            static void SpecialAttack()
            {
                Console.WriteLine("\n Player turn:");

                if (blocking == true)
                {
                    Console.WriteLine("\ndragonName failed to do a special attack. dragonName is blocking, dragonName will recieve reduced damage.");
                    currentHealth -= blockedDamage;
                    Console.WriteLine("\ndragonName's current health is: " + (currentHealth) + " hp.");
                }
                else
                {
                    Console.WriteLine("\ndragonName attacks dragonName with a special attack! dragonName takes specialAttack and is now on currentHealth. dragonName needs to rest, skips a turn.");
                    currentHealth -= specialAttack;
                    Console.WriteLine("\ndragonName's current health is: " + (currentHealth) + " hp.");
                    Rest();
                }
                Console.WriteLine("-------------------------------------------------------------------------------------------");
            }

            static void Rest()
            {
                Console.WriteLine("\ndragonName is exhausted after the special attack — skipping next turn.");
            }
        }
    }
}
