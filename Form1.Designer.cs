/*
 * Файл: Form1.Designer.cs
 * Опис: Автоматично згенерована частина головної форми.
 * Містить опис елементів інтерфейсу та їх розташування.
 */

namespace Kursova_Shuiskiy
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        /* Елементи інтерфейсу */
        private System.Windows.Forms.ListBox listBoxArrays;

        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.TextBox txtIndex;

        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.Label lblIndex;
        private System.Windows.Forms.Label lblArrays;

        private System.Windows.Forms.Button btnAddArray;
        private System.Windows.Forms.Button btnDeleteArray;
        private System.Windows.Forms.Button btnShowArray;
        private System.Windows.Forms.Button btnShowElement;

        private System.Windows.Forms.Button btnConcat;
        private System.Windows.Forms.Button btnMerge;

        private System.Windows.Forms.ComboBox cbFirst;
        private System.Windows.Forms.ComboBox cbSecond;

        /* Очищення ресурсів */
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        /* Ініціалізація компонентів форми */
        private void InitializeComponent()
        {
            this.listBoxArrays = new System.Windows.Forms.ListBox();

            this.txtInput = new System.Windows.Forms.TextBox();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.txtIndex = new System.Windows.Forms.TextBox();

            this.lblInput = new System.Windows.Forms.Label();
            this.lblIndex = new System.Windows.Forms.Label();
            this.lblArrays = new System.Windows.Forms.Label();

            this.btnAddArray = new System.Windows.Forms.Button();
            this.btnDeleteArray = new System.Windows.Forms.Button();
            this.btnShowArray = new System.Windows.Forms.Button();
            this.btnShowElement = new System.Windows.Forms.Button();
            this.btnConcat = new System.Windows.Forms.Button();
            this.btnMerge = new System.Windows.Forms.Button();

            this.cbFirst = new System.Windows.Forms.ComboBox();
            this.cbSecond = new System.Windows.Forms.ComboBox();

            this.SuspendLayout();

            /* Підписи (Label-и інтерфейсу) */
            this.lblArrays.Text = "Масиви:";
            this.lblArrays.Location = new System.Drawing.Point(20, 10);

            this.lblInput.Text = "Ввід елементів (через новий рядок):";
            this.lblInput.Location = new System.Drawing.Point(250, 10);

            this.lblIndex.Text = "Індекс:";
            this.lblIndex.Location = new System.Drawing.Point(250, 200);

            /* Список масивів */
            this.listBoxArrays.Location = new System.Drawing.Point(20, 30);
            this.listBoxArrays.Size = new System.Drawing.Size(200, 300);

            /* Поля вводу та виводу */
            this.txtInput.Multiline = true;
            this.txtInput.Location = new System.Drawing.Point(250, 30);
            this.txtInput.Size = new System.Drawing.Size(250, 120);

            this.txtOutput.Multiline = true;
            this.txtOutput.Location = new System.Drawing.Point(520, 30);
            this.txtOutput.Size = new System.Drawing.Size(250, 300);
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            this.txtIndex.Location = new System.Drawing.Point(250, 220);
            this.txtIndex.Width = 100;

            /* Кнопки керування */
            this.btnAddArray.Text = "Додати";
            this.btnAddArray.Location = new System.Drawing.Point(250, 150);
            this.btnAddArray.Click += new System.EventHandler(this.btnAddArray_Click);

            this.btnDeleteArray.Text = "Видалити";
            this.btnDeleteArray.Location = new System.Drawing.Point(330, 150);
            this.btnDeleteArray.Click += new System.EventHandler(this.btnDeleteArray_Click);

            this.btnShowArray.Text = "Показати масив";
            this.btnShowArray.Location = new System.Drawing.Point(250, 260);
            this.btnShowArray.Click += new System.EventHandler(this.btnShowArray_Click);

            this.btnShowElement.Text = "Елемент";
            this.btnShowElement.Location = new System.Drawing.Point(370, 260);
            this.btnShowElement.Click += new System.EventHandler(this.btnShowElement_Click);

            this.btnConcat.Text = "Зчеплення";
            this.btnConcat.Location = new System.Drawing.Point(250, 300);
            this.btnConcat.Click += new System.EventHandler(this.btnConcat_Click);

            this.btnMerge.Text = "Злиття";
            this.btnMerge.Location = new System.Drawing.Point(370, 300);
            this.btnMerge.Click += new System.EventHandler(this.btnMerge_Click);

            /* Вибір масивів для операцій */
            this.cbFirst.Location = new System.Drawing.Point(250, 340);
            this.cbSecond.Location = new System.Drawing.Point(370, 340);

            /* Налаштування форми */
            this.ClientSize = new System.Drawing.Size(800, 420);
            this.Controls.Add(this.listBoxArrays);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.txtIndex);

            this.Controls.Add(this.lblArrays);
            this.Controls.Add(this.lblInput);
            this.Controls.Add(this.lblIndex);

            this.Controls.Add(this.btnAddArray);
            this.Controls.Add(this.btnDeleteArray);
            this.Controls.Add(this.btnShowArray);
            this.Controls.Add(this.btnShowElement);
            this.Controls.Add(this.btnConcat);
            this.Controls.Add(this.btnMerge);

            this.Controls.Add(this.cbFirst);
            this.Controls.Add(this.cbSecond);

            this.Text = "Курсова робота - Масиви рядків";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}