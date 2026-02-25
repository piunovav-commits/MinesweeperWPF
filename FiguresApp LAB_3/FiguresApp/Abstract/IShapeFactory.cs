using System.Windows.Shapes;

namespace FiguresApp
{
    public interface IShapeFactory
    {
        Shape CreateCircle();
        Shape CreateSquare();
        Shape CreateTriangle();
    }
}