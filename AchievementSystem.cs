using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class AchievementSystem
    {
        private List<Achievement> achievements = new List<Achievement>();

        public void AddAchievement(Achievement achievement)
        {
            if (achievement == null)
            {
                Console.WriteLine("Ошибка: достижение не может быть null");
                return;
            }

            if (GetAchievement(achievement.Id) != null)
            {
                Console.WriteLine($"Ошибка: достижение с ID {achievement.Id} уже существует!");
                return;
            }

            achievements.Add(achievement);
            Console.WriteLine($"Добавлено достижение: {achievement.Name}");
        }

        public bool UnlockAchievement(int achievementId)
        {
            Achievement achievement = GetAchievement(achievementId);
            if (achievement == null)
            {
                Console.WriteLine($"Достижение с ID {achievementId} не найдено!");
                return false;
            }

            if (achievement.IsUnlocked)
            {
                Console.WriteLine($"Достижение '{achievement.Name}' уже разблокировано!");
                return false;
            }

            achievement.IsUnlocked = true;
            Console.WriteLine($"Разблокировано достижение: {achievement.Name}!");
            return true;
        }

        public Achievement GetAchievement(int achievementId)
        {
            foreach (var achievement in achievements)
            {
                if (achievement.Id == achievementId)
                    return achievement;
            }
            return null;
        }

        public int GetUnlockedCount()
        {
            int count = 0;
            foreach (var achievement in achievements)
            {
                if (achievement.IsUnlocked)
                    count++;
            }
            return count;
        }

        public List<Achievement> GetAllUnlocked()
        {
            List<Achievement> unlocked = new List<Achievement>();
            foreach (var achievement in achievements)
            {
                if (achievement.IsUnlocked)
                    unlocked.Add(achievement);
            }
            return unlocked;
        }

        public string GetProgress()
        {
            int unlocked = GetUnlockedCount();
            return $"Достижения:{unlocked}/{achievements.Count}";
        }
    }

    
}
