Console.WriteLine("Input your X coordinate");

decimal X = Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("Input your Y coordinate");

decimal Y = Convert.ToDecimal(Console.ReadLine());

if (X > 0 && Y > 0)
    Console.WriteLine($"The coordinate point ({X},{Y}) Lies in the First quadrant");

else if (X < 0 && Y > 0)

    Console.WriteLine($"The coordinate point ({X},{Y}) Lies in the Second quadrant");

else if (X < 0 && Y < 0 )

    Console.WriteLine($"The coordinate point ({X},{Y}) Lies in the Third quadrant");

else

    Console.WriteLine($"The coordinate point ({X},{Y}) Lies in the Fourth quadrant");
