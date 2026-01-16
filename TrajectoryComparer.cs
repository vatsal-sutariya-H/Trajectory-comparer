using System;
using System.Collections.Generic;
using System.Linq;

namespace TrajectoryComparison;

public static class TrajectoryComparer
{
    public static void CompareTrajectories(string csvFile1, string csvFile2)
    {
        Trajectory trajectory = TrajectoryLoader.LoadFromCsv(csvFile1);
        Trajectory trajectory2 = TrajectoryLoader.LoadFromCsv(csvFile2);
        if (trajectory.JointCount != trajectory2.JointCount)
        {
            throw new ArgumentException($"Trajectories have different joint counts: {trajectory.JointCount} vs {trajectory2.JointCount}");
        }

        double num = FindBestTimeOffset(trajectory, trajectory2);
        Trajectory traj = ApplyTimeOffsetAndFilter(trajectory2, num);
        ComparisonMetrics comparisonMetrics = CalculateMetrics(trajectory, traj);
        comparisonMetrics.TimeOffset = num;
        PrintMetricsToConsole(comparisonMetrics, trajectory, traj);
        PrintMetricsToConsole(comparisonMetrics, trajectory, traj);
        new TrajectoryComparisonWindow(trajectory, traj, comparisonMetrics).Show();
    }

    private static void PrintMetricsToConsole(ComparisonMetrics metrics, Trajectory traj1, Trajectory traj2)
    {
        Console.WriteLine("\n=== Trajectory Comparison Metrics ===");
        Console.WriteLine($"Time Offset: {metrics.TimeOffset:F4} seconds");
        Console.WriteLine($"Mean Absolute Error: {metrics.MeanAbsoluteError:F6} rad");
        Console.WriteLine($"Root Mean Squared Error: {metrics.RootMeanSquaredError:F6} rad");
        Console.WriteLine($"Max Error: {metrics.MaxError:F6} rad");
        
        if (traj1.Points.Count > 0)
        {
            List<TrajectoryPoint> points = traj1.Points;
            double startTime = traj1.Points[0].Time;
            double endTime = points[points.Count - 1].Time;
            Console.WriteLine($"Comparison Time Range: {startTime:F4} to {endTime:F4} seconds");
        }

        Console.WriteLine("\n--- Per-Joint Metrics ---");
        for (int i = 0; i < metrics.JointErrors.Count; i++)
        {
            if (metrics.JointErrors.ContainsKey(i))
            {
                Console.WriteLine($"Joint {i + 1}:");
                Console.WriteLine($"  Mean Error: {metrics.JointErrors[i]:F6} rad");
                if (metrics.JointRMSE.ContainsKey(i))
                {
                    Console.WriteLine($"  RMSE: {metrics.JointRMSE[i]:F6} rad");
                }
                if (metrics.JointMaxErrors.ContainsKey(i))
                {
                    Console.WriteLine($"  Max Error: {metrics.JointMaxErrors[i]:F6} rad");
                }
            }
        }
        Console.WriteLine("=====================================\n");
    }

    private static double FindBestTimeOffset(Trajectory traj1, Trajectory traj2)
    {
        if (traj1.Points.Count == 0 || traj2.Points.Count == 0)
        {
            return 0.0;
        }

        List<TrajectoryPoint> points = traj1.Points;
        double num = points[points.Count - 1].Time - traj1.Points[0].Time;
        List<TrajectoryPoint> points2 = traj2.Points;
        double num2 = points2[points2.Count - 1].Time - traj2.Points[0].Time - num;
        double num3 = 0.0 - num;
        double result = 0.0;
        double num4 = double.MaxValue;
        double num5 = 0.1;
        for (double num6 = num3; num6 <= num2; num6 += num5)
        {
            Trajectory traj3 = ApplyTimeOffset(traj2, num6);
            double num7 = CalculateFullTrajectoryMSE(traj1, traj3);
            if (num7 < num4)
            {
                num4 = num7;
                result = num6;
            }
        }

        return result;
    }

    private static double CalculateFullTrajectoryMSE(Trajectory traj1, Trajectory traj2)
    {
        if (traj1.Points.Count == 0 || traj2.Points.Count == 0)
        {
            return double.MaxValue;
        }

        double time = traj1.Points[0].Time;
        List<TrajectoryPoint> points = traj1.Points;
        double time2 = points[points.Count - 1].Time;
        double time3 = traj2.Points[0].Time;
        List<TrajectoryPoint> points2 = traj2.Points;
        double time4 = points2[points2.Count - 1].Time;
        double num = Math.Max(time, time3);
        double num2 = Math.Min(time2, time4);
        if (num2 <= num)
        {
            return double.MaxValue;
        }

        int num3 = 500;
        double[] array = new double[num3];
        double num4 = (num2 - num) / (double)(num3 - 1);
        for (int i = 0; i < num3; i++)
        {
            array[i] = num + (double)i * num4;
        }

        double num5 = 0.0;
        int num6 = 0;
        for (int j = 0; j < traj1.JointCount; j++)
        {
            for (int k = 0; k < num3; k++)
            {
                double targetTime = array[k];
                double num7 = InterpolateJoint(traj1, j, targetTime);
                double num8 = InterpolateJoint(traj2, j, targetTime);
                double num9 = num7 - num8;
                num5 += num9 * num9;
                num6++;
            }
        }

        if (num6 <= 0)
        {
            return double.MaxValue;
        }

        return num5 / (double)num6;
    }

    private static double CalculateWindowMSE(Trajectory traj1, Trajectory traj2, double t1Start, double t1End, double t2Start, double t2End)
    {
        int num = 100;
        double[] array = new double[num];
        double num2 = (t1End - t1Start) / (double)(num - 1);
        double num3 = (t2End - t2Start) / (double)(num - 1);
        for (int i = 0; i < num; i++)
        {
            double num4 = t1Start + (double)i * num2;
            double num5 = t2Start + (double)i * num3;
            array[i] = (num4 + num5) / 2.0;
        }

        double num6 = 0.0;
        int num7 = 0;
        for (int j = 0; j < traj1.JointCount; j++)
        {
            for (int k = 0; k < num; k++)
            {
                double targetTime = t1Start + (double)k * num2;
                double targetTime2 = t2Start + (double)k * num3;
                double num8 = InterpolateJoint(traj1, j, targetTime);
                double num9 = InterpolateJoint(traj2, j, targetTime2);
                double num10 = num8 - num9;
                num6 += num10 * num10;
                num7++;
            }
        }

        if (num7 <= 0)
        {
            return double.MaxValue;
        }

        return num6 / (double)num7;
    }

    private static Trajectory ApplyTimeOffsetAndFilter(Trajectory trajectory, double offset)
    {
        Trajectory trajectory2 = new Trajectory(trajectory.Name);
        foreach (TrajectoryPoint point in trajectory.Points)
        {
            double num = point.Time + offset;
            if (num >= 0.0)
            {
                trajectory2.Points.Add(new TrajectoryPoint(num, point.Joints));
            }
        }

        return trajectory2;
    }

    private static double ComputeAlignmentError(Trajectory traj1, Trajectory traj2)
    {
        double[] commonTimeBase = GetCommonTimeBase(traj1, traj2);
        if (commonTimeBase.Length == 0)
        {
            return double.MaxValue;
        }

        Trajectory trajectory = InterpolateToTimeBase(traj1, commonTimeBase);
        Trajectory trajectory2 = InterpolateToTimeBase(traj2, commonTimeBase);
        double num = 0.0;
        int num2 = 0;
        for (int i = 0; i < traj1.JointCount; i++)
        {
            double[] jointValues = trajectory.GetJointValues(i);
            double[] jointValues2 = trajectory2.GetJointValues(i);
            for (int j = 0; j < jointValues.Length && j < jointValues2.Length; j++)
            {
                num += Math.Abs(jointValues[j] - jointValues2[j]);
                num2++;
            }
        }

        if (num2 <= 0)
        {
            return double.MaxValue;
        }

        return num / (double)num2;
    }

    private static Trajectory ApplyTimeOffset(Trajectory trajectory, double offset)
    {
        Trajectory trajectory2 = new Trajectory(trajectory.Name);
        foreach (TrajectoryPoint point in trajectory.Points)
        {
            trajectory2.Points.Add(new TrajectoryPoint(point.Time + offset, point.Joints));
        }

        return trajectory2;
    }

    private static ComparisonMetrics CalculateMetrics(Trajectory traj1, Trajectory traj2)
    {
        ComparisonMetrics comparisonMetrics = new ComparisonMetrics();
        double[] commonTimeBase = GetCommonTimeBase(traj1, traj2);
        Trajectory trajectory = InterpolateToTimeBase(traj1, commonTimeBase);
        Trajectory trajectory2 = InterpolateToTimeBase(traj2, commonTimeBase);
        List<double> list = new List<double>();
        comparisonMetrics.JointErrors = new Dictionary<int, double>();
        comparisonMetrics.JointRMSE = new Dictionary<int, double>();
        comparisonMetrics.JointMaxErrors = new Dictionary<int, double>();
        for (int i = 0; i < traj1.JointCount; i++)
        {
            List<double> list2 = new List<double>();
            double[] jointValues = trajectory.GetJointValues(i);
            double[] jointValues2 = trajectory2.GetJointValues(i);
            for (int j = 0; j < jointValues.Length && j < jointValues2.Length; j++)
            {
                double item = Math.Abs(jointValues[j] - jointValues2[j]);
                list2.Add(item);
                list.Add(item);
            }

            double value = ((list2.Count > 0) ? list2.Average() : 0.0);
            double value2 = ((list2.Count > 0) ? Math.Sqrt(list2.Average((double e) => e * e)) : 0.0);
            double value3 = ((list2.Count > 0) ? list2.Max() : 0.0);
            comparisonMetrics.JointErrors[i] = value;
            comparisonMetrics.JointRMSE[i] = value2;
            comparisonMetrics.JointMaxErrors[i] = value3;
        }

        comparisonMetrics.MeanAbsoluteError = ((list.Count > 0) ? list.Average() : 0.0);
        comparisonMetrics.RootMeanSquaredError = ((list.Count > 0) ? Math.Sqrt(list.Average((double e) => e * e)) : 0.0);
        comparisonMetrics.MaxError = ((list.Count > 0) ? list.Max() : 0.0);
        return comparisonMetrics;
    }

    private static double[] GetCommonTimeBase(Trajectory traj1, Trajectory traj2)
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

    private static Trajectory InterpolateToTimeBase(Trajectory source, double[] timeBase)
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

    private static double InterpolateJoint(Trajectory trajectory, int jointIndex, double targetTime)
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
}
