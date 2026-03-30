Console.ForegroundColor = ConsoleColor.Cyan;
Console.BackgroundColor = ConsoleColor.Black;

//PROGRAMA QUE PIDE AL USUARIO LA CANTIDAD DE HORAS TRABAJADAS
// POR UN EMPEADO Y SU SALARIO POR HORA
// CALCULA EL SUELDO Y EL IMPUESTO QUE SE DESCUENTA

Console.Write("Escribe las horas trabajadas> ");
int horasTrabajadas = int.Parse(Console.ReadLine());

Console.Write("Escribe el salaraio por hora> $");
double salarioPorHora = double.Parse(Console.ReadLine());

//Calcular el sueldo

double sueldo = salarioPorHora * horasTrabajadas;

double impuesto;

//SI EL SUELDO ES MAYOR QUE 10,000

if (sueldo > 10000)
{
    impuesto = sueldo * 0.15;
}else
{
    //SI NO, LE RETENEMOS EL 5%
    impuesto = sueldo * 0.05;
}

double sueldoNeto = sueldo - impuesto;

Console.WriteLine("Las horas trabajadas son: " + horasTrabajadas);
Console.WriteLine("El salario por hora es: " + salarioPorHora);
Console.WriteLine("El sueldo total es: " + sueldo);
Console.WriteLine("Impuestos retenidos: " + impuesto);
Console.WriteLine("El sueldo neto es: " + sueldoNeto);