using espacioEmpleado;

Empleado[] empleados = new Empleado[3];


for (int i = 0; i < empleados.Length; i++)
{
    empleados[i] = new Empleado();
    Console.WriteLine($"\n\n-----Datos del Empleado [{i+1}]------\n");
    Console.WriteLine("Nombre:");
    empleados[i].Nombre = controlTxt();
    Console.WriteLine("\nApellido:");
    empleados[i].Apellido = controlTxt();
    Console.WriteLine("\ningrese fecha de nacimiento (DD/MM/AAA):");
    empleados[i].FechaNac = controlFechaMayorDeEdad();
    Console.WriteLine("\nIngrese una opcion\n 'C'.casado\n'S'.soltero");
    empleados[i].EstadoCivil = controlChar();
    Console.WriteLine("\ningrese fecha de ingreso a la empresa (DD/MM/AAA):");
    empleados[i].FechaIngresoEmpresa = controlFecha();
    Console.WriteLine("\ningrese sueldo basico:");
    empleados[i].SueldoBasico = controlSueldo();
    Console.WriteLine("\nSeleccione Cargo");
    empleados[i].Cargo = ingresarCargo();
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

DateTime controlFechaMayorDeEdad()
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

char controlChar()
{
    char letra;
    do
    {
        letra = Console.ReadKey().KeyChar;//guarda el caracter presionado por el usuario
        Console.WriteLine();//salto de linea para limpiar la consola
        letra = char.ToUpper(letra);
        if(letra != 'C' && letra != 'S')
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
            Console.WriteLine("\nError!!!");
            Console.ResetColor();//vuelve al color original
            Console.WriteLine("Ingrese una opcion correcta:");
        }
    } while (letra !='C' && letra !='S');//repite mientras la letra ingresada no sea C ni S
    return letra;
}

DateTime controlFecha()//controla que la fecha sea correcta
{
   DateTime fecha;
    int condicion = 0;
    do
    {
        if(DateTime.TryParse(Console.ReadLine(), out fecha))
        {
            if(fecha.Date > DateTime.Today)//controla que la fecha a ingresas sea de hoy o mas antigua
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
                Console.WriteLine("Error!!!");
                Console.ResetColor();//vuelve al color original
                Console.WriteLine("Ingrese la Fecha en formato DD/MM/AAAA:");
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

double controlSueldo()
{
    double sueldo;
    int condicion = 0;
    do
    {
       if(!double.TryParse(Console.ReadLine(), out sueldo) || sueldo < 0)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
            Console.WriteLine("\nError!!!");
            Console.ResetColor();//vuelve al color original
            Console.WriteLine("\nIngrese el sueldo nuevamente:");
        }else 
            condicion = 1;

    }while(condicion == 0);
    return sueldo;
}

Cargos ingresarCargo()
{
    int opcion;
    Console.WriteLine("0.Auxiliar\n1.Administrativo\n2.Ingeniero\n3.Especialista\n4.Investigador\n\nIngrese una opcion: ");
    while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 0 || opcion > 4)
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
        Console.WriteLine("\nError!!!");
        Console.ResetColor();//vuelve al color original
        Console.WriteLine("\nIngrese una opcion valida:");
    }
    return (Cargos)opcion;
}