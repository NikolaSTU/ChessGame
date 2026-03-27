using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Chess.GameLogic
{
    public class Bishop : Piece
    {
        public Bishop(bool isWhite, int x, int y) : base(isWhite, x, y)
        {
            Symbol = isWhite ? '♗' : '♝';
        }

        public override List<(int x, int y)> GetLegalMoves(Board board)
        {
            var moves = new List<(int x, int y)>();

            int[] changeInX = {1, 1, -1, -1 };
            int[] changeInY = {1, -1, 1, -1 };

            for (int i = 0; i < 4; i++)
            {
                int changedX = X;
                int changedY = Y;

                while (true) // (kopirah taq chas ot rook)
                {
                    changedX += changeInX[i]; //mesti se po 1 vuv vsqka posoka
                    changedY += changeInY[i];

                    if (changedX < 0 || changedX > 7
                        || changedY < 0 || changedY > 7)
                    {
                        break;
                    }

                    var target = board.GetPieceAt(changedX, changedY);

                    if (target == null)
                    {
                        moves.Add((changedX, changedY)); // ako e prazno go dobavq
                    }
                    else if (target.isWhite != this.isWhite)
                    {
                        moves.Add((changedX, changedY)); // ako e enemy go dobavq + ne pozvolqva napred
                        break;
                    }
                    else if (target.isWhite == this.isWhite)
                    {
                        break;
                    }
                }
            }
            return moves;
        }
    }
}
