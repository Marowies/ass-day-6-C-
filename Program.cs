namespace ass_day_6
{
    struct Point
    {
        public int X;
        public int Y;

        
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Point p1 = new Point();        
            Point p2 = new Point(5, 10);   

            Console.WriteLine(p1);
            Console.WriteLine(p2);
















        }
    }
}
