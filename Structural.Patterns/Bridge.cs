namespace Structural
{
    interface IRenderer
    {
        void RenderCircle(float radius);
        void RenderRectangle(float width, float height);
    }

    class VectorRenderer : IRenderer
    {
        public void RenderCircle(float radius)
        {
            Console.WriteLine($"Drawing a circle of radius {radius} using VECTOR rendering.");
        }

        public void RenderRectangle(float width, float height)
        {
            Console.WriteLine($"Drawing a rectangle {width}x{height} using VECTOR rendering.");
        }
    }

    class RasterRenderer : IRenderer
    {
        public void RenderCircle(float radius)
        {
            Console.WriteLine($"Drawing pixels for a circle of radius {radius} (RASTER).");
        }

        public void RenderRectangle(float width, float height)
        {
            Console.WriteLine($"Drawing pixels for a rectangle {width}x{height} (RASTER).");
        }
    }

    abstract class ShapeBridge
    {
        protected IRenderer _renderer;

        public ShapeBridge(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public abstract void Draw();
    }

    class Circle : ShapeBridge
    {
        private readonly float _radius;

        public Circle(IRenderer renderer, float radius) : base(renderer)
        {
            _radius = radius;
        }

        public override void Draw()
        {
            _renderer.RenderCircle( _radius );
        }
    }

    class Rectangle : ShapeBridge
    {
        private readonly float _width;
        private readonly float _height;

        public Rectangle(IRenderer renderer, float width, float height) : base(renderer)
        {
            _height = height;
            _width = width;
        }

        public override void Draw()
        {
            _renderer.RenderRectangle( _width, _height );
        }
    }

    //class Bridge
    //{
    //    static void Main()
    //    {
    //        IRenderer vector = new VectorRenderer();
    //        IRenderer raster = new RasterRenderer();

    //        ShapeBridge circle1 = new Circle(vector, 5);
    //        ShapeBridge circle2 = new Circle(raster, 5);

    //        ShapeBridge rectangle1 = new Rectangle(vector, 10, 4);
    //        ShapeBridge rectangle2 = new Rectangle(raster, 10, 4);

    //        circle1.Draw();     // Vector
    //        circle2.Draw();     // Raster
    //        rectangle1.Draw();  // Vector
    //        rectangle2.Draw();  // Raster
    //    }
    //}
}
