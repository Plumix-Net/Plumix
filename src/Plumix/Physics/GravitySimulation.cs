using Plumix.Foundation;

namespace Plumix.Physics;

// Dart parity source: flutter/packages/flutter/lib/src/physics/gravity_simulation.dart

/// <summary>A simulation that applies a constant accelerating force.</summary>
/// <remarks>
/// Models a particle that follows Newton's second law of motion. The simulation ends when the position
/// exceeds a defined distance from the origin.
/// </remarks>
public class GravitySimulation : Simulation
{
    private readonly double _x;
    private readonly double _v;
    private readonly double _a;
    private readonly double _end;

    /// <summary>
    /// Creates a simulation from the acceleration, the initial position, the distance from the origin at which the
    /// simulation is done (applied to both sides, so it must be non-negative) and the initial velocity.
    /// </summary>
    public GravitySimulation(double acceleration, double distance, double endDistance, double velocity)
    {
        System.Diagnostics.Debug.Assert(endDistance >= 0);
        _a = acceleration;
        _x = distance;
        _v = velocity;
        _end = endDistance;
    }

    public override double X(double time) => _x + (_v * time) + (0.5 * _a * time * time);

    public override double DX(double time) => _v + (time * _a);

    public override bool IsDone(double time) => Math.Abs(X(time)) >= _end;

    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "GravitySimulation")}(g: {Diagnostics.ToStringAsFixed(_a, 1)}, "
        + $"x\u2080: {Diagnostics.ToStringAsFixed(_x, 1)}, dx\u2080: {Diagnostics.ToStringAsFixed(_v, 1)}, "
        + $"x\u2098\u2090\u2093: \u00B1{Diagnostics.ToStringAsFixed(_end, 1)})";
}
