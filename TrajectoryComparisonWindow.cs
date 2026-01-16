using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.WinForms;

namespace TrajectoryComparison;

public class TrajectoryComparisonWindow : Form
{
    private TabControl tabControl;

    private FormsPlot overlayChart;

    private FormsPlot errorChart;

    private FormsPlot differenceChart;

    private FormsPlot velocityChart;

    private FormsPlot accelerationChart;

    private TextBox metricsTextBox;

    private ComparisonMetrics metrics;

    private static readonly Color[] DofColors = new Color[8]
    {
        Colors.Red,
        Colors.Blue,
        Colors.Green,
        Colors.Orange,
        Colors.Purple,
        Colors.Brown,
        Colors.Pink,
        Colors.Cyan
    };

    public TrajectoryComparisonWindow(Trajectory traj1, Trajectory traj2, ComparisonMetrics metrics)
    {
        this.metrics = metrics;
        Text = "Trajectory Comparison";
        base.Width = 1600;
        base.Height = 1000;
        base.WindowState = FormWindowState.Maximized;
        tabControl = new TabControl
        {
            Dock = DockStyle.Fill
        };
        base.Controls.Add(tabControl);
        InitializeCharts();
        PlotComparisons(traj1, traj2, metrics);
    }

    private void InitializeCharts()
    {
        TabPage tabPage = new TabPage("Overlay Comparison");
        overlayChart = new FormsPlot
        {
            Dock = DockStyle.Fill
        };
        tabPage.Controls.Add(overlayChart);
        tabControl.TabPages.Add(tabPage);
        TabPage tabPage2 = new TabPage("Absolute Error");
        errorChart = new FormsPlot
        {
            Dock = DockStyle.Fill
        };
        tabPage2.Controls.Add(errorChart);
        tabControl.TabPages.Add(tabPage2);
        TabPage tabPage3 = new TabPage("Difference (Traj1 - Traj2)");
        differenceChart = new FormsPlot
        {
            Dock = DockStyle.Fill
        };
        tabPage3.Controls.Add(differenceChart);
        tabControl.TabPages.Add(tabPage3);
        TabPage tabPage4 = new TabPage("Velocity Comparison");
        velocityChart = new FormsPlot
        {
            Dock = DockStyle.Fill
        };
        tabPage4.Controls.Add(velocityChart);
        tabControl.TabPages.Add(tabPage4);
        TabPage tabPage5 = new TabPage("Acceleration Comparison");
        accelerationChart = new FormsPlot
        {
            Dock = DockStyle.Fill
        };
        tabPage5.Controls.Add(accelerationChart);
        tabControl.TabPages.Add(tabPage5);
        TabPage tabPage6 = new TabPage("Metrics");
        metricsTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            Font = new System.Drawing.Font("Consolas", 10F),
            ScrollBars = ScrollBars.Vertical
        };
        tabPage6.Controls.Add(metricsTextBox);
        tabControl.TabPages.Add(tabPage6);
    }

    private void PlotComparisons(Trajectory traj1, Trajectory traj2, ComparisonMetrics metrics)
    {
        double[] commonTimeBase = GetCommonTimeBase(traj1, traj2);
        Trajectory traj3 = InterpolateToTimeBase(traj1, commonTimeBase);
        Trajectory traj4 = InterpolateToTimeBase(traj2, commonTimeBase);
        PlotOverlay(traj3, traj4);
        PlotError(traj3, traj4);
        PlotDifference(traj3, traj4);
        PlotVelocityComparison(traj1, traj2);
        PlotAccelerationComparison(traj1, traj2);
        DisplayMetrics(traj1, traj2);
    }

    private void PlotOverlay(Trajectory traj1, Trajectory traj2)
    {
        Plot plot = overlayChart.Plot;
        plot.Clear();
        for (int i = 0; i < traj1.JointCount; i++)
        {
            double[] timeValues = traj1.GetTimeValues();
            double[] jointValues = traj1.GetJointValues(i);
            Scatter scatter = plot.Add.Scatter(timeValues, jointValues);
            scatter.LegendText = $"{traj1.Name} Joint {i + 1}";
            scatter.Color = DofColors[i % DofColors.Length];
            scatter.LineStyle.Width = 2f;
            scatter.MarkerStyle.Size = 0f;
            double[] timeValues2 = traj2.GetTimeValues();
            double[] jointValues2 = traj2.GetJointValues(i);
            Scatter scatter2 = plot.Add.Scatter(timeValues2, jointValues2);
            scatter2.LegendText = $"{traj2.Name} Joint {i + 1}";
            scatter2.Color = DofColors[i % DofColors.Length];
            scatter2.LineStyle.Pattern = LinePattern.Dashed;
            scatter2.LineStyle.Width = 2f;
            scatter2.MarkerStyle.Size = 5f;
            scatter2.MarkerStyle.Shape = MarkerShape.FilledCircle;
        }

        plot.Title("Trajectory Overlay Comparison");
        plot.XLabel("Time (s)");
        plot.YLabel("Joint Position (rad)");
        plot.Legend.IsVisible = true;
        overlayChart.Refresh();
    }

    private void PlotError(Trajectory traj1, Trajectory traj2)
    {
        Plot plot = errorChart.Plot;
        plot.Clear();
        double[] timeValues = traj1.GetTimeValues();
        for (int i = 0; i < traj1.JointCount; i++)
        {
            double[] jointValues = traj1.GetJointValues(i);
            double[] jointValues2 = traj2.GetJointValues(i);
            double[] array = new double[Math.Min(jointValues.Length, jointValues2.Length)];
            double[] array2 = new double[array.Length];
            for (int j = 0; j < array.Length; j++)
            {
                array[j] = Math.Abs(jointValues[j] - jointValues2[j]);
                array2[j] = timeValues[j];
            }

            Scatter scatter = plot.Add.Scatter(array2, array);
            scatter.LegendText = $"Joint {i + 1} Error";
            scatter.Color = DofColors[i % DofColors.Length];
        }

        plot.Title("Absolute Error Over Time");
        plot.XLabel("Time (s)");
        plot.YLabel("Absolute Error (rad)");
        plot.Legend.IsVisible = true;
        errorChart.Refresh();
    }

    private void PlotDifference(Trajectory traj1, Trajectory traj2)
    {
        Plot plot = differenceChart.Plot;
        plot.Clear();
        double[] timeValues = traj1.GetTimeValues();
        for (int i = 0; i < traj1.JointCount; i++)
        {
            double[] jointValues = traj1.GetJointValues(i);
            double[] jointValues2 = traj2.GetJointValues(i);
            double[] array = new double[Math.Min(jointValues.Length, jointValues2.Length)];
            double[] array2 = new double[array.Length];
            for (int j = 0; j < array.Length; j++)
            {
                array[j] = jointValues[j] - jointValues2[j];
                array2[j] = timeValues[j];
            }

            Scatter scatter = plot.Add.Scatter(array2, array);
            scatter.LegendText = $"Joint {i + 1}";
            scatter.Color = DofColors[i % DofColors.Length];
        }

        plot.Title("Joint Difference (Traj1 - Traj2)");
        plot.XLabel("Time (s)");
        plot.YLabel("Difference (rad)");
        plot.Legend.IsVisible = true;
        differenceChart.Refresh();
    }

    private void PlotVelocityComparison(Trajectory traj1, Trajectory traj2)
    {
        Plot plot = velocityChart.Plot;
        plot.Clear();
        double[][] array = ComputeVelocities(traj1);
        double[][] array2 = ComputeVelocities(traj2);
        for (int i = 0; i < traj1.JointCount; i++)
        {
            double[] timeValues = traj1.GetTimeValues();
            double[] ys = array[i];
            Scatter scatter = plot.Add.Scatter(timeValues, ys);
            scatter.LegendText = $"{traj1.Name} Joint {i + 1}";
            scatter.Color = DofColors[i % DofColors.Length];
            scatter.LineStyle.Width = 2f;
            scatter.MarkerStyle.Size = 0f;
            double[] timeValues2 = traj2.GetTimeValues();
            double[] ys2 = array2[i];
            Scatter scatter2 = plot.Add.Scatter(timeValues2, ys2);
            scatter2.LegendText = $"{traj2.Name} Joint {i + 1}";
            scatter2.Color = DofColors[i % DofColors.Length];
            scatter2.LineStyle.Pattern = LinePattern.Dashed;
            scatter2.LineStyle.Width = 2f;
            scatter2.MarkerStyle.Size = 5f;
            scatter2.MarkerStyle.Shape = MarkerShape.FilledCircle;
        }

        plot.Title("Velocity Comparison");
        plot.XLabel("Time (s)");
        plot.YLabel("Joint Velocity (rad/s)");
        plot.Legend.IsVisible = true;
        velocityChart.Refresh();
    }

    private void PlotAccelerationComparison(Trajectory traj1, Trajectory traj2)
    {
        Plot plot = accelerationChart.Plot;
        plot.Clear();
        double[][] array = ComputeAccelerations(traj1);
        double[][] array2 = ComputeAccelerations(traj2);
        for (int i = 0; i < traj1.JointCount; i++)
        {
            double[] timeValues = traj1.GetTimeValues();
            double[] ys = array[i];
            Scatter scatter = plot.Add.Scatter(timeValues, ys);
            scatter.LegendText = $"{traj1.Name} Joint {i + 1}";
            scatter.Color = DofColors[i % DofColors.Length];
            scatter.LineStyle.Width = 2f;
            scatter.MarkerStyle.Size = 0f;
            double[] timeValues2 = traj2.GetTimeValues();
            double[] ys2 = array2[i];
            Scatter scatter2 = plot.Add.Scatter(timeValues2, ys2);
            scatter2.LegendText = $"{traj2.Name} Joint {i + 1}";
            scatter2.Color = DofColors[i % DofColors.Length];
            scatter2.LineStyle.Pattern = LinePattern.Dashed;
            scatter2.LineStyle.Width = 2f;
            scatter2.MarkerStyle.Size = 5f;
            scatter2.MarkerStyle.Shape = MarkerShape.FilledCircle;
        }

        plot.Title("Acceleration Comparison");
        plot.XLabel("Time (s)");
        plot.YLabel("Joint Acceleration (rad/s┬▓)");
        plot.Legend.IsVisible = true;
        accelerationChart.Refresh();
    }

    private double[][] ComputeVelocities(Trajectory trajectory)
    {
        double[][] array = new double[trajectory.JointCount][];
        double[] timeValues = trajectory.GetTimeValues();
        for (int i = 0; i < trajectory.JointCount; i++)
        {
            double[] jointValues = trajectory.GetJointValues(i);
            array[i] = ComputeSavitzkyGolayDerivative(jointValues, timeValues, 1, 5, 2);
        }

        return array;
    }

    private double[][] ComputeAccelerations(Trajectory trajectory)
    {
        double[][] array = new double[trajectory.JointCount][];
        double[] timeValues = trajectory.GetTimeValues();
        for (int i = 0; i < trajectory.JointCount; i++)
        {
            double[] jointValues = trajectory.GetJointValues(i);
            array[i] = ComputeSavitzkyGolayDerivative(jointValues, timeValues, 2, 5, 2);
        }

        return array;
    }

    private double[] ComputeSavitzkyGolayDerivative(double[] positions, double[] times, int derivativeOrder, int windowSize, int polynomialOrder)
    {
        if (positions.Length == 0 || times.Length == 0 || positions.Length != times.Length)
        {
            return new double[positions.Length];
        }

        if (windowSize < 3)
        {
            windowSize = 3;
        }

        if (windowSize % 2 == 0)
        {
            windowSize++;
        }

        if (windowSize > positions.Length)
        {
            windowSize = ((positions.Length % 2 == 0) ? (positions.Length - 1) : positions.Length);
        }

        if (polynomialOrder >= windowSize)
        {
            polynomialOrder = windowSize - 1;
        }

        if (derivativeOrder > polynomialOrder)
        {
            derivativeOrder = polynomialOrder;
        }

        double[] array = new double[positions.Length];
        int num = windowSize / 2;
        double num2 = ComputeAverageTimeStep(times);
        for (int i = 0; i < positions.Length; i++)
        {
            int num3 = Math.Max(0, i - num);
            int num4 = Math.Min(positions.Length - 1, i + num) - num3 + 1;
            if (num4 < 3)
            {
                array[i] = 0.0;
                continue;
            }

            double[] array2 = new double[num4];
            double[] array3 = new double[num4];
            for (int j = 0; j < num4; j++)
            {
                int num5 = num3 + j;
                array3[j] = (times[num5] - times[i]) / num2;
                array2[j] = positions[num5];
            }

            double num6 = FitPolynomialAndEvaluateDerivative(array3, array2, polynomialOrder, derivativeOrder, 0.0);
            switch (derivativeOrder)
            {
                case 1:
                    array[i] = num6 / num2;
                    break;
                case 2:
                    array[i] = num6 / (num2 * num2);
                    break;
                default:
                    array[i] = num6 / Math.Pow(num2, derivativeOrder);
                    break;
            }
        }

        return array;
    }

    private double ComputeAverageTimeStep(double[] times)
    {
        if (times.Length < 2)
        {
            return 1.0;
        }

        double num = 0.0;
        int num2 = 0;
        for (int i = 1; i < times.Length; i++)
        {
            double num3 = times[i] - times[i - 1];
            if (num3 > 0.0)
            {
                num += num3;
                num2++;
            }
        }

        if (num2 <= 0)
        {
            return 1.0;
        }

        return num / (double)num2;
    }

    private double FitPolynomialAndEvaluateDerivative(double[] x, double[] y, int order, int derivativeOrder, double evalAt)
    {
        int num = x.Length;
        if (num <= order)
        {
            return 0.0;
        }

        double[,] array = new double[num, order + 1];
        for (int i = 0; i < num; i++)
        {
            for (int j = 0; j <= order; j++)
            {
                array[i, j] = Math.Pow(x[i], j);
            }
        }

        double[] array2 = SolveLeastSquares(array, y, num, order + 1);
        switch (derivativeOrder)
        {
            case 0:
                {
                    double num5 = 0.0;
                    for (int n = 0; n <= order; n++)
                    {
                        num5 += array2[n] * Math.Pow(evalAt, n);
                    }

                    return num5;
                }
            case 1:
                {
                    double num8 = 0.0;
                    for (int num9 = 1; num9 <= order; num9++)
                    {
                        num8 += (double)num9 * array2[num9] * Math.Pow(evalAt, num9 - 1);
                    }

                    return num8;
                }
            case 2:
                {
                    double num6 = 0.0;
                    for (int num7 = 2; num7 <= order; num7++)
                    {
                        num6 += (double)(num7 * (num7 - 1)) * array2[num7] * Math.Pow(evalAt, num7 - 2);
                    }

                    return num6;
                }
            default:
                {
                    double num2 = 0.0;
                    double num3 = 1.0;
                    for (int k = 1; k < derivativeOrder; k++)
                    {
                        num3 *= (double)k;
                    }

                    for (int l = derivativeOrder; l <= order; l++)
                    {
                        double num4 = 1.0;
                        for (int m = 0; m < derivativeOrder; m++)
                        {
                            num4 *= (double)(l - m);
                        }

                        num2 += num4 * array2[l] * Math.Pow(evalAt, l - derivativeOrder);
                    }

                    return num2;
                }
        }
    }

    private double[] ApplySavitzkyGolayFilter(double[] data, int windowSize, int polynomialOrder)
    {
        if (data.Length == 0)
        {
            return data;
        }

        if (windowSize < 3)
        {
            windowSize = 3;
        }

        if (windowSize % 2 == 0)
        {
            windowSize++;
        }

        if (windowSize > data.Length)
        {
            windowSize = ((data.Length % 2 == 0) ? (data.Length - 1) : data.Length);
        }

        if (polynomialOrder >= windowSize)
        {
            polynomialOrder = windowSize - 1;
        }

        double[] array = new double[data.Length];
        int num = windowSize / 2;
        for (int i = 0; i < data.Length; i++)
        {
            int num2 = Math.Max(0, i - num);
            int num3 = Math.Min(data.Length - 1, i + num) - num2 + 1;
            if (num3 < 3)
            {
                array[i] = data[i];
                continue;
            }

            double[] array2 = new double[num3];
            double[] array3 = new double[num3];
            for (int j = 0; j < num3; j++)
            {
                array3[j] = num2 + j - i;
                array2[j] = data[num2 + j];
            }

            array[i] = FitPolynomialAndEvaluate(array3, array2, polynomialOrder, 0.0);
        }

        return array;
    }

    private double FitPolynomialAndEvaluate(double[] x, double[] y, int order, double evalAt)
    {
        int num = x.Length;
        if (num <= order)
        {
            if (y.Length == 0)
            {
                return 0.0;
            }

            return y[0];
        }

        double[,] array = new double[num, order + 1];
        for (int i = 0; i < num; i++)
        {
            for (int j = 0; j <= order; j++)
            {
                array[i, j] = Math.Pow(x[i], j);
            }
        }

        double[] array2 = SolveLeastSquares(array, y, num, order + 1);
        double num2 = 0.0;
        for (int k = 0; k <= order; k++)
        {
            num2 += array2[k] * Math.Pow(evalAt, k);
        }

        return num2;
    }

    private double[] SolveLeastSquares(double[,] A, double[] b, int rows, int cols)
    {
        double[,] array = new double[cols, cols];
        double[] array2 = new double[cols];
        for (int i = 0; i < cols; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                double num = 0.0;
                for (int k = 0; k < rows; k++)
                {
                    num += A[k, i] * A[k, j];
                }

                array[i, j] = num;
            }

            double num2 = 0.0;
            for (int l = 0; l < rows; l++)
            {
                num2 += A[l, i] * b[l];
            }

            array2[i] = num2;
        }

        return SolveLinearSystem(array, array2, cols);
    }

    private double[] SolveLinearSystem(double[,] A, double[] b, int n)
    {
        double[] array = new double[n];
        for (int i = 0; i < n; i++)
        {
            array[i] = b[i];
        }

        for (int j = 0; j < n; j++)
        {
            int num = j;
            for (int k = j + 1; k < n; k++)
            {
                if (Math.Abs(A[k, j]) > Math.Abs(A[num, j]))
                {
                    num = k;
                }
            }

            for (int l = j; l < n; l++)
            {
                double num2 = A[num, l];
                A[num, l] = A[j, l];
                A[j, l] = num2;
            }

            double num3 = array[num];
            array[num] = array[j];
            array[j] = num3;
            for (int m = j + 1; m < n; m++)
            {
                if (!(Math.Abs(A[j, j]) < 1E-10))
                {
                    double num4 = A[m, j] / A[j, j];
                    for (int num5 = j; num5 < n; num5++)
                    {
                        A[m, num5] -= num4 * A[j, num5];
                    }

                    array[m] -= num4 * array[j];
                }
            }
        }

        for (int num6 = n - 1; num6 >= 0; num6--)
        {
            if (!(Math.Abs(A[num6, num6]) < 1E-10))
            {
                array[num6] /= A[num6, num6];
                for (int num7 = num6 - 1; num7 >= 0; num7--)
                {
                    array[num7] -= A[num7, num6] * array[num6];
                }
            }
        }

        return array;
    }

    private double[] GetCommonTimeBase(Trajectory traj1, Trajectory traj2)
    {
        double[] timeValues = traj1.GetTimeValues();
        double[] timeValues2 = traj2.GetTimeValues();
        HashSet<double> hashSet = new HashSet<double>(timeValues);
        double[] array = timeValues2;
        foreach (double item in array)
        {
            hashSet.Add(item);
        }

        return hashSet.OrderBy((double t) => t).ToArray();
    }

    private Trajectory InterpolateToTimeBase(Trajectory source, double[] timeBase)
    {
        Trajectory trajectory = new Trajectory(source.Name);
        foreach (double num in timeBase)
        {
            double[] array = new double[source.JointCount];
            for (int j = 0; j < source.JointCount; j++)
            {
                array[j] = InterpolateJoint(source, j, num);
            }

            trajectory.Points.Add(new TrajectoryPoint(num, array));
        }

        return trajectory;
    }

    private double InterpolateJoint(Trajectory trajectory, int jointIndex, double targetTime)
    {
        List<TrajectoryPoint> points = trajectory.Points;
        if (points.Count == 0)
        {
            return 0.0;
        }

        if (targetTime <= points[0].Time)
        {
            return points[0].Joints[jointIndex];
        }

        if (targetTime >= points[points.Count - 1].Time)
        {
            return points[points.Count - 1].Joints[jointIndex];
        }

        for (int i = 0; i < points.Count - 1; i++)
        {
            if (points[i].Time <= targetTime && targetTime <= points[i + 1].Time)
            {
                double time = points[i].Time;
                double time2 = points[i + 1].Time;
                double num = points[i].Joints[jointIndex];
                double num2 = points[i + 1].Joints[jointIndex];
                double num3 = (targetTime - time) / (time2 - time);
                return num + num3 * (num2 - num);
            }
        }

        return points[points.Count - 1].Joints[jointIndex];
    }

    private void DisplayMetrics(Trajectory traj1, Trajectory traj2)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine("=== Trajectory Comparison Metrics ===");
        sb.AppendLine();
        sb.AppendLine($"Time Offset: {metrics.TimeOffset:F6} seconds");
        sb.AppendLine($"Mean Absolute Error: {metrics.MeanAbsoluteError:F6} rad");
        sb.AppendLine($"Root Mean Squared Error: {metrics.RootMeanSquaredError:F6} rad");
        sb.AppendLine($"Max Error: {metrics.MaxError:F6} rad");
        sb.AppendLine();
        
        if (traj1.Points.Count > 0)
        {
            List<TrajectoryPoint> points = traj1.Points;
            double startTime = traj1.Points[0].Time;
            double endTime = points[points.Count - 1].Time;
            sb.AppendLine($"Comparison Time Range: {startTime:F6} to {endTime:F6} seconds");
            sb.AppendLine($"Duration: {(endTime - startTime):F6} seconds");
            sb.AppendLine();
        }

        sb.AppendLine("--- Per-Joint Metrics ---");
        sb.AppendLine();
        for (int i = 0; i < metrics.JointErrors.Count; i++)
        {
            if (metrics.JointErrors.ContainsKey(i))
            {
                sb.AppendLine($"Joint {i + 1}:");
                sb.AppendLine($"  Mean Error: {metrics.JointErrors[i]:F6} rad");
                if (metrics.JointRMSE.ContainsKey(i))
                {
                    sb.AppendLine($"  RMSE: {metrics.JointRMSE[i]:F6} rad");
                }
                if (metrics.JointMaxErrors.ContainsKey(i))
                {
                    sb.AppendLine($"  Max Error: {metrics.JointMaxErrors[i]:F6} rad");
                }
                sb.AppendLine();
            }
        }
        sb.AppendLine("=====================================");

        metricsTextBox.Text = sb.ToString();
    }
}
