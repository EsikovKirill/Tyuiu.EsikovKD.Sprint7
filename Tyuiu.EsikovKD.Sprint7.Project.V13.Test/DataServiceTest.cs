using Microsoft.VisualStudio.TestTools.UnitTesting;

using Tyuiu.EsikovKD.Sprint7.Project.V13.Lib;

namespace Tyuiu.EsikovKD.Sprint7.Project.V13.Test
{
    // Тесты для DataService: проверяем, что вся логика работает правильно
    [TestClass]
    public class DataServiceTest
    {
        // Небольшой набор стран, который используем в тестах
        private static List<Country> CreateSample()
        {
            return new List<Country>
            {
                new Country { Name = "Россия", Capital = "Москва", Area = 17098246, IsDeveloped = false, Population = 146000000, Nationality = "русские", Note = "Самая большая страна" },
                new Country { Name = "Германия", Capital = "Берлин", Area = 357022, IsDeveloped = true, Population = 84000000, Nationality = "немцы", Note = "" },
                new Country { Name = "Норвегия", Capital = "Осло", Area = 385207, IsDeveloped = true, Population = 5500000, Nationality = "норвежцы", Note = "" },
                new Country { Name = "Индия", Capital = "Нью-Дели", Area = 3287263, IsDeveloped = false, Population = 1428000000, Nationality = "хиндустанцы", Note = "" }
            };
        }

        // Сохраняем список в CSV и сразу читаем обратно - данные должны совпасть
        // (в примечании специально есть точка с запятой и кавычки)
        [TestMethod]
        public void CheckCsvRoundTripValid()
        {
            DataService ds = new DataService();
            List<Country> source = CreateSample();
            source[0].Note = "Примечание; с \"кавычками\", запятой и точкой с запятой";

            string csv = ds.ToCsv(source);
            List<Country> result = ds.ParseCsv(csv);

            Assert.AreEqual(source.Count, result.Count);
            for (int i = 0; i < source.Count; i++)
            {
                Assert.AreEqual(source[i].Name, result[i].Name);
                Assert.AreEqual(source[i].Capital, result[i].Capital);
                Assert.AreEqual(source[i].Area, result[i].Area);
                Assert.AreEqual(source[i].IsDeveloped, result[i].IsDeveloped);
                Assert.AreEqual(source[i].Population, result[i].Population);
                Assert.AreEqual(source[i].Nationality, result[i].Nationality);
                Assert.AreEqual(source[i].Note, result[i].Note);
            }
        }

        // Проверяем сохранение в реальный файл и загрузку из него
        [TestMethod]
        public void CheckSaveAndLoadFileValid()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "countries_test_" + Guid.NewGuid().ToString("N") + ".csv");
            try
            {
                ds.SaveToCsv(path, CreateSample());
                List<Country> loaded = ds.LoadFromCsv(path);
                Assert.AreEqual(4, loaded.Count);
                Assert.AreEqual("Берлин", loaded[1].Capital);
            }
            finally
            {
                // Удаляем временный файл в любом случае
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        // Если площадь не число - парсер должен выбросить ошибку
        [TestMethod]
        public void CheckParseInvalidRowThrows()
        {
            DataService ds = new DataService();
            string csv = "Название;Столица;Площадь;Развитая;Население;Национальность;Примечание\nРоссия;Москва;abc;Нет;1;русские;\n";
            Assert.ThrowsException<InvalidDataException>(() => ds.ParseCsv(csv));
        }

        // Поиск должен находить страну по части столицы и не зависеть от регистра
        [TestMethod]
        public void CheckSearchValid()
        {
            DataService ds = new DataService();
            List<Country> result = ds.Search(CreateSample(), "берл");
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Германия", result[0].Name);
            // Пустой запрос - возвращаются все страны
            Assert.AreEqual(4, ds.Search(CreateSample(), "").Count);
        }

        // Фильтры по развитости и по минимальному населению
        [TestMethod]
        public void CheckFilterValid()
        {
            DataService ds = new DataService();
            Assert.AreEqual(2, ds.FilterByDeveloped(CreateSample(), true).Count);
            Assert.AreEqual(2, ds.FilterByDeveloped(CreateSample(), false).Count);
            Assert.AreEqual(4, ds.FilterByDeveloped(CreateSample(), null).Count);
            Assert.AreEqual(3, ds.FilterByMinPopulation(CreateSample(), 80000000).Count);
        }

        // Сортировка по площади, населению и названию
        [TestMethod]
        public void CheckSortValid()
        {
            DataService ds = new DataService();
            List<Country> byArea = ds.Sort(CreateSample(), CountrySortField.Area, true);
            Assert.AreEqual("Германия", byArea[0].Name);
            Assert.AreEqual("Россия", byArea[3].Name);

            List<Country> byPopulation = ds.Sort(CreateSample(), CountrySortField.Population, false);
            Assert.AreEqual("Индия", byPopulation[0].Name);

            List<Country> byName = ds.Sort(CreateSample(), CountrySortField.Name, true);
            Assert.AreEqual("Германия", byName[0].Name);
        }

        // Проверяем статистику по населению (сумма, среднее, минимум, максимум)
        [TestMethod]
        public void CheckStatisticsValid()
        {
            DataService ds = new DataService();
            CountryStatistics statistics = ds.CalculateStatistics(CreateSample(), NumericField.Population);
            Assert.AreEqual(4, statistics.Count);
            Assert.AreEqual(1663500000.0, statistics.Sum);
            Assert.AreEqual(415875000.0, statistics.Average);
            Assert.AreEqual(5500000.0, statistics.Min);
            Assert.AreEqual(1428000000.0, statistics.Max);
        }

        // Для пустого списка статистика должна быть нулевой
        [TestMethod]
        public void CheckStatisticsEmptyValid()
        {
            DataService ds = new DataService();
            CountryStatistics statistics = ds.CalculateStatistics(new List<Country>(), NumericField.Area);
            Assert.AreEqual(0, statistics.Count);
            Assert.AreEqual(0.0, statistics.Sum);
        }

        // Гистограмма: 10 чисел на 2 интервала - по 5 в каждом
        [TestMethod]
        public void CheckHistogramValid()
        {
            DataService ds = new DataService();
            List<HistogramBin> bins = ds.BuildHistogram(new double[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, 2);
            Assert.AreEqual(2, bins.Count);
            Assert.AreEqual(5, bins[0].Count);
            Assert.AreEqual(5, bins[1].Count);
            Assert.AreEqual(0, ds.BuildHistogram(new double[0], 5).Count);
            // Если все значения одинаковые - должен получиться один столбик
            Assert.AreEqual(1, ds.BuildHistogram(new double[] { 3, 3, 3 }, 5).Count);
        }

        // Валидация: корректная страна проходит, пустое название и нулевая площадь - нет
        [TestMethod]
        public void CheckValidateValid()
        {
            DataService ds = new DataService();
            Assert.IsNull(ds.Validate(CreateSample()[0]));
            Assert.IsNotNull(ds.Validate(new Country { Name = "", Capital = "X", Area = 1, Population = 1 }));
            Assert.IsNotNull(ds.Validate(new Country { Name = "X", Capital = "X", Area = 0, Population = 1 }));
        }
    }
}
