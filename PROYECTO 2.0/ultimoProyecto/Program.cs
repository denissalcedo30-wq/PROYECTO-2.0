using enerespaldo;
using monitoreo;
using simulacion;
using manauala;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using historialeventos;
using PruebaOperatividad;

namespace ultimoProyecto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operatividad opera = new Operatividad();
            eneres obj = new eneres();
            int opcion;                     
            do
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\t=========================================");
                Console.WriteLine("\t         SISTEMA CONTRA INCENDIOS (SCI)");
                Console.WriteLine("\t=========================================");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("1. Prueba de operatividad");
                Console.WriteLine("2. Iniciar monitoreo");
                Console.WriteLine("3. Historial de eventos");
                Console.WriteLine("4. Activar energía de respaldo");
                Console.WriteLine("5. Simulación");
                Console.WriteLine("6. Alarma manual");
                Console.WriteLine("7. Salir");
                Console.ResetColor();
                Console.Write("\nSeleccione una opción: ");               
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:opera.Pruebas();break;
                    case 2: moni.toreo();  break;
                    case 3: hist.Mostrar(); break;
                    case 4: obj.respaldo(); break;
                    case 5: sensorsimulacion.ejecucion(); break;  
                    case 6: alarmaManual.manual(); break;
                    case 7: Console.WriteLine("Saliendo del sistema..."); Console.Clear(); break;
                    default: Console.Clear(); Console.WriteLine("Opción no válida. Por favor, elija una opción del 1 al 4.");break;
                }
            } while (opcion != 7);
        }
       
    }
}
