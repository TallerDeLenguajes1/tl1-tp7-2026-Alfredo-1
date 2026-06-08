using System.Runtime.InteropServices;
using espacioEmpleado;



Empleado[] empleados = new Empleado[3];
cargarDatosEmpleados(3);
double montoTotal = obtenerMontoTotal();
Console.WriteLine($"\n\nEl Monto Total es: ${montoTotal}\n");
Console.WriteLine("\n---EL Empleado proximo a jubilarse es---\n\n");
empleadoProxAJubilacion();
Console.WriteLine("\n\nFin del Programa\n\n");


string controlTxt()
{
    string? txt;
    do
    {
        txt = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(txt))
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
            Console.WriteLine("Error!!!");
            Console.ResetColor();//vuelve al color original
            Console.WriteLine("Ingrese nuevamente: ");
        }
    } while (string.IsNullOrWhiteSpace(txt));//es true: si el texto ingresado es NULL, Vacio o si solo contiene espacio

    return txt;
}

DateTime controlFechaMayorDeEdad()
{
    DateTime fecha;
    DateTime fechaLimite = DateTime.Today.AddYears(-18);
    int condicion = 0;
    do
    {
        if (DateTime.TryParse(Console.ReadLine(), out fecha))
        {
            if (fecha > fechaLimite)//si la persona nacio despues de la fecha limite es menor de edad
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
                Console.WriteLine("Error!!! El Empleado debe ser mayor de edad");
                Console.ResetColor();//vuelve al color original
                Console.WriteLine("Ingrese nuevamente la Fecha en format DD/MM/AAAA:");
            }
            else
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
        if (letra != 'C' && letra != 'S')
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
            Console.WriteLine("\nError!!!");
            Console.ResetColor();//vuelve al color original
            Console.WriteLine("Ingrese una opcion correcta:");
        }
    } while (letra != 'C' && letra != 'S');//repite mientras la letra ingresada no sea C ni S
    return letra;
}

DateTime controlFecha(DateTime fechaNacimiento)//controla que la fecha sea correcta
{
    DateTime fecha;
    DateTime fechaMayorEdad = fechaNacimiento.AddYears(18);//la fecha exacta donde la persona cumplio 18 años
    int condicion = 0;
    do
    {
        if (DateTime.TryParse(Console.ReadLine(), out fecha))//controla que se ingrese una fecha en formato correcto
        {
            if (fecha.Date > DateTime.Today)//controla que la fecha a ingresas sea de hoy o mas antigua
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
                Console.WriteLine("Error!!! La fecha ingresada no puede ser mayor al dia de hoy");
                Console.ResetColor();//vuelve al color original
                Console.WriteLine("\nIngrese la Fecha en formato DD/MM/AAAA:");
            }else if (fecha < fechaMayorEdad)//controla que la persona al ingresar a la empresa sea mayor de edad
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
                Console.WriteLine("Error!!! El empleado debia ser mayor de edad");
                Console.ResetColor();//vuelve al color original
                Console.WriteLine("\nIngrese la Fecha en formato DD/MM/AAAA:");
            }
            else
                condicion = 1;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
            Console.WriteLine("Error en el formato!!! debe ingresar una fecha real.");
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
        if (!double.TryParse(Console.ReadLine(), out sueldo) || sueldo < 0)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;//cambia el color de fuente
            Console.WriteLine("\nError!!!");
            Console.ResetColor();//vuelve al color original
            Console.WriteLine("\nIngrese el sueldo nuevamente:");
        }
        else
            condicion = 1;

    } while (condicion == 0);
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

void cargarDatosEmpleados(int cantidadEmpleados)
{
    for (int i = 0; i < cantidadEmpleados; i++)
    {
        empleados[i] = new Empleado();
        Console.WriteLine($"\n\n-----Datos del Empleado [{i + 1}]------\n");
        Console.WriteLine("Nombre:");
        empleados[i].Nombre = controlTxt();
        Console.WriteLine("\nApellido:");
        empleados[i].Apellido = controlTxt();
        Console.WriteLine("\ningrese fecha de nacimiento (DD/MM/AAA):");
        empleados[i].FechaNac = controlFechaMayorDeEdad();
        Console.WriteLine("\nIngrese una opcion\n 'C'.casado\n'S'.soltero");
        empleados[i].EstadoCivil = controlChar();
        Console.WriteLine("\ningrese fecha de ingreso a la empresa (DD/MM/AAA):");
        empleados[i].FechaIngresoEmpresa = controlFecha(empleados[i].FechaNac);
        Console.WriteLine("\ningrese sueldo basico:");
        empleados[i].SueldoBasico = controlSueldo();
        Console.WriteLine("\nSeleccione Cargo");
        empleados[i].Cargo = ingresarCargo();
    }
}

static void MostrarEmpleado(Empleado empleado)
    {
        Console.WriteLine($"Nombre: {empleado.Nombre}");
        Console.WriteLine($"Apellido: {empleado.Apellido}");
        Console.WriteLine($"Fecha de nacimiento: {empleado.FechaNac.ToShortDateString()}");//funcion que muestra la fecha omitiendo la hora
        Console.WriteLine($"Edad: {empleado.edadEmpleado()} años");
        Console.WriteLine($"Estado civil: {empleado.EstadoCivil}");
        Console.WriteLine($"Fecha de ingreso: {empleado.FechaIngresoEmpresa.ToShortDateString()}");
        Console.WriteLine($"Antigüedad: {empleado.antiguedad()} años");
        Console.WriteLine($"Años para jubilarse: {empleado.añosFaltantesParaJubilacion()}");
        Console.WriteLine($"Sueldo básico: ${empleado.SueldoBasico}");
        Console.WriteLine($"Cargo: {empleado.Cargo}");
        Console.WriteLine($"Salario: ${empleado.salario()}");
    }

double obtenerMontoTotal()
{
    double montoTotal = 0;
    foreach (Empleado empl in empleados)
    {
        montoTotal += empl.salario();
    }
    return montoTotal;
}

void empleadoProxAJubilacion()
{
    Empleado empleadoProx = empleados[0];
    int minAnios = empleadoProx.añosFaltantesParaJubilacion();//asumimos que el primer empleado es el que tiene menos años para jubilarse

    foreach (Empleado empl in empleados)
    {
        int aniosActuales = empl.añosFaltantesParaJubilacion();
        if (aniosActuales < minAnios)//si encontramos a alguien que le falte menos años
        {
            minAnios = aniosActuales;//actualizamos la nueva cantidad minima de años para jubilarse
            empleadoProx = empl;//es el nuevo empleado a jubilarse
        }
    }
    MostrarEmpleado(empleadoProx);
}