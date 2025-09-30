using System;

namespace SvetAndZakaz
{
    enum Light { Red, Yellow, Green }
    enum Status { New, Processing, Shipped, Delivered }

    class Program
    {
        static void Main(string[] args)
        {
            var currentLight = Light.Green;
            Console.WriteLine($"Текущий цвет светофора: {currentLight}");

            var nextLight = (currentLight == Light.Green) ? Light.Red :
                            (currentLight == Light.Red) ? Light.Yellow : Light.Green;

            Console.WriteLine($"Следующий цвет светофора: {nextLight}.");

            var orderStatus = Status.New;
            Console.WriteLine($"Статус заказа: {orderStatus}");

            Console.WriteLine(orderStatus == Status.New || orderStatus == Status.Processing
                ? "Заказ можно отменить."
                : "Заказ нельзя отменить.");
        }
    }
}
