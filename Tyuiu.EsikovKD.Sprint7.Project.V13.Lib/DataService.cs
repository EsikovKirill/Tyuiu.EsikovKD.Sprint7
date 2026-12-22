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
