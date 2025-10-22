using GameNumbers.GameParts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameNumbers.Solver
{
    public class DfsSolver : Solver
    {
        public DfsSolver(int[,] finalState) : base(finalState)
        {
            base.MaxSearchDepth = 30;
        }

        public override async void Solve(State state)
        {
            var visited = new HashSet<Board>();
            var stack = new Stack<State>();

            stack.Push(state);
            visited.Add(state.CurrentBoard);

            while (stack.Count > 0)
            {
                if (stack.Count > this.MaxFringeSize)
                {
                    this.MaxFringeSize = stack.Count;
                }

                state = stack.Pop();

                if (state.SearchDepth > this.MaxSearchDepth)
                {
                    this.MaxSearchDepth = state.SearchDepth;
                }

                if (state.CurrentBoard.IsEqual(this.GoalState))
                {
                    GameBoardForm.NewState = state.CurrentBoard.ToString();
                    GameBoardForm._finalArray = state.CurrentBoard.Int2StringMatrix();
                    GameBoardForm.count = NodesExpanded;
                    break;
                }

                this.NodesExpanded++;

                var zeroXAndY = state.CurrentBoard.IndexOfZero();
                var zeroX = zeroXAndY.Item1;
                var zeroY = zeroXAndY.Item2;
                var children = this.GenerateChildrenStates(state, zeroX, zeroY);
                await Task.Delay(1);
                for (var i = 0; i < children.Count; i++)
                {
                    var currentChild = children[i];
                    GameBoardForm.NewState = currentChild.CurrentBoard.ToString();
                    GameBoardForm._finalArray = currentChild.CurrentBoard.Int2StringMatrix();
                    GameBoardForm.count = NodesExpanded;

                    if (!visited.Contains(currentChild.CurrentBoard))
                    {
                        stack.Push(currentChild);
                        visited.Add(currentChild.CurrentBoard);

                        if (currentChild.SearchDepth > this.MaxSearchDepth)
                        {
                            this.MaxSearchDepth = currentChild.SearchDepth;
                        }
                    }
                }
            }
        }
    }
}
