using System.Collections.Generic;

namespace TrajectoryComparison;

public class ComparisonMetrics
{
    public double MeanAbsoluteError { get; set; }

    public double RootMeanSquaredError { get; set; }

    public double MaxError { get; set; }

    public double TimeOffset { get; set; }

    public Dictionary<int, double> JointErrors { get; set; } = new Dictionary<int, double>();

    public Dictionary<int, double> JointRMSE { get; set; } = new Dictionary<int, double>();

    public Dictionary<int, double> JointMaxErrors { get; set; } = new Dictionary<int, double>();
}
