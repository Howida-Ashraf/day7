namespace day7
{
    internal class Program
    {

        class Car
        {
            public int Id { get; set; }
            public string Brand { get; set; }
            public double Price { get; set; }

            // 1. Default ctor
            public Car()
            {
                Id = 0; Brand = "Unknown"; Price = 0;
            }

            // 2. ctor with one param
            public Car(int id)
            {
                Id = id;
            }

            // 3. ctor with two params
            public Car(int id, string brand)
            {
                Id = id; Brand = brand;
            }

            // 4. ctor with all params
            public Car(int id, string brand, double price)
            {
                Id = id; Brand = brand; Price = price;
            }


            class Parent
            {
                public int X { get; set; }
                public int Y { get; set; }

                public Parent(int x, int y)
                {
                    X = x; Y = y;
                }
            }
            class Child : Parent
            {
                public int Z { get; set; }

                public Child(int x, int y, int z) : base(x, y)
                {
                    Z = z;
                }
            }

            class Parent
            {
                public int X, Y;
                public Parent(int x, int y) { X = x; Y = y; }
                public virtual int Product() => X * Y;
            }

            class Child : Parent
            {
                public int Z;
                public Child(int x, int y, int z) : base(x, y) { Z = z; }

                // using new
                public new int Product() => X * Y * Z;

                // using override
                public override int Product() => (X + Y) * Z;
                class Parent
                {
                    public int X, Y;
                    public Parent(int x, int y) { X = x; Y = y; }
                    public override string ToString() => $"({X}, {Y})";
                }

                class Child : Parent
                {
                    public int Z;
                    public Child(int x, int y, int z) : base(x, y) { Z = z; }
                    public override string ToString() => $"({X}, {Y}, {Z})";
                }

            }
            interface IShape
            {
                double Area { get; }
                void Draw();
            }

            class Rectangle : IShape
            {
                public double Width, Height;
                public Rectangle(double w, double h) { Width = w; Height = h; }
                public double Area => Width * Height;
                public void Draw() => Console.WriteLine("Drawing Rectangle");
            }


        }
        static void Main(string[] args)
        {
                /*

                Car c1 = new Car();
                Car c2 = new Car(101);
                Car c3 = new Car(102, "BMW");
                Car c4 = new Car(103, "Audi", 50000);

                Console.WriteLine($"{c1.Id}, {c1.Brand}, {c1.Price}");
                Console.WriteLine($"{c2.Id}, {c2.Brand}");
                Console.WriteLine($"{c3.Id}, {c3.Brand}");
                Console.WriteLine($"{c4.Id}, {c4.Brand}, {c4.Price}");
                */
            }
    }
}
