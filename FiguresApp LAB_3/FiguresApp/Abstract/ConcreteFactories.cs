using System.Windows.Media;

namespace FiguresApp
{
    public class RedFactory : ColorFactory { public RedFactory() : base(Brushes.Red) { } }
    public class BlueFactory : ColorFactory { public BlueFactory() : base(Brushes.Blue) { } }
    public class GreenFactory : ColorFactory { public GreenFactory() : base(Brushes.Green) { } }
}