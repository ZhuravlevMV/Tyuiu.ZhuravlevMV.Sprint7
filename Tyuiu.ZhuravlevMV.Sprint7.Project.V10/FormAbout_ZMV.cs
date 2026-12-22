using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.ZhuravlevMV.Sprint7.Project.V10
{
    public class FormAbout_ZMV : Form
    {
        private Label labelTitle_ZMV, labelInfo_ZMV;
        private Button buttonClose_ZMV;

        public FormAbout_ZMV()
        {
            this.Text = "О программе — Учёт заказов";
            this.Size = new Size(460, 260);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            labelTitle_ZMV = new Label { Name = "labelTitle_ZMV", Text = "Информационная система «Учёт заказов» (Вариант 10)", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(20, 20), Size = new Size(410, 30) };
            labelInfo_ZMV = new Label { Name = "labelInfo_ZMV", Text = "Разработчик: Журавлев Михаил Владиславович\nГруппа: ИБКСб-26-1\nДисциплина: Программирование на C# (Спринт #7)\n\nВедение базы заказов в формате CSV, расчёт статистики и визуализация.", Font = new Font("Segoe UI", 9.5F), Location = new Point(20, 60), Size = new Size(410, 110) };
            buttonClose_ZMV = new Button { Name = "buttonClose_ZMV", Text = "Закрыть", Location = new Point(310, 175), Size = new Size(110, 32) };
            buttonClose_ZMV.Click += (s, e) => this.Close();
            this.Controls.Add(labelTitle_ZMV);
            this.Controls.Add(labelInfo_ZMV);
            this.Controls.Add(buttonClose_ZMV);
        }
    }
}
