using Tyuiu.EsikovKD.Sprint7.Project.V13.Lib;

namespace Tyuiu.EsikovKD.Sprint7.Project.V13
{
    // Главное окно программы "Справочник стран мира"
    public class FormMain_EKD : Form
    {
        private readonly DataService _service = new DataService();
        private List<Country> _countries = new List<Country>(); // все страны из файла
        private List<Country> _view = new List<Country>();      // то, что сейчас показано в таблице (после поиска/фильтров/сортировки)
        private string _currentPath;      // путь к текущему CSV-файлу
        private bool _isModified;         // были ли изменения с момента сохранения
        private bool _isUpdating;         // флаг, чтобы события элементов не срабатывали, пока мы сами меняем их значения
        private CountrySortField _sortField = CountrySortField.Name; // текущее поле сортировки
        private bool _sortAscending = true;                          // направление сортировки

        // Элементы меню
        private MenuStrip menuStripMain_EKD;
        private ToolStripMenuItem toolStripMenuItemFile_EKD;
        private ToolStripMenuItem toolStripMenuItemOpen_EKD;
        private ToolStripMenuItem toolStripMenuItemSave_EKD;
        private ToolStripMenuItem toolStripMenuItemSaveAs_EKD;
        private ToolStripMenuItem toolStripMenuItemExit_EKD;
        private ToolStripMenuItem toolStripMenuItemData_EKD;
        private ToolStripMenuItem toolStripMenuItemAdd_EKD;
        private ToolStripMenuItem toolStripMenuItemEdit_EKD;
        private ToolStripMenuItem toolStripMenuItemDelete_EKD;
        private ToolStripMenuItem toolStripMenuItemHelp_EKD;
        private ToolStripMenuItem toolStripMenuItemGuide_EKD;
        private ToolStripMenuItem toolStripMenuItemAbout_EKD;

        // Панель инструментов (кнопки под меню)
        private ToolStrip toolStripMain_EKD;
        private ToolStripButton toolStripButtonOpen_EKD;
        private ToolStripButton toolStripButtonSave_EKD;
        private ToolStripButton toolStripButtonAdd_EKD;
        private ToolStripButton toolStripButtonEdit_EKD;
        private ToolStripButton toolStripButtonDelete_EKD;
        private ToolStripButton toolStripButtonGuide_EKD;

        // Панель фильтров и сортировки над таблицей
        private FlowLayoutPanel flowLayoutPanelFilter_EKD;
        private Label labelSearch_EKD;
        private TextBox textBoxSearch_EKD;
        private Label labelFilterDeveloped_EKD;
        private ComboBox comboBoxFilterDeveloped_EKD;
        private Label labelMinPopulation_EKD;
        private NumericUpDown numericUpDownMinPopulation_EKD;
        private Label labelSortField_EKD;
        private ComboBox comboBoxSortField_EKD;
        private ComboBox comboBoxSortOrder_EKD;
        private Button buttonResetFilter_EKD;

        // Левая часть - таблица стран, правая - статистика и гистограмма
        private SplitContainer splitContainerMain_EKD;
        private DataGridView dataGridViewCountries_EKD;
        private TableLayoutPanel tableLayoutPanelRight_EKD;
        private GroupBox groupBoxStatistics_EKD;
        private DataGridView dataGridViewStatistics_EKD;
        private GroupBox groupBoxChart_EKD;
        private FlowLayoutPanel flowLayoutPanelChart_EKD;
        private Label labelChartField_EKD;
        private ComboBox comboBoxChartField_EKD;
        private Label labelChartBins_EKD;
        private NumericUpDown numericUpDownChartBins_EKD;
        private HistogramPanel_EKD panelHistogram_EKD;

        // Строка состояния внизу окна и всплывающие подсказки
        private StatusStrip statusStripMain_EKD;
        private ToolStripStatusLabel toolStripStatusLabelCount_EKD;
        private ToolStripStatusLabel toolStripStatusLabelFile_EKD;
        private ToolTip toolTipMain_EKD;

        public FormMain_EKD()
        {
            // Основные параметры главного окна
            Name = "FormMain_EKD";
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Справочник стран мира";
            MinimumSize = new Size(980, 600);
            Size = new Size(1240, 740);
            StartPosition = FormStartPosition.CenterScreen;

            toolTipMain_EKD = new ToolTip();
            toolTipMain_EKD.ShowAlways = true;

            // Пока строим интерфейс, события изменения значений нам не нужны
            _isUpdating = true;
            BuildMenu();
            BuildToolStrip();
            BuildFilterPanel();
            BuildContent();
            BuildStatusStrip();

            // Добавляем все основные блоки на форму
            Controls.Add(splitContainerMain_EKD);
            Controls.Add(flowLayoutPanelFilter_EKD);
            Controls.Add(toolStripMain_EKD);
            Controls.Add(menuStripMain_EKD);
            Controls.Add(statusStripMain_EKD);
            MainMenuStrip = menuStripMain_EKD;
            _isUpdating = false;

            // Подписываемся на загрузку формы и попытку закрытия
            Load += FormMain_EKD_Load;
            FormClosing += FormMain_EKD_FormClosing;
        }

        // Создаём верхнее меню
        private void BuildMenu()
        {
            menuStripMain_EKD = new MenuStrip { Name = "menuStripMain_EKD" };

            // Пункты меню "Файл"
            toolStripMenuItemOpen_EKD = new ToolStripMenuItem("Открыть...", null, OpenData_Click) { Name = "toolStripMenuItemOpen_EKD", ShortcutKeys = Keys.Control | Keys.O };
            toolStripMenuItemSave_EKD = new ToolStripMenuItem("Сохранить", null, SaveData_Click) { Name = "toolStripMenuItemSave_EKD", ShortcutKeys = Keys.Control | Keys.S };
            toolStripMenuItemSaveAs_EKD = new ToolStripMenuItem("Сохранить как...", null, SaveDataAs_Click) { Name = "toolStripMenuItemSaveAs_EKD" };
            toolStripMenuItemExit_EKD = new ToolStripMenuItem("Выход", null, Exit_Click) { Name = "toolStripMenuItemExit_EKD" };
            toolStripMenuItemFile_EKD = new ToolStripMenuItem("Файл") { Name = "toolStripMenuItemFile_EKD" };
            toolStripMenuItemFile_EKD.DropDownItems.Add(toolStripMenuItemOpen_EKD);
            toolStripMenuItemFile_EKD.DropDownItems.Add(toolStripMenuItemSave_EKD);
            toolStripMenuItemFile_EKD.DropDownItems.Add(toolStripMenuItemSaveAs_EKD);
            toolStripMenuItemFile_EKD.DropDownItems.Add(new ToolStripSeparator { Name = "toolStripSeparatorMenuFile_EKD" });
            toolStripMenuItemFile_EKD.DropDownItems.Add(toolStripMenuItemExit_EKD);

            // Пункты меню "Данные"
            toolStripMenuItemAdd_EKD = new ToolStripMenuItem("Добавить страну...", null, AddCountry_Click) { Name = "toolStripMenuItemAdd_EKD", ShortcutKeys = Keys.Control | Keys.N };
            toolStripMenuItemEdit_EKD = new ToolStripMenuItem("Изменить...", null, EditCountry_Click) { Name = "toolStripMenuItemEdit_EKD", ShortcutKeys = Keys.Control | Keys.E };
            toolStripMenuItemDelete_EKD = new ToolStripMenuItem("Удалить", null, DeleteCountry_Click) { Name = "toolStripMenuItemDelete_EKD", ShortcutKeyDisplayString = "Del" };
            toolStripMenuItemData_EKD = new ToolStripMenuItem("Данные") { Name = "toolStripMenuItemData_EKD" };
            toolStripMenuItemData_EKD.DropDownItems.Add(toolStripMenuItemAdd_EKD);
            toolStripMenuItemData_EKD.DropDownItems.Add(toolStripMenuItemEdit_EKD);
            toolStripMenuItemData_EKD.DropDownItems.Add(toolStripMenuItemDelete_EKD);

            // Пункты меню "Справка"
            toolStripMenuItemGuide_EKD = new ToolStripMenuItem("Руководство пользователя", null, Guide_Click) { Name = "toolStripMenuItemGuide_EKD", ShortcutKeys = Keys.F1 };
            toolStripMenuItemAbout_EKD = new ToolStripMenuItem("О программе", null, About_Click) { Name = "toolStripMenuItemAbout_EKD" };
            toolStripMenuItemHelp_EKD = new ToolStripMenuItem("Справка") { Name = "toolStripMenuItemHelp_EKD" };
            toolStripMenuItemHelp_EKD.DropDownItems.Add(toolStripMenuItemGuide_EKD);
            toolStripMenuItemHelp_EKD.DropDownItems.Add(toolStripMenuItemAbout_EKD);

            // Добавляем главные пункты в строку меню
            menuStripMain_EKD.Items.Add(toolStripMenuItemFile_EKD);
            menuStripMain_EKD.Items.Add(toolStripMenuItemData_EKD);
            menuStripMain_EKD.Items.Add(toolStripMenuItemHelp_EKD);
        }

        // Создаём панель инструментов с кнопками
        private void BuildToolStrip()
        {
            toolStripMain_EKD = new ToolStrip { Name = "toolStripMain_EKD", GripStyle = ToolStripGripStyle.Hidden, ShowItemToolTips = true };

            toolStripButtonOpen_EKD = CreateToolButton("toolStripButtonOpen_EKD", "Открыть", "Открыть CSV-файл с данными (Ctrl+O)", OpenData_Click);
            toolStripButtonSave_EKD = CreateToolButton("toolStripButtonSave_EKD", "Сохранить", "Сохранить данные в файл (Ctrl+S)", SaveData_Click);
            toolStripButtonAdd_EKD = CreateToolButton("toolStripButtonAdd_EKD", "Добавить", "Добавить новую страну (Ctrl+N)", AddCountry_Click);
            toolStripButtonEdit_EKD = CreateToolButton("toolStripButtonEdit_EKD", "Изменить", "Изменить выбранную страну (Ctrl+E)", EditCountry_Click);
            toolStripButtonDelete_EKD = CreateToolButton("toolStripButtonDelete_EKD", "Удалить", "Удалить выбранную страну (Delete)", DeleteCountry_Click);
            toolStripButtonGuide_EKD = CreateToolButton("toolStripButtonGuide_EKD", "Справка", "Руководство пользователя (F1)", Guide_Click);

            toolStripMain_EKD.Items.Add(toolStripButtonOpen_EKD);
            toolStripMain_EKD.Items.Add(toolStripButtonSave_EKD);
            toolStripMain_EKD.Items.Add(new ToolStripSeparator { Name = "toolStripSeparatorFile_EKD" });
            toolStripMain_EKD.Items.Add(toolStripButtonAdd_EKD);
            toolStripMain_EKD.Items.Add(toolStripButtonEdit_EKD);
            toolStripMain_EKD.Items.Add(toolStripButtonDelete_EKD);
            toolStripMain_EKD.Items.Add(new ToolStripSeparator { Name = "toolStripSeparatorHelp_EKD" });
            toolStripMain_EKD.Items.Add(toolStripButtonGuide_EKD);
        }

        // Небольшой помощник, чтобы не писать одно и то же для каждой кнопки тулбара
        private ToolStripButton CreateToolButton(string name, string text, string tip, EventHandler handler)
        {
            ToolStripButton button = new ToolStripButton(text);
            button.Name = name;
            button.ToolTipText = tip;
            button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            button.Click += handler;
            return button;
        }

        // Панель с поиском, фильтрами и сортировкой
        private void BuildFilterPanel()
        {
            flowLayoutPanelFilter_EKD = new FlowLayoutPanel
            {
                Name = "flowLayoutPanelFilter_EKD",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(8, 6, 8, 6)
            };

            // Поиск
            labelSearch_EKD = CreateFilterLabel("labelSearch_EKD", "Поиск:");
            textBoxSearch_EKD = new TextBox { Name = "textBoxSearch_EKD", Width = 200, Margin = new Padding(3, 3, 14, 3) };
            textBoxSearch_EKD.TextChanged += FilterChanged;

            // Фильтр по развитости
            labelFilterDeveloped_EKD = CreateFilterLabel("labelFilterDeveloped_EKD", "Развитость:");
            comboBoxFilterDeveloped_EKD = new ComboBox { Name = "comboBoxFilterDeveloped_EKD", DropDownStyle = ComboBoxStyle.DropDownList, Width = 140, Margin = new Padding(3, 3, 14, 3) };
            comboBoxFilterDeveloped_EKD.Items.AddRange(new object[] { "Все страны", "Развитые", "Развивающиеся" });
            comboBoxFilterDeveloped_EKD.SelectedIndex = 0;
            comboBoxFilterDeveloped_EKD.SelectedIndexChanged += FilterChanged;

            // Фильтр по минимальному населению (в миллионах)
            labelMinPopulation_EKD = CreateFilterLabel("labelMinPopulation_EKD", "Население от, млн:");
            numericUpDownMinPopulation_EKD = new NumericUpDown
            {
                Name = "numericUpDownMinPopulation_EKD",
                Width = 80,
                Minimum = 0,
                Maximum = 3000,
                DecimalPlaces = 0,
                Margin = new Padding(3, 3, 14, 3)
            };
            numericUpDownMinPopulation_EKD.ValueChanged += FilterChanged;

            // Сортировка: поле и направление
            labelSortField_EKD = CreateFilterLabel("labelSortField_EKD", "Сортировка:");
            comboBoxSortField_EKD = new ComboBox { Name = "comboBoxSortField_EKD", DropDownStyle = ComboBoxStyle.DropDownList, Width = 130, Margin = new Padding(3, 3, 3, 3) };
            comboBoxSortField_EKD.Items.AddRange(new object[] { "Название", "Столица", "Площадь", "Население", "Национальность" });
            comboBoxSortField_EKD.SelectedIndex = 0;
            comboBoxSortField_EKD.SelectedIndexChanged += SortChanged;

            comboBoxSortOrder_EKD = new ComboBox { Name = "comboBoxSortOrder_EKD", DropDownStyle = ComboBoxStyle.DropDownList, Width = 130, Margin = new Padding(3, 3, 14, 3) };
            comboBoxSortOrder_EKD.Items.AddRange(new object[] { "по возрастанию", "по убыванию" });
            comboBoxSortOrder_EKD.SelectedIndex = 0;
            comboBoxSortOrder_EKD.SelectedIndexChanged += SortChanged;

            // Кнопка сброса всех фильтров
            buttonResetFilter_EKD = new Button { Name = "buttonResetFilter_EKD", Text = "Сбросить", Size = new Size(90, 26), Margin = new Padding(3, 2, 3, 2) };
            buttonResetFilter_EKD.Click += ResetFilter_Click;

            // Раскладываем элементы на панели слева направо
            flowLayoutPanelFilter_EKD.Controls.Add(labelSearch_EKD);
            flowLayoutPanelFilter_EKD.Controls.Add(textBoxSearch_EKD);
            flowLayoutPanelFilter_EKD.Controls.Add(labelFilterDeveloped_EKD);
            flowLayoutPanelFilter_EKD.Controls.Add(comboBoxFilterDeveloped_EKD);
            flowLayoutPanelFilter_EKD.Controls.Add(labelMinPopulation_EKD);
            flowLayoutPanelFilter_EKD.Controls.Add(numericUpDownMinPopulation_EKD);
            flowLayoutPanelFilter_EKD.Controls.Add(labelSortField_EKD);
            flowLayoutPanelFilter_EKD.Controls.Add(comboBoxSortField_EKD);
            flowLayoutPanelFilter_EKD.Controls.Add(comboBoxSortOrder_EKD);
            flowLayoutPanelFilter_EKD.Controls.Add(buttonResetFilter_EKD);

            // Подсказки при наведении
            toolTipMain_EKD.SetToolTip(textBoxSearch_EKD, "Поиск по названию, столице, национальности и примечанию");
            toolTipMain_EKD.SetToolTip(comboBoxFilterDeveloped_EKD, "Показать все, только развитые или только развивающиеся страны");
            toolTipMain_EKD.SetToolTip(numericUpDownMinPopulation_EKD, "Показывать страны с населением не меньше указанного (в миллионах человек)");
            toolTipMain_EKD.SetToolTip(comboBoxSortField_EKD, "Столбец, по которому сортируется таблица");
            toolTipMain_EKD.SetToolTip(comboBoxSortOrder_EKD, "Направление сортировки");
            toolTipMain_EKD.SetToolTip(buttonResetFilter_EKD, "Очистить поиск и фильтры, вернуть сортировку по названию");
        }

        // Создаёт подпись для панели фильтров
        private Label CreateFilterLabel(string name, string text)
        {
            return new Label
            {
                Name = name,
                Text = text,
                AutoSize = true,
                Margin = new Padding(3, 7, 3, 3)
            };
        }

        // Основное содержимое окна: таблица стран, статистика и гистограмма
        private void BuildContent()
        {
            // Таблица со странами
            dataGridViewCountries_EKD = new DataGridView
            {
                Name = "dataGridViewCountries_EKD",
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            // Чередование цвета строк, чтобы таблица читалась легче
            dataGridViewCountries_EKD.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
            dataGridViewCountries_EKD.Columns.Add(CreateTextColumn("columnName_EKD", "Название", "Name", 16, DataGridViewContentAlignment.MiddleLeft, null));
            dataGridViewCountries_EKD.Columns.Add(CreateTextColumn("columnCapital_EKD", "Столица", "Capital", 14, DataGridViewContentAlignment.MiddleLeft, null));
            dataGridViewCountries_EKD.Columns.Add(CreateTextColumn("columnArea_EKD", "Площадь, км²", "Area", 14, DataGridViewContentAlignment.MiddleRight, "N0"));
            // Столбец с галочкой "развитая страна"
            DataGridViewCheckBoxColumn columnDeveloped = new DataGridViewCheckBoxColumn
            {
                Name = "columnDeveloped_EKD",
                HeaderText = "Развитая",
                DataPropertyName = "IsDeveloped",
                FillWeight = 9,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            dataGridViewCountries_EKD.Columns.Add(columnDeveloped);
            dataGridViewCountries_EKD.Columns.Add(CreateTextColumn("columnPopulation_EKD", "Население", "Population", 14, DataGridViewContentAlignment.MiddleRight, "N0"));
            dataGridViewCountries_EKD.Columns.Add(CreateTextColumn("columnNationality_EKD", "Национальность", "Nationality", 16, DataGridViewContentAlignment.MiddleLeft, null));
            DataGridViewTextBoxColumn columnNote = CreateTextColumn("columnNote_EKD", "Примечание", "Note", 22, DataGridViewContentAlignment.MiddleLeft, null);
            columnNote.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewCountries_EKD.Columns.Add(columnNote);
            // События таблицы: сортировка по клику на заголовок, редактирование по двойному клику, удаление по Delete
            dataGridViewCountries_EKD.ColumnHeaderMouseClick += dataGridViewCountries_EKD_ColumnHeaderMouseClick;
            dataGridViewCountries_EKD.CellDoubleClick += dataGridViewCountries_EKD_CellDoubleClick;
            dataGridViewCountries_EKD.KeyDown += dataGridViewCountries_EKD_KeyDown;

            // Таблица статистики
            dataGridViewStatistics_EKD = new DataGridView
            {
                Name = "dataGridViewStatistics_EKD",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dataGridViewStatistics_EKD.Columns.Add("columnStatName_EKD", "Показатель");
            dataGridViewStatistics_EKD.Columns.Add("columnStatArea_EKD", "Площадь, км²");
            dataGridViewStatistics_EKD.Columns.Add("columnStatPopulation_EKD", "Население, чел.");
            dataGridViewStatistics_EKD.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewStatistics_EKD.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewStatistics_EKD.Columns[0].FillWeight = 26;
            foreach (DataGridViewColumn column in dataGridViewStatistics_EKD.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Группа "Статистика"
            groupBoxStatistics_EKD = new GroupBox
            {
                Name = "groupBoxStatistics_EKD",
                Text = "Статистика по отображаемым данным",
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 4, 8, 8)
            };
            groupBoxStatistics_EKD.Controls.Add(dataGridViewStatistics_EKD);

            // Настройки гистограммы: показатель и число интервалов
            labelChartField_EKD = CreateFilterLabel("labelChartField_EKD", "Показатель:");
            comboBoxChartField_EKD = new ComboBox { Name = "comboBoxChartField_EKD", DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
            comboBoxChartField_EKD.Items.AddRange(new object[] { "Площадь", "Население" });
            comboBoxChartField_EKD.SelectedIndex = 0;
            comboBoxChartField_EKD.SelectedIndexChanged += ChartSettingsChanged;
            labelChartBins_EKD = CreateFilterLabel("labelChartBins_EKD", "Интервалов:");
            numericUpDownChartBins_EKD = new NumericUpDown { Name = "numericUpDownChartBins_EKD", Width = 60, Minimum = 3, Maximum = 15, Value = 6 };
            numericUpDownChartBins_EKD.ValueChanged += ChartSettingsChanged;

            flowLayoutPanelChart_EKD = new FlowLayoutPanel
            {
                Name = "flowLayoutPanelChart_EKD",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true
            };
            flowLayoutPanelChart_EKD.Controls.Add(labelChartField_EKD);
            flowLayoutPanelChart_EKD.Controls.Add(comboBoxChartField_EKD);
            flowLayoutPanelChart_EKD.Controls.Add(labelChartBins_EKD);
            flowLayoutPanelChart_EKD.Controls.Add(numericUpDownChartBins_EKD);

            // Сама панель гистограммы
            panelHistogram_EKD = new HistogramPanel_EKD { Name = "panelHistogram_EKD", Dock = DockStyle.Fill };

            groupBoxChart_EKD = new GroupBox
            {
                Name = "groupBoxChart_EKD",
                Text = "Гистограмма",
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 4, 8, 8)
            };
            groupBoxChart_EKD.Controls.Add(panelHistogram_EKD);
            groupBoxChart_EKD.Controls.Add(flowLayoutPanelChart_EKD);

            // Правая колонка: сверху статистика, снизу гистограмма
            tableLayoutPanelRight_EKD = new TableLayoutPanel
            {
                Name = "tableLayoutPanelRight_EKD",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            tableLayoutPanelRight_EKD.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            tableLayoutPanelRight_EKD.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
            tableLayoutPanelRight_EKD.Controls.Add(groupBoxStatistics_EKD, 0, 0);
            tableLayoutPanelRight_EKD.Controls.Add(groupBoxChart_EKD, 0, 1);

            // Делитель: слева таблица, справа панель статистики и графика
            splitContainerMain_EKD = new SplitContainer
            {
                Name = "splitContainerMain_EKD",
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical
            };
            splitContainerMain_EKD.Panel1.Controls.Add(dataGridViewCountries_EKD);
            splitContainerMain_EKD.Panel2.Controls.Add(tableLayoutPanelRight_EKD);

            toolTipMain_EKD.SetToolTip(dataGridViewCountries_EKD, "Список стран. Щелчок по заголовку — сортировка, двойной щелчок по строке — изменение");
            toolTipMain_EKD.SetToolTip(comboBoxChartField_EKD, "Показатель, по которому строится гистограмма");
            toolTipMain_EKD.SetToolTip(numericUpDownChartBins_EKD, "Количество интервалов гистограммы");
        }

        // Создаёт текстовый столбец таблицы с нужными настройками
        private DataGridViewTextBoxColumn CreateTextColumn(string name, string header, string property, float weight, DataGridViewContentAlignment alignment, string format)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = property,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.Programmatic
            };
            column.DefaultCellStyle.Alignment = alignment;
            if (format != null)
            {
                column.DefaultCellStyle.Format = format;
            }
            return column;
        }

        // Строка состояния внизу окна
        private void BuildStatusStrip()
        {
            statusStripMain_EKD = new StatusStrip { Name = "statusStripMain_EKD" };
            toolStripStatusLabelCount_EKD = new ToolStripStatusLabel { Name = "toolStripStatusLabelCount_EKD", Text = "Записей: 0" };
            toolStripStatusLabelFile_EKD = new ToolStripStatusLabel
            {
                Name = "toolStripStatusLabelFile_EKD",
                Text = "Файл не открыт",
                Spring = true,
                TextAlign = ContentAlignment.MiddleRight
            };
            statusStripMain_EKD.Items.Add(toolStripStatusLabelCount_EKD);
            statusStripMain_EKD.Items.Add(toolStripStatusLabelFile_EKD);
        }

        // При загрузке окна настраиваем делитель и открываем файл по умолчанию
        private void FormMain_EKD_Load(object sender, EventArgs e)
        {
            splitContainerMain_EKD.Panel1MinSize = 380;
            splitContainerMain_EKD.Panel2MinSize = 380;
            int distance = (int)(splitContainerMain_EKD.Width * 0.58);
            distance = Math.Max(splitContainerMain_EKD.Panel1MinSize, Math.Min(distance, splitContainerMain_EKD.Width - splitContainerMain_EKD.Panel2MinSize));
            splitContainerMain_EKD.SplitterDistance = distance;

            // Файл countries.csv лежит рядом с exe в папке Data
            string defaultPath = Path.Combine(AppContext.BaseDirectory, "Data", "countries.csv");
            if (File.Exists(defaultPath))
            {
                LoadFile(defaultPath);
            }
            else
            {
                RefreshView();
            }
        }

        // Перед закрытием спрашиваем, сохранить ли изменения
        private void FormMain_EKD_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmSaveChanges())
            {
                e.Cancel = true;
            }
        }

        // Загружает страны из файла и обновляет таблицу
        private void LoadFile(string path)
        {
            try
            {
                _countries = _service.LoadFromCsv(path);
                _currentPath = path;
                _isModified = false;
                RefreshView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть файл:\n" + ex.Message, "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Сохраняет страны в файл
        private bool SaveFile(string path)
        {
            try
            {
                _service.SaveToCsv(path, _countries);
                _currentPath = path;
                _isModified = false;
                UpdateStatus();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить файл:\n" + ex.Message, "Ошибка записи", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Сохранение: saveAs == true - всегда спрашиваем новый путь
        private bool SaveData(bool saveAs)
        {
            string path = _currentPath;
            if (saveAs || string.IsNullOrEmpty(path))
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                    dialog.DefaultExt = "csv";
                    dialog.FileName = string.IsNullOrEmpty(_currentPath) ? "countries.csv" : Path.GetFileName(_currentPath);
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return false;
                    }
                    path = dialog.FileName;
                }
            }
            return SaveFile(path);
        }

        // Если есть несохранённые изменения - спрашиваем "Сохранить изменения?"
        // false возвращаем только если пользователь нажал "Отмена" (значит, действие надо отменить)
        private bool ConfirmSaveChanges()
        {
            if (!_isModified)
            {
                return true;
            }
            DialogResult answer = MessageBox.Show("Данные были изменены. Сохранить изменения?", "Сохранение",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel)
            {
                return false;
            }
            if (answer == DialogResult.Yes)
            {
                return SaveData(false);
            }
            return true;
        }

        // Меню "Файл -> Открыть"
        private void OpenData_Click(object sender, EventArgs e)
        {
            if (!ConfirmSaveChanges())
            {
                return;
            }
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    LoadFile(dialog.FileName);
                }
            }
        }

        // Меню "Файл -> Сохранить"
        private void SaveData_Click(object sender, EventArgs e)
        {
            SaveData(false);
        }

        // Меню "Файл -> Сохранить как..."
        private void SaveDataAs_Click(object sender, EventArgs e)
        {
            SaveData(true);
        }

        // Меню "Файл -> Выход"
        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Добавление новой страны
        private void AddCountry_Click(object sender, EventArgs e)
        {
            using (FormEditCountry_EKD dialog = new FormEditCountry_EKD(_service, null))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _countries.Add(dialog.Result);
                    _isModified = true;
                    ResetFilterControls();
                    RefreshView(dialog.Result);
                }
            }
        }

        // Изменение выбранной страны
        private void EditCountry_Click(object sender, EventArgs e)
        {
            Country selected = GetSelectedCountry();
            if (selected == null)
            {
                MessageBox.Show("Выберите страну в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (FormEditCountry_EKD dialog = new FormEditCountry_EKD(_service, selected))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    selected.CopyFrom(dialog.Result);
                    _isModified = true;
                    RefreshView(selected);
                }
            }
        }

        // Удаление выбранной страны (с подтверждением)
        private void DeleteCountry_Click(object sender, EventArgs e)
        {
            Country selected = GetSelectedCountry();
            if (selected == null)
            {
                MessageBox.Show("Выберите страну в таблице.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult answer = MessageBox.Show("Удалить страну «" + selected.Name + "»?", "Удаление",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                _countries.Remove(selected);
                _isModified = true;
                RefreshView();
            }
        }

        // Открытие руководства пользователя
        private void Guide_Click(object sender, EventArgs e)
        {
            using (FormGuide_EKD guide = new FormGuide_EKD())
            {
                guide.ShowDialog(this);
            }
        }

        // Открытие окна "О программе"
        private void About_Click(object sender, EventArgs e)
        {
            using (FormAbout_EKD about = new FormAbout_EKD())
            {
                about.ShowDialog(this);
            }
        }

        // Изменился поиск или фильтр - пересчитываем таблицу
        private void FilterChanged(object sender, EventArgs e)
        {
            if (!_isUpdating)
            {
                RefreshView();
            }
        }

        // Изменилась сортировка (поле или направление)
        private void SortChanged(object sender, EventArgs e)
        {
            if (_isUpdating)
            {
                return;
            }
            _sortField = (CountrySortField)comboBoxSortField_EKD.SelectedIndex;
            _sortAscending = comboBoxSortOrder_EKD.SelectedIndex == 0;
            RefreshView();
        }

        // Изменились настройки гистограммы
        private void ChartSettingsChanged(object sender, EventArgs e)
        {
            if (!_isUpdating)
            {
                UpdateHistogram();
            }
        }

        // Кнопка "Сбросить" - возвращаем поиск, фильтры и сортировку в исходное состояние
        private void ResetFilter_Click(object sender, EventArgs e)
        {
            ResetFilterControls();
            _sortField = CountrySortField.Name;
            _sortAscending = true;
            _isUpdating = true;
            comboBoxSortField_EKD.SelectedIndex = 0;
            comboBoxSortOrder_EKD.SelectedIndex = 0;
            _isUpdating = false;
            RefreshView();
        }

        // Очищаем только поиск и фильтры (сортировку не трогаем)
        private void ResetFilterControls()
        {
            _isUpdating = true;
            textBoxSearch_EKD.Text = "";
            comboBoxFilterDeveloped_EKD.SelectedIndex = 0;
            numericUpDownMinPopulation_EKD.Value = 0;
            _isUpdating = false;
        }

        // Клик по заголовку столбца таблицы - сортируем по этому полю
        private void dataGridViewCountries_EKD_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string property = dataGridViewCountries_EKD.Columns[e.ColumnIndex].DataPropertyName;
            CountrySortField field;
            // По названию свойства из столбца определяем поле сортировки
            switch (property)
            {
                case "Name":
                    field = CountrySortField.Name;
                    break;
                case "Capital":
                    field = CountrySortField.Capital;
                    break;
                case "Area":
                    field = CountrySortField.Area;
                    break;
                case "Population":
                    field = CountrySortField.Population;
                    break;
                case "Nationality":
                    field = CountrySortField.Nationality;
                    break;
                default:
                    return; // этот столбец не сортируем (например, "Примечание")
            }

            // Повторный клик по тому же столбцу меняет направление сортировки
            if (field == _sortField)
            {
                _sortAscending = !_sortAscending;
            }
            else
            {
                _sortField = field;
                _sortAscending = true;
            }

            // Синхронизируем выпадающие списки сортировки с новым состоянием
            _isUpdating = true;
            comboBoxSortField_EKD.SelectedIndex = (int)_sortField;
            comboBoxSortOrder_EKD.SelectedIndex = _sortAscending ? 0 : 1;
            _isUpdating = false;
            RefreshView();
        }

        // Двойной клик по строке - открываем редактирование
        private void dataGridViewCountries_EKD_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditCountry_Click(sender, e);
            }
        }

        // Клавиша Delete на таблице - удаление страны
        private void dataGridViewCountries_EKD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                DeleteCountry_Click(sender, e);
                e.Handled = true;
            }
        }

        // Возвращает страну из выделенной строки таблицы (или null, если ничего не выбрано)
        private Country GetSelectedCountry()
        {
            if (dataGridViewCountries_EKD.CurrentRow == null)
            {
                return null;
            }
            return dataGridViewCountries_EKD.CurrentRow.DataBoundItem as Country;
        }

        // Что выбрано в фильтре развитости: true - развитые, false - развивающиеся, null - все
        private bool? GetDevelopedFilter()
        {
            switch (comboBoxFilterDeveloped_EKD.SelectedIndex)
            {
                case 1:
                    return true;
                case 2:
                    return false;
                default:
                    return null;
            }
        }

        // Пересобираем таблицу с учётом поиска, фильтров и сортировки,
        // а также обновляем статистику, гистограмму и строку состояния
        private void RefreshView(Country select = null)
        {
            Country selected = select ?? GetSelectedCountry();

            // По очереди применяем поиск, фильтр по развитости, фильтр по населению и сортировку
            List<Country> list = _service.Search(_countries, textBoxSearch_EKD.Text);
            list = _service.FilterByDeveloped(list, GetDevelopedFilter());
            list = _service.FilterByMinPopulation(list, (long)numericUpDownMinPopulation_EKD.Value * 1000000L);
            list = _service.Sort(list, _sortField, _sortAscending);
            _view = list;

            // Привязываем список к таблице (сначала обнуляем, чтобы таблица точно перечитала данные)
            dataGridViewCountries_EKD.DataSource = null;
            dataGridViewCountries_EKD.DataSource = _view;
            // Если нужно, выделяем строку с только что добавленной/изменённой страной
            if (selected != null)
            {
                int index = _view.IndexOf(selected);
                if (index >= 0 && index < dataGridViewCountries_EKD.Rows.Count)
                {
                    dataGridViewCountries_EKD.CurrentCell = dataGridViewCountries_EKD.Rows[index].Cells[0];
                }
            }

            UpdateSortGlyphs();
            UpdateStatistics();
            UpdateHistogram();
            UpdateStatus();
        }

        // Показываем стрелочку сортировки в заголовке нужного столбца
        private void UpdateSortGlyphs()
        {
            foreach (DataGridViewColumn column in dataGridViewCountries_EKD.Columns)
            {
                column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
            string property = _sortField.ToString();
            foreach (DataGridViewColumn column in dataGridViewCountries_EKD.Columns)
            {
                if (column.DataPropertyName == property)
                {
                    column.HeaderCell.SortGlyphDirection = _sortAscending ? SortOrder.Ascending : SortOrder.Descending;
                }
            }
        }

        // Заполняем таблицу статистики по текущему списку _view
        private void UpdateStatistics()
        {
            CountryStatistics area = _service.CalculateStatistics(_view, NumericField.Area);
            CountryStatistics population = _service.CalculateStatistics(_view, NumericField.Population);

            dataGridViewStatistics_EKD.Rows.Clear();
            dataGridViewStatistics_EKD.Rows.Add("Количество", area.Count.ToString("N0"), population.Count.ToString("N0"));
            dataGridViewStatistics_EKD.Rows.Add("Сумма", area.Sum.ToString("N0"), population.Sum.ToString("N0"));
            dataGridViewStatistics_EKD.Rows.Add("Среднее", area.Average.ToString("N0"), population.Average.ToString("N0"));
            dataGridViewStatistics_EKD.Rows.Add("Минимум", area.Min.ToString("N0"), population.Min.ToString("N0"));
            dataGridViewStatistics_EKD.Rows.Add("Максимум", area.Max.ToString("N0"), population.Max.ToString("N0"));
            dataGridViewStatistics_EKD.ClearSelection();
        }

        // Пересчитываем и перерисовываем гистограмму
        private void UpdateHistogram()
        {
            NumericField field = comboBoxChartField_EKD.SelectedIndex == 0 ? NumericField.Area : NumericField.Population;
            double[] values = _service.GetValues(_view, field);
            panelHistogram_EKD.Bins = _service.BuildHistogram(values, (int)numericUpDownChartBins_EKD.Value);
            panelHistogram_EKD.Caption = "Количество стран по интервалам: " + (field == NumericField.Area ? "площадь" : "население");
            panelHistogram_EKD.AxisTitle = field == NumericField.Area ? "Площадь территории, км²" : "Население, чел.";
            panelHistogram_EKD.Invalidate();
        }

        // Обновляем строку состояния и заголовок окна (звёздочка = есть несохранённые изменения)
        private void UpdateStatus()
        {
            toolStripStatusLabelCount_EKD.Text = "Показано: " + _view.Count + " из " + _countries.Count;
            string file = string.IsNullOrEmpty(_currentPath) ? "Файл не сохранён" : _currentPath;
            toolStripStatusLabelFile_EKD.Text = file + (_isModified ? "  (есть несохранённые изменения)" : "");
            Text = "Справочник стран мира" + (_isModified ? " *" : "");
        }
    }
}
