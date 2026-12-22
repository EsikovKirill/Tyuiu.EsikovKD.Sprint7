namespace Tyuiu.EsikovKD.Sprint7.Project.V13
{
    // Окно с руководством пользователя
    public class FormGuide_EKD : Form
    {
        private RichTextBox richTextBoxGuide_EKD;
        private Button buttonClose_EKD;
        private Panel panelBottom_EKD;

        public FormGuide_EKD()
        {
            // Настройки окна
            Name = "FormGuide_EKD";
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Руководство пользователя";
            MinimumSize = new Size(520, 400);
            Size = new Size(680, 560);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;

            // Поле с текстом руководства (только для чтения)
            richTextBoxGuide_EKD = new RichTextBox
            {
                Name = "richTextBoxGuide_EKD",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(12),
                Text = GuideText
            };

            // Кнопка "Закрыть"
            buttonClose_EKD = new Button
            {
                Name = "buttonClose_EKD",
                Text = "Закрыть",
                DialogResult = DialogResult.OK,
                Size = new Size(100, 30),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                Location = new Point(560, 8)
            };

            // Нижняя панель, на которой лежит кнопка
            panelBottom_EKD = new Panel
            {
                Name = "panelBottom_EKD",
                Dock = DockStyle.Bottom,
                Height = 46
            };
            panelBottom_EKD.Controls.Add(buttonClose_EKD);
            // При изменении размера окна держим кнопку справа
            panelBottom_EKD.Resize += (sender, e) =>
            {
                buttonClose_EKD.Left = panelBottom_EKD.ClientSize.Width - buttonClose_EKD.Width - 12;
            };

            Controls.Add(richTextBoxGuide_EKD);
            Controls.Add(panelBottom_EKD);
            // Enter и Esc закрывают окно
            AcceptButton = buttonClose_EKD;
            CancelButton = buttonClose_EKD;
        }

        // Текст руководства (константа, чтобы не менять его из кода)
        private const string GuideText =
            "ПРЕДМЕТНАЯ ОБЛАСТЬ: ГЕОГРАФИЯ\n\n" +
            "Программа хранит справочник стран: название, столица, площадь территории, " +
            "признак экономической развитости, население, преобладающая национальность и примечание. " +
            "Данные сохраняются в CSV-файле (разделитель — точка с запятой, кодировка UTF-8).\n\n" +
            "ГЛАВНОЕ ОКНО\n" +
            "• Меню и панель инструментов — работа с файлом и записями.\n" +
            "• Таблица слева — список стран. Щелчок по заголовку столбца сортирует данные, " +
            "повторный щелчок меняет направление. Двойной щелчок по строке открывает редактирование.\n" +
            "• Панель над таблицей — поиск, фильтрация и сортировка.\n" +
            "• Справа — статистика по отображаемым данным и гистограмма.\n\n" +
            "РАБОТА С ФАЙЛОМ\n" +
            "• Открыть (Ctrl+O) — загрузить данные из CSV-файла.\n" +
            "• Сохранить (Ctrl+S) — записать изменения в текущий файл.\n" +
            "• Сохранить как — записать данные в новый файл.\n" +
            "При запуске автоматически открывается файл Data\\countries.csv рядом с программой.\n\n" +
            "РАБОТА С ЗАПИСЯМИ\n" +
            "• Добавить (Ctrl+N) — открыть окно ввода новой страны.\n" +
            "• Изменить (Ctrl+E) — изменить выбранную страну.\n" +
            "• Удалить (клавиша Delete или кнопка на панели) — удалить выбранную страну после подтверждения.\n\n" +
            "ПОИСК, ФИЛЬТР, СОРТИРОВКА\n" +
            "• Поиск ищет введённый текст в названии, столице, национальности и примечании.\n" +
            "• Фильтр «Развитость» показывает все, только развитые или только развивающиеся страны.\n" +
            "• Фильтр «Население от» оставляет страны с населением не меньше указанного (в миллионах).\n" +
            "• Кнопка «Сбросить» возвращает все условия в исходное состояние.\n\n" +
            "СТАТИСТИКА И ГРАФИК\n" +
            "Для площади и населения вычисляются количество, сумма, среднее, минимум и максимум. " +
            "Гистограмма показывает, сколько стран попадает в каждый интервал значений. " +
            "Показатель и число интервалов выбираются над графиком. " +
            "Статистика и график пересчитываются при любом изменении данных, поиска и фильтров.\n\n" +
            "ПРИМЕЧАНИЕ\n" +
            "Данные в примере приблизительные и используются только в учебных целях.";
    }
}
