using System;

try
{
    Console.WriteLine(new RouteTests().RunToSummary());
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
