
class signosMatematicos
{
    static void Main(string[] args)
    {
        Console.WriteLine("¿Cuántos números desea ingresar?");
        int cantidad = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine("Digite un número entero:");
            int numeroUsuario = Convert.ToInt32(Console.ReadLine());

            if (numeroUsuario > 0)
            {
                Console.WriteLine("El número es positivo");
            }
            else if (numeroUsuario < 0)
            {
                Console.WriteLine("El número es negativo");
            }
            else
            {
                Console.WriteLine("El número es cero");
            }
        }
    }
}