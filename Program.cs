using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1 ЗАДАНИЕ");
            ExperienceSystem expSystem = new ExperienceSystem();
            Console.WriteLine($"Начальное состояние: {expSystem.GetProgress()}");

            expSystem.AddExperience(150);
            expSystem.AddExperience(1500);
            expSystem.AddExperience(1500);
            expSystem.AddExperience(-50);

            Console.WriteLine($"\nТекущий прогресс: {expSystem.GetProgress()}");

            Console.WriteLine("2 ЗАДАНИЕ");
            AchievementSystem achievementSystem = new AchievementSystem();
            achievementSystem.AddAchievement(new Achievement
            {
                Id = 1,
                Name = "Первые шаги",
                Description = "Начните игру",
                IsUnlocked = false
            });
            achievementSystem.AddAchievement(new Achievement
            {
                Id = 2,
                Name = "Коллекционер",
                Description = "Соберите 10 предметов",
                IsUnlocked = false
            });
            achievementSystem.AddAchievement(new Achievement
            {
                Id = 3,
                Name = "Мастер битв",
                Description = "Победите 100 врагов",
                IsUnlocked = false
            });

            achievementSystem.UnlockAchievement(1);
            achievementSystem.UnlockAchievement(1);
            achievementSystem.UnlockAchievement(5);

            Console.WriteLine(achievementSystem.GetProgress());

            Console.WriteLine("3 ЗАДАНИЕ");
            Leaderboard leaderboard = new Leaderboard();
            leaderboard.AddScore("Иван", 1500);
            leaderboard.AddScore("Мария", 2000);
            leaderboard.AddScore("Петр", 1200);
            leaderboard.AddScore("Иван", 1800);
            leaderboard.AddScore("Иван", 1000);

            var topPlayers = leaderboard.GetTopPlayers(3);
            Console.WriteLine("Топ 3 игрока:");
            foreach (var player in topPlayers)
            {
                Console.WriteLine($"  {player.PlayerName}: {player.Score}");
            }

            Console.WriteLine($"Рейтинг Марии: {leaderboard.GetPlayerRank("Мария")}");
            Console.WriteLine($"Рейтинг несуществующего игрока: {leaderboard.GetPlayerRank("Алексей")}");
            Console.WriteLine($"Средний счет: {leaderboard.GetAverageScore()}");

            Console.WriteLine("4 ЗАДАНИЕ");
            GameItem[] items = new GameItem[]
            {
            new GameItem { Id = 1, Name = "Меч", Value = 100 },
            new GameItem { Id = 2, Name = "Щит", Value = 50 },
            new GameItem { Id = 3, Name = "Кольцо", Value = 200 },
            new GameItem { Id = 4, Name = "Зелье", Value = 25 },
            new GameItem { Id = 5, Name = "Лук", Value = 150 }
            };

            GameDataManager manager = new GameDataManager(items);
            manager.PrintItems();

            var foundItems = manager.FindItemsByValue(50, 150);
            Console.WriteLine("\nПредметы со значением от 50 до 150:");
            foreach (var item in foundItems)
            {
                Console.WriteLine($"  {item.Name}: {item.Value}");
            }

            Console.WriteLine($"\nМаксимальное значение: {manager.GetMaxValue()}");
            Console.WriteLine($"Минимальное значение: {manager.GetMinValue()}");

            manager.SortByValue();
            manager.PrintItems();

            GameDataManager emptyManager = new GameDataManager(new GameItem[0]);
            Console.WriteLine($"\nМинимальное значение в пустом массиве: {emptyManager.GetMinValue()}");


        }
    }
}
