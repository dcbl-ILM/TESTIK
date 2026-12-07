using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace УП1
{
    class Princess1
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public int Porucheniya { get; set; }
        public int Mood { get; set; }
        public int Beauty { get; set; }

        public Princess1()
        {
            Name = "Селестия";
            Country = "Эквестрия";
            Porucheniya = 10;
            Mood = 80;
            Beauty = 80;
        }

        // Информация о принцессе
        public string Info()
        {
            return $"Имя - {Name}\nКоролевство - {Country}\nПоручения: {Porucheniya}\nНастроение: {Mood}\nКрасота: {Beauty}";
        }

        // Выполнение поручений
        public void Vipol(int poruch)
        {
            Porucheniya += poruch;
            Mood += 10;
            Beauty -= 5;
            if (Mood > 100)
            {
                Mood = 100;
            }
        }

        // Участие в балу
        public void Bal()
        {
            Beauty += 15;
            Mood += 20;
            if (Mood > 100)
            {
                Mood = 100;
            }
            if (Beauty > 100)
            {
                Beauty = 100;
            }
        }

        // СБРОС
        public void Retake()
        {
            Name = "Алина";
            Country = "Русалия";
            Porucheniya = 0;
            Mood = 50;
            Beauty = 100;
        }

        // Путешествие 
        public void Traveling()
        {
            Mood += 10;
            Beauty -= 5;
            if (Mood > 100)
            {
                Mood = 100;
            }
            if (Beauty < 0)
            {
                Beauty = 0;
            }
        }

        // Магия красоты
        public void Magic()
        {
            Beauty += 20;
            Mood += 10;
            if (Beauty > 100)
            {
                Beauty = 100;
            }
            if (Mood > 100)
            {
                Mood = 100;
            }
        }
    }
}