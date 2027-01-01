using System.Collections.Generic;
using System.Linq;

public class Dinglemouse
{
    public static int[] TheLift(int[][] queues, int capacity)
    {
        var up = queues
            .Select((queue, floor) => new Queue<int>(queue.Where(to => to > floor)))
            .ToArray();
        var down = queues
            .Select((queue, floor) => new Queue<int>(queue.Where(to => to < floor)))
            .ToArray();
        var allQueues = up.Concat(down);
        var ascending = Enumerable.Range(0, queues.Length);
        var descending = ascending.Reverse().ToArray();
        var lift = new Lift(capacity, queues.Length);

        while (allQueues.Any(queue => queue.Count > 0))
        {
            lift.Travel(ascending, up);
            lift.Travel(descending, down);
        }

        lift.StopAt(0);

        return lift.Stops.ToArray();
    }

    private sealed class Lift(int capacity, int floorCount)
    {
        public List<int> Stops { get; } = [0];
        private int[] Exiting { get; } = new int[floorCount];
        private int FreeSeats { get; set; } = capacity;

        public void Travel(IEnumerable<int> floors, Queue<int>[] queues)
        {
            foreach (var floor in floors)
            {
                Visit(floor, queues[floor]);
            }
        }

        private void Visit(int floor, Queue<int> waiting)
        {
            if (Exiting[floor] == 0 && waiting.Count == 0)
            {
                return;
            }

            StopAt(floor);
            FreeSeats += Exiting[floor];
            Exiting[floor] = 0;

            while (FreeSeats > 0 && waiting.TryDequeue(out var destination))
            {
                Exiting[destination]++;
                FreeSeats--;
            }
        }

        public void StopAt(int floor)
        {
            if (Stops[^1] != floor)
            {
                Stops.Add(floor);
            }
        }
    }
}
