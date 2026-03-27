using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Chess.GameLogic
{
    public class Knight : Piece
    {
        public Knight(bool isWhite, int x, int y) : base(isWhite, x, y)
        {
            Symbol = isWhite ? '♘' : '♞';

        }

        public override List<(int x, int y)> GetLegalMoves(Board board)
        {
            var moves = new List<(int x, int y)>();

            int[] changeInX = {2, 2, -2, -2, 1, 1, -1 , -1 };
            int[] changeInY = { 1, -1, 1, -1, 2, -2, 2, -2 };

            for (int i = 0; i < 8; i++)
            {
                int changedX = X + changeInX[i];
                int changedY = Y + changeInY[i];

                var target = board.GetPieceAt(changedX, changedY);

                if (target == null)
                {
                    //move to empty square
                    moves.Add((changedX, changedY));
                }
                else if (target.isWhite != this.isWhite)
                {
                    //capture enemy piece
                    moves.Add((changedX, changedY));
                }
            }
            return moves;

        }
    }
}
