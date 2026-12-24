using System.Numerics;

namespace Common;

public static class AStar
{
    public static TCost? PathCost<TCell, TCost>(
        TCell start,
        TCell destination,
        Func<TCell, TCell, TCost> cost,
        Func<TCell, TCell, TCost> costEstimate,
        Func<TCell, IEnumerable<TCell>> neighbors
    )
        where TCell : notnull, IEquatable<TCell>
        where TCost : struct,
            IAdditionOperators<TCost, TCost, TCost>,
            IComparisonOperators<TCost, TCost, bool>
    {
        PriorityQueue<TCell, TCost> queue = new();
        queue.Enqueue(start, default);
        Dictionary<TCell, TCost> costTo = [];
        costTo[start] = default;

        while (queue.TryDequeue(out TCell? current, out TCost _))
        {
            if (current.Equals(destination))
            {
                break;
            }

            foreach (TCell neighbor in neighbors(current))
            {
                TCost newCost = costTo[current] + cost(current, neighbor);
                if (!costTo.TryGetValue(neighbor, out TCost existingCost) || newCost < existingCost)
                {
                    costTo[neighbor] = newCost;
                    queue.Enqueue(neighbor, newCost + costEstimate(neighbor, destination));
                }
            }
        }

        return costTo.TryGetValue(destination, out TCost result) ? result : null;
    }
}
