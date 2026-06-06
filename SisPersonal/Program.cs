using espacioEmpleado;
Empleado[] empleados = new Empleado[3];


for (int i = 0; i < empleados.Length; i++)
{
    empleados[i] = new Empleado();
    Console.WriteLine($"-----Datos del Empleado [{i+1}]------");
    Console.WriteLine("Nombre:");
    empleados[i].Nombre = controlTxt();
    Console.WriteLine("\nApellido:");
    empleados[i].Apellido = controlTxt();
    Console.WriteLine("ingrese fecha de nacimiento (DD/MM/AAA):");
    empleados[i].FechaNac = controlFecha();
    
}



string controlTxt()
{
    string? txt;
    do
    {
        txt = Console.ReadLine();
        if(string.IsNullOrWhiteSpace(txt))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
            Console.WriteLine("Error!!!");
            Console.ResetColor();//vuelve al color original
            Console.WriteLine("Ingrese nuevamente: ");
        }
   }while(string.IsNullOrWhiteSpace(txt));//es true: si el texto ingresado es NULL, Vacio o si solo contiene espacio

    return txt;
}

DateTime controlFecha()
{
    DateTime fecha;
    DateTime fechaLimite = DateTime.Today.AddYears(-18);
    int condicion = 0;
    do
    {
        if(DateTime.TryParse(Console.ReadLine(), out fecha))
        {
            if(fecha > fechaLimite)//si la persona nacio despues de la fecha limite es menor de edad
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
                Console.WriteLine("Error!!! El Empleado debe ser mayor de edad");
                Console.ResetColor();//vuelve al color original
                Console.WriteLine("Ingrese nuevamente la Fecha en format DD/MM/AAAA:");
            }else
                condicion = 1;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
            Console.WriteLine("Error!!! debe ingresar una fecha.");
            Console.ResetColor();//vuelve al color original
            Console.WriteLine("Ingrese nuevamente la Fecha en format DD/MM/AAAA:");
        }
    } while (condicion == 0);

    return fecha;
}