using System.Windows.Media;
using System.Windows.Shapes;

namespace FiguresApp
{
    public abstract class ShapeFactory
    {
        protected Color Color { get; }
        protected ShapeFactory(Color color) => Color = color;
        public abstract Shape CreateShape();
    }

    public class CircleFactory : ShapeFactory
    {
        public CircleFactory(Color color) : base(color) { }
        public override Shape CreateShape() => new Ellipse
        {
            Width = 50,
            Height = 50,
            Fill = new SolidColorBrush(Color),
            Stroke = Brushes.Black,
            StrokeThickness = 1
        };
    }

    public class SquareFactory : ShapeFactory
    {
        public SquareFactory(Color color) : base(color) { }
        public override Shape CreateShape() => new Rectangle
        {
            Width = 50,
            Height = 50,
            Fill = new SolidColorBrush(Color),
            Stroke = Brushes.Black,
            StrokeThickness = 1
        };
    }

    public class TriangleFactory : ShapeFactory
    {
        public TriangleFactory(Color color) : base(color) { }
        public override Shape CreateShape() => new Polygon
        {
            Points = new PointCollection { new(0, 50), new(50, 50), new(25, 0) },
            Fill = new SolidColorBrush(Color),
            Stroke = Brushes.Black,
            StrokeThickness = 1
        };
    }
}