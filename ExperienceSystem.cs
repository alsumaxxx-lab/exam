using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class ExperienceSystem
    {
        private int currentExp;
        private int currentLevel;
        private int expToNextLevel;

        public int CurrentLevel
        { 
            get 
            { 
                return currentLevel; 
            } 
        }
        public int CurrentExp
        {
            get
            {
                return currentExp;
            }
        }

        public int ExpToNextLevel
        {
            get
            {
                return expToNextLevel;
            }
        }

        public ExperienceSystem()
        {
            currentLevel = 1;
            currentExp = 0;
            CalculateExpToNextLevel();
        }

        public void AddExperience(int exp)
        {
            if (exp < 0)
            {
                Console.WriteLine("Ошибка: нельзя добавить отрицательное количество опыта");
                return;
            }

            currentExp += exp;
            Console.WriteLine($"Добавлено {exp} опыта. Текущий опыт: {currentExp}/{expToNextLevel}");

            while (currentExp >= expToNextLevel)
            {
                int excessExp = currentExp - expToNextLevel;
                currentLevel++;
                Console.WriteLine($"Вы достигли уровня {currentLevel}!");

                CalculateExpToNextLevel();
                currentExp = excessExp;

                Console.WriteLine($"Текущий прогресс: Уровень {currentLevel}, опыт {currentExp}/{expToNextLevel}");
            }
        }

        public string GetProgress()
        {
            return $"Уровень {currentLevel}: {currentExp}/{expToNextLevel} XP";
        }

        private void CalculateExpToNextLevel()
        {
            expToNextLevel = 100 * currentLevel * currentLevel;
        }

    }
}
       