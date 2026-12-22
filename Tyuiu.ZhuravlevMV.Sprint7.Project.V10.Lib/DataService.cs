using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Tyuiu.ZhuravlevMV.Sprint7.Project.V10.Lib
{
    public class DataService
    {
        public string[,] LoadFromCsv(string path)
        {
            string[] lines = File.ReadAllLines(path).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
            if (lines.Length == 0) return new string[0, 0];
            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;
            string[,] matrix = new string[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(';');
                for (int j = 0; j < cols; j++) matrix[i, j] = j < parts.Length ? parts[j].Trim() : "";
            }
            return matrix;
        }

        public void SaveToCsv(string path, string[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            List<string> lines = new List<string>();
            for (int i = 0; i < rows; i++)
            {
                string[] rowItems = new string[cols];
                for (int j = 0; j < cols; j++) rowItems[j] = matrix[i, j] ?? "";
                lines.Add(string.Join(";", rowItems));
            }
            File.WriteAllLines(path, lines);
        }

        public int GetOrdersCount(double[] costs) => costs.Length;
        public double GetTotalSum(double[] costs) => Math.Round(costs.Sum(), 2);
        public double GetAverageCost(double[] costs) => costs.Length == 0 ? 0 : Math.Round(costs.Average(), 2);
        public double GetMinCost(double[] costs) => costs.Length == 0 ? 0 : Math.Round(costs.Min(), 2);
        public double GetMaxCost(double[] costs) => costs.Length == 0 ? 0 : Math.Round(costs.Max(), 2);
        public double CalculateOrderCost(double price, int quantity) => Math.Round(price * quantity, 2);
    }
}
