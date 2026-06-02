/*
 * Файл: CustomString.cs
 * Опис: Клас для представлення власного рядка.
 * Містить масив символів, індексатор для доступу
 * до символів, методи порівняння та об'єднання рядків.
 */

using System;

namespace Kursova_Shuiskiy
{
    public class CustomString
    {
        /* Масив символів, що зберігає вміст рядка */
        private char[] data;

        /* Отримання довжини рядка */
        public int Length
        {
            get { return data.Length; }
        }

        /* Створення порожнього рядка */
        public CustomString()
        {
            data = new char[0];
        }

        /* Створення рядка зі стандартного типу string */
        public CustomString(string value)
        {
            if (value == null)
                value = string.Empty;

            data = value.ToCharArray();
        }

        /* Створення рядка з масиву символів */
        public CustomString(char[] chars)
        {
            if (chars == null)
            {
                data = new char[0];
                return;
            }

            data = new char[chars.Length];

            for (int i = 0; i < chars.Length; i++)
            {
                data[i] = chars[i];
            }
        }

        /* Індексатор для доступу до символів рядка */
        public char this[int index]
        {
            get
            {
                if (index < 0 || index >= Length)
                    throw new IndexOutOfRangeException(
                        "Індекс символу виходить за межі рядка.");

                return data[index];
            }

            set
            {
                if (index < 0 || index >= Length)
                    throw new IndexOutOfRangeException(
                        "Індекс символу виходить за межі рядка.");

                data[index] = value;
            }
        }

        /* Поєднання двох рядків в один */
        public static CustomString Concat(
            CustomString first,
            CustomString second)
        {
            string result = first.ToString() + second.ToString();
            return new CustomString(result);
        }

        /* Перевантаження оператора + для об'єднання рядків */
        public static CustomString operator +(
            CustomString first,
            CustomString second)
        {
            return Concat(first, second);
        }

        /* Порівняння двох рядків на рівність */
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is CustomString))
                return false;

            CustomString other = (CustomString)obj;

            if (Length != other.Length)
                return false;

            for (int i = 0; i < Length; i++)
            {
                if (data[i] != other.data[i])
                    return false;
            }

            return true;
        }

        /* Формування хеш-коду об'єкта */
        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        /* Перетворення об'єкта у стандартний рядок */
        public override string ToString()
        {
            return new string(data);
        }

        /* Неявне перетворення string у CustomString */
        public static implicit operator CustomString(string value)
        {
            return new CustomString(value);
        }

        /* Неявне перетворення CustomString у string */
        public static implicit operator string(CustomString value)
        {
            return value.ToString();
        }
    }
}