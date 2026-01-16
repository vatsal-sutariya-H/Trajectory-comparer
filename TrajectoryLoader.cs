using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace TrajectoryComparison;

public class TrajectoryLoader
{
    public static Trajectory LoadFromCsv(string filePath)
    {
        Trajectory trajectory = new Trajectory(Path.GetFileNameWithoutExtension(filePath));
        string[] array = File.ReadAllLines(filePath);
        if (array.Length == 0)
        {
            throw new InvalidDataException("CSV file is empty");
        }

        bool flag = true;
        string[] array2 = array;
        foreach (string text in array2)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                continue;
            }

            if (flag && text.StartsWith("time", StringComparison.OrdinalIgnoreCase))
            {
                flag = false;
                continue;
            }

            flag = false;
            double[] array3 = (from v in text.Split(',')
                               select v.Trim() into v
                               where !string.IsNullOrEmpty(v)
                               select double.Parse(v, CultureInfo.InvariantCulture)).ToArray();
            if (array3.Length >= 2)
            {
                double time = array3[0];
                double[] joints = array3.Skip(1).ToArray();
                trajectory.Points.Add(new TrajectoryPoint(time, joints));
            }
        }

        return trajectory;
    }
}
