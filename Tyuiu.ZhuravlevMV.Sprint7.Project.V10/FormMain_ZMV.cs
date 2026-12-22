using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.ZhuravlevMV.Sprint7.Project.V10.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint7.Project.V10
{
    public class FormMain_ZMV : Form
    {
        private DataService ds_ZMV = new DataService();
        private List<string[]> allOrders_ZMV = new List<string[]>();

        private MenuStrip menuStripMain_ZMV;
        private ToolStripMenuItem menuFile_ZMV, menuOpenCsv_ZMV, menuSaveCsv_ZMV, menuExit_ZMV, menuHelp_ZMV, menuGuide_ZMV, menuAbout_ZMV;
        private ToolStrip toolStripMain_ZMV;
        private ToolStripButton toolButtonOpen_ZMV, toolButtonSave_ZMV, toolButtonSortAsc_ZMV, toolButtonSortDesc_ZMV, toolButtonAbout_ZMV;
        private ToolTip toolTipInfo_ZMV;
        private OpenFileDialog openFileDialogOrders_ZMV;
        private SaveFileDialog saveFileDialogOrders_ZMV;
        private GroupBox groupBoxTable_ZMV, groupBoxFilter_ZMV, groupBoxAdd_ZMV, groupBoxStats_ZMV, groupBoxChart_ZMV;
        private DataGridView dataGridViewOrders_ZMV;
        private Label labelSearch_ZMV, labelMinCost_ZMV;
        private TextBox textBoxSearch_ZMV, textBoxMinCost_ZMV;
        private Button buttonApplyFilter_ZMV, buttonResetFilter_ZMV;
        private TextBox textBoxOrderNum_ZMV, textBoxClientFio_ZMV, textBoxAccount_ZMV, textBoxAddress_ZMV, textBoxPhone_ZMV;
        private TextBox textBoxDate_ZMV, textBoxProduct_ZMV, textBoxPrice_ZMV, textBoxQty_ZMV;
        private Button buttonAddOrder_ZMV, buttonDeleteOrder_ZMV;
        private Label labelCountValue_ZMV, labelSumValue_ZMV, labelAvgValue_ZMV, labelMinValue_ZMV, labelMaxValue_ZMV;
        private Chart chartOrders_ZMV;

        public FormMain_ZMV()
        {
            InitializeComponent_ZMV();
            LoadDefaultData_ZMV();
        }
        private void InitializeComponent_ZMV()
        {
            this.Name = "FormMain_ZMV";
            this.Text = "Спринт 7 | Вариант 10 | Учёт заказов (CSV) | Журавлев М. В.";
            this.Size = new Size(1240, 740);
            this.MinimumSize = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;

            toolTipInfo_ZMV = new ToolTip();
            openFileDialogOrders_ZMV = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*" };
            saveFileDialogOrders_ZMV = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = "OutPutOrders_ZMV.csv" };

            menuStripMain_ZMV = new MenuStrip { Name = "menuStripMain_ZMV" };
            menuFile_ZMV = new ToolStripMenuItem("Файл") { Name = "menuFile_ZMV" };
            menuOpenCsv_ZMV = new ToolStripMenuItem("Открыть CSV...", null, (s, e) => OpenCsv_ZMV()) { Name = "menuOpenCsv_ZMV" };
            menuSaveCsv_ZMV = new ToolStripMenuItem("Сохранить CSV...", null, (s, e) => SaveCsv_ZMV()) { Name = "menuSaveCsv_ZMV" };
            menuExit_ZMV = new ToolStripMenuItem("Выход", null, (s, e) => this.Close()) { Name = "menuExit_ZMV" };
            menuFile_ZMV.DropDownItems.Add(menuOpenCsv_ZMV);
            menuFile_ZMV.DropDownItems.Add(menuSaveCsv_ZMV);
            menuFile_ZMV.DropDownItems.Add(new ToolStripSeparator());
            menuFile_ZMV.DropDownItems.Add(menuExit_ZMV);

            menuHelp_ZMV = new ToolStripMenuItem("Справка") { Name = "menuHelp_ZMV" };
            menuGuide_ZMV = new ToolStripMenuItem("Руководство пользователя", null, (s, e) => new FormGuide_ZMV().ShowDialog()) { Name = "menuGuide_ZMV" };
            menuAbout_ZMV = new ToolStripMenuItem("О программе", null, (s, e) => new FormAbout_ZMV().ShowDialog()) { Name = "menuAbout_ZMV" };
            menuHelp_ZMV.DropDownItems.Add(menuGuide_ZMV);
            menuHelp_ZMV.DropDownItems.Add(menuAbout_ZMV);
            menuStripMain_ZMV.Items.Add(menuFile_ZMV);
            menuStripMain_ZMV.Items.Add(menuHelp_ZMV);

            toolStripMain_ZMV = new ToolStrip { Name = "toolStripMain_ZMV" };
            toolButtonOpen_ZMV = new ToolStripButton("Открыть CSV", null, (s, e) => OpenCsv_ZMV()) { Name = "toolButtonOpen_ZMV", ToolTipText = "Загрузить заказы из CSV" };
            toolButtonSave_ZMV = new ToolStripButton("Сохранить CSV", null, (s, e) => SaveCsv_ZMV()) { Name = "toolButtonSave_ZMV", ToolTipText = "Сохранить таблицу в CSV" };
            toolButtonSortAsc_ZMV = new ToolStripButton("Сорт. по стоимости ↑", null, (s, e) => SortOrders_ZMV(true)) { Name = "toolButtonSortAsc_ZMV" };
            toolButtonSortDesc_ZMV = new ToolStripButton("Сорт. по стоимости ↓", null, (s, e) => SortOrders_ZMV(false)) { Name = "toolButtonSortDesc_ZMV" };
            toolButtonAbout_ZMV = new ToolStripButton("О программе", null, (s, e) => new FormAbout_ZMV().ShowDialog()) { Name = "toolButtonAbout_ZMV" };
            toolStripMain_ZMV.Items.Add(toolButtonOpen_ZMV);
            toolStripMain_ZMV.Items.Add(toolButtonSave_ZMV);
            toolStripMain_ZMV.Items.Add(new ToolStripSeparator());
            toolStripMain_ZMV.Items.Add(toolButtonSortAsc_ZMV);
            toolStripMain_ZMV.Items.Add(toolButtonSortDesc_ZMV);
            toolStripMain_ZMV.Items.Add(new ToolStripSeparator());
            toolStripMain_ZMV.Items.Add(toolButtonAbout_ZMV);
            groupBoxFilter_ZMV = new GroupBox { Name = "groupBoxFilter_ZMV", Text = "Поиск и фильтрация", Location = new Point(12, 58), Size = new Size(760, 62), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            labelSearch_ZMV = new Label { Name = "labelSearch_ZMV", Text = "Поиск:", Location = new Point(12, 26), AutoSize = true };
            textBoxSearch_ZMV = new TextBox { Name = "textBoxSearch_ZMV", Location = new Point(65, 23), Size = new Size(220, 23) };
            textBoxSearch_ZMV.TextChanged += (s, e) => ApplyFilterAndRefresh_ZMV();
            labelMinCost_ZMV = new Label { Name = "labelMinCost_ZMV", Text = "Стоимость от:", Location = new Point(305, 26), AutoSize = true };
            textBoxMinCost_ZMV = new TextBox { Name = "textBoxMinCost_ZMV", Location = new Point(395, 23), Size = new Size(100, 23) };
            buttonApplyFilter_ZMV = new Button { Name = "buttonApplyFilter_ZMV", Text = "Фильтр", Location = new Point(510, 21), Size = new Size(105, 27) };
            buttonApplyFilter_ZMV.Click += (s, e) => ApplyFilterAndRefresh_ZMV();
            buttonResetFilter_ZMV = new Button { Name = "buttonResetFilter_ZMV", Text = "Сброс", Location = new Point(625, 21), Size = new Size(105, 27) };
            buttonResetFilter_ZMV.Click += (s, e) => { textBoxSearch_ZMV.Text = ""; textBoxMinCost_ZMV.Text = ""; ApplyFilterAndRefresh_ZMV(); };
            groupBoxFilter_ZMV.Controls.Add(labelSearch_ZMV);
            groupBoxFilter_ZMV.Controls.Add(textBoxSearch_ZMV);
            groupBoxFilter_ZMV.Controls.Add(labelMinCost_ZMV);
            groupBoxFilter_ZMV.Controls.Add(textBoxMinCost_ZMV);
            groupBoxFilter_ZMV.Controls.Add(buttonApplyFilter_ZMV);
            groupBoxFilter_ZMV.Controls.Add(buttonResetFilter_ZMV);

            groupBoxTable_ZMV = new GroupBox { Name = "groupBoxTable_ZMV", Text = "База заказов (редактирование доступно прямо в ячейках)", Location = new Point(12, 126), Size = new Size(760, 380), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            dataGridViewOrders_ZMV = new DataGridView { Name = "dataGridViewOrders_ZMV", Location = new Point(10, 22), Size = new Size(740, 348), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dataGridViewOrders_ZMV.Columns.Add("colOrderNum_ZMV", "№ заказа");
            dataGridViewOrders_ZMV.Columns.Add("colClientFio_ZMV", "ФИО клиента");
            dataGridViewOrders_ZMV.Columns.Add("colAccount_ZMV", "№ счета");
            dataGridViewOrders_ZMV.Columns.Add("colAddress_ZMV", "Адрес");
            dataGridViewOrders_ZMV.Columns.Add("colPhone_ZMV", "Телефон");
            dataGridViewOrders_ZMV.Columns.Add("colDate_ZMV", "Дата");
            dataGridViewOrders_ZMV.Columns.Add("colProduct_ZMV", "Товар");
            dataGridViewOrders_ZMV.Columns.Add("colPrice_ZMV", "Цена");
            dataGridViewOrders_ZMV.Columns.Add("colQty_ZMV", "Кол-во");
            dataGridViewOrders_ZMV.Columns.Add("colTotal_ZMV", "Стоимость");
            dataGridViewOrders_ZMV.CellEndEdit += DataGridViewOrders_CellEndEdit_ZMV;
            dataGridViewOrders_ZMV.SortCompare += (s, e) =>
            {
                if (e.Column.Index == 0 || e.Column.Index == 7 || e.Column.Index == 8 || e.Column.Index == 9)
                {
                    e.SortResult = ParseDouble_ZMV(e.CellValue1?.ToString()).CompareTo(ParseDouble_ZMV(e.CellValue2?.ToString()));
                    e.Handled = true;
                }
            };
            groupBoxTable_ZMV.Controls.Add(dataGridViewOrders_ZMV);

            groupBoxAdd_ZMV = new GroupBox { Name = "groupBoxAdd_ZMV", Text = "Добавление / удаление заказа", Location = new Point(12, 514), Size = new Size(760, 175), Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            textBoxOrderNum_ZMV = CreateInput_ZMV("textBoxOrderNum_ZMV", "№ заказа", 12, 25, 80);
            textBoxClientFio_ZMV = CreateInput_ZMV("textBoxClientFio_ZMV", "ФИО клиента", 100, 25, 190);
            textBoxAccount_ZMV = CreateInput_ZMV("textBoxAccount_ZMV", "Номер счета", 300, 25, 130);
            textBoxAddress_ZMV = CreateInput_ZMV("textBoxAddress_ZMV", "Адрес доставки", 440, 25, 180);
            textBoxPhone_ZMV = CreateInput_ZMV("textBoxPhone_ZMV", "Телефон", 630, 25, 115);
            textBoxDate_ZMV = CreateInput_ZMV("textBoxDate_ZMV", "Дата (ДД.ММ.ГГГГ)", 12, 62, 120);
            textBoxProduct_ZMV = CreateInput_ZMV("textBoxProduct_ZMV", "Название товара", 142, 62, 220);
            textBoxPrice_ZMV = CreateInput_ZMV("textBoxPrice_ZMV", "Цена", 372, 62, 100);
            textBoxQty_ZMV = CreateInput_ZMV("textBoxQty_ZMV", "Кол-во", 482, 62, 80);

            buttonAddOrder_ZMV = new Button { Name = "buttonAddOrder_ZMV", Text = "Добавить заказ", Location = new Point(12, 105), Size = new Size(160, 35) };
            buttonAddOrder_ZMV.Click += ButtonAddOrder_Click_ZMV;
            buttonDeleteOrder_ZMV = new Button { Name = "buttonDeleteOrder_ZMV", Text = "Удалить выбранный", Location = new Point(185, 105), Size = new Size(160, 35) };
            buttonDeleteOrder_ZMV.Click += ButtonDeleteOrder_Click_ZMV;

            groupBoxAdd_ZMV.Controls.Add(textBoxOrderNum_ZMV);
            groupBoxAdd_ZMV.Controls.Add(textBoxClientFio_ZMV);
            groupBoxAdd_ZMV.Controls.Add(textBoxAccount_ZMV);
            groupBoxAdd_ZMV.Controls.Add(textBoxAddress_ZMV);
            groupBoxAdd_ZMV.Controls.Add(textBoxPhone_ZMV);
            groupBoxAdd_ZMV.Controls.Add(textBoxDate_ZMV);
            groupBoxAdd_ZMV.Controls.Add(textBoxProduct_ZMV);
            groupBoxAdd_ZMV.Controls.Add(textBoxPrice_ZMV);
            groupBoxAdd_ZMV.Controls.Add(textBoxQty_ZMV);
            groupBoxAdd_ZMV.Controls.Add(buttonAddOrder_ZMV);
            groupBoxAdd_ZMV.Controls.Add(buttonDeleteOrder_ZMV);
            groupBoxStats_ZMV = new GroupBox { Name = "groupBoxStats_ZMV", Text = "Статистика по заказам", Location = new Point(785, 58), Size = new Size(425, 180), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            labelCountValue_ZMV = new Label { Name = "labelCountValue_ZMV", Text = "Количество заказов: 0", Location = new Point(15, 28), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            labelSumValue_ZMV = new Label { Name = "labelSumValue_ZMV", Text = "Общая сумма заказов: 0 руб.", Location = new Point(15, 56), AutoSize = true };
            labelAvgValue_ZMV = new Label { Name = "labelAvgValue_ZMV", Text = "Средняя стоимость заказа: 0 руб.", Location = new Point(15, 84), AutoSize = true };
            labelMinValue_ZMV = new Label { Name = "labelMinValue_ZMV", Text = "Минимальная стоимость: 0 руб.", Location = new Point(15, 112), AutoSize = true };
            labelMaxValue_ZMV = new Label { Name = "labelMaxValue_ZMV", Text = "Максимальная стоимость: 0 руб.", Location = new Point(15, 140), AutoSize = true };
            groupBoxStats_ZMV.Controls.Add(labelCountValue_ZMV);
            groupBoxStats_ZMV.Controls.Add(labelSumValue_ZMV);
            groupBoxStats_ZMV.Controls.Add(labelAvgValue_ZMV);
            groupBoxStats_ZMV.Controls.Add(labelMinValue_ZMV);
            groupBoxStats_ZMV.Controls.Add(labelMaxValue_ZMV);

            groupBoxChart_ZMV = new GroupBox { Name = "groupBoxChart_ZMV", Text = "Диаграмма стоимости заказов", Location = new Point(785, 246), Size = new Size(425, 443), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right };
            chartOrders_ZMV = new Chart { Name = "chartOrders_ZMV", Location = new Point(10, 22), Size = new Size(405, 410), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            ChartArea area_ZMV = new ChartArea("ChartAreaOrders_ZMV");
            area_ZMV.AxisX.Title = "№ заказа";
            area_ZMV.AxisY.Title = "Стоимость (руб.)";
            chartOrders_ZMV.ChartAreas.Add(area_ZMV);
            chartOrders_ZMV.Series.Add(new Series("Стоимость") { ChartArea = "ChartAreaOrders_ZMV", ChartType = SeriesChartType.Column, IsValueShownAsLabel = true });
            groupBoxChart_ZMV.Controls.Add(chartOrders_ZMV);

            this.Controls.Add(groupBoxChart_ZMV);
            this.Controls.Add(groupBoxStats_ZMV);
            this.Controls.Add(groupBoxAdd_ZMV);
            this.Controls.Add(groupBoxTable_ZMV);
            this.Controls.Add(groupBoxFilter_ZMV);
            this.Controls.Add(toolStripMain_ZMV);
            this.Controls.Add(menuStripMain_ZMV);
            this.MainMenuStrip = menuStripMain_ZMV;
        }

        private TextBox CreateInput_ZMV(string name, string placeholder, int x, int y, int width)
        {
            TextBox tb = new TextBox { Name = name, PlaceholderText = placeholder, Location = new Point(x, y), Size = new Size(width, 23) };
            toolTipInfo_ZMV.SetToolTip(tb, placeholder);
            return tb;
        }

        private void LoadDefaultData_ZMV()
        {
            string repoCsv = @"C:\Users\Fashion\source\repos\Tyuiu.ZhuravlevMV.Sprint7\OrdersData_ZMV.csv";
            string defaultCsv = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OrdersData_ZMV.csv");
            string pathToLoad = File.Exists(defaultCsv) ? defaultCsv : (File.Exists(repoCsv) ? repoCsv : null);
            if (pathToLoad == null) return;

            string[,] matrix = ds_ZMV.LoadFromCsv(pathToLoad);
            allOrders_ZMV.Clear();
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                string[] row = new string[10];
                for (int j = 0; j < 10; j++) row.SetValue(matrix.GetValue(i, j), j);
                allOrders_ZMV.Add(row);
            }
            ApplyFilterAndRefresh_ZMV();
        }

        private void OpenCsv_ZMV()
        {
            if (openFileDialogOrders_ZMV.ShowDialog() != DialogResult.OK) return;
            try
            {
                string[,] matrix = ds_ZMV.LoadFromCsv(openFileDialogOrders_ZMV.FileName);
                allOrders_ZMV.Clear();
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    string[] row = new string[10];
                    for (int j = 0; j < 10; j++) row.SetValue(j < matrix.GetLength(1) ? matrix.GetValue(i, j) : "", j);
                    allOrders_ZMV.Add(row);
                }
                ApplyFilterAndRefresh_ZMV();
            }
            catch { MessageBox.Show("Ошибка при чтении CSV!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void SaveCsv_ZMV()
        {
            if (saveFileDialogOrders_ZMV.ShowDialog() != DialogResult.OK) return;
            try
            {
                string[,] matrix = new string[allOrders_ZMV.Count, 10];
                for (int i = 0; i < allOrders_ZMV.Count; i++)
                    for (int j = 0; j < 10; j++) matrix.SetValue(allOrders_ZMV.ElementAt(i).GetValue(j), i, j);
                ds_ZMV.SaveToCsv(saveFileDialogOrders_ZMV.FileName, matrix);
                MessageBox.Show("Сохранено в CSV!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { MessageBox.Show("Ошибка сохранения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private double ParseDouble_ZMV(string s)
        {
            double.TryParse((s ?? "0").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double v);
            return v;
        }

        private void ApplyFilterAndRefresh_ZMV()
        {
            string q = textBoxSearch_ZMV.Text.Trim().ToLower();
            double minCost = ParseDouble_ZMV(textBoxMinCost_ZMV.Text);

            var filtered = allOrders_ZMV.Where(r =>
                (string.IsNullOrEmpty(q) || r.Any(c => c != null && c.ToLower().Contains(q))) &&
                ParseDouble_ZMV(r.GetValue(9)?.ToString()) >= minCost).ToList();

            dataGridViewOrders_ZMV.Rows.Clear();
            foreach (var row in filtered) dataGridViewOrders_ZMV.Rows.Add(row);

            double[] costs = filtered.Select(r => ParseDouble_ZMV(r.GetValue(9)?.ToString())).ToArray();
            labelCountValue_ZMV.Text = $"Количество заказов: {ds_ZMV.GetOrdersCount(costs)}";
            labelSumValue_ZMV.Text = $"Общая сумма заказов: {ds_ZMV.GetTotalSum(costs)} руб.";
            labelAvgValue_ZMV.Text = $"Средняя стоимость заказа: {ds_ZMV.GetAverageCost(costs)} руб.";
            labelMinValue_ZMV.Text = $"Минимальная стоимость: {ds_ZMV.GetMinCost(costs)} руб.";
            labelMaxValue_ZMV.Text = $"Максимальная стоимость: {ds_ZMV.GetMaxCost(costs)} руб.";

            chartOrders_ZMV.Series.First().Points.Clear();
            foreach (var r in filtered) chartOrders_ZMV.Series.First().Points.AddXY("№" + r.GetValue(0), ParseDouble_ZMV(r.GetValue(9)?.ToString()));
        }

        private void SortOrders_ZMV(bool asc)
        {
            allOrders_ZMV = asc
                ? allOrders_ZMV.OrderBy(r => ParseDouble_ZMV(r.GetValue(9)?.ToString())).ToList()
                : allOrders_ZMV.OrderByDescending(r => ParseDouble_ZMV(r.GetValue(9)?.ToString())).ToList();
            ApplyFilterAndRefresh_ZMV();
        }

        private void ButtonAddOrder_Click_ZMV(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxOrderNum_ZMV.Text) || string.IsNullOrWhiteSpace(textBoxProduct_ZMV.Text))
                {
                    MessageBox.Show("Заполните № заказа, товар, цену и количество!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double price = double.Parse(textBoxPrice_ZMV.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
                int qty = int.Parse(textBoxQty_ZMV.Text);
                double total = ds_ZMV.CalculateOrderCost(price, qty);

                string[] item = new string[10];
                item.SetValue(textBoxOrderNum_ZMV.Text.Trim(), 0);
                item.SetValue(textBoxClientFio_ZMV.Text.Trim(), 1);
                item.SetValue(textBoxAccount_ZMV.Text.Trim(), 2);
                item.SetValue(textBoxAddress_ZMV.Text.Trim(), 3);
                item.SetValue(textBoxPhone_ZMV.Text.Trim(), 4);
                item.SetValue(textBoxDate_ZMV.Text.Trim(), 5);
                item.SetValue(textBoxProduct_ZMV.Text.Trim(), 6);
                item.SetValue(price.ToString(CultureInfo.InvariantCulture), 7);
                item.SetValue(qty.ToString(), 8);
                item.SetValue(total.ToString(CultureInfo.InvariantCulture), 9);

                allOrders_ZMV.Add(item);
                ApplyFilterAndRefresh_ZMV();
            }
            catch { MessageBox.Show("Проверьте цену и количество!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ButtonDeleteOrder_Click_ZMV(object sender, EventArgs e)
        {
            if (dataGridViewOrders_ZMV.SelectedRows.Count == 0) return;
            string num = dataGridViewOrders_ZMV.SelectedRows[0].Cells[0].Value?.ToString();
            var item = allOrders_ZMV.FirstOrDefault(r => r.GetValue(0)?.ToString() == num);
            if (item != null) { allOrders_ZMV.Remove(item); ApplyFilterAndRefresh_ZMV(); }
        }

        private void DataGridViewOrders_CellEndEdit_ZMV(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string num = dataGridViewOrders_ZMV.Rows[e.RowIndex].Cells[0].Value?.ToString();
            var target = allOrders_ZMV.FirstOrDefault(r => r.GetValue(0)?.ToString() == num);
            if (target == null) return;
            for (int j = 0; j < 10; j++) target.SetValue(dataGridViewOrders_ZMV.Rows[e.RowIndex].Cells[j].Value?.ToString() ?? "", j);
            if (int.TryParse(target.GetValue(8)?.ToString(), out int q)) target.SetValue(ds_ZMV.CalculateOrderCost(ParseDouble_ZMV(target.GetValue(7)?.ToString()), q).ToString(CultureInfo.InvariantCulture), 9);
            ApplyFilterAndRefresh_ZMV();
        }
    }
}

