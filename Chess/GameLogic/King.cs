using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.GameLogic
{
    public class King : Piece
    {
        public King(bool isWhite, int x, int y) : base(isWhite, x, y)
        {
            Symbol = isWhite ? '♔' : '♚';
        }

        public override List<(int x, int y)> GetLegalMoves(Board board)
        {
            var moves = new List<(int x, int y)>();

            int[] changeInX = {1, 1, 1,  -1, -1, -1, 0, 0};
            int[] changeInY = {0, 1, -1,  0, 1, -1, 1, -1};

            for (int i = 0; i < 8; i++)
            {
                int changedX = X + changeInX[i];
                int changedY = Y + changeInY[i];

                var target = board.GetPieceAt(changedX, changedY);

                if (target == null)
                {
                    moves.Add((changedX, changedY));
                }
                else if (target.isWhite != this.isWhite)
                {
                    moves.Add((changedX, changedY));
                }
            }
            return moves;
        }
    }
}
