using System;

namespace my_sort
{
    class Program
    {
        static int Main(string[] args)
        {
            var app = new SortApp(Console.In, Console.Out, Console.Error);
            int exitCode = app.Run(args);
            return exitCode;
        }
    }
}
