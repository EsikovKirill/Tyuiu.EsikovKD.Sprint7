namespace Tyuiu.EsikovKD.Sprint7.Project.V13
{
    // Окно "О программе"
    public class FormAbout_EKD : Form
    {
        private TableLayoutPanel tableLayoutPanelAbout_EKD;
        private Label labelTitle_EKD;
        private Label labelDescription_EKD;
        private Label labelAuthor_EKD;
        private Label labelVersion_EKD;
        private Button buttonOk_EKD;

        public FormAbout_EKD()
        {
            // Настройки самого окна
            Name = "FormAbout_EKD";
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "О программе";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 230);

            // Таблица для ровного расположения текста и кнопки
            tableLayoutPanelAbout_EKD = new TableLayoutPanel
            {
                Name = "tableLayoutPanelAbout_EKD",
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 1,
                RowCount = 5
            };
            tableLayoutPanelAbout_EKD.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelAbout_EKD.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelAbout_EKD.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelAbout_EKD.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            // Последняя строка растягивается, чтобы кнопка ушла вниз
            tableLayoutPanelAbout_EKD.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Заголовок
            labelTitle_EKD = new Label
            {
                Name = "labelTitle_EKD",
                Text = "Справочник стран мира",
                AutoSize = true,
                Font = new Font(Font.FontFamily, 14F, FontStyle.Bold),
                Margin = new Padding(3, 3, 3, 10)
            };
            // Краткое описание программы
            labelDescription_EKD = new Label
            {
                Name = "labelDescription_EKD",
                Text = "Учебное приложение Windows Forms. Предметная область: география. " +
                       "Данные хранятся в CSV-файле.",
                AutoSize = true,
                MaximumSize = new Size(400, 0),
                Margin = new Padding(3, 3, 3, 10)
            };
            // Данные автора
            labelAuthor_EKD = new Label
            {
                Name = "labelAuthor_EKD",
                Text = "Автор: Есиков Кирилл Дмитриевич\nГруппа: ИБКСб-26-1\nСпринт 7, вариант 13",
                AutoSize = true,
                Margin = new Padding(3, 3, 3, 10)
            };
            // Версия программы
            labelVersion_EKD = new Label
            {
                Name = "labelVersion_EKD",
                Text = "Версия 1.0",
                AutoSize = true
            };
            // Кнопка закрытия окна
            buttonOk_EKD = new Button
            {
                Name = "buttonOk_EKD",
                Text = "OK",
                DialogResult = DialogResult.OK,
                Size = new Size(90, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            // Добавляем все элементы в таблицу по строкам
            tableLayoutPanelAbout_EKD.Controls.Add(labelTitle_EKD, 0, 0);
            tableLayoutPanelAbout_EKD.Controls.Add(labelDescription_EKD, 0, 1);
            tableLayoutPanelAbout_EKD.Controls.Add(labelAuthor_EKD, 0, 2);
            tableLayoutPanelAbout_EKD.Controls.Add(labelVersion_EKD, 0, 3);
            tableLayoutPanelAbout_EKD.Controls.Add(buttonOk_EKD, 0, 4);

            Controls.Add(tableLayoutPanelAbout_EKD);
            // Enter и Esc закрывают окно
            AcceptButton = buttonOk_EKD;
            CancelButton = buttonOk_EKD;
        }
    }
}
