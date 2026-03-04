using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace TRITUENHANTAO.NGUOIANTHIT
{
    public static class Search
    {
        public static int Heuristic(State s)
        {
            // Số người và thú ăn thịt còn bên trái cần sang phải
            return s.MLeft + s.CLeft;
        }

        public static (List<string>, int, int, long) BFS(MissionariesCannibalsProblem problem)
        {
            var sw = Stopwatch.StartNew();
            var frontier = new Queue<(State, List<string>)>();
            var explored = new HashSet<State>();
            frontier.Enqueue((problem.InitialState, new List<string>()));
            int expanded = 0, generated = 1;
            while (frontier.Count > 0)
            {
                var (state, path) = frontier.Dequeue();
                if (explored.Contains(state)) continue;
                explored.Add(state);
                expanded++;
                if (state.IsGoal()) return (path, expanded, generated, sw.ElapsedMilliseconds);
                foreach (var (next, action) in problem.GetSuccessors(state))
                {
                    generated++;
                    frontier.Enqueue((next, new List<string>(path) { action }));
                }
            }
            return (null, expanded, generated, sw.ElapsedMilliseconds);
        }

        public static (List<string>, int, int, long) DFS(MissionariesCannibalsProblem problem)
        {
            var sw = Stopwatch.StartNew();
            var frontier = new Stack<(State, List<string>)>();
            var explored = new HashSet<State>();
            frontier.Push((problem.InitialState, new List<string>()));
            int expanded = 0, generated = 1;
            while (frontier.Count > 0)
            {
                var (state, path) = frontier.Pop();
                if (explored.Contains(state)) continue;
                explored.Add(state);
                expanded++;
                if (state.IsGoal()) return (path, expanded, generated, sw.ElapsedMilliseconds);
                foreach (var (next, action) in problem.GetSuccessors(state))
                {
                    generated++;
                    frontier.Push((next, new List<string>(path) { action }));
                }
            }
            return (null, expanded, generated, sw.ElapsedMilliseconds);
        }

        public static (List<string>, int, int, long) AStar(MissionariesCannibalsProblem problem)
        {
            var sw = Stopwatch.StartNew();
            var open = new List<(int f, int g, State state, List<string> path)>();
            var explored = new HashSet<State>();
            open.Add((Heuristic(problem.InitialState), 0, problem.InitialState, new List<string>()));
            int expanded = 0, generated = 1;
            while (open.Count > 0)
            {
                var best = open.OrderBy(x => x.f).First();
                open.Remove(best);
                var (_, g, state, path) = best;
                if (explored.Contains(state)) continue;
                explored.Add(state);
                expanded++;
                if (state.IsGoal()) return (path, expanded, generated, sw.ElapsedMilliseconds);
                foreach (var (next, action) in problem.GetSuccessors(state))
                {
                    if (!explored.Contains(next))
                    {
                        generated++;
                        int ng = g + 1;
                        open.Add((ng + Heuristic(next), ng, next, new List<string>(path) { action }));
                    }
                }
            }
            return (null, expanded, generated, sw.ElapsedMilliseconds);
        }

        public static (List<string>, int, int, long) Greedy(MissionariesCannibalsProblem problem)
        {
            var sw = Stopwatch.StartNew();
            var open = new List<(int h, State state, List<string> path)>();
            var explored = new HashSet<State>();
            open.Add((Heuristic(problem.InitialState), problem.InitialState, new List<string>()));
            int expanded = 0, generated = 1;
            while (open.Count > 0)
            {
                var best = open.OrderBy(x => x.h).First();
                open.Remove(best);
                var (_, state, path) = best;
                if (explored.Contains(state)) continue;
                explored.Add(state);
                expanded++;
                if (state.IsGoal()) return (path, expanded, generated, sw.ElapsedMilliseconds);
                foreach (var (next, action) in problem.GetSuccessors(state))
                {
                    if (!explored.Contains(next))
                    {
                        generated++;
                        open.Add((Heuristic(next), next, new List<string>(path) { action }));
                    }
                }
            }
            return (null, expanded, generated, sw.ElapsedMilliseconds);
        }
    }
}