namespace FitLog.Application.Services;

/// <summary>
/// Çok Kriterli Karar Verme (Multi-Criteria Decision Making) yaklaşımıyla, AHP
/// (Analytic Hierarchy Process) ile ağırlıklandırılmış ve TOPSIS (Technique for
/// Order Preference by Similarity to Ideal Solution) ile sıralanan "Haftalık
/// Gelişim ve İstikrar Skoru" hesaplayıcısıdır.
/// </summary>
public static class DevelopmentScoreCalculator
{
    private static readonly double[] Weights = { 0.346, 0.346, 0.130, 0.059, 0.120 };
    private const int CriteriaCount = 5;

    public class CriteriaInput
    {
        public string UserId { get; set; } = string.Empty;
        public double TotalDistanceKm { get; set; }
        public int ActiveDayCount { get; set; }
        public double PaceImprovement { get; set; }
        public double ElevationGainMeters { get; set; }
        public int SportVarietyCount { get; set; }
    }

    public class ScoreResult
    {
        public string UserId { get; set; } = string.Empty;
        public double ClosenessCoefficient { get; set; }
    }

    public static List<ScoreResult> Calculate(List<CriteriaInput> inputs)
    {
        if (inputs == null || inputs.Count == 0)
            return new List<ScoreResult>();

        int n = inputs.Count;

        if (n == 1)
        {
            return new List<ScoreResult>
            {
                new ScoreResult { UserId = inputs[0].UserId, ClosenessCoefficient = 1.0 }
            };
        }

        var matrix = BuildDecisionMatrix(inputs, n);
        var normalized = VectorNormalize(matrix, n);

        var weighted = new double[n, CriteriaCount];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < CriteriaCount; j++)
                weighted[i, j] = normalized[i, j] * Weights[j];

        var idealBest = new double[CriteriaCount];
        var idealWorst = new double[CriteriaCount];
        for (int j = 0; j < CriteriaCount; j++)
        {
            double colMax = double.MinValue, colMin = double.MaxValue;
            for (int i = 0; i < n; i++)
            {
                if (weighted[i, j] > colMax) colMax = weighted[i, j];
                if (weighted[i, j] < colMin) colMin = weighted[i, j];
            }
            idealBest[j] = colMax;
            idealWorst[j] = colMin;
        }

        var results = new List<ScoreResult>();
        for (int i = 0; i < n; i++)
        {
            double distBest = 0, distWorst = 0;
            for (int j = 0; j < CriteriaCount; j++)
            {
                distBest += Math.Pow(weighted[i, j] - idealBest[j], 2);
                distWorst += Math.Pow(weighted[i, j] - idealWorst[j], 2);
            }
            distBest = Math.Sqrt(distBest);
            distWorst = Math.Sqrt(distWorst);

            double denominator = distBest + distWorst;
            double closeness = denominator == 0 ? 0 : distWorst / denominator;

            results.Add(new ScoreResult
            {
                UserId = inputs[i].UserId,
                ClosenessCoefficient = Math.Round(closeness, 4)
            });
        }

        return results;
    }

    private static double[,] BuildDecisionMatrix(List<CriteriaInput> inputs, int n)
    {
        var matrix = new double[n, CriteriaCount];
        for (int i = 0; i < n; i++)
        {
            matrix[i, 0] = inputs[i].TotalDistanceKm;
            matrix[i, 1] = inputs[i].ActiveDayCount;
            matrix[i, 2] = inputs[i].PaceImprovement;
            matrix[i, 3] = inputs[i].ElevationGainMeters;
            matrix[i, 4] = inputs[i].SportVarietyCount;
        }
        return matrix;
    }

    private static double[,] VectorNormalize(double[,] matrix, int n)
    {
        var norms = new double[CriteriaCount];
        for (int j = 0; j < CriteriaCount; j++)
        {
            double sumSquares = 0;
            for (int i = 0; i < n; i++)
                sumSquares += matrix[i, j] * matrix[i, j];
            norms[j] = Math.Sqrt(sumSquares);
        }

        var normalized = new double[n, CriteriaCount];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < CriteriaCount; j++)
                normalized[i, j] = norms[j] == 0 ? 0 : matrix[i, j] / norms[j];

        return normalized;
    }
}