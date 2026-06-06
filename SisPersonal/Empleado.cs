namespace espacioEmpleado;

public class Empleado()
{
    private string? nombre;
    private string? apellido;
    private DateTime fechaNac;
    private char estadoCivil;
    private double sueldoBasico;
    private DateTime fechaIngresoEmpresa;
    private Cargos cargo;

    //propiedades
    public string? Nombre { get => nombre; set => nombre = value; }
    public string? Apellido { get => apellido; set => apellido = value; }
    public DateTime FechaNac { get => fechaNac; set => fechaNac = value; }
    public char EstadoCivil { get => estadoCivil; set => estadoCivil = value; }
    public double SueldoBasico { get => sueldoBasico; set => sueldoBasico = value; }
    public DateTime FechaIngresoEmpresa { get => fechaIngresoEmpresa; set => fechaIngresoEmpresa = value; }
    private Cargos Cargo { get => cargo; set => cargo = value; }

    //metodos
    public int antiguedad()
    {
        return DateTime.Now.Year - fechaIngresoEmpresa.Year;
    }

    public int edadEmpleado()
    {
        return DateTime.Now.Year - fechaNac.Year;
    }

    public int añosFaltantesParaJubilacion()
    {
        int edad = edadEmpleado();
        if(edad > 65)
            return 0;
        else
            return 65 - edad;
    }

    public double salario()
    {
        int antig = antiguedad();
        double add;

        //si la antiguedad es menor a 20 años el adicional es el 1% x año de antiguedad
        if(antig <= 20)//i
            add = sueldoBasico + antig * 0.01;
        else//si la antiguedad supera los 20 años entonces el adicional es el 25% de su sueldo
            add = sueldoBasico + 0.25;

        //si ademas tiene un cargo al adicional le agregamos el 50% del adicional
        if(cargo == Cargos.Ingeniero || cargo == Cargos.Especialista)//ii
            add = add * 1.5;

        //y si esta casado le agrega 150k
        if(estadoCivil == 'C' || estadoCivil == 'c')//iii
            add = add + 150000;


        return sueldoBasico + add;
    }
    enum Cargos
    {
        Auxiliar,
        Administrativo,
        Ingeniero,
        Especialista,
        Investigador
    }
}