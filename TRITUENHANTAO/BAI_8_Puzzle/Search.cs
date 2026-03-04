using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace TRITUENHANTAO.BAI_8_Puzzle
{
    public class Search
    {
        public static (PuzzleState, long, long) BFS(PuzzleState start)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Queue<PuzzleState> queue = new Queue<PuzzleState>();
            HashSet<PuzzleState> visited = new HashSet<PuzzleState>();
            queue.Enqueue(start);
            visited.Add(start);
            long nodes = 0;
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                nodes++;
                if (current.IsGoal()) { sw.Stop(); return (current, nodes, sw.ElapsedMilliseconds); }
                foreach (var neighbor in current.GetNeighbors())
                {
                    if (!visited.Contains(neighbor))
                    {
                        neighbor.Parent = current;
                        queue.Enqueue(neighbor);
                        visited.Add(neighbor);
                    }
                }
            }
            return (null, nodes, sw.ElapsedMilliseconds);
        }

        public static (PuzzleState, long, long) DFS(PuzzleState start, int maxDepth = 50)
        {
            Stopwatch sw = Stopwatch.StartNew();
            var stack = new Stack<(PuzzleState state, int depth)>();
            var visited = new HashSet<PuzzleState>();
            stack.Push((start, 0));
            long nodes = 0;
            while (stack.Count > 0)
            {
                var (current, depth) = stack.Pop();
                if (visited.Contains(current)) continue;
                visited.Add(current);
                nodes++;
                if (current.IsGoal()) { sw.Stop(); return (current, nodes, sw.ElapsedMilliseconds); }
                if (depth >= maxDepth) continue;
                foreach (var neighbor in current.GetNeighbors())
                {
                    if (!visited.Contains(neighbor))
                    {
                        neighbor.Parent = current;
                        stack.Push((neighbor, depth + 1));
                    }
                }
            }
            sw.Stop();
            return (null, nodes, sw.ElapsedMilliseconds);
        }

        public static (PuzzleState, long, long) Greedy(PuzzleState start)
        {
            Stopwatch sw = Stopwatch.StartNew();
            var open = new List<PuzzleState>();
            var closed = new HashSet<PuzzleState>();
            start.H = start.Manhattan();
            open.Add(start);
            long nodes = 0;
            while (open.Count > 0)
            {
                var current = open.OrderBy(x => x.H).First();
                open.Remove(current);
                nodes++;
                if (current.IsGoal()) { sw.Stop(); return (current, nodes, sw.ElapsedMilliseconds); }
                closed.Add(current);
                foreach (var neighbor in current.GetNeighbors())
                {
                    if (closed.Contains(neighbor)) continue;
                    neighbor.H = neighbor.Manhattan();
                    neighbor.Parent = current;
                    if (!open.Any(x => x.Equals(neighbor)))
                        open.Add(neighbor);
                }
            }
            sw.Stop();
            return (null, nodes, sw.ElapsedMilliseconds);
        }

        public static (PuzzleState, long, long) AStar(PuzzleState start)
        {
            Stopwatch sw = Stopwatch.StartNew();
            var open = new List<PuzzleState>();
            var closed = new HashSet<PuzzleState>();
            start.G = 0;
            start.H = start.Manhattan();
            open.Add(start);
            long nodes = 0;
            while (open.Count > 0)
            {
                var current = open.OrderBy(x => x.G + x.H).First();
                open.Remove(current);
                nodes++;
                if (current.IsGoal()) { sw.Stop(); return (current, nodes, sw.ElapsedMilliseconds); }
                closed.Add(current);
                foreach (var neighbor in current.GetNeighbors())
                {
                    if (closed.Contains(neighbor)) continue;
                    int tentativeG = current.G + 1;
                    var existing = open.FirstOrDefault(x => x.Equals(neighbor));
                    if (existing == null)
                    {
                        neighbor.G = tentativeG;
                        neighbor.H = neighbor.Manhattan();
                        neighbor.Parent = current;
                        open.Add(neighbor);
                    }
                    else if (tentativeG < existing.G)
                    {
                        existing.G = tentativeG;
                        existing.Parent = current;
                    }
                }
            }
            return (null, nodes, sw.ElapsedMilliseconds);
        }
    }
}