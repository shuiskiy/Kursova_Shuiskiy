/*
 * Файл: Program.cs
 * Опис: Точка входу в програму.
 * Виконує ініціалізацію Windows Forms застосунку
 * та запускає головну форму Form1.
 */

using System;
using System.Windows.Forms;

namespace Kursova_Shuiskiy
{
    internal static class Program
    {
        /* Основний метод запуску програми */
        [STAThread]
        static void Main()
        {
            /* Увімкнення візуальних стилів Windows */
            Application.EnableVisualStyles();

            /* Налаштування сумісності рендерингу тексту */
            Application.SetCompatibleTextRenderingDefault(false);

            /* Запуск головної форми програми */
            Application.Run(new Form1());
        }
    }
}