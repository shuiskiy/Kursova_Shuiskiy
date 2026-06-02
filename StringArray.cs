/*
 * Файл: StringArray.cs
 * Опис: Клас одномірного масиву рядків.
 * Забезпечує роботу з індексатором, операції зчеплення,
 * злиття без повторів та виведення елементів масиву.
 */

using System;
using System.Text;

namespace Kursova_Shuiskiy
{
    public class StringArray
    {
        /* Внутрішній масив рядків */
        private CustomString[] items;

        /* Кількість елементів у масиві */
        public int Length
        {
            get { return items.Length; }
        }

        /* Створення порожнього масиву */
        public StringArray()
        {
            items = new CustomString[0];
        }

        /* Створення масиву заданого розміру */
        public StringArray(int size)
        {
            if (size < 0)
                throw new ArgumentException("Розмір не може бути від'ємним");

            items = new CustomString[size];

            for (int i = 0; i < size; i++)
                items[i] = new CustomString("");
        }

        /* Створення масиву на основі існуючого */
        public StringArray(CustomString[] array)
        {
            if (array == null)
            {
                items = new CustomString[0];
                return;
            }

            items = new CustomString[array.Length];

            for (int i = 0; i < array.Length; i++)
                items[i] = array[i];
        }

        /* Індексатор з перевіркою виходу за межі */
        public CustomString this[int index]
        {
            get
            {
                if (index < 0 || index >= items.Length)
                    throw new IndexOutOfRangeException("Вихід за межі масиву");

                return items[index];
            }
            set
            {
                if (index < 0 || index >= items.Length)
                    throw new IndexOutOfRangeException("Вихід за межі масиву");

                items[index] = value;
            }
        }

        /* Отримання одного елемента масиву */
        public string GetElement(int index)
        {
            return this[index].ToString();
        }

        /* Виведення всіх елементів масиву */
        public string PrintAll()
        {
            if (items.Length == 0)
                return "[порожній масив]";

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < items.Length; i++)
                sb.AppendLine($"[{i}] {items[i]}");

            return sb.ToString();
        }

        /* Перетворення масиву у текст */
        public override string ToString()
        {
            return PrintAll();
        }

        /* Поелементне зчеплення двох масивів */
        public static StringArray Concatenate(StringArray a, StringArray b)
        {
            int size = Math.Min(a.Length, b.Length);

            StringArray result = new StringArray(size);

            for (int i = 0; i < size; i++)
                result[i] = a[i] + b[i];

            return result;
        }

        /* Оператор + для зчеплення масивів */
        public static StringArray operator +(StringArray a, StringArray b)
        {
            return Concatenate(a, b);
        }

        /* Злиття двох масивів без повторів */
        public static StringArray Merge(StringArray a, StringArray b)
        {
            CustomString[] temp = new CustomString[a.Length + b.Length];
            int k = 0;

            /* Додавання першого масиву */
            for (int i = 0; i < a.Length; i++)
                temp[k++] = a[i];

            /* Додавання другого масиву без дублікатів */
            for (int i = 0; i < b.Length; i++)
            {
                bool exists = false;

                for (int j = 0; j < k; j++)
                {
                    if (temp[j].Equals(b[i]))
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                    temp[k++] = b[i];
            }

            /* Формування фінального масиву */
            CustomString[] resultArr = new CustomString[k];

            for (int i = 0; i < k; i++)
                resultArr[i] = temp[i];

            return new StringArray(resultArr);
        }

        /* Оператор | для злиття без повторів */
        public static StringArray operator |(StringArray a, StringArray b)
        {
            return Merge(a, b);
        }

        /* Копія внутрішнього масиву */
        public CustomString[] ToArray()
        {
            CustomString[] copy = new CustomString[items.Length];

            for (int i = 0; i < items.Length; i++)
                copy[i] = items[i];

            return copy;
        }
    }
}