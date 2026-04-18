//using System.Numerics;
using SM_Lab5.utils;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms.DataVisualization.Charting;

namespace SM_Lab5
{
    public partial class Lab5 : Form
    {

        double[] slauSolution = [1.0/11.0, 5.0/22.0, 5.0/22.0, 5.0/11.0];
        List<KeyValuePair<double, Vector>> rungeKuttaRes;
        public Lab5()
        {
            InitializeComponent();

            startDistribTable.AllowUserToAddRows = false;

            startDistribTable.ColumnCount = 4;
            startDistribTable.RowCount = 1;
            startDistribTable.RowHeadersVisible = false;

            for (int i = 0; i < startDistribTable.ColumnCount; ++i)
            {
                startDistribTable.Columns[i].Width = 120;
                startDistribTable.Columns[i].HeaderText = $"p_{i + 1}(0)";
            }

            resultsTable.AllowUserToAddRows = false;
            resultsTable.RowHeadersVisible = false;
            resultsTable.ColumnCount = 5;
            resultsTable.Columns[0].Width = 120;
            resultsTable.Columns[0].HeaderText = "t";
            for (int i = 1; i < resultsTable.ColumnCount; ++i)
            {
                resultsTable.Columns[i].Width = 120;
                resultsTable.Columns[i].HeaderText = $"p_{i}(t)";
            }

            resCompTable.AllowUserToAddRows = false;
            resCompTable.ColumnCount = 4;
            resCompTable.Columns[0].Width = 120;
            resCompTable.Columns[0].HeaderText = "№";

            resCompTable.Columns[1].Width = 120;
            resCompTable.Columns[1].HeaderText = "СЛАУ";

            resCompTable.Columns[2].Width = 120;
            resCompTable.Columns[2].HeaderText = "Колмогоров";

            resCompTable.Columns[3].Width = 120;
            resCompTable.Columns[3].HeaderText = "Погрешность";
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            startDistribTable.Rows[0].Cells[0].Value = 1;
            startDistribTable.Rows[0].Cells[1].Value = 0;
            startDistribTable.Rows[0].Cells[2].Value = 0;
            startDistribTable.Rows[0].Cells[3].Value = 0;
        }

        private void genButton_Click(object sender, EventArgs e)
        {
            var rnd = new Random();

            double sm = 0;
            double[] res = new double[startDistribTable.ColumnCount];
            for (int i = 0; i < startDistribTable.ColumnCount; ++i)
            {
                res[i] = rnd.NextDouble();
                sm += res[i];
            }

            for (int i = 0; i < startDistribTable.ColumnCount; ++i)
            {
                res[i] /= sm;
                startDistribTable.Rows[0].Cells[i].Value = sm;
            }

            for (int i = 0; i < startDistribTable.ColumnCount; ++i)
            {
                startDistribTable.Rows[0].Cells[i].Value = Math.Round(res[i], 4);
            }
        }

        private void solveButton_Click(object sender, EventArgs e)
        {
            double[] startDistrib = new double[startDistribTable.ColumnCount];

            double sum = 0;
            for (int i = 0; i < startDistribTable.ColumnCount; ++i) {
                double pRes;
                if (!double.TryParse(startDistribTable.Rows[0].Cells[i].Value.ToString(), out pRes)) {
                    MessageBox.Show("В таблицу начального распределения вероятностей введено не число!");
                    return;
                }

                startDistrib[i] = pRes;
                sum += pRes;
            }

            if (Math.Abs(sum - 1) > 1e-4) {
                MessageBox.Show("Сумма вероятностей должна быть равна 1!");
                return;
            }

            List<KeyValuePair<double, Vector>> res = new();

            Vector Y = new Vector(startDistrib);

            int iterCount = (int) iterCountNumeric.Value;
            double h = (double)hNumeric.Value;

            double tStart = 0;
            double currT = tStart;
            for (int i = 0; i < iterCount; ++i) {
                Vector K1 = Calc(currT, Y);

                Vector Y_test = Y + K1 * (h / 2);
                double t_mid = currT + h / 2;

                Vector K2 = Calc(t_mid, Y_test);

                Y_test = Y + K2 * (h / 2);
                Vector K3 = Calc(t_mid, Y_test);

                Y_test = Y + K3 * h;
                double t_end_step = currT + h;
                Vector K4 = Calc(t_mid, Y_test);

                res.Add(KeyValuePair.Create(currT, Y));

                Vector deltaY = (K1 + K2 * 2 + K3 * 2 + K4) * (h / 6);

                Y = Y + deltaY;
                currT = currT + h;
            }

            rungeKuttaRes = res;
            ShowData(res);
            FillResCompTable(slauSolution, rungeKuttaRes);
            ShowChart(rungeKuttaRes);
        }

        private Vector Calc(double currT, Vector V) {
            double p1 = V[0];
            double p2 = V[1];
            double p3 = V[2];
            double p4 = V[3];

            return new Vector(new List<double>() { 
                p4 - 5 * p1, 
                5 * p1 - 2 * p2 ,
                2 * p2 - 2 * p3,
                2 * p3 - p4
            }.ToArray());
        }

        private void ShowData(List<KeyValuePair<double, Vector>> res) {
            resultsTable.Rows.Clear();

            foreach (var item in res) {
                Vector v = item.Value;
                double t = item.Key;

                resultsTable.Rows.Add(
                    Math.Round(t, 3),
                    Math.Round(v[0], 3), 
                    Math.Round(v[1], 3), 
                    Math.Round(v[2], 3), 
                    Math.Round(v[3], 3)
                    );
            }
        }

        private void FillResCompTable(double[] slayRes, List<KeyValuePair<double, Vector>> rungeKuttaRes) {
            resCompTable.Rows.Clear();

            var lastRes = rungeKuttaRes.Last().Value;
            for (int i = 0; i < 4; ++i) {
                double errorRate = (Math.Abs(slayRes[i] - lastRes[i]) / slayRes[i]) * 100;

                resCompTable.Rows.Add(
                        i + 1,
                        slayRes[i],
                        lastRes[i],
                        errorRate < 1e-10 ? 0 : errorRate
                    );
            }
        }

        private void ShowChart(List<KeyValuePair<double, Vector>> data) {
            ClearChart(resChart);

            var chartArea = new ChartArea();
            resChart.ChartAreas.Add(chartArea);

            var x1 = new Series
            {
                Name = "x1",
                ChartType = SeriesChartType.Spline,
                BorderWidth = 2,
                Color = Color.Blue
            };

            var x2 = new Series
            {
                Name = "x2",
                ChartType = SeriesChartType.Spline,
                BorderWidth = 2,
                Color = Color.DarkRed
            };

            var x3 = new Series
            {
                Name = "x3",
                ChartType = SeriesChartType.Spline,
                BorderWidth = 2,
                Color = Color.Green
            };

            var x4 = new Series
            {
                Name = "x4",
                ChartType = SeriesChartType.Spline,
                BorderWidth = 2,
                Color = Color.Orange
            };

            FillSeries(x1, data, 0);
            FillSeries(x2, data, 1);
            FillSeries(x3, data, 2);
            FillSeries(x4, data, 3);

            resChart.Series.Add(x1);
            resChart.Series.Add(x2);
            resChart.Series.Add(x3);
            resChart.Series.Add(x4);

            chartArea.AxisX.Title = "x";
            chartArea.AxisY.Title = "y";

            var legend = new Legend();
            resChart.Legends.Add(legend);
        }

        private void ClearChart(Chart chart)
        {
            chart.ChartAreas.Clear();
            chart.Series.Clear();
            chart.Legends.Clear();
        }

        private void FillSeries(Series s1, List<KeyValuePair<double, Vector>> data, int ind) {
            foreach (var iter in data) {
                double x = iter.Key;
                double y = iter.Value[ind];

                s1.Points.AddXY(x, y);
            }
        }
    }
}
