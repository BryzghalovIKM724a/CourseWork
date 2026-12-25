namespace CourseWork.Application.Services
{
    public class NoiseClassifier
    {
        public string GetCategory(double levelDb)
        {
            if (double.IsNaN(levelDb) || levelDb < 0 || levelDb > 140)
            {
                throw new ArgumentException("Некоректний рівень шуму");
            }

            if (levelDb < 40)
            {
                return "Тихо";
            }

            if (levelDb < 70)
            {
                return "Помірно";
            }

            if (levelDb < 85)
            {
                return "Голосно";
            }

            return "Шкідливо";
        }
    }
}