using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

#nullable enable

namespace GChees
{
    public partial class MainWindow : Window
    {
        private (int _x, int _y)? _previousClick = null;
        private IBoard _board = new CheesBoard(8, 8);

        public MainWindow()
        {
            InitializeComponent();
            initFigure();
            showFigures();
        }

        private new void MouseDown(object sender, MouseButtonEventArgs e)
        {
            ClearFigures(ElementIntrfase.SupportInfo);
            Point clickPosition = e.GetPosition(ViewBoard);

            double cellWidth = ViewBoard.ActualWidth / ViewBoard.ColumnDefinitions.Count;
            double cellHeight = ViewBoard.ActualHeight / ViewBoard.RowDefinitions.Count;

            int column = 7 - (int)(clickPosition.Y / cellHeight);
            int row =  (int)(clickPosition.X / cellWidth);

            if (_previousClick != null)
            {
                Figure? prevouse = _board.Field[_previousClick.Value._x, _previousClick.Value._y];
                Figure? curren = _board.Field[row, column];
                if (prevouse != null && (curren == null || curren?.Command != prevouse.Command))
                {
                    move(prevouse, row, column);
                }
            }
            _previousClick = (row, column);
            Figure? supportInfoFor = _board.Field[row, column];
            if (supportInfoFor != null &&
                supportInfoFor.Command == _board.TurnToMove)
            {
                showSuportInfo(supportInfoFor);
            }
        }

        private void move(Figure figure, int x, int y)
        {
            bool res = _board.Move(figure, x, y);
            showFigures();
            TLogs.Text = $"Scope {_board.Figures.Score(FigureColor.White) - _board.Figures.Score(FigureColor.Black)}";
            if (_board.IsPat(figure.Command.Next()))
            {
                TLogs.Text = $"Pat";
            }

            if (_board.IsLose(figure.Command.Next()))
            {
                TLogs.Text = $"{figure.Command} Win!";
            }
        }

        private void initFigure()
        {
            var builder = new ChessBuilder(_board, FigureColor.White);
            for (int i = 0; i < 2; i++)
            {
                builder.PawnPreset()
                        .CreateRook(0)
                        .CreateKnight(1)
                        .CreateBishop(2)
                        .CreateBishop(5)
                        .CreateKnight(6)
                        .CreateRook(7)
                        .SetColor(FigureColor.Black);
            }
            builder.SetColor(FigureColor.White)
                    .CreateKing(4)
                    .CreateQueen(3)
                    .SetColor(FigureColor.Black)
                    .CreateKing(4)
                    .CreateQueen(3);
        }

        private void showFigures()
        {
            ClearFigures();
            foreach (var figure in _board.Figures)
            {
                if (figure != null)
                {
                    System.Windows.Controls.Image image = getImage(figure);
                    
                    Grid.SetRow(image, _board.Field.GetLength(0) - 1 - figure.Position.Y);
                    Grid.SetColumn(image, figure.Position.X);

                    ViewBoard.Children.Add(image);
                }
            }
        }

        private System.Windows.Controls.Image getImage(Figure figure)
        {
            System.Windows.Controls.Image image = new()
            {
                Source = new BitmapImage(new Uri($"pack://application:,,,/JpgFigures/{figure}{figure.Command}.png")),
                Tag = ElementIntrfase.Figure,
            };
            Panel.SetZIndex(image, 1);

            return image;
        }

        private void ViewBoardIitialized(object sender, EventArgs e)
        {
            for (int i = 0; i < _board.Field.GetLength(0); i++)
            {
                for (int j = 0; j < _board.Field.GetLength(1); j++)
                {
                    var rectangle = new Rectangle()
                    {
                        Tag = ElementIntrfase.Background,
                    };

                    if ((i + j) % 2 != 0)
                    {
                        rectangle.Fill = Brushes.Green;
                    }
                    else
                    {
                        rectangle.Fill = Brushes.LightYellow;
                    }
                    Grid.SetRow(rectangle, i);
                    Grid.SetColumn(rectangle, j);
                    ViewBoard.Children.Add(rectangle);
                }
            }
        }

        private void showSuportInfo(Figure figure)
        {
            foreach ((int x, int y) in figure.GetPossibleMoves())
            {
                var rectangle = new Rectangle()
                {
                    Fill = Brushes.Red,
                    Tag = ElementIntrfase.SupportInfo,
                };
                Grid.SetRow(rectangle, 7 - y);
                Grid.SetColumn(rectangle, x);
                ViewBoard.Children.Add(rectangle);
            }
        }


        private void ClearFigures(ElementIntrfase type = ElementIntrfase.Figure)
        {
            var elementsToRemove = new List<UIElement>();

            foreach (UIElement element in ViewBoard.Children)
            {
                if (element is FrameworkElement fe && fe.Tag is ElementIntrfase tagValue && tagValue == type)
                {
                    elementsToRemove.Add(element);
                }
            }

            foreach (UIElement element in elementsToRemove)
            {
                ViewBoard.Children.Remove(element);
            }
        }

        enum ElementIntrfase
        {
            Figure,
            Background,
            SupportInfo,
            ClearFigures,
        }

        private void newGame(object sender, RoutedEventArgs e)
        {
            TLogs.Text = "Hello chees!";
            _board = new CheesBoard(8, 8);
            initFigure();
            showFigures();
            ClearFigures(ElementIntrfase.SupportInfo);
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            ILogs logs = _board.Logs;
            _board = new CheesBoard(8, 8);
            initFigure();
            foreach (Log log in logs.Data.Take(logs.Data.Count - 1))
            {
                Figure? figure = _board.Field[log.From.X, log.From.Y];
                if(figure != null)
                {
                    _board.Move(figure, log.To.X, log.To.Y);
                }
            }
            showFigures();
            ClearFigures(ElementIntrfase.SupportInfo);
            TLogs.Text = $"Scope {_board.Figures.Score(FigureColor.White) - _board.Figures.Score(FigureColor.Black)}";
        }
    }
}
