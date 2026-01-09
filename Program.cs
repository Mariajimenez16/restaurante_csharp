using System;

class RestauranteSystem
{
    static void Main()
    {
        // Variables para almacenar la información del pedido
        string nombreCliente;
        string sedeSeleccionada;
        string tipoComidaSeleccionada;
        int opcionSede;
        int opcionComida;
        
        // PASO 1: Bienvenida y captura del nombre
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("   BIENVENIDO AL RESTAURANTE ALEXITA");
        Console.WriteLine("═══════════════════════════════════════\n");
        
        Console.Write("Por favor, ingresa tu nombre: ");
        nombreCliente = Console.ReadLine();
        
        // PASO 2: Saludo personalizado y selección de sede
        Console.WriteLine($"\n¡Hola {nombreCliente}! Es un placer atenderte.");
        Console.WriteLine("\n--- SELECCIÓN DE SEDE ---");
        Console.WriteLine("1. Medellín");
        Console.WriteLine("2. Envigado");
        Console.WriteLine("3. Sabaneta");
        Console.WriteLine("4. Bello");
        Console.Write("\nSelecciona tu sede (1-4): ");
        
        opcionSede = int.Parse(Console.ReadLine());
        
        // Switch para procesar la sede seleccionada
        switch (opcionSede)
        {
            case 1:
                sedeSeleccionada = "Medellín";
                break;
            case 2:
                sedeSeleccionada = "Envigado";
                break;
            case 3:
                sedeSeleccionada = "Sabaneta";
                break;
            case 4:
                sedeSeleccionada = "Bello";
                break;
            default:
                sedeSeleccionada = "Sede no válida";
                Console.WriteLine("\nOpción no válida. Por favor reinicia el programa.");
                return; // Termina el programa si la opción no es válida
        }
        
        // PASO 3: Confirmación de sede y menú de comida
        Console.WriteLine($"\n{nombreCliente}, has seleccionado la sede: {sedeSeleccionada}");
        Console.WriteLine("\n--- MENÚ DE COMIDAS ---");
        Console.WriteLine("1. Comida Rápida");
        Console.WriteLine("2. Comida Asiática");
        Console.WriteLine("3. Comida Mexicana");
        Console.WriteLine("4. Comida Tradicional de Medellín");
        Console.Write("\nSelecciona el tipo de comida (1-4): ");
        
        opcionComida = int.Parse(Console.ReadLine());
        
        // Switch para procesar el tipo de comida seleccionada
        switch (opcionComida)
        {
            case 1:
                tipoComidaSeleccionada = "Comida Rápida";
                Console.WriteLine("\n--- PLATOS DISPONIBLES ---");
                Console.WriteLine("• Hamburguesa clásica - $15,000");
                Console.WriteLine("• Pizza personal - $18,000");
                Console.WriteLine("• Hot dog especial - $12,000");
                Console.WriteLine("• Alitas picantes - $20,000");
                break;
                
            case 2:
                tipoComidaSeleccionada = "Comida Asiática";
                Console.WriteLine("\n--- PLATOS DISPONIBLES ---");
                Console.WriteLine("• Sushi variado - $35,000");
                Console.WriteLine("• Ramen japonés - $28,000");
                Console.WriteLine("• Arroz chino - $22,000");
                Console.WriteLine("• Pad Thai - $25,000");
                break;
                
            case 3:
                tipoComidaSeleccionada = "Comida Mexicana";
                Console.WriteLine("\n--- PLATOS DISPONIBLES ---");
                Console.WriteLine("• Tacos al pastor - $24,000");
                Console.WriteLine("• Burritos - $26,000");
                Console.WriteLine("• Quesadillas - $20,000");
                Console.WriteLine("• Enchiladas - $23,000");
                break;
                
            case 4:
                tipoComidaSeleccionada = "Comida Tradicional de Medellín";
                Console.WriteLine("\n--- PLATOS DISPONIBLES ---");
                Console.WriteLine("• Bandeja Paisa - $32,000");
                Console.WriteLine("• Sancocho antioqueño - $28,000");
                Console.WriteLine("• Mondongo - $25,000");
                Console.WriteLine("• Arepa de chócolo - $15,000");
                break;
                
            default:
                tipoComidaSeleccionada = "Tipo de comida no válido";
                Console.WriteLine("\nOpción no válida. Por favor reinicia el programa.");
                return;
        }
        
        // PASO 4: Resumen del pedido
        Console.WriteLine("\n═══════════════════════════════════════");
        Console.WriteLine("        RESUMEN DE TU ORDEN");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($"Cliente: {nombreCliente}");
        Console.WriteLine($"Sede: {sedeSeleccionada}");
        Console.WriteLine($"Tipo de comida: {tipoComidaSeleccionada}");
        Console.WriteLine("═══════════════════════════════════════");
        
        Console.WriteLine($"\n¡Gracias {nombreCliente}! Tu pedido ha sido registrado.");
        Console.WriteLine("Nuestro equipo en la sede de " + sedeSeleccionada + " lo preparará pronto.");
        
        // PASO 5: Mantener la consola abierta
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
