using System;

class Program
{
    static void Main()
    {
        string modelo = "X-Explorer";
        int capacidadCarga = 5000;
        float nivelCombustible = 75.5f;
        bool motorSaltoActivo = true;

        Console.WriteLine("Modelo: " + modelo +
                          " | Capacidad de carga: " + capacidadCarga +
                          " | Nivel de combustible: " + nivelCombustible +
                          " | Motor de salto activo: " + motorSaltoActivo);

        Console.WriteLine();

        short sensoresActivos = 128;
        int registroProcesador = sensoresActivos;
        double precisionTotal = registroProcesador;

        Console.WriteLine("Precision total: " + precisionTotal);

        Console.WriteLine();

        double energiaGenerada = 987.65;
        int energiaLimitada = (int)energiaGenerada;

        Console.WriteLine("Energia generada: " + energiaGenerada);
        Console.WriteLine("Energia limitada: " + energiaLimitada);

        Console.WriteLine();

        Console.Write("Ingrese la distancia al planeta más cercano: ");
        string entradaRadar = Console.ReadLine();

        int distancia = int.Parse(entradaRadar);
        int resultadoFinal = distancia + 100;

        Console.WriteLine("Distancia con margen de seguridad: " + resultadoFinal);

        Console.WriteLine();

        string señalOxigeno = "true";
        bool oxigenoActivo = Convert.ToBoolean(señalOxigeno);

        string temperaturaCabina = "22.8";
        double temperatura = Convert.ToDouble(temperaturaCabina);

        Console.WriteLine("Oxigeno activo: " + oxigenoActivo);
        Console.WriteLine("Temperatura cabina: " + temperatura);

        Console.WriteLine();

        double velocidadLuz = 299792.458;

        string velocidadTexto = velocidadLuz.ToString();
        string velocidadFormato = velocidadLuz.ToString("N3");

        Console.WriteLine("Velocidad normal: " + velocidadTexto);
        Console.WriteLine("Velocidad formateada: " + velocidadFormato);

        Console.WriteLine();

        Console.Write("Ingrese el precio por Galón de Litio: ");
        string precioTexto = Console.ReadLine();

        double precio = Convert.ToDouble(precioTexto);
        double impuesto = precio * 0.12;
        double costoTotal = precio + impuesto;

        int costoFinal = (int)costoTotal;

        Console.WriteLine("El costo final de suministro es: " + costoFinal);

        Console.WriteLine();

        Console.WriteLine("⢀⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀");
        Console.WriteLine("⢻⣿⡗⢶⣤⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣠⣄");
        Console.WriteLine("⠀⢻⣇⠀⠈⠙⠳⣦⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣤⠶⠛⠋⣹⣿⡿");
        Console.WriteLine("⠀⠀⠹⣆⠀⠀⠀⠀⠙⢷⣄⣀⣀⣀⣤⣤⣤⣄⣀⣴⠞⠋⠉⠀⠀⠀⢀⣿⡟⠁");
        Console.WriteLine("⠀⠀⠀⠙⢷⡀⠀⠀⠀⠀⠉⠉⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⡾⠋⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠈⠻⡶⠂⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⣠⡾⠋⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⣼⠃⠀⢠⠒⣆⠀⠀⠀⠀⠀⠀⢠⢲⣄⠀⠀⠀⢻⣆⠀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⢰⡏⠀⠀⠈⠛⠋⠀⢀⣀⡀⠀⠀⠘⠛⠃⠀⠀⠀⠈⣿⡀⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⣾⡟⠛⢳⠀⠀⠀⠀⠀⣉⣀⠀⠀⠀⠀⣰⢛⠙⣶⠀⢹⣇⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⢿⡗⠛⠋⠀⠀⠀⠀⣾⠋⠀⢱⠀⠀⠀⠘⠲⠗⠋⠀⠈⣿⠀⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠘⢷⡀⠀⠀⠀⠀⠀⠈⠓⠒⠋⠀⠀⠀⠀⠀⠀⠀⠀⠀⢻⡇⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠈⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⣧⠀⠀⠀");
        Console.WriteLine("⠀⠀⠀⠀⠀⠈⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠉⠁⠀⠀⠀");

        Console.WriteLine();
        Console.Write("¿Qué te gustaría o qué harás el 14 de febrero?: ");
        string planFebrero = Console.ReadLine();

        Console.WriteLine("Mensaje de misión registrado: " + planFebrero);

        Console.ReadKey();
    }
}