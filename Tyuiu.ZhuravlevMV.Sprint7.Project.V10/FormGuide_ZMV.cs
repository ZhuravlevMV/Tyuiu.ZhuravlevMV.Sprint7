using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.ZhuravlevMV.Sprint7.Project.V10
{
    public class FormGuide_ZMV : Form
    {
        private TextBox textBoxGuide_ZMV;
        private Button buttonOkGuide_ZMV;

        public FormGuide_ZMV()
        {
            this.Text = "Краткое руководство пользователя";
            this.Size = new Size(540, 360);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            textBoxGuide_ZMV = new TextBox { Name = "textBoxGuide_ZMV", Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 9.5F), Location = new Point(15, 15), Size = new Size(495, 255), Text = "КРАТКОЕ РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\r\n\r\n1. Файл: Открытие и сохранение базы заказов в формате CSV через меню или панель инструментов.\r\n2. Редактирование: Добавление новых заказов снизу, удаление выделенной строки, изменение ячеек прямо в таблице.\r\n3. Поиск и сортировка: Живой поиск по полям, фильтр по минимальной сумме и сортировка по стоимости.\r\n4. Аналитика: Автоматический расчёт статистики и построение столбчатой диаграммы." };
            buttonOkGuide_ZMV = new Button { Name = "buttonOkGuide_ZMV", Text = "Понятно", Location = new Point(390, 280), Size = new Size(120, 32) };
            buttonOkGuide_ZMV.Click += (s, e) => this.Close();
            this.Controls.Add(textBoxGuide_ZMV);
            this.Controls.Add(buttonOkGuide_ZMV);
        }
    }
}
