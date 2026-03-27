using Chess.GameLogic.utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Chess.GameLogic
{
    public class Board
    {
        Piece[,] board = new Piece[8, 8];
        public bool isWhiteTurn = true;


        public Board() 
        { 
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            //black pieces

            //Rooks
            SetPieceAt(0, 0, new Rook(false, 0, 0));
            SetPieceAt(7, 0, new Rook(false, 7, 0));

            //Knights
            SetPieceAt(1, 0, new Knight(false, 1, 0));
            SetPieceAt(6, 0, new Knight(false, 6, 0));

            //Bishops
            SetPieceAt(2, 0, new Bishop(false, 2, 0));
            SetPieceAt(5, 0, new Bishop(false, 5, 0));

            //Queen 
            SetPieceAt(3, 0, new Queen(false, 3, 0));

            //King
            SetPieceAt(4, 0, new King(false, 4, 0));

            //Pawns
            for (int x = 0; x < 8; x++)
            {
                SetPieceAt(x, 1, new Pawn(false, x, 1));
            }

            //white pieces

            //Rooks
            SetPieceAt(0, 7, new Rook(true, 0, 7));
            SetPieceAt(7, 7, new Rook(true, 7, 7));

            //Knights
            SetPieceAt(1, 7, new Knight(true, 1, 7));
            SetPieceAt(6, 7, new Knight(true, 6, 7));

            //Bishops
            SetPieceAt(2, 7, new Bishop(true, 2, 7));
            SetPieceAt(5, 7, new Bishop(true, 5, 7));

            //Queen
            SetPieceAt(3, 7, new Queen(true, 3, 7));

            //King
            SetPieceAt(4, 7, new King(true, 4, 7));

            //Pawns
            for (int x = 0; x < 8; x++)
            {
                SetPieceAt(x, 6, new Pawn(true, x, 6));
            }
        }

        public void SwitchTurn()
        {
            isWhiteTurn = !isWhiteTurn;
        }

        public Piece? GetPieceAt(int x, int y)
        {
            if (x < 0 || x > 7 || y < 0 || y > 7)
            {
                return null;
            }
            else
            {
                return board[x, y];
            }
        }

        public void SetPieceAt(int x, int y, Piece piece)
        {
            if (x < 0 || x > 7 || y < 0 || y > 7)
            {
                return;
            }
            else
            {
                board[x, y] = piece;
                if (piece != null)
                {
                    piece.X = x;
                    piece.Y = y;
                }
            }
        }

        public bool MovePieceAt(int targetX, int targetY, Piece piece)
        {
            if (piece == null)
            {
                return false;
            }

            if (piece.isWhite != isWhiteTurn)
            {
                return false;
            }

            var LegalMoves = piece.GetLegalMoves(this);
            if (!LegalMoves.Contains((targetX, targetY)))
            {
                return false;
            }
            else
            {
                SetPieceAt(piece.X, piece.Y, null);
                SetPieceAt(targetX, targetY, piece);
                
                piece.X = targetX;
                piece.Y = targetY;


                isWhiteTurn = !isWhiteTurn;
                return true;
            }
        }


    }
}

