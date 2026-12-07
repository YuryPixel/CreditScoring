using System;
using System.IO;
using System.Text.Json;

namespace CreditScoring.Scoring
{
    /// <summary>
    /// Параметры скоринговой модели (глава 1.1.6 пояснительной записки).
    /// Загружаются из файла scoring_settings.json рядом с программой, поэтому
    /// изменение БПМ, порогов или ограничений не требует перекомпиляции.
    /// Если файла нет или он повреждён, используются значения по умолчанию.
    /// </summary>
    public class ScoringSettings
    {
        public const string FileName = "scoring_settings.json";

        /// <summary>Параметры, загруженные при запуске программы.</summary>
        public static ScoringSettings Current { get; } = Load();

        // Шкала баллов (формулы 1.5–1.7).
        public int BaseScore { get; set; } = 200;     // базовый балл B0
        public int ScoreAtOdds { get; set; } = 600;   // балл, соответствующий шансам Odds
        public double Odds { get; set; } = 50;        // шансы «хороший : плохой» при ScoreAtOdds
        public int Pdo { get; set; } = 50;            // прирост балла, удваивающий шансы

        // Пороги категорий риска (таблица 1.6).
        public int ApproveFrom { get; set; } = 560;
        public int ReworkFrom { get; set; } = 480;

        // Стоп-факторы (таблица 1.7).
        public decimal SubsistenceMinimum { get; set; } = 535.70m; // БПМ, руб.
        public decimal MaxPdn { get; set; } = 40;                  // предельный ПДН, %
        public int MinAge { get; set; } = 21;
        public int MaxAgeAtEnd { get; set; } = 70;
        public int MinExperienceMonths { get; set; } = 3;

        /// <summary>Прочитать параметры из файла; при ошибке вернуть значения по умолчанию.</summary>
        public static ScoringSettings Load()
        {
            string path = Path.Combine(AppContext.BaseDirectory, FileName);
            try
            {
                if (File.Exists(path))
                {
                    ScoringSettings? s = JsonSerializer.Deserialize<ScoringSettings>(File.ReadAllText(path));
                    if (s != null && s.IsValid()) return s;
                }
            }
            catch (Exception)
            {
                // Файл повреждён — работаем со значениями по умолчанию.
            }
            return new ScoringSettings();
        }

        /// <summary>Проверка, что параметры имеют смысл.</summary>
        private bool IsValid()
        {
            return Pdo > 0 && Odds > 0 && ApproveFrom > ReworkFrom
                && SubsistenceMinimum >= 0 && MaxPdn > 0 && MaxAgeAtEnd > MinAge;
        }
    }
}
