using Tyuiu.EsikovKD.Sprint7.Project.V13.Lib;

namespace Tyuiu.EsikovKD.Sprint7.Project.V13
{
    // Окно добавления / изменения страны
    public class FormEditCountry_EKD : Form
    {
        private readonly DataService _service;

        private TableLayoutPanel tableLayoutPanelEdit_EKD;
        private Label labelName_EKD;
        private Label labelCapital_EKD;
        private Label labelArea_EKD;
        private Label labelPopulation_EKD;
        private Label labelNationality_EKD;
        private Label labelNote_EKD;
        private TextBox textBoxName_EKD;
        private TextBox textBoxCapital_EKD;
        private NumericUpDown numericUpDownArea_EKD;
        private CheckBox checkBoxDeveloped_EKD;
        private NumericUpDown numericUpDownPopulation_EKD;
        private TextBox textBoxNationality_EKD;
        private TextBox textBoxNote_EKD;
        private FlowLayoutPanel flowLayoutPanelButtons_EKD;
        private Button buttonOk_EKD;
        private Button buttonCancel_EKD;
        private ToolTip toolTipEdit_EKD;

        // Сюда сохраняется результат, если пользователь нажал "Сохранить"
        public Country Result { get; private set; }

        // source == null - значит добавляем новую страну, иначе редактируем переданную
        public FormEditCountry_EKD(DataService service, Country source)
        {
            _service = service;
            BuildInterface();

            if (source == null)
            {
                Text = "Добавление страны";
                numericUpDownArea_EKD.Value = 1; // площадь не может быть 0
            }
            else
            {
                Text = "Изменение данных страны";
                // Заполняем поля данными выбранной страны
                textBoxName_EKD.Text = source.Name;
                textBoxCapital_EKD.Text = source.Capital;
                numericUpDownArea_EKD.Value = ClampDecimal((decimal)source.Area, numericUpDownArea_EKD);
                checkBoxDeveloped_EKD.Checked = source.IsDeveloped;
                numericUpDownPopulation_EKD.Value = ClampDecimal(source.Population, numericUpDownPopulation_EKD);
                textBoxNationality_EKD.Text = source.Nationality;
                textBoxNote_EKD.Text = source.Note;
            }
        }

        // Ограничиваем значение диапазоном NumericUpDown, чтобы не было ошибки
        private static decimal ClampDecimal(decimal value, NumericUpDown control)
        {
            if (value < control.Minimum)
            {
                return control.Minimum;
            }
            if (value > control.Maximum)
            {
                return control.Maximum;
            }
            return value;
        }

        // Создаём все элементы окна вручную (без дизайнера)
        private void BuildInterface()
        {
            Name = "FormEditCountry_EKD";
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(460, 440);
            Size = new Size(520, 480);
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            toolTipEdit_EKD = new ToolTip();

            // Таблица: слева подписи, справа поля ввода
            tableLayoutPanelEdit_EKD = new TableLayoutPanel();
            tableLayoutPanelEdit_EKD.Name = "tableLayoutPanelEdit_EKD";
            tableLayoutPanelEdit_EKD.Dock = DockStyle.Fill;
            tableLayoutPanelEdit_EKD.Padding = new Padding(12);
            tableLayoutPanelEdit_EKD.ColumnCount = 2;
            tableLayoutPanelEdit_EKD.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanelEdit_EKD.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelEdit_EKD.RowCount = 7;
            for (int i = 0; i < 5; i++)
            {
                tableLayoutPanelEdit_EKD.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            tableLayoutPanelEdit_EKD.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelEdit_EKD.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Подписи к полям
            labelName_EKD = CreateLabel("labelName_EKD", "Название страны:");
            labelCapital_EKD = CreateLabel("labelCapital_EKD", "Столица:");
            labelArea_EKD = CreateLabel("labelArea_EKD", "Площадь, км²:");
            labelPopulation_EKD = CreateLabel("labelPopulation_EKD", "Население, чел.:");
            labelNationality_EKD = CreateLabel("labelNationality_EKD", "Преобладающая национальность:");
            labelNote_EKD = CreateLabel("labelNote_EKD", "Примечание:");
            labelNote_EKD.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // Поля ввода
            textBoxName_EKD = new TextBox { Name = "textBoxName_EKD", Dock = DockStyle.Fill, MaxLength = 100 };
            textBoxCapital_EKD = new TextBox { Name = "textBoxCapital_EKD", Dock = DockStyle.Fill, MaxLength = 100 };
            numericUpDownArea_EKD = new NumericUpDown
            {
                Name = "numericUpDownArea_EKD",
                Dock = DockStyle.Fill,
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 20000000,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right
            };
            checkBoxDeveloped_EKD = new CheckBox
            {
                Name = "checkBoxDeveloped_EKD",
                Text = "Экономически развитая страна",
                AutoSize = true,
                Anchor = AnchorStyles.Left
            };
            numericUpDownPopulation_EKD = new NumericUpDown
            {
                Name = "numericUpDownPopulation_EKD",
                Dock = DockStyle.Fill,
                DecimalPlaces = 0,
                Minimum = 0,
                Maximum = 3000000000,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right
            };
            textBoxNationality_EKD = new TextBox { Name = "textBoxNationality_EKD", Dock = DockStyle.Fill, MaxLength = 100 };
            textBoxNote_EKD = new TextBox
            {
                Name = "textBoxNote_EKD",
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 500
            };

            // Раскладываем подписи и поля по строкам таблицы
            AddRow(0, labelName_EKD, textBoxName_EKD);
            AddRow(1, labelCapital_EKD, textBoxCapital_EKD);
            AddRow(2, labelArea_EKD, numericUpDownArea_EKD);
            AddRow(3, labelPopulation_EKD, numericUpDownPopulation_EKD);
            tableLayoutPanelEdit_EKD.Controls.Add(checkBoxDeveloped_EKD, 1, 4);
            AddRow(5, labelNationality_EKD, textBoxNationality_EKD);
            AddRow(6, labelNote_EKD, textBoxNote_EKD);

            // Перестраиваем строки: поле примечания растягивается, кнопки идут в самый низ
            tableLayoutPanelEdit_EKD.RowCount = 8;
            tableLayoutPanelEdit_EKD.RowStyles.Clear();
            for (int i = 0; i < 6; i++)
            {
                tableLayoutPanelEdit_EKD.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            tableLayoutPanelEdit_EKD.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelEdit_EKD.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Панель с кнопками (прижаты к правому краю)
            flowLayoutPanelButtons_EKD = new FlowLayoutPanel
            {
                Name = "flowLayoutPanelButtons_EKD",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true
            };
            // Кнопка "Отмена" просто закрывает окно
            buttonCancel_EKD = new Button
            {
                Name = "buttonCancel_EKD",
                Text = "Отмена",
                DialogResult = DialogResult.Cancel,
                Size = new Size(96, 30)
            };
            // Кнопка "Сохранить" сначала проверяет данные
            buttonOk_EKD = new Button
            {
                Name = "buttonOk_EKD",
                Text = "Сохранить",
                Size = new Size(110, 30)
            };
            buttonOk_EKD.Click += buttonOk_EKD_Click;
            flowLayoutPanelButtons_EKD.Controls.Add(buttonCancel_EKD);
            flowLayoutPanelButtons_EKD.Controls.Add(buttonOk_EKD);
            tableLayoutPanelEdit_EKD.Controls.Add(flowLayoutPanelButtons_EKD, 0, 7);
            tableLayoutPanelEdit_EKD.SetColumnSpan(flowLayoutPanelButtons_EKD, 2);

            // Enter - сохранить, Esc - отмена
            AcceptButton = buttonOk_EKD;
            CancelButton = buttonCancel_EKD;

            // Подсказки при наведении мыши
            toolTipEdit_EKD.SetToolTip(textBoxName_EKD, "Название страны (обязательное поле)");
            toolTipEdit_EKD.SetToolTip(textBoxCapital_EKD, "Столица (обязательное поле)");
            toolTipEdit_EKD.SetToolTip(numericUpDownArea_EKD, "Площадь территории в квадратных километрах, больше нуля");
            toolTipEdit_EKD.SetToolTip(numericUpDownPopulation_EKD, "Количество населения, человек");
            toolTipEdit_EKD.SetToolTip(buttonOk_EKD, "Проверить введённые данные и сохранить");
            toolTipEdit_EKD.SetToolTip(buttonCancel_EKD, "Закрыть окно без сохранения");

            Controls.Add(tableLayoutPanelEdit_EKD);
        }

        // Быстрое создание подписи с нужным именем
        private Label CreateLabel(string name, string text)
        {
            return new Label
            {
                Name = name,
                Text = text,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(3, 8, 12, 8)
            };
        }

        // Добавляет подпись и поле в одну строку таблицы
        private void AddRow(int row, Control label, Control input)
        {
            tableLayoutPanelEdit_EKD.Controls.Add(label, 0, row);
            tableLayoutPanelEdit_EKD.Controls.Add(input, 1, row);
        }

        // Нажатие на "Сохранить"
        private void buttonOk_EKD_Click(object sender, EventArgs e)
        {
            // Собираем страну из значений полей
            Country country = new Country
            {
                Name = textBoxName_EKD.Text.Trim(),
                Capital = textBoxCapital_EKD.Text.Trim(),
                Area = (double)numericUpDownArea_EKD.Value,
                IsDeveloped = checkBoxDeveloped_EKD.Checked,
                Population = (long)numericUpDownPopulation_EKD.Value,
                Nationality = textBoxNationality_EKD.Text.Trim(),
                Note = textBoxNote_EKD.Text.Trim()
            };

            // Проверяем данные перед сохранением
            string error = _service.Validate(country);
            if (error != null)
            {
                MessageBox.Show(error, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result = country;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
