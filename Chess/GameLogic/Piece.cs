
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.GameLogic
{
    public abstract class Piece
    {
        public bool isWhite { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        public virtual Char Symbol { get; set; } = '?';

        //image property for ui rendering

        protected Piece(bool isWhite, int x, int y)
        {
            this.isWhite = isWhite;
            X = x;
            Y = y;
        }
        
        //overriden in each piece
        public abstract List<(int x, int y)> GetLegalMoves(Board board);

    }
}
