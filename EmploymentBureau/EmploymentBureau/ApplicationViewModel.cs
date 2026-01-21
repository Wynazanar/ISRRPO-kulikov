using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace EmploymentBureau
{
    public class ApplicationViewModel
    {
        public ObservableCollection<Jobs> Jobs { get; set; }

        private List<Jobs> allJobs;

        public ApplicationViewModel()
        {
            allJobs = new List<Jobs>
            {
                (new Jobs() { organization = "Kone Oyj", place = 4.1f, vacancy = "Монтажник лифтов", qualification = "Слесарь-механик", experience = 3.0f, salary = 3800.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Nokia", place = 5.2f, vacancy = "Инженер по тестированию 5G", qualification = "Инженер связи", experience = 4.5f, salary = 5400.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "S-Group", place = 3.0f, vacancy = "Продавец-консультант", qualification = "Среднее образование", experience = 0.5f, salary = 2500.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "UKKO.fi", place = 0.0f, vacancy = "Фриланс-копирайтер", qualification = "Хороший русский + финский", experience = 1.5f, salary = 3200.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "Wolt", place = 1.0f, vacancy = "Курьер на электросамокате", qualification = "Смартфон и права АМ", experience = 0.0f, salary = 2000.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "Finnair", place = 17.0f, vacancy = "Бортпроводник", qualification = "Английский + обучение", experience = 1.0f, salary = 3400.0f, socialInsurance = true, vacationDuration = 38 }),
                (new Jobs() { organization = "ABB", place = 8.5f, vacancy = "Инженер по автоматизации", qualification = "Автоматизация производства", experience = 5.0f, salary = 4900.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Eezy", place = 0.0f, vacancy = "Фотограф на мероприятия", qualification = "Портфолио", experience = 2.0f, salary = 3500.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "Pihlajalinna", place = 2.8f, vacancy = "Медсестра общей практики", qualification = "Сестринское дело", experience = 2.5f, salary = 3300.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "VR", place = 2.5f, vacancy = "Кондуктор поезда", qualification = "Обучение от компании", experience = 0.0f, salary = 3200.0f, socialInsurance = true, vacationDuration = 35 }),
                (new Jobs() { organization = "Bolt", place = 1.3f, vacancy = "Водитель такси (свой автомобиль)", qualification = "Права категории B", experience = 1.0f, salary = 2400.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "Terveystalo", place = 3.4f, vacancy = "Врач-терапевт", qualification = "Высшее медицинское", experience = 4.0f, salary = 7200.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Lidl", place = 6.0f, vacancy = "Работник магазина (утро)", qualification = "Без специального образования", experience = 0.0f, salary = 2600.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Supercell", place = 2.0f, vacancy = "Game Developer (Unity)", qualification = "C# / Unity", experience = 3.5f, salary = 5800.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Posti", place = 5.5f, vacancy = "Сортировщик посылок", qualification = "Без опыта", experience = 0.0f, salary = 2550.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Fortum", place = 7.0f, vacancy = "Инженер-энергетик", qualification = "Энергетика", experience = 6.0f, salary = 5300.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "HUS", place = 3.6f, vacancy = "Медицинская сестра операционная", qualification = "Операционная сестра", experience = 3.0f, salary = 3600.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Stockmann", place = 1.1f, vacancy = "Продавец косметики", qualification = "Среднее", experience = 1.0f, salary = 2700.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Valio", place = 10.0f, vacancy = "Оператор сырного производства", qualification = "Пищевое производство", experience = 2.0f, salary = 3100.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Reaktor", place = 2.2f, vacancy = "Frontend-разработчик React", qualification = "React / TypeScript", experience = 4.0f, salary = 5700.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Kesko", place = 4.7f, vacancy = "Водитель погрузчика", qualification = "Удостоверение погрузчика", experience = 1.5f, salary = 3000.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Mehiläinen", place = 3.2f, vacancy = "Стоматолог-терапевт", qualification = "Стоматология", experience = 3.5f, salary = 7800.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Tokmanni", place = 5.8f, vacancy = "Кассир / выкладка", qualification = "Без образования", experience = 0.0f, salary = 2450.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "YIT", place = 5.1f, vacancy = "Прораб на стройке", qualification = "Строительство", experience = 5.0f, salary = 4800.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Fazer", place = 6.3f, vacancy = "Пекарь на производство", qualification = "Повар-кондитер", experience = 2.0f, salary = 2900.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "DNA", place = 2.9f, vacancy = "Специалист колл-центра", qualification = "Русский + финский", experience = 1.0f, salary = 2900.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Gigster", place = 0.0f, vacancy = "PHP-разработчик (проекты)", qualification = "PHP / Laravel", experience = 3.0f, salary = 4600.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "Nordea", place = 1.7f, vacancy = "Специалист по работе с клиентами", qualification = "Банковское дело", experience = 2.5f, salary = 4200.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Hartwall", place = 7.8f, vacancy = "Оператор линии розлива", qualification = "Среднее", experience = 1.0f, salary = 2800.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Siili Solutions", place = 1.8f, vacancy = "DevOps-инженер", qualification = "AWS / Kubernetes", experience = 5.5f, salary = 6500.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "OP Ryhmä", place = 2.4f, vacancy = "Кредитный аналитик", qualification = "Финансы", experience = 4.0f, salary = 5000.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Barona", place = 4.5f, vacancy = "Работник на упаковке (временная)", qualification = "Без опыта", experience = 0.0f, salary = 2550.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Kemira", place = 11.0f, vacancy = "Лаборант-химик", qualification = "Химия", experience = 3.0f, salary = 3800.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Scandic", place = 1.9f, vacancy = "Горничная в отеле", qualification = "Без специального", experience = 0.5f, salary = 2500.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Upwork", place = 0.0f, vacancy = "Переводчик технических текстов", qualification = "Технический английский", experience = 2.5f, salary = 4100.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "Planmeca", place = 8.2f, vacancy = "Инженер-программист медтехники", qualification = "C++ / embedded", experience = 4.5f, salary = 5900.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Studentwork", place = 2.6f, vacancy = "Ассистент в офисе (студент)", qualification = "Студент", experience = 0.5f, salary = 2300.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Atria", place = 32.0f, vacancy = "Работник мясопереработки", qualification = "Без специального", experience = 1.0f, salary = 2950.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Vaisala", place = 9.5f, vacancy = "Инженер по метеоприборам", qualification = "Приборостроение", experience = 4.0f, salary = 4800.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Tori.fi", place = 4.0f, vacancy = "Няня на неполный день", qualification = "Опыт с детьми", experience = 2.0f, salary = 1900.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "McDonald's", place = 3.1f, vacancy = "Работник кухни (вечер)", qualification = "Без опыта", experience = 0.0f, salary = 2450.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Destia", place = 7.5f, vacancy = "Дорожный рабочий", qualification = "Строительство", experience = 1.5f, salary = 3100.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Fiverr", place = 0.0f, vacancy = "Монтаж видео (короткие ролики)", qualification = "Premiere Pro", experience = 2.0f, salary = 3700.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "ISS", place = 5.7f, vacancy = "Уборщик офисов", qualification = "Без образования", experience = 0.0f, salary = 2400.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "K-Rauta", place = 6.2f, vacancy = "Продавец строительных товаров", qualification = "Среднее", experience = 1.0f, salary = 2750.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Wärtsilä", place = 6.8f, vacancy = "Конструктор судовых систем", qualification = "Судостроение", experience = 5.0f, salary = 5200.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Alepa", place = 1.4f, vacancy = "Продавец в маленьком магазине", qualification = "Без специального", experience = 0.5f, salary = 2480.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Unity Technologies", place = 2.7f, vacancy = "Technical Artist", qualification = "3D / шейдеры", experience = 3.5f, salary = 5600.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Motonet", place = 5.9f, vacancy = "Продавец автотоваров", qualification = "Среднее", experience = 0.5f, salary = 2600.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Elisa", place = 2.3f, vacancy = "Специалист по продажам в салоне", qualification = "Продажи", experience = 1.5f, salary = 3100.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "StaffPoint", place = 4.8f, vacancy = "Работник на складе (3 мес.)", qualification = "Без опыта", experience = 0.0f, salary = 2650.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Neste", place = 5.6f, vacancy = "Оператор НПЗ", qualification = "Процессный оператор", experience = 3.0f, salary = 4200.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Airbnb", place = 3.0f, vacancy = "Уборка апартаментов", qualification = "Уборка", experience = 0.5f, salary = 2100.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "Verohallinto", place = 1.2f, vacancy = "Налоговый консультант", qualification = "Налоги / бухгалтерия", experience = 3.0f, salary = 4100.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Gig economy", place = 1.0f, vacancy = "Сборщик мебели (разовые заказы)", qualification = "Сборка мебели", experience = 1.0f, salary = 2300.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "City of Helsinki", place = 1.5f, vacancy = "Помощник воспитателя в садике", qualification = "Раннее детство", experience = 1.0f, salary = 3000.0f, socialInsurance = true, vacationDuration = 38 }),
                (new Jobs() { organization = "Rovio", place = 2.1f, vacancy = "Game Designer", qualification = "Геймдизайн", experience = 4.0f, salary = 5100.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Prisma", place = 4.3f, vacancy = "Сборщик онлайн-заказов", qualification = "Без специального", experience = 0.0f, salary = 2550.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Telia", place = 3.8f, vacancy = "Сетевой инженер", qualification = "Сети связи", experience = 4.5f, salary = 5000.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Private", place = 4.2f, vacancy = "Выгул собак (почасово)", qualification = "Любовь к животным", experience = 0.5f, salary = 1600.0f, socialInsurance = false, vacationDuration = 0 }),
                (new Jobs() { organization = "Scanfil", place = 20.0f, vacancy = "Сборщик электроники", qualification = "Электроника", experience = 2.0f, salary = 3300.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "H&M", place = 1.6f, vacancy = "Продавец одежды (сезон)", qualification = "Среднее", experience = 0.5f, salary = 2600.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "K-market", place = 3.9f, vacancy = "Продавец вечерней смены", qualification = "Без опыта", experience = 0.0f, salary = 2500.0f, socialInsurance = true, vacationDuration = 25 }),
                (new Jobs() { organization = "Patria", place = 13.5f, vacancy = "Слесарь-сборщик", qualification = "Механическая сборка", experience = 3.0f, salary = 3700.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Fiskars", place = 9.0f, vacancy = "Дизайнер продукции", qualification = "Промышленный дизайн", experience = 4.0f, salary = 4700.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Ramirent", place = 7.1f, vacancy = "Менеджер по аренде", qualification = "Продажи техники", experience = 2.5f, salary = 4000.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "WithSecure", place = 4.0f, vacancy = "Специалист по кибербезопасности", qualification = "Информационная безопасность", experience = 5.0f, salary = 5700.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Smartly.io", place = 2.5f, vacancy = "Менеджер рекламных кампаний", qualification = "Digital-реклама", experience = 3.0f, salary = 4600.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Nosto", place = 1.8f, vacancy = "Data Analyst e-commerce", qualification = "Аналитика данных", experience = 3.5f, salary = 4900.0f, socialInsurance = true, vacationDuration = 30 }),
                (new Jobs() { organization = "Swappie", place = 3.7f, vacancy = "Специалист по восстановлению телефонов", qualification = "Ремонт электроники", experience = 2.0f, salary = 3400.0f, socialInsurance = true, vacationDuration = 25 })
            };

            Jobs = new ObservableCollection<Jobs>(allJobs);
        }

        public void ApplyFilters(
            string vacancy,
            string qualification,
            string candidateExperienceText,
            string minSalaryText,
            string socialInsuranceText,
            string minVacationDaysText)
        {
            float? candidateExperience = TryParseFloat(candidateExperienceText);
            float? minSalary = TryParseFloat(minSalaryText);
            int? minVacationDays = TryParseInt(minVacationDaysText);
            bool? requireSocialInsurance = TryParseBool(socialInsuranceText);

            var filtered = allJobs.Where(j =>
                ContainsIgnoreCase(j.Vacancy, vacancy) &&
                ContainsIgnoreCase(j.Qualification, qualification) &&
                (!candidateExperience.HasValue || candidateExperience.Value >= j.Experience) &&
                (!minSalary.HasValue || j.Salary >= minSalary.Value) &&
                (!minVacationDays.HasValue || j.VacationDuration >= minVacationDays.Value) &&
                (!requireSocialInsurance.HasValue || j.SocialInsurance == requireSocialInsurance.Value)
            );

            Jobs.Clear();
            foreach (var job in filtered)
                Jobs.Add(job);
        }

        private static bool ContainsIgnoreCase(string haystack, string needle)
        {
            if (string.IsNullOrWhiteSpace(needle))
                return true;
            if (haystack == null)
                return false;
            return haystack.IndexOf(needle.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static float? TryParseFloat(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            text = text.Trim().Replace(',', '.');

            if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
                return value;

            return null;
        }

        private static int? TryParseInt(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            if (int.TryParse(text.Trim(), out var value))
                return value;

            return null;
        }

        private static bool? TryParseBool(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            text = text.Trim().ToLowerInvariant();

            if (text == "1" || text == "true" || text == "да" || text == "yes" || text == "y")
                return true;
            if (text == "0" || text == "false" || text == "нет" || text == "no" || text == "n")
                return false;

            return null;
        }
    }
}
