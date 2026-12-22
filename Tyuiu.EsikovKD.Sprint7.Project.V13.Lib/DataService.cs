using System.Globalization;
using System.Text;

namespace Tyuiu.EsikovKD.Sprint7.Project.V13.Lib
{
    // Здесь вся логика работы со справочником: чтение/запись CSV, поиск, фильтры,
    // сортировка, статистика и гистограмма. Формы только вызывают эти методы.
    public class DataService
    {
        // В CSV-файле поля разделены точкой с запятой (удобно, потому что в числах бывают запятые)
        public const char Separator = ';';

        // Заголовки столбцов в том порядке, в котором они идут в файле
        public static readonly string[] Header =
        {
            "Название", "Столица", "Площадь", "Развитая", "Население", "Национальность", "Примечание"
        };

        // Читает файл целиком и разбирает его
        public List<Country> LoadFromCsv(string path)
        {
            string text = File.ReadAllText(path, Encoding.UTF8);
            return ParseCsv(text);
        }

        // Сохраняет список стран в файл (UTF-8 с BOM, чтобы кириллица нормально открывалась в Excel)
        public void SaveToCsv(string path, IEnumerable<Country> countries)
        {
            File.WriteAllText(path, ToCsv(countries), new UTF8Encoding(true));
        }

        // Разбирает текст CSV в список стран
        public List<Country> ParseCsv(string text)
        {
            List<List<string>> rows = ReadRows(text);
            List<Country> result = new List<Country>();

            for (int i = 0; i < rows.Count; i++)
            {
                List<string> row = rows[i];
                // Пустые строки пропускаем
                if (row.Count == 1 && row[0].Trim().Length == 0)
                {
                    continue;
                }
                // Первую строку-заголовок тоже пропускаем
                if (i == 0 && row.Count > 0 && row[0].Trim() == Header[0])
                {
                    continue;
                }
                // В строке должно быть ровно 7 полей (или больше - лишние не используем)
                if (row.Count < Header.Length)
                {
                    throw new InvalidDataException("Строка " + (i + 1) + ": ожидалось полей " + Header.Length + ", найдено " + row.Count + ".");
                }

                Country country = new Country();
                country.Name = row[0].Trim();
                country.Capital = row[1].Trim();

                // Площадь: может быть с запятой или пробелами
                if (!TryParseDouble(row[2], out double area))
                {
                    throw new InvalidDataException("Строка " + (i + 1) + ": некорректная площадь \"" + row[2] + "\".");
                }
                country.Area = area;

                // Развитая: принимаем Да/Нет, true/false, 1/0
                if (!TryParseBool(row[3], out bool developed))
                {
                    throw new InvalidDataException("Строка " + (i + 1) + ": некорректное значение \"Развитая\" \"" + row[3] + "\".");
                }
                country.IsDeveloped = developed;

                // Население: убираем пробелы (в том числе неразрывные), которые могли появиться в Excel
                if (!long.TryParse(row[4].Replace(" ", "").Replace("\u00A0", ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out long population))
                {
                    throw new InvalidDataException("Строка " + (i + 1) + ": некорректное население \"" + row[4] + "\".");
                }
                country.Population = population;

                country.Nationality = row[5].Trim();
                country.Note = row[6].Trim();
                result.Add(country);
            }
            return result;
        }

        // Превращает список стран в текст CSV (с заголовком)
        public string ToCsv(IEnumerable<Country> countries)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine(string.Join(Separator.ToString(), Header));
            foreach (Country country in countries)
            {
                string[] fields =
                {
                    Escape(country.Name),
                    Escape(country.Capital),
                    country.Area.ToString("R", CultureInfo.InvariantCulture),
                    country.IsDeveloped ? "Да" : "Нет",
                    country.Population.ToString(CultureInfo.InvariantCulture),
                    Escape(country.Nationality),
                    Escape(country.Note)
                };
                builder.AppendLine(string.Join(Separator.ToString(), fields));
            }
            return builder.ToString();
        }

        // Проверка страны перед сохранением. Возвращает текст ошибки или null, если всё хорошо
        public string? Validate(Country country)
        {
            if (string.IsNullOrWhiteSpace(country.Name))
            {
                return "Укажите название страны.";
            }
            if (string.IsNullOrWhiteSpace(country.Capital))
            {
                return "Укажите столицу.";
            }
            if (country.Area <= 0)
            {
                return "Площадь территории должна быть больше нуля.";
            }
            if (country.Population < 0)
            {
                return "Население не может быть отрицательным.";
            }
            return null;
        }

        // Поиск по названию, столице, национальности и примечанию (без учёта регистра)
        public List<Country> Search(IEnumerable<Country> source, string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return source.ToList();
            }
            string text = query.Trim();
            return source.Where(c =>
                Contains(c.Name, text) ||
                Contains(c.Capital, text) ||
                Contains(c.Nationality, text) ||
                Contains(c.Note, text)).ToList();
        }

        // Фильтр "развитые / развивающиеся / все" (null - показать все)
        public List<Country> FilterByDeveloped(IEnumerable<Country> source, bool? developed)
        {
            if (developed == null)
            {
                return source.ToList();
            }
            return source.Where(c => c.IsDeveloped == developed.Value).ToList();
        }

        // Оставляем страны с населением не меньше заданного
        public List<Country> FilterByMinPopulation(IEnumerable<Country> source, long minPopulation)
        {
            return source.Where(c => c.Population >= minPopulation).ToList();
        }

        // Сортировка по выбранному полю (ascending - по возрастанию или по убыванию)
        public List<Country> Sort(IEnumerable<Country> source, CountrySortField field, bool ascending)
        {
            StringComparer comparer = StringComparer.CurrentCultureIgnoreCase;
            IEnumerable<Country> sorted;

            switch (field)
            {
                case CountrySortField.Capital:
                    sorted = ascending ? source.OrderBy(c => c.Capital, comparer) : source.OrderByDescending(c => c.Capital, comparer);
                    break;
                case CountrySortField.Area:
                    sorted = ascending ? source.OrderBy(c => c.Area) : source.OrderByDescending(c => c.Area);
                    break;
                case CountrySortField.Population:
                    sorted = ascending ? source.OrderBy(c => c.Population) : source.OrderByDescending(c => c.Population);
                    break;
                case CountrySortField.Nationality:
                    sorted = ascending ? source.OrderBy(c => c.Nationality, comparer) : source.OrderByDescending(c => c.Nationality, comparer);
                    break;
                default:
                    sorted = ascending ? source.OrderBy(c => c.Name, comparer) : source.OrderByDescending(c => c.Name, comparer);
                    break;
            }
            return sorted.ToList();
        }

        // Достаём из списка стран все значения нужного числового поля
        public double[] GetValues(IEnumerable<Country> source, NumericField field)
        {
            if (field == NumericField.Area)
            {
                return source.Select(c => c.Area).ToArray();
            }
            return source.Select(c => (double)c.Population).ToArray();
        }

        // Считаем статистику (кол-во, сумма, среднее, минимум, максимум)
        public CountryStatistics CalculateStatistics(IEnumerable<Country> source, NumericField field)
        {
            double[] values = GetValues(source, field);
            CountryStatistics statistics = new CountryStatistics();
            // Если список пустой - возвращаем нули
            if (values.Length == 0)
            {
                return statistics;
            }
            statistics.Count = values.Length;
            statistics.Sum = values.Sum();
            statistics.Average = statistics.Sum / values.Length;
            statistics.Min = values.Min();
            statistics.Max = values.Max();
            return statistics;
        }

        // Строим гистограмму: разбиваем диапазон значений на binsCount интервалов
        public List<HistogramBin> BuildHistogram(IEnumerable<double> values, int binsCount)
        {
            double[] data = values.ToArray();
            List<HistogramBin> bins = new List<HistogramBin>();
            if (data.Length == 0 || binsCount < 1)
            {
                return bins;
            }

            double min = data.Min();
            double max = data.Max();

            // Если все значения одинаковые, получается один столбик
            if (min == max)
            {
                bins.Add(new HistogramBin { From = min, To = max, Count = data.Length });
                return bins;
            }

            // Ширина одного интервала
            double width = (max - min) / binsCount;
            for (int i = 0; i < binsCount; i++)
            {
                bins.Add(new HistogramBin { From = min + i * width, To = min + (i + 1) * width, Count = 0 });
            }
            // Раскладываем значения по интервалам
            foreach (double value in data)
            {
                int index = (int)((value - min) / width);
                if (index >= binsCount)
                {
                    index = binsCount - 1; // максимальное значение кладём в последний столбик
                }
                bins[index].Count++;
            }
            return bins;
        }

        // Содержится ли текст в строке (без учёта регистра)
        private static bool Contains(string source, string text)
        {
            return source.Contains(text, StringComparison.CurrentCultureIgnoreCase);
        }

        // Экранируем поле для CSV: если внутри есть разделитель, кавычки или перенос строки - берём в кавычки
        private static string Escape(string value)
        {
            if (value.IndexOfAny(new[] { Separator, '"', '\r', '\n' }) >= 0)
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        // Число из строки: убираем пробелы, запятую меняем на точку
        private static bool TryParseDouble(string text, out double value)
        {
            string prepared = text.Trim().Replace(" ", "").Replace("\u00A0", "").Replace(',', '.');
            return double.TryParse(prepared, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        // "Да"/"Нет" (а также true/false, 1/0) переводим в bool
        private static bool TryParseBool(string text, out bool value)
        {
            string prepared = text.Trim().ToLowerInvariant();
            if (prepared == "да" || prepared == "true" || prepared == "1")
            {
                value = true;
                return true;
            }
            if (prepared == "нет" || prepared == "false" || prepared == "0")
            {
                value = false;
                return true;
            }
            value = false;
            return false;
        }

        // Самый ответственный момент - ручной разбор CSV.
        // Он умеет обрабатывать поля в кавычках, удвоенные кавычки внутри них и переносы строк.
        private static List<List<string>> ReadRows(string text)
        {
            List<List<string>> rows = new List<List<string>>();
            List<string> row = new List<string>();
            StringBuilder field = new StringBuilder();
            bool inQuotes = false;

            // Убираем BOM в начале файла, если он есть
            if (text.Length > 0 && text[0] == '\uFEFF')
            {
                text = text.Substring(1);
            }

            for (int i = 0; i < text.Length; i++)
            {
                char symbol = text[i];

                if (inQuotes)
                {
                    // Внутри кавычек: две кавычки подряд - это одна обычная кавычка
                    if (symbol == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(symbol);
                    }
                }
                else if (symbol == '"')
                {
                    // Начало поля в кавычках
                    inQuotes = true;
                }
                else if (symbol == Separator)
                {
                    // Конец очередного поля
                    row.Add(field.ToString());
                    field.Clear();
                }
                else if (symbol == '\r')
                {
                    // \r просто пропускаем, строки разделяются по \n
                    continue;
                }
                else if (symbol == '\n')
                {
                    // Конец строки
                    row.Add(field.ToString());
                    field.Clear();
                    rows.Add(row);
                    row = new List<string>();
                }
                else
                {
                    field.Append(symbol);
                }
            }

            // Если последняя строка не закончилась переводом строки - добавляем её вручную
            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row);
            }
            return rows;
        }
    }
}
