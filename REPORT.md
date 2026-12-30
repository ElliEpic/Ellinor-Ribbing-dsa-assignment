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

For faster and more efficient lookups, I added dictionaries so I can find a location and its outgoing connections directly using their Unique IDs, insted of having to go through every single item in the array until the correct location is found, especially if the array contains a large amount of data. Instead, I store information using a key and a value. The key is the location ID, and the value contains the information I want to find. If a location does not exist, the lookup returns `null`. If the location exists, but has no outgoing connections, it returns an empty list. 

The original arrays are kept so I still have full access to the connections and locations and can still go through them. Setting up dictionaries takes more time and memory, but the trade-off is faster lookups. Since the dictionaries are built when the world is created, they can be reused and do not need to be created repeatedly.

The priority queue stores items in a list organized as a binary min-heap. This means that the item with the lowest priority is always kept at the root. Each parent must have a priority that is equal to or lower than its children's priorities. When a new item is added, it moves upwards until it is in the correct position. When the item at the root is removed, the last item in the queue takes its place and then moves down until the correct order is restored. We use this to keep the cheapest option at the top, so when we later use Dijkstra it can quickly select which location to investigate. 

## 3. Algorithms and adaptation

**Explain your route finder at a useful high level and how the travel-budget query adapts the same ideas.**

Dijkstra's algorithm is used to find the cheapest route between a starting location and a destination. It starts by giving the starting location a cost of zero and then checks its outgoing connections to find other reachable locations. For each connection, it adds the cost of the new connection to the total cost of reaching the current location. If it finds a cheaper way to reach a location, it updates the cost and saves the location it came from. The algorithm continues until it has found the cheapest route to the destination or there are no more location to check.

Since we implemented our binary min-heap as a priority queue, the search becomes much faster because it can always select the location with the lowest known travel cost first. 

The reachability query works in a similar way, but intead of finding the cheapest route to one specific destination, it finds all locations that can be reached within a given travel budget. It then returns all reachable locations along with the cheapest cost of reaching each one. 

## 4. Complexity

| Operation | Your representation/algorithm | Complexity | Short explaination |
| --- | --- | --- | --- |
| Find location by ID | --- | O(n) | --- | 
| Get outgoing connections | --- | O(n) | --- |
| Priority queue enqueue | --- | O(v+e)n | --- |
| Priority queue dequeue-min | --- | O(v+e)n-1 | --- |
| Route finding | --- | O((v+e)log v) | --- |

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
