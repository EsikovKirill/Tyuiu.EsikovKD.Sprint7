namespace Tyuiu.EsikovKD.Sprint7.Project.V13.Lib
{
    // Класс одной страны (одна строка в таблице и в CSV-файле)
    public class Country
    {
        public string Name { get; set; } = "";          // название страны
        public string Capital { get; set; } = "";       // столица
        public double Area { get; set; }                // площадь территории, км²
        public bool IsDeveloped { get; set; }           // true - развитая страна, false - развивающаяся
        public long Population { get; set; }            // население, человек
        public string Nationality { get; set; } = "";   // преобладающая национальность
        public string Note { get; set; } = "";          // примечание

        // Создаёт точную копию страны (нужна при редактировании)
        public Country Clone()
        {
            return new Country
            {
                Name = Name,
                Capital = Capital,
                Area = Area,
                IsDeveloped = IsDeveloped,
                Population = Population,
                Nationality = Nationality,
                Note = Note
            };
        }

        // Копирует все поля из другой страны в эту
        public void CopyFrom(Country other)
        {
            Name = other.Name;
            Capital = other.Capital;
            Area = other.Area;
            IsDeveloped = other.IsDeveloped;
            Population = other.Population;
            Nationality = other.Nationality;
            Note = other.Note;
        }
    }

    // По каким полям можно сортировать таблицу
    public enum CountrySortField
    {
        Name,
        Capital,
        Area,
        Population,
        Nationality
    }

    // Какое числовое поле считаем (площадь или население)
    public enum NumericField
    {
        Area,
        Population
    }

    // Результаты статистики по выбранному полю
    public class CountryStatistics
    {
        public int Count { get; set; }      // количество стран
        public double Sum { get; set; }     // сумма значений
        public double Average { get; set; } // среднее значение
        public double Min { get; set; }     // минимум
        public double Max { get; set; }     // максимум
    }

    // Один столбик гистограммы (интервал значений и сколько стран в него попало)
    public class HistogramBin
    {
        public double From { get; set; }    // начало интервала
        public double To { get; set; }      // конец интервала
        public int Count { get; set; }      // сколько значений попало в интервал
    }
}
