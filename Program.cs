using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace SistemaHotel
{
    public class Habitacion
    {
        public int Numero { get; set; }
        public string Tipo { get; set; }
        public decimal Precio { get; set; }
        public bool Disponible { get; set; }

        public Habitacion(int numero, string tipo, decimal precio, bool disponible = true)
        {
            Numero = numero;
            Tipo = tipo;
            Precio = precio;
            Disponible = disponible;
        }

        public void MostrarInformacion()
        {
            string estado = Disponible ? "Disponible" : "Ocupada";
            Console.WriteLine($"Habitación #{Numero} | Tipo: {Tipo} | Precio: ${Precio:N2} | Estado: {estado}");
        }
    }

    public class Cliente
    {
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string Telefono { get; set; }

        public Cliente(string nombre, string cedula, string telefono)
        {
            Nombre = nombre;
            Cedula = cedula;
            Telefono = telefono;
        }
    }

    public class Reserva
    {
        public Cliente Cliente { get; set; }
        public Habitacion Habitacion { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }

        public Reserva(Cliente cliente, Habitacion habitacion, DateTime fechaEntrada, DateTime fechaSalida)
        {
            Cliente = cliente;
            Habitacion = habitacion;
            FechaEntrada = fechaEntrada;
            FechaSalida = fechaSalida;
        }

        public decimal CalcularTotal()
        {
            int dias = (FechaSalida - FechaEntrada).Days;
            if (dias <= 0) dias = 1; 
            return dias * Habitacion.Precio;
        }

        public void MostrarReserva()
        {
            Console.WriteLine($"Cliente: {Cliente.Nombre} (Cédula: {Cliente.Cedula}) | Habitación: #{Habitacion.Numero} ({Habitacion.Tipo}) | Estancia: {FechaEntrada:dd/MM/yyyy} al {FechaSalida:dd/MM/yyyy} | Total: ${CalcularTotal():N2}");
        }
    }

    public class Hotel
    {
        public List<Habitacion> Habitaciones { get; set; } = new List<Habitacion>();
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        private readonly string archivoHabitaciones = "habitaciones.txt";
        private readonly string archivoReservas = "reservas.txt";

        public void AgregarHabitacion(Habitacion hab)
        {
            if (Habitaciones.Exists(h => h.Numero == hab.Numero))
            {
                Console.WriteLine($"\nError: La habitación #{hab.Numero} ya se encuentra registrada.");
                return;
            }
            Habitaciones.Add(hab);
            Console.WriteLine($"\nHabitación #{hab.Numero} registrada exitosamente.");
        }

        public void MostrarHabitacionesDisponibles()
        {
            Console.WriteLine("\n===== HABITACIONES DISPONIBLES =====");
            bool f = false;
            foreach (var h in Habitaciones)
            {
                if (h.Disponible)
                {
                    h.MostrarInformacion();
                    f = true;
                }
            }
            if (!f) Console.WriteLine("No hay habitaciones disponibles.");
        }

        public void MostrarTodasLasReservas()
        {
            Console.WriteLine("\n===== RESERVAS ACTIVAS =====");
            if (Reservas.Count == 0)
            {
                Console.WriteLine("No hay reservas registradas.");
                return;
            }
            foreach (var r in Reservas)
            {
                r.MostrarReserva();
            }
        }

        public void CancelarReserva(int numeroHabitacion)
        {
            Reserva res = Reservas.Find(r => r.Habitacion.Numero == numeroHabitacion);
            if (res != null)
            {
                res.Habitacion.Disponible = true; 
                Reservas.Remove(res);
                Console.WriteLine($"\nReserva de la habitación #{numeroHabitacion} cancelada exitosamente.");
            }
            else
            {
                Console.WriteLine($"\nNo se encontró ninguna reserva activa para la habitación #{numeroHabitacion}.");
            }
        }

        public void GuardarHabitacionesTXT()
        {
            StreamWriter sw = null;
            try
            {
                sw = new StreamWriter(archivoHabitaciones);
                foreach (var h in Habitaciones)
                {
                    sw.WriteLine($"{h.Numero},{h.Tipo},{h.Precio.ToString(CultureInfo.InvariantCulture)},{h.Disponible.ToString().ToLower()}");
                }
                Console.WriteLine("Datos de habitaciones guardados correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar habitaciones: {ex.Message}");
            }
            finally
            {
                if (sw != null) sw.Close();
            }
        }

        public void CargarHabitacionesTXT()
        {
            try
            {
                if (!File.Exists(archivoHabitaciones)) return;

                string[] lineas = File.ReadAllLines(archivoHabitaciones);
                Habitaciones.Clear(); 

                foreach (string linea in lineas)
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    string[] datos = linea.Split(',');
                    int num = int.Parse(datos[0]);
                    string tipo = datos[1].Trim();
                    decimal precio = decimal.Parse(datos[2], CultureInfo.InvariantCulture);
                    bool disp = bool.Parse(datos[3]);

                    Habitaciones.Add(new Habitacion(num, tipo, precio, disp));
                }
                Console.WriteLine("Habitaciones cargadas desde archivo .txt con éxito.");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Archivo no encontrado: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error de formato al procesar datos de habitación: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al cargar habitaciones: {ex.Message}");
            }
        }

        public void GuardarReservasTXT()
        {
            try
            {
                List<string> lineas = new List<string>();
                foreach (var r in Reservas)
                {
                    string linea = $"{r.Cliente.Nombre},{r.Cliente.Cedula},{r.Cliente.Telefono},{r.Habitacion.Numero},{r.FechaEntrada:yyyy-MM-dd},{r.FechaSalida:yyyy-MM-dd}";
                    lineas.Add(linea);
                }
                File.WriteAllLines(archivoReservas, lineas);
                Console.WriteLine("Datos de reservas guardados correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar reservas: {ex.Message}");
            }
        }

        public void CargarReservasTXT()
        {
            try
            {
                if (!File.Exists(archivoReservas)) return;

                string[] lineas = File.ReadAllLines(archivoReservas);
                Reservas.Clear();

                foreach (string linea in lineas)
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    string[] datos = linea.Split(',');
                    string nombre = datos[1].Trim(); 
                    string cedula = datos[1].Trim();
                    string telefono = datos[2].Trim();
                    int numHab = int.Parse(datos[3]);
                    DateTime entrada = DateTime.ParseExact(datos[4].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    DateTime salida = DateTime.ParseExact(datos[5].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                    Habitacion hab = Habitaciones.Find(h => h.Numero == numHab);
                    if (hab != null)
                    {
                        Cliente cli = new Cliente(datos[0].Trim(), cedula, telefono);
                        Reservas.Add(new Reserva(cli, hab, entrada, salida));
                        hab.Disponible = false; 
                    }
                }
                Console.WriteLine("Reservas cargadas desde archivo .txt con éxito.");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Archivo de reservas no encontrado: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error de formato al procesar reservas: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al cargar reservas: {ex.Message}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Hotel miHotel = new Hotel();

            Console.WriteLine("Iniciando sistema... Cargando archivos locales.");
            miHotel.CargarHabitacionesTXT();
            miHotel.CargarReservasTXT();
            Console.WriteLine("\nPresione cualquier tecla para acceder al menú...");
            Console.ReadKey();
            Console.Clear();

            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("===== SISTEMA HOTEL =====");
                Console.WriteLine("1. Registrar habitación");
                Console.WriteLine("2. Mostrar habitaciones disponibles");
                Console.WriteLine("3. Crear reserva");
                Console.WriteLine("4. Cancelar reserva");
                Console.WriteLine("5. Guardar datos");
                Console.WriteLine("6. Cargar datos");
                Console.WriteLine("7. Mostrar reservas");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            Console.Write("\nIngrese número de habitación: ");
                            int numero = int.Parse(Console.ReadLine());
                            Console.Write("Ingrese tipo (Simple, Doble, Suite): ");
                            string tipo = Console.ReadLine();
                            Console.Write("Ingrese precio por noche: ");
                            decimal precio = decimal.Parse(Console.ReadLine());

                            miHotel.AgregarHabitacion(new Habitacion(numero, tipo, precio));
                            break;

                        case "2":
                            miHotel.MostrarHabitacionesDisponibles();
                            break;

                        case "3":
                            Console.Write("\nIngrese nombre del cliente: ");
                            string nombre = Console.ReadLine();
                            Console.Write("Ingrese cédula: ");
                            string cedula = Console.ReadLine();
                            Console.Write("Ingrese teléfono: ");
                            string telf = Console.ReadLine();
                            Console.Write("Ingrese número de habitación a reservar: ");
                            int numHab = int.Parse(Console.ReadLine());

                            Habitacion habAreserver = miHotel.Habitaciones.Find(h => h.Numero == numHab);
                            if (habAreserver == null)
                            {
                                Console.WriteLine("\nError: La habitación no existe.");
                                break;
                            }
                            if (!habAreserver.Disponible)
                            {
                                Console.WriteLine("\nError obligatorios: No se puede reservar una habitación ocupada.");
                                break;
                            }

                            Console.Write("Ingrese fecha entrada (dd/mm/aaaa): ");
                            DateTime entrada = DateTime.ParseExact(Console.ReadLine(), "d/M/yyyy", CultureInfo.InvariantCulture);
                            Console.Write("Ingrese fecha salida (dd/mm/aaaa): ");
                            DateTime salida = DateTime.ParseExact(Console.ReadLine(), "d/M/yyyy", CultureInfo.InvariantCulture);

                            if (salida < entrada)
                            {
                                Console.WriteLine("\nError obligatorio: La fecha de salida no puede ser menor a la de entrada.");
                                break;
                            }

                            Cliente cliente = new Cliente(nombre, cedula, telf);
                            habAreserver.Disponible = false; 
                            Reserva nuevaReserva = new Reserva(cliente, habAreserver, entrada, salida);
                            miHotel.Reservas.Add(nuevaReserva);

                            Console.WriteLine("\nReserva creada exitosamente.");
                            break;

                        case "4":
                            Console.Write("\nIngrese el número de la habitación de la reserva a cancelar: ");
                            int numCancela = int.Parse(Console.ReadLine());
                            miHotel.CancelarReserva(numCancela);
                            break;

                        case "5":
                            Console.WriteLine();
                            miHotel.GuardarHabitacionesTXT();
                            miHotel.GuardarReservasTXT();
                            break;

                        case "6":
                            Console.WriteLine();
                            miHotel.CargarHabitacionesTXT();
                            miHotel.CargarReservasTXT();
                            break;

                        case "7":
                            miHotel.MostrarTodasLasReservas();
                            break;

                        case "8":
                            salir = true;
                            Console.WriteLine("\nSaliendo del sistema...");
                            break;

                        default:
                            Console.WriteLine("\nOpción inválida. Intente de nuevo.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("\n[Error de Formato]: Ingresó letras o un formato de fecha incorrecto donde se requería un dato específico.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error Inesperado]: {ex.Message}");
                }
                finally
                {
                    if (!salir)
                    {
                        Console.WriteLine("\nPresione una tecla para continuar...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
            }
        }
    }
}