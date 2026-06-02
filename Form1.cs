/*
 * Файл: Form1.cs
 * Опис: Головна форма програми.
 * Забезпечує взаємодію користувача з масивами рядків,
 * створення, видалення, перегляд та виконання операцій
 * зчеплення та злиття масивів.
 */

using System;
using System.Linq;
using System.Windows.Forms;

namespace Kursova_Shuiskiy
{
    public partial class Form1 : Form
    {
        /* Менеджер масивів */
        private ArrayManager manager = new ArrayManager();

        /* Ініціалізація форми */
        public Form1()
        {
            InitializeComponent();
            RefreshUI();
        }

        /* Оновлення елементів інтерфейсу */
        private void RefreshUI()
        {
            listBoxArrays.Items.Clear();
            cbFirst.Items.Clear();
            cbSecond.Items.Clear();

            for (int i = 0; i < manager.Count; i++)
            {
                string info = $"[{i}] ({manager.Get(i).Length} ел.)";
                listBoxArrays.Items.Add(info);

                cbFirst.Items.Add(i);
                cbSecond.Items.Add(i);
            }

            if (listBoxArrays.Items.Count > 0)
                listBoxArrays.SelectedIndex = 0;
        }

        /* Створення нового масиву */
        private void btnAddArray_Click(object sender, EventArgs e)
        {
            try
            {
                string[] lines = txtInput.Text
                    .Split(new[] { Environment.NewLine },
                    StringSplitOptions.RemoveEmptyEntries);

                CustomString[] items = lines
                    .Select(x => new CustomString(x))
                    .ToArray();

                StringArray array = new StringArray(items);
                manager.Add(array);

                txtInput.Clear();
                RefreshUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /* Видалення вибраного масиву */
        private void btnDeleteArray_Click(object sender, EventArgs e)
        {
            try
            {
                int index = listBoxArrays.SelectedIndex;

                if (index == -1)
                    throw new Exception("Оберіть масив");

                manager.Remove(index);

                txtOutput.Clear();
                RefreshUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /* Відображення всього масиву */
        private void btnShowArray_Click(object sender, EventArgs e)
        {
            try
            {
                int index = listBoxArrays.SelectedIndex;

                if (index == -1)
                    throw new Exception("Оберіть масив");

                txtOutput.Text = manager.Get(index).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /* Відображення окремого елемента масиву */
        private void btnShowElement_Click(object sender, EventArgs e)
        {
            try
            {
                int arrayIndex = listBoxArrays.SelectedIndex;

                if (arrayIndex == -1)
                    throw new Exception("Оберіть масив");

                int elementIndex = int.Parse(txtIndex.Text);

                txtOutput.Text = manager.Get(arrayIndex).GetElement(elementIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /* Поелементне зчеплення двох масивів */
        private void btnConcat_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbFirst.SelectedIndex == -1 || cbSecond.SelectedIndex == -1)
                    throw new Exception("Оберіть два масиви");

                int a = (int)cbFirst.SelectedItem;
                int b = (int)cbSecond.SelectedItem;

                manager.ConcatenateAndReplace(a, b);

                RefreshUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /* Злиття двох масивів без повторів */
        private void btnMerge_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbFirst.SelectedIndex == -1 || cbSecond.SelectedIndex == -1)
                    throw new Exception("Оберіть два масиви");

                int a = (int)cbFirst.SelectedItem;
                int b = (int)cbSecond.SelectedItem;

                manager.MergeAndReplace(a, b);

                RefreshUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}