using System;

namespace Person
{
    public class Person
    {
        private int _ålder = 0;  // Privat fält - inkapslat

        // public int Ålder { get; set; }  // prop <tab> <tab>, auto getters och setters


        public int Ålder
        {
            get
            {
                return _ålder;  // Getter: returnerar värdet
            }
            set
            {
                if (value >= 0 && value <= 150) // value implicit nyckelord i C#
                {
                    _ålder = value;  // Setter: validerar och sätter värdet
                }
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person();
            p.Ålder = 25;      // OK: sätter via setter, Blir det internt: p.Ålder.set(25); Kompilatorn översätter till detta
            Console.WriteLine(p.Ålder);  // 25: läser via getter

            p.Ålder = -5;      // Ignoreras: validering i setter
            Console.WriteLine(p.Ålder);  // Är fortfarande 25
        }
    }



}        
    /* Vanliga varianter
       1. Fullständig property 
          public int Ålder { get { return _ålder; } set { _ålder = value; } }

       2. Auto-property (enklast, compiler skapar fält)
          public int Ålder { get; set; }

       3. Expression-bodied (kortast)
          public int Ålder { get => _ålder; set => _ålder = value; }

       4. Endast get (read-only)
          public int Ålder { get => _ålder; private set; }
    */

