using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRITUENHANTAO.NGUOIANTHIT
{
    public class MissionariesCannibalsProblem
    {
        public State InitialState;

        public MissionariesCannibalsProblem()
        {
            InitialState = new State(3, 3, 0, 0, "left");
        }

        public List<(State, string)> GetSuccessors(State state)
        {
            var successors = new List<(State, string)>();
            var moves = new List<(int m, int c)>
            {
                (1,0),(2,0),(0,1),(0,2),(1,1)
            };

            foreach (var move in moves)
            {
                int m = move.m;
                int c = move.c;

                State newState;

                if (state.BoatSide == "left")
                {
                    newState = new State(
                        state.MLeft - m,
                        state.CLeft - c,
                        state.MRight + m,
                        state.CRight + c,
                        "right"
                    );
                }
                else
                {
                    newState = new State(
                        state.MLeft + m,
                        state.CLeft + c,
                        state.MRight - m,
                        state.CRight - c,
                        "left"
                    );
                }

                if (newState.IsValid())
                {
                    string action = $"Move {m}M {c}C";
                    successors.Add((newState, action));
                }
            }

            return successors;
        }
    }
}
