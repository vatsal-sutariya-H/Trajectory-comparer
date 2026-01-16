using System.Collections.Generic;
using System.Linq;

namespace TrajectoryComparison;

public class Trajectory
{
    public List<TrajectoryPoint> Points { get; set; } = new List<TrajectoryPoint>();

    public int JointCount
    {
        get
        {
            if (Points.Count <= 0)
            {
                return 0;
            }

            return Points[0].Joints.Length;
        }
    }

    public string Name { get; set; } = string.Empty;

    public Trajectory(string name)
    {
        Name = name;
    }

    public double GetDuration()
    {
        if (Points.Count == 0)
        {
            return 0.0;
        }

        List<TrajectoryPoint> points = Points;
        return points[points.Count - 1].Time - Points[0].Time;
    }

    public double[] GetJointValues(int jointIndex)
    {
        return Points.Select((TrajectoryPoint p) => p.Joints[jointIndex]).ToArray();
    }

    public double[] GetTimeValues()
    {
        return Points.Select((TrajectoryPoint p) => p.Time).ToArray();
    }
}
