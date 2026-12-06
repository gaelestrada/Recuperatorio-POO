
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace TP1_Recu
{
    // TP1 Recuperatorio:
    // Realizar un programa en consola que represente una simulación de
    // vehículos circulando por una autopista de varios carriles.
    // Los vehículos deben tener distintas velocidades, evitar colisiones,
    // cambiar de carril cuando sea posible y eliminarse al llegar al final.
    // Los nuevos vehículos deben ingresar aleatoriamente sin superponerse.

    class Configuracion
    {
        public int CantidadCarriles { get; set; }
        public int LargoAutopista { get; set; }
        public int VelocidadActualizacion { get; set; }
        public int CantidadMaximaVehiculos { get; set; }

        public Configuracion()
        {
            CantidadCarriles = 4;
            LargoAutopista = Math.Min(100, Console.WindowWidth - 1);
            VelocidadActualizacion = 80;
            CantidadMaximaVehiculos = 18;
        }
    }

    class Vehiculo
    {
        public int Carril { get; set; }
        public int Columna { get; set; }
        public int Velocidad { get; set; }
        public int ContadorVelocidad { get; set; }
        public char Simbolo { get; set; }

        public Vehiculo(int carril, int columna, int velocidad, char simbolo)
        {
            Carril = carril;
            Columna = columna;
            Velocidad = velocidad;
            Simbolo = simbolo;
            ContadorVelocidad = 0;
        }

        public void Mostrar()
        {
            Console.SetCursorPosition(Columna, 1 + Carril * 2);
            Console.Write(Simbolo);
        }

        public void Borrar()
        {
            Console.SetCursorPosition(Columna, 1 + Carril * 2);
            Console.Write(" ");
        }

        public void DesplazarseDerecha()
        {
            Columna++;
        }

        public bool DebeAvanzar()
        {
            ContadorVelocidad++;

            if (ContadorVelocidad >= Velocidad)
            {
                ContadorVelocidad = 0;
                return true;
            }

            return false;
        }

        public bool IntentarAvanzar(List<Vehiculo> vehiculos, int cantidadCarriles)
        {
            int siguienteColumna = Columna + 1;

            // Primero intenta avanzar por el mismo carril.
            if (!EstaOcupada(vehiculos, Carril, siguienteColumna))
            {
                DesplazarseDerecha();
                return true;
            }

            // Si está ocupado, intenta cambiar a un carril adyacente.
            int[] carrilesPosibles = { Carril - 1, Carril + 1 };

            foreach (int nuevoCarril in carrilesPosibles)
            {
                if (nuevoCarril >= 0 && nuevoCarril < cantidadCarriles)
                {
                    bool posicionActualLibre =
                        !EstaOcupada(vehiculos, nuevoCarril, Columna);

                    bool siguientePosicionLibre =
                        !EstaOcupada(vehiculos, nuevoCarril, siguienteColumna);

                    if (posicionActualLibre && siguientePosicionLibre)
                    {
                        Carril = nuevoCarril;
                        DesplazarseDerecha();
                        return true;
                    }
                }
            }

            // Si no encuentra lugar, espera.
            return false;
        }

        private bool EstaOcupada(List<Vehiculo> vehiculos, int carril, int columna)
        {
            foreach (Vehiculo otro in vehiculos)
            {
                if (otro != this &&
                    otro.Carril == carril &&
                    otro.Columna == columna)
                {
                    return true;
                }
            }

            return false;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Configuracion configuracion = new Configuracion();

            List<Vehiculo> vehiculos = new List<Vehiculo>();

            Random random = new Random();

            Console.CursorVisible = false;
            Console.Clear();

            DibujarAutopista(configuracion);

            int ultimaColumna = configuracion.LargoAutopista - 2;

            // Ciclo principal de la simulación.
            // Se mantiene funcionando hasta presionar ESC.
            while (true)
            {
                // Permite finalizar el programa.
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo tecla = Console.ReadKey(true);

                    if (tecla.Key == ConsoleKey.Escape)
                    {
                        break;
                    }
                }

                // Generación aleatoria de nuevos vehículos.
                if (vehiculos.Count < configuracion.CantidadMaximaVehiculos &&
                    random.NextDouble() < 0.18)
                {
                    CrearVehiculo(vehiculos, configuracion, random);
                }

                // Ordena los vehículos desde adelante hacia atrás.
                List<Vehiculo> ordenados =
                    vehiculos.OrderByDescending(v => v.Columna).ToList();

                foreach (Vehiculo vehiculo in ordenados)
                {
                    if (!vehiculos.Contains(vehiculo))
                    {
                        continue;
                    }

                    if (vehiculo.DebeAvanzar())
                    {
                        vehiculo.Borrar();

                        vehiculo.IntentarAvanzar(
                            vehiculos,
                            configuracion.CantidadCarriles
                        );

                        // Si llega al final, se elimina.
                        if (vehiculo.Columna >= ultimaColumna)
                        {
                            vehiculos.Remove(vehiculo);
                        }
                        else
                        {
                            vehiculo.Mostrar();
                        }
                    }
                }

                // Pausa para controlar la velocidad de la animación.
                Thread.Sleep(configuracion.VelocidadActualizacion);
            }

            Console.Clear();
            Console.CursorVisible = true;

            Console.WriteLine("Simulacion finalizada.");
        }

        static void DibujarAutopista(Configuracion configuracion)
        {
            // Borde superior.
            Console.SetCursorPosition(0, 0);

            Console.Write(
                new string('=', configuracion.LargoAutopista)
            );

            // Separación entre los carriles.
            for (int i = 0; i < configuracion.CantidadCarriles - 1; i++)
            {
                Console.SetCursorPosition(0, 2 + i * 2);

                Console.Write(
                    new string('-', configuracion.LargoAutopista)
                );
            }

            // Borde inferior.
            Console.SetCursorPosition(
                0,
                configuracion.CantidadCarriles * 2
            );

            Console.Write(
                new string('=', configuracion.LargoAutopista)
            );

            Console.SetCursorPosition(
                0,
                configuracion.CantidadCarriles * 2 + 1
            );

            Console.WriteLine("Presione ESC para salir.");
        }

        static void CrearVehiculo(
            List<Vehiculo> vehiculos,
            Configuracion configuracion,
            Random random)
        {
            // Busca los carriles libres en la primera columna.
            List<int> carrilesLibres = new List<int>();

            for (int carril = 0;
                 carril < configuracion.CantidadCarriles;
                 carril++)
            {
                bool ocupado = false;

                foreach (Vehiculo vehiculo in vehiculos)
                {
                    if (vehiculo.Carril == carril &&
                        vehiculo.Columna == 1)
                    {
                        ocupado = true;
                        break;
                    }
                }

                if (!ocupado)
                {
                    carrilesLibres.Add(carril);
                }
            }

            // Si no hay carriles libres, no ingresa otro vehículo.
            if (carrilesLibres.Count == 0)
            {
                return;
            }

            // Elige un carril libre al azar.
            int carrilElegido =
                carrilesLibres[random.Next(carrilesLibres.Count)];

            // Asigna una velocidad aleatoria.
            int velocidad = random.Next(1, 5);

            // Elige el símbolo del vehículo.
            char simbolo = random.Next(0, 2) == 0 ? '>' : '=';

            Vehiculo nuevoVehiculo = new Vehiculo(
                carrilElegido,
                1,
                velocidad,
                simbolo
            );

            vehiculos.Add(nuevoVehiculo);

            nuevoVehiculo.Mostrar();
        }
    }
}


