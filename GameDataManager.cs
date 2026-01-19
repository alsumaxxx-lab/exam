using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class GameDataManager
    {
        private GameItem[] items;

        public GameDataManager(GameItem[] gameItems)
        {
            items = gameItems ?? new GameItem[0];
        }

        public GameItem FindItemById(int id)
        {
            foreach (var item in items)
            {
                if (item.Id == id)
                    return item;
            }
            return null;
        }

        public GameItem[] FindItemsByValue(int minValue, int maxValue)
        {
            if (minValue > maxValue)
            {
                Console.WriteLine("Ошибка: минимальное значение не может быть больше максимального");
                return new GameItem[0];
            }

            List<GameItem> result = new List<GameItem>();
            foreach (var item in items)
            {
                if (item.Value >= minValue && item.Value <= maxValue)
                    result.Add(item);
            }
            return result.ToArray();
        }

        public void SortByValue()
        {
            if (items.Length == 0)
            {
                Console.WriteLine("Массив пуст, сортировка не требуется.");
                return;
            }

            for (int i = 0; i < items.Length - 1; i++)
            {
                for (int j = 0; j < items.Length - i - 1; j++)
                {
                    if (items[j].Value < items[j + 1].Value)
                    {
                        
                        GameItem temp = items[j];
                        items[j] = items[j + 1];
                        items[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Массив отсортирован по убыванию");
        }

        public int GetMaxValue()
        {
            if (items.Length == 0)
            {
                Console.WriteLine("Массив пуст");
                return -1;
            }

            int max = items[0].Value;
            for (int i = 1; i < items.Length; i++)
            {
                if (items[i].Value > max)
                    max = items[i].Value;
            }
            return max;
        }

        public int GetMinValue()
        {
            if (items.Length == 0)
            {
                Console.WriteLine("Массив пуст");
                return -1;
            }

            int min = items[0].Value;
            for (int i = 1; i < items.Length; i++)
            {
                if (items[i].Value < min)
                    min = items[i].Value;
            }
            return min;
        }

        public void PrintItems()
        {
            if (items.Length == 0)
            {
                Console.WriteLine("Массив пуст");
                return;
            }

            Console.WriteLine("Предметы в массиве:");
            foreach (var item in items)
            {
                Console.WriteLine($"  ID: {item.Id}, Название: {item.Name}, Значение: {item.Value}");
            }
        }
    }
}
