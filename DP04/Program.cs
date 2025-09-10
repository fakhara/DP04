namespace DP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapa ett skelett
            IEnemy enemy1 = EnemyGenerator.CreateEnemy("skeleton");
            enemy1.Attack();

            // Skapa ett troll
            IEnemy enemy2 = EnemyGenerator.CreateEnemy("troll");
            enemy2.Attack();
        }
    }

    public interface IEnemy
    {
        void Attack();
    }

    public class Skeleton : IEnemy
    {
        public void Attack()
        {
            Console.WriteLine("Skelettet hugger med sitt rostiga svärd!");
        }
    }

    public class Troll : IEnemy
    {
        public void Attack()
        {
            Console.WriteLine("Trollet kastar en sten och skriker!");
        }
    }

    public class EnemyGenerator
    {
        public static IEnemy CreateEnemy(string type)
        {
            switch (type.ToLower())
            {
                case "skeleton":
                    return new Skeleton();
                case "troll":
                    return new Troll();
                default:
                    throw new ArgumentException("Okänd fiendetyp");
            }
        }
    }
}
//Koden använder Factory Method Pattern.
//Låter dig skapa objekt utan att skriva new direkt i koden.
//Du frågar fabriken om ett objekt, och den bestämmer vilken klass som ska användas.
