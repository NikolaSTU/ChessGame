using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.GameLogic
{
    public class Pawn : Piece
    {
        public Pawn(bool isWhite, int x, int y) : base(isWhite, x, y)
        {
            Symbol = isWhite ? '♙' : '♟';
        }

        public override List<(int x, int y)> GetLegalMoves(Board board)
        {
            var moves = new List<(int x, int y)>();

            int direction = isWhite ? -1 : 1;
            int changedY = Y + direction;

            if (changedY > 0 || changedY < 7) // forward move
            {
                if (board.GetPieceAt(X, changedY) == null)
                {
                    moves.Add((X, changedY));
                }

                int startRow = isWhite ? 6 : 1;
                int doubleY = Y + 2 * direction;

                if (Y == startRow && board.GetPieceAt(X, doubleY) == null) //first move
                {
                    if (board.GetPieceAt(X, doubleY) == null)
                    {
                        moves.Add((X, doubleY));
                    }
                }
            }

            int[] changeInX = { -1, 1 };

            for (int i = 0; i < 2; i++)
            {
                int changedX = X + changeInX[i];
                var target = board.GetPieceAt(changedX, changedY);

                if (changedY > 0 || changedY < 7 ||
                    changedX > 0 || changedX < 7)
                {
                    if (target != null && target.isWhite != this.isWhite)
                    {
                        moves.Add((changedX, changedY));
                    }
                }
            }
            return moves;
        }
    }
}
