/*
 * Файл: ArrayManager.cs
 * Опис: Клас для керування колекцією масивів рядків.
 * Забезпечує додавання, видалення, отримання масивів,
 * а також операції злиття та поелементного зчеплення.
 */

using System;
using System.Collections.Generic;

namespace Kursova_Shuiskiy
{
    public class ArrayManager
    {
        /* Список масивів рядків */
        private List<StringArray> arrays;

        /* Кількість масивів у колекції */
        public int Count
        {
            get { return arrays.Count; }
        }

        /* Ініціалізація менеджера масивів */
        public ArrayManager()
        {
            arrays = new List<StringArray>();
        }

        /* Додавання нового масиву */
        public void Add(StringArray array)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            arrays.Add(array);
        }

        /* Видалення масиву за індексом */
        public void Remove(int index)
        {
            if (index < 0 || index >= arrays.Count)
                throw new IndexOutOfRangeException("Невірний індекс масиву");

            arrays.RemoveAt(index);
        }

        /* Отримання масиву за індексом */
        public StringArray Get(int index)
        {
            if (index < 0 || index >= arrays.Count)
                throw new IndexOutOfRangeException("Невірний індекс масиву");

            return arrays[index];
        }

        /* Формування інформації для відображення у списку */
        public string[] GetInfo()
        {
            string[] result = new string[arrays.Count];

            for (int i = 0; i < arrays.Count; i++)
                result[i] = $"Масив {i} ({arrays[i].Length} елементів)";

            return result;
        }

        /* Поелементне зчеплення двох масивів та заміна першого */
        public void ConcatenateAndReplace(int first, int second)
        {
            Validate(first);
            Validate(second);

            StringArray result = arrays[first] + arrays[second];

            arrays[first] = result;
            Remove(second);
        }

        /* Злиття двох масивів без повторів та заміна першого */
        public void MergeAndReplace(int first, int second)
        {
            Validate(first);
            Validate(second);

            StringArray result = arrays[first] | arrays[second];

            arrays[first] = result;
            Remove(second);
        }

        /* Перевірка коректності індексу */
        private void Validate(int index)
        {
            if (index < 0 || index >= arrays.Count)
                throw new IndexOutOfRangeException("Індекс масиву виходить за межі");
        }

        /* Очищення всіх масивів */
        public void Clear()
        {
            arrays.Clear();
        }
    }
}