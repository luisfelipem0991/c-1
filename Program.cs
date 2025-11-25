using System;
using System.Linq; // Necesario para algunas operaciones con arreglos como OrderBy

namespace MenuConsolaApp
{
    class Program
    {
        // =========================================================
        // MÉTODO PRINCIPAL (Punto de entrada de la aplicación)
        // =========================================================
        static void Main(string[] args)
        {
            // Establece el título de la ventana de la consola
            Console.Title = "Aplicación de Consola C#";

            // Bucle principal para mantener el programa en ejecución hasta que el usuario decida salir
            bool salir = false;
            while (!salir)
            {
                MostrarMenuPrincipal(); // Muestra las opciones del menú
                string opcionPrincipal = Console.ReadLine(); // Lee la opción del usuario

                switch (opcionPrincipal)
                {
                    case "1":
                        ManejarOperacionesMatematicas(); // Va al sub-menú de Matemáticas
                        break;
                    case "2":
                        ManejarCadenas(); // Va al sub-menú de Cadenas
                        break;
                    case "3":
                        ManejarArreglos(); // Va al sub-menú de Arreglos
                        break;
                    case "4":
                        Console.WriteLine("\n¡Gracias por usar la aplicación! Nos vemos pronto.");
                        salir = true; // Establece la bandera para salir del bucle principal
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Por favor, selecciona una opción del 1 al 4.");
                        break;
                }
                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey(); // Espera a que el usuario presione una tecla antes de limpiar la pantalla o mostrar el menú de nuevo
                Console.Clear(); // Limpia la consola para una mejor experiencia de usuario
            }
        }

        // =========================================================
        // MÉTODOS PARA MOSTRAR MENÚS
        // =========================================================

        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("===================================");
            Console.WriteLine("          MENÚ PRINCIPAL           ");
            Console.WriteLine("===================================");
            Console.WriteLine("1. Enteros (Operaciones Matemáticas)");
            Console.WriteLine("2. Strings (Cadenas de Texto)");
            Console.WriteLine("3. Arreglos");
            Console.WriteLine("4. Me voy (Salir)");
            Console.WriteLine("-----------------------------------");
            Console.Write("Selecciona una opción: ");
        }

        static void MostrarMenuMatematicas()
        {
            Console.WriteLine("\n===================================");
            Console.WriteLine("        MENÚ DE OPERACIONES        ");
            Console.WriteLine("===================================");
            Console.WriteLine("1. Sumar");
            Console.WriteLine("2. Restar");
            Console.WriteLine("3. Multiplicar");
            Console.WriteLine("4. Dividir");
            Console.WriteLine("5. Otra (Potencia)"); // Agregado para "Otra"
            Console.WriteLine("6. Volver al menú principal");
            Console.WriteLine("-----------------------------------");
            Console.Write("Selecciona una opción: ");
        }

        static void MostrarMenuStrings()
        {
            Console.WriteLine("\n===================================");
            Console.WriteLine("          MENÚ DE STRINGS          ");
            Console.WriteLine("===================================");
            Console.WriteLine("1. Concatenar");
            Console.WriteLine("2. Buscar (substring)");
            Console.WriteLine("3. Formato (Mayúsculas/Minúsculas)"); // Interpreté "Formato" así
            Console.WriteLine("4. Volver al menú principal");
            Console.WriteLine("-----------------------------------");
            Console.Write("Selecciona una opción: ");
        }

        static void MostrarMenuArreglos()
        {
            Console.WriteLine("\n===================================");
            Console.WriteLine("         MENÚ DE ARREGLOS          ");
            Console.WriteLine("===================================");
            Console.WriteLine("1. Crear (e inicializar)");
            Console.WriteLine("2. Ordenar");
            Console.WriteLine("3. Buscar (elemento)");
            Console.WriteLine("4. Unir (dos arreglos)"); // Interpreté "Unir + Arreglo" como unir dos
            Console.WriteLine("5. Volver al menú principal");
            Console.WriteLine("-----------------------------------");
            Console.Write("Selecciona una opción: ");
        }

        // =========================================================
        // MÉTODOS PARA MANEJAR SUB-MENÚS
        // =========================================================

        static void ManejarOperacionesMatematicas()
        {
            bool volver = false;
            while (!volver)
            {
                MostrarMenuMatematicas();
                string opcion = Console.ReadLine();

                if (opcion == "6")
                {
                    volver = true; // Sale del bucle de matemáticas y regresa al menú principal
                    Console.Clear();
                    continue; // Pasa a la siguiente iteración del bucle principal
                }

                Console.Write("Ingresa el primer número: ");
                // Intenta convertir el texto a un número entero. Si falla, pone 0.
                if (!double.TryParse(Console.ReadLine(), out double num1))
                {
                    Console.WriteLine("Entrada inválida para el primer número.");
                    continue; // Vuelve a pedir la opción
                }

                Console.Write("Ingresa el segundo número: ");
                if (!double.TryParse(Console.ReadLine(), out double num2))
                {
                    Console.WriteLine("Entrada inválida para el segundo número.");
                    continue;
                }

                double resultado = 0;
                bool operacionValida = true;

                switch (opcion)
                {
                    case "1": // Sumar
                        resultado = num1 + num2;
                        Console.WriteLine($"El resultado de la suma es: {resultado}");
                        break;
                    case "2": // Restar
                        resultado = num1 - num2;
                        Console.WriteLine($"El resultado de la resta es: {resultado}");
                        break;
                    case "3": // Multiplicar
                        resultado = num1 * num2;
                        Console.WriteLine($"El resultado de la multiplicación es: {resultado}");
                        break;
                    case "4": // Dividir
                        if (num2 != 0) // Evita la división por cero
                        {
                            resultado = num1 / num2;
                            Console.WriteLine($"El resultado de la división es: {resultado}");
                        }
                        else
                        {
                            Console.WriteLine("Error: No se puede dividir por cero.");
                        }
                        break;
                    case "5": // Otra (Potencia)
                        resultado = Math.Pow(num1, num2); // Calcula num1 elevado a la potencia de num2
                        Console.WriteLine($"El resultado de {num1} elevado a la {num2} es: {resultado}");
                        break;
                    default:
                        Console.WriteLine("Opción no válida en el menú de operaciones.");
                        operacionValida = false;
                        break;
                }

                if (operacionValida)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para volver al menú de operaciones...");
                    Console.ReadKey();
                }
                Console.Clear();
            }
        }

        static void ManejarCadenas()
        {
            bool volver = false;
            while (!volver)
            {
                MostrarMenuStrings();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": // Concatenar
                        Console.Write("Ingresa la primera cadena: ");
                        string s1 = Console.ReadLine();
                        Console.Write("Ingresa la segunda cadena: ");
                        string s2 = Console.ReadLine();
                        Console.WriteLine($"Cadenas concatenadas: {s1 + s2}");
                        break;
                    case "2": // Buscar (substring)
                        Console.Write("Ingresa la cadena principal: ");
                        string principal = Console.ReadLine();
                        Console.Write("Ingresa la cadena a buscar: ");
                        string buscar = Console.ReadLine();
                        if (principal.Contains(buscar))
                        {
                            Console.WriteLine($"'{buscar}' se encontró en la cadena principal.");
                        }
                        else
                        {
                            Console.WriteLine($"'{buscar}' NO se encontró en la cadena principal.");
                        }
                        break;
                    case "3": // Formato (Mayúsculas/Minúsculas)
                        Console.Write("Ingresa una cadena para formatear: ");
                        string texto = Console.ReadLine();
                        Console.WriteLine($"En Mayúsculas: {texto.ToUpper()}");
                        Console.WriteLine($"En Minúsculas: {texto.ToLower()}");
                        break;
                    case "4": // Volver
                        volver = true;
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine("Opción no válida en el menú de strings.");
                        break;
                }

                if (!volver) // Solo espera tecla si no va a volver al menú principal
                {
                    Console.WriteLine("\nPresiona cualquier tecla para volver al menú de strings...");
                    Console.ReadKey();
                }
                Console.Clear();
            }
        }

        static void ManejarArreglos()
        {
            // Un arreglo de ejemplo que usaremos para algunas operaciones,
            // o se creará uno nuevo.
            int[] miArreglo = { }; // Inicialmente vacío
            bool arregloCreado = false; // Bandera para saber si ya hay un arreglo con el que trabajar

            bool volver = false;
            while (!volver)
            {
                MostrarMenuArreglos();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": // Crear (e inicializar)
                        Console.Write("¿De cuántos elementos quieres el arreglo? ");
                        if (int.TryParse(Console.ReadLine(), out int tamaño) && tamaño > 0)
                        {
                            miArreglo = new int[tamaño];
                            Console.WriteLine($"Arreglo de {tamaño} elementos creado.");
                            Console.WriteLine("Ingresa los elementos uno por uno:");
                            for (int i = 0; i < tamaño; i++)
                            {
                                Console.Write($"Elemento {i + 1}: ");
                                if (!int.TryParse(Console.ReadLine(), out miArreglo[i]))
                                {
                                    Console.WriteLine("Entrada inválida. Se usará 0 por defecto.");
                                    miArreglo[i] = 0;
                                }
                            }
                            arregloCreado = true;
                            Console.WriteLine("Arreglo creado e inicializado: " + string.Join(", ", miArreglo));
                        }
                        else
                        {
                            Console.WriteLine("Tamaño inválido para el arreglo.");
                        }
                        break;
                    case "2": // Ordenar
                        if (arregloCreado)
                        {
                            Console.WriteLine("Arreglo original: " + string.Join(", ", miArreglo));
                            Array.Sort(miArreglo); // Ordena el arreglo in-place
                            Console.WriteLine("Arreglo ordenado: " + string.Join(", ", miArreglo));
                        }
                        else
                        {
                            Console.WriteLine("Primero debes crear un arreglo (Opción 1).");
                        }
                        break;
                    case "3": // Buscar (elemento)
                        if (arregloCreado)
                        {
                            Console.Write("¿Qué número quieres buscar en el arreglo? ");
                            if (int.TryParse(Console.ReadLine(), out int numeroBuscar))
                            {
                                int indice = Array.IndexOf(miArreglo, numeroBuscar);
                                if (indice != -1) // Si IndexOf devuelve -1, no se encontró
                                {
                                    Console.WriteLine($"El número {numeroBuscar} se encontró en la posición {indice}.");
                                }
                                else
                                {
                                    Console.WriteLine($"El número {numeroBuscar} no se encontró en el arreglo.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Entrada inválida para el número a buscar.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Primero debes crear un arreglo (Opción 1).");
                        }
                        break;
                    case "4": // Unir (dos arreglos)
                        if (arregloCreado)
                        {
                            Console.WriteLine("Arreglo actual: " + string.Join(", ", miArreglo));
                            Console.Write("¿De cuántos elementos quieres el segundo arreglo para unir? ");
                            if (int.TryParse(Console.ReadLine(), out int tamaño2) && tamaño2 > 0)
                            {
                                int[] arreglo2 = new int[tamaño2];
                                Console.WriteLine("Ingresa los elementos del segundo arreglo:");
                                for (int i = 0; i < tamaño2; i++)
                                {
                                    Console.Write($"Elemento {i + 1}: ");
                                    if (!int.TryParse(Console.ReadLine(), out arreglo2[i]))
                                    {
                                        Console.WriteLine("Entrada inválida. Se usará 0 por defecto.");
                                        arreglo2[i] = 0;
                                    }
                                }

                                // Unir los dos arreglos
                                int[] arregloUnido = miArreglo.Concat(arreglo2).ToArray();
                                Console.WriteLine("Arreglos unidos: " + string.Join(", ", arregloUnido));
                                // Opcionalmente, puedes actualizar 'miArreglo' para que sea el unido
                                // miArreglo = arregloUnido;
                            }
                            else
                            {
                                Console.WriteLine("Tamaño inválido para el segundo arreglo.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Primero debes crear un arreglo (Opción 1).");
                        }
                        break;
                    case "5": // Volver
                        volver = true;
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine("Opción no válida en el menú de arreglos.");
                        break;
                }

                if (!volver)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para volver al menú de arreglos...");
                    Console.ReadKey();
                }
                Console.Clear();
            }
        }
    }
}