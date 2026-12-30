
using System;
using System.Diagnostics;
using FrontierDispatch.Core;

if (args.Length > 0 && args[0] == "--baseline")
{
    RunBaseline();
    return;
}

// Small sanity-check application.
// This is separate from the larger performance workload below.
WorldData world = SampleWorldFactory.CreateSmall();
var queries = new WorldQueries(world);

Console.WriteLine("Frontier Dispatch - assignment starter");
Console.WriteLine($"Small demo locations: {world.Locations.Count}");
Console.WriteLine($"Find 734: {queries.FindLocationById(734)?.Name ?? "missing"}");
Console.WriteLine();
Console.WriteLine("Run with --baseline to record the supplied baseline workload.");

static void RunBaseline()
{
    long MediumBytesBeforePrep = GC.GetAllocatedBytesForCurrentThread();
    var TimerMediumWorldPrep = Stopwatch.StartNew();

    // Build the dataset before timing the repeated runtime queries.
    // This baseline therefore measures query work, not world construction.
    WorldData world = WorldDatasetFactory.CreateMedium();
    var queries = new WorldQueries(world);

    TimerMediumWorldPrep.Stop();
    long MediumBytesAfterPrep = GC.GetAllocatedBytesForCurrentThread();
    long MediumPrepAllocation = MediumBytesAfterPrep - MediumBytesBeforePrep;

    // The checksum provides a stable sanity check that the workload still
    // produces equivalent results after implementation changes.
    int checksum = 0;

    const int iterations = 5000;

    long MediumBytesBeforeIteration = GC.GetAllocatedBytesForCurrentThread();
    var TimerMediumWorldIterate = Stopwatch.StartNew();

    for (int i = 0; i < iterations; ++i)
    {
        // Deterministically visit many different location IDs rather than
        // repeatedly querying the same location.
        int id = (i * 997) % world.Locations.Count;

        Location? location = queries.FindLocationById(id);
        checksum += location?.Id ?? 0;
        checksum += queries.FindOutgoingConnections(id).Count;
    }

    TimerMediumWorldIterate.Stop();
    long MediumBytesAfterIteration = GC.GetAllocatedBytesForCurrentThread();
    long MediumIterationAllocation = MediumBytesAfterIteration - MediumBytesBeforeIteration;

    Console.WriteLine("BASELINE WORLD QUERY WORKLOAD");
    Console.WriteLine($"Locations: {world.Locations.Count}");
    Console.WriteLine($"Connections: {world.Connections.Count}");
    Console.WriteLine($"Iterations: {iterations}");
   Console.WriteLine($"World Preparation: {TimerMediumWorldPrep.Elapsed.TotalMilliseconds} ms");
    Console.WriteLine($"World Iteration: {TimerMediumWorldIterate.Elapsed.TotalMilliseconds} ms");
    Console.WriteLine($"Preparation Allocation: {MediumPrepAllocation} bytes");
    Console.WriteLine($"Iteration Allocation: {MediumIterationAllocation} bytes");
    Console.WriteLine($"Checksum: {checksum}");
    Console.WriteLine("Absolute time varies by machine. Keep this result for before/after comparison.");


    long LargeBytesBeforePrep = GC.GetAllocatedBytesForCurrentThread();
    var TimerLargeWorldPrep = Stopwatch.StartNew();

    // Build the dataset before timing the repeated runtime queries.
    // This baseline therefore measures query work, not world construction.
    WorldData LargeWorld = WorldDatasetFactory.CreateLarge();
    var LargeQueriequeries = new WorldQueries(LargeWorld);

    TimerLargeWorldPrep.Stop();
    long LargeBytesAfterPrep = GC.GetAllocatedBytesForCurrentThread();
    long LargePrepAllocation = LargeBytesAfterPrep - LargeBytesBeforePrep;

    // The checksum provides a stable sanity check that the workload still
    // produces equivalent results after implementation changes.
    checksum = 0;

    long LargeBytesBeforeIteration = GC.GetAllocatedBytesForCurrentThread();
    var TimerLargeWorldIterations = Stopwatch.StartNew();

    for (int i = 0; i < iterations; ++i)
    {
        // Deterministically visit many different location IDs rather than
        // repeatedly querying the same location.
        int id = (i * 997) % LargeWorld.Locations.Count;

        Location? location = LargeQueriequeries.FindLocationById(id);
        checksum += location?.Id ?? 0;
        checksum += LargeQueriequeries.FindOutgoingConnections(id).Count;
    }

    TimerLargeWorldIterations.Stop();
    long LargeBytesAfterIteration = GC.GetAllocatedBytesForCurrentThread();
    long LargeIterationAllocation = LargeBytesAfterIteration - LargeBytesBeforeIteration;

    Console.WriteLine("LARGE WORLD QUERY WORKLOAD");
    Console.WriteLine($"Locations: {LargeWorld.Locations.Count}");
    Console.WriteLine($"Connections: {LargeWorld.Connections.Count}");
    Console.WriteLine($"Iterations: {iterations}");
    Console.WriteLine($"World Preparation: {TimerLargeWorldPrep.Elapsed.TotalMilliseconds} ms");
    Console.WriteLine($"World Iteration: {TimerLargeWorldIterations.Elapsed.TotalMilliseconds} ms");
    Console.WriteLine($"Preparation Allocation: {LargePrepAllocation} bytes");
    Console.WriteLine($"Iteration Allocation: {LargeIterationAllocation} bytes");
    Console.WriteLine($"Checksum: {checksum}");
    Console.WriteLine("Absolute time varies by machine. Keep this result for before/after comparison.");
}
