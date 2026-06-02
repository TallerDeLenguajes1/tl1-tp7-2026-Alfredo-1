using EspacioCalculadora;

Calculadora miCalculadora = new Calculadora();
int condicion=0, operacion, numero=0;
Console.WriteLine("\n----CALCULADORA----\n\n");
do
{
    Console.WriteLine("\n1.---Sumar---");
    Console.WriteLine("2.---Restar---");
    Console.WriteLine("3.---Multiplicar--");
    Console.WriteLine("4.---Dividir---");
    Console.WriteLine("5.---Finalizar---");
    Console.WriteLine("\nIngrese una opcion: ");
    if(int.TryParse(Console.ReadLine(), out operacion) && operacion > 0 && operacion <= 5)
    {
        if (operacion != 5)//si es igual a 5 ignora este bloque y solamente limpia, y da valor 5 a la condicion
        {
            do
            Console.WriteLine("Ingrese numero: ");
            while(!int.TryParse(Console.ReadLine(), out numero));
        }
        switch (operacion)
        {
            case 1:
                miCalculadora.Sumar(numero);
            break;
            case 2:
                miCalculadora.Restar(numero);
            break;
            case 3:
                miCalculadora.Multiplicar(numero);
            break;
            case 4:
                miCalculadora.Dividir(numero);
            break;
            case 5:
                miCalculadora.Limpiar();
                condicion = 5;
            break;
            default:
            break;
        }
        Console.WriteLine($"\nResultado: ---[{miCalculadora.Resultado}]---\n");
    }
    else
        Console.WriteLine("Entrada incorrecta\n");
}while(condicion != 5);
Console.WriteLine("\n===Fin del programa Calculadora===\n");
