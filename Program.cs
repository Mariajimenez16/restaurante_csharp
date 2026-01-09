using System;
using System.Collections.Generic;

class RestauranteSystem
{
    // Clase para representar un plato
    class Plato
    {
        public string Nombre { get; set; }
        public int Precio { get; set; }
        
        public Plato(string nombre, int precio)
        {
            Nombre = nombre;
            Precio = precio;
        }
    }
    
    // Clase para representar un item del pedido
    class ItemPedido
    {
        public Plato Plato { get; set; }
        public int Cantidad { get; set; }
        
        public ItemPedido(Plato plato, int cantidad)
        {
            Plato = plato;
            Cantidad = cantidad;
        }
        
        public int Total()
        {
            return Plato.Precio * Cantidad;
        }
    }
    
    static List<ItemPedido> carrito = new List<ItemPedido>();
    static string nombreCliente;
    static string sedeSeleccionada;
    
    static void Main()
    {
        // PASO 1: Bienvenida y captura del nombre
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("   BIENVENIDO AL RESTAURANTE ALEXITA");
        Console.WriteLine("═══════════════════════════════════════\n");
        
        Console.Write("Por favor, ingresa tu nombre: ");
        nombreCliente = Console.ReadLine();
        
        // PASO 2: Selección de sede
        SeleccionarSede();
        
        // PASO 3: Menú principal
        bool continuarComprando = true;
        while (continuarComprando)
        {
            continuarComprando = MenuPrincipal();
        }
        
        // PASO 4: Confirmación y pago
        if (carrito.Count > 0)
        {
            MostrarResumen();
            if (ConfirmarPedido())
            {
                ProcesarPago();
            }
            else
            {
                Console.WriteLine("\nPedido cancelado. ¡Hasta pronto!");
            }
        }
        else
        {
            Console.WriteLine("\nNo has agregado ningún producto. ¡Hasta pronto!");
        }
        
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
    
    // Método para seleccionar la sede
    static void SeleccionarSede()
    {
        bool sedeValida = false;
        
        while (!sedeValida)
        {
            Console.WriteLine($"\n¡Hola {nombreCliente}! Es un placer atenderte.");
            Console.WriteLine("\n--- SELECCIÓN DE SEDE ---");
            Console.WriteLine("1. Medellín");
            Console.WriteLine("2. Envigado");
            Console.WriteLine("3. Sabaneta");
            Console.WriteLine("4. Bello");
            Console.Write("\nSelecciona tu sede (1-4): ");
            
            try
            {
                int opcionSede = int.Parse(Console.ReadLine());
                
                switch (opcionSede)
                {
                    case 1:
                        sedeSeleccionada = "Medellín";
                        sedeValida = true;
                        break;
                    case 2:
                        sedeSeleccionada = "Envigado";
                        sedeValida = true;
                        break;
                    case 3:
                        sedeSeleccionada = "Sabaneta";
                        sedeValida = true;
                        break;
                    case 4:
                        sedeSeleccionada = "Bello";
                        sedeValida = true;
                        break;
                    default:
                        Console.WriteLine("\n Opción no válida. Intenta de nuevo.");
                        Console.WriteLine("Presiona cualquier tecla para continuar...");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\n Error: Debes ingresar un número. Intenta de nuevo.");
                Console.WriteLine("Presiona cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        
        Console.WriteLine($"\n {nombreCliente}, has seleccionado la sede: {sedeSeleccionada}");
    }
    
    // Menú principal
    static bool MenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($"  Cliente: {nombreCliente} | Sede: {sedeSeleccionada}");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
        Console.WriteLine("1. Comida Rápida");
        Console.WriteLine("2. Comida Asiática");
        Console.WriteLine("3. Comida Mexicana");
        Console.WriteLine("4. Comida Tradicional de Medellín");
        Console.WriteLine("5. Bebidas");
        Console.WriteLine("6. Ver carrito y finalizar pedido");
        Console.Write("\nSelecciona una opción (1-6): ");
        
        try
        {
            int opcion = int.Parse(Console.ReadLine());
            
            switch (opcion)
            {
                case 1:
                    MostrarMenuComidaRapida();
                    return true;
                case 2:
                    MostrarMenuComidaAsiatica();
                    return true;
                case 3:
                    MostrarMenuComidaMexicana();
                    return true;
                case 4:
                    MostrarMenuComidaTradicional();
                    return true;
                case 5:
                    MostrarMenuBebidas();
                    return true;
                case 6:
                    return false; // Salir del loop
                default:
                    Console.WriteLine("\n Opción no válida. Intenta de nuevo.");
                    Console.WriteLine("Presiona cualquier tecla para continuar...");
                    Console.ReadKey();
                    return true;
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("\n Error: Debes ingresar un número. Intenta de nuevo.");
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
            return true;
        }
    }
    
    // Menús de comida
    static void MostrarMenuComidaRapida()
    {
        List<Plato> platos = new List<Plato>
        {
            new Plato("Hamburguesa clásica", 15000),
            new Plato("Pizza personal", 18000),
            new Plato("Hot dog especial", 12000),
            new Plato("Alitas picantes", 20000)
        };
        
        MostrarYSeleccionarPlatos("COMIDA RÁPIDA", platos);
    }
    
    static void MostrarMenuComidaAsiatica()
    {
        List<Plato> platos = new List<Plato>
        {
            new Plato("Sushi variado", 35000),
            new Plato("Ramen japonés", 28000),
            new Plato("Arroz chino", 22000),
            new Plato("Pad Thai", 25000)
        };
        
        MostrarYSeleccionarPlatos("COMIDA ASIÁTICA", platos);
    }
    
    static void MostrarMenuComidaMexicana()
    {
        List<Plato> platos = new List<Plato>
        {
            new Plato("Tacos al pastor", 24000),
            new Plato("Burritos", 26000),
            new Plato("Quesadillas", 20000),
            new Plato("Enchiladas", 23000)
        };
        
        MostrarYSeleccionarPlatos("COMIDA MEXICANA", platos);
    }
    
    static void MostrarMenuComidaTradicional()
    {
        List<Plato> platos = new List<Plato>
        {
            new Plato("Bandeja Paisa", 32000),
            new Plato("Sancocho antioqueño", 28000),
            new Plato("Mondongo", 25000),
            new Plato("Arepa de chócolo", 15000)
        };
        
        MostrarYSeleccionarPlatos("COMIDA TRADICIONAL DE MEDELLÍN", platos);
    }
    
    static void MostrarMenuBebidas()
    {
        List<Plato> bebidas = new List<Plato>
        {
            new Plato("Coca Cola", 4000),
            new Plato("Jugo natural", 6000),
            new Plato("Agua", 3000),
            new Plato("Limonada", 5000),
            new Plato("Cerveza", 8000),
            new Plato("Café", 4500)
        };
        
        MostrarYSeleccionarPlatos("BEBIDAS", bebidas);
    }
    
    // Método genérico para mostrar y seleccionar platos
    static void MostrarYSeleccionarPlatos(string categoria, List<Plato> platos)
    {
        Console.Clear();
        Console.WriteLine($"\n--- {categoria} ---");
        
        for (int i = 0; i < platos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {platos[i].Nombre} - ${platos[i].Precio:N0}");
        }
        
        Console.WriteLine($"{platos.Count + 1}. Volver al menú principal");
        Console.Write($"\nSelecciona un plato (1-{platos.Count + 1}): ");
        
        try
        {
            int opcion = int.Parse(Console.ReadLine());
            
            if (opcion >= 1 && opcion <= platos.Count)
            {
                Plato platoSeleccionado = platos[opcion - 1];
                
                Console.Write($"\n¿Cuántas unidades de {platoSeleccionado.Nombre} deseas? ");
                int cantidad = int.Parse(Console.ReadLine());
                
                if (cantidad > 0)
                {
                    carrito.Add(new ItemPedido(platoSeleccionado, cantidad));
                    Console.WriteLine($"\n {cantidad} x {platoSeleccionado.Nombre} agregado al carrito!");
                }
                else
                {
                    Console.WriteLine("\n La cantidad debe ser mayor a 0.");
                }
                
                Console.WriteLine("Presiona cualquier tecla para continuar...");
                Console.ReadKey();
            }
            else if (opcion == platos.Count + 1)
            {
                // Volver al menú principal
                return;
            }
            else
            {
                Console.WriteLine("\n Opción no válida.");
                Console.WriteLine("Presiona cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("\n Error: Debes ingresar un número válido.");
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
    
    // Mostrar resumen del pedido
    static void MostrarResumen()
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("        RESUMEN DE TU PEDIDO");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($"Cliente: {nombreCliente}");
        Console.WriteLine($"Sede: {sedeSeleccionada}");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("\nPRODUCTOS:");
        
        int total = 0;
        foreach (var item in carrito)
        {
            int subtotal = item.Total();
            Console.WriteLine($"• {item.Cantidad} x {item.Plato.Nombre} = ${subtotal:N0}");
            total += subtotal;
        }
        
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($"TOTAL A PAGAR: ${total:N0}");
        Console.WriteLine("═══════════════════════════════════════");
    }
    
    // Confirmar pedido
    static bool ConfirmarPedido()
    {
        Console.Write("\n¿Deseas confirmar tu pedido? (S/N): ");
        string respuesta = Console.ReadLine().ToUpper();
        return respuesta == "S" || respuesta == "SI" || respuesta == "SÍ";
    }
    
    // Procesar pago
    static void ProcesarPago()
    {
        bool pagoValido = false;
        
        while (!pagoValido)
        {
            Console.Clear();
            MostrarResumen();
            Console.WriteLine("\n--- MÉTODO DE PAGO ---");
            Console.WriteLine("1. Efectivo");
            Console.WriteLine("2. Tarjeta de Crédito");
            Console.WriteLine("3. Tarjeta de Débito");
            Console.WriteLine("4. Transferencia bancaria");
            Console.WriteLine("5. Nequi/Bancolombia");
            Console.Write("\nSelecciona el método de pago (1-5): ");
            
            try
            {
                int metodoPago = int.Parse(Console.ReadLine());
                string metodo = "";
                
                switch (metodoPago)
                {
                    case 1:
                        metodo = "Efectivo";
                        pagoValido = true;
                        break;
                    case 2:
                        metodo = "Tarjeta de Crédito";
                        pagoValido = true;
                        break;
                    case 3:
                        metodo = "Tarjeta de Débito";
                        pagoValido = true;
                        break;
                    case 4:
                        metodo = "Transferencia bancaria";
                        pagoValido = true;
                        break;
                    case 5:
                        metodo = "Nequi/Bancolombia";
                        pagoValido = true;
                        break;
                    default:
                        Console.WriteLine("\n Opción no válida. Intenta de nuevo.");
                        Console.WriteLine("Presiona cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
                
                if (pagoValido)
                {
                    Console.WriteLine($"\n Pago procesado exitosamente con {metodo}");
                    Console.WriteLine($"\n¡Gracias {nombreCliente}! Tu pedido ha sido confirmado.");
                    Console.WriteLine($"Tu pedido será preparado en la sede de {sedeSeleccionada}.");
                    Console.WriteLine("\n  ¡Que lo disfrutes!");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\n Error: Debes ingresar un número válido.");
                Console.WriteLine("Presiona cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}
