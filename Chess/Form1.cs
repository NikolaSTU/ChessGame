using Chess.GameLogic;
using System.Drawing.Drawing2D;

namespace Chess
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Label turnLabel;

        private Board board = new Board();

        private const int tileSize = 80;
        private const int turnBoxX = 8 * tileSize;
        private const int turnBoxY = 0;
        private const int turnBoxWidth = 3 * tileSize;
        private const int turnBoxHeight = tileSize;

        Brush lightTile = new SolidBrush(Color.FromArgb(240, 217, 181));
        Brush darkTile = new SolidBrush(Color.FromArgb(181, 136, 99));

        Brush lightPiece = Brushes.White;
        Brush darkPiece = new SolidBrush(Color.FromArgb(30, 30, 30));


        private Piece selectedPiece = null;
        private List<(int x, int y)> legalMoves = new List<(int x, int y)>();

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics gfx = e.Graphics;

            //turn box
            gfx.FillRectangle(Brushes.Black, turnBoxX, turnBoxY, turnBoxWidth, turnBoxHeight);
            gfx.DrawRectangle(Pens.Black, turnBoxX, turnBoxY, turnBoxWidth, turnBoxHeight);

            string text = board.isWhiteTurn ? "White's Turn" : "Black's Turn";
            Font font = new Font("Monocraft", 20, FontStyle.Bold);

            var rect = new Rectangle(turnBoxX, turnBoxY, turnBoxWidth, turnBoxHeight);

            var stringFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
            };

            gfx.DrawString(text, font, Brushes.White, rect, stringFormat);

            //board
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    bool isWhiteSquare = (x + y) % 2 == 0;
                    Brush brush = isWhiteSquare ? lightTile : darkTile;

                    gfx.FillRectangle(brush, x * tileSize, y * tileSize, tileSize, tileSize);

                    if (legalMoves.Contains((x, y)))
                    {
                        gfx.FillRectangle(new SolidBrush(Color.FromArgb(160, Color.Yellow)),
                            x * tileSize, y * tileSize, tileSize, tileSize);
                    }

                    var piece = board.GetPieceAt(x, y);
                    if (piece != null)
                    {
                        DrawPiece(gfx, piece, x, y);
                    }
                }
            }
        }

        private void DrawPiece(Graphics gfx, Piece piece, int x, int y)
        {
            string pieceName = piece.Symbol.ToString();

            //Brush brush = piece.isWhite ? lightPiece : darkPiece;

            var rect = new Rectangle(x * tileSize, y * tileSize, tileSize, tileSize);

            using (GraphicsPath path = new GraphicsPath())
            {
                Font font = new Font("Pecita", 46, FontStyle.Bold);
                var stringFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Far,
                };

                float emSize = gfx.DpiY * font.Size / 72; // convert font size to scale

                path.AddString
                    (
                    pieceName,
                    font.FontFamily,
                    (int)FontStyle.Bold,
                    emSize,
                    rect,
                    stringFormat
                    );

                Brush fill = piece.isWhite ? lightPiece : darkPiece;

                Pen outline = piece.isWhite ?
                    new Pen(Color.Black, 2.5f) :
                    new Pen(Color.White, 0);

                gfx.FillPath(fill, path);
                gfx.DrawPath(outline, path);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {

            int x = e.X / tileSize;
            int y = e.Y / tileSize;

            Console.WriteLine($"Clicked: {x}, {y}");

            var clickedPiece = board.GetPieceAt(x, y);

            if (selectedPiece == null)
            {
                if (clickedPiece != null && clickedPiece.isWhite == board.isWhiteTurn)
                {
                    selectedPiece = clickedPiece;
                    legalMoves = selectedPiece.GetLegalMoves(board);
                }
            }
            else
            {
                bool moved = board.MovePieceAt(x, y, selectedPiece);

                if (moved)
                {
                    selectedPiece = null;
                    legalMoves.Clear();
                    //UpdateTurnLabel();
                }
                else
                {
                    if (clickedPiece != null && clickedPiece.isWhite == board.isWhiteTurn)
                    {
                        selectedPiece = clickedPiece;
                        legalMoves = selectedPiece.GetLegalMoves(board);
                    }
                }
            }
            Invalidate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //private void UpdateTurnLabel()
        //{
        //    if(board.isWhiteTurn)
        //    {
        //        turnLabel.Text = "White's turn";
        //    }
        //    else
        //    {
        //        turnLabel.Text = "Black's turn";
        //    }
        //}
    }
}

