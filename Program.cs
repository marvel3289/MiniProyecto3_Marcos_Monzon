// Importa los espacios de nombres necesarios
using System;                       // Para operaciones básicas de consola
using System.Collections.Generic;   // Para usar listas genéricas (List<T>)
using System.Linq;                  // Para consultas tipo LINQ (filtrar, buscar, etc.)

// Define el espacio de nombres del proyecto
namespace TechSolutions
{
    // ==============================
    // CLASE BASE ABSTRACTA: EMPLEADO
    // ==============================

    abstract class Empleado
    {
        // Propiedades básicas de todos los empleados
        public int Id { get; set; }                        // Identificador único
        public string Nombre { get; set; }                 // Nombre completo
        public Direccion DireccionEmpleado { get; set; }   // Objeto de composición (Dirección)
        public Departamento DepartamentoEmpleado { get; set; } // Objeto de agregación (Departamento)

        // Constructor para inicializar propiedades básicas
        public Empleado(int id, string nombre, Direccion direccion)
        {
            Id = id;                                     // Asigna el ID
            Nombre = nombre;                             // Asigna el nombre
            DireccionEmpleado = direccion;               // Asigna la dirección
        }

        // Método abstracto: cada subclase debe implementar su cálculo de salario
        public abstract double CalcularSalario();

        // Método virtual para mostrar información básica
        public virtual void MostrarInfo()
        {
            Console.WriteLine($"\nID: {Id} | Nombre: {Nombre}");                             // Muestra ID y nombre
            Console.WriteLine($"Dirección: {DireccionEmpleado.Calle}, {DireccionEmpleado.Ciudad}"); // Muestra dirección
            if (DepartamentoEmpleado != null)                                                // Si tiene departamento
                Console.WriteLine($"Departamento: {DepartamentoEmpleado.NombreDepto}");    // Muestra nombre del departamento
        }
    }

    // ==============================
    // SUBCLASE: ADMINISTRATIVO
    // ==============================

    class Administrativo : Empleado
    {
        public double SalarioBase { get; set; }   // Propiedad específica de administrativo

        // Constructor que llama al constructor base y asigna salario base
        public Administrativo(int id, string nombre, Direccion direccion, double salarioBase)
            : base(id, nombre, direccion)
        {
            SalarioBase = salarioBase;
        }

        // Implementa el cálculo de salario para administrativos
        public override double CalcularSalario() => SalarioBase;

        // Sobrescribe MostrarInfo para incluir cargo y salario
        public override void MostrarInfo()
        {
            base.MostrarInfo(); // Llama al método base
            Console.WriteLine($"Cargo: Administrativo | Salario: Q{CalcularSalario():N2}"); // Muestra salario
        }
    }

    // ==============================
    // SUBCLASE: TÉCNICO
    // ==============================

    class Tecnico : Empleado
    {
        public double SalarioHora { get; set; }    // Pago por hora
        public int HorasTrabajadas { get; set; }   // Total de horas trabajadas

        // Constructor para inicializar propiedades específicas de técnico
        public Tecnico(int id, string nombre, Direccion direccion, double salarioHora, int horas)
            : base(id, nombre, direccion)
        {
            SalarioHora = salarioHora;      
            HorasTrabajadas = horas;       
        }

        // Calcula salario multiplicando horas trabajadas por salario por hora
        public override double CalcularSalario() => SalarioHora * HorasTrabajadas;

        // Mostrar información completa del técnico
        public override void MostrarInfo()
        {
            base.MostrarInfo(); 
            Console.WriteLine($"Cargo: Técnico | Salario: Q{CalcularSalario():N2}");
        }
    }

    // ==============================
    // SUBCLASE: VENDEDOR
    // ==============================

    class Vendedor : Empleado
    {
        public double VentasRealizadas { get; set; } // Total de ventas
        public double Comision { get; set; }         // Porcentaje de comisión

        // Constructor para inicializar propiedades de vendedor
        public Vendedor(int id, string nombre, Direccion direccion, double ventas, double comision)
            : base(id, nombre, direccion)
        {
            VentasRealizadas = ventas; 
            Comision = comision;      
        }

        // Calcula salario a partir de ventas y comisión
        public override double CalcularSalario() => VentasRealizadas * Comision;

        // Mostrar información completa del vendedor
        public override void MostrarInfo()
        {
            base.MostrarInfo(); 
            Console.WriteLine($"Cargo: Vendedor | Salario: Q{CalcularSalario():N2}");
        }
    }

    // ==============================
    // CLASE DE COMPOSICIÓN: DIRECCIÓN
    // ==============================

    class Direccion
    {
        public string Calle { get; set; }  // Calle o número
        public string Ciudad { get; set; } // Ciudad

        // Constructor para inicializar dirección
        public Direccion(string calle, string ciudad)
        {
            Calle = calle;    
            Ciudad = ciudad;  
        }
    }

    // ==============================
    // CLASE DE AGREGACIÓN: DEPARTAMENTO
    // ==============================

    class Departamento
    {
        public string NombreDepto { get; set; } // Nombre del departamento

        // Constructor
        public Departamento(string nombre)
        {
            NombreDepto = nombre;
        }
    }

    // ==============================
    // PROGRAMA PRINCIPAL
    // ==============================

    class Program
    {
        // Lista global de empleados
        static List<Empleado> empleados = new List<Empleado>();

        // Lista de departamentos
        static List<Departamento> departamentos = new List<Departamento>()
        {
            new Departamento("Administración"),
            new Departamento("Soporte Técnico"),
            new Departamento("Ventas"),
            new Departamento("Recursos Humanos"),
            new Departamento("Finanzas")
        };

        // ID autoincremental para nuevos empleados
        static int nextId = 4;

        // Credenciales simples
        static string adminPassword = "admin"; 
        static string userPassword = "1234";   
        static string loggedInRole = ""; // Guardará rol conectado

        // ==============================
        // LOGIN CON VALIDACIÓN
        // ==============================
        static bool Login()
        {
            Console.Clear();
            Console.WriteLine("===== LOGIN TECHSOLUTIONS =====");

            // Pedir rol hasta que sea correcto
            Console.Write("Ingrese rol (admin/usuario): ");
            string role = Console.ReadLine()?.ToLower();

            // Pedir contraseña
            Console.Write("Ingrese contraseña: ");
            string pass = Console.ReadLine();

            // Validación de credenciales
            if (role == "admin" && pass == adminPassword)
            {
                loggedInRole = "admin";                    
                Console.WriteLine("\nLogin exitoso como ADMINISTRADOR ✅");
                Console.ReadKey();
                return true;
            }
            else if (role == "usuario" && pass == userPassword)
            {
                loggedInRole = "usuario";                  
                Console.WriteLine("\nLogin exitoso como USUARIO ✅");
                Console.ReadKey();
                return true;
            }
            else
            {
                Console.WriteLine("\nCredenciales incorrectas ❌");
                Console.WriteLine("Presione una tecla para intentar nuevamente...");
                Console.ReadKey();
                return false;
            }
        }

        // ==============================
        // MAIN
        // ==============================
        static void Main(string[] args)
        {
            Console.Title = "Sistema de Gestión de Empleados - TechSolutions";

            // Empleados de ejemplo
            empleados.Add(new Administrativo(1, "Laura Gómez", new Direccion("Av. Reforma 12-45", "Guatemala"), 5000)
                { DepartamentoEmpleado = departamentos[0] });

            empleados.Add(new Tecnico(2, "Carlos Pérez", new Direccion("5ta Calle 3-22", "Mixco"), 50, 160)
                { DepartamentoEmpleado = departamentos[1] });

            empleados.Add(new Vendedor(3, "Ana Morales", new Direccion("Zona 10 Torre Prisma", "Guatemala"), 30000, 0.05)
                { DepartamentoEmpleado = departamentos[2] });

            // Pedir login hasta correcto
            while (!Login()) { }

            // Mostrar menú según rol
            if (loggedInRole == "admin")
                MenuAdmin();
            else if (loggedInRole == "usuario")
                MenuUsuario();
        }

        // ==============================
        // MENÚ ADMIN
        // ==============================
        static void MenuAdmin()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===== ADMINISTRADOR TECHSOLUTIONS =====");
                Console.ResetColor();

                // Opciones de menú
                Console.WriteLine("1. Listar empleados");
                Console.WriteLine("2. Agregar nuevo empleado");
                Console.WriteLine("3. Calcular nómina total");
                Console.WriteLine("4. Modificar salario de un empleado");
                Console.WriteLine("5. Eliminar empleado");
                Console.WriteLine("6. Buscar empleados por departamento");
                Console.WriteLine("0. Salir");
                Console.Write("\nSeleccione una opción: ");

                // Validar entrada
                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = -1;

                switch (opcion)
                {
                    case 1: ListarEmpleados(); break;
                    case 2: AgregarEmpleado(); break;
                    case 3: CalcularNominaTotal(); break;
                    case 4: ModificarSalario(); break;
                    case 5: EliminarEmpleado(); break;
                    case 6: BuscarPorDepartamento(); break;
                }

            } while (opcion != 0);

            Console.WriteLine("Saliendo del sistema... ¡Hasta luego!");
        }

        // ==============================
        // MENÚ USUARIO
        // ==============================
        static void MenuUsuario()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("===== USUARIO TECHSOLUTIONS =====");
                Console.ResetColor();

                // Opciones de usuario
                Console.WriteLine("1. Reportar horas extras (solo técnicos, max 20/hora por sesión)");
                Console.WriteLine("2. Mostrar mi información");
                Console.WriteLine("0. Salir");
                Console.Write("\nSeleccione una opción: ");

                // Validar entrada
                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = -1;

                switch (opcion)
                {
                    case 1: ReportarHorasExtras(); break;
                    case 2: MostrarInfoPropia(); break;
                }

            } while (opcion != 0);

            Console.WriteLine("Saliendo del sistema... ¡Hasta luego!");
        }

        // ==============================
        // LISTAR EMPLEADOS
        // ==============================
        static void ListarEmpleados()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== LISTA DE EMPLEADOS ===\n");
            Console.ResetColor();

            foreach (var emp in empleados)
                emp.MostrarInfo();

            Console.WriteLine("\nPresione una tecla para regresar al menú...");
            Console.ReadKey();
        }

        // ==============================
        // AGREGAR EMPLEADO
        // ==============================
        static void AgregarEmpleado()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== INGRESAR NUEVO EMPLEADO ===");
            Console.ResetColor();

            int id = nextId++;
            Console.WriteLine($"ID asignado automáticamente: {id}");

            Console.Write("Ingrese nombre del empleado: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese calle/dirección: ");
            string calle = Console.ReadLine();
            Console.Write("Ingrese ciudad: ");
            string ciudad = Console.ReadLine();

            Direccion direccion = new Direccion(calle, ciudad);

            Console.WriteLine("\nSeleccione el departamento:");
            for (int i = 0; i < departamentos.Count; i++)
                Console.WriteLine($"{i + 1}. {departamentos[i].NombreDepto}");

            int depSeleccion;
            while (!int.TryParse(Console.ReadLine(), out depSeleccion) || depSeleccion < 1 || depSeleccion > departamentos.Count)
                Console.Write("Seleccione un número válido: ");

            depSeleccion -= 1;

            Console.WriteLine("\nSeleccione el tipo de cargo:");
            Console.WriteLine("1. Administrativo (Q4500 - Q6000)");
            Console.WriteLine("2. Técnico (Q40/hora - Q60/hora)");
            Console.WriteLine("3. Vendedor (5% comisión)");

            int cargoSeleccion;
            while (!int.TryParse(Console.ReadLine(), out cargoSeleccion) || cargoSeleccion < 1 || cargoSeleccion > 3)
                Console.Write("Seleccione un número válido: ");

            Empleado nuevo = null;

            switch (cargoSeleccion)
            {
                case 1:
                    double salBase;
                    Console.Write("Ingrese salario base: Q");
                    while (!double.TryParse(Console.ReadLine(), out salBase) || salBase < 0)
                        Console.Write("Ingrese un salario válido: Q");
                    nuevo = new Administrativo(id, nombre, direccion, salBase);
                    break;
                case 2:
                    double salHora;
                    int horas;
                    Console.Write("Ingrese salario por hora: Q");
                    while (!double.TryParse(Console.ReadLine(), out salHora) || salHora < 0)
                        Console.Write("Ingrese un valor válido: Q");
                    Console.Write("Ingrese horas trabajadas: ");
                    while (!int.TryParse(Console.ReadLine(), out horas) || horas < 0)
                        Console.Write("Ingrese horas válidas: ");
                    nuevo = new Tecnico(id, nombre, direccion, salHora, horas);
                    break;
                case 3:
                    double ventas;
                    Console.Write("Ingrese total de ventas realizadas: Q");
                    while (!double.TryParse(Console.ReadLine(), out ventas) || ventas < 0)
                        Console.Write("Ingrese un valor válido: Q");
                    nuevo = new Vendedor(id, nombre, direccion, ventas, 0.05);
                    break;
            }

            nuevo.DepartamentoEmpleado = departamentos[depSeleccion];
            empleados.Add(nuevo);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nEmpleado agregado exitosamente ✅");
            Console.ResetColor();

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }

        // ==============================
        // CALCULAR NÓMINA TOTAL
        // ==============================
        static void CalcularNominaTotal()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=== CÁLCULO DE NÓMINA TOTAL ===\n");
            Console.ResetColor();

            double total = 0;

            foreach (var e in empleados)
            {
                double salario = e.CalcularSalario();
                Console.WriteLine($"{e.Nombre,-20} Q{salario:N2}");
                total += salario;
            }

            Console.WriteLine("\n------------------------------");
            Console.WriteLine($"TOTAL NÓMINA: Q{total:N2}");
            Console.WriteLine("------------------------------");

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }

        // ==============================
        // MODIFICAR SALARIO (ADMIN)
        // ==============================
        static void ModificarSalario()
        {
            Console.Write("Ingrese ID del empleado a modificar: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write("Ingrese un ID válido: ");

            var emp = empleados.Find(e => e.Id == id);

            if (emp == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                Console.ReadKey();
                return;
            }

            if (emp is Administrativo adm)
            {
                double nuevoSal;
                Console.Write("Ingrese nuevo salario base: Q");
                while (!double.TryParse(Console.ReadLine(), out nuevoSal) || nuevoSal < 0)
                    Console.Write("Ingrese un salario válido: Q");
                adm.SalarioBase = nuevoSal;
            }
            else if (emp is Tecnico tec)
            {
                double nuevoSal;
                Console.Write("Ingrese nuevo salario por hora: Q");
                while (!double.TryParse(Console.ReadLine(), out nuevoSal) || nuevoSal < 0)
                    Console.Write("Ingrese un valor válido: Q");
                tec.SalarioHora = nuevoSal;
            }
            else if (emp is Vendedor ven)
            {
                double nuevoVentas;
                Console.Write("Ingrese nuevo total de ventas: Q");
                while (!double.TryParse(Console.ReadLine(), out nuevoVentas) || nuevoVentas < 0)
                    Console.Write("Ingrese un valor válido: Q");
                ven.VentasRealizadas = nuevoVentas;
            }

            Console.WriteLine("Salario actualizado ✅");
            Console.ReadKey();
        }

        // ==============================
        // ELIMINAR EMPLEADO (ADMIN)
        // ==============================
        static void EliminarEmpleado()
        {
            Console.Write("Ingrese ID del empleado a eliminar: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write("Ingrese un ID válido: ");

            var emp = empleados.Find(e => e.Id == id);

            if (emp != null)
            {
                empleados.Remove(emp);
                Console.WriteLine("Empleado eliminado ✅");
            }
            else
                Console.WriteLine("Empleado no encontrado ❌");

            Console.ReadKey();
        }

        // ==============================
        // BUSCAR POR DEPARTAMENTO (ADMIN)
        // ==============================
        static void BuscarPorDepartamento()
        {
            Console.WriteLine("Seleccione el departamento para filtrar:");
            for (int i = 0; i < departamentos.Count; i++)
                Console.WriteLine($"{i + 1}. {departamentos[i].NombreDepto}");

            int depSeleccion;
            while (!int.TryParse(Console.ReadLine(), out depSeleccion) || depSeleccion < 1 || depSeleccion > departamentos.Count)
                Console.Write("Ingrese un número válido: ");

            depSeleccion -= 1;

            var filtrados = empleados.Where(e => e.DepartamentoEmpleado == departamentos[depSeleccion]).ToList();

            if (filtrados.Count == 0)
            {
                Console.WriteLine("No se encontraron empleados en este departamento.");
            }
            else
            {
                foreach (var emp in filtrados)
                    emp.MostrarInfo();
            }

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }

        // ==============================
        // REPORTAR HORAS EXTRAS (USUARIO)
        // ==============================
        static void ReportarHorasExtras()
        {
            Console.Write("Ingrese su ID: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write("Ingrese un ID válido: ");

            var emp = empleados.Find(e => e.Id == id);

            if (emp == null || !(emp is Tecnico))
            {
                Console.WriteLine("Solo técnicos pueden reportar horas extras o ID no válido.");
                Console.ReadKey();
                return;
            }

            int extra;
            Console.Write("Ingrese horas extras a agregar (máx 20 por sesión): ");
            while (!int.TryParse(Console.ReadLine(), out extra) || extra < 0 || extra > 20)
                Console.Write("Ingrese un valor válido (0-20): ");

            ((Tecnico)emp).HorasTrabajadas += extra;

            Console.WriteLine("Horas extras registradas ✅");
            Console.ReadKey();
        }

        // ==============================
        // MOSTRAR INFORMACIÓN PROPIA (USUARIO)
        // ==============================
        static void MostrarInfoPropia()
        {
            Console.Write("Ingrese su ID: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write("Ingrese un ID válido: ");

            var emp = empleados.Find(e => e.Id == id);

            if (emp == null)
            {
                Console.WriteLine("Empleado no encontrado ❌");
                Console.ReadKey();
                return;
            }

            emp.MostrarInfo();
            Console.ReadKey();
        }
    }
}
