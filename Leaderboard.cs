using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Leaderboard
    {
        List<PlayerScore> scores = new List<PlayerScore>();
        public void AddScore(string playerName, int score)
        {
            if (score < 0)
            {
                Console.WriteLine("Ошибка: счет не может быть отрицательным!");
                return;
            }

            if (string.IsNullOrWhiteSpace(playerName))
            {
                Console.WriteLine("Ошибка: имя игрока не может быть пустым!");
                return;
            }

            PlayerScore existingPlayer = null;
            foreach (var player in scores)
            {
                if (player.PlayerName == playerName)
                {
                    existingPlayer = player;
                    break;
                }
            }

            if (existingPlayer != null)
            {
                if (score > existingPlayer.Score)
                {
                    Console.WriteLine($"Обновлен счет игрока {playerName}: {existingPlayer.Score} -> {score}");
                    existingPlayer.Score = score;
                }
                else
                {
                    Console.WriteLine($"Счет игрока {playerName} не обновлен (новый счет {score} <= текущего {existingPlayer.Score})");
                }
            }
            else
            {
                scores.Add(new PlayerScore { PlayerName = playerName, Score = score });
                Console.WriteLine($"Добавлен новый игрок {playerName} со счетом {score}");
            }

            SortScores();
        }

        public List<PlayerScore> GetTopPlayers(int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Ошибка: количество должно быть больше 0!");
                return new List<PlayerScore>();
            }

            if (count > scores.Count)
                count = scores.Count;

            List<PlayerScore> topPlayers = new List<PlayerScore>();
            for (int i = 0; i < count; i++)
            {
                topPlayers.Add(scores[i]);
            }
            return topPlayers;
        }

        public int GetPlayerRank(string playerName)
        {
            for (int i = 0; i < scores.Count; i++)
            {
                if (scores[i].PlayerName == playerName)
                    return i + 1;
            }
            return -1;
        }

        public double GetAverageScore()
        {
            if (scores.Count == 0)
                return 0;

            int total = 0;
            foreach (var player in scores)
            {
                total += player.Score;
            }
            return Math.Round(total / (double)scores.Count, 2);
        }

        private void SortScores()
        {
            for (int i = 0; i < scores.Count - 1; i++)
            {
                for (int j = 0; j < scores.Count - i - 1; j++)
                {
                    if (scores[j].Score < scores[j + 1].Score)
                    {
                        PlayerScore temp = scores[j];
                        scores[j] = scores[j + 1];
                        scores[j + 1] = temp;
                    }
                }
            }
        }


    }
    
}
