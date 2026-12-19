#if WORKSHOP_REPOSITORY_SOURCES
using TheSingularityWorkshop.Gestures;

namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// Maps MyVR-owned device observations into the authoritative Gestures spatial-affordance evaluator.
/// </summary>
/// <remarks>
/// MyVR must convert the device clock and coordinate frame before calling this adapter.
/// The source ID and orientation remain host-owned because the current Gestures evaluator
/// consumes semantic effector, timestamp, named frame, position, confidence, and tracking state.
/// An accepted result is spatial acceptance only; it is not authorization, contact, or success.
/// </remarks>
public static class SpatialAffordanceHostAdapter
{
    /// <summary>
    /// Evaluates one MyVR observation against a Gestures-owned affordance definition.
    /// The supplied observation must already be expressed in the affordance's declared frame.
    /// </summary>
    public static SpatialAffordanceEvaluation Evaluate(
        SpatialAffordanceDefinition definition,
        SpatialPoseObservation observation,
        long evaluatedAtNanoseconds)
    {
        ArgumentNullException.ThrowIfNull(definition);

        var gesturesObservation = new GestureSpatialObservation(
            observation.EffectorId,
            observation.TimestampNanoseconds,
            observation.CoordinateFrameId,
            observation.Position,
            observation.TrackingConfidence,
            observation.TrackingState switch
            {
                SpatialTrackingState.Tracked => GestureTrackingState.Tracked,
                SpatialTrackingState.NotTracked => GestureTrackingState.NotTracked,
                SpatialTrackingState.Lost => GestureTrackingState.Lost,
                _ => throw new ArgumentOutOfRangeException(nameof(observation), "Unknown tracking state.")
            });

        return SpatialAffordanceEvaluator.Evaluate(
            definition,
            gesturesObservation,
            evaluatedAtNanoseconds);
    }
}
#endif
