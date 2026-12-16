
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedValue = 6000m;
decimal monthelyTarget = 120000m;



bool isValid = true;
string errorMessage = "";

if (isValid)
{
    
    decimal netSales = grossSales - returnedValue;
    decimal targetAchievement = netSales / monthlyTarget * 100;

    
    Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
}
else
{
    Console.WriteLine(errorMessage);
}