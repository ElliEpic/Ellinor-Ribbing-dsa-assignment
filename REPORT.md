# REPORT.md - Individual Assignment

Keep this concise and specific to your implementation.

## 1. Initial analysis

- **How are locations and connections represented in the baseline?**

Connection is a class that stores which location it came from and where it connects, as well as a travelcost. 
Location is a class that contains an id, name, position and type. 
Connections and Locations are stored as arrays in the WorldData class.

- **Which operations appear frequent?**

Linear searches appear in the WorldQueries class.

- **Which operation(s) do you predict may scale poorly?**

Linear search scales poorly because in the worst case scenario it has to iterate through all data.

- **What will you investigate first?**

Optimizing the search algorithm. 

## 2. Data representation

**Describe important changes/retained choices, operations affected, and time/memory trade-offs.**

For faster and more efficient lookups, I added dictionaries so I can find a location and connections diractly by its Unique ID, insted of having to go though every single item in the list from top to bottom until the right location is found, especially if the Array includes a large amount of data.  I instead store information through a key and a value with the information i want. If a location does not exist, it returns <t>null</t>



The Arrays are kept so I can have full access to the connections and locations and still go through them. The setup of adding dictionaries uses more time and memmory, but the trade-off being faster lookups. 

Since the dictionaries are built when the world is created, it can be reused and doesn't need to be reapeatedly implemented.



## 3. Algorithms and adaptation

**Explain your route finder at a useful high level and how the travel-budget query adapts the same ideas.**

Dijkstra finds the cheapest route. A min-heap selects the next location with the lowest cost, 
and I save cheaper costs and previous locations to rebuild the route. 
Non-negative travel costs ensure each locations cheapest cost is final when visited.
The travel-budget query uses the same search but returns all reachable locations within
budget nd their cheapest costs It skips roads that exceed the remaining budget and does not store.

## 4. Complexity

| Operation|Complexity         |Your representation/algorithm |Short explaination
| --- | --- | --- | --- |
| Find location by ID | O(n)| 
| Get outgoing connections | O(n)| 
| Priority queue enqueue | O(v+e)n| 
| Priority queue dequeue-min | O(v+e)n-1| 
| Route finding | O((v+e)log v)| 

## 5. Correctness and testing

Important tests/edge cases and what they demonstrate.

## 6. Performance investigation

Record reproducible before/after measurements for loading/preparation, repeated runtime work, and relevant allocation behavior. Explain what changed and why.

| Operation/Workload | Start|Completed|
| --- | --- | --- | 
| Locations | 2500 | | 
| Connections | 9800 | | 
| Iterations | 5000 | | 
| Elapsed1 | 2 ms | | 
| Elapsed2 | 424 ms | |  
| Checksum | 6267100 | | 


## 7. Development reflection

**Describe one bug, wrong assumption, failed approach, or surprising result and how you investigated it.**


## 8. Tools and AI assistance

**Briefly describe relevant assistance, if any.**

I used AI for some help with understanding the assignment. 

## 9. VG extension

Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A* comparison.
