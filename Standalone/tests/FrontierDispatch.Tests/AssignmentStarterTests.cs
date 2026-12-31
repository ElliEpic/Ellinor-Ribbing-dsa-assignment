using System;
using NUnit.Framework;
using FrontierDispatch.Core;
using System.Collections.Generic;

namespace FrontierDispatch.Tests
{
    /// <summary>
    /// Small contract examples for later assignment phases.
    ///
    /// These are not an exhaustive assignment test suite.
    /// Students are expected to enable the relevant tests as they reach each
    /// phase and add meaningful tests of their own, including edge cases.
    /// </summary>
    public sealed class AssignmentStarterTests
    {
        // These tests document later assignment contracts without making the
        // untouched baseline red. Remove Ignore when you reach the named phase.

        [Test]
        public void PriorityQueue_EnqueueAndDequeue_ReturnsLowestPriorityFirst()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("expensive", 9);
            queue.Enqueue("cheap", 2);
            queue.Enqueue("medium", 5);
            Assert.That(queue.Dequeue(), Is.EqualTo("cheap"));
        }

        [Test] //("Phase 4: enable when implementing Dijkstra route finding.")
        public void Dijkstra_StartEqualsGoal_ReturnsZeroCostRoute()
        {
            var finder = new DijkstraRouteFinder(WorldDatasetFactory.CreateSmall());
            RouteResult result = finder.FindRoute(0, 0);
            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(0));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 0 }));
        }

        [Test] //("Phase 5: enable when implementing bounded reachability.")
        public void Reachability_ZeroBudget_IncludesStartAtZeroCost()
        {
            var query = new ReachabilityQuery(WorldDatasetFactory.CreateSmall());
            var result = query.FindReachable(0, 0);
            Assert.That(result.ContainsKey(0), Is.True);
            Assert.That(result[0], Is.EqualTo(0));
        }

        //MY TESTS BELOW :)))

        [Test] // Checks that the priority queue removes the item with the lowest priority first
        public void PriorityQueue_MultipleDequeue_ReturnsItemsInPriorityOrder()
        {
            var queue = new MinPriorityQueue<string>();

            queue.Enqueue("expensive", 9);
            queue.Enqueue("medium", 5);
            queue.Enqueue("cheap", 2);

            Assert.That(queue.Dequeue(), Is.EqualTo("cheap"));
            Assert.That(queue.Dequeue(), Is.EqualTo("medium"));
            Assert.That(queue.Dequeue(), Is.EqualTo("expensive"));                 
        }
        
        [Test] //Testing if the indirect route is cheaper than the direct route
        public void Dijkstra_IndirectRouteCheaperThanDirect_ReturnsCheapestRoute()
        {
            var locations = new List<Location>
            {
                new Location(0, "A", new WorldPosition(0, 0), "Outpost"),
                new Location(1, "B", new WorldPosition(1, 0), "Outpost"),
                new Location(2, "C", new WorldPosition(2, 0), "Outpost")
            };

            var connections = new List<Connection>
            {
                new Connection(0, 2, 10),
                new Connection(0, 1, 1),
                new Connection(1, 2, 1)
            };

            var world = new WorldData(locations, connections);
            var finder = new DijkstraRouteFinder(world);

            RouteResult result = finder.FindRoute(0, 2);

            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(2));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 0, 1, 2 }));
        }
    }
}
