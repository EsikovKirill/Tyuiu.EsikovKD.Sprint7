using System.Drawing.Drawing2D;
using System.Globalization;
using Tyuiu.EsikovKD.Sprint7.Project.V13.Lib;

namespace Tyuiu.EsikovKD.Sprint7.Project.V13
{
    // Панель, на которой сами рисуем гистограмму
    public class HistogramPanel_EKD : Panel
    {
        // Данные для отрисовки (задаются из главной формы)
        public List<HistogramBin> Bins { get; set; } = new List<HistogramBin>();
        public string Caption { get; set; } = "";   // заголовок над графиком
        public string AxisTitle { get; set; } = ""; // подпись оси X

        public HistogramPanel_EKD()
        {
            // Двойная буферизация, чтобы картинка не мерцала при перерисовке
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        // Здесь вся отрисовка гистограммы
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Рисуем заголовок
            using (Font captionFont = new Font(Font, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(50, 50, 50)))
            {
                graphics.DrawString(Caption, captionFont, textBrush, 8, 6);
            }

            // Если данных нет - пишем сообщение и выходим
            if (Bins == null || Bins.Count == 0)
            {
                using (Brush grayBrush = new SolidBrush(Color.Gray))
                using (StringFormat center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    graphics.DrawString("Нет данных для построения гистограммы", Font, grayBrush, ClientRectangle, center);
                }
                return;
            }

            // Отступы графика от краёв панели
            int left = 48;
            int right = 14;
            int top = 34;
            int bottom = 56;
            Rectangle plot = new Rectangle(left, top, Width - left - right, Height - top - bottom);
            if (plot.Width < 60 || plot.Height < 40)
            {
                return; // панель слишком маленькая, рисовать нечего
            }

            // Считаем максимум по оси Y и округляем шкалу
            int maxCount = Bins.Max(b => b.Count);
            int yMax = Math.Max(1, maxCount);
            int ticks = Math.Min(yMax, 5);
            int stepValue = (int)Math.Ceiling(yMax / (double)ticks);
            yMax = stepValue * ticks;

            // Рисуем сетку, ось Y и подписи к делениям
            using (Pen gridPen = new Pen(Color.FromArgb(225, 225, 225)))
            using (Pen axisPen = new Pen(Color.FromArgb(90, 90, 90)))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(70, 70, 70)))
            using (StringFormat rightFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                for (int i = 0; i <= ticks; i++)
                {
                    int y = plot.Bottom - (int)(plot.Height * (i * stepValue) / (double)yMax);
                    graphics.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    graphics.DrawString((i * stepValue).ToString(CultureInfo.CurrentCulture), Font, textBrush,
                        new RectangleF(0, y - 10, left - 6, 20), rightFormat);
                }
                graphics.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
                graphics.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
            }

            // Рисуем столбики гистограммы
            float barWidth = plot.Width / (float)Bins.Count;
            using (Brush barBrush = new SolidBrush(Color.FromArgb(70, 130, 180)))
            using (Pen barPen = new Pen(Color.FromArgb(40, 90, 140)))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center })
            {
                for (int i = 0; i < Bins.Count; i++)
                {
                    float x = plot.Left + i * barWidth;
                    float height = plot.Height * Bins[i].Count / (float)yMax;
                    RectangleF bar = new RectangleF(x + 2, plot.Bottom - height, barWidth - 4, height);
                    if (Bins[i].Count > 0)
                    {
                        graphics.FillRectangle(barBrush, bar);
                        graphics.DrawRectangle(barPen, bar.X, bar.Y, bar.Width, bar.Height);
                        // Число над столбиком
                        graphics.DrawString(Bins[i].Count.ToString(CultureInfo.CurrentCulture), Font, textBrush,
                            new RectangleF(x, bar.Y - 18, barWidth, 16), centerFormat);
                    }
                }

                // Границы интервалов - это начала столбиков плюс конец последнего
                List<double> edges = new List<double>();
                foreach (HistogramBin bin in Bins)
                {
                    edges.Add(bin.From);
                }
                edges.Add(Bins[Bins.Count - 1].To);

                // Считаем ширину самой длинной подписи, чтобы не рисовать их слишком часто
                float labelWidth = 0;
                foreach (double edge in edges)
                {
                    labelWidth = Math.Max(labelWidth, graphics.MeasureString(FormatValue(edge), Font).Width);
                }
                int step = Math.Max(1, (int)Math.Ceiling((labelWidth + 6) / barWidth));

                // Рисуем засечки и подписи по оси X
                for (int i = 0; i < edges.Count; i += step)
                {
                    float x = plot.Left + i * barWidth;
                    graphics.DrawLine(Pens.Gray, x, plot.Bottom, x, plot.Bottom + 4);
                    graphics.DrawString(FormatValue(edges[i]), Font, textBrush,
                        new RectangleF(x - labelWidth / 2 - 3, plot.Bottom + 6, labelWidth + 6, 18), centerFormat);
                }

                // Подпись оси X
                using (StringFormat titleFormat = new StringFormat { Alignment = StringAlignment.Center })
                {
                    graphics.DrawString(AxisTitle, Font, textBrush,
                        new RectangleF(plot.Left, Height - 24, plot.Width, 20), titleFormat);
                }
            }
        }

        // Красиво сокращаем большие числа: 1 500 000 -> "1,5 млн"
        public static string FormatValue(double value)
        {
            double abs = Math.Abs(value);
            if (abs >= 1000000000)
            {
                return (value / 1000000000).ToString("0.#", CultureInfo.CurrentCulture) + " млрд";
            }
            if (abs >= 1000000)
            {
                return (value / 1000000).ToString("0.#", CultureInfo.CurrentCulture) + " млн";
            }
            if (abs >= 1000)
            {
                return (value / 1000).ToString("0.#", CultureInfo.CurrentCulture) + " тыс.";
            }
            return value.ToString("0.#", CultureInfo.CurrentCulture);
        }
    }
}
