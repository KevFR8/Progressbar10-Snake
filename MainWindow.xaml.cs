using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PB95_Worm
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly Dictionary<GridValue, ImageSource> gridValToImage = new();

        private readonly int rows = 12, cols = 19;
        private readonly Image[,] gridImages;
        private GameState gameState;
        private bool gameRunning;

        private Themes themesWindow;

        private readonly Dictionary<Direction, int> dirRotation = new()
        {

            { Direction.Up, 0 },
            { Direction.Down, 180 },
            { Direction.Right, 90 },
            { Direction.Left, 270 }

        };

        public MainWindow()
        {
            InitializeComponent();

            Images.ThemeChanged += OnThemeChanged;

            UpdateImageDictionary();

            gridImages = SetupGrid();
            gameState = new GameState(rows, cols);
        }

        private void OnThemeChanged()
        {
            UpdateImageDictionary();
            Draw(); 
        }

        private void UpdateImageDictionary()
        {
            gridValToImage[GridValue.Empty] = Images.Empty;
            gridValToImage[GridValue.Worm] = Images.Body;
            gridValToImage[GridValue.Food] = Images.Food;
        }

        public void ApplyThemeBackground(Color color)
        {
            Background = new SolidColorBrush(color);
        }

        private async Task RunGame()
        {

            gameState = new GameState(rows, cols);

            Draw();
            Overlay.Visibility = Visibility.Hidden;
            await GameLoop();
            await ShowGameOver();
        }

        private async void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Overlay.Visibility == Visibility.Visible)
            {
                e.Handled = true;
            }

                if (!gameRunning)
                {
                    gameRunning = true;
                    await RunGame();
                    gameRunning = false;
                }
        }

        private async void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameState.GameOver)
            {
                return;
            }

            switch (e.Key)
            {
                case Key.Left:
                    gameState.ChangeDirection(Direction.Left);
                    break;
                case Key.Right:
                    gameState.ChangeDirection(Direction.Right);
                    break;
                case Key.Up:
                    gameState.ChangeDirection(Direction.Up);
                    break;
                case Key.Down:
                    gameState.ChangeDirection(Direction.Down);
                    break;
            }
        }

        private async Task GameLoop()
        {
            while (!gameState.GameOver)
            {
                await Task.Delay(gameState.SnakeSpeed);
                gameState.Move();
                Draw();
            }
        }

        private Image[,] SetupGrid()
        {
            Image[,] images = new Image[rows, cols];

            GameGrid.Rows = rows;
            GameGrid.Columns = cols;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Image image = new Image
                    {
                        Source = Images.Empty,
                        RenderTransformOrigin = new Point(0.5, 0.5),
                        Stretch = Stretch.Uniform,
                        HorizontalAlignment = HorizontalAlignment.Stretch,
                        VerticalAlignment = VerticalAlignment.Stretch
                    };

                    images[r, c] = image;
                    GameGrid.Children.Add(image);
                }
            }

            return images;
        }

        private void Draw()
        {
            DrawGrid();
            DrawSnakeHead();
            ScoreText.Text = $"Score {gameState.Score}";
        }

        private void DrawGrid()
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    GridValue gridVal = gameState.Grid[r, c];
                    gridImages[r, c].Source = gridValToImage[gridVal];
                    gridImages[r, c].RenderTransform = Transform.Identity;
                }
            }
        }
        
        private void DrawSnakeHead()
        {
            Position headPos = gameState.HeadPosition();
            Image image = gridImages[headPos.Row, headPos.Col];
            image.Source = Images.Head;

            int rotation = dirRotation[gameState.Dir];
            image.RenderTransform = new RotateTransform(rotation);
        }

        private async Task DrawDeadSnake()
        {
            List<Position> positions = new List<Position>(gameState.WormPositions());

            for (int i = 0; i < positions.Count; i++)
            {
                Position pos = positions[i];
                ImageSource source = (i == 0) ? Images.DeadHead : Images.DeadBody;
                gridImages[pos.Row, pos.Col].Source = source;
                await Task.Delay(50);

            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (themesWindow == null)
            {
                themesWindow = new Themes();

                themesWindow.Closed += (s, args) =>
                {
                    themesWindow = null;
                };

                themesWindow.Show();
            }
            else
            {
                if (themesWindow.WindowState == WindowState.Minimized)
                    themesWindow.WindowState = WindowState.Normal;

                themesWindow.Activate();
            }
        }

        private async Task ShowGameOver()
        {
            await DrawDeadSnake();
            await Task.Delay(1000);
            Overlay.Visibility = Visibility.Visible;
            OverlayText.Text = "PRESS ANY KEY TO START";
            OverlayTextBlock.Text = "This project is not affiliated with Spooky House Studios";
        }
    }
}