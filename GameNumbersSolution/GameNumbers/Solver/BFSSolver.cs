using GameNumbers.GameParts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameNumbers.Solver
{
    public class BfsSolver : Solver
    {
        public BfsSolver(int[,] finalState) : base(finalState)
        {

        }
        public override async void Solve(State state)
        {
            var visited = new HashSet<Board>();
            var queue = new Queue<State>();

            queue.Enqueue(state);
            visited.Add(state.CurrentBoard);

            while (queue.Count > 0)
            {

                if (queue.Count > this.MaxFringeSize)
                {
                    this.MaxFringeSize = queue.Count;
                }

                state = queue.Dequeue();

                

                this.NodesExpanded++;

                var zeroXAndY = state.CurrentBoard.IndexOfZero();
                var zeroX = zeroXAndY.Item1;
                var zeroY = zeroXAndY.Item2;
                var children = this.GenerateChildrenStates(state, zeroX, zeroY);
                await Task.Delay(1);

                for (var i = children.Count - 1; i >= 0; i--)
                {

                    if (state.CurrentBoard.IsEqual(this.GoalState))
                    {
                        GameBoardForm.NewState = state.CurrentBoard.ToString();
                        GameBoardForm._finalArray = state.CurrentBoard.Int2StringMatrix();
                        GameBoardForm.count = NodesExpanded;
                        return ;
                    }

                    var currentChild = children[i];
                    GameBoardForm.NewState = currentChild.CurrentBoard.ToString();
                    GameBoardForm._finalArray = currentChild.CurrentBoard.Int2StringMatrix();
                    GameBoardForm.count = NodesExpanded;
                    if (!visited.Contains(currentChild.CurrentBoard))
                    {
                        queue.Enqueue(currentChild);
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
