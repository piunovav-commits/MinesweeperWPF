using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FiguresApp
{
    public abstract class ColorFactory : IShapeFactory
    {
        protected Brush Brush { get; }
        protected ColorFactory(Brush brush) => Brush = brush;

        public Shape CreateCircle() => new Ellipse
        {
            Width = 50,
            Height = 50,
            Fill = Brush,
            Stroke = Brushes.Black,
            StrokeThickness = 1
        };

        public Shape CreateSquare() => new Rectangle
        {
            Width = 50,
            Height = 50,
            Fill = Brush,
            Stroke = Brushes.Black,
            StrokeThickness = 1
        };

        public Shape CreateTriangle() => new Polygon
        {
            Points = new PointCollection { new Point(0, 50), new Point(50, 50), new Point(25, 0) },
            Fill = Brush,
            Stroke = Brushes.Black,
            StrokeThickness = 1
        };
    }
}