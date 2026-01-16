using System;

namespace TrajectoryComparison;

public class TrajectoryPoint
{
    public double Time { get; set; }

    public double[] Joints { get; set; } = Array.Empty<double>();

    public TrajectoryPoint(double time, double[] joints)
    {
        Time = time;
        Joints = joints;
    }
}
